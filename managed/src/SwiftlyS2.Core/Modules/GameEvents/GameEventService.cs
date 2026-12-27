using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Players;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Core.Services;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.Profiler;

namespace SwiftlyS2.Core.GameEvents;

internal class GameEventService : IGameEventService, IDisposable
{
    private static class EventObjectCache<T> where T : IGameEvent<T>
    {
        public static readonly string EventName = T.GetName();

        [ThreadStatic]
        public static T? CachedEvent;

        [ThreadStatic]
        public static GameEventAccessor? CachedAccessor;

        [ThreadStatic]
        public static bool InUse;
    }
    private ILoggerFactory _LoggerFactory { get; init; }
    private CoreContext _Context { get; init; }
    private IContextedProfilerService _Profiler { get; init; }

    public GameEventService( ILoggerFactory loggerFactory, CoreContext context, IContextedProfilerService profiler )
    {
        _LoggerFactory = loggerFactory;
        _Context = context;
        _Profiler = profiler;
    }

    private readonly List<GameEventCallback> _callbacks = [];
    private readonly Lock _lock = new();

    public Guid HookPre<T>( IGameEventService.GameEventHandler<T> callback ) where T : IGameEvent<T> =>
        AddCallback(new GameEventCallback<T>(callback, true, _LoggerFactory, _Profiler, _Context));

    public Guid HookPost<T>( IGameEventService.GameEventHandler<T> callback ) where T : IGameEvent<T> =>
        AddCallback(new GameEventCallback<T>(callback, false, _LoggerFactory, _Profiler, _Context));

    public void Unhook( Guid guid ) => RemoveCallbacks(callback => callback.Guid == guid);

    public void UnhookPre<T>() where T : IGameEvent<T> =>
        RemoveCallbacks(callback => callback.IsPreHook && callback is GameEventCallback<T>);

    public void UnhookPost<T>() where T : IGameEvent<T> =>
        RemoveCallbacks(callback => !callback.IsPreHook && callback is GameEventCallback<T>);

    private Guid AddCallback( GameEventCallback callback )
    {
        lock (_lock)
        {
            _callbacks.Add(callback);
            GameEventDispatcher.Register(callback);
        }

        return callback.Guid;
    }

