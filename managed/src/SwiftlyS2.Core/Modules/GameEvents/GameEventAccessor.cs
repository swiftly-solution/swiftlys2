using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.EntitySystem;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Natives.NativeObjects;
using SwiftlyS2.Core.Players;
using SwiftlyS2.Core.SchemaDefinitions;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.SchemaDefinitions;

namespace SwiftlyS2.Core.GameEvents;

internal enum GameEventValueKind
{
    Bool,
    Int32,
    UInt64,
    Float,
    Ptr,
    Entity,
    EntityIndex,
    PlayerSlot,
    PlayerController,
    PlayerPawn,
    PawnEntityIndex
}

internal class GameEventAccessor : NativeHandle, IGameEventAccessor, IDisposable
{
    private static readonly ConcurrentDictionary<uint, byte> RegisteredKeyNames = new();
    private static readonly FieldInfo? RegisterKeyNameField =
        typeof(NativeGameEvents).GetField("_RegisterKeyName", BindingFlags.Static | BindingFlags.NonPublic);
    private static volatile bool _isRegisterKeyNameBound;

    internal static uint CreateKey( string name )
    {
        var hash = MurmurHash2.HashStringLowercase(name);
        if (!string.IsNullOrEmpty(name) && !RegisteredKeyNames.ContainsKey(hash) && RegisteredKeyNames.TryAdd(hash, 0))
        {
            if (!TryRegisterKeyName(hash, name))
            {
                _ = RegisteredKeyNames.TryRemove(hash, out _);
            }
        }
        return hash;
    }

    private static bool TryRegisterKeyName( uint hash, string keyName )
    {
        if (!_isRegisterKeyNameBound)
        {
            if (RegisterKeyNameField?.GetValue(null) is not nint fnPtr || fnPtr == 0)
            {
                return false;
            }

            _isRegisterKeyNameBound = true;
        }

        NativeGameEvents.RegisterKeyName(hash, keyName);
        return true;
    }

    private bool _dontBroadcast;
    internal bool DontBroadcastModified { get; private set; }

    public bool DontBroadcast {
        get => _dontBroadcast;
        set {
            _dontBroadcast = value;
            DontBroadcastModified = true;
        }
    }

    private bool _IsValid = true;

    public GameEventAccessor( nint handle ) : base(handle)
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Attach( nint handle, bool dontBroadcast )
    {
        DangerousSetHandle(handle);
        _dontBroadcast = dontBroadcast;
        DontBroadcastModified = false;
        _IsValid = true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        _IsValid = false;
        DangerousSetHandle(0);
    }

    private void CheckIsValid()
    {
        if (!_IsValid) throw new InvalidOperationException("The event is already disposed.");
        if (Address == 0) throw new InvalidOperationException("The event is invalid.");
    }

