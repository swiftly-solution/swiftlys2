using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "vote_cast_yes"
/// </summary>
internal class EventVoteCastYesImpl : GameEvent<EventVoteCastYes>, EventVoteCastYes
{

    public EventVoteCastYesImpl(nint address) : base(address)
    {
    }

    public byte Team
    { get => (byte)Accessor.GetInt32(0xCEF285B0u /* team */); set => Accessor.SetInt32(0xCEF285B0u /* team */, value); }

    // entity id of the voter
    public int EntityID
    { get => Accessor.GetInt32(0x8C431576u /* entityid */); set => Accessor.SetInt32(0x8C431576u /* entityid */, value); }
}
