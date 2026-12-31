using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_DeepStatsImpl : NetMessage<CCSUsrMsg_DeepStats>, CCSUsrMsg_DeepStats
{
    public CCSUsrMsg_DeepStatsImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgGCCStrike15_ClientDeepStatsImpl? _Stats;
    public CMsgGCCStrike15_ClientDeepStats Stats
    { get { var instance = _Stats ??= new CMsgGCCStrike15_ClientDeepStatsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* stats */)); return instance; } }
}