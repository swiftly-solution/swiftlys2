using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchEndRunRewardDropsImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchEndRunRewardDrops>, CMsgGCCStrike15_v2_MatchEndRunRewardDrops
{
    public CMsgGCCStrike15_v2_MatchEndRunRewardDropsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CMsgGCCStrike15_v2_MatchmakingServerReservationResponseImpl? _Serverinfo;
    public CMsgGCCStrike15_v2_MatchmakingServerReservationResponse Serverinfo
    { get { var instance = _Serverinfo ??= new CMsgGCCStrike15_v2_MatchmakingServerReservationResponseImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* serverinfo */)); return instance; } }
    private CMsgGC_ServerQuestUpdateDataImpl? _MatchEndQuestData;
    public CMsgGC_ServerQuestUpdateData MatchEndQuestData
    { get { var instance = _MatchEndQuestData ??= new CMsgGC_ServerQuestUpdateDataImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* match_end_quest_data */)); return instance; } }
}