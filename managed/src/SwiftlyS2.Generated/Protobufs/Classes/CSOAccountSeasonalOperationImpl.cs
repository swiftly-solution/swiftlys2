using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOAccountSeasonalOperationImpl : TypedProtobuf<CSOAccountSeasonalOperation>, CSOAccountSeasonalOperation
{
    public CSOAccountSeasonalOperationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint SeasonValue
    { get => Accessor.GetUInt32(1 /* season_value */); set => Accessor.SetUInt32(1 /* season_value */, value); }
    public uint TierUnlocked
    { get => Accessor.GetUInt32(2 /* tier_unlocked */); set => Accessor.SetUInt32(2 /* tier_unlocked */, value); }
    public uint PremiumTiers
    { get => Accessor.GetUInt32(3 /* premium_tiers */); set => Accessor.SetUInt32(3 /* premium_tiers */, value); }
    public uint MissionId
    { get => Accessor.GetUInt32(4 /* mission_id */); set => Accessor.SetUInt32(4 /* mission_id */, value); }
    public uint MissionsCompleted
    { get => Accessor.GetUInt32(5 /* missions_completed */); set => Accessor.SetUInt32(5 /* missions_completed */, value); }
    public uint RedeemableBalance
    { get => Accessor.GetUInt32(6 /* redeemable_balance */); set => Accessor.SetUInt32(6 /* redeemable_balance */, value); }
    public uint SeasonPassTime
    { get => Accessor.GetUInt32(7 /* season_pass_time */); set => Accessor.SetUInt32(7 /* season_pass_time */, value); }
}