using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_ServerInfoImpl : NetMessage<CSVCMsg_ServerInfo>, CSVCMsg_ServerInfo
{
    public CSVCMsg_ServerInfoImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Protocol
    { get => Accessor.GetInt32(1 /* protocol */); set => Accessor.SetInt32(1 /* protocol */, value); }
    public int ServerCount
    { get => Accessor.GetInt32(2 /* server_count */); set => Accessor.SetInt32(2 /* server_count */, value); }
    public bool IsDedicated
    { get => Accessor.GetBool(3 /* is_dedicated */); set => Accessor.SetBool(3 /* is_dedicated */, value); }
    public bool IsHltv
    { get => Accessor.GetBool(4 /* is_hltv */); set => Accessor.SetBool(4 /* is_hltv */, value); }
    public int COs
    { get => Accessor.GetInt32(6 /* c_os */); set => Accessor.SetInt32(6 /* c_os */, value); }
    public int MaxClients
    { get => Accessor.GetInt32(10 /* max_clients */); set => Accessor.SetInt32(10 /* max_clients */, value); }
    public int MaxClasses
    { get => Accessor.GetInt32(11 /* max_classes */); set => Accessor.SetInt32(11 /* max_classes */, value); }
    public int PlayerSlot
    { get => Accessor.GetInt32(12 /* player_slot */); set => Accessor.SetInt32(12 /* player_slot */, value); }
    public float TickInterval
    { get => Accessor.GetFloat(13 /* tick_interval */); set => Accessor.SetFloat(13 /* tick_interval */, value); }
    public string GameDir
    { get => Accessor.GetString(14 /* game_dir */); set => Accessor.SetString(14 /* game_dir */, value); }
    public string MapName
    { get => Accessor.GetString(15 /* map_name */); set => Accessor.SetString(15 /* map_name */, value); }
    public string SkyName
    { get => Accessor.GetString(16 /* sky_name */); set => Accessor.SetString(16 /* sky_name */, value); }
    public string HostName
    { get => Accessor.GetString(17 /* host_name */); set => Accessor.SetString(17 /* host_name */, value); }
    public string AddonName
    { get => Accessor.GetString(18 /* addon_name */); set => Accessor.SetString(18 /* addon_name */, value); }
    private CSVCMsg_GameSessionConfigurationImpl? _GameSessionConfig;
    public CSVCMsg_GameSessionConfiguration GameSessionConfig
    { get { var instance = _GameSessionConfig ??= new CSVCMsg_GameSessionConfigurationImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 19 /* game_session_config */)); return instance; } }
    public byte[] GameSessionManifest
    { get => Accessor.GetBytes(20 /* game_session_manifest */); set => Accessor.SetBytes(20 /* game_session_manifest */, value); }
}