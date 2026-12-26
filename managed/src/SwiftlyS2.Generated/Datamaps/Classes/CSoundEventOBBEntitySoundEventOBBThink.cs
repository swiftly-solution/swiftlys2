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
    private delegate void CSoundEventOBBEntitySoundEventOBBThinkDelegate(nint a1);

    private static IUnmanagedFunction<CSoundEventOBBEntitySoundEventOBBThinkDelegate>? CSoundEventOBBEntitySoundEventOBBThinkUnmanagedFunction;
    private static Guid CSoundEventOBBEntitySoundEventOBBThinkHookGuid;

    private static IUnmanagedFunction<CSoundEventOBBEntitySoundEventOBBThinkDelegate> CSoundEventOBBEntitySoundEventOBBThinkGetUnmanagedFunction()
    {
        if (CSoundEventOBBEntitySoundEventOBBThinkUnmanagedFunction == null)
        {
            if (_core == null)
            {
                throw new InvalidOperationException("GameHooksCore is not initialized.");
            }
            var address = NativeSchema.GetDatamapFunction("CSoundEventOBBEntity", "CSoundEventOBBEntitySoundEventOBBThink");
            if (address == nint.Zero)
            {
                throw new InvalidOperationException("Failed to find the address of the datamap function CSoundEventOBBEntity::CSoundEventOBBEntitySoundEventOBBThink.");
            }
            CSoundEventOBBEntitySoundEventOBBThinkUnmanagedFunction = _core.Memory.GetUnmanagedFunctionByAddress<CSoundEventOBBEntitySoundEventOBBThinkDelegate>(address);
        }
        return CSoundEventOBBEntitySoundEventOBBThinkUnmanagedFunction;
    }

    internal static Guid HookCSoundEventOBBEntitySoundEventOBBThink()
    {
        CSoundEventOBBEntitySoundEventOBBThinkHookGuid = CSoundEventOBBEntitySoundEventOBBThinkGetUnmanagedFunction().AddHook(next => (a1) => CSoundEventOBBEntitySoundEventOBBThinkPipeline(a1, next));
        return CSoundEventOBBEntitySoundEventOBBThinkHookGuid;
    }

    internal static Guid UnhookCSoundEventOBBEntitySoundEventOBBThink()
    {
        CSoundEventOBBEntitySoundEventOBBThinkGetUnmanagedFunction().RemoveHook(CSoundEventOBBEntitySoundEventOBBThinkHookGuid);
        return Guid.Empty;
    }

    private static void CSoundEventOBBEntitySoundEventOBBThinkPipeline(nint a1, Func<CSoundEventOBBEntitySoundEventOBBThinkDelegate> next)
    {
        try
        {
            var schemaObject = EntityManager.GetEntityByAddress(a1) as CSoundEventOBBEntity ?? Helper.AsSchema<CSoundEventOBBEntity>(a1);

            var preCtx = new CSoundEventOBBEntitySoundEventOBBThinkPreContext { SchemaObject = schemaObject };
            InvokeCSoundEventOBBEntitySoundEventOBBThinkPre(ref preCtx);
            if (preCtx.HookResult == HookResult.Stop || preCtx.HookResult == HookResult.CancelOriginal)
            {
                return;
            }

            next()(a1);

            var postCtx = new CSoundEventOBBEntitySoundEventOBBThinkPostContext { SchemaObject = schemaObject };
            InvokeCSoundEventOBBEntitySoundEventOBBThinkPost(ref postCtx);
        }
        catch (Exception e)
        {
            AnsiConsole.WriteException(e);
        }
    }

    internal static void InvokeCSoundEventOBBEntitySoundEventOBBThink(nint a1)
    {
        CSoundEventOBBEntitySoundEventOBBThinkGetUnmanagedFunction().CallOriginal(a1);
    }

    internal static void InvokeCSoundEventOBBEntitySoundEventOBBThinkPre(ref CSoundEventOBBEntitySoundEventOBBThinkPreContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCSoundEventOBBEntitySoundEventOBBThinkPre(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }

    internal static void InvokeCSoundEventOBBEntitySoundEventOBBThinkPost(ref CSoundEventOBBEntitySoundEventOBBThinkPostContext ctx)
    {
        var subs = GetSubscribers(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeCSoundEventOBBEntitySoundEventOBBThinkPost(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled)
            {
                return;
            }
        }
    }
}

internal sealed class CSoundEventOBBEntitySoundEventOBBThinkHook(GameHooksService owner) : ICSoundEventOBBEntitySoundEventOBBThinkHook
{
    private event OnCSoundEventOBBEntitySoundEventOBBThinkPreDelegate? _Pre;
    private event OnCSoundEventOBBEntitySoundEventOBBThinkPostDelegate? _Post;

    public event OnCSoundEventOBBEntitySoundEventOBBThinkPreDelegate Pre
    {
        add
        {
            if (_Pre == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink, owner);
            }
            _Pre += value;
        }
        remove
        {
            _Pre -= value;
            if (_Pre == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink, owner);
            }
        }
    }

    public event OnCSoundEventOBBEntitySoundEventOBBThinkPostDelegate Post
    {
        add
        {
            if (_Post == null)
            {
                DatamapHooksPublisher.AddHookListener(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink, owner);
            }
            _Post += value;
        }
        remove
        {
            _Post -= value;
            if (_Post == null)
            {
                DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink, owner);
            }
        }
    }

    public void InvokePre(ref CSoundEventOBBEntitySoundEventOBBThinkPreContext ctx) => _Pre?.Invoke(ref ctx);
    public void InvokePost(ref CSoundEventOBBEntitySoundEventOBBThinkPostContext ctx) => _Post?.Invoke(ref ctx);

    public bool HasPreListeners => _Pre != null;
    public bool HasPostListeners => _Post != null;

    public void UnregisterListeners()
    {
        if (_Pre != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink, owner);
        }
        if (_Post != null)
        {
            DatamapHooksPublisher.RemoveHookListener(DatamapHookListener.CSoundEventOBBEntitySoundEventOBBThink, owner);
        }
    }

    public void Invoke(CSoundEventOBBEntity schemaObject) => DatamapHooksPublisher.InvokeCSoundEventOBBEntitySoundEventOBBThink(schemaObject.Address);
}