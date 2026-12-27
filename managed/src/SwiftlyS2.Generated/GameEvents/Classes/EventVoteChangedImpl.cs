using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "vote_changed"
/// </summary>
internal class EventVoteChangedImpl : GameEvent<EventVoteChanged>, EventVoteChanged
{

    public EventVoteChangedImpl(nint address) : base(address)
    {
    }

    public byte YesVotes
    { get => (byte)Accessor.GetInt32(0x49AA3C1Eu /* yesVotes */); set => Accessor.SetInt32(0x49AA3C1Eu /* yesVotes */, value); }

    public byte NoVotes
    { get => (byte)Accessor.GetInt32(0x2367D5D8u /* noVotes */); set => Accessor.SetInt32(0x2367D5D8u /* noVotes */, value); }

    public byte PotentialVotes
    { get => (byte)Accessor.GetInt32(0xAFA5404Eu /* potentialVotes */); set => Accessor.SetInt32(0xAFA5404Eu /* potentialVotes */, value); }

    public byte VoteOption1
    { get => (byte)Accessor.GetInt32(0x64F6FCAFu /* vote_option1 */); set => Accessor.SetInt32(0x64F6FCAFu /* vote_option1 */, value); }

    public byte VoteOption2
    { get => (byte)Accessor.GetInt32(0x6AADB567u /* vote_option2 */); set => Accessor.SetInt32(0x6AADB567u /* vote_option2 */, value); }

    public byte VoteOption3
    { get => (byte)Accessor.GetInt32(0x50C7884Eu /* vote_option3 */); set => Accessor.SetInt32(0x50C7884Eu /* vote_option3 */, value); }

    public byte VoteOption4
    { get => (byte)Accessor.GetInt32(0x8A25F6B0u /* vote_option4 */); set => Accessor.SetInt32(0x8A25F6B0u /* vote_option4 */, value); }

    public byte VoteOption5
    { get => (byte)Accessor.GetInt32(0xA0A71B5Fu /* vote_option5 */); set => Accessor.SetInt32(0xA0A71B5Fu /* vote_option5 */, value); }
}
