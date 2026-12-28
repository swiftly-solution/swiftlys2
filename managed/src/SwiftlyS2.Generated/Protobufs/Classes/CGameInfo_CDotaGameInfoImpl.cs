using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CGameInfo_CDotaGameInfoImpl : TypedProtobuf<CGameInfo_CDotaGameInfo>, CGameInfo_CDotaGameInfo
{
    public CGameInfo_CDotaGameInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong MatchId
    { get => Accessor.GetUInt64(1 /* match_id */); set => Accessor.SetUInt64(1 /* match_id */, value); }
    public int GameMode
    { get => Accessor.GetInt32(2 /* game_mode */); set => Accessor.SetInt32(2 /* game_mode */, value); }
    public int GameWinner
    { get => Accessor.GetInt32(3 /* game_winner */); set => Accessor.SetInt32(3 /* game_winner */, value); }
    private IProtobufRepeatedFieldSubMessageType<CGameInfo_CDotaGameInfo_CPlayerInfo>? _PlayerInfo;
    public IProtobufRepeatedFieldSubMessageType<CGameInfo_CDotaGameInfo_CPlayerInfo> PlayerInfo
    { get => _PlayerInfo ??= new ProtobufRepeatedFieldSubMessageType<CGameInfo_CDotaGameInfo_CPlayerInfo>(Accessor, 4 /* player_info */); }
    public uint Leagueid
    { get => Accessor.GetUInt32(5 /* leagueid */); set => Accessor.SetUInt32(5 /* leagueid */, value); }
    private IProtobufRepeatedFieldSubMessageType<CGameInfo_CDotaGameInfo_CHeroSelectEvent>? _PicksBans;
    public IProtobufRepeatedFieldSubMessageType<CGameInfo_CDotaGameInfo_CHeroSelectEvent> PicksBans
    { get => _PicksBans ??= new ProtobufRepeatedFieldSubMessageType<CGameInfo_CDotaGameInfo_CHeroSelectEvent>(Accessor, 6 /* picks_bans */); }
    public uint RadiantTeamId
    { get => Accessor.GetUInt32(7 /* radiant_team_id */); set => Accessor.SetUInt32(7 /* radiant_team_id */, value); }
    public uint DireTeamId
    { get => Accessor.GetUInt32(8 /* dire_team_id */); set => Accessor.SetUInt32(8 /* dire_team_id */, value); }
    public string RadiantTeamTag
    { get => Accessor.GetString(9 /* radiant_team_tag */); set => Accessor.SetString(9 /* radiant_team_tag */, value); }
    public string DireTeamTag
    { get => Accessor.GetString(10 /* dire_team_tag */); set => Accessor.SetString(10 /* dire_team_tag */, value); }
    public uint EndTime
    { get => Accessor.GetUInt32(11 /* end_time */); set => Accessor.SetUInt32(11 /* end_time */, value); }
}