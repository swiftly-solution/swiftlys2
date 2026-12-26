using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "drone_cargo_detached"
/// </summary>
internal class EventDroneCargoDetachedImpl : GameEvent<EventDroneCargoDetached>, EventDroneCargoDetached
{

    public EventDroneCargoDetachedImpl(nint address) : base(address)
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

    public short Cargo
    { get => (short)Accessor.GetInt32(0xF37B42A9u /* cargo */); set => Accessor.SetInt32(0xF37B42A9u /* cargo */, value); }

    public bool Delivered
    { get => Accessor.GetBool(0x5E2A5F87u /* delivered */); set => Accessor.SetBool(0x5E2A5F87u /* delivered */, value); }
}
