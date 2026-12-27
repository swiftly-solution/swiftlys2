using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "team_score"
/// team score changed
/// </summary>
internal class EventTeamScoreImpl : GameEvent<EventTeamScore>, EventTeamScore
{

    public EventTeamScoreImpl(nint address) : base(address)
    {
    }

    // team id
    public byte TeamID
    { get => (byte)Accessor.GetInt32(0xACFE9A6Au /* teamid */); set => Accessor.SetInt32(0xACFE9A6Au /* teamid */, value); }

    // total team score
    public short Score
    { get => (short)Accessor.GetInt32(0xB3A63036u /* score */); set => Accessor.SetInt32(0xB3A63036u /* score */, value); }
}
