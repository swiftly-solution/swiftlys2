using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingGC2ClientAbandonImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingGC2ClientAbandon>, CMsgGCCStrike15_v2_MatchmakingGC2ClientAbandon
{
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientAbandonImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl? _AbandonedMatch;
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientReserve AbandonedMatch
    { get { var instance = _AbandonedMatch ??= new CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* abandoned_match */)); return instance; } }
    public uint PenaltySeconds
    { get => Accessor.GetUInt32(3 /* penalty_seconds */); set => Accessor.SetUInt32(3 /* penalty_seconds */, value); }
    public uint PenaltyReason
    { get => Accessor.GetUInt32(4 /* penalty_reason */); set => Accessor.SetUInt32(4 /* penalty_reason */, value); }
}