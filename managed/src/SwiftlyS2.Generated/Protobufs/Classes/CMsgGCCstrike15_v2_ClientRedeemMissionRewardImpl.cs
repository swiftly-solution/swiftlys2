using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCstrike15_v2_ClientRedeemMissionRewardImpl : TypedProtobuf<CMsgGCCstrike15_v2_ClientRedeemMissionReward>, CMsgGCCstrike15_v2_ClientRedeemMissionReward
{
    public CMsgGCCstrike15_v2_ClientRedeemMissionRewardImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint CampaignId
    { get => Accessor.GetUInt32(1 /* campaign_id */); set => Accessor.SetUInt32(1 /* campaign_id */, value); }
    public uint RedeemId
    { get => Accessor.GetUInt32(2 /* redeem_id */); set => Accessor.SetUInt32(2 /* redeem_id */, value); }
    public uint RedeemableBalance
    { get => Accessor.GetUInt32(3 /* redeemable_balance */); set => Accessor.SetUInt32(3 /* redeemable_balance */, value); }
    public uint ExpectedCost
    { get => Accessor.GetUInt32(4 /* expected_cost */); set => Accessor.SetUInt32(4 /* expected_cost */, value); }
    public int BidControl
    { get => Accessor.GetInt32(5 /* bid_control */); set => Accessor.SetInt32(5 /* bid_control */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _VolatileShop;
    public IProtobufRepeatedFieldValueType<ulong> VolatileShop
    { get => _VolatileShop ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 6 /* volatile_shop */); }
    public ulong SouvenirMatchid
    { get => Accessor.GetUInt64(7 /* souvenir_matchid */); set => Accessor.SetUInt64(7 /* souvenir_matchid */, value); }
}