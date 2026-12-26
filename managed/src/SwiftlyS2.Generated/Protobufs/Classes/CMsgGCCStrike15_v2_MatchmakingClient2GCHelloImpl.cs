using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingClient2GCHelloImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingClient2GCHello>, CMsgGCCStrike15_v2_MatchmakingClient2GCHello
{
    public CMsgGCCStrike15_v2_MatchmakingClient2GCHelloImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

}