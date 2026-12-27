using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgAccountDetailsImpl : TypedProtobuf<CMsgAccountDetails>, CMsgAccountDetails
{
    public CMsgAccountDetailsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Valid
    { get => Accessor.GetBool(1 /* valid */); set => Accessor.SetBool(1 /* valid */, value); }
    public string AccountName
    { get => Accessor.GetString(2 /* account_name */); set => Accessor.SetString(2 /* account_name */, value); }
    public bool PublicProfile
    { get => Accessor.GetBool(4 /* public_profile */); set => Accessor.SetBool(4 /* public_profile */, value); }
    public bool PublicInventory
    { get => Accessor.GetBool(5 /* public_inventory */); set => Accessor.SetBool(5 /* public_inventory */, value); }
    public bool VacBanned
    { get => Accessor.GetBool(6 /* vac_banned */); set => Accessor.SetBool(6 /* vac_banned */, value); }
    public bool CyberCafe
    { get => Accessor.GetBool(7 /* cyber_cafe */); set => Accessor.SetBool(7 /* cyber_cafe */, value); }
    public bool SchoolAccount
    { get => Accessor.GetBool(8 /* school_account */); set => Accessor.SetBool(8 /* school_account */, value); }
    public bool FreeTrialAccount
    { get => Accessor.GetBool(9 /* free_trial_account */); set => Accessor.SetBool(9 /* free_trial_account */, value); }
    public bool Subscribed
    { get => Accessor.GetBool(10 /* subscribed */); set => Accessor.SetBool(10 /* subscribed */, value); }
    public bool LowViolence
    { get => Accessor.GetBool(11 /* low_violence */); set => Accessor.SetBool(11 /* low_violence */, value); }
    public bool Limited
    { get => Accessor.GetBool(12 /* limited */); set => Accessor.SetBool(12 /* limited */, value); }
    public bool Trusted
    { get => Accessor.GetBool(13 /* trusted */); set => Accessor.SetBool(13 /* trusted */, value); }
    public uint Package
    { get => Accessor.GetUInt32(14 /* package */); set => Accessor.SetUInt32(14 /* package */, value); }
    public uint TimeCached
    { get => Accessor.GetUInt32(15 /* time_cached */); set => Accessor.SetUInt32(15 /* time_cached */, value); }
    public bool AccountLocked
    { get => Accessor.GetBool(16 /* account_locked */); set => Accessor.SetBool(16 /* account_locked */, value); }
    public bool CommunityBanned
    { get => Accessor.GetBool(17 /* community_banned */); set => Accessor.SetBool(17 /* community_banned */, value); }
    public bool TradeBanned
    { get => Accessor.GetBool(18 /* trade_banned */); set => Accessor.SetBool(18 /* trade_banned */, value); }
    public bool EligibleForCommunityMarket
    { get => Accessor.GetBool(19 /* eligible_for_community_market */); set => Accessor.SetBool(19 /* eligible_for_community_market */, value); }
}