    public void SetBool( uint key, bool value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.Bool, value);
    }

    public bool GetBool( uint key )
    {
        CheckIsValid();
        return Read<bool>(key, GameEventValueKind.Bool);
    }

    public void SetInt32( uint key, int value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.Int32, value);
    }

    public int GetInt32( uint key )
    {
        CheckIsValid();
        return Read<int>(key, GameEventValueKind.Int32);
    }

    public void SetUInt64( uint key, ulong value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.UInt64, value);
    }

    public ulong GetUInt64( uint key )
    {
        CheckIsValid();
        return Read<ulong>(key, GameEventValueKind.UInt64);
    }

    public void SetFloat( uint key, float value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.Float, value);
    }

    public float GetFloat( uint key )
    {
        CheckIsValid();
        return Read<float>(key, GameEventValueKind.Float);
    }

    public void SetString( uint key, string value )
    {
        CheckIsValid();
        NativeGameEvents.SetString(Address, key, value);
    }

    public string GetString( uint key )
    {
        CheckIsValid();
        return NativeGameEvents.GetString(Address, key);
    }

    public void SetEntity<K>( uint key, K value ) where K : CEntityInstance
    {
        CheckIsValid();
        Write(key, GameEventValueKind.Entity, value.Address);
    }

    public K GetEntity<K>( uint key ) where K : CEntityInstance
    {
        CheckIsValid();
        return (K)K.From(Read<nint>(key, GameEventValueKind.Entity));
    }

    public void SetEntityIndex( uint key, int value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.EntityIndex, value);
    }

    public int GetEntityIndex( uint key )
    {
        CheckIsValid();
        return Read<int>(key, GameEventValueKind.EntityIndex);
    }

    public void SetPlayerSlot( uint key, int value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.PlayerSlot, value);
    }

    public int GetPlayerSlot( uint key )
    {
        CheckIsValid();
        return Read<int>(key, GameEventValueKind.PlayerSlot);
    }

    public CCSPlayerController GetPlayerController( uint key )
    {
        CheckIsValid();
        var controllerPtr = Read<nint>(key, GameEventValueKind.PlayerController);
        return EntityManager.GetEntityByAddress(controllerPtr) as CCSPlayerControllerImpl ?? new CCSPlayerControllerImpl(controllerPtr);
    }

    public CCSPlayerPawn GetPlayerPawn( uint key )
    {
        CheckIsValid();
        var pawnPtr = Read<nint>(key, GameEventValueKind.PlayerPawn);
        return EntityManager.GetEntityByAddress(pawnPtr) as CCSPlayerPawnImpl ?? new CCSPlayerPawnImpl(pawnPtr);
    }

    public IPlayer? GetPlayer( uint key )
    {
        CheckIsValid();

        var playerid = GetInt32(key);
        return PlayerManagerService.GetPlayerObject(playerid);
    }

    public void SetPtr( uint key, nint value )
    {
        CheckIsValid();
        Write(key, GameEventValueKind.Ptr, value);
    }

    public nint GetPtr( uint key )
    {
        CheckIsValid();
        return Read<nint>(key, GameEventValueKind.Ptr);
    }

    public int GetPawnEntityIndex( uint key )
    {
        CheckIsValid();
        return Read<int>(key, GameEventValueKind.PawnEntityIndex);
    }

    private unsafe T Read<T>( uint key, GameEventValueKind kind ) where T : unmanaged
    {
        T value = default;
        _ = NativeGameEvents.GetValue(Address, key, (int)kind, (nint)(&value));
        return value;
    }

    private unsafe void Write<T>( uint key, GameEventValueKind kind, T value ) where T : unmanaged
    {
        _ = NativeGameEvents.SetValue(Address, key, (int)kind, (nint)(&value));
    }

    public void SetBool( string key, bool value ) => SetBool(CreateKey(key), value);
    public bool GetBool( string key ) => GetBool(MurmurHash2.HashStringLowercase(key));
    public void SetInt32( string key, int value ) => SetInt32(CreateKey(key), value);
    public int GetInt32( string key ) => GetInt32(MurmurHash2.HashStringLowercase(key));
    public void SetUInt64( string key, ulong value ) => SetUInt64(CreateKey(key), value);
    public ulong GetUInt64( string key ) => GetUInt64(MurmurHash2.HashStringLowercase(key));
    public void SetFloat( string key, float value ) => SetFloat(CreateKey(key), value);
    public float GetFloat( string key ) => GetFloat(MurmurHash2.HashStringLowercase(key));
    public void SetString( string key, string value ) => SetString(CreateKey(key), value);
    public string GetString( string key ) => GetString(MurmurHash2.HashStringLowercase(key));
    public void SetEntity<K>( string key, K value ) where K : CEntityInstance => SetEntity(CreateKey(key), value);
    public K GetEntity<K>( string key ) where K : CEntityInstance => GetEntity<K>(MurmurHash2.HashStringLowercase(key));
    public void SetEntityIndex( string key, int value ) => SetEntityIndex(CreateKey(key), value);
    public int GetEntityIndex( string key ) => GetEntityIndex(MurmurHash2.HashStringLowercase(key));
    public void SetPlayerSlot( string key, int value ) => SetPlayerSlot(CreateKey(key), value);
    public int GetPlayerSlot( string key ) => GetPlayerSlot(MurmurHash2.HashStringLowercase(key));
    public CCSPlayerController GetPlayerController( string key ) => GetPlayerController(MurmurHash2.HashStringLowercase(key));
    public CCSPlayerPawn GetPlayerPawn( string key ) => GetPlayerPawn(MurmurHash2.HashStringLowercase(key));
    public IPlayer? GetPlayer( string key ) => GetPlayer(MurmurHash2.HashStringLowercase(key));
    public void SetPtr( string key, nint value ) => SetPtr(CreateKey(key), value);
    public nint GetPtr( string key ) => GetPtr(MurmurHash2.HashStringLowercase(key));
    public int GetPawnEntityIndex( string key ) => GetPawnEntityIndex(MurmurHash2.HashStringLowercase(key));

    public bool IsReliable()
    {
        CheckIsValid();
        return NativeGameEvents.IsReliable(Address);
    }

    public bool IsLocal()
    {
        CheckIsValid();
        return NativeGameEvents.IsLocal(Address);
    }
}
