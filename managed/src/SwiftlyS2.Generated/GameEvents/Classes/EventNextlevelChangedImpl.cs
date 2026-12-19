using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "nextlevel_changed"
/// a game event, name may be 32 characters long
/// </summary>
internal class EventNextlevelChangedImpl : GameEvent<EventNextlevelChanged>, EventNextlevelChanged
{

    public EventNextlevelChangedImpl(nint address) : base(address)
    {
    }

    public string NextLevel
    { get => Accessor.GetString(0x43A90FF7u /* nextlevel */); set => Accessor.SetString(0x43A90FF7u /* nextlevel */, value); }

    public string MapGroup
    { get => Accessor.GetString(0x6D8EA444u /* mapgroup */); set => Accessor.SetString(0x6D8EA444u /* mapgroup */, value); }

    public string SkirmishMode
    { get => Accessor.GetString(0x1836D70Cu /* skirmishmode */); set => Accessor.SetString(0x1836D70Cu /* skirmishmode */, value); }
}
