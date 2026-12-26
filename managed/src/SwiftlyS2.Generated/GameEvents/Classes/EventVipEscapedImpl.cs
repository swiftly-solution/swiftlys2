using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "vip_escaped"
/// </summary>
internal class EventVipEscapedImpl : GameEvent<EventVipEscaped>, EventVipEscaped
{

    public EventVipEscapedImpl(nint address) : base(address)
    {
    }

    // player who was the VIP
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who was the VIP
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who was the VIP
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who was the VIP
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }
}
