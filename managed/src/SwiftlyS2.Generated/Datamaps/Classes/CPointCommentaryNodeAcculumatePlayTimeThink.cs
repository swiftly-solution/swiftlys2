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
    private delegate void CPointCommentaryNodeAcculumatePlayTimeThinkDelegate(nint a1);

    private static IUnmanagedFunction<CPointCommentaryNodeAcculumatePlayTimeThinkDelegate>? CPointCommentaryNodeAcculumatePlayTimeThinkUnmanagedFunction;
    private static Guid CPointCommentaryNodeAcculumatePlayTimeThinkHookGuid;

    private static IUnmanagedFunction<CPointCommentaryNodeAcculumatePlayTimeThinkDelegate> CPointCommentaryNodeAcculumatePlayTimeThinkGetUnmanagedFunction()
    {
        if (CPointCommentaryNodeAcculumatePlayTimeThinkUnmanagedFunction == null)
        {
            if (_core == null)
            {
                throw new InvalidOperationException("GameHooksCore is not initialized.");
            }
            var address = NativeSchema.GetDatamapFunction("CPointCommentaryNode", "CPointCommentaryNodeAcculumatePlayTimeThink");
            if (address == nint.Zero)
            {
                throw new InvalidOperationException("Failed to find the address of the datamap function CPointCommentaryNode::CPointCommentaryNodeAcculumatePlayTimeThink.");
            }
            CPointCommentaryNodeAcculumatePlayTimeThinkUnmanagedFunction = _core.Memory.GetUnmanagedFunctionByAddress<CPointCommentaryNodeAcculumatePlayTimeThinkDelegate>(address);
        }
        return CPointCommentaryNodeAcculumatePlayTimeThinkUnmanagedFunction;
    }

    internal static Guid HookCPointCommentaryNodeAcculumatePlayTimeThink()
    {
        CPointCommentaryNodeAcculumatePlayTimeThinkHookGuid = CPointCommentaryNodeAcculumatePlayTimeThinkGetUnmanagedFunction().AddHook(next => (a1) => CPointCommentaryNodeAcculumatePlayTimeThinkPipeline(a1, next));
        return CPointCommentaryNodeAcculumatePlayTimeThinkHookGuid;
    }

    internal static Guid UnhookCPointCommentaryNodeAcculumatePlayTimeThink()
    {
        CPointCommentaryNodeAcculumatePlayTimeThinkGetUnmanagedFunction().RemoveHook(CPointCommentaryNodeAcculumatePlayTimeThinkHookGuid);
        return Guid.Empty;
    }

    private static void CPointCommentaryNodeAcculumatePlayTimeThinkPipeline(nint a1, Func<CPointCommentaryNodeAcculumatePlayTimeThinkDelegate> next)
    {
        try
        {
            var schemaObject = EntityManager.GetEntityByAddress(a1) as CPointCommentaryNode ?? Helper.AsSchema<CPointCommentaryNode>(a1);

            var preCtx = new CPointCommentaryNodeAcculumatePlayTimeThinkPreContext { SchemaObject = schemaObject };
            InvokeCPointCommentaryNodeAcculumatePlayTimeThinkPre(ref preCtx);
            if (preCtx.HookResult == HookResult.Stop || preCtx.HookResult == HookResult.CancelOriginal)
            {
                return;
            }

            next()(a1);

            var postCtx = new CPointCommentaryNodeAcculumatePlayTimeThinkPostContext { SchemaObject = schemaObject };
            InvokeCPointCommentaryNodeAcculumatePlayTimeThinkPost(ref postCtx);
        }
        catch (Exception e)
        {
            AnsiConsole.WriteException(e);
        }
    }

    internal static void InvokeCPointCommentaryNodeAcculumatePlayTimeThink(nint a1)
    {
        CPointCommentaryNodeAcculumatePlayTimeThinkGetUnmanagedFunction().CallOriginal(a1);
    }

    internal static void InvokeCPointCommentaryNodeAcculumatePlayTimeThinkPre(ref CPointCommentaryNodeAcculumatePlayTimeThinkPreContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCPointCommentaryNodeAcculumatePlayTimeThinkPre(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }

    internal static void InvokeCPointCommentaryNodeAcculumatePlayTimeThinkPost(ref CPointCommentaryNodeAcculumatePlayTimeThinkPostContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCPointCommentaryNodeAcculumatePlayTimeThinkPost(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }
}

internal sealed class CPointCommentaryNodeAcculumatePlayTimeThinkHook(GameHooksService owner) : ICPointCommentaryNodeAcculumatePlayTimeThinkHook
{
    private event OnCPointCommentaryNodeAcculumatePlayTimeThinkPreDelegate? _Pre;
    private event OnCPointCommentaryNodeAcculumatePlayTimeThinkPostDelegate? _Post;

    public event OnCPointCommentaryNodeAcculumatePlayTimeThinkPreDelegate Pre
    {
        add
        {
            if (_Pre == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink, owner);
            }
            _Pre += value;
        }
        remove
        {
            _Pre -= value;
            if (_Pre == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink, owner);
            }
        }
    }

    public event OnCPointCommentaryNodeAcculumatePlayTimeThinkPostDelegate Post
    {
        add
        {
            if (_Post == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink, owner);
            }
            _Post += value;
        }
        remove
        {
            _Post -= value;
            if (_Post == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink, owner);
            }
        }
    }

    public void InvokePre(ref CPointCommentaryNodeAcculumatePlayTimeThinkPreContext ctx) => _Pre?.Invoke(ref ctx);
    public void InvokePost(ref CPointCommentaryNodeAcculumatePlayTimeThinkPostContext ctx) => _Post?.Invoke(ref ctx);

    public bool HasPreListeners => _Pre != null;
    public bool HasPostListeners => _Post != null;

    public void UnregisterListeners()
    {
        if (_Pre != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink, owner);
        }
        if (_Post != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CPointCommentaryNodeAcculumatePlayTimeThink, owner);
        }
    }

    public void Invoke(CPointCommentaryNode schemaObject) => DatamapHooksPublisher.InvokeCPointCommentaryNodeAcculumatePlayTimeThink(schemaObject.Address);
}