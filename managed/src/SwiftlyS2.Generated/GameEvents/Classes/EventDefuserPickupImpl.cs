using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "defuser_pickup"
/// </summary>
internal class EventDefuserPickupImpl : GameEvent<EventDefuserPickup>, EventDefuserPickup
{

    public EventDefuserPickupImpl(nint address) : base(address)
    {
    }

    // defuser's entity ID
    public int EntityID
    { get => Accessor.GetInt32(0x8C431576u /* entityid */); set => Accessor.SetInt32(0x8C431576u /* entityid */, value); }

    // player who picked up the defuser
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who picked up the defuser
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who picked up the defuser
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who picked up the defuser
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }
}
