using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "door_close"
/// </summary>
internal class EventDoorCloseImpl : GameEvent<EventDoorClose>, EventDoorClose
{

    public EventDoorCloseImpl(nint address) : base(address)
    {
    }

    // Who closed the door
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // Who closed the door
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // Who closed the door
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // Who closed the door
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // Is the door a checkpoint door
    public bool Checkpoint
    { get => Accessor.GetBool(0x7A92A8BEu /* checkpoint */); set => Accessor.SetBool(0x7A92A8BEu /* checkpoint */, value); }
}
