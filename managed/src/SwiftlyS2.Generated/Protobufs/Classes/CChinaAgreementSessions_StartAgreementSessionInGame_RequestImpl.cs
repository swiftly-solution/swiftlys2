using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CChinaAgreementSessions_StartAgreementSessionInGame_RequestImpl : TypedProtobuf<CChinaAgreementSessions_StartAgreementSessionInGame_Request>, CChinaAgreementSessions_StartAgreementSessionInGame_Request
{
    public CChinaAgreementSessions_StartAgreementSessionInGame_RequestImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Appid
    { get => Accessor.GetUInt32(1 /* appid */); set => Accessor.SetUInt32(1 /* appid */, value); }
    public ulong Steamid
    { get => Accessor.GetUInt64(2 /* steamid */); set => Accessor.SetUInt64(2 /* steamid */, value); }
    public string ClientIpaddress
    { get => Accessor.GetString(3 /* client_ipaddress */); set => Accessor.SetString(3 /* client_ipaddress */, value); }
}