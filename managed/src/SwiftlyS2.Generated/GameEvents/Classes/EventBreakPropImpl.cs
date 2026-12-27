using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "break_prop"
/// </summary>
internal class EventBreakPropImpl : GameEvent<EventBreakProp>, EventBreakProp
{

    public EventBreakPropImpl(nint address) : base(address)
    {
    }

    public int EntIndex
    { get => Accessor.GetInt32(0xCDAC7FC9u /* entindex */); set => Accessor.SetInt32(0xCDAC7FC9u /* entindex */, value); }

    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    public bool PlayerHeld
    { get => Accessor.GetBool(0x1AA7E653u /* player_held */); set => Accessor.SetBool(0x1AA7E653u /* player_held */, value); }

    public bool PlayerThrown
    { get => Accessor.GetBool(0xDE6C4D8Cu /* player_thrown */); set => Accessor.SetBool(0xDE6C4D8Cu /* player_thrown */, value); }

    public bool PlayerDropped
    { get => Accessor.GetBool(0x9CE05B7Fu /* player_dropped */); set => Accessor.SetBool(0x9CE05B7Fu /* player_dropped */, value); }
}
