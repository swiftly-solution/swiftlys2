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

    public IProtobufRepeatedFieldValueType<uint> AccountIds
    { get => new ProtobufRepeatedFieldValueType<uint>(Accessor, 1 /* account_ids */); }
    public uint GameType
    { get => Accessor.GetUInt32(2 /* game_type */); set => Accessor.SetUInt32(2 /* game_type */, value); }
    public ulong MatchId
    { get => Accessor.GetUInt64(3 /* match_id */); set => Accessor.SetUInt64(3 /* match_id */, value); }
    public uint ServerVersion
    { get => Accessor.GetUInt32(4 /* server_version */); set => Accessor.SetUInt32(4 /* server_version */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(18 /* flags */); set => Accessor.SetUInt32(18 /* flags */, value); }
    public IProtobufRepeatedFieldSubMessageType<PlayerRankingInfo> Rankings
    { get => new ProtobufRepeatedFieldSubMessageType<PlayerRankingInfo>(Accessor, 5 /* rankings */); }
    public ulong EncryptionKey
    { get => Accessor.GetUInt64(6 /* encryption_key */); set => Accessor.SetUInt64(6 /* encryption_key */, value); }
    public ulong EncryptionKeyPub
    { get => Accessor.GetUInt64(7 /* encryption_key_pub */); set => Accessor.SetUInt64(7 /* encryption_key_pub */, value); }
    public IProtobufRepeatedFieldValueType<uint> PartyIds
    { get => new ProtobufRepeatedFieldValueType<uint>(Accessor, 8 /* party_ids */); }
    public IProtobufRepeatedFieldSubMessageType<IpAddressMask> Whitelist
    { get => new ProtobufRepeatedFieldSubMessageType<IpAddressMask>(Accessor, 9 /* whitelist */); }
    public ulong TvMasterSteamid
    { get => Accessor.GetUInt64(10 /* tv_master_steamid */); set => Accessor.SetUInt64(10 /* tv_master_steamid */, value); }
    public TournamentEvent TournamentEvent
    { get => new TournamentEventImpl(NativeNetMessages.GetNestedMessage(Address, 11 /* tournament_event */), false); }
    public IProtobufRepeatedFieldSubMessageType<TournamentTeam> TournamentTeams
    { get => new ProtobufRepeatedFieldSubMessageType<TournamentTeam>(Accessor, 12 /* tournament_teams */); }
    public IProtobufRepeatedFieldValueType<uint> TournamentCastersAccountIds
    { get => new ProtobufRepeatedFieldValueType<uint>(Accessor, 13 /* tournament_casters_account_ids */); }
    public ulong TvRelaySteamid
    { get => Accessor.GetUInt64(14 /* tv_relay_steamid */); set => Accessor.SetUInt64(14 /* tv_relay_steamid */, value); }
    public CPreMatchInfoData PreMatchData
    { get => new CPreMatchInfoDataImpl(NativeNetMessages.GetNestedMessage(Address, 15 /* pre_match_data */), false); }
    public uint TvControl
    { get => Accessor.GetUInt32(17 /* tv_control */); set => Accessor.SetUInt32(17 /* tv_control */, value); }
    public IProtobufRepeatedFieldSubMessageType<OperationalVarValue> OpVarValues
    { get => new ProtobufRepeatedFieldSubMessageType<OperationalVarValue>(Accessor, 19 /* op_var_values */); }
    public uint SocacheControl
    { get => Accessor.GetUInt32(20 /* socache_control */); set => Accessor.SetUInt32(20 /* socache_control */, value); }
    public IProtobufRepeatedFieldValueType<int> TeammateColors
    { get => new ProtobufRepeatedFieldValueType<int>(Accessor, 21 /* teammate_colors */); }
    public uint MatchIdAdditional
    { get => Accessor.GetUInt32(22 /* match_id_additional */); set => Accessor.SetUInt32(22 /* match_id_additional */, value); }
    public IProtobufRepeatedFieldValueType<string> ClanTags
    { get => new ProtobufRepeatedFieldValueType<string>(Accessor, 23 /* clan_tags */); }
}