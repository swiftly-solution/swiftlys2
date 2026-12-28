using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_PlayersProfileImpl : TypedProtobuf<CMsgGCCStrike15_v2_PlayersProfile>, CMsgGCCStrike15_v2_PlayersProfile
{
    public CMsgGCCStrike15_v2_PlayersProfileImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint RequestId
    { get => Accessor.GetUInt32(1 /* request_id */); set => Accessor.SetUInt32(1 /* request_id */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientHello>? _AccountProfiles;
    public IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientHello> AccountProfiles
    { get => _AccountProfiles ??= new ProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientHello>(Accessor, 2 /* account_profiles */); }
}