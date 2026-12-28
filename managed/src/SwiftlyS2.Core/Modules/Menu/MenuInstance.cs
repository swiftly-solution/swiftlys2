using System.Collections.Concurrent;
using SwiftlyS2.Core.Players;
using SwiftlyS2.Core.Translations;
using SwiftlyS2.Shared.Menu;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.Menu;

internal sealed class MenuInstance : IMenu
{
    private volatile IMenuComponent[][] regions = [[], [], []];
    private volatile bool hasBodyRowSources;

    private readonly Dictionary<int, MenuSession> sessions = [];
    private readonly Lock sessionLock = new();
    private readonly Lock componentLock = new();
    private readonly MenuRuntime runtime;
    private readonly IPlayerManagerService players;
    private readonly IReadOnlyDictionary<string, Func<MenuActionContext, ValueTask>> actionHandlers;

    public MenuInstance(
        string id,
        string owner,
        MenuRuntime runtime,
        IPlayerManagerService players,
        IMenuRenderer renderer,
        IMenuKeymap keymap,
        MenuInputMethod inputMethod,
        TimeSpan? autoCloseDelay,
        IReadOnlyDictionary<string, Func<MenuActionContext, ValueTask>> actionHandlers,
        IMenu? parent,
        int itemsPerPage )
    {
        Id = id;
        Owner = owner;
        this.runtime = runtime;
        this.players = players;
        Renderer = renderer;
        Keymap = keymap;
        InputMethod = inputMethod;
        AutoCloseDelay = autoCloseDelay;
        this.actionHandlers = actionHandlers;
        Parent = parent;
        ItemsPerPage = Math.Max(1, itemsPerPage);
    }

    public string Id { get; }

    public string Owner { get; }

    public IMenuRenderer Renderer { get; }

    public IMenuKeymap Keymap { get; }

    public MenuInputMethod InputMethod { get; }

    public IMenu? Parent { get; set; }

    public int ItemsPerPage { get; }

    public TimeSpan? AutoCloseDelay { get; }

    public object? Tag { get; set; }

    public bool IsDisposed { get; private set; }

    internal MenuHintCache? ButtonHints { get; set; }

    internal ConcurrentDictionary<Func<string, string>, MenuNode> ChatHints { get; } = new();

    public IReadOnlyList<IMenuSession> Sessions {
        get {
            lock (sessionLock)
            {
                return sessions.Values.Cast<IMenuSession>().ToList();
            }
        }
    }

    public event Action<IMenuSession>? Opened;

    public event Action<IMenuSession>? Closed;

    public event Action<IMenuSession>? FocusChanged;

    public IReadOnlyList<IMenuComponent> GetComponents( MenuRegion region ) => [.. regions[(int)region]];

    public void Add( MenuRegion region, IMenuComponent component )
    {
        Track(component);
        Replace(region, current => [.. current, component]);
        InvalidateAll();
    }

    public void Insert( MenuRegion region, int index, IMenuComponent component )
    {
        Track(component);

        Replace(region, current =>
        {
            var list = current.ToList();
            list.Insert(Math.Clamp(index, 0, list.Count), component);
            return [.. list];
        });

        InvalidateAll();
    }

    public bool Remove( IMenuComponent component )
    {
        var removed = false;

        lock (componentLock)
        {
            var next = regions.ToArray();

            for (var region = 0; region < next.Length; region++)
            {
                var position = Array.IndexOf(next[region], component);

                if (position >= 0)
                {
                    next[region] = [.. next[region][..position], .. next[region][(position + 1)..]];
                    removed = true;

                    if (component is IMenuRowSource rowSource)
                    {
                        rowSource.RowsChanged -= InvalidateAll;
                    }
                }
            }

            if (removed)
            {
                regions = next;
                hasBodyRowSources = ContainsRowSource(next[(int)MenuRegion.Body]);
            }
        }

        if (removed)
        {
            InvalidateAll();
        }

        return removed;
    }

    public IMenuSession Open( IPlayer player )
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        var session = new MenuSession(this, player, runtime.Chat);

        lock (sessionLock)
        {
            sessions[player.PlayerID] = session;
        }

