using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "difficulty_changed"
/// </summary>
internal class EventDifficultyChangedImpl : GameEvent<EventDifficultyChanged>, EventDifficultyChanged
{

    public EventDifficultyChangedImpl(nint address) : base(address)
    {
    }

    public short NewDifficulty
    { get => (short)Accessor.GetInt32(0x205B8F4Fu /* newDifficulty */); set => Accessor.SetInt32(0x205B8F4Fu /* newDifficulty */, value); }

    public short OldDifficulty
    { get => (short)Accessor.GetInt32(0x65DAD0D0u /* oldDifficulty */); set => Accessor.SetInt32(0x65DAD0D0u /* oldDifficulty */, value); }

    // new difficulty as string
    public string StrDifficulty
    { get => Accessor.GetString(0xFB1DC0A1u /* strDifficulty */); set => Accessor.SetString(0xFB1DC0A1u /* strDifficulty */, value); }
}
