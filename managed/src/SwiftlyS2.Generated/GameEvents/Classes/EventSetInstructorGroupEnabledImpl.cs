using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "set_instructor_group_enabled"
/// </summary>
internal class EventSetInstructorGroupEnabledImpl : GameEvent<EventSetInstructorGroupEnabled>, EventSetInstructorGroupEnabled
{

    public EventSetInstructorGroupEnabledImpl(nint address) : base(address)
    {
    }

    public string Group
    { get => Accessor.GetString(0xF033E414u /* group */); set => Accessor.SetString(0xF033E414u /* group */, value); }

    public short Enabled
    { get => (short)Accessor.GetInt32(0xF18BE2DBu /* enabled */); set => Accessor.SetInt32(0xF18BE2DBu /* enabled */, value); }
}
