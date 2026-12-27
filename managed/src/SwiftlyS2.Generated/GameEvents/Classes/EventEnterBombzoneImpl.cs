using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "enter_bombzone"
/// </summary>
internal class EventEnterBombzoneImpl : GameEvent<EventEnterBombzone>, EventEnterBombzone
{

    public EventEnterBombzoneImpl(nint address) : base(address)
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

    public bool HasBomb
    { get => Accessor.GetBool(0xBB9A835Cu /* hasbomb */); set => Accessor.SetBool(0xBB9A835Cu /* hasbomb */, value); }

    public bool IsPlanted
    { get => Accessor.GetBool(0xDB39E94Au /* isplanted */); set => Accessor.SetBool(0xDB39E94Au /* isplanted */, value); }
}
