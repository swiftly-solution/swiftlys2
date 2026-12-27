using System.Collections.Concurrent;
using Spectre.Console;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Scheduler;

namespace SwiftlyS2.Core.Scheduler;

internal readonly struct Timer
{
    public TimerContext Context { get; init; }
    public required Func<TimerContext, TimerStep> Task { get; init; }
    public required CancellationTokenSource CancellationTokenSource { get; init; }
    public CancellationToken OwnerToken { get; init; }
}

internal static class SchedulerManager
{
    private static readonly Lock _lock = new();
    private static long _currentTick = 0;
    private static long _currentTimeMs = 0;
    private static volatile bool _hasTickScheduleWork;
    private static volatile bool _hasWorldUpdateWork;

    private static readonly ConcurrentQueue<IAsyncWork> _asyncOnTickTaskQueue = [];
    private static readonly ConcurrentQueue<IAsyncWork> _asyncOnWorldUpdateTaskQueue = [];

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
                task.Run();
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
                task.Run();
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

        PostNextTick((task, cancellationTokenSource, ownerToken), static s =>
        {
            var timer = new Timer {
                Context = new TimerContext(),
                Task = s.task,
                CancellationTokenSource = s.cancellationTokenSource,
                OwnerToken = s.ownerToken,
            };
            ExecuteTimer(timer);
        });

        return cancellationTokenSource;
    }

    private interface IAsyncWork
    {
        public void Run();
    }

    private sealed class AsyncWork<TState>( TState state, Action<TState> action ) : TaskCompletionSource, IAsyncWork
    {
        public void Run()
        {
            try
            {
                action(state);
            }
            catch (Exception ex)
            {
                SetException(ex);
                return;
            }

            SetResult();
        }
    }

    private sealed class AsyncWork<TState, TResult>( TState state, Func<TState, TResult> func ) : TaskCompletionSource<TResult>, IAsyncWork
    {
        public void Run()
        {
            TResult result;
            try
            {
                result = func(state);
            }
            catch (Exception ex)
            {
                SetException(ex);
                return;
            }

            SetResult(result);
        }
    }

    private sealed class PostedWork<TState>( TState state, Action<TState> action ) : IAsyncWork
    {
        public void Run() => action(state);
    }

    private static void PostNextTick<TState>( TState state, Action<TState> action )
    {
        _asyncOnTickTaskQueue.Enqueue(new PostedWork<TState>(state, action));
    }

    public static void PostOrNow<TState>( TState state, Action<TState> action )
    {
        if (NativeBinding.IsMainThread)
        {
            action(state);
            return;
        }

        PostNextTick(state, action);
    }

    public static Task NextTickAsync<TState>( TState state, Action<TState> action )
    {
        var work = new AsyncWork<TState>(state, action);
        _asyncOnTickTaskQueue.Enqueue(work);
        return work.Task;
    }

    public static Task NextWorldUpdateAsync<TState>( TState state, Action<TState> action )
    {
        var work = new AsyncWork<TState>(state, action);
        _asyncOnWorldUpdateTaskQueue.Enqueue(work);
        return work.Task;
    }

    public static Task<TResult> NextTickAsync<TState, TResult>( TState state, Func<TState, TResult> task )
    {
        var work = new AsyncWork<TState, TResult>(state, task);
        _asyncOnTickTaskQueue.Enqueue(work);
        return work.Task;
    }

    public static Task<TResult> NextWorldUpdateAsync<TState, TResult>( TState state, Func<TState, TResult> task )
    {
        var work = new AsyncWork<TState, TResult>(state, task);
        _asyncOnWorldUpdateTaskQueue.Enqueue(work);
        return work.Task;
    }

    public static Task NextTickAsync() => NextTickAsync(0, static _ => { });
    public static Task NextWorldUpdateAsync() => NextWorldUpdateAsync(0, static _ => { });
    public static Task NextTickAsync( Action action ) => NextTickAsync(action, static a => a());
    public static Task NextWorldUpdateAsync( Action action ) => NextWorldUpdateAsync(action, static a => a());
    public static Task<T> NextTickAsync<T>( Func<T> task ) => NextTickAsync(task, static f => f());
    public static Task<T> NextWorldUpdateAsync<T>( Func<T> task ) => NextWorldUpdateAsync(task, static f => f());

    public static Task QueueOrNow<TState>( TState state, Action<TState> action, bool onWorldUpdate = false )
    {
        if (NativeBinding.IsMainThread)
        {
            action(state);
            return Task.CompletedTask;
        }

        return onWorldUpdate ? NextWorldUpdateAsync(state, action) : NextTickAsync(state, action);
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
        return NativeBinding.IsMainThread
            ? Task.FromResult(task(state))
            : onWorldUpdate ? NextWorldUpdateAsync(state, task) : NextTickAsync(state, task);
    }

    public static Task<T> QueueOrNow<T>( Func<T> task, bool onWorldUpdate = false )
    {
        return NativeBinding.IsMainThread ? Task.FromResult(task()) : (onWorldUpdate ? NextWorldUpdateAsync(task) : NextTickAsync(task));
    }
}
