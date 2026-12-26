using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "achievement_earned_local"
/// </summary>
internal class EventAchievementEarnedLocalImpl : GameEvent<EventAchievementEarnedLocal>, EventAchievementEarnedLocal
{

    public EventAchievementEarnedLocalImpl(nint address) : base(address)
    {
    }

    // achievement ID
    public short Achievement
    { get => (short)Accessor.GetInt32(0x4375BACDu /* achievement */); set => Accessor.SetInt32(0x4375BACDu /* achievement */, value); }

    // splitscreen ID
    public short SplitScreenPlayer
    { get => (short)Accessor.GetInt32(0x2B7455CEu /* splitscreenplayer */); set => Accessor.SetInt32(0x2B7455CEu /* splitscreenplayer */, value); }
}
