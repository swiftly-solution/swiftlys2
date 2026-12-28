using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Events;
using SwiftlyS2.Core.EntitySystem;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Core.Schemas;
using SwiftlyS2.Core.SchemaDefinitions;
using SwiftlyS2.Core.Extensions;
using SwiftlyS2.Shared.EntitySystem;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.Services;
using SwiftlyS2.Shared.SteamAPI;
using SwiftlyS2.Shared.Translation;

namespace SwiftlyS2.Core.Players;

internal class PlayerManagerService : IPlayerManagerService
{
    private const int MaxPlayerSlots = 64;

    private readonly ITranslationService _translationService;
    private readonly IEntitySystemService _entitySystemService;
    private readonly IEngineService _engineService;

    private static readonly Lock _slotLock = new();
    private static readonly Player?[] _playersBySlot = new Player?[MaxPlayerSlots];
    private static Player[] _activePlayersSnapshot = [];

    public static ConcurrentDictionary<int, IPlayer> PlayerObjects { get; } = new();
    public static ConcurrentDictionary<ulong, IPlayer> SessionIdToPlayerObjects { get; } = new();

    internal static Player[] ActivePlayers => Volatile.Read(ref _activePlayersSnapshot);

    public PlayerManagerService( ITranslationService translationService, IEntitySystemService entitySystemService, IEngineService engineService )
    {
        _translationService = translationService;
        _entitySystemService = entitySystemService;
        _engineService = engineService;
    }

    private static void RebuildActiveSnapshotLocked()
    {
        var count = 0;
        for (var i = 0; i < MaxPlayerSlots; i++)
        {
            if (_playersBySlot[i] is not null) count++;
        }

        if (count == 0)
        {
            Volatile.Write(ref _activePlayersSnapshot, []);
            return;
        }

        var arr = new Player[count];
        var dst = 0;
        for (var i = 0; i < MaxPlayerSlots; i++)
        {
            var p = _playersBySlot[i];
            if (p is not null) arr[dst++] = p;
        }
        Volatile.Write(ref _activePlayersSnapshot, arr);
    }

