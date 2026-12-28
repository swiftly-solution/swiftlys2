using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientRequestJoinServerDataImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientRequestJoinServerData>, CMsgGCCStrike15_v2_ClientRequestJoinServerData
{
    public CMsgGCCStrike15_v2_ClientRequestJoinServerDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Version
    { get => Accessor.GetUInt32(1 /* version */); set => Accessor.SetUInt32(1 /* version */, value); }
    public uint AccountId
    { get => Accessor.GetUInt32(2 /* account_id */); set => Accessor.SetUInt32(2 /* account_id */, value); }
    public ulong Serverid
    { get => Accessor.GetUInt64(3 /* serverid */); set => Accessor.SetUInt64(3 /* serverid */, value); }
    public uint ServerIp
    { get => Accessor.GetUInt32(4 /* server_ip */); set => Accessor.SetUInt32(4 /* server_ip */, value); }
    public uint ServerPort
    { get => Accessor.GetUInt32(5 /* server_port */); set => Accessor.SetUInt32(5 /* server_port */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl? _Res;
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientReserve Res
    { get { var instance = _Res ??= new CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* res */)); return instance; } }
    public string Errormsg
    { get => Accessor.GetString(7 /* errormsg */); set => Accessor.SetString(7 /* errormsg */, value); }
}