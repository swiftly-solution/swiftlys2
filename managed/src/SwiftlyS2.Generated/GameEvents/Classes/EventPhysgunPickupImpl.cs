using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "physgun_pickup"
/// </summary>
internal class EventPhysgunPickupImpl : GameEvent<EventPhysgunPickup>, EventPhysgunPickup
{

    public EventPhysgunPickupImpl(nint address) : base(address)
    {
    }

    // entity picked up
    public nint Target
    { get => Accessor.GetPtr(0x6096A62Fu /* target */); set => Accessor.SetPtr(0x6096A62Fu /* target */, value); }
}