    public static void RegisterPlayerObject( int playerid, ulong unauthorizedSteamID )
    {
        lock (_slotLock)
        {
            UnregisterPlayerObjectLocked(playerid);
            var player = new Player(playerid, unauthorizedSteamID);
            if ((uint)playerid < MaxPlayerSlots)
            {
                Volatile.Write(ref _playersBySlot[playerid], player);
                RebuildActiveSnapshotLocked();
            }
            PlayerObjects[playerid] = player;
            SessionIdToPlayerObjects[player.SessionId] = player;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Player? GetPlayerObject( int playerid )
    {
        return (uint)playerid < MaxPlayerSlots
            ? Volatile.Read(ref _playersBySlot[playerid])
            : (PlayerObjects.TryGetValue(playerid, out var player) ? (Player)player : null);
    }

    public static void UnregisterPlayerObject( int playerid )
    {
        lock (_slotLock)
        {
            UnregisterPlayerObjectLocked(playerid);
        }
    }

    private static void UnregisterPlayerObjectLocked( int playerid )
    {
        Player? existing = null;
        if ((uint)playerid < MaxPlayerSlots)
        {
            existing = _playersBySlot[playerid];
            if (existing is not null)
            {
                Volatile.Write(ref _playersBySlot[playerid], null);
                RebuildActiveSnapshotLocked();
            }
        }

        if (PlayerObjects.TryRemove(playerid, out var dictPlayer))
        {
            existing ??= (Player)dictPlayer;
        }

        if (existing is not null)
        {
            _ = SessionIdToPlayerObjects.TryRemove(existing.SessionId, out _);
            existing.Dispose();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IPlayer? ResolvePlayerFromControllerPtr( nint controllerPtr )
    {
        if (controllerPtr == 0) return null;
        if (EntityManager.GetEntityByAddress(controllerPtr) is not CEntityInstanceImpl ctrl) return null;
        return GetPlayerObject((int)ctrl.Index - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IPlayer? ResolvePlayerFromPawnPtr( nint pawnPtr )
    {
        if (pawnPtr == 0) return null;
        if (EntityManager.GetEntityByAddress(pawnPtr) is not CBasePlayerPawn trackedPawn) return null;
        if (trackedPawn.Controller.Value is not CEntityInstanceImpl ctrl) return null;
        return GetPlayerObject((int)ctrl.Index - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IPlayer? ResolvePlayerFromPawnComponentPtr( nint componentPtr )
    {
        if (componentPtr == 0) return null;
        var pawnPtr = componentPtr.Read<nint>(CPlayerPawnComponentImpl.___m_pChainEntityOffset.Value);
        return pawnPtr != 0 ? ResolvePlayerFromPawnPtr(pawnPtr) : null;
    }

    public int PlayerCount => NativePlayerManager.GetPlayerCount();

    public int PlayerCap => NativePlayerManager.GetPlayerCap();

    public int MaxPlayers => _engineService.GlobalVars.MaxClients;

    public void ClearAllBlockedTransmitEntities()
    {
        NativePlayerManager.ClearAllBlockedTransmitEntity();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IPlayer? GetPlayer( int playerid ) => GetPlayerObject(playerid);

    public IPlayer? GetPlayerFromController( CBasePlayerController controller )
    {
        return controller.ToPlayer();
    }

    public IPlayer? GetPlayerFromPawn( CBasePlayerPawn pawn )
    {
        return pawn.ToPlayer();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsPlayerOnline( int playerid ) => GetPlayerObject(playerid) is not null;

    public void SendMessage( MessageType kind, string message )
    {
        NativePlayerManager.SendMessage((int)kind, message, 5000);
    }

    public Task SendMessageAsync( MessageType kind, string message )
    {
        return SchedulerManager.QueueOrNow((self: this, kind, message), static s => s.self.SendMessage(s.kind, s.message));
    }

    public void ShouldBlockTransmitEntity( int entityid, bool shouldBlockTransmit )
    {
        NativePlayerManager.ShouldBlockTransmitEntity(entityid, shouldBlockTransmit);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<IPlayer> GetAllPlayers()
    {
        return Volatile.Read(ref _activePlayersSnapshot);
    }

    public IEnumerable<IPlayer> GetAllValidPlayers()
    {
        return Collect(false, -1, false);
    }

    public IEnumerable<IPlayer> FindTargettedPlayers( IPlayer player, string target, TargetSearchMode searchMode,
        StringComparison nameComparison = StringComparison.OrdinalIgnoreCase )
    {
        if (target == "@aim")
        {
            var pickerEntity = _entitySystemService.GetGameRules()?.FindPickerEntity<CCSPlayerPawn>(player.Controller);
            if (pickerEntity == null || !pickerEntity.IsValid || pickerEntity.DesignerName != "player")
                return [];

            var aimedPlayer = pickerEntity.ToPlayer();
            return aimedPlayer is { IsValid: true } && MatchesSearchMode(player, aimedPlayer, searchMode)
                && EventPublisher.InvokeOnFindTargettedPlayers(player, target, searchMode, aimedPlayer, true) ? [aimedPlayer] : [];
        }
        else if (target == "@me")
        {
            return player != null && player.IsValid && MatchesSearchMode(player, player, searchMode)
                && EventPublisher.InvokeOnFindTargettedPlayers(player, target, searchMode, player, true) ? [player] : [];
        }

        List<IPlayer> allPlayers = [];
        var targetSteamId = new CSteamID(target);

        var players = GetAllValidPlayers();
        foreach (var targetPlayer in players)
        {
            if (searchMode.HasFlag(TargetSearchMode.NoMultipleTargets) && allPlayers.Count != 0)
                break;

            if (!MatchesSearchMode(player, targetPlayer, searchMode))
                continue;

            if (EventPublisher.InvokeOnFindTargettedPlayers(player, target, searchMode, targetPlayer, MatchesTarget(targetPlayer, target, targetSteamId, nameComparison)))
                allPlayers.Add(targetPlayer);
        }

        return allPlayers;
    }

    private static bool MatchesTarget( IPlayer targetPlayer, string target, CSteamID targetSteamId, StringComparison nameComparison )
    {
        var pawn = targetPlayer.Pawn;
        return target switch {
            "@all" => true,
            "@bots" or "@!human" => targetPlayer.IsFakeClient,
            "@!bots" or "@human" => !targetPlayer.IsFakeClient,
            "@alive" => pawn?.LifeState == (byte)LifeState_t.LIFE_ALIVE,
            "@dead" => pawn?.LifeState == (byte)LifeState_t.LIFE_DEAD,
            "@ct" => pawn?.TeamNum == (int)Team.CT,
            "@t" => pawn?.TeamNum == (int)Team.T,
            "@spec" => pawn?.TeamNum == (int)Team.Spectator,
            _ when target.StartsWith('#') => int.TryParse(target[1..], out var id) && (targetPlayer.PlayerID == id || targetPlayer.UserID == id),
            _ => targetPlayer.Controller.PlayerName.Contains(target, nameComparison)
                || (targetSteamId.IsValid() && targetSteamId.GetSteamID64() == targetPlayer.SteamID),
        };
    }

    private static bool MatchesSearchMode( IPlayer player, IPlayer targetPlayer, TargetSearchMode searchMode )
    {
        if (searchMode.HasFlag(TargetSearchMode.NoBots) && targetPlayer.IsFakeClient)
            return false;

        if (!searchMode.HasFlag(TargetSearchMode.IncludeSelf) && targetPlayer.PlayerID == player.PlayerID)
            return false;

        var targetPawn = targetPlayer.Pawn;
        if (targetPawn == null || !targetPawn.IsValid) return false;

        var targetLifeState = targetPawn.LifeState;
        if (searchMode.HasFlag(TargetSearchMode.Alive) && targetLifeState != (byte)LifeState_t.LIFE_ALIVE)
            return false;

        if (searchMode.HasFlag(TargetSearchMode.Dead) && targetLifeState != (byte)LifeState_t.LIFE_DEAD)
            return false;

        if (player != null)
        {
            var playerPawn = player.Pawn;

            if (playerPawn == null || !playerPawn.IsValid)
                return false;

            var targetTeam = targetPawn.TeamNum;
            var playerTeam = playerPawn.TeamNum;

            if (searchMode.HasFlag(TargetSearchMode.TeamOnly) && targetTeam != playerTeam)
                return false;

            if (searchMode.HasFlag(TargetSearchMode.OppositeTeamOnly) && targetTeam == playerTeam)
                return false;
        }

        return true;
    }

    private List<IPlayer> Collect( bool botsOnly, int team, bool aliveOnly )
    {
        var snapshot = Volatile.Read(ref _activePlayersSnapshot);
        var result = new List<IPlayer>(snapshot.Length);
        for (var i = 0; i < snapshot.Length; i++)
        {
            var p = snapshot[i];
            if (botsOnly && !p.IsFakeClient) continue;
            if (!p.TryGetValidPawn(out var pawn)) continue;

            if (team != -1 && pawn.TeamNum != team) continue;
            if (aliveOnly && pawn.LifeState != (byte)LifeState_t.LIFE_ALIVE) continue;

            result.Add(p);
        }
        return result;
    }

    public IEnumerable<IPlayer> GetBots() => Collect(true, -1, false);

    public IEnumerable<IPlayer> GetAlive() => Collect(false, -1, true);

    public IEnumerable<IPlayer> GetCT() => Collect(false, (int)Team.CT, false);

    public IEnumerable<IPlayer> GetT() => Collect(false, (int)Team.T, false);

    public IEnumerable<IPlayer> GetSpectators() => Collect(false, (int)Team.Spectator, false);

    public IEnumerable<IPlayer> GetInTeam( Team team ) => Collect(false, (int)team, false);

    public IEnumerable<IPlayer> GetTAlive() => Collect(false, (int)Team.T, true);

    public IEnumerable<IPlayer> GetCTAlive() => Collect(false, (int)Team.CT, true);

    public void SendMessage( MessageType kind, string message, int htmlDuration = 5000 )
    {
        NativePlayerManager.SendMessage((int)kind, message, htmlDuration);
    }

    public Task SendMessageAsync( MessageType kind, string message, int htmlDuration = 5000 )
    {
        return SchedulerManager.QueueOrNow((self: this, kind, message, htmlDuration), static s => s.self.SendMessage(s.kind, s.message, s.htmlDuration));
    }

    public void SendNotify( string message )
    {
        SendMessage(MessageType.Notify, message);
    }

    public Task SendNotifyAsync( string message )
    {
        return SendMessageAsync(MessageType.Notify, message);
    }

    public void SendConsole( string message )
    {
        SendMessage(MessageType.Console, message);
    }

    public Task SendConsoleAsync( string message )
    {
        return SendMessageAsync(MessageType.Console, message);
    }

    public void SendChat( string message )
    {
        SendMessage(MessageType.Chat, message);
    }

    public Task SendChatAsync( string message )
    {
        return SendMessageAsync(MessageType.Chat, message);
    }

    public void SendCenter( string message )
    {
        SendMessage(MessageType.Center, message);
    }

    public Task SendCenterAsync( string message )
    {
        return SendMessageAsync(MessageType.Center, message);
    }

    public void SendAlert( string message )
    {
        SendMessage(MessageType.Alert, message);
    }

    public Task SendAlertAsync( string message )
    {
        return SendMessageAsync(MessageType.Alert, message);
    }

    public void SendCenterHTML( string message, int duration = 5000 )
    {
        SendMessage(MessageType.CenterHTML, message, duration);
    }

    public Task SendCenterHTMLAsync( string message, int duration = 5000 )
    {
        return SendMessageAsync(MessageType.CenterHTML, message, duration);
    }

    public void SendChatEOT( string message )
    {
        SendMessage(MessageType.ChatEOT, message);
    }

    public Task SendChatEOTAsync( string message )
    {
        return SendMessageAsync(MessageType.ChatEOT, message);
    }

    public void SendMessage( MessageType kind, Func<IPlayer, ILocalizer, string> messageCallback )
    {
        var players = Volatile.Read(ref _activePlayersSnapshot);
        for (var i = 0; i < players.Length; i++)
        {
            var player = players[i];
            var localizer = _translationService.GetPlayerLocalizer(player);
            player.SendMessage(kind, messageCallback(player, localizer));
        }
    }

    public void SendMessage( MessageType kind, Func<IPlayer, ILocalizer, string> messageCallback, int htmlDuration = 5000 )
    {
        var players = Volatile.Read(ref _activePlayersSnapshot);
        for (var i = 0; i < players.Length; i++)
        {
            var player = players[i];
            var localizer = _translationService.GetPlayerLocalizer(player);
            player.SendMessage(kind, messageCallback(player, localizer), htmlDuration);
        }
    }

    public Task SendMessageAsync( MessageType kind, Func<IPlayer, ILocalizer, string> messageCallback )
    {
        return SchedulerManager.QueueOrNow((self: this, kind, messageCallback), static s => s.self.SendMessage(s.kind, s.messageCallback));
    }

    public Task SendMessageAsync( MessageType kind, Func<IPlayer, ILocalizer, string> messageCallback, int htmlDuration = 5000 )
    {
        return SchedulerManager.QueueOrNow((self: this, kind, messageCallback, htmlDuration), static s => s.self.SendMessage(s.kind, s.messageCallback, s.htmlDuration));
    }

    public IPlayer? GetPlayerFromSteamId( ulong steamId, bool allowUnauthorized = true )
    {
        var snapshot = Volatile.Read(ref _activePlayersSnapshot);
        for (var i = 0; i < snapshot.Length; i++)
        {
            var p = snapshot[i];
            if (allowUnauthorized)
            {
                if (p.SteamID == steamId || p.UnauthorizedSteamID == steamId) return p;
            }
            else if (p.SteamID == steamId && p.IsAuthorized)
            {
                return p;
            }
        }

        return null;
    }

    public bool IsSessionIdValid( ulong sessionId )
    {
        return SessionIdToPlayerObjects.ContainsKey(sessionId);
    }

    public IPlayer? GetPlayerFromSessionId( ulong sessionId )
    {
        return SessionIdToPlayerObjects.TryGetValue(sessionId, out var player) ? player : null;
    }
}
