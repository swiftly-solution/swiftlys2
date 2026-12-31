using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingGC2ServerReserve>, CMsgGCCStrike15_v2_MatchmakingGC2ServerReserve
{
    public CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldValueType<uint>? _AccountIds;
    public IProtobufRepeatedFieldValueType<uint> AccountIds
    { get => _AccountIds ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 1 /* account_ids */); }
    public uint GameType
    { get => Accessor.GetUInt32(2 /* game_type */); set => Accessor.SetUInt32(2 /* game_type */, value); }
    public ulong MatchId
    { get => Accessor.GetUInt64(3 /* match_id */); set => Accessor.SetUInt64(3 /* match_id */, value); }
    public uint ServerVersion
    { get => Accessor.GetUInt32(4 /* server_version */); set => Accessor.SetUInt32(4 /* server_version */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(18 /* flags */); set => Accessor.SetUInt32(18 /* flags */, value); }
    private IProtobufRepeatedFieldSubMessageType<PlayerRankingInfo>? _Rankings;
    public IProtobufRepeatedFieldSubMessageType<PlayerRankingInfo> Rankings
    { get => _Rankings ??= new ProtobufRepeatedFieldSubMessageType<PlayerRankingInfo>(Accessor, 5 /* rankings */); }
    public ulong EncryptionKey
    { get => Accessor.GetUInt64(6 /* encryption_key */); set => Accessor.SetUInt64(6 /* encryption_key */, value); }
    public ulong EncryptionKeyPub
    { get => Accessor.GetUInt64(7 /* encryption_key_pub */); set => Accessor.SetUInt64(7 /* encryption_key_pub */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _PartyIds;
    public IProtobufRepeatedFieldValueType<uint> PartyIds
    { get => _PartyIds ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 8 /* party_ids */); }
    private IProtobufRepeatedFieldSubMessageType<IpAddressMask>? _Whitelist;
    public IProtobufRepeatedFieldSubMessageType<IpAddressMask> Whitelist
    { get => _Whitelist ??= new ProtobufRepeatedFieldSubMessageType<IpAddressMask>(Accessor, 9 /* whitelist */); }
    public ulong TvMasterSteamid
    { get => Accessor.GetUInt64(10 /* tv_master_steamid */); set => Accessor.SetUInt64(10 /* tv_master_steamid */, value); }
    private TournamentEventImpl? _TournamentEvent;
    public TournamentEvent TournamentEvent
    { get { var instance = _TournamentEvent ??= new TournamentEventImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 11 /* tournament_event */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<TournamentTeam>? _TournamentTeams;
    public IProtobufRepeatedFieldSubMessageType<TournamentTeam> TournamentTeams
    { get => _TournamentTeams ??= new ProtobufRepeatedFieldSubMessageType<TournamentTeam>(Accessor, 12 /* tournament_teams */); }
    private IProtobufRepeatedFieldValueType<uint>? _TournamentCastersAccountIds;
    public IProtobufRepeatedFieldValueType<uint> TournamentCastersAccountIds
    { get => _TournamentCastersAccountIds ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 13 /* tournament_casters_account_ids */); }
    public ulong TvRelaySteamid
    { get => Accessor.GetUInt64(14 /* tv_relay_steamid */); set => Accessor.SetUInt64(14 /* tv_relay_steamid */, value); }
    private CPreMatchInfoDataImpl? _PreMatchData;
    public CPreMatchInfoData PreMatchData
    { get { var instance = _PreMatchData ??= new CPreMatchInfoDataImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 15 /* pre_match_data */)); return instance; } }
    public uint TvControl
    { get => Accessor.GetUInt32(17 /* tv_control */); set => Accessor.SetUInt32(17 /* tv_control */, value); }
    private IProtobufRepeatedFieldSubMessageType<OperationalVarValue>? _OpVarValues;
    public IProtobufRepeatedFieldSubMessageType<OperationalVarValue> OpVarValues
    { get => _OpVarValues ??= new ProtobufRepeatedFieldSubMessageType<OperationalVarValue>(Accessor, 19 /* op_var_values */); }
    public uint SocacheControl
    { get => Accessor.GetUInt32(20 /* socache_control */); set => Accessor.SetUInt32(20 /* socache_control */, value); }
    private IProtobufRepeatedFieldValueType<int>? _TeammateColors;
    public IProtobufRepeatedFieldValueType<int> TeammateColors
    { get => _TeammateColors ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 21 /* teammate_colors */); }
    public uint MatchIdAdditional
    { get => Accessor.GetUInt32(22 /* match_id_additional */); set => Accessor.SetUInt32(22 /* match_id_additional */, value); }
    private IProtobufRepeatedFieldValueType<string>? _ClanTags;
    public IProtobufRepeatedFieldValueType<string> ClanTags
    { get => _ClanTags ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 23 /* clan_tags */); }
}