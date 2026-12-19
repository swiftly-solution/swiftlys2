using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Engine;
using SwiftlyS2.Core.Events;
using SwiftlyS2.Core.EntitySystem;
using SwiftlyS2.Core.GameHooks;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Core.SchemaDefinitions;
using SwiftlyS2.Core.Translations;
using SwiftlyS2.Shared.Engine;
using SwiftlyS2.Shared.Events;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.ProtobufDefinitions;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.Translation;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Shared.SteamAPI;

namespace SwiftlyS2.Core.Players;

internal class Player : IPlayer, IDisposable
{
    private static readonly Atomic<ulong> nextSessionId = new(999);
    private static readonly CCSPlayerControllerImpl InvalidController = new(0);

    private readonly long connectedAt;
    private readonly string ipAddress;
    private readonly int userId;
    private bool _disposed = false;
    private ServerSideClient _serverSideClient = new();
    private CSteamID _steamID;
    internal Language _language = TranslationService.ServerLanguage;

    private readonly Atomic<int> authState = new(0);

    public Player( int pid, ulong unauthorizedSteamID )
    {
        Slot = pid;
        SessionId = nextSessionId.Increment();
        _steamID = new(unauthorizedSteamID);
        connectedAt = Environment.TickCount64;
        ipAddress = NativePlayer.GetIPAddress(pid);
        userId = NativePlayer.GetUserID(pid);
    }

    internal void ChangeAuthorizationState( bool authorized )
    {
        var nextState = authorized ? 1 : 2;
        if (authState.Exchange(nextState) == nextState) return;

        if (authorized) EventPublisher.OnClientSteamAuthorize(Slot);
        else EventPublisher.OnClientSteamAuthorizeFail(Slot);
    }

    public int PlayerID => Slot;
    public ulong SessionId { get; }
    public int Slot { get; }

    public int UserID {
        get {
            ThrowIfDisposed();
            return userId;
        }
    }

    public bool IsFakeClient {
        get {
            ThrowIfDisposed();
            return _steamID.GetSteamID64() == 0;
        }
    }

    public bool IsAuthorized {
        get {
            ThrowIfDisposed();
            return authState.Load() == 1;
        }
    }

    public uint ConnectedTime {
        get {
            ThrowIfDisposed();
            return (uint)((Environment.TickCount64 - connectedAt) / 1000);
        }
    }

    public Language PlayerLanguage {
        get {
            ThrowIfDisposed();
            return _language;
        }
    }

    public ulong SteamID {
        get {
            ThrowIfDisposed();
            return (IsAuthorized || GlobalState.SteamAuthMode == SteamAuthMode.Flexible) ? _steamID.GetSteamID64() : 0;
        }
    }

    public ulong UnauthorizedSteamID {
        get {
            ThrowIfDisposed();
            return _steamID.GetSteamID64();
        }
    }

