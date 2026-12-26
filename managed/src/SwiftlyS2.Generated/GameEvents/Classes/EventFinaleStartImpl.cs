using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "finale_start"
/// </summary>
internal class EventFinaleStartImpl : GameEvent<EventFinaleStart>, EventFinaleStart
{

    public EventFinaleStartImpl(nint address) : base(address)
    {
    }

    public short Rushes
    { get => (short)Accessor.GetInt32(0x47907E0Eu /* rushes */); set => Accessor.SetInt32(0x47907E0Eu /* rushes */, value); }
}
