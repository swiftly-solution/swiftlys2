using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_team"
/// </summary>
internal class EventPlayerTeamImpl : GameEvent<EventPlayerTeam>, EventPlayerTeam
{

    public EventPlayerTeamImpl(nint address) : base(address)
    {
    }

    // player
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // team id
    public byte Team
    { get => (byte)Accessor.GetInt32(0xCEF285B0u /* team */); set => Accessor.SetInt32(0xCEF285B0u /* team */, value); }

    // old team id
    public byte OldTeam
    { get => (byte)Accessor.GetInt32(0xA793938Cu /* oldteam */); set => Accessor.SetInt32(0xA793938Cu /* oldteam */, value); }

    // team change because player disconnects
    public bool Disconnect
    { get => Accessor.GetBool(0x44F8FCF0u /* disconnect */); set => Accessor.SetBool(0x44F8FCF0u /* disconnect */, value); }

    public bool Silent
    { get => Accessor.GetBool(0xEA7957B6u /* silent */); set => Accessor.SetBool(0xEA7957B6u /* silent */, value); }

    public string Name
    { get => Accessor.GetString(0x70E8F456u /* name */); set => Accessor.SetString(0x70E8F456u /* name */, value); }

    // true if player is a bot
    public bool IsBot
    { get => Accessor.GetBool(0x00E1F3D1u /* isbot */); set => Accessor.SetBool(0x00E1F3D1u /* isbot */, value); }
}
