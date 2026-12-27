using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "broken_breakable"
/// </summary>
internal class EventBrokenBreakableImpl : GameEvent<EventBrokenBreakable>, EventBrokenBreakable
{

    public EventBrokenBreakableImpl(nint address) : base(address)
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

    // BREAK_GLASS, BREAK_WOOD, etc
    public byte Material
    { get => (byte)Accessor.GetInt32(0x1E43274Au /* material */); set => Accessor.SetInt32(0x1E43274Au /* material */, value); }
}
