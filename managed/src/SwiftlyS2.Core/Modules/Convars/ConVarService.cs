using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Shared.Convars;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.Convars;

internal enum EConVarType : int
{
    EConVarType_Invalid = -1,
    EConVarType_Bool,
    EConVarType_Int16,
    EConVarType_UInt16,
    EConVarType_Int32,
    EConVarType_UInt32,
    EConVarType_Int64,
    EConVarType_UInt64,
    EConVarType_Float32,
    EConVarType_Float64,
    EConVarType_String,
    EConVarType_Color,
    EConVarType_Vector2,
    EConVarType_Vector3,
    EConVarType_Vector4,
    EConVarType_Qangle,
    EConVarType_VectorWS,
    EConVarType_MAX
};

internal static class ConVarTypes
{
    public static bool TryGet<T>( out EConVarType type )
    {
        var t = typeof(T);
        type =
            t == typeof(bool) ? EConVarType.EConVarType_Bool :
            t == typeof(short) ? EConVarType.EConVarType_Int16 :
            t == typeof(ushort) ? EConVarType.EConVarType_UInt16 :
            t == typeof(int) ? EConVarType.EConVarType_Int32 :
            t == typeof(uint) ? EConVarType.EConVarType_UInt32 :
            t == typeof(long) ? EConVarType.EConVarType_Int64 :
            t == typeof(ulong) ? EConVarType.EConVarType_UInt64 :
            t == typeof(float) ? EConVarType.EConVarType_Float32 :
            t == typeof(double) ? EConVarType.EConVarType_Float64 :
            t == typeof(string) ? EConVarType.EConVarType_String :
            t == typeof(Color) ? EConVarType.EConVarType_Color :
            t == typeof(Vector2D) ? EConVarType.EConVarType_Vector2 :
            t == typeof(Vector) ? EConVarType.EConVarType_Vector3 :
            t == typeof(Vector4D) ? EConVarType.EConVarType_Vector4 :
            t == typeof(QAngle) ? EConVarType.EConVarType_Qangle :
            t == typeof(VectorWS) ? EConVarType.EConVarType_VectorWS :
            EConVarType.EConVarType_Invalid;
        return type != EConVarType.EConVarType_Invalid;
    }
}

internal class ConVarService : IConVarService
{
    private static readonly Dictionary<(int ClientId, string Name), Queue<Action<string>>> _pendingQueries = [];
    private static readonly Lock _pendingQueriesLock = new();

