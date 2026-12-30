using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using SwiftlyS2.Shared.Events;
using SwiftlyS2.Shared.Menu;

namespace SwiftlyS2.Core.Menu;

internal sealed class MenuRuntime(
    MenuFrameComposer composer,
    MenuRenderDiagnostics diagnostics,
    MenuChatCapture chat,
    MenuRenderWorker renderWorker,
    ILogger<MenuRuntime> logger )
{
    private readonly ConcurrentDictionary<int, MenuSession> sessions = new();
    private readonly Lock hookSync = new();
    private volatile MenuSession[] activeSessions = [];
    private IEventSubscriber? eventSubscriber;
    private EventDelegates.OnClientKeyStateChanged? keyStateHandler;
    private bool activeHooksAttached;

    public MenuChatCapture Chat => chat;

    public void ConfigureEventHooks( IEventSubscriber subscriber, EventDelegates.OnClientKeyStateChanged onKeyStateChanged )
    {
        lock (hookSync)
        {
            eventSubscriber = subscriber;
            keyStateHandler = onKeyStateChanged;
            SyncActiveHooksLocked();
        }
    }

    public void UnbindEventHooks()
    {
        lock (hookSync)
        {
            if (activeHooksAttached && eventSubscriber is not null)
            {
                if (keyStateHandler is not null)
                {
                    eventSubscriber.OnClientKeyStateChanged -= keyStateHandler;
                }
                eventSubscriber.OnTick -= OnTick;
                activeHooksAttached = false;
            }
            chat.SetSessionsActive(false);
            activeSessions = [];
            eventSubscriber = null;
            keyStateHandler = null;
        }
    }

    private void SyncActiveHooks()
    {
        lock (hookSync)
        {
            SyncActiveHooksLocked();
        }
    }

    private void SyncActiveHooksLocked()
    {
        var snapshot = sessions.IsEmpty ? [] : sessions.Values.ToArray();
        activeSessions = snapshot;

        var shouldAttach = snapshot.Length > 0;
        chat.SetSessionsActive(shouldAttach);

        if (eventSubscriber is null) return;

        if (shouldAttach && !activeHooksAttached)
        {
            if (keyStateHandler is not null)
            {
                eventSubscriber.OnClientKeyStateChanged += keyStateHandler;
            }
            eventSubscriber.OnTick += OnTick;
            activeHooksAttached = true;
        }
        else if (!shouldAttach && activeHooksAttached)
        {
            if (keyStateHandler is not null)
            {
                eventSubscriber.OnClientKeyStateChanged -= keyStateHandler;
            }
            eventSubscriber.OnTick -= OnTick;
            activeHooksAttached = false;
        }
    }

    public MenuSession? GetSession( int playerId ) => sessions.GetValueOrDefault(playerId);

    public void Attach( MenuSession session )
    {
        var playerId = session.Player.PlayerID;

        if (sessions.TryGetValue(playerId, out var existing) && !ReferenceEquals(existing, session))
        {
            var sameRenderer = string.Equals(
                existing.Instance.Renderer.Id,
                session.Instance.Renderer.Id,
                StringComparison.OrdinalIgnoreCase);

            Release(existing, returnToParent: false, clearRenderer: !sameRenderer);
        }

        sessions[playerId] = session;
        SyncActiveHooks();
        session.Invalidate();
    }

    public void Detach( int playerId ) => Detach(playerId, returnToParent: true);

    public void Detach( int playerId, bool returnToParent )
    {
        if (sessions.TryRemove(playerId, out var session))
        {
            Release(session, returnToParent);
            SyncActiveHooks();
        }
    }

    public void DetachSession( MenuSession session )
    {
        var playerId = session.Player.PlayerID;

        if (sessions.TryGetValue(playerId, out var current) && ReferenceEquals(current, session))
        {
            Detach(playerId, returnToParent: true);
        }
    }

    public void CloseByOwner( string owner )
    {
        foreach (var pair in sessions)
        {
            if (string.Equals(pair.Value.Instance.Owner, owner, StringComparison.Ordinal))
            {
                Detach(pair.Key, returnToParent: false);
            }
        }
    }

    public void CloseAll()
    {
        foreach (var playerId in sessions.Keys.ToList())
        {
            Detach(playerId, returnToParent: false);
        }
    }

    public void OnTick()
    {
        var snapshot = activeSessions;
        if (snapshot.Length == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;

        for (var i = 0; i < snapshot.Length; i++)
        {
            var session = snapshot[i];
            if (!session.IsOpen)
            {
                continue;
            }

            if (!session.Player.IsValid)
            {
                Detach(session.Player.PlayerID);
                continue;
            }

            if (session.AutoCloseAt is { } autoCloseAt && now >= autoCloseAt)
            {
                Detach(session.Player.PlayerID);
                continue;
            }

            if (!session.IsDirty && !WantsRedraw(session, now))
            {
                continue;
            }

            session.ClearDirty();
            Draw(session);
        }
    }

    private bool WantsRedraw( MenuSession session, DateTime now )
    {
        var instance = session.Instance;
        return RegionWantsRedraw(instance.Snapshot(MenuRegion.Header, session), session, now)
            || BodyWantsRedraw(instance, session, now)
            || RegionWantsRedraw(instance.Snapshot(MenuRegion.Footer, session), session, now);
    }

    private bool BodyWantsRedraw( MenuInstance instance, MenuSession session, DateTime now )
    {
        if (session.PageComponents is not { } pageComponents)
        {
            return AllBodyWantsRedraw(instance, session, now);
        }

        if (RegionWantsRedraw(pageComponents, session, now))
        {
            return true;
        }

        if (instance.HasBodyRowSources)
        {
            var body = instance.BodyComponents;
            var context = instance.RowContext(session);
            for (var i = 0; i < body.Length; i++)
            {
                if (body[i] is IMenuRowSource rowSource)
                {
                    try
                    {
                        // Poll GetRows so lazy row sources (e.g. PlayerListComponent) can refresh and call session.Invalidate().
                        _ = rowSource.GetRows(session, context);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Menu row source '{ComponentId}' threw while reporting redraw.", body[i].Id);
                    }

                    if (session.IsDirty)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private bool AllBodyWantsRedraw( MenuInstance instance, MenuSession session, DateTime now )
    {
        var body = instance.BodyComponents;
        MenuRowContext? context = null;

        for (var i = 0; i < body.Length; i++)
        {
            if (body[i] is IMenuRowSource rowSource)
            {
                context ??= instance.RowContext(session);
                IReadOnlyList<IMenuComponent> rows;
                try
                {
                    rows = rowSource.GetRows(session, context.Value);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Menu row source '{ComponentId}' threw while reporting redraw.", body[i].Id);
                    continue;
                }

                if (session.IsDirty || RegionWantsRedraw(rows, session, now))
                {
                    return true;
                }
            }
            else if (ComponentWantsRedraw(body[i], session, now))
            {
                return true;
            }
        }

        return false;
    }

    private bool RegionWantsRedraw( IReadOnlyList<IMenuComponent> components, MenuSession session, DateTime now )
    {
        for (var i = 0; i < components.Count; i++)
        {
            if (ComponentWantsRedraw(components[i], session, now))
            {
                return true;
            }
        }

        return false;
    }

    private bool ComponentWantsRedraw( IMenuComponent component, MenuSession session, DateTime now )
    {
        try
        {
            return component.IsVisible(session) && component.NeedsRedraw(session, now);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Menu component '{ComponentId}' threw while reporting redraw.", component.Id);
            return false;
        }
    }

    public void OnClientDisconnected( int playerId )
    {
        if (sessions.TryRemove(playerId, out var session))
        {
            session.IsOpen = false;
            chat.Release(playerId);
            session.Instance.NotifyClosed(session);
            SyncActiveHooks();
        }
    }

    private void Draw( MenuSession session )
    {
        try
        {
            var frame = composer.Compose(session);
            var renderer = session.Instance.Renderer;
            var context = new MenuRenderContext(session.Instance, session, frame, renderer.Id, diagnostics);
            renderWorker.Enqueue(session, renderer, context);
        }
        catch (Exception ex)
        {
            session.PageComponents = null;
            logger.LogError(ex, "Failed to compose menu '{MenuId}' for player {PlayerId}.", session.Instance.Id, session.Player.PlayerID);
        }
    }

    private void Release( MenuSession session, bool returnToParent, bool clearRenderer = true )
    {
        session.IsOpen = false;
        chat.Release(session.Player.PlayerID);

        if (clearRenderer)
        {
            try
            {
                session.Instance.Renderer.Clear(session.Player);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to clear menu '{MenuId}' for player {PlayerId}.", session.Instance.Id, session.Player.PlayerID);
            }
        }

        session.Instance.NotifyClosed(session);

        if (returnToParent && session.Instance.Parent is { } parent && session.Player.IsValid)
        {
            _ = parent.Open(session.Player);
        }
    }
}
