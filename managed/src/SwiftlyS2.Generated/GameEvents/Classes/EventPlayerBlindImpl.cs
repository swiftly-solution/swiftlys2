using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_blind"
/// </summary>
internal class EventPlayerBlindImpl : GameEvent<EventPlayerBlind>, EventPlayerBlind
{

    public EventPlayerBlindImpl(nint address) : base(address)
    {
    }

    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // user ID who threw the flash
    public CCSPlayerController AttackerController
    { get => Accessor.GetPlayerController(0xC819DD8Au /* attacker */); }

    // user ID who threw the flash
    public CCSPlayerPawn AttackerPawn
    { get => Accessor.GetPlayerPawn(0xC819DD8Au /* attacker */); }

    // user ID who threw the flash
    public IPlayer? AttackerPlayer
    { get => Accessor.GetPlayer(0xC819DD8Au /* attacker */); }

    // user ID who threw the flash
    public int Attacker
    { get => Accessor.GetInt32(0xC819DD8Au /* attacker */); set => Accessor.SetInt32(0xC819DD8Au /* attacker */, value); }

    // the flashbang going off
    public short EntityID
    { get => (short)Accessor.GetInt32(0x8C431576u /* entityid */); set => Accessor.SetInt32(0x8C431576u /* entityid */, value); }

    public float BlindDuration
    { get => Accessor.GetFloat(0x9B33C788u /* blind_duration */); set => Accessor.SetFloat(0x9B33C788u /* blind_duration */, value); }
}
