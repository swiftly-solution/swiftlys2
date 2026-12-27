using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_rank_camera"
/// a camera ranking
/// </summary>
internal class EventHltvRankCameraImpl : GameEvent<EventHltvRankCamera>, EventHltvRankCamera
{

    public EventHltvRankCameraImpl(nint address) : base(address)
    {
    }

    // fixed camera index
    public byte Index
    { get => (byte)Accessor.GetInt32(0x6DAE74CDu /* index */); set => Accessor.SetInt32(0x6DAE74CDu /* index */, value); }

    // ranking, how interesting is this camera view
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