        runtime.Attach(session);
        Opened?.Invoke(session);
        return session;
    }

    public IReadOnlyList<IMenuSession> OpenForAll()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        var active = PlayerManagerService.ActivePlayers;
        var opened = new List<IMenuSession>(active.Length);
        for (var i = 0; i < active.Length; i++)
        {
            var player = active[i];
            if (player.IsValid && !player.IsFakeClient && (player.Controller?.IsValid ?? false))
            {
                opened.Add(Open(player));
            }
        }
        return opened;
    }

    public void Close( IPlayer player )
    {
        MenuSession? session;

        lock (sessionLock)
        {
            session = sessions.GetValueOrDefault(player.PlayerID);
        }

        if (session is not null)
        {
            runtime.DetachSession(session);
        }
    }

    public void CloseAll()
    {
        List<MenuSession> open;

        lock (sessionLock)
        {
            open = sessions.Values.ToList();
        }

        foreach (var session in open)
        {
            runtime.DetachSession(session);
        }
    }

    public IMenuSession? GetSession( IPlayer player )
    {
        lock (sessionLock)
        {
            return sessions.GetValueOrDefault(player.PlayerID);
        }
    }

    public void Dispose()
    {
        if (IsDisposed)
        {
            return;
        }

        IsDisposed = true;
        CloseAll();

        lock (componentLock)
        {
            regions = [[], [], []];
            hasBodyRowSources = false;
        }
    }

    internal IMenuComponent[] Snapshot( MenuRegion region, IMenuSession session )
    {
        var source = regions[(int)region];
        return region == MenuRegion.Body && hasBodyRowSources ? ExpandRows(source, session) : source;
    }

    internal IMenuComponent[] BodyComponents => regions[(int)MenuRegion.Body];

    internal IReadOnlyList<IMenuComponent> RowsOf( IMenuRowSource rowSource, IMenuSession session )
        => rowSource.GetRows(session, RowContext(session));

    private MenuRowContext RowContext( IMenuSession session )
        => new() { Translate = GlobalLocalization.For(session.Player), Players = players };

    private static bool ContainsRowSource( IMenuComponent[] components )
    {
        for (var i = 0; i < components.Length; i++)
        {
            if (components[i] is IMenuRowSource)
            {
                return true;
            }
        }
        return false;
    }

    private IMenuComponent[] ExpandRows( IMenuComponent[] source, IMenuSession session )
    {
        var expanded = new List<IMenuComponent>(source.Length);
        var context = RowContext(session);

        foreach (var component in source)
        {
            if (component is IMenuRowSource rowSource)
            {
                expanded.AddRange(rowSource.GetRows(session, context));
            }
            else
            {
                expanded.Add(component);
            }
        }

        return [.. expanded];
    }

    private void Track( IMenuComponent component )
    {
        if (component is IMenuRowSource rowSource)
        {
            rowSource.RowsChanged += InvalidateAll;
        }
    }

    internal void CollectVisible( MenuRegion region, IMenuSession session, List<IMenuComponent> destination )
    {
        destination.Clear();
        var source = regions[(int)region];

        if (region == MenuRegion.Body && hasBodyRowSources)
        {
            var context = RowContext(session);
            for (var i = 0; i < source.Length; i++)
            {
                var component = source[i];
                if (component is IMenuRowSource rowSource)
                {
                    var rows = rowSource.GetRows(session, context);
                    for (var j = 0; j < rows.Count; j++)
                    {
                        destination.Add(rows[j]);
                    }
                }
                else
                {
                    destination.Add(component);
                }
            }

            var write = 0;
            for (var i = 0; i < destination.Count; i++)
            {
                var component = destination[i];
                if (component.IsVisible(session))
                {
                    destination[write++] = component;
                }
            }

            if (write < destination.Count)
            {
                destination.RemoveRange(write, destination.Count - write);
            }

            return;
        }

        for (var i = 0; i < source.Length; i++)
        {
            var component = source[i];
            if (component.IsVisible(session))
            {
                destination.Add(component);
            }
        }
    }

    internal List<IMenuComponent> GetFocusables( IMenuSession session )
    {
        var source = Snapshot(MenuRegion.Body, session);
        var focusables = new List<IMenuComponent>(source.Length);

        foreach (var component in source)
        {
            if (component.IsFocusable && component.IsVisible(session))
            {
                focusables.Add(component);
            }
        }

        return focusables;
    }

    internal int CountFocusables( IMenuSession session )
    {
        var count = 0;

        foreach (var component in Snapshot(MenuRegion.Body, session))
        {
            if (component.IsFocusable && component.IsVisible(session))
            {
                count++;
            }
        }

        return count;
    }

    internal IMenuComponent? FocusableAtClamped( IMenuSession session, int index )
    {
        var position = 0;
        IMenuComponent? found = null;

        foreach (var component in Snapshot(MenuRegion.Body, session))
        {
            if (component.IsFocusable && component.IsVisible(session))
            {
                found = component;

                if (position++ >= index)
                {
                    break;
                }
            }
        }

        return found;
    }

    internal int IndexOfFocusable( IMenuSession session, IMenuComponent target )
    {
        var position = 0;

        foreach (var component in Snapshot(MenuRegion.Body, session))
        {
            if (component.IsFocusable && component.IsVisible(session))
            {
                if (ReferenceEquals(component, target))
                {
                    return position;
                }

                position++;
            }
        }

        return -1;
    }

    private void Replace( MenuRegion region, Func<IMenuComponent[], IMenuComponent[]> change )
    {
        lock (componentLock)
        {
            var next = regions.ToArray();
            next[(int)region] = change(next[(int)region]);
            regions = next;
            if (region == MenuRegion.Body)
            {
                hasBodyRowSources = ContainsRowSource(next[(int)MenuRegion.Body]);
            }
        }
    }

    internal bool TryGetActionHandler( string actionName, out Func<MenuActionContext, ValueTask> handler )
        => actionHandlers.TryGetValue(actionName, out handler!);

    internal void NotifyFocusChanged( MenuSession session )
    {
        FocusChanged?.Invoke(session);
    }

    internal void NotifyClosed( MenuSession session )
    {
        lock (sessionLock)
        {
            if (sessions.TryGetValue(session.Player.PlayerID, out var existing) && ReferenceEquals(existing, session))
            {
                _ = sessions.Remove(session.Player.PlayerID);
            }
        }

        Closed?.Invoke(session);
    }

    private void InvalidateAll()
    {
        lock (sessionLock)
        {
            foreach (var session in sessions.Values)
            {
                session.ClampFocus();
                session.Invalidate();
            }
        }
    }
}
