using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_changed_mode"
/// </summary>
internal class EventHltvChangedModeImpl : GameEvent<EventHltvChangedMode>, EventHltvChangedMode
{

    public EventHltvChangedModeImpl(nint address) : base(address)
    {
    }

    public int OldMode
    { get => Accessor.GetInt32(0x1AF8363Eu /* oldmode */); set => Accessor.SetInt32(0x1AF8363Eu /* oldmode */, value); }

    public int NewMode
    { get => Accessor.GetInt32(0xE8B610D9u /* newmode */); set => Accessor.SetInt32(0xE8B610D9u /* newmode */, value); }

    public int ObsTarget
    { get => Accessor.GetInt32(0xCBA57254u /* obs_target */); set => Accessor.SetInt32(0xCBA57254u /* obs_target */, value); }
}
