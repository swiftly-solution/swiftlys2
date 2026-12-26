using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_hintmessage"
/// </summary>
internal class EventPlayerHintmessageImpl : GameEvent<EventPlayerHintmessage>, EventPlayerHintmessage
{

    public EventPlayerHintmessageImpl(nint address) : base(address)
    {
    }

    // localizable string of a hint
    public string HintMessage
    { get => Accessor.GetString(0xD295978Au /* hintmessage */); set => Accessor.SetString(0xD295978Au /* hintmessage */, value); }
}
