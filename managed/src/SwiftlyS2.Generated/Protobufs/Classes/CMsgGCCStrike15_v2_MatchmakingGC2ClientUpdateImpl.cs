using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdateImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate>, CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate
{
    public CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdateImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Matchmaking
    { get => Accessor.GetInt32(1 /* matchmaking */); set => Accessor.SetInt32(1 /* matchmaking */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _WaitingAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> WaitingAccountIdSessions
    { get => _WaitingAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 2 /* waiting_account_id_sessions */); }
    public string Error
    { get => Accessor.GetString(3 /* error */); set => Accessor.SetString(3 /* error */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _OngoingmatchAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> OngoingmatchAccountIdSessions
    { get => _OngoingmatchAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 6 /* ongoingmatch_account_id_sessions */); }
    private GlobalStatisticsImpl? _GlobalStats;
    public GlobalStatistics GlobalStats
    { get { var instance = _GlobalStats ??= new GlobalStatisticsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 7 /* global_stats */)); return instance; } }
    private IProtobufRepeatedFieldValueType<uint>? _FailpingAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> FailpingAccountIdSessions
    { get => _FailpingAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 8 /* failping_account_id_sessions */); }
    private IProtobufRepeatedFieldValueType<uint>? _PenaltyAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> PenaltyAccountIdSessions
    { get => _PenaltyAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 9 /* penalty_account_id_sessions */); }
    private IProtobufRepeatedFieldValueType<uint>? _FailreadyAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> FailreadyAccountIdSessions
    { get => _FailreadyAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 10 /* failready_account_id_sessions */); }
    private IProtobufRepeatedFieldValueType<uint>? _VacbannedAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> VacbannedAccountIdSessions
    { get => _VacbannedAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 11 /* vacbanned_account_id_sessions */); }
    private IpAddressMaskImpl? _ServerIpaddressMask;
    public IpAddressMask ServerIpaddressMask
    { get { var instance = _ServerIpaddressMask ??= new IpAddressMaskImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 12 /* server_ipaddress_mask */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate_Note>? _Notes;
    public IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate_Note> Notes
    { get => _Notes ??= new ProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate_Note>(Accessor, 13 /* notes */); }
    private IProtobufRepeatedFieldValueType<uint>? _PenaltyAccountIdSessionsGreen;
    public IProtobufRepeatedFieldValueType<uint> PenaltyAccountIdSessionsGreen
    { get => _PenaltyAccountIdSessionsGreen ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 14 /* penalty_account_id_sessions_green */); }
    private IProtobufRepeatedFieldValueType<uint>? _InsufficientlevelSessions;
    public IProtobufRepeatedFieldValueType<uint> InsufficientlevelSessions
    { get => _InsufficientlevelSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 15 /* insufficientlevel_sessions */); }
    private IProtobufRepeatedFieldValueType<uint>? _VsncheckAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> VsncheckAccountIdSessions
    { get => _VsncheckAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 16 /* vsncheck_account_id_sessions */); }
    private IProtobufRepeatedFieldValueType<uint>? _LauncherMismatchSessions;
    public IProtobufRepeatedFieldValueType<uint> LauncherMismatchSessions
    { get => _LauncherMismatchSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 17 /* launcher_mismatch_sessions */); }
    private IProtobufRepeatedFieldValueType<uint>? _InsecureAccountIdSessions;
    public IProtobufRepeatedFieldValueType<uint> InsecureAccountIdSessions
    { get => _InsecureAccountIdSessions ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 18 /* insecure_account_id_sessions */); }
}