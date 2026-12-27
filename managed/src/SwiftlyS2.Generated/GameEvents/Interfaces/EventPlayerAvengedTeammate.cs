using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Core.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Shared.GameEventDefinitions;

/// <summary>
/// Event "player_avenged_teammate"
/// </summary>
public interface EventPlayerAvengedTeammate : IGameEvent<EventPlayerAvengedTeammate>
{

    static EventPlayerAvengedTeammate IGameEvent<EventPlayerAvengedTeammate>.Create(nint address) => new EventPlayerAvengedTeammateImpl(address);

    static string IGameEvent<EventPlayerAvengedTeammate>.GetName() => "player_avenged_teammate";

    static uint IGameEvent<EventPlayerAvengedTeammate>.GetHash() => 0x8E286DACu;

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    CCSPlayerController AvengerIdController { get; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    CCSPlayerPawn AvengerIdPawn { get; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    IPlayer? AvengerIdPlayer { get; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    int AvengerId { get; set; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    CCSPlayerController AvengedPlayerIdController { get; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    CCSPlayerPawn AvengedPlayerIdPawn { get; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    IPlayer? AvengedPlayerIdPlayer { get; }

    /// <summary>
    /// <br/>
    /// type: player_controller
    /// </summary>
    int AvengedPlayerId { get; set; }
}