    private void RemoveCallbacks( Predicate<GameEventCallback> match )
    {
        lock (_lock)
        {
            foreach (var callback in _callbacks.FindAll(match))
            {
                GameEventDispatcher.Unregister(callback);
            }

            _ = _callbacks.RemoveAll(match);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong BuildRealPlayersMask()
    {
        var players = PlayerManagerService.ActivePlayers;
        ulong mask = 0;
        for (var i = 0; i < players.Length; i++)
        {
            var player = players[i];
            if (!player.IsFakeClient)
            {
                var slot = (uint)player.Slot;
                if (slot < 64u)
                {
                    mask |= 1UL << (int)slot;
                }
            }
        }
        return mask;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ConfigureEventObject<T>( nint handle, Action<T> configureEvent ) where T : IGameEvent<T>
    {
        if (!EventObjectCache<T>.InUse)
        {
            var cachedEvent = EventObjectCache<T>.CachedEvent;
            var cachedAccessor = EventObjectCache<T>.CachedAccessor;
            if (cachedAccessor is null)
            {
                cachedEvent = T.Create(0);
                cachedAccessor = (GameEventAccessor)cachedEvent.Accessor;
                EventObjectCache<T>.CachedEvent = cachedEvent;
                EventObjectCache<T>.CachedAccessor = cachedAccessor;
            }

            EventObjectCache<T>.InUse = true;
            cachedAccessor.Attach(handle, false);
            try
            {
                configureEvent(cachedEvent!);
            }
            finally
            {
                cachedAccessor.Dispose();
                EventObjectCache<T>.InUse = false;
            }
            return;
        }

        ConfigureEventObjectReentrant(handle, configureEvent);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ConfigureEventObjectReentrant<T>( nint handle, Action<T> configureEvent ) where T : IGameEvent<T>
    {
        var eventObj = T.Create(0);
        var accessor = (GameEventAccessor)eventObj.Accessor;
        accessor.Attach(handle, false);
        try
        {
            configureEvent(eventObj);
        }
        finally
        {
            accessor.Dispose();
        }
    }

    public void Fire<T>() where T : IGameEvent<T>
    {
        var mask = BuildRealPlayersMask();
        if (mask == 0)
        {
            return;
        }

        var handle = NativeGameEvents.CreateEvent(EventObjectCache<T>.EventName);
        if (handle == 0)
        {
            return;
        }

        try
        {
            NativeGameEvents.FireEventToClients(handle, mask);
        }
        finally
        {
            NativeGameEvents.FreeEvent(handle);
        }
    }

    public void Fire<T>( Action<T> configureEvent ) where T : IGameEvent<T>
    {
        var handle = NativeGameEvents.CreateEvent(EventObjectCache<T>.EventName);
        if (handle == 0)
        {
            return;
        }

        try
        {
            ConfigureEventObject(handle, configureEvent);
            var mask = BuildRealPlayersMask();
            if (mask != 0)
            {
                NativeGameEvents.FireEventToClients(handle, mask);
            }
        }
        finally
        {
            NativeGameEvents.FreeEvent(handle);
        }
    }

    public Task FireAsync<T>() where T : IGameEvent<T>
    {
        return SchedulerManager.QueueOrNow(this, static s => s.Fire<T>());
    }

    public Task FireAsync<T>( Action<T> configureEvent ) where T : IGameEvent<T>
    {
        return SchedulerManager.QueueOrNow((self: this, configureEvent), static s => s.self.Fire(s.configureEvent));
    }

    public void FireToPlayer<T>( int slot ) where T : IGameEvent<T>
    {
        var handle = NativeGameEvents.CreateEvent(EventObjectCache<T>.EventName);
        if (handle == 0)
        {
            return;
        }

        try
        {
            NativeGameEvents.FireEventToClient(handle, slot);
        }
        finally
        {
            NativeGameEvents.FreeEvent(handle);
        }
    }

    public void FireToPlayer<T>( int slot, Action<T> configureEvent ) where T : IGameEvent<T>
    {
        var handle = NativeGameEvents.CreateEvent(EventObjectCache<T>.EventName);
        if (handle == 0)
        {
            return;
        }

        try
        {
            ConfigureEventObject(handle, configureEvent);
            NativeGameEvents.FireEventToClient(handle, slot);
        }
        finally
        {
            NativeGameEvents.FreeEvent(handle);
        }
    }

    public Task FireToPlayerAsync<T>( int slot ) where T : IGameEvent<T>
    {
        return SchedulerManager.QueueOrNow((self: this, slot), static s => s.self.FireToPlayer<T>(s.slot));
    }

    public Task FireToPlayerAsync<T>( int slot, Action<T> configureEvent ) where T : IGameEvent<T>
    {
        return SchedulerManager.QueueOrNow((self: this, slot, configureEvent), static s => s.self.FireToPlayer(s.slot, s.configureEvent));
    }

    public void FireToServer<T>() where T : IGameEvent<T>
    {
        var handle = NativeGameEvents.CreateEvent(EventObjectCache<T>.EventName);
        if (handle == 0)
        {
            return;
        }

        NativeGameEvents.FireEvent(handle, true);
    }

    public void FireToServer<T>( Action<T> configureEvent ) where T : IGameEvent<T>
    {
        var handle = NativeGameEvents.CreateEvent(EventObjectCache<T>.EventName);
        if (handle == 0)
        {
            return;
        }

        var fired = false;
        try
        {
            ConfigureEventObject(handle, configureEvent);
            fired = true;
            NativeGameEvents.FireEvent(handle, true);
        }
        finally
        {
            if (!fired)
            {
                NativeGameEvents.FreeEvent(handle);
            }
        }
    }

    public Task FireToServerAsync<T>() where T : IGameEvent<T>
    {
        return SchedulerManager.QueueOrNow(this, static s => s.FireToServer<T>());
    }

    public Task FireToServerAsync<T>( Action<T> configureEvent ) where T : IGameEvent<T>
    {
        return SchedulerManager.QueueOrNow((self: this, configureEvent), static s => s.self.FireToServer(s.configureEvent));
    }

    public bool IsListeningToEvent( int slot, string eventName )
    {
        return NativeGameEvents.IsPlayerListeningToEventName(slot, eventName);
    }

    public bool IsListeningToEvent<T>( int slot ) where T : IGameEvent<T>
    {
        return IsListeningToEvent(slot, T.GetName());
    }

    public void Dispose()
    {
        RemoveCallbacks(static _ => true);
    }
}
