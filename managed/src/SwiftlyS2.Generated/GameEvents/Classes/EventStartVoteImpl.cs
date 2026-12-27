using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "start_vote"
/// </summary>
internal class EventStartVoteImpl : GameEvent<EventStartVote>, EventStartVote
{

    public EventStartVoteImpl(nint address) : base(address)
    {
    }

    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    public byte Type
    { get => (byte)Accessor.GetInt32(0x1CF1719Cu /* type */); set => Accessor.SetInt32(0x1CF1719Cu /* type */, value); }

    public short VoteParameter
    { get => (short)Accessor.GetInt32(0xAFD36BFFu /* vote_parameter */); set => Accessor.SetInt32(0xAFD36BFFu /* vote_parameter */, value); }
}
