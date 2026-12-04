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

    private readonly struct DispatchSlot( uint hash, GameEventCallback[] pre, GameEventCallback[] post )
    {
        public readonly uint Hash = hash;
        public readonly GameEventCallback[] Pre = pre;
        public readonly GameEventCallback[] Post = post;
        public readonly bool Occupied = true;
    }

    private sealed class SnapshotTable( DispatchSlot[] slots, int mask )
    {
        public readonly DispatchSlot[] Slots = slots;
        public readonly int Mask = mask;
    }

    private static readonly Dictionary<uint, EventBucket> buckets = [];
    private static readonly Lock writeLock = new();
    private static volatile SnapshotTable snapshot = new(new DispatchSlot[16], 15);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int MixHash( uint h )
    {
        h ^= h >> 16;
        h *= 0x85EBCA6Bu;
        h ^= h >> 13;
        return (int)h;
    }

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
        var cap = 16;
        while (cap < buckets.Count * 2)
            cap <<= 1;

        var slots = new DispatchSlot[cap];
        var mask = cap - 1;

        foreach (var (hash, bucket) in buckets)
        {
            var idx = MixHash(hash) & mask;
            while (slots[idx].Occupied)
            {
                idx = (idx + 1) & mask;
            }
            slots[idx] = new DispatchSlot(hash, [.. bucket.Pre], [.. bucket.Post]);
        }

        snapshot = new SnapshotTable(slots, mask);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static GameEventCallback[]? FindCallbacks( uint hash, bool pre )
    {
        var table = snapshot;
        var slots = table.Slots;
        var mask = table.Mask;
        var idx = MixHash(hash) & mask;

        for (; ; )
        {
            ref readonly var slot = ref slots[idx];
            if (!slot.Occupied)
                return null;
            if (slot.Hash == hash)
                return pre ? slot.Pre : slot.Post;
            idx = (idx + 1) & mask;
        }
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
            }
        }

        return (int)(cancelOriginal ? HookResult.CancelOriginal : HookResult.Continue);
    }
}
