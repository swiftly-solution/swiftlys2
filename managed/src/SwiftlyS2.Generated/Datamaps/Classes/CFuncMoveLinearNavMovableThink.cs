using Spectre.Console;
using SwiftlyS2.Core.EntitySystem;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.GameHooks;
using SwiftlyS2.Shared.Memory;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.SchemaDefinitions;

namespace SwiftlyS2.Core.GameHooks;

internal static partial class DatamapHooksPublisher
{
    private delegate void CFuncMoveLinearNavMovableThinkDelegate(nint a1);

    private static IUnmanagedFunction<CFuncMoveLinearNavMovableThinkDelegate>? CFuncMoveLinearNavMovableThinkUnmanagedFunction;
    private static Guid CFuncMoveLinearNavMovableThinkHookGuid;

    private static IUnmanagedFunction<CFuncMoveLinearNavMovableThinkDelegate> CFuncMoveLinearNavMovableThinkGetUnmanagedFunction()
    {
        if (CFuncMoveLinearNavMovableThinkUnmanagedFunction == null)
        {
            if (_core == null)
            {
                throw new InvalidOperationException("GameHooksCore is not initialized.");
            }
            var address = NativeSchema.GetDatamapFunction("CFuncMoveLinear", "CFuncMoveLinearNavMovableThink");
            if (address == nint.Zero)
            {
                throw new InvalidOperationException("Failed to find the address of the datamap function CFuncMoveLinear::CFuncMoveLinearNavMovableThink.");
            }
            CFuncMoveLinearNavMovableThinkUnmanagedFunction = _core.Memory.GetUnmanagedFunctionByAddress<CFuncMoveLinearNavMovableThinkDelegate>(address);
        }
        return CFuncMoveLinearNavMovableThinkUnmanagedFunction;
    }

    internal static Guid HookCFuncMoveLinearNavMovableThink()
    {
        CFuncMoveLinearNavMovableThinkHookGuid = CFuncMoveLinearNavMovableThinkGetUnmanagedFunction().AddHook(next => (a1) => CFuncMoveLinearNavMovableThinkPipeline(a1, next));
        return CFuncMoveLinearNavMovableThinkHookGuid;
    }

    internal static Guid UnhookCFuncMoveLinearNavMovableThink()
    {
        CFuncMoveLinearNavMovableThinkGetUnmanagedFunction().RemoveHook(CFuncMoveLinearNavMovableThinkHookGuid);
        return Guid.Empty;
    }

    private static void CFuncMoveLinearNavMovableThinkPipeline(nint a1, Func<CFuncMoveLinearNavMovableThinkDelegate> next)
    {
        try
        {
            var schemaObject = EntityManager.GetEntityByAddress(a1) as CFuncMoveLinear ?? Helper.AsSchema<CFuncMoveLinear>(a1);

            var preCtx = new CFuncMoveLinearNavMovableThinkPreContext { SchemaObject = schemaObject };
            InvokeCFuncMoveLinearNavMovableThinkPre(ref preCtx);
            if (preCtx.HookResult == HookResult.Stop || preCtx.HookResult == HookResult.CancelOriginal)
            {
                return;
            }

            next()(a1);

            var postCtx = new CFuncMoveLinearNavMovableThinkPostContext { SchemaObject = schemaObject };
            InvokeCFuncMoveLinearNavMovableThinkPost(ref postCtx);
        }
        catch (Exception e)
        {
            AnsiConsole.WriteException(e);
        }
    }

    internal static void InvokeCFuncMoveLinearNavMovableThink(nint a1)
    {
        CFuncMoveLinearNavMovableThinkGetUnmanagedFunction().CallOriginal(a1);
    }

    internal static void InvokeCFuncMoveLinearNavMovableThinkPre(ref CFuncMoveLinearNavMovableThinkPreContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CFuncMoveLinearNavMovableThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCFuncMoveLinearNavMovableThinkPre(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }

    internal static void InvokeCFuncMoveLinearNavMovableThinkPost(ref CFuncMoveLinearNavMovableThinkPostContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CFuncMoveLinearNavMovableThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCFuncMoveLinearNavMovableThinkPost(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }
}

internal sealed class CFuncMoveLinearNavMovableThinkHook(GameHooksService owner) : ICFuncMoveLinearNavMovableThinkHook
{
    private event OnCFuncMoveLinearNavMovableThinkPreDelegate? _Pre;
    private event OnCFuncMoveLinearNavMovableThinkPostDelegate? _Post;

    public event OnCFuncMoveLinearNavMovableThinkPreDelegate Pre
    {
        add
        {
            if (_Pre == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CFuncMoveLinearNavMovableThink, owner);
            }
            _Pre += value;
        }
        remove
        {
            _Pre -= value;
            if (_Pre == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CFuncMoveLinearNavMovableThink, owner);
            }
        }
    }

    public event OnCFuncMoveLinearNavMovableThinkPostDelegate Post
    {
        add
        {
            if (_Post == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CFuncMoveLinearNavMovableThink, owner);
            }
            _Post += value;
        }
        remove
        {
            _Post -= value;
            if (_Post == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CFuncMoveLinearNavMovableThink, owner);
            }
        }
    }

    public void InvokePre(ref CFuncMoveLinearNavMovableThinkPreContext ctx) => _Pre?.Invoke(ref ctx);
    public void InvokePost(ref CFuncMoveLinearNavMovableThinkPostContext ctx) => _Post?.Invoke(ref ctx);

    public bool HasPreListeners => _Pre != null;
    public bool HasPostListeners => _Post != null;

    public void UnregisterListeners()
    {
        if (_Pre != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CFuncMoveLinearNavMovableThink, owner);
        }
        if (_Post != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CFuncMoveLinearNavMovableThink, owner);
        }
    }

    public void Invoke(CFuncMoveLinear schemaObject) => DatamapHooksPublisher.InvokeCFuncMoveLinearNavMovableThink(schemaObject.Address);
}