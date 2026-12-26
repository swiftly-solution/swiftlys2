using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "vote_started"
/// </summary>
internal class EventVoteStartedImpl : GameEvent<EventVoteStarted>, EventVoteStarted
{

    public EventVoteStartedImpl(nint address) : base(address)
    {
    }

    public string Issue
    { get => Accessor.GetString(0xED63627Au /* issue */); set => Accessor.SetString(0xED63627Au /* issue */, value); }

    public string Param1
    { get => Accessor.GetString(0x56D08E99u /* param1 */); set => Accessor.SetString(0x56D08E99u /* param1 */, value); }

    public string VoteData
    { get => Accessor.GetString(0x1965C417u /* votedata */); set => Accessor.SetString(0x1965C417u /* votedata */, value); }

    public byte Team
    { get => (byte)Accessor.GetInt32(0xCEF285B0u /* team */); set => Accessor.SetInt32(0xCEF285B0u /* team */, value); }

    // entity id of the player who initiated the vote
    public int Initiator
    { get => Accessor.GetInt32(0x17908B7Bu /* initiator */); set => Accessor.SetInt32(0x17908B7Bu /* initiator */, value); }
}
