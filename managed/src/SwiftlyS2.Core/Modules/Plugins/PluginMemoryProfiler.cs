using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using Microsoft.Diagnostics.NETCore.Client;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;

namespace SwiftlyS2.Core.Plugins;

internal static class PluginMemoryProfiler
{
    public const string CoreOwner = "SwiftlyS2 Core";
    public const string SharedOwner = "Framework & shared";
    public const string UnattributedOwner = "Unattributed";

    public sealed record TypeSize( string Type, long Bytes, long Objects );

    public sealed record Row( string Owner, long Bytes, long Objects, IReadOnlyList<TypeSize> TopTypes );

    public sealed record Result( IReadOnlyList<Row> Rows, long TotalBytes, long TotalObjects, TimeSpan Duration );

    private sealed class HeapWalk
    {
        public readonly Dictionary<ulong, ulong> ModuleOfType = [];
        public readonly HashSet<ulong> CoreTypes = [];
        public readonly Dictionary<ulong, string> NameOfType = [];
        public readonly Dictionary<ulong, (long Bytes, long Objects)> SizeOfType = [];
        public bool SawNodes;
    }

    public static Result Measure( IReadOnlyList<(string Id, AssemblyLoadContext Context)> plugins, TimeSpan timeout )
    {
        var startedAt = Stopwatch.GetTimestamp();

        var ownerOfType = new Dictionary<ulong, string>();
        foreach (var (id, context) in plugins)
        {
            try
            {
                foreach (var assembly in context.Assemblies)
                {
                    foreach (var type in GetLoadableTypes(assembly))
                    {
                        if (!type.ContainsGenericParameters) ownerOfType[(ulong)type.TypeHandle.Value] = id;
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        var walk = new HeapWalk();
        var client = new DiagnosticsClient(Environment.ProcessId);
        using var session = client.StartEventPipeSession(
            new EventPipeProvider("Microsoft-Windows-DotNETRuntime", EventLevel.Verbose, (long)ClrTraceEventParser.Keywords.GCHeapSnapshot),
            requestRundown: false,
            circularBufferMB: 256);
        using var source = new EventPipeEventSource(session.EventStream);

        var stopRequested = 0;
        void RequestStop()
        {
            if (Interlocked.Exchange(ref stopRequested, 1) != 0) return;
            _ = Task.Run(() =>
            {
                try { session.Stop(); }
                catch (Exception) { }
            });
        }

        source.Clr.TypeBulkType += data =>
        {
            for (var i = 0; i < data.Count; i++)
            {
                var value = data.Values(i);
                walk.ModuleOfType[value.TypeID] = value.ModuleID;
                walk.NameOfType[value.TypeID] = value.TypeName ?? "?";
                if (value.TypeName.StartsWith("SwiftlyS2.", StringComparison.Ordinal)) _ = walk.CoreTypes.Add(value.TypeID);
            }
        };
        source.Clr.GCBulkNode += data =>
        {
            for (var i = 0; i < data.Count; i++)
            {
                var value = data.Values(i);
                ref var size = ref CollectionsMarshal.GetValueRefOrAddDefault(walk.SizeOfType, value.TypeID, out _);
                size.Bytes += (long)value.Size;
                size.Objects++;
            }
            walk.SawNodes = true;
        };
        source.Clr.GCStop += _ =>
        {
            if (walk.SawNodes) RequestStop();
        };

        using (new Timer(_ => RequestStop(), null, timeout, Timeout.InfiniteTimeSpan))
        {
            _ = source.Process();
        }

        var ownerOfModule = new Dictionary<ulong, string>();
        foreach (var (typeId, moduleId) in walk.ModuleOfType)
        {
            if (ownerOfType.TryGetValue(typeId, out var owner)) ownerOfModule[moduleId] = owner;
        }

        var totals = plugins.ToDictionary(p => p.Id, _ => (Bytes: 0L, Objects: 0L));
        long totalBytes = 0, totalObjects = 0;
        var typeSizes = new List<(string Owner, TypeSize Size)>();
        foreach (var (typeId, (bytes, objects)) in walk.SizeOfType)
        {
            string owner;
            if (!walk.ModuleOfType.TryGetValue(typeId, out var moduleId)) owner = UnattributedOwner;
            else if (ownerOfModule.TryGetValue(moduleId, out var pluginId)) owner = pluginId;
            else owner = walk.CoreTypes.Contains(typeId) ? CoreOwner : SharedOwner;

            ref var total = ref CollectionsMarshal.GetValueRefOrAddDefault(totals, owner, out _);
            total.Bytes += bytes;
            total.Objects += objects;
            totalBytes += bytes;
            totalObjects += objects;
            typeSizes.Add((owner, new TypeSize(walk.NameOfType.GetValueOrDefault(typeId, "?"), bytes, objects)));
        }

        var topTypes = typeSizes.GroupBy(t => t.Owner).ToDictionary(g => g.Key, g => (IReadOnlyList<TypeSize>)g.Select(t => t.Size).OrderByDescending(s => s.Bytes).Take(10).ToList());
        var rows = totals.Select(t => new Row(t.Key, t.Value.Bytes, t.Value.Objects, topTypes.GetValueOrDefault(t.Key) ?? [])).OrderByDescending(r => r.Bytes).ToList();
        return new Result(rows, totalBytes, totalObjects, Stopwatch.GetElapsedTime(startedAt));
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
