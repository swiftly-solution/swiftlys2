using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hostage_killed"
/// </summary>
internal class EventHostageKilledImpl : GameEvent<EventHostageKilled>, EventHostageKilled
{

    public EventHostageKilledImpl(nint address) : base(address)
    {
    }

    // player who killed the hostage
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who killed the hostage
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who killed the hostage
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who killed the hostage
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // hostage entity index
    public short Hostage
    { get => (short)Accessor.GetInt32(0x0CCFD6C2u /* hostage */); set => Accessor.SetInt32(0x0CCFD6C2u /* hostage */, value); }
}
