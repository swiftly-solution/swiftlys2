using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "game_newmap"
/// send when new map is completely loaded
/// </summary>
internal class EventGameNewmapImpl : GameEvent<EventGameNewmap>, EventGameNewmap
{

    public EventGameNewmapImpl(nint address) : base(address)
    {
    }

    // map name
    public string MapName
    { get => Accessor.GetString(0x111833ABu /* mapname */); set => Accessor.SetString(0x111833ABu /* mapname */, value); }

    // true if this is a transition from one map to another
    public bool Transition
    { get => Accessor.GetBool(0x7E3C24CCu /* transition */); set => Accessor.SetBool(0x7E3C24CCu /* transition */, value); }
}
