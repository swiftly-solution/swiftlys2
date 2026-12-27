using System.Collections.Frozen;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Misc;

namespace SwiftlyS2.Core.GameEvents;

internal static class GameEventDispatcher
{
    private const uint HookMaskPre = 1u << 0;
    private const uint HookMaskPost = 1u << 1;

    private sealed class EventBucket( string eventName )
    {
        public string EventName { get; } = eventName;
        public List<GameEventCallback> Pre { get; } = [];
        public List<GameEventCallback> Post { get; } = [];
    }

    private readonly record struct EventDispatchEntry( GameEventCallback[] Pre, GameEventCallback[] Post );

    private static readonly Dictionary<uint, EventBucket> buckets = [];
    private static readonly Lock writeLock = new();
    private static volatile FrozenDictionary<uint, EventDispatchEntry> snapshot = FrozenDictionary<uint, EventDispatchEntry>.Empty;

    internal static void Register( GameEventCallback callback )
    {
        lock (writeLock)
        {
            var isNewEvent = false;
            if (!buckets.TryGetValue(callback.EventHash, out var bucket))
            {
                bucket = new EventBucket(callback.EventName);
                buckets[callback.EventHash] = bucket;
                isNewEvent = true;
            }

            if (callback.IsPreHook)
                bucket.Pre.Add(callback);
            else
                bucket.Post.Add(callback);

            RebuildSnapshotLocked();

            if (isNewEvent)
            {
                NativeGameEvents.RegisterListener(callback.EventName);
            }

            var mask = (bucket.Pre.Count > 0 ? HookMaskPre : 0u) | (bucket.Post.Count > 0 ? HookMaskPost : 0u);
            NativeGameEvents.SetEventHookMask(callback.EventHash, mask);
        }
    }

    internal static void Unregister( GameEventCallback callback )
    {
        lock (writeLock)
        {
            if (!buckets.TryGetValue(callback.EventHash, out var bucket))
            {
                return;
            }

            var list = callback.IsPreHook ? bucket.Pre : bucket.Post;
            var removed = list.RemoveAll(other => ReferenceEquals(other, callback)) > 0;
            if (!removed)
            {
                return;
            }

            if (bucket.Pre.Count == 0 && bucket.Post.Count == 0)
            {
                _ = buckets.Remove(callback.EventHash);
                RebuildSnapshotLocked();
                NativeGameEvents.UnregisterListener(callback.EventName);
                return;
            }

            RebuildSnapshotLocked();
            var mask = (bucket.Pre.Count > 0 ? HookMaskPre : 0u) | (bucket.Post.Count > 0 ? HookMaskPost : 0u);
            NativeGameEvents.SetEventHookMask(callback.EventHash, mask);
        }
    }

    private static void RebuildSnapshotLocked()
    {
        if (buckets.Count == 0)
        {
            snapshot = FrozenDictionary<uint, EventDispatchEntry>.Empty;
            return;
        }

        snapshot = buckets.ToFrozenDictionary(
            static kv => kv.Key,
            static kv => new EventDispatchEntry([.. kv.Value.Pre], [.. kv.Value.Post]));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static GameEventCallback[]? FindCallbacks( uint hash, bool pre )
    {
        return snapshot.TryGetValue(hash, out var entry)
            ? (pre ? entry.Pre : entry.Post)
            : null;
    }

    internal static int DispatchPre( uint hash, nint pEvent, nint pDontBroadcast ) =>
        Dispatch(hash, pEvent, pDontBroadcast, pre: true);

    internal static int DispatchPost( uint hash, nint pEvent, nint pDontBroadcast ) =>
        Dispatch(hash, pEvent, pDontBroadcast, pre: false);

    private static int Dispatch( uint hash, nint pEvent, nint pDontBroadcast, bool pre )
    {
        var eventCallbacks = FindCallbacks(hash, pre);
        if (eventCallbacks is null || eventCallbacks.Length == 0)
        {
            return (int)HookResult.Continue;
        }

        var cancelOriginal = false;
        for (var i = 0; i < eventCallbacks.Length; i++)
        {
            switch (eventCallbacks[i].Invoke(pEvent, pDontBroadcast))
            {
                case HookResult.Stop:
                    return (int)HookResult.Stop;
                case HookResult.Handled:
                    return (int)HookResult.Handled;
                case HookResult.CancelOriginal:
                    cancelOriginal = true;
                    break;
                case HookResult.Continue:
                default:
                    break;
            }
        }

        return (int)(cancelOriginal ? HookResult.CancelOriginal : HookResult.Continue);
    }
}
