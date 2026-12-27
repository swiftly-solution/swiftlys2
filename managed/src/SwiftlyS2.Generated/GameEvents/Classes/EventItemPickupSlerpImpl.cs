using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "item_pickup_slerp"
/// </summary>
internal class EventItemPickupSlerpImpl : GameEvent<EventItemPickupSlerp>, EventItemPickupSlerp
{

    public EventItemPickupSlerpImpl(nint address) : base(address)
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

    public short Index
    { get => (short)Accessor.GetInt32(0x6DAE74CDu /* index */); set => Accessor.SetInt32(0x6DAE74CDu /* index */, value); }

    public short Behavior
    { get => (short)Accessor.GetInt32(0x92FF5170u /* behavior */); set => Accessor.SetInt32(0x92FF5170u /* behavior */, value); }
}
