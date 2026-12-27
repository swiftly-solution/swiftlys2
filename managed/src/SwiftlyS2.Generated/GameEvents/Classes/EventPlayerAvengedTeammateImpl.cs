using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_avenged_teammate"
/// </summary>
internal class EventPlayerAvengedTeammateImpl : GameEvent<EventPlayerAvengedTeammate>, EventPlayerAvengedTeammate
{

    public EventPlayerAvengedTeammateImpl(nint address) : base(address)
    {
    }

    public CCSPlayerController AvengerIdController
    { get => Accessor.GetPlayerController(0x65B321F1u /* avenger_id */); }

    public CCSPlayerPawn AvengerIdPawn
    { get => Accessor.GetPlayerPawn(0x65B321F1u /* avenger_id */); }

    public IPlayer? AvengerIdPlayer
    { get => Accessor.GetPlayer(0x65B321F1u /* avenger_id */); }

    public int AvengerId
    { get => Accessor.GetInt32(0x65B321F1u /* avenger_id */); set => Accessor.SetInt32(0x65B321F1u /* avenger_id */, value); }

    public CCSPlayerController AvengedPlayerIdController
    { get => Accessor.GetPlayerController(0xD95CFA15u /* avenged_player_id */); }

    public CCSPlayerPawn AvengedPlayerIdPawn
    { get => Accessor.GetPlayerPawn(0xD95CFA15u /* avenged_player_id */); }

    public IPlayer? AvengedPlayerIdPlayer
    { get => Accessor.GetPlayer(0xD95CFA15u /* avenged_player_id */); }

    public int AvengedPlayerId
    { get => Accessor.GetInt32(0xD95CFA15u /* avenged_player_id */); set => Accessor.SetInt32(0xD95CFA15u /* avenged_player_id */, value); }
}
