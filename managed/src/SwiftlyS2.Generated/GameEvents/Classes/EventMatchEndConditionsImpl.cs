using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "match_end_conditions"
/// </summary>
internal class EventMatchEndConditionsImpl : GameEvent<EventMatchEndConditions>, EventMatchEndConditions
{

    public EventMatchEndConditionsImpl(nint address) : base(address)
    {
    }

    public int Frags
    { get => Accessor.GetInt32(0x37BE1D96u /* frags */); set => Accessor.SetInt32(0x37BE1D96u /* frags */, value); }

    public int MaxRounds
    { get => Accessor.GetInt32(0xA4282C6Bu /* max_rounds */); set => Accessor.SetInt32(0xA4282C6Bu /* max_rounds */, value); }

    public int WinRounds
    { get => Accessor.GetInt32(0xA5229320u /* win_rounds */); set => Accessor.SetInt32(0xA5229320u /* win_rounds */, value); }

    public int Time
    { get => Accessor.GetInt32(0x964485CCu /* time */); set => Accessor.SetInt32(0x964485CCu /* time */, value); }
}
