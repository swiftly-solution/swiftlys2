using System.Collections.Concurrent;

namespace SwiftlyS2.Core.Misc;

internal static class FileLogger
{
    private const string CoreSource = "SwiftlyS2";
    private static StreamWriter? _fileStream;
    private static readonly ConcurrentQueue<(string Source, string Line)> _queue = new();
    private static readonly Dictionary<string, StreamWriter> _pluginStreams = new();
    private static Lock _lock = new();
    private static int _accepting;
    private static int _disposed;
    private static Thread? _flushThread;
    private static ManualResetEventSlim? _stopEvent;
    private static string _logDirectory = string.Empty;
    private static DateTime _currentDate;

    internal static bool IsEnabled => Volatile.Read(ref _accepting) != 0;

    public static void Initialize( string basePath )
    {
        if (!GlobalState.ManagedLogEnabled)
            return;

        var intervalMs = GlobalState.ManagedLogIntervalMs;

        _logDirectory = Path.Combine(basePath, "managed");
        if (!Directory.Exists(_logDirectory))
            _ = Directory.CreateDirectory(_logDirectory);

        _currentDate = DateTime.Now;
        _fileStream = OpenWriter(CoreSource, _currentDate);

        var stopEvent = new ManualResetEventSlim(false);
        _stopEvent = stopEvent;
        _ = Interlocked.Exchange(ref _disposed, 0);
        Volatile.Write(ref _accepting, 1);

        _flushThread = new Thread(() =>
        {
            while (!stopEvent.Wait(intervalMs))
            {
                RollDateIfNeeded();
                Flush();
            }
        }) {
            IsBackground = true,
            Name = "FileLogger.Flush"
        };
        _flushThread.Start();
    }

    private static void RollDateIfNeeded()
    {
        if (_fileStream == null) return;
        var now = DateTime.Now;
        if (now.Date == _currentDate.Date) return;
        lock (_lock)
        {
            if (_fileStream == null || now.Date == _currentDate.Date) return;
            _fileStream.Flush();
            _fileStream.Dispose();
            ClosePluginStreams();
            _currentDate = now;
            _fileStream = OpenWriter(CoreSource, now);
        }
    }

    public static void Log( string source, string message )
    {
        if (Volatile.Read(ref _accepting) == 0) return;
        _queue.Enqueue((source, message));
    }

    public static void LogException( string source, Exception exception, string message )
    {
        if (Volatile.Read(ref _accepting) == 0) return;
        _queue.Enqueue((source, message));
        _queue.Enqueue((source, exception.Message));
        _queue.Enqueue((source, exception.StackTrace ?? string.Empty));
    }

    public static void Flush()
    {
        if (_fileStream == null || _queue.IsEmpty) return;
        lock (_lock)
        {
            if (_fileStream == null) return;
            while (_queue.TryDequeue(out var entry))
                GetWriter(entry.Source).WriteLine(entry.Line);
            _fileStream.Flush();
            foreach (var writer in _pluginStreams.Values) writer.Flush();
        }
    }

    private static StreamWriter GetWriter( string source )
    {
        if (source == CoreSource) return _fileStream!;
        if (!_pluginStreams.TryGetValue(source, out var writer))
        {
            writer = OpenWriter(source, DateTime.Now);
            _pluginStreams[source] = writer;
        }
        return writer;
    }

    private static StreamWriter OpenWriter( string source, DateTime date )
    {
        var folder = Directory.CreateDirectory(Path.Combine(_logDirectory, string.Join('_', source.Split(Path.GetInvalidFileNameChars()))));
        return new StreamWriter(Path.Combine(folder.FullName, $"{date:yyyy-MM-dd_HH-mm-ss}.log"), append: true);
    }

    private static void ClosePluginStreams()
    {
        foreach (var writer in _pluginStreams.Values) writer.Dispose();
        _pluginStreams.Clear();
    }

    public static void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        _ = Interlocked.Exchange(ref _accepting, 0);
        _stopEvent?.Set();

        var thread = _flushThread;
        if (thread != null && thread != Thread.CurrentThread)
        {
            thread.Join();
        }

        if (_fileStream != null)
        {
            RollDateIfNeeded();
            Flush();
        }

        lock (_lock)
        {
            _fileStream?.Dispose();
            _fileStream = null;
            ClosePluginStreams();
        }

        _stopEvent?.Dispose();
        _stopEvent = null;
        _flushThread = null;
    }
}
