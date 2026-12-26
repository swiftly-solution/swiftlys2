using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "repost_xbox_achievements"
/// </summary>
internal class EventRepostXboxAchievementsImpl : GameEvent<EventRepostXboxAchievements>, EventRepostXboxAchievements
{

    public EventRepostXboxAchievementsImpl(nint address) : base(address)
    {
    }

    // splitscreen ID
    public short SplitScreenPlayer
    { get => (short)Accessor.GetInt32(0x2B7455CEu /* splitscreenplayer */); set => Accessor.SetInt32(0x2B7455CEu /* splitscreenplayer */, value); }
}
