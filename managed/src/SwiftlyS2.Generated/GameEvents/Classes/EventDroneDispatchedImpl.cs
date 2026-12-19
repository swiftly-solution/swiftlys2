using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "drone_dispatched"
/// </summary>
internal class EventDroneDispatchedImpl : GameEvent<EventDroneDispatched>, EventDroneDispatched
{

    public EventDroneDispatchedImpl(nint address) : base(address)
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

    public short Priority
    { get => (short)Accessor.GetInt32(0x33631172u /* priority */); set => Accessor.SetInt32(0x33631172u /* priority */, value); }

    public short DroneDispatched
    { get => (short)Accessor.GetInt32(0xC9363EF4u /* drone_dispatched */); set => Accessor.SetInt32(0xC9363EF4u /* drone_dispatched */, value); }
}
