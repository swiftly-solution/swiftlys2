using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCstrike15_v2_ClientRedeemFreeRewardImpl : TypedProtobuf<CMsgGCCstrike15_v2_ClientRedeemFreeReward>, CMsgGCCstrike15_v2_ClientRedeemFreeReward
{
    public CMsgGCCstrike15_v2_ClientRedeemFreeRewardImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint GenerationTime
    { get => Accessor.GetUInt32(1 /* generation_time */); set => Accessor.SetUInt32(1 /* generation_time */, value); }
    public uint RedeemableBalance
    { get => Accessor.GetUInt32(2 /* redeemable_balance */); set => Accessor.SetUInt32(2 /* redeemable_balance */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _Items;
    public IProtobufRepeatedFieldValueType<ulong> Items
    { get => _Items ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 3 /* items */); }
}