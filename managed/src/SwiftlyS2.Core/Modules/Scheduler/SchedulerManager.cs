using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Spectre.Console;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Scheduler;

namespace SwiftlyS2.Core.Scheduler;

internal class Timer
{
    public TimerContext Context { get; set; } = new();
    public required Func<TimerContext, TimerStep> Task { get; set; }
    public required CancellationTokenSource CancellationTokenSource { get; set; }
    public CancellationToken OwnerToken { get; set; }
}

internal static class SchedulerManager
{
    private static readonly Lock _lock = new();
    private static long _currentTick = 0;
    private static long _currentTimeMs = 0;
    private static volatile bool _hasTickScheduleWork;
    private static volatile bool _hasWorldUpdateWork;

    private static readonly ConcurrentQueue<Action> _asyncOnTickTaskQueue = [];
    private static readonly ConcurrentQueue<Action> _asyncOnWorldUpdateTaskQueue = [];

    // Min-heap keyed by DueTick
    private static readonly PriorityQueue<Timer, long> _timerQueue = new();
    private static readonly PriorityQueue<Timer, long> _timerQueueMs = new();

    // Next-tick tasks keyed by guid so services can remove them before they run
    private static List<(Action action, CancellationToken ownerToken)> _nextTickTasks = [];

    private static List<(Action action, CancellationToken ownerToken)> _nextWorldUpdateTasks = [];

    private static List<(Action action, CancellationToken ownerToken)> nextTickActions = [];
    private static List<(Action action, CancellationToken ownerToken)> nextTickSwap = [];
    private static List<Timer> dueTimers = [];
    private static List<(Action action, CancellationToken ownerToken)> nextWorldUpdateActions = [];
    private static List<(Action action, CancellationToken ownerToken)> nextWorldUpdateSwap = [];

    public static void OnWorldUpdate()
    {
        if (!_asyncOnWorldUpdateTaskQueue.IsEmpty)
        {
            ExecuteOnWorldUpdateAsyncTasks();
        }

        if (_hasWorldUpdateWork)
        {
            ExecuteOnWorldUpdateTimers();
        }
    }

