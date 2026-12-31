using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingServerRoundStatsImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingServerRoundStats>, CMsgGCCStrike15_v2_MatchmakingServerRoundStats
{
    public CMsgGCCStrike15_v2_MatchmakingServerRoundStatsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Reservationid
    { get => Accessor.GetUInt64(1 /* reservationid */); set => Accessor.SetUInt64(1 /* reservationid */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl? _Reservation;
    public CMsgGCCStrike15_v2_MatchmakingGC2ServerReserve Reservation
    { get { var instance = _Reservation ??= new CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* reservation */)); return instance; } }
    public string Map
    { get => Accessor.GetString(3 /* map */); set => Accessor.SetString(3 /* map */, value); }
    public int Round
    { get => Accessor.GetInt32(4 /* round */); set => Accessor.SetInt32(4 /* round */, value); }
    private IProtobufRepeatedFieldValueType<int>? _Kills;
    public IProtobufRepeatedFieldValueType<int> Kills
    { get => _Kills ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 5 /* kills */); }
    private IProtobufRepeatedFieldValueType<int>? _Assists;
    public IProtobufRepeatedFieldValueType<int> Assists
    { get => _Assists ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 6 /* assists */); }
    private IProtobufRepeatedFieldValueType<int>? _Deaths;
    public IProtobufRepeatedFieldValueType<int> Deaths
    { get => _Deaths ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 7 /* deaths */); }
    private IProtobufRepeatedFieldValueType<int>? _Scores;
    public IProtobufRepeatedFieldValueType<int> Scores
    { get => _Scores ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 8 /* scores */); }
    private IProtobufRepeatedFieldValueType<int>? _Pings;
    public IProtobufRepeatedFieldValueType<int> Pings
    { get => _Pings ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 9 /* pings */); }
    public int RoundResult
    { get => Accessor.GetInt32(10 /* round_result */); set => Accessor.SetInt32(10 /* round_result */, value); }
    public int MatchResult
    { get => Accessor.GetInt32(11 /* match_result */); set => Accessor.SetInt32(11 /* match_result */, value); }
    private IProtobufRepeatedFieldValueType<int>? _TeamScores;
    public IProtobufRepeatedFieldValueType<int> TeamScores
    { get => _TeamScores ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 12 /* team_scores */); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ServerConfirmImpl? _Confirm;
    public CMsgGCCStrike15_v2_MatchmakingGC2ServerConfirm Confirm
    { get { var instance = _Confirm ??= new CMsgGCCStrike15_v2_MatchmakingGC2ServerConfirmImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 13 /* confirm */)); return instance; } }
    public int ReservationStage
    { get => Accessor.GetInt32(14 /* reservation_stage */); set => Accessor.SetInt32(14 /* reservation_stage */, value); }
    public int MatchDuration
    { get => Accessor.GetInt32(15 /* match_duration */); set => Accessor.SetInt32(15 /* match_duration */, value); }
    private IProtobufRepeatedFieldValueType<int>? _EnemyKills;
    public IProtobufRepeatedFieldValueType<int> EnemyKills
    { get => _EnemyKills ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 16 /* enemy_kills */); }
    private IProtobufRepeatedFieldValueType<int>? _EnemyHeadshots;
    public IProtobufRepeatedFieldValueType<int> EnemyHeadshots
    { get => _EnemyHeadshots ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 17 /* enemy_headshots */); }
    private IProtobufRepeatedFieldValueType<int>? _Enemy3ks;
    public IProtobufRepeatedFieldValueType<int> Enemy3ks
    { get => _Enemy3ks ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 18 /* enemy_3ks */); }
    private IProtobufRepeatedFieldValueType<int>? _Enemy4ks;
    public IProtobufRepeatedFieldValueType<int> Enemy4ks
    { get => _Enemy4ks ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 19 /* enemy_4ks */); }
    private IProtobufRepeatedFieldValueType<int>? _Enemy5ks;
    public IProtobufRepeatedFieldValueType<int> Enemy5ks
    { get => _Enemy5ks ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 20 /* enemy_5ks */); }
    private IProtobufRepeatedFieldValueType<int>? _Mvps;
    public IProtobufRepeatedFieldValueType<int> Mvps
    { get => _Mvps ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 21 /* mvps */); }
    public uint SpectatorsCount
    { get => Accessor.GetUInt32(22 /* spectators_count */); set => Accessor.SetUInt32(22 /* spectators_count */, value); }
    public uint SpectatorsCountTv
    { get => Accessor.GetUInt32(23 /* spectators_count_tv */); set => Accessor.SetUInt32(23 /* spectators_count_tv */, value); }
    public uint SpectatorsCountLnk
    { get => Accessor.GetUInt32(24 /* spectators_count_lnk */); set => Accessor.SetUInt32(24 /* spectators_count_lnk */, value); }
    private IProtobufRepeatedFieldValueType<int>? _EnemyKillsAgg;
    public IProtobufRepeatedFieldValueType<int> EnemyKillsAgg
    { get => _EnemyKillsAgg ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 25 /* enemy_kills_agg */); }
    private CMsgGCCStrike15_v2_MatchmakingServerRoundStats_DropInfoImpl? _DropInfo;
    public CMsgGCCStrike15_v2_MatchmakingServerRoundStats_DropInfo DropInfo
    { get { var instance = _DropInfo ??= new CMsgGCCStrike15_v2_MatchmakingServerRoundStats_DropInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 26 /* drop_info */)); return instance; } }
    public bool BSwitchedTeams
    { get => Accessor.GetBool(27 /* b_switched_teams */); set => Accessor.SetBool(27 /* b_switched_teams */, value); }
    private IProtobufRepeatedFieldValueType<int>? _Enemy2ks;
    public IProtobufRepeatedFieldValueType<int> Enemy2ks
    { get => _Enemy2ks ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 28 /* enemy_2ks */); }
    private IProtobufRepeatedFieldValueType<int>? _PlayerSpawned;
    public IProtobufRepeatedFieldValueType<int> PlayerSpawned
    { get => _PlayerSpawned ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 29 /* player_spawned */); }
    private IProtobufRepeatedFieldValueType<int>? _TeamSpawnCount;
    public IProtobufRepeatedFieldValueType<int> TeamSpawnCount
    { get => _TeamSpawnCount ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 30 /* team_spawn_count */); }
    public uint MaxRounds
    { get => Accessor.GetUInt32(31 /* max_rounds */); set => Accessor.SetUInt32(31 /* max_rounds */, value); }
    public int MapId
    { get => Accessor.GetInt32(32 /* map_id */); set => Accessor.SetInt32(32 /* map_id */, value); }
}