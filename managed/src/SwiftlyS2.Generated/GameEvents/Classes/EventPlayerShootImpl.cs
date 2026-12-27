using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_shoot"
/// player shoot his weapon
/// </summary>
internal class EventPlayerShootImpl : GameEvent<EventPlayerShoot>, EventPlayerShoot
{

    public EventPlayerShootImpl(nint address) : base(address)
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

    // weapon ID
    public byte Weapon
    { get => (byte)Accessor.GetInt32(0xEBDE2B13u /* weapon */); set => Accessor.SetInt32(0xEBDE2B13u /* weapon */, value); }

    // weapon mode
    public byte Mode
    { get => (byte)Accessor.GetInt32(0xE90A819Cu /* mode */); set => Accessor.SetInt32(0xE90A819Cu /* mode */, value); }
}
