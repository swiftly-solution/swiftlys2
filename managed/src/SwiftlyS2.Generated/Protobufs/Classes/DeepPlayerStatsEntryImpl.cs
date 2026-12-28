using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class DeepPlayerStatsEntryImpl : TypedProtobuf<DeepPlayerStatsEntry>, DeepPlayerStatsEntry
{
    public DeepPlayerStatsEntryImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public ulong MatchId
    { get => Accessor.GetUInt64(2 /* match_id */); set => Accessor.SetUInt64(2 /* match_id */, value); }
    public uint MmGameMode
    { get => Accessor.GetUInt32(3 /* mm_game_mode */); set => Accessor.SetUInt32(3 /* mm_game_mode */, value); }
    public uint Mapid
    { get => Accessor.GetUInt32(4 /* mapid */); set => Accessor.SetUInt32(4 /* mapid */, value); }
    public bool BStartingCt
    { get => Accessor.GetBool(5 /* b_starting_ct */); set => Accessor.SetBool(5 /* b_starting_ct */, value); }
    public uint MatchOutcome
    { get => Accessor.GetUInt32(6 /* match_outcome */); set => Accessor.SetUInt32(6 /* match_outcome */, value); }
    public uint RoundsWon
    { get => Accessor.GetUInt32(7 /* rounds_won */); set => Accessor.SetUInt32(7 /* rounds_won */, value); }
    public uint RoundsLost
    { get => Accessor.GetUInt32(8 /* rounds_lost */); set => Accessor.SetUInt32(8 /* rounds_lost */, value); }
    public uint StatScore
    { get => Accessor.GetUInt32(9 /* stat_score */); set => Accessor.SetUInt32(9 /* stat_score */, value); }
    public uint StatDeaths
    { get => Accessor.GetUInt32(12 /* stat_deaths */); set => Accessor.SetUInt32(12 /* stat_deaths */, value); }
    public uint StatMvps
    { get => Accessor.GetUInt32(13 /* stat_mvps */); set => Accessor.SetUInt32(13 /* stat_mvps */, value); }
    public uint EnemyKills
    { get => Accessor.GetUInt32(14 /* enemy_kills */); set => Accessor.SetUInt32(14 /* enemy_kills */, value); }
    public uint EnemyHeadshots
    { get => Accessor.GetUInt32(15 /* enemy_headshots */); set => Accessor.SetUInt32(15 /* enemy_headshots */, value); }
    public uint Enemy2ks
    { get => Accessor.GetUInt32(16 /* enemy_2ks */); set => Accessor.SetUInt32(16 /* enemy_2ks */, value); }
    public uint Enemy3ks
    { get => Accessor.GetUInt32(17 /* enemy_3ks */); set => Accessor.SetUInt32(17 /* enemy_3ks */, value); }
    public uint Enemy4ks
    { get => Accessor.GetUInt32(18 /* enemy_4ks */); set => Accessor.SetUInt32(18 /* enemy_4ks */, value); }
    public uint TotalDamage
    { get => Accessor.GetUInt32(19 /* total_damage */); set => Accessor.SetUInt32(19 /* total_damage */, value); }
    public uint EngagementsEntryCount
    { get => Accessor.GetUInt32(23 /* engagements_entry_count */); set => Accessor.SetUInt32(23 /* engagements_entry_count */, value); }
    public uint EngagementsEntryWins
    { get => Accessor.GetUInt32(24 /* engagements_entry_wins */); set => Accessor.SetUInt32(24 /* engagements_entry_wins */, value); }
    public uint Engagements1v1Count
    { get => Accessor.GetUInt32(25 /* engagements_1v1_count */); set => Accessor.SetUInt32(25 /* engagements_1v1_count */, value); }
    public uint Engagements1v1Wins
    { get => Accessor.GetUInt32(26 /* engagements_1v1_wins */); set => Accessor.SetUInt32(26 /* engagements_1v1_wins */, value); }
    public uint Engagements1v2Count
    { get => Accessor.GetUInt32(27 /* engagements_1v2_count */); set => Accessor.SetUInt32(27 /* engagements_1v2_count */, value); }
    public uint Engagements1v2Wins
    { get => Accessor.GetUInt32(28 /* engagements_1v2_wins */); set => Accessor.SetUInt32(28 /* engagements_1v2_wins */, value); }
    public uint UtilityCount
    { get => Accessor.GetUInt32(29 /* utility_count */); set => Accessor.SetUInt32(29 /* utility_count */, value); }
    public uint UtilitySuccess
    { get => Accessor.GetUInt32(30 /* utility_success */); set => Accessor.SetUInt32(30 /* utility_success */, value); }
    public uint FlashCount
    { get => Accessor.GetUInt32(32 /* flash_count */); set => Accessor.SetUInt32(32 /* flash_count */, value); }
    public uint FlashSuccess
    { get => Accessor.GetUInt32(33 /* flash_success */); set => Accessor.SetUInt32(33 /* flash_success */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _Mates;
    public IProtobufRepeatedFieldValueType<uint> Mates
    { get => _Mates ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 34 /* mates */); }
}