using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "nav_blocked"
/// </summary>
internal class EventNavBlockedImpl : GameEvent<EventNavBlocked>, EventNavBlocked
{

    public EventNavBlockedImpl(nint address) : base(address)
    {
    }

    public int Area
    { get => Accessor.GetInt32(0x6C1DFF0Eu /* area */); set => Accessor.SetInt32(0x6C1DFF0Eu /* area */, value); }

    public bool Blocked
    { get => Accessor.GetBool(0x41CA7251u /* blocked */); set => Accessor.SetBool(0x41CA7251u /* blocked */, value); }
}
