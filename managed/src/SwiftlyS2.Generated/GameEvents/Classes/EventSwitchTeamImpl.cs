using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "switch_team"
/// </summary>
internal class EventSwitchTeamImpl : GameEvent<EventSwitchTeam>, EventSwitchTeam
{

    public EventSwitchTeamImpl(nint address) : base(address)
    {
    }

    // number of active players on both T and CT
    public short NumPlayers
    { get => (short)Accessor.GetInt32(0x17169222u /* numPlayers */); set => Accessor.SetInt32(0x17169222u /* numPlayers */, value); }

    // number of spectators
    public short NumSpectators
    { get => (short)Accessor.GetInt32(0xFA1AFB03u /* numSpectators */); set => Accessor.SetInt32(0xFA1AFB03u /* numSpectators */, value); }

    // average rank of human players
    public short AvgRank
    { get => (short)Accessor.GetInt32(0xED079652u /* avg_rank */); set => Accessor.SetInt32(0xED079652u /* avg_rank */, value); }

    public short NumTSlotsFree
    { get => (short)Accessor.GetInt32(0xA336266Cu /* numTSlotsFree */); set => Accessor.SetInt32(0xA336266Cu /* numTSlotsFree */, value); }

    public short NumCTSlotsFree
    { get => (short)Accessor.GetInt32(0xA0E5F9CBu /* numCTSlotsFree */); set => Accessor.SetInt32(0xA0E5F9CBu /* numCTSlotsFree */, value); }
}
