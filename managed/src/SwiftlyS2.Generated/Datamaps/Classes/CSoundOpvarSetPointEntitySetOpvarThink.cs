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
    private delegate void CSoundOpvarSetPointEntitySetOpvarThinkDelegate(nint a1);

    private static IUnmanagedFunction<CSoundOpvarSetPointEntitySetOpvarThinkDelegate>? CSoundOpvarSetPointEntitySetOpvarThinkUnmanagedFunction;
    private static Guid CSoundOpvarSetPointEntitySetOpvarThinkHookGuid;

    private static IUnmanagedFunction<CSoundOpvarSetPointEntitySetOpvarThinkDelegate> CSoundOpvarSetPointEntitySetOpvarThinkGetUnmanagedFunction()
    {
        if (CSoundOpvarSetPointEntitySetOpvarThinkUnmanagedFunction == null)
        {
            if (_core == null)
            {
                throw new InvalidOperationException("GameHooksCore is not initialized.");
            }
            var address = NativeSchema.GetDatamapFunction("CSoundOpvarSetPointEntity", "CSoundOpvarSetPointEntitySetOpvarThink");
            if (address == nint.Zero)
            {
                throw new InvalidOperationException("Failed to find the address of the datamap function CSoundOpvarSetPointEntity::CSoundOpvarSetPointEntitySetOpvarThink.");
            }
            CSoundOpvarSetPointEntitySetOpvarThinkUnmanagedFunction = _core.Memory.GetUnmanagedFunctionByAddress<CSoundOpvarSetPointEntitySetOpvarThinkDelegate>(address);
        }
        return CSoundOpvarSetPointEntitySetOpvarThinkUnmanagedFunction;
    }

    internal static Guid HookCSoundOpvarSetPointEntitySetOpvarThink()
    {
        CSoundOpvarSetPointEntitySetOpvarThinkHookGuid = CSoundOpvarSetPointEntitySetOpvarThinkGetUnmanagedFunction().AddHook(next => (a1) => CSoundOpvarSetPointEntitySetOpvarThinkPipeline(a1, next));
        return CSoundOpvarSetPointEntitySetOpvarThinkHookGuid;
    }

    internal static Guid UnhookCSoundOpvarSetPointEntitySetOpvarThink()
    {
        CSoundOpvarSetPointEntitySetOpvarThinkGetUnmanagedFunction().RemoveHook(CSoundOpvarSetPointEntitySetOpvarThinkHookGuid);
        return Guid.Empty;
    }

    private static void CSoundOpvarSetPointEntitySetOpvarThinkPipeline(nint a1, Func<CSoundOpvarSetPointEntitySetOpvarThinkDelegate> next)
    {
        try
        {
            var schemaObject = EntityManager.GetEntityByAddress(a1) as CSoundOpvarSetPointEntity ?? Helper.AsSchema<CSoundOpvarSetPointEntity>(a1);

            var preCtx = new CSoundOpvarSetPointEntitySetOpvarThinkPreContext { SchemaObject = schemaObject };
            InvokeCSoundOpvarSetPointEntitySetOpvarThinkPre(ref preCtx);
            if (preCtx.HookResult == HookResult.Stop || preCtx.HookResult == HookResult.CancelOriginal)
            {
                return;
            }

            next()(a1);

            var postCtx = new CSoundOpvarSetPointEntitySetOpvarThinkPostContext { SchemaObject = schemaObject };
            InvokeCSoundOpvarSetPointEntitySetOpvarThinkPost(ref postCtx);
        }
        catch (Exception e)
        {
            AnsiConsole.WriteException(e);
        }
    }

    internal static void InvokeCSoundOpvarSetPointEntitySetOpvarThink(nint a1)
    {
        CSoundOpvarSetPointEntitySetOpvarThinkGetUnmanagedFunction().CallOriginal(a1);
    }

    internal static void InvokeCSoundOpvarSetPointEntitySetOpvarThinkPre(ref CSoundOpvarSetPointEntitySetOpvarThinkPreContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCSoundOpvarSetPointEntitySetOpvarThinkPre(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }

    internal static void InvokeCSoundOpvarSetPointEntitySetOpvarThinkPost(ref CSoundOpvarSetPointEntitySetOpvarThinkPostContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCSoundOpvarSetPointEntitySetOpvarThinkPost(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }
}

internal sealed class CSoundOpvarSetPointEntitySetOpvarThinkHook(GameHooksService owner) : ICSoundOpvarSetPointEntitySetOpvarThinkHook
{
    private event OnCSoundOpvarSetPointEntitySetOpvarThinkPreDelegate? _Pre;
    private event OnCSoundOpvarSetPointEntitySetOpvarThinkPostDelegate? _Post;

    public event OnCSoundOpvarSetPointEntitySetOpvarThinkPreDelegate Pre
    {
        add
        {
            if (_Pre == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink, owner);
            }
            _Pre += value;
        }
        remove
        {
            _Pre -= value;
            if (_Pre == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink, owner);
            }
        }
    }

    public event OnCSoundOpvarSetPointEntitySetOpvarThinkPostDelegate Post
    {
        add
        {
            if (_Post == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink, owner);
            }
            _Post += value;
        }
        remove
        {
            _Post -= value;
            if (_Post == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink, owner);
            }
        }
    }

    public void InvokePre(ref CSoundOpvarSetPointEntitySetOpvarThinkPreContext ctx) => _Pre?.Invoke(ref ctx);
    public void InvokePost(ref CSoundOpvarSetPointEntitySetOpvarThinkPostContext ctx) => _Post?.Invoke(ref ctx);

    public bool HasPreListeners => _Pre != null;
    public bool HasPostListeners => _Post != null;

    public void UnregisterListeners()
    {
        if (_Pre != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink, owner);
        }
        if (_Post != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundOpvarSetPointEntitySetOpvarThink, owner);
        }
    }

    public void Invoke(CSoundOpvarSetPointEntity schemaObject) => DatamapHooksPublisher.InvokeCSoundOpvarSetPointEntitySetOpvarThink(schemaObject.Address);
}