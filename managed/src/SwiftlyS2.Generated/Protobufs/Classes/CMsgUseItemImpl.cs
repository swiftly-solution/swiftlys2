using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgUseItemImpl : TypedProtobuf<CMsgUseItem>, CMsgUseItem
{
    public CMsgUseItemImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong ItemId
    { get => Accessor.GetUInt64(1 /* item_id */); set => Accessor.SetUInt64(1 /* item_id */, value); }
    public ulong TargetSteamId
    { get => Accessor.GetUInt64(2 /* target_steam_id */); set => Accessor.SetUInt64(2 /* target_steam_id */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _GiftPotentialTargets;
    public IProtobufRepeatedFieldValueType<uint> GiftPotentialTargets
    { get => _GiftPotentialTargets ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 3 /* gift__potential_targets */); }
    public ulong InitiatorSteamId
    { get => Accessor.GetUInt64(5 /* initiator_steam_id */); set => Accessor.SetUInt64(5 /* initiator_steam_id */, value); }
}