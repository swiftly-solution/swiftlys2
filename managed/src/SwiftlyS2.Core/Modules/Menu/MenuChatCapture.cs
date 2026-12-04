using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using SwiftlyS2.Shared.Commands;
using SwiftlyS2.Shared.Misc;

namespace SwiftlyS2.Core.Menu;

internal sealed class MenuChatCapture( ILogger<MenuChatCapture> logger ) : IDisposable
{
    private readonly ConcurrentDictionary<int, Func<string, bool>> handlers = new();
    private readonly Lock hookLock = new();

    private Func<int, string, bool>? selector;
    private ICommandService? commands;
    private Guid hook;
    private bool hooked;
    private bool sessionsActive;

    public void Attach( ICommandService commandService, Func<int, string, bool> selector )
    {
        lock (hookLock)
        {
            commands = commandService;
            this.selector = selector;
            SyncHookLocked();
        }
    }

    public void SetSessionsActive( bool active )
    {
        lock (hookLock)
        {
            if (sessionsActive == active)
            {
                return;
            }
            sessionsActive = active;
            SyncHookLocked();
        }
    }

    public void EnsureAttachedHook()
    {
        SetSessionsActive(true);
    }

    public IDisposable Capture( int playerId, Func<string, bool> handler )
    {
        handlers[playerId] = handler;
        SyncHook();
        return new Handle(this, playerId, handler);
    }

    public void Release( int playerId )
    {
        if (handlers.TryRemove(playerId, out _) && handlers.IsEmpty)
        {
            SyncHook();
        }
    }

    public void Dispose()
    {
        handlers.Clear();

        lock (hookLock)
        {
            if (hooked && commands is not null)
            {
                commands.UnhookClientChat(hook);
            }

            sessionsActive = false;
            hooked = false;
            hook = Guid.Empty;
            commands = null;
            selector = null;
        }
    }

    private void SyncHook()
    {
        lock (hookLock)
        {
            SyncHookLocked();
        }
    }

    private void SyncHookLocked()
    {
        var shouldHook = sessionsActive || !handlers.IsEmpty;
        if (shouldHook && !hooked)
        {
            if (commands is null)
            {
                logger.LogWarning("Menu chat capture was requested before the menu framework finished starting.");
                return;
            }

            hook = commands.HookClientChat(OnClientChat);
            hooked = true;
        }
        else if (!shouldHook && hooked)
        {
            if (commands is not null)
            {
                commands.UnhookClientChat(hook);
            }

            hook = Guid.Empty;
            hooked = false;
        }
    }

    private HookResult OnClientChat( int playerId, string text, bool teamonly )
    {
        try
        {
            if (handlers.TryGetValue(playerId, out var handler) && handler(text))
            {
                return HookResult.Stop;
            }

            return selector?.Invoke(playerId, text) == true ? HookResult.Stop : HookResult.Continue;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Menu chat capture threw for player {PlayerId}.", playerId);
            return HookResult.Continue;
        }
    }

    private sealed class Handle( MenuChatCapture owner, int playerId, Func<string, bool> handler ) : IDisposable
    {
        public void Dispose()
        {
            if (owner.handlers.TryGetValue(playerId, out var current) && ReferenceEquals(current, handler))
            {
                owner.Release(playerId);
            }
        }
    }
}
