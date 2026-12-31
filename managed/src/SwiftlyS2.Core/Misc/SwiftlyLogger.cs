using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace SwiftlyS2.Core.Misc;

internal class SwiftlyLoggerProvider( string contextName ) : ILoggerProvider
{
    public ILogger CreateLogger( string categoryName ) => new SwiftlyLogger(categoryName, contextName);
    public void Dispose() { }
}

internal class SwiftlyLogger( string categoryName, string contextName ) : ILogger
{
    private const int MaxQueueCapacity = 4096;
    private const int ShutdownDrainBudgetMs = 2000;
    private const int LogConsoleWidth = 13337;
    private const int ExceptionConsoleWidth = 200;
    private const int FixedConsoleHeight = 1000;

    private static readonly LogLevel MinLogLevel = GlobalState.MinLogLevel;
    private static readonly Dictionary<LogLevel, (string Text, string Color)> LogLevelConfig = new() {
        [LogLevel.Trace] = ("Debug", "grey42"),
        [LogLevel.Debug] = ("Debug", "grey42"),
        [LogLevel.Information] = ("Information", "silver"),
        [LogLevel.Warning] = ("Warning", "yellow1"),
        [LogLevel.Error] = ("Error", "red3"),
        [LogLevel.Critical] = ("Critical", "red3")
    };
    private static readonly bool HideLogInConsole = GlobalState.HideLogInConsole;

    private static readonly ConcurrentQueue<ConsoleLogItem> _queue = new();
    private static TextWriter? _outputWriter;
    private static IAnsiConsole? _logConsole;
    private static IAnsiConsole? _exceptionConsole;
    private static Capabilities? _capabilities;
    private static AutoResetEvent? _wakeEvent;
    private static Thread? _consumerThread;
    private static int _accepting;
    private static int _inFlightProducers;
    private static int _queuedCount;
    private static int _signaled;
    private static bool _completed;
    private static long _drainDeadlineTicks;
    private static int _shutdownStarted;

    private readonly bool _showInConsole = !HideLogInConsole || categoryName.Contains("Core") || categoryName.Contains("Shared");

    internal static void Initialize( TextWriter outputWriter, Capabilities liveCapabilities )
    {
        _outputWriter = outputWriter;
        _capabilities = liveCapabilities;
        _logConsole = CreateIsolatedConsole(outputWriter, LogConsoleWidth);
        _exceptionConsole = CreateIsolatedConsole(outputWriter, ExceptionConsoleWidth);

        _wakeEvent = new AutoResetEvent(false);
        _ = Interlocked.Exchange(ref _shutdownStarted, 0);
        _ = Interlocked.Exchange(ref _signaled, 0);
        _ = Interlocked.Exchange(ref _queuedCount, 0);
        Volatile.Write(ref _drainDeadlineTicks, 0);
        Volatile.Write(ref _completed, false);
        Volatile.Write(ref _accepting, 1);

        _consumerThread = new Thread(ConsumeLoop) {
            IsBackground = true,
            Name = "SwiftlyLogger.Console"
        };
        _consumerThread.Start();
    }

    internal static void Shutdown()
    {
        if (Interlocked.Exchange(ref _shutdownStarted, 1) != 0)
            return;

        _ = Interlocked.Exchange(ref _accepting, 0);

        var sw = new SpinWait();
        while (Volatile.Read(ref _inFlightProducers) > 0)
        {
            sw.SpinOnce();
        }

        var budgetTicks = (long)(ShutdownDrainBudgetMs * (Stopwatch.Frequency / 1000.0));
        Volatile.Write(ref _drainDeadlineTicks, Stopwatch.GetTimestamp() + budgetTicks);
        Volatile.Write(ref _completed, true);
        _ = _wakeEvent?.Set();

        var thread = _consumerThread;
        if (thread is not null && thread != Thread.CurrentThread)
        {
            thread.Join();
        }

        _wakeEvent?.Dispose();
        _wakeEvent = null;
        _consumerThread = null;
    }

    public IDisposable BeginScope<TState>( TState state ) where TState : notnull => NullScope.Instance;

    public bool IsEnabled( LogLevel logLevel ) => logLevel != LogLevel.None && logLevel >= MinLogLevel;

    public void Log<TState>( LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter )
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        var timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        var (levelText, color) = LogLevelConfig.TryGetValue(logLevel, out var config) ? config : ("Unknown", "grey42");
        var eventIdText = eventId.Id != 0 ? $"[{eventId.Id}]" : string.Empty;

        // Snapshot formatted message synchronously once on the calling thread so mutable state never escapes.
        var message = formatter(state, exception) ?? state?.ToString();
        if (!string.IsNullOrEmpty(message) && FileLogger.IsEnabled)
        {
            FileLogger.Log(contextName, $"{contextName} | {timestamp} | {levelText} | {categoryName}{eventIdText} | {message}");
        }

        if (exception != null)
        {
            FileLogger.LogException(contextName, exception, exception.Message);
        }

        if (!_showInConsole && exception == null)
        {
            return;
        }

        // Visible Critical (or rare non-ANSI exception where Legacy backend mutates System.Console colors) renders synchronously.
        if (logLevel == LogLevel.Critical || (exception != null && _capabilities?.Ansi != true))
        {
            RenderSync(_showInConsole, timestamp, levelText, color, eventIdText, message, exception);
            return;
        }

        var renderedException = exception != null ? PreRenderExceptionAnsi(exception) : null;

        var item = new ConsoleLogItem(
            contextName,
            timestamp,
            levelText,
            color,
            categoryName,
            eventIdText,
            message,
            _showInConsole,
            renderedException);

