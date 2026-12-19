using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "team_info"
/// info about team
/// </summary>
internal class EventTeamInfoImpl : GameEvent<EventTeamInfo>, EventTeamInfo
{

    public EventTeamInfoImpl(nint address) : base(address)
    {
    }

    // unique team id
    public byte TeamID
    { get => (byte)Accessor.GetInt32(0xACFE9A6Au /* teamid */); set => Accessor.SetInt32(0xACFE9A6Au /* teamid */, value); }

    // team name eg "Team Blue"
    public string Teamname
    { get => Accessor.GetString(0x9DEDE05Au /* teamname */); set => Accessor.SetString(0x9DEDE05Au /* teamname */, value); }
}