    private static void ExecuteOnWorldUpdateAsyncTasks()
    {
        var batchCount = _asyncOnWorldUpdateTaskQueue.Count;
        while (batchCount > 0 && _asyncOnWorldUpdateTaskQueue.TryDequeue(out var task))
        {
            batchCount--;
            try
            {
                task();
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }
    }

    private static void ExecuteOnWorldUpdateTimers()
    {
        lock (_lock)
        {
            (nextWorldUpdateActions, _nextWorldUpdateTasks) = (_nextWorldUpdateTasks, nextWorldUpdateSwap);
            _hasWorldUpdateWork = false;
        }

        if (nextWorldUpdateActions.Count > 0)
        {
            foreach (var tuple in nextWorldUpdateActions)
            {
                if (tuple.ownerToken.IsCancellationRequested) continue;
                try
                {
                    tuple.action();
                }
                catch (Exception ex)
                {
                    AnsiConsole.WriteException(ex);
                }
            }
        }

        nextWorldUpdateActions.Clear();
        nextWorldUpdateSwap = nextWorldUpdateActions;
    }


    public static void OnTick()
    {
        if (!_asyncOnTickTaskQueue.IsEmpty)
        {
            _currentTimeMs = Environment.TickCount64;
            ExecuteOnTickAsyncTasks();
        }

        if (!_hasTickScheduleWork)
        {
            _currentTick++;
            return;
        }

        _currentTimeMs = Environment.TickCount64;
        ExecuteOnTickTimers();
    }

    private static void ExecuteOnTickAsyncTasks()
    {
        var batchCount = _asyncOnTickTaskQueue.Count;
        while (batchCount > 0 && _asyncOnTickTaskQueue.TryDequeue(out var task))
        {
            batchCount--;
            try
            {
                task();
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }
    }

    private static void ExecuteOnTickTimers()
    {
        lock (_lock)
        {
            _currentTick++;

            // Drain next-tick tasks
            (nextTickActions, _nextTickTasks) = (_nextTickTasks, nextTickSwap);

            // Pop all due timers from the heap
            while (_timerQueue.Count > 0)
            {
                if (!_timerQueue.TryPeek(out var timer, out var due)) break;
                if (due > _currentTick) break;
                _ = _timerQueue.Dequeue();

                // Skip canceled/owner-disposed timers
                if (timer.CancellationTokenSource.IsCancellationRequested || timer.OwnerToken.IsCancellationRequested)
                {
                    continue;
                }

                dueTimers.Add(timer);
            }

            while (_timerQueueMs.Count > 0)
            {
                if (!_timerQueueMs.TryPeek(out var timer, out var due)) break;
                if (due > _currentTimeMs) break;
                _ = _timerQueueMs.Dequeue();

                // Skip canceled/owner-disposed timers
                if (timer.CancellationTokenSource.IsCancellationRequested || timer.OwnerToken.IsCancellationRequested)
                {
                    continue;
                }

                dueTimers.Add(timer);
            }

            if (_nextTickTasks.Count == 0 && _timerQueue.Count == 0 && _timerQueueMs.Count == 0 && dueTimers.Count == 0)
            {
                _hasTickScheduleWork = false;
            }
        }

        // Execute next-tick actions outside the lock
        if (nextTickActions.Count > 0)
        {
            foreach (var tuple in nextTickActions)
            {
                if (tuple.ownerToken.IsCancellationRequested) continue;
                try
                {
                    tuple.action();
                }
                catch (Exception ex)
                {
                    AnsiConsole.WriteException(ex);
                }
            }
        }

        nextTickActions.Clear();
        nextTickSwap = nextTickActions;

        // Execute due timers outside the lock and reschedule if repeating
        if (dueTimers.Count > 0)
        {
            foreach (var timer in dueTimers)
            {
                // Next-tick actions or earlier timers in this batch may have cancelled it after it was collected.
                if (timer.CancellationTokenSource.IsCancellationRequested || timer.OwnerToken.IsCancellationRequested) continue;

                try
                {
                    ExecuteTimer(timer);
                }
                catch (Exception ex)
                {
                    AnsiConsole.WriteException(ex);
                }
            }

            dueTimers.Clear();
        }
    }

    private static void ExecuteTimer( in Timer timer )
    {
        var step = timer.Task(timer.Context);

        switch (step)
        {
            case TimerStep.SpinStep:
                timer.Context.IncrementExecutionCount();
                timer.Context.ExpectedNextTimeMs = _currentTimeMs;
                lock (_lock)
                {
                    _timerQueue.Enqueue(timer, _currentTick);
                    _hasTickScheduleWork = true;
                }
                break;
            case TimerStep.WaitForTicksStep(var ticks):
                timer.Context.IncrementExecutionCount();
                timer.Context.ExpectedNextTimeMs = _currentTimeMs;
                lock (_lock)
                {
                    _timerQueue.Enqueue(timer, _currentTick + ticks);
                    _hasTickScheduleWork = true;
                }
                break;
            case TimerStep.WaitForMillisecondsStep(var milliseconds):
                timer.Context.IncrementExecutionCount();
                timer.Context.ExpectedNextTimeMs += milliseconds;
                lock (_lock)
                {
                    _timerQueueMs.Enqueue(timer, timer.Context.ExpectedNextTimeMs);
                    _hasTickScheduleWork = true;
                }
                break;
            case TimerStep.StopStep:
                if (timer.CancellationTokenSource.IsCancellationRequested) break;
                timer.CancellationTokenSource.Cancel();
                break;
            default:
                break;
        }
    }

    public static void NextTick( Action task, CancellationToken ownerToken )
    {
        lock (_lock)
        {
            _nextTickTasks.Add((task, ownerToken));
            _hasTickScheduleWork = true;
        }
    }

    public static void NextWorldUpdate( Action task, CancellationToken ownerToken )
    {
        lock (_lock)
        {
            _nextWorldUpdateTasks.Add((task, ownerToken));
            _hasWorldUpdateWork = true;
        }
    }

    public static CancellationTokenSource AddTimer( Func<TimerContext, TimerStep> task, CancellationToken ownerToken )
    {

        var cancellationTokenSource = new CancellationTokenSource();

        var _ = NextTickAsync(() =>
        {
            var timer = new Timer {
                Task = task,
                CancellationTokenSource = cancellationTokenSource,
                OwnerToken = ownerToken,
            };
            ExecuteTimer(timer);
        });

        return cancellationTokenSource;
    }

    public static Task NextTickAsync()
    {
        var tcs = new TaskCompletionSource<bool>();

        _asyncOnTickTaskQueue.Enqueue(() =>
        {
            try
            {
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }

    public static Task NextWorldUpdateAsync()
    {
        var tcs = new TaskCompletionSource<bool>();

        _asyncOnWorldUpdateTaskQueue.Enqueue(() =>
        {
            try
            {
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }

    public static Task<T> NextTickAsync<T>( Func<T> task )
    {
        var tcs = new TaskCompletionSource<T>();

        _asyncOnTickTaskQueue.Enqueue(() =>
        {
            try
            {
                tcs.SetResult(task());
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }

    public static Task<T> NextWorldUpdateAsync<T>( Func<T> task )
    {
        var tcs = new TaskCompletionSource<T>();

        _asyncOnWorldUpdateTaskQueue.Enqueue(() =>
        {
            try
            {
                tcs.SetResult(task());
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }

    public static Task NextTickAsync( Action action )
    {
        var tcs = new TaskCompletionSource<bool>();

        _asyncOnTickTaskQueue.Enqueue(() =>
        {
            try
            {
                action();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }

    public static Task NextWorldUpdateAsync( Action action )
    {
        var tcs = new TaskCompletionSource<bool>();

        _asyncOnWorldUpdateTaskQueue.Enqueue(() =>
        {
            try
            {
                action();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }

    public static Task QueueOrNow<TState>( TState state, Action<TState> action, bool onWorldUpdate = false )
    {
        if (NativeBinding.IsMainThread)
        {
            action(state);
            return Task.CompletedTask;
        }

        return QueueOrNowOffThread(state, action, onWorldUpdate);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Task QueueOrNowOffThread<TState>( TState state, Action<TState> action, bool onWorldUpdate )
    {
        return onWorldUpdate ? NextWorldUpdateAsync(() => action(state)) : NextTickAsync(() => action(state));
    }

    public static Task QueueOrNow( Action action, bool onWorldUpdate = false )
    {
        if (NativeBinding.IsMainThread)
        {
            action();
            return Task.CompletedTask;
        }

        return onWorldUpdate ? NextWorldUpdateAsync(action) : NextTickAsync(action);
    }

    public static Task<TResult> QueueOrNow<TState, TResult>( TState state, Func<TState, TResult> task, bool onWorldUpdate = false )
    {
        if (NativeBinding.IsMainThread)
        {
            return Task.FromResult(task(state));
        }

        return QueueOrNowOffThread(state, task, onWorldUpdate);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Task<TResult> QueueOrNowOffThread<TState, TResult>( TState state, Func<TState, TResult> task, bool onWorldUpdate )
    {
        return onWorldUpdate ? NextWorldUpdateAsync(() => task(state)) : NextTickAsync(() => task(state));
    }

    public static Task<T> QueueOrNow<T>( Func<T> task, bool onWorldUpdate = false )
    {
        return NativeBinding.IsMainThread ? Task.FromResult(task()) : (onWorldUpdate ? NextWorldUpdateAsync(task) : NextTickAsync(task));
    }
}
