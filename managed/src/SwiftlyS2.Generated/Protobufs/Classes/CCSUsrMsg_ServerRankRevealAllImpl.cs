using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_ServerRankRevealAllImpl : NetMessage<CCSUsrMsg_ServerRankRevealAll>, CCSUsrMsg_ServerRankRevealAll
{
    public CCSUsrMsg_ServerRankRevealAllImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int SecondsTillShutdown
    { get => Accessor.GetInt32(1 /* seconds_till_shutdown */); set => Accessor.SetInt32(1 /* seconds_till_shutdown */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl? _Reservation;
    public CMsgGCCStrike15_v2_MatchmakingGC2ServerReserve Reservation
    { get { var instance = _Reservation ??= new CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* reservation */)); return instance; } }
}