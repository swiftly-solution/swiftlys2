using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgServerHelloImpl : TypedProtobuf<CMsgServerHello>, CMsgServerHello
{
    public CMsgServerHelloImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Version
    { get => Accessor.GetUInt32(1 /* version */); set => Accessor.SetUInt32(1 /* version */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSOCacheHaveVersion>? _SocacheHaveVersions;
    public IProtobufRepeatedFieldSubMessageType<CMsgSOCacheHaveVersion> SocacheHaveVersions
    { get => _SocacheHaveVersions ??= new ProtobufRepeatedFieldSubMessageType<CMsgSOCacheHaveVersion>(Accessor, 2 /* socache_have_versions */); }
    public uint LegacyClientSessionNeed
    { get => Accessor.GetUInt32(3 /* legacy_client_session_need */); set => Accessor.SetUInt32(3 /* legacy_client_session_need */, value); }
    public uint ClientLauncher
    { get => Accessor.GetUInt32(4 /* client_launcher */); set => Accessor.SetUInt32(4 /* client_launcher */, value); }
    public byte[] LegacySteamdatagramRouting
    { get => Accessor.GetBytes(6 /* legacy_steamdatagram_routing */); set => Accessor.SetBytes(6 /* legacy_steamdatagram_routing */, value); }
    public uint RequiredInternalAddr
    { get => Accessor.GetUInt32(7 /* required_internal_addr */); set => Accessor.SetUInt32(7 /* required_internal_addr */, value); }
    public byte[] SteamdatagramLogin
    { get => Accessor.GetBytes(8 /* steamdatagram_login */); set => Accessor.SetBytes(8 /* steamdatagram_login */, value); }
    public uint SocacheControl
    { get => Accessor.GetUInt32(9 /* socache_control */); set => Accessor.SetUInt32(9 /* socache_control */, value); }
}