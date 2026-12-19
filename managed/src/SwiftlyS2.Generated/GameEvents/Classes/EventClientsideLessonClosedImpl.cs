using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "clientside_lesson_closed"
/// </summary>
internal class EventClientsideLessonClosedImpl : GameEvent<EventClientsideLessonClosed>, EventClientsideLessonClosed
{

    public EventClientsideLessonClosedImpl(nint address) : base(address)
    {
    }

    public string LessonName
    { get => Accessor.GetString(0xF3F63F9Eu /* lesson_name */); set => Accessor.SetString(0xF3F63F9Eu /* lesson_name */, value); }
}
