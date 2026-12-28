using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CNETMsg_SignonStateImpl : NetMessage<CNETMsg_SignonState>, CNETMsg_SignonState
{
    public CNETMsg_SignonStateImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public SignonState_t SignonState
    { get => (SignonState_t)Accessor.GetInt32(1 /* signon_state */); set => Accessor.SetInt32(1 /* signon_state */, (int)value); }
    public uint SpawnCount
    { get => Accessor.GetUInt32(2 /* spawn_count */); set => Accessor.SetUInt32(2 /* spawn_count */, value); }
    public uint NumServerPlayers
    { get => Accessor.GetUInt32(3 /* num_server_players */); set => Accessor.SetUInt32(3 /* num_server_players */, value); }
    private IProtobufRepeatedFieldValueType<string>? _PlayersNetworkids;
    public IProtobufRepeatedFieldValueType<string> PlayersNetworkids
    { get => _PlayersNetworkids ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 4 /* players_networkids */); }
    public string MapName
    { get => Accessor.GetString(5 /* map_name */); set => Accessor.SetString(5 /* map_name */, value); }
    public string Addons
    { get => Accessor.GetString(6 /* addons */); set => Accessor.SetString(6 /* addons */, value); }
}