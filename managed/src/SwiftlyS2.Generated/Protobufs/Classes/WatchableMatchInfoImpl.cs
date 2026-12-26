using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class WatchableMatchInfoImpl : TypedProtobuf<WatchableMatchInfo>, WatchableMatchInfo
{
    public WatchableMatchInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint ServerIp
    { get => Accessor.GetUInt32(1 /* server_ip */); set => Accessor.SetUInt32(1 /* server_ip */, value); }
    public uint TvPort
    { get => Accessor.GetUInt32(2 /* tv_port */); set => Accessor.SetUInt32(2 /* tv_port */, value); }
    public uint TvSpectators
    { get => Accessor.GetUInt32(3 /* tv_spectators */); set => Accessor.SetUInt32(3 /* tv_spectators */, value); }
    public uint TvTime
    { get => Accessor.GetUInt32(4 /* tv_time */); set => Accessor.SetUInt32(4 /* tv_time */, value); }
    public byte[] TvWatchPassword
    { get => Accessor.GetBytes(5 /* tv_watch_password */); set => Accessor.SetBytes(5 /* tv_watch_password */, value); }
    public ulong ClDecryptdataKey
    { get => Accessor.GetUInt64(6 /* cl_decryptdata_key */); set => Accessor.SetUInt64(6 /* cl_decryptdata_key */, value); }
    public ulong ClDecryptdataKeyPub
    { get => Accessor.GetUInt64(7 /* cl_decryptdata_key_pub */); set => Accessor.SetUInt64(7 /* cl_decryptdata_key_pub */, value); }
    public uint GameType
    { get => Accessor.GetUInt32(8 /* game_type */); set => Accessor.SetUInt32(8 /* game_type */, value); }
    public string GameMapgroup
    { get => Accessor.GetString(9 /* game_mapgroup */); set => Accessor.SetString(9 /* game_mapgroup */, value); }
    public string GameMap
    { get => Accessor.GetString(10 /* game_map */); set => Accessor.SetString(10 /* game_map */, value); }
    public ulong ServerId
    { get => Accessor.GetUInt64(11 /* server_id */); set => Accessor.SetUInt64(11 /* server_id */, value); }
    public ulong MatchId
    { get => Accessor.GetUInt64(12 /* match_id */); set => Accessor.SetUInt64(12 /* match_id */, value); }
    public ulong ReservationId
    { get => Accessor.GetUInt64(13 /* reservation_id */); set => Accessor.SetUInt64(13 /* reservation_id */, value); }
}