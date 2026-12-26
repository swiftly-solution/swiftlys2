using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "dz_item_interaction"
/// </summary>
internal class EventDzItemInteractionImpl : GameEvent<EventDzItemInteraction>, EventDzItemInteraction
{

    public EventDzItemInteractionImpl(nint address) : base(address)
    {
    }

    // player entindex
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player entindex
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player entindex
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player entindex
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // crate entindex
    public short Subject
    { get => (short)Accessor.GetInt32(0x811A298Eu /* subject */); set => Accessor.SetInt32(0x811A298Eu /* subject */, value); }

    // type of crate (metal, wood, or paradrop)
    public string Type
    { get => Accessor.GetString(0x1CF1719Cu /* type */); set => Accessor.SetString(0x1CF1719Cu /* type */, value); }
}