    public CCSPlayerController Controller {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            ThrowIfDisposed();
            return EntityManager.GetEntityByIndex((uint)(Slot + 1)) as CCSPlayerControllerImpl ?? InvalidController;
        }
    }

    public CCSPlayerController RequiredController => Controller is { IsValid: true } controller ? controller : throw new InvalidOperationException("Controller is not valid");

    public CBasePlayerPawn? Pawn {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            ThrowIfDisposed();
            return EntityManager.GetEntityByIndex((uint)(Slot + 1)) is CCSPlayerControllerImpl ctrl ? ctrl.Pawn.Value : null;
        }
    }

    public CBasePlayerPawn RequiredPawn => Pawn is { IsValid: true } pawn ? pawn : throw new InvalidOperationException("Pawn is not valid");

    public CCSPlayerPawn? PlayerPawn {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            ThrowIfDisposed();
            return EntityManager.GetEntityByIndex((uint)(Slot + 1)) is CCSPlayerControllerImpl ctrl ? ctrl.PlayerPawn.Value : null;
        }
    }

    public CCSPlayerPawn RequiredPlayerPawn => PlayerPawn is { IsValid: true } pawn ? pawn : throw new InvalidOperationException("PlayerPawn is not valid");

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool TryGetValidPawn( [NotNullWhen(true)] out CBasePlayerPawn? pawn )
    {
        if (_disposed || EntityManager.GetEntityByIndex((uint)(Slot + 1)) is not CCSPlayerControllerImpl ctrl)
        {
            pawn = null;
            return false;
        }

        if (ctrl.IsHLTV || ctrl.Connected != PlayerConnectedState.Connected)
        {
            pawn = null;
            return false;
        }

        pawn = ctrl.Pawn.Value;
        return pawn is not null;
    }

    public GameButtonFlags PressedButtons {
        get {
            ThrowIfDisposed();

            var pawn = PlayerPawn;
            if (pawn == null || !pawn.IsValid) return GameButtonFlags.None;

            var movementServices = pawn.MovementServices;
            if (movementServices == null || !movementServices.IsValid) return GameButtonFlags.None;

            var buttons = movementServices.Buttons;
            return (GameButtonFlags)buttons.ButtonStates[0];
        }
    }

    public string IPAddress {
        get {
            ThrowIfDisposed();
            return ipAddress;
        }
    }

    public VoiceFlagValue VoiceFlags {
        get {
            ThrowIfDisposed();
            return (VoiceFlagValue)NativeVoiceManager.GetClientVoiceFlags(Slot);
        }
        set {
            ThrowIfDisposed();
            NativeVoiceManager.SetClientVoiceFlags(Slot, (int)value);
        }
    }

    public bool IsValid {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => TryGetValidPawn(out _);
    }

    public bool IsAlive {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => TryGetValidPawn(out var pawn) && pawn.LifeState == (byte)LifeState_t.LIFE_ALIVE;
    }

    private readonly Atomic<bool> isFirstSpawn = new(true);
    public bool IsFirstSpawn {
        get {
            ThrowIfDisposed();
            return isFirstSpawn.Value;
        }
        internal set => isFirstSpawn.Value = value;
    }

    public string Name {
        get => ServerSideClient.Name;
        set => ServerSideClient.Name = value;
    }

    public IServerSideClient ServerSideClient {
        get {
            ThrowIfDisposed();
            _serverSideClient.SetDangerousHandle(NativePlayer.GetServerSideClient(PlayerID));
            return _serverSideClient;
        }
    }

    public void ChangeTeam( Team team )
    {
        ThrowIfDisposed();
        if (Controller == null || !Controller.IsValid) return;
        GameFunctions.CCSPlayerControllerChangeTeam(Controller.Address, team);
    }

    public Task ChangeTeamAsync( Team team )
    {
        ThrowIfDisposed();
        return SchedulerManager.QueueOrNow((self: this, team), static s => s.self.ChangeTeam(s.team));
    }

    public void ClearTransmitEntityBlocks()
    {
        ThrowIfDisposed();
        NativePlayer.ClearTransmitEntityBlocked(Slot);
    }

    public ListenOverride GetListenOverride( int player )
    {
        ThrowIfDisposed();
        return (ListenOverride)NativeVoiceManager.GetClientListenOverride(Slot, player);
    }

    public bool IsTransmitEntityBlocked( int entityid )
    {
        ThrowIfDisposed();
        return NativePlayer.IsTransmitEntityBlocked(Slot, entityid);
    }

    public string GetClientConvarValue( string convarName )
    {
        ThrowIfDisposed();
        return NativePlayer.GetClientConvarValue(Slot, convarName);
    }

    public void Kick( string reason, ENetworkDisconnectionReason gameReason )
    {
        ThrowIfDisposed();
        SchedulerManager.NextTick(() =>
        {
            NativePlayer.Kick(Slot, reason, (int)gameReason);
        }, CancellationToken.None);
    }

    public Task KickAsync( string reason, ENetworkDisconnectionReason gameReason )
    {
        return SchedulerManager.NextTickAsync((self: this, reason, gameReason), static s =>
        {
            NativePlayer.Kick(s.self.Slot, s.reason, (int)s.gameReason);
        });
    }

    public void SendMessage( MessageType kind, string message )
    {
        ThrowIfDisposed();
        NativePlayer.SendMessage(Slot, (int)kind, message, 5000);
    }

    public Task SendMessageAsync( MessageType kind, string message )
    {
        return SchedulerManager.QueueOrNow((self: this, kind, message), static s => s.self.SendMessage(s.kind, s.message));
    }

    public void SetListenOverride( int player, ListenOverride listenOverride )
    {
        ThrowIfDisposed();
        NativeVoiceManager.SetClientListenOverride(Slot, player, (int)listenOverride);
    }

    public void ShouldBlockTransmitEntity( int entityid, bool shouldBlockTransmit )
    {
        ThrowIfDisposed();
        NativePlayer.ShouldBlockTransmitEntity(Slot, entityid, shouldBlockTransmit);
    }

    public void SwitchTeam( Team team )
    {
        ThrowIfDisposed();
        if (Controller == null || !Controller.IsValid) return;

        if (team == Team.None || team == Team.Spectator) ChangeTeam(team);
        else GameFunctions.CCSPlayerControllerSwitchTeam(Controller.Address, team);
    }

    public Task SwitchTeamAsync( Team team )
    {
        return team == Team.None || team == Team.Spectator ? ChangeTeamAsync(team) : SchedulerManager.QueueOrNow((self: this, team), static s => s.self.SwitchTeam(s.team));
    }

    public void TakeDamage( CTakeDamageInfo damageInfo )
    {
        ThrowIfDisposed();

        if (Pawn == null || !Pawn.IsValid) return;
        Pawn.TakeDamage(damageInfo);
    }

    public Task TakeDamageAsync( CTakeDamageInfo damageInfo )
    {
        return SchedulerManager.QueueOrNow((self: this, damageInfo), static s => s.self.TakeDamage(s.damageInfo));
    }

    public void TakeDamage( float damage, DamageTypes_t damageType, CBaseEntity? inflictor = null, CBaseEntity? attacker = null, CBaseEntity? ability = null )
    {
        var info = new CTakeDamageInfo(damage, damageType, inflictor, attacker, ability);
        TakeDamage(info);
    }

    public Task TakeDamageAsync( float damage, DamageTypes_t damageType, CBaseEntity? inflictor = null, CBaseEntity? attacker = null, CBaseEntity? ability = null )
    {
        return SchedulerManager.QueueOrNow((self: this, damage, damageType, inflictor, attacker, ability), static s => s.self.TakeDamage(s.damage, s.damageType, s.inflictor, s.attacker, s.ability));
    }

    public void Teleport( Vector pos, QAngle angle, Vector velocity )
    {
        if (Pawn == null) return;
        Pawn.Teleport(pos, angle, velocity);
    }

    public void Teleport( Vector? pos = null, QAngle? angle = null, Vector? velocity = null )
    {
        if (Pawn == null) return;
        Pawn.Teleport(pos, angle, velocity);
    }

    public Task TeleportAsync( Vector pos, QAngle angle, Vector velocity )
    {
        return SchedulerManager.QueueOrNow((self: this, pos, angle, velocity), static s => s.self.Teleport(s.pos, s.angle, s.velocity));
    }

    public Task TeleportAsync( Vector? pos = null, QAngle? angle = null, Vector? velocity = null )
    {
        return SchedulerManager.QueueOrNow((self: this, pos, angle, velocity), static s => s.self.Teleport(s.pos, s.angle, s.velocity));
    }

    public void Respawn()
    {
        if (Controller == null) return;
        Controller.Respawn();
    }

    public void ExecuteCommand( string command )
    {
        ThrowIfDisposed();
        NativePlayer.ExecuteCommand(Slot, command);
    }

    public Task ExecuteCommandAsync( string command )
    {
        return SchedulerManager.QueueOrNow((self: this, command), static s => s.self.ExecuteCommand(s.command));
    }

    public CEconItemView? GetLoadoutItem( Team team, loadout_slot_t slot )
    {
        ThrowIfDisposed();
        NativeBinding.ThrowIfNonMainThread();

        if (GlobalState.IsFollowingServerGuidelines)
        {
            throw new InvalidOperationException("Cannot get loadout items while \"FollowCS2ServerGuidelines\" is enabled.\n\tTo use this operation, disable the option in core.jsonc.");
        }

        if (Controller == null) return null;
        var inventoryServices = Controller.InventoryServices;
        if (inventoryServices == null || !inventoryServices.IsValid) return null;

        var item = GameHooksPublisher.GetItemInLoadoutOriginal(inventoryServices, team, slot);
        return item == 0 ? null : new CEconItemViewImpl(item);
    }

    public bool Equals( IPlayer? other )
    {
        return other is not null && SessionId == other.SessionId;
    }

    public override bool Equals( object? obj )
    {
        return obj is IPlayer player && Equals(player);
    }

    public override int GetHashCode()
    {
        return PlayerID.GetHashCode();
    }

    public void SendMessage( MessageType kind, string message, int htmlDuration = 5000 )
    {
        ThrowIfDisposed();
        NativePlayer.SendMessage(Slot, (int)kind, message, htmlDuration);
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

    public void Dispose()
    {
        _disposed = true;
    }

    public void ThrowIfDisposed()
    {
        if (_disposed) ThrowDisposed();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void ThrowDisposed() =>
        throw new ObjectDisposedException(null, $"Player object (slot={Slot},sessionId={SessionId}) has been disposed.");

    public static bool operator ==( Player? left, Player? right )
    {
        return left is null ? right is null : left.Equals(right);
    }

    public static bool operator !=( Player? left, Player? right ) => !(left == right);
}
