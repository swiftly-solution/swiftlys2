using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "instructor_start_lesson"
/// </summary>
internal class EventInstructorStartLessonImpl : GameEvent<EventInstructorStartLesson>, EventInstructorStartLesson
{

    public EventInstructorStartLessonImpl(nint address) : base(address)
    {
    }

    // The player who this lesson is intended for
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // The player who this lesson is intended for
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // The player who this lesson is intended for
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // The player who this lesson is intended for
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // Name of the lesson to start.  Must match instructor_lesson.txt
    public string HintName
    { get => Accessor.GetString(0x6B890399u /* hint_name */); set => Accessor.SetString(0x6B890399u /* hint_name */, value); }

    // entity id that the hint should display at. Leave empty if controller target
    public int HintTarget
    { get => Accessor.GetInt32(0x3FA85B8Eu /* hint_target */); set => Accessor.SetInt32(0x3FA85B8Eu /* hint_target */, value); }

    public byte VrMovementType
    { get => (byte)Accessor.GetInt32(0xEF5EFC65u /* vr_movement_type */); set => Accessor.SetInt32(0xEF5EFC65u /* vr_movement_type */, value); }

    public bool VrSingleController
    { get => Accessor.GetBool(0x6550C42Fu /* vr_single_controller */); set => Accessor.SetBool(0x6550C42Fu /* vr_single_controller */, value); }

    public byte VrControllerType
    { get => (byte)Accessor.GetInt32(0x2FAB39E1u /* vr_controller_type */); set => Accessor.SetInt32(0x2FAB39E1u /* vr_controller_type */, value); }
}
