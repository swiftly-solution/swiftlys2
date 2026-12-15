using System.Collections.Frozen;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Events;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.NetMessages;

internal enum NetMessageHookType
{
    Server = 0,
    Client = 1,
    ServerInternal = 2
}

internal static class NetMessageDispatcher
{
    private const int CustomHudClickedId = (int)ECstrike15UserMessages.CS_UM_CustomHudClicked;

    private static readonly Dictionary<int, List<NetMessageHookCallback>>[] buckets = CreateBuckets();
    private static readonly FrozenDictionary<int, NetMessageHookCallback[]>[] snapshots = CreateInitialSnapshots();
    private static readonly Lock writeLock = new();
    private static int customHudEventRefCount;

    internal static void Initialize()
    {
    }

    internal static void AddCustomHudClickedListener()
    {
        lock (writeLock)
        {
            if (customHudEventRefCount++ == 0 && !buckets[(int)NetMessageHookType.Client].ContainsKey(CustomHudClickedId))
            {
                NativeNetMessages.RegisterMessageHook((int)NetMessageHookType.Client, CustomHudClickedId);
            }
        }
    }

    internal static void RemoveCustomHudClickedListener()
    {
        lock (writeLock)
        {
            if (customHudEventRefCount > 0 && --customHudEventRefCount == 0 && !buckets[(int)NetMessageHookType.Client].ContainsKey(CustomHudClickedId))
            {
                NativeNetMessages.UnregisterMessageHook((int)NetMessageHookType.Client, CustomHudClickedId);
            }
        }
    }

    internal static void Register( NetMessageHookCallback callback )
    {
        lock (writeLock)
        {
            var typeIdx = (int)callback.HookType;
            var map = buckets[typeIdx];
            var isNew = false;
            if (!map.TryGetValue(callback.MessageId, out var list))
            {
                list = [];
                map[callback.MessageId] = list;
                isNew = true;
            }
            list.Add(callback);
            RebuildSnapshotLocked(typeIdx);

            if (isNew && !(callback.HookType == NetMessageHookType.Client && callback.MessageId == CustomHudClickedId && customHudEventRefCount > 0))
            {
                NativeNetMessages.RegisterMessageHook(typeIdx, callback.MessageId);
            }
        }
    }

    internal static void Unregister( NetMessageHookCallback callback )
    {
        lock (writeLock)
        {
            var typeIdx = (int)callback.HookType;
            var map = buckets[typeIdx];
            if (!map.TryGetValue(callback.MessageId, out var existing))
            {
                return;
            }

            if (existing.RemoveAll(other => ReferenceEquals(other, callback)) == 0)
            {
                return;
            }

            if (existing.Count != 0)
            {
                RebuildSnapshotLocked(typeIdx);
                return;
            }

            _ = map.Remove(callback.MessageId);
            RebuildSnapshotLocked(typeIdx);

            if (callback.HookType == NetMessageHookType.Client && callback.MessageId == CustomHudClickedId && customHudEventRefCount > 0)
            {
                return;
            }

            NativeNetMessages.UnregisterMessageHook(typeIdx, callback.MessageId);
        }
    }

    private static void RebuildSnapshotLocked( int typeIdx )
    {
        var map = buckets[typeIdx];
        var next = map.Count == 0
            ? FrozenDictionary<int, NetMessageHookCallback[]>.Empty
            : map.ToFrozenDictionary(static kv => kv.Key, static kv => kv.Value.ToArray());

        Volatile.Write(ref snapshots[typeIdx], next);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static NetMessageHookCallback[]? FindCallbacks( NetMessageHookType type, int msgId )
    {
        return Volatile.Read(ref snapshots[(int)type]).TryGetValue(msgId, out var callbacks)
            ? callbacks
            : null;
    }

    internal static int DispatchClientMessage( int playerId, int msgId, nint pMessage )
    {
        var result = (int)HookResult.Continue;
        var messageCallbacks = FindCallbacks(NetMessageHookType.Client, msgId);
        if (messageCallbacks is not null)
        {
            var cancelOriginal = false;
            for (var i = 0; i < messageCallbacks.Length; i++)
            {
                switch (messageCallbacks[i].InvokeAsClient(playerId, pMessage))
                {
                    case HookResult.Stop:
                        return (int)HookResult.Stop;
                    case HookResult.Handled:
                        result = (int)HookResult.Handled;
                        goto DoneClient;
                    case HookResult.CancelOriginal:
                        cancelOriginal = true;
                        break;
                }
            }
            if (cancelOriginal) result = (int)HookResult.CancelOriginal;
        }

    DoneClient:
        if (result == (int)HookResult.Continue && msgId == CustomHudClickedId)
        {
            EventPublisher.InvokeOnCustomHudClicked(playerId, pMessage);
        }

        return result;
    }

    internal static int DispatchServerMessage( nint pPlayerMask, int msgId, nint pMessage )
    {
        var messageCallbacks = FindCallbacks(NetMessageHookType.Server, msgId);
        if (messageCallbacks is null)
        {
            return (int)HookResult.Continue;
        }

        var cancelOriginal = false;
        for (var i = 0; i < messageCallbacks.Length; i++)
        {
            switch (messageCallbacks[i].InvokeAsServer(pPlayerMask, pMessage))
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

    internal static int DispatchServerInternalMessage( int playerId, int msgId, nint pMessage )
    {
        var messageCallbacks = FindCallbacks(NetMessageHookType.ServerInternal, msgId);
        if (messageCallbacks is null)
        {
            return (int)HookResult.Continue;
        }

        var cancelOriginal = false;
        for (var i = 0; i < messageCallbacks.Length; i++)
        {
            switch (messageCallbacks[i].InvokeAsServerInternal(playerId, pMessage))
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

    private static Dictionary<int, List<NetMessageHookCallback>>[] CreateBuckets()
    {
        var maps = new Dictionary<int, List<NetMessageHookCallback>>[Enum.GetValues<NetMessageHookType>().Length];
        for (var i = 0; i < maps.Length; i++)
        {
            maps[i] = [];
        }

        return maps;
    }

    private static FrozenDictionary<int, NetMessageHookCallback[]>[] CreateInitialSnapshots()
    {
        var tables = new FrozenDictionary<int, NetMessageHookCallback[]>[Enum.GetValues<NetMessageHookType>().Length];
        Array.Fill(tables, FrozenDictionary<int, NetMessageHookCallback[]>.Empty);
        return tables;
    }
}
