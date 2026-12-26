using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGameServerInfoImpl : TypedProtobuf<CMsgGameServerInfo>, CMsgGameServerInfo
{
    public CMsgGameServerInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint ServerPublicIpAddr
    { get => Accessor.GetUInt32(1 /* server_public_ip_addr */); set => Accessor.SetUInt32(1 /* server_public_ip_addr */, value); }
    public uint ServerPrivateIpAddr
    { get => Accessor.GetUInt32(2 /* server_private_ip_addr */); set => Accessor.SetUInt32(2 /* server_private_ip_addr */, value); }
    public uint ServerPort
    { get => Accessor.GetUInt32(3 /* server_port */); set => Accessor.SetUInt32(3 /* server_port */, value); }
    public uint ServerTvPort
    { get => Accessor.GetUInt32(4 /* server_tv_port */); set => Accessor.SetUInt32(4 /* server_tv_port */, value); }
    public string ServerKey
    { get => Accessor.GetString(5 /* server_key */); set => Accessor.SetString(5 /* server_key */, value); }
    public bool ServerHibernation
    { get => Accessor.GetBool(6 /* server_hibernation */); set => Accessor.SetBool(6 /* server_hibernation */, value); }
    public CMsgGameServerInfo_ServerType ServerType
    { get => (CMsgGameServerInfo_ServerType)Accessor.GetInt32(7 /* server_type */); set => Accessor.SetInt32(7 /* server_type */, (int)value); }
    public uint ServerRegion
    { get => Accessor.GetUInt32(8 /* server_region */); set => Accessor.SetUInt32(8 /* server_region */, value); }
    public float ServerLoadavg
    { get => Accessor.GetFloat(9 /* server_loadavg */); set => Accessor.SetFloat(9 /* server_loadavg */, value); }
    public float ServerTvBroadcastTime
    { get => Accessor.GetFloat(10 /* server_tv_broadcast_time */); set => Accessor.SetFloat(10 /* server_tv_broadcast_time */, value); }
    public float ServerGameTime
    { get => Accessor.GetFloat(11 /* server_game_time */); set => Accessor.SetFloat(11 /* server_game_time */, value); }
    public ulong ServerRelayConnectedSteamId
    { get => Accessor.GetUInt64(12 /* server_relay_connected_steam_id */); set => Accessor.SetUInt64(12 /* server_relay_connected_steam_id */, value); }
    public uint RelaySlotsMax
    { get => Accessor.GetUInt32(13 /* relay_slots_max */); set => Accessor.SetUInt32(13 /* relay_slots_max */, value); }
    public int RelaysConnected
    { get => Accessor.GetInt32(14 /* relays_connected */); set => Accessor.SetInt32(14 /* relays_connected */, value); }
    public int RelayClientsConnected
    { get => Accessor.GetInt32(15 /* relay_clients_connected */); set => Accessor.SetInt32(15 /* relay_clients_connected */, value); }
    public ulong RelayedGameServerSteamId
    { get => Accessor.GetUInt64(16 /* relayed_game_server_steam_id */); set => Accessor.SetUInt64(16 /* relayed_game_server_steam_id */, value); }
    public uint ParentRelayCount
    { get => Accessor.GetUInt32(17 /* parent_relay_count */); set => Accessor.SetUInt32(17 /* parent_relay_count */, value); }
    public ulong TvSecretCode
    { get => Accessor.GetUInt64(18 /* tv_secret_code */); set => Accessor.SetUInt64(18 /* tv_secret_code */, value); }
}