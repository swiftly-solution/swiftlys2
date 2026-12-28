using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingGC2ClientReserve>, CMsgGCCStrike15_v2_MatchmakingGC2ClientReserve
{
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Serverid
    { get => Accessor.GetUInt64(1 /* serverid */); set => Accessor.SetUInt64(1 /* serverid */, value); }
    public uint DirectUdpIp
    { get => Accessor.GetUInt32(2 /* direct_udp_ip */); set => Accessor.SetUInt32(2 /* direct_udp_ip */, value); }
    public uint DirectUdpPort
    { get => Accessor.GetUInt32(3 /* direct_udp_port */); set => Accessor.SetUInt32(3 /* direct_udp_port */, value); }
    public ulong Reservationid
    { get => Accessor.GetUInt64(4 /* reservationid */); set => Accessor.SetUInt64(4 /* reservationid */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl? _Reservation;
    public CMsgGCCStrike15_v2_MatchmakingGC2ServerReserve Reservation
    { get { var instance = _Reservation ??= new CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* reservation */)); return instance; } }
    public string Map
    { get => Accessor.GetString(6 /* map */); set => Accessor.SetString(6 /* map */, value); }
    public string ServerAddress
    { get => Accessor.GetString(7 /* server_address */); set => Accessor.SetString(7 /* server_address */, value); }
    private DataCenterPingImpl? _GsPing;
    public DataCenterPing GsPing
    { get { var instance = _GsPing ??= new DataCenterPingImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 8 /* gs_ping */)); return instance; } }
    public uint GsLocationId
    { get => Accessor.GetUInt32(9 /* gs_location_id */); set => Accessor.SetUInt32(9 /* gs_location_id */, value); }
}