    public ConVarService( INetMessageService netMessageService )
    {
        _ = netMessageService;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static unsafe nint FindConvarRef( string name, out int type, out nint valuePtr )
    {
        var localType = -1;
        nint localValuePtr = 0;
        var nativeRef = NativeConvars.FindConvarRef(name, (nint)(&localType), (nint)(&localValuePtr));
        type = localType;
        valuePtr = localValuePtr;
        return nativeRef;
    }

    public IConVar<T>? Find<T>( string name )
    {
        var nativeRef = FindConvarRef(name, out var type, out var valuePtr);
        return nativeRef == 0 ? null : new ConVar<T>(name, this, (EConVarType)type, nativeRef, valuePtr);
    }

    public IConVar? FindAsString( string name )
    {
        var nativeRef = FindConvarRef(name, out var type, out var valuePtr);
        return nativeRef == 0 ? null : new ConVar(name, this, (EConVarType)type, nativeRef, valuePtr);
    }

    public unsafe IConVar<T> Create<T>( string name, string helpMessage, T defaultValue, ConvarFlags flags = ConvarFlags.NONE )
    {
        if (NativeConvars.ExistsConvar(name))
        {
            throw new Exception($"Convar {name} already exists.");
        }

        var type = GetConVarType<T>();

        if (defaultValue is string stringValue)
        {
            CreateStringConVar(name, helpMessage, stringValue, flags);
        }
        else
        {
            NativeConvars.CreateConvar(name, (int)type, (ulong)flags, helpMessage, (nint)Unsafe.AsPointer(ref defaultValue), 0, 0);
        }

        return new ConVar<T>(name, this, type);
    }

    public unsafe IConVar<T> Create<T>( string name, string helpMessage, T defaultValue, T? minValue, T? maxValue, ConvarFlags flags = ConvarFlags.NONE ) where T : unmanaged
    {
        if (NativeConvars.ExistsConvar(name))
        {
            throw new Exception($"Convar {name} already exists.");
        }

        var type = GetConVarType<T>();

        var min = minValue.GetValueOrDefault();
        var max = maxValue.GetValueOrDefault();

        NativeConvars.CreateConvar(name, (int)type, (ulong)flags, helpMessage, (nint)(&defaultValue), minValue.HasValue ? (nint)(&min) : 0, maxValue.HasValue ? (nint)(&max) : 0);

        return new ConVar<T>(name, this, type);
    }

    public IConVar<T> CreateOrFind<T>( string name, string helpMessage, T defaultValue, ConvarFlags flags = ConvarFlags.NONE )
    {
        var nativeRef = FindConvarRef(name, out var type, out var valuePtr);
        return nativeRef != 0
            ? new ConVar<T>(name, this, (EConVarType)type, nativeRef, valuePtr)
            : Create(name, helpMessage, defaultValue, flags);
    }

    public IConVar<T> CreateOrFind<T>( string name, string helpMessage, T defaultValue, T? minValue, T? maxValue, ConvarFlags flags = ConvarFlags.NONE ) where T : unmanaged
    {
        var nativeRef = FindConvarRef(name, out var type, out var valuePtr);
        return nativeRef != 0
            ? new ConVar<T>(name, this, (EConVarType)type, nativeRef, valuePtr)
            : Create(name, helpMessage, defaultValue, minValue, maxValue, flags);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Replicate( string name, string value, ulong playerMask )
    {
        if (NativeBinding.IsMainThread)
        {
            NativeConvars.ReplicateConvar(name, value, playerMask);
            return;
        }

        ScheduleReplicate(name, value, playerMask);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ScheduleReplicate( string name, string value, ulong playerMask )
    {
        _ = SchedulerManager.QueueOrNow((name, value, playerMask), static s => NativeConvars.ReplicateConvar(s.name, s.value, s.playerMask));
    }

    public void ReplicateToClient( int clientId, string name, string value )
    {
        if ((uint)clientId >= 64u)
        {
            throw new IndexOutOfRangeException("PlayerID out of range (0-63).");
        }

        Replicate(name, value, 1UL << clientId);
    }

    public void ReplicateToAll( string name, string value ) => Replicate(name, value, ulong.MaxValue);

    private static unsafe void CreateStringConVar( string name, string helpMessage, string value, ConvarFlags flags )
    {
        using var valueString = new ScopedCString(value);
        fixed (byte* valuePtr = valueString)
        {
            NativeConvars.CreateConvar(name, (int)EConVarType.EConVarType_String, (ulong)flags, helpMessage, (nint)valuePtr, 0, 0);
        }
    }

    private static EConVarType GetConVarType<T>() =>
        ConVarTypes.TryGet<T>(out var type) ? type : throw new Exception($"Unsupported type {typeof(T)}.");

    public void QueryClient( int clientId, string name, Action<string> callback )
    {
        var key = (clientId, name);
        var shouldQuery = false;

        lock (_pendingQueriesLock)
        {
            if (!_pendingQueries.TryGetValue(key, out var queue))
            {
                queue = new Queue<Action<string>>();
                _pendingQueries[key] = queue;
                shouldQuery = true;
            }
            else
            {
                shouldQuery = false;
            }

            queue.Enqueue(callback);
        }

        if (shouldQuery)
        {
            _ = SchedulerManager.QueueOrNow((clientId, name), static s => NativeConvars.QueryClientConvar(s.clientId, s.name));
        }
    }

    public static void ProcessConVarQueryCallback(int playerid, string convarName, string convarValue)
    {
        var key = (playerid, convarName);
        Queue<Action<string>>? queue;

        lock (_pendingQueriesLock)
        {
            if (!_pendingQueries.Remove(key, out queue))
            {
                return;
            }
        }

        while (queue.Count > 0)
        {
            queue.Dequeue()(convarValue);
        }
    }
}