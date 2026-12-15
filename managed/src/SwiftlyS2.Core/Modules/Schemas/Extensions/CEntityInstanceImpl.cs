using System.Runtime.CompilerServices;
using System.Threading;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Core.Schemas;
using SwiftlyS2.Core.Extensions;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.EntitySystem;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Core.EntitySystem;

namespace SwiftlyS2.Core.SchemaDefinitions;


internal partial class CEntityInstanceImpl : CEntityInstance, IEquatable<CEntityInstance>
{
    private const uint MAX_EDICTS = 1 << 14;
    private const uint InvalidEntityFlagsMask = 0x203u; // EF_IS_INVALID_EHANDLE (0x1) | EF_DELETE_IN_PROGRESS (0x2) | EF_MARKED_FOR_DELETE (0x200)

    internal const uint UntrackedSlot = 0xFFFFFFFFu;
    internal const uint DeletedSlot = 0xFFFFFFFEu;

    private static nint _IdentityDesignerNameOffset = -1;
    private static nint _IdentityFlagsOffset = -1;

    internal uint _registeredSlot = UntrackedSlot;
    internal int _densePosition = -1;
    internal EntityManager.DesignerBucket? _designerBucket;
    internal int _bucketPosition = -1;
    internal nint _cachedDesignerSymbolPtr;
    internal string? _cachedDesignerName;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static nint ReadIdentityPtr( nint instancePtr )
    {
        if (instancePtr == 0) return 0;
        var offset = _EntityOffset;
        if (offset == -1)
        {
            offset = Schema.GetOffset(0xB6DD442EA8A45978);
            _EntityOffset = offset;
        }
        var ptr = instancePtr.Read<nint>(offset);
        return ptr.IsValidPtr() ? ptr : 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static nint ReadDesignerSymbolPtr( nint identPtr )
    {
        var offset = _IdentityDesignerNameOffset;
        if (offset == -1)
        {
            offset = Schema.GetOffset(0xAE42345FBFC1F33F);
            _IdentityDesignerNameOffset = offset;
        }
        return identPtr.Read<nint>(offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint ReadIdentityFlags( nint identPtr )
    {
        var offset = _IdentityFlagsOffset;
        if (offset == -1)
        {
            offset = Schema.GetOffset(0xAE42345FDC74A14C);
            _IdentityFlagsOffset = offset;
        }
        return identPtr.Read<uint>(offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal uint ReadRawHandle()
    {
        var identPtr = ReadIdentityPtr(_Handle);
        return identPtr != 0 ? identPtr.Read<uint>(0x10) : 0xFFFFFFFFu;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool TryGetLiveRawHandle( out uint rawHandle )
    {
        var identPtr = ReadIdentityPtr(_Handle);
        if (identPtr == 0)
        {
            rawHandle = 0xFFFFFFFFu;
            return false;
        }

        rawHandle = identPtr.Read<uint>(0x10);
        if (rawHandle == 0xFFFFFFFFu)
        {
            return false;
        }

        return (ReadIdentityFlags(identPtr) & InvalidEntityFlagsMask) == 0;
    }

    public uint Index {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            var slot = Volatile.Read(ref _registeredSlot);
            if (slot < EntityManager.EntityCapacity)
            {
                return slot;
            }
            var identPtr = ReadIdentityPtr(_Handle);
            return identPtr != 0 ? (identPtr.Read<uint>(0x10) & 0x7FFFu) : uint.MaxValue;
        }
    }

    public string DesignerName {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            var identPtr = ReadIdentityPtr(_Handle);
            if (identPtr == 0) return string.Empty;

            var symPtr = ReadDesignerSymbolPtr(identPtr);
            if (symPtr == 0) return string.Empty;

            if (symPtr == _cachedDesignerSymbolPtr && _cachedDesignerName is not null)
            {
                return _cachedDesignerName;
            }

            var resolved = EntityManager.ResolveDesignerNameSymbol(symPtr);
            _cachedDesignerSymbolPtr = symPtr;
            _cachedDesignerName = resolved;
            return resolved;
        }
    }

    public CEntityIdentity? Identity {
        get {
            return Entity;
        }
    }

    public new bool IsValid => base.IsValid && IsValidEntity;

    public bool IsValidEntity {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            var slot = Volatile.Read(ref _registeredSlot);
            if (slot < EntityManager.EntityCapacity)
            {
                return EntityManager.IsSlotOccupiedBy(slot, this);
            }
            return slot != DeletedSlot && EntityManager.IsAddressValid(_Handle);
        }
    }

    private void ThrowIfInvalidEntity()
    {
        if (!IsValidEntity)
        {
            throw new InvalidOperationException("The entity instance is no longer valid.");
        }
    }

    public unsafe void AcceptInput<T>( string input, T? value, CEntityInstance? activator = null, CEntityInstance? caller = null, int outputID = 0 )
    {
        NativeBinding.ThrowIfNonMainThread();
        ThrowIfInvalidEntity();

        using var variant = new CVariant<CVariantDefaultAllocator>(value);

        GameFunctions.CEntityInstance_AcceptInput(Address, input, activator?.Address ?? nint.Zero, caller?.Address ?? nint.Zero, (nint)(&variant), outputID);
    }

    public Task AcceptInputAsync<T>( string input, T? value, CEntityInstance? activator = null, CEntityInstance? caller = null, int outputID = 0 )
    {
        return SchedulerManager.QueueOrNow(() => AcceptInput(input, value, activator, caller, outputID));
    }

    public unsafe void AddEntityIOEvent<T>( string input, T? value, CEntityInstance? activator = null, CEntityInstance? caller = null, float delay = 0f )
    {
        NativeBinding.ThrowIfNonMainThread();
        ThrowIfInvalidEntity();

        using var variant = new CVariant<CVariantDefaultAllocator>(value);

        GameFunctions.AddEntityIOEvent(Address, input, activator?.Address ?? nint.Zero, caller?.Address ?? nint.Zero, (nint)(&variant), delay);
    }

    public Task AddEntityIOEventAsync<T>( string input, T? value, CEntityInstance? activator = null, CEntityInstance? caller = null, float delay = 0f )
    {
        return SchedulerManager.QueueOrNow(() => AddEntityIOEvent(input, value, activator, caller, delay));
    }

    public void SetTransmitState( bool transmitting, int playerId )
    {
        ThrowIfInvalidEntity();
        var index = Index;
        if (index >= MAX_EDICTS)
        {
            throw new InvalidOperationException($"Cannot modify the transmit state of non-networked entity ({DesignerName}[{index}]) as it's not being transmitted to players.");
        }
        NativePlayer.ShouldBlockTransmitEntity(playerId, (int)index, !transmitting);
    }

    public void SetTransmitState( bool transmitting )
    {
        ThrowIfInvalidEntity();
        var index = Index;
        if (index >= MAX_EDICTS)
        {
            throw new InvalidOperationException($"Cannot modify the transmit state of non-networked entity ({DesignerName}[{index}]) as it's not being transmitted to players.");
        }

        NativePlayerManager.ShouldBlockTransmitEntity((int)index, !transmitting);
    }

    public bool IsTransmitting( int playerId )
    {
        ThrowIfInvalidEntity();
        var index = Index;
        if (index >= MAX_EDICTS)
        {
            throw new InvalidOperationException($"Cannot read the transmit state of non-networked entity ({DesignerName}[{index}]) as it's not being transmitted to players.");
        }

        return !NativePlayer.IsTransmitEntityBlocked(playerId, (int)index);
    }

    public void DispatchSpawn( CEntityKeyValues? entityKV = null )
    {
        ThrowIfInvalidEntity();
        GameFunctions.DispatchSpawn(Address, entityKV?.Address ?? nint.Zero);
    }

    public Task DispatchSpawnAsync( CEntityKeyValues? entityKV = null )
    {
        return SchedulerManager.QueueOrNow(() => DispatchSpawn(entityKV));
    }

    public void Despawn()
    {
        ThrowIfInvalidEntity();
        GameFunctions.Despawn(Address);
    }

    public Task DespawnAsync()
    {
        return SchedulerManager.QueueOrNow(Despawn);
    }

    public bool Equals( CEntityInstance? other )
    {
        return other != null && this.Address.Equals(other.Address);
    }

    public override string ToString()
    {
        return this.IsValid ? $"{this.DesignerName}[{this.Index}]" : "invalid";
    }

    public override bool Equals( object? obj )
    {
        return obj is CEntityInstance v && Equals(v);
    }

    public override int GetHashCode()
    {
        return this.Address.GetHashCode();
    }
}
