using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "sfuievent"
/// </summary>
internal class EventSfuieventImpl : GameEvent<EventSfuievent>, EventSfuievent
{

    public EventSfuieventImpl(nint address) : base(address)
    {
    }

    public string Action
    { get => Accessor.GetString(0xEFF72ECBu /* action */); set => Accessor.SetString(0xEFF72ECBu /* action */, value); }

    public string Data
    { get => Accessor.GetString(0x2778AA8Eu /* data */); set => Accessor.SetString(0x2778AA8Eu /* data */, value); }

    public byte Slot
    { get => (byte)Accessor.GetInt32(0x80BA03D5u /* slot */); set => Accessor.SetInt32(0x80BA03D5u /* slot */, value); }
}
