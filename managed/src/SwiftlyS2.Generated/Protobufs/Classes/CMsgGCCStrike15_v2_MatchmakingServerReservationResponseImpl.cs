using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingServerReservationResponseImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingServerReservationResponse>, CMsgGCCStrike15_v2_MatchmakingServerReservationResponse
{
    public CMsgGCCStrike15_v2_MatchmakingServerReservationResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Reservationid
    { get => Accessor.GetUInt64(1 /* reservationid */); set => Accessor.SetUInt64(1 /* reservationid */, value); }
    private CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl? _Reservation;
    public CMsgGCCStrike15_v2_MatchmakingGC2ServerReserve Reservation
    { get { var instance = _Reservation ??= new CMsgGCCStrike15_v2_MatchmakingGC2ServerReserveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* reservation */)); return instance; } }
    public string Map
    { get => Accessor.GetString(3 /* map */); set => Accessor.SetString(3 /* map */, value); }
    public ulong GcReservationSent
    { get => Accessor.GetUInt64(4 /* gc_reservation_sent */); set => Accessor.SetUInt64(4 /* gc_reservation_sent */, value); }
    public uint ServerVersion
    { get => Accessor.GetUInt32(5 /* server_version */); set => Accessor.SetUInt32(5 /* server_version */, value); }
    private ServerHltvInfoImpl? _TvInfo;
    public ServerHltvInfo TvInfo
    { get { var instance = _TvInfo ??= new ServerHltvInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* tv_info */)); return instance; } }
    private IProtobufRepeatedFieldValueType<uint>? _RewardPlayerAccounts;
    public IProtobufRepeatedFieldValueType<uint> RewardPlayerAccounts
    { get => _RewardPlayerAccounts ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 7 /* reward_player_accounts */); }
    private IProtobufRepeatedFieldValueType<uint>? _IdlePlayerAccounts;
    public IProtobufRepeatedFieldValueType<uint> IdlePlayerAccounts
    { get => _IdlePlayerAccounts ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 8 /* idle_player_accounts */); }
    public uint RewardItemAttrDefIdx
    { get => Accessor.GetUInt32(9 /* reward_item_attr_def_idx */); set => Accessor.SetUInt32(9 /* reward_item_attr_def_idx */, value); }
    public uint RewardItemAttrValue
    { get => Accessor.GetUInt32(10 /* reward_item_attr_value */); set => Accessor.SetUInt32(10 /* reward_item_attr_value */, value); }
    public uint RewardItemAttrRewardIdx
    { get => Accessor.GetUInt32(11 /* reward_item_attr_reward_idx */); set => Accessor.SetUInt32(11 /* reward_item_attr_reward_idx */, value); }
    public uint RewardDropList
    { get => Accessor.GetUInt32(12 /* reward_drop_list */); set => Accessor.SetUInt32(12 /* reward_drop_list */, value); }
    public string TournamentTag
    { get => Accessor.GetString(13 /* tournament_tag */); set => Accessor.SetString(13 /* tournament_tag */, value); }
    public uint LegacySteamdatagramPort
    { get => Accessor.GetUInt32(14 /* legacy_steamdatagram_port */); set => Accessor.SetUInt32(14 /* legacy_steamdatagram_port */, value); }
    public uint SteamdatagramRouting
    { get => Accessor.GetUInt32(17 /* steamdatagram_routing */); set => Accessor.SetUInt32(17 /* steamdatagram_routing */, value); }
    public uint TestToken
    { get => Accessor.GetUInt32(15 /* test_token */); set => Accessor.SetUInt32(15 /* test_token */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(16 /* flags */); set => Accessor.SetUInt32(16 /* flags */, value); }
    public uint SystemLoad
    { get => Accessor.GetUInt32(18 /* system_load */); set => Accessor.SetUInt32(18 /* system_load */, value); }
    public uint CpusOnline
    { get => Accessor.GetUInt32(19 /* cpus_online */); set => Accessor.SetUInt32(19 /* cpus_online */, value); }
}