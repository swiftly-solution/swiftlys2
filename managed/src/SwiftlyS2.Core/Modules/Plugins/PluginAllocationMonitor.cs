using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.Diagnostics.NETCore.Client;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;

namespace SwiftlyS2.Core.Plugins;

internal sealed class PluginAllocationMonitor( TimeSpan? sampleInterval = null ) : IDisposable
{
    public const string CoreOwner = "SwiftlyS2 Core";
    public const string SharedOwner = "Framework & shared";

    private const int WindowSamples = 7;
    private const int MaxTypesPerOwner = 256;
    private const string OtherTypes = "(other)";

    public sealed record OwnerInfo(
        string Id,
        bool IsPlugin,
        long TotalBytes,
        double BytesPerSecond,
        long Samples,
        IReadOnlyList<(string Type, long Bytes)> TopTypes,
        IReadOnlyList<string> Assemblies,
        int LoadedTypes );

    public sealed record Snapshot(
        bool Running,
        string? Error,
        TimeSpan Window,
        double ProcessBytesPerSecond,
        IReadOnlyList<OwnerInfo> Owners );

    private sealed class Counter
    {
        public long Bytes;
        public long Samples;
        public readonly ConcurrentDictionary<string, long> Types = new();
    }

    private sealed record PluginInfo( string[] Assemblies, int Types );

    private sealed record Sample( long Timestamp, long ProcessBytes, Dictionary<string, long> Bytes );

    private readonly TimeSpan interval = sampleInterval ?? TimeSpan.FromSeconds(10);
    private readonly ConcurrentDictionary<string, Counter> counters = new();
    private readonly Lock gate = new();

    private volatile Dictionary<ulong, string> ownerOfType = [];
    private volatile Dictionary<string, PluginInfo> plugins = [];
    private volatile Sample[] samples = [];
    private volatile Sample startSample = new(0, 0, []);
    private volatile string? error;
    private volatile bool running;
    private int syncVersion;

    private EventPipeSession? session;
    private CancellationTokenSource? sampler;
    private Thread? reader;
    private bool wanted;

    public bool Enabled => Volatile.Read(ref wanted);

    public void Start()
    {
        lock (gate)
        {
            if (wanted) return;
            wanted = true;
            error = null;
            counters.Clear();
            samples = [];
            startSample = TakeSample();
            sampler = new CancellationTokenSource();
            var token = sampler.Token;
            var previous = reader;
            reader = new Thread(() =>
            {
                previous?.Join();
                if (!token.IsCancellationRequested) Read(token);
            }) { IsBackground = true, Name = "SwiftlyS2 allocation monitor" };
            reader.Start();
            _ = Task.Run(() => SampleLoop(token));
        }
    }

    public void Stop()
    {
        lock (gate)
        {
            if (!wanted) return;
            wanted = false;
            running = false;
            sampler?.Cancel();
            try { session?.Stop(); }
            catch (Exception) { }
        }
    }

    public void Dispose() => Stop();

    public Task Sync( IReadOnlyList<(string Id, AssemblyLoadContext Context)> loaded )
    {
        var list = loaded.ToList();
        var version = Interlocked.Increment(ref syncVersion);
        return Task.Run(() =>
        {
            var types = new Dictionary<ulong, string>();
            var infos = new Dictionary<string, PluginInfo>();
            foreach (var (id, context) in list)
            {
                try
                {
                    var assemblies = context.Assemblies.ToList();
                    var count = 0;
                    foreach (var assembly in assemblies)
                    {
                        foreach (var type in GetLoadableTypes(assembly))
                        {
                            if (type.ContainsGenericParameters) continue;
                            types[(ulong)type.TypeHandle.Value] = id;
                            count++;
                        }
                    }
                    infos[id] = new PluginInfo([.. assemblies.Select(a => a.GetName().Name ?? "?")], count);
                }
                catch (Exception)
                {
                }
            }

            if (version != Volatile.Read(ref syncVersion)) return;
            ownerOfType = types;
            plugins = infos;
            foreach (var id in counters.Keys.Where(id => id != CoreOwner && id != SharedOwner && !infos.ContainsKey(id)))
            {
                _ = counters.TryRemove(id, out _);
            }
        });
    }

