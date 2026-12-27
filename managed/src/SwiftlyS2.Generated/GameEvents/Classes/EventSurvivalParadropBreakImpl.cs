using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "survival_paradrop_break"
/// </summary>
internal class EventSurvivalParadropBreakImpl : GameEvent<EventSurvivalParadropBreak>, EventSurvivalParadropBreak
{

    public EventSurvivalParadropBreakImpl(nint address) : base(address)
    {
    }

    public short EntityID
    { get => (short)Accessor.GetInt32(0x8C431576u /* entityid */); set => Accessor.SetInt32(0x8C431576u /* entityid */, value); }
}
