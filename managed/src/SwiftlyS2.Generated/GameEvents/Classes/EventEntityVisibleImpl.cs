using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "entity_visible"
/// </summary>
internal class EventEntityVisibleImpl : GameEvent<EventEntityVisible>, EventEntityVisible
{

    public EventEntityVisibleImpl(nint address) : base(address)
    {
    }

    // The player who sees the entity
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // The player who sees the entity
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // The player who sees the entity
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // The player who sees the entity
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // Entindex of the entity they see
    public int Subject
    { get => Accessor.GetInt32(0x811A298Eu /* subject */); set => Accessor.SetInt32(0x811A298Eu /* subject */, value); }

    // Classname of the entity they see
    public string ClassName
    { get => Accessor.GetString(0xC61B1C62u /* classname */); set => Accessor.SetString(0xC61B1C62u /* classname */, value); }

    // name of the entity they see
    public string EntityName
    { get => Accessor.GetString(0xE58E91FCu /* entityname */); set => Accessor.SetString(0xE58E91FCu /* entityname */, value); }
}
