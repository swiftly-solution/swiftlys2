using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_score"
/// players scores changed
/// </summary>
internal class EventPlayerScoreImpl : GameEvent<EventPlayerScore>, EventPlayerScore
{

    public EventPlayerScoreImpl(nint address) : base(address)
    {
    }

    // user ID on server
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // user ID on server
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // user ID on server
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // user ID on server
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // # of kills
    public short Kills
    { get => (short)Accessor.GetInt32(0x5A43D453u /* kills */); set => Accessor.SetInt32(0x5A43D453u /* kills */, value); }

    // # of deaths
    public short Deaths
    { get => (short)Accessor.GetInt32(0x8B9B0622u /* deaths */); set => Accessor.SetInt32(0x8B9B0622u /* deaths */, value); }

    // total game score
    public short Score
    { get => (short)Accessor.GetInt32(0xB3A63036u /* score */); set => Accessor.SetInt32(0xB3A63036u /* score */, value); }
}
