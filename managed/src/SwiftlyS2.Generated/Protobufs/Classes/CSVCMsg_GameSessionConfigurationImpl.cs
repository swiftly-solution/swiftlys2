using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_GameSessionConfigurationImpl : TypedProtobuf<CSVCMsg_GameSessionConfiguration>, CSVCMsg_GameSessionConfiguration
{
    public CSVCMsg_GameSessionConfigurationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool IsMultiplayer
    { get => Accessor.GetBool(1 /* is_multiplayer */); set => Accessor.SetBool(1 /* is_multiplayer */, value); }
    public bool IsLoadsavegame
    { get => Accessor.GetBool(2 /* is_loadsavegame */); set => Accessor.SetBool(2 /* is_loadsavegame */, value); }
    public bool IsBackgroundMap
    { get => Accessor.GetBool(3 /* is_background_map */); set => Accessor.SetBool(3 /* is_background_map */, value); }
    public bool IsHeadless
    { get => Accessor.GetBool(4 /* is_headless */); set => Accessor.SetBool(4 /* is_headless */, value); }
    public uint MinClientLimit
    { get => Accessor.GetUInt32(5 /* min_client_limit */); set => Accessor.SetUInt32(5 /* min_client_limit */, value); }
    public uint MaxClientLimit
    { get => Accessor.GetUInt32(6 /* max_client_limit */); set => Accessor.SetUInt32(6 /* max_client_limit */, value); }
    public uint MaxClients
    { get => Accessor.GetUInt32(7 /* max_clients */); set => Accessor.SetUInt32(7 /* max_clients */, value); }
    public uint TickInterval
    { get => Accessor.GetUInt32(8 /* tick_interval */); set => Accessor.SetUInt32(8 /* tick_interval */, value); }
    public string Hostname
    { get => Accessor.GetString(9 /* hostname */); set => Accessor.SetString(9 /* hostname */, value); }
    public string Savegamename
    { get => Accessor.GetString(10 /* savegamename */); set => Accessor.SetString(10 /* savegamename */, value); }
    public string S1Mapname
    { get => Accessor.GetString(11 /* s1_mapname */); set => Accessor.SetString(11 /* s1_mapname */, value); }
    public string Gamemode
    { get => Accessor.GetString(12 /* gamemode */); set => Accessor.SetString(12 /* gamemode */, value); }
    public string ServerIpAddress
    { get => Accessor.GetString(13 /* server_ip_address */); set => Accessor.SetString(13 /* server_ip_address */, value); }
    public byte[] Data
    { get => Accessor.GetBytes(14 /* data */); set => Accessor.SetBytes(14 /* data */, value); }
    public bool IsLocalonly
    { get => Accessor.GetBool(15 /* is_localonly */); set => Accessor.SetBool(15 /* is_localonly */, value); }
    public bool NoSteamServer
    { get => Accessor.GetBool(19 /* no_steam_server */); set => Accessor.SetBool(19 /* no_steam_server */, value); }
    public bool IsTransition
    { get => Accessor.GetBool(16 /* is_transition */); set => Accessor.SetBool(16 /* is_transition */, value); }
    public string Previouslevel
    { get => Accessor.GetString(17 /* previouslevel */); set => Accessor.SetString(17 /* previouslevel */, value); }
    public string Landmarkname
    { get => Accessor.GetString(18 /* landmarkname */); set => Accessor.SetString(18 /* landmarkname */, value); }
    private IProtobufRepeatedFieldSubMessageType<QuantizedFloatEncoderAlias_t>? _QuantizedFloatEncoderAliases;
    public IProtobufRepeatedFieldSubMessageType<QuantizedFloatEncoderAlias_t> QuantizedFloatEncoderAliases
    { get => _QuantizedFloatEncoderAliases ??= new ProtobufRepeatedFieldSubMessageType<QuantizedFloatEncoderAlias_t>(Accessor, 20 /* quantized_float_encoder_aliases */); }
    public float MaxCoord
    { get => Accessor.GetFloat(21 /* max_coord */); set => Accessor.SetFloat(21 /* max_coord */, value); }
}