    public Snapshot GetSnapshot()
    {
        var now = Stopwatch.GetTimestamp();
        var baseline = samples.FirstOrDefault() ?? startSample;
        var seconds = Math.Max(Stopwatch.GetElapsedTime(baseline.Timestamp, now).TotalSeconds, 0.001);
        var currentPlugins = plugins;

        var owners = new List<OwnerInfo>();
        foreach (var id in currentPlugins.Keys.Append(CoreOwner).Append(SharedOwner).Distinct())
        {
            _ = counters.TryGetValue(id, out var counter);
            var total = counter?.Bytes ?? 0;
            _ = currentPlugins.TryGetValue(id, out var info);
            owners.Add(new OwnerInfo(
                id,
                info != null,
                total,
                Math.Max(total - baseline.Bytes.GetValueOrDefault(id), 0) / seconds,
                counter?.Samples ?? 0,
                counter?.Types.OrderByDescending(t => t.Value).Take(5).Select(t => (t.Key, t.Value)).ToList() ?? [],
                info?.Assemblies ?? [],
                info?.Types ?? 0));
        }

        return new Snapshot(running, error, TimeSpan.FromSeconds(seconds),
            Math.Max(GC.GetTotalAllocatedBytes(false) - baseline.ProcessBytes, 0) / seconds, owners);
    }

    private Sample TakeSample() =>
        new(Stopwatch.GetTimestamp(), GC.GetTotalAllocatedBytes(false), counters.ToDictionary(c => c.Key, c => Volatile.Read(ref c.Value.Bytes)));

    private async Task SampleLoop( CancellationToken token )
    {
        using var timer = new PeriodicTimer(interval);
        try
        {
            while (await timer.WaitForNextTickAsync(token))
            {
                samples = [.. samples.TakeLast(WindowSamples - 1), TakeSample()];
            }
        }
        catch (OperationCanceledException) { }
    }

    private void Read( CancellationToken token )
    {
        EventPipeSession? newSession = null;
        try
        {
            newSession = new DiagnosticsClient(Environment.ProcessId).StartEventPipeSession(
                new EventPipeProvider("Microsoft-Windows-DotNETRuntime", EventLevel.Verbose, (long)ClrTraceEventParser.Keywords.GC),
                requestRundown: false,
                circularBufferMB: 8);
            bool cancelled;
            lock (gate)
            {
                cancelled = token.IsCancellationRequested;
                if (!cancelled)
                {
                    session = newSession;
                    running = true;
                }
            }

            if (cancelled)
            {
                var stopping = newSession.StopAsync(CancellationToken.None);
                newSession.EventStream.CopyTo(Stream.Null);
                stopping.Wait();
                return;
            }

            using var source = new EventPipeEventSource(newSession.EventStream);
            source.Clr.GCAllocationTick += OnAllocationTick;
            _ = source.Process();
        }
        catch (Exception e)
        {
            if (!token.IsCancellationRequested) error = e.Message;
        }
        finally
        {
            lock (gate)
            {
                if (!token.IsCancellationRequested) running = false;
                if (ReferenceEquals(session, newSession)) session = null;
            }
            newSession?.Dispose();
        }
    }

    private void OnAllocationTick( Microsoft.Diagnostics.Tracing.Parsers.Clr.GCAllocationTickTraceData data )
    {
        var typeName = data.TypeName ?? "?";
        var owner = ownerOfType.TryGetValue(data.TypeID, out var plugin) ? plugin
            : typeName.StartsWith("SwiftlyS2.", StringComparison.Ordinal) ? CoreOwner
            : SharedOwner;

        var counter = counters.GetOrAdd(owner, static _ => new Counter());
        var bytes = data.AllocationAmount64;
        _ = Interlocked.Add(ref counter.Bytes, bytes);
        _ = Interlocked.Increment(ref counter.Samples);
        var key = counter.Types.Count >= MaxTypesPerOwner && !counter.Types.ContainsKey(typeName) ? OtherTypes : typeName;
        _ = counter.Types.AddOrUpdate(key, static ( _, add ) => add, static ( _, old, add ) => old + add, bytes);
    }

    private static IEnumerable<Type> GetLoadableTypes( Assembly assembly )
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.OfType<Type>();
        }
    }
}