        TryEnqueueConsole(item);
    }

    private static void TryEnqueueConsole( in ConsoleLogItem item )
    {
        if (Volatile.Read(ref _accepting) == 0)
            return;

        _ = Interlocked.Increment(ref _inFlightProducers);
        try
        {
            if (Volatile.Read(ref _accepting) == 0)
                return;

            if (Interlocked.Increment(ref _queuedCount) > MaxQueueCapacity)
            {
                _ = Interlocked.Decrement(ref _queuedCount);
                return;
            }

            _queue.Enqueue(item);
            if (Interlocked.Exchange(ref _signaled, 1) == 0)
            {
                _ = _wakeEvent?.Set();
            }
        }
        finally
        {
            _ = Interlocked.Decrement(ref _inFlightProducers);
        }
    }

    private static void ConsumeLoop()
    {
        var wake = _wakeEvent!;
        while (true)
        {
            _ = wake.WaitOne();
            _ = Interlocked.Exchange(ref _signaled, 0);
            var lastBatch = Volatile.Read(ref _completed);

            while (_queue.TryDequeue(out var item))
            {
                _ = Interlocked.Decrement(ref _queuedCount);

                var deadline = Volatile.Read(ref _drainDeadlineTicks);
                if (deadline != 0 && Stopwatch.GetTimestamp() >= deadline)
                {
                    continue;
                }

                try
                {
                    RenderItem(item);
                }
                catch
                {
                    // Isolate single-entry render failures so the consumer thread keeps draining.
                }
            }

            if (lastBatch)
                break;
        }
    }

    private void RenderSync( bool showHeaderAndBody, string timestamp, string levelText, string color, string eventIdText, string? message, Exception? exception )
    {
        if (Volatile.Read(ref _accepting) == 0 || _outputWriter is not { } syncPoint)
            return;

        // Share the unified SyncTextWriter monitor with Console.Out/Error and CloseRedirector to keep a single lock order.
        lock (syncPoint)
        {
            if (Volatile.Read(ref _accepting) == 0)
                return;

            if (showHeaderAndBody && _logConsole is { } logConsole)
            {
                RenderHeaderAndBody(logConsole, contextName, timestamp, levelText, color, categoryName, eventIdText, message);
            }

            if (exception != null && _exceptionConsole is { } exceptionConsole)
            {
                exceptionConsole.WriteException(exception);
            }
        }
    }

    private static void RenderItem( in ConsoleLogItem item )
    {
        if (_outputWriter is not { } syncPoint)
            return;

        lock (syncPoint)
        {
            if (item.ShowHeaderAndBody && _logConsole is { } logConsole)
            {
                RenderHeaderAndBody(logConsole, item.ContextName, item.Timestamp, item.LevelText, item.Color, item.CategoryName, item.EventIdText, item.Message);
            }

            if (!string.IsNullOrEmpty(item.RenderedException))
            {
                syncPoint.Write(item.RenderedException);
            }
        }
    }

    private static void RenderHeaderAndBody(
        IAnsiConsole console,
        string ctxName,
        string timestamp,
        string levelText,
        string color,
        string catName,
        string eventIdText,
        string? message )
    {
        console.MarkupLineInterpolated($"[lightsteelblue1 bold]{ctxName}[/] [lightsteelblue]|[/] [grey42]{timestamp}[/] [lightsteelblue]|[/] [{color}]{levelText}[/] [lightsteelblue]|[/] [lightsteelblue]{catName}{eventIdText}[/]");

        if (!string.IsNullOrEmpty(message))
        {
            var lines = message.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                console.MarkupLineInterpolated($"[lightsteelblue1 bold]{ctxName}[/] [lightsteelblue]|[/] [grey85]{line}[/]");
            }
        }
    }

    private static string PreRenderExceptionAnsi( Exception exception )
    {
        using var capture = new StringWriter();
        CreateIsolatedConsole(capture, ExceptionConsoleWidth).WriteException(exception);
        return capture.ToString();
    }

    private static IAnsiConsole CreateIsolatedConsole( TextWriter writer, int width )
    {
        var caps = _capabilities;
        var console = AnsiConsole.Create(new AnsiConsoleSettings {
            Out = new AnsiConsoleOutput(writer),
            Ansi = caps is null ? AnsiSupport.Detect : (caps.Ansi ? AnsiSupport.Yes : AnsiSupport.No),
            ColorSystem = caps?.ColorSystem switch {
                ColorSystem.NoColors => ColorSystemSupport.NoColors,
                ColorSystem.Legacy => ColorSystemSupport.Legacy,
                ColorSystem.Standard => ColorSystemSupport.Standard,
                ColorSystem.EightBit => ColorSystemSupport.EightBit,
                ColorSystem.TrueColor => ColorSystemSupport.TrueColor,
                _ => ColorSystemSupport.Detect
            },
            Interactive = caps is null ? InteractionSupport.Detect : (caps.Interactive ? InteractionSupport.Yes : InteractionSupport.No)
        });
        console.Profile.Width = width;
        console.Profile.Height = FixedConsoleHeight;
        if (caps is not null)
        {
            console.Profile.Capabilities.Unicode = caps.Unicode;
            console.Profile.Capabilities.Links = caps.Links;
        }
        return console;
    }

    private readonly record struct ConsoleLogItem(
        string ContextName,
        string Timestamp,
        string LevelText,
        string Color,
        string CategoryName,
        string EventIdText,
        string? Message,
        bool ShowHeaderAndBody,
        string? RenderedException);

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();
        public void Dispose() { }
    }
}
