using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientRequestJoinFriendDataImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientRequestJoinFriendData>, CMsgGCCStrike15_v2_ClientRequestJoinFriendData
{
    public CMsgGCCStrike15_v2_ClientRequestJoinFriendDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Version
    { get => Accessor.GetUInt32(1 /* version */); set => Accessor.SetUInt32(1 /* version */, value); }
    public uint AccountId
    { get => Accessor.GetUInt32(2 /* account_id */); set => Accessor.SetUInt32(2 /* account_id */, value); }
    public uint JoinToken
    { get => Accessor.GetUInt32(3 /* join_token */); set => Accessor.SetUInt32(3 /* join_token */, value); }
    public uint JoinIpp
    { get => Accessor.GetUInt32(4 /* join_ipp */); set => Accessor.SetUInt32(4 /* join_ipp */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl? _Res;
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientReserve Res
    { get { var instance = _Res ??= new CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* res */)); return instance; } }
    public string Errormsg
    { get => Accessor.GetString(6 /* errormsg */); set => Accessor.SetString(6 /* errormsg */, value); }
    public bool IsLocalServer
    { get => Accessor.GetBool(7 /* is_local_server */); set => Accessor.SetBool(7 /* is_local_server */, value); }
}