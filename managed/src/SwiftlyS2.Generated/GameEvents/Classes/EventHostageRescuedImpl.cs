using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hostage_rescued"
/// </summary>
internal class EventHostageRescuedImpl : GameEvent<EventHostageRescued>, EventHostageRescued
{

    public EventHostageRescuedImpl(nint address) : base(address)
    {
    }

    // player who rescued the hostage
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who rescued the hostage
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who rescued the hostage
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who rescued the hostage
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // hostage entity index
    public short Hostage
    { get => (short)Accessor.GetInt32(0x0CCFD6C2u /* hostage */); set => Accessor.SetInt32(0x0CCFD6C2u /* hostage */, value); }

    // rescue site index
    public short Site
    { get => (short)Accessor.GetInt32(0x536A0810u /* site */); set => Accessor.SetInt32(0x536A0810u /* site */, value); }
}
