using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoFileHeaderImpl : TypedProtobuf<CDemoFileHeader>, CDemoFileHeader
{
    public CDemoFileHeaderImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string DemoFileStamp
    { get => Accessor.GetString(1 /* demo_file_stamp */); set => Accessor.SetString(1 /* demo_file_stamp */, value); }
    public int PatchVersion
    { get => Accessor.GetInt32(2 /* patch_version */); set => Accessor.SetInt32(2 /* patch_version */, value); }
    public string ServerName
    { get => Accessor.GetString(3 /* server_name */); set => Accessor.SetString(3 /* server_name */, value); }
    public string ClientName
    { get => Accessor.GetString(4 /* client_name */); set => Accessor.SetString(4 /* client_name */, value); }
    public string MapName
    { get => Accessor.GetString(5 /* map_name */); set => Accessor.SetString(5 /* map_name */, value); }
    public string GameDirectory
    { get => Accessor.GetString(6 /* game_directory */); set => Accessor.SetString(6 /* game_directory */, value); }
    public int FullpacketsVersion
    { get => Accessor.GetInt32(7 /* fullpackets_version */); set => Accessor.SetInt32(7 /* fullpackets_version */, value); }
    public bool AllowClientsideEntities
    { get => Accessor.GetBool(8 /* allow_clientside_entities */); set => Accessor.SetBool(8 /* allow_clientside_entities */, value); }
    public bool AllowClientsideParticles
    { get => Accessor.GetBool(9 /* allow_clientside_particles */); set => Accessor.SetBool(9 /* allow_clientside_particles */, value); }
    public string Addons
    { get => Accessor.GetString(10 /* addons */); set => Accessor.SetString(10 /* addons */, value); }
    public string DemoVersionName
    { get => Accessor.GetString(11 /* demo_version_name */); set => Accessor.SetString(11 /* demo_version_name */, value); }
    public string DemoVersionGuid
    { get => Accessor.GetString(12 /* demo_version_guid */); set => Accessor.SetString(12 /* demo_version_guid */, value); }
    public int BuildNum
    { get => Accessor.GetInt32(13 /* build_num */); set => Accessor.SetInt32(13 /* build_num */, value); }
    public string Game
    { get => Accessor.GetString(14 /* game */); set => Accessor.SetString(14 /* game */, value); }
    public int ServerStartTick
    { get => Accessor.GetInt32(15 /* server_start_tick */); set => Accessor.SetInt32(15 /* server_start_tick */, value); }
}