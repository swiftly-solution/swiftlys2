using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_rank_entity"
/// an entity ranking
/// </summary>
internal class EventHltvRankEntityImpl : GameEvent<EventHltvRankEntity>, EventHltvRankEntity
{

    public EventHltvRankEntityImpl(nint address) : base(address)
    {
    }

    // player slot
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player slot
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player slot
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player slot
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // ranking, how interesting is this entity to view
    public float Rank
    { get => Accessor.GetFloat(0x67ECC54Cu /* rank */); set => Accessor.SetFloat(0x67ECC54Cu /* rank */, value); }

    // best/closest target entity
    public CCSPlayerController TargetController
    { get => Accessor.GetPlayerController(0x6096A62Fu /* target */); }

    // best/closest target entity
    public CCSPlayerPawn TargetPawn
    { get => Accessor.GetPlayerPawn(0x6096A62Fu /* target */); }

    // best/closest target entity
    public IPlayer? TargetPlayer
    { get => Accessor.GetPlayer(0x6096A62Fu /* target */); }

    // best/closest target entity
    public int Target
    { get => Accessor.GetInt32(0x6096A62Fu /* target */); set => Accessor.SetInt32(0x6096A62Fu /* target */, value); }
}
