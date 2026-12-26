using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hostage_hurt"
/// </summary>
internal class EventHostageHurtImpl : GameEvent<EventHostageHurt>, EventHostageHurt
{

    public EventHostageHurtImpl(nint address) : base(address)
    {
    }

    // player who hurt the hostage
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who hurt the hostage
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who hurt the hostage
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who hurt the hostage
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // hostage entity index
    public short Hostage
    { get => (short)Accessor.GetInt32(0x0CCFD6C2u /* hostage */); set => Accessor.SetInt32(0x0CCFD6C2u /* hostage */, value); }
}
