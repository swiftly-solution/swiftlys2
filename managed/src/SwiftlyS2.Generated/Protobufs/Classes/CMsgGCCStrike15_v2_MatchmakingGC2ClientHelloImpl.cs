using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingGC2ClientHelloImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingGC2ClientHello>, CMsgGCCStrike15_v2_MatchmakingGC2ClientHello
{
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientHelloImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl? _Ongoingmatch;
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientReserve Ongoingmatch
    { get { var instance = _Ongoingmatch ??= new CMsgGCCStrike15_v2_MatchmakingGC2ClientReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* ongoingmatch */)); return instance; } }
    private GlobalStatisticsImpl? _GlobalStats;
    public GlobalStatistics GlobalStats
    { get { var instance = _GlobalStats ??= new GlobalStatisticsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* global_stats */)); return instance; } }
    public uint PenaltySeconds
    { get => Accessor.GetUInt32(4 /* penalty_seconds */); set => Accessor.SetUInt32(4 /* penalty_seconds */, value); }
    public uint PenaltyReason
    { get => Accessor.GetUInt32(5 /* penalty_reason */); set => Accessor.SetUInt32(5 /* penalty_reason */, value); }
    public int VacBanned
    { get => Accessor.GetInt32(6 /* vac_banned */); set => Accessor.SetInt32(6 /* vac_banned */, value); }
    private PlayerRankingInfoImpl? _Ranking;
    public PlayerRankingInfo Ranking
    { get { var instance = _Ranking ??= new PlayerRankingInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 7 /* ranking */)); return instance; } }
    private PlayerCommendationInfoImpl? _Commendation;
    public PlayerCommendationInfo Commendation
    { get { var instance = _Commendation ??= new PlayerCommendationInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 8 /* commendation */)); return instance; } }
    private PlayerMedalsInfoImpl? _Medals;
    public PlayerMedalsInfo Medals
    { get { var instance = _Medals ??= new PlayerMedalsInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 9 /* medals */)); return instance; } }
    private TournamentEventImpl? _MyCurrentEvent;
    public TournamentEvent MyCurrentEvent
    { get { var instance = _MyCurrentEvent ??= new TournamentEventImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 10 /* my_current_event */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<TournamentTeam>? _MyCurrentEventTeams;
    public IProtobufRepeatedFieldSubMessageType<TournamentTeam> MyCurrentEventTeams
    { get => _MyCurrentEventTeams ??= new ProtobufRepeatedFieldSubMessageType<TournamentTeam>(Accessor, 11 /* my_current_event_teams */); }
    private TournamentTeamImpl? _MyCurrentTeam;
    public TournamentTeam MyCurrentTeam
    { get { var instance = _MyCurrentTeam ??= new TournamentTeamImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 12 /* my_current_team */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<TournamentEvent>? _MyCurrentEventStages;
    public IProtobufRepeatedFieldSubMessageType<TournamentEvent> MyCurrentEventStages
    { get => _MyCurrentEventStages ??= new ProtobufRepeatedFieldSubMessageType<TournamentEvent>(Accessor, 13 /* my_current_event_stages */); }
    public uint SurveyVote
    { get => Accessor.GetUInt32(14 /* survey_vote */); set => Accessor.SetUInt32(14 /* survey_vote */, value); }
    private AccountActivityImpl? _Activity;
    public AccountActivity Activity
    { get { var instance = _Activity ??= new AccountActivityImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 15 /* activity */)); return instance; } }
    public int PlayerLevel
    { get => Accessor.GetInt32(17 /* player_level */); set => Accessor.SetInt32(17 /* player_level */, value); }
    public int PlayerCurXp
    { get => Accessor.GetInt32(18 /* player_cur_xp */); set => Accessor.SetInt32(18 /* player_cur_xp */, value); }
    public int PlayerXpBonusFlags
    { get => Accessor.GetInt32(19 /* player_xp_bonus_flags */); set => Accessor.SetInt32(19 /* player_xp_bonus_flags */, value); }
    private IProtobufRepeatedFieldSubMessageType<PlayerRankingInfo>? _Rankings;
    public IProtobufRepeatedFieldSubMessageType<PlayerRankingInfo> Rankings
    { get => _Rankings ??= new ProtobufRepeatedFieldSubMessageType<PlayerRankingInfo>(Accessor, 20 /* rankings */); }
    public ulong Owcaseid
    { get => Accessor.GetUInt64(21 /* owcaseid */); set => Accessor.SetUInt64(21 /* owcaseid */, value); }
}