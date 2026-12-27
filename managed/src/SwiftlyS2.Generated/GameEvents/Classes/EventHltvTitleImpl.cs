using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_title"
/// </summary>
internal class EventHltvTitleImpl : GameEvent<EventHltvTitle>, EventHltvTitle
{

    public EventHltvTitleImpl(nint address) : base(address)
    {
    }

    public string Text
    { get => Accessor.GetString(0x1DA5E0B4u /* text */); set => Accessor.SetString(0x1DA5E0B4u /* text */, value); }
}
