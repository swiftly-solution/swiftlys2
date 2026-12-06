using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using Spectre.Console;
using SwiftlyS2.Core.Memory;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Memory;

namespace SwiftlyS2.Core.Hooks;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void MidHookInternalDelegate( void* contextPtr );

internal class HookManager
{
    private abstract class HookNode
    {
        public required Guid Id { get; init; }
        public Delegate? BuiltDelegate { get; set; }
        public nint BuiltPointer { get; set; }

        public abstract void Build( HookNode? nextNode, HookChain chain );
        public abstract void WarmOriginal( nint originalPtr );

        public void Reset()
        {
            BuiltDelegate = null;
            BuiltPointer = nint.Zero;
            ClearCache();
        }

        protected abstract void ClearCache();
    }

    private sealed class HookNode<TDelegate> : HookNode where TDelegate : Delegate
    {
        public required Func<Func<TDelegate>, TDelegate> CallbackBuilder { get; init; }
        private TDelegate? cachedNextDelegate;

        protected override void ClearCache()
        {
            cachedNextDelegate = null;
        }

        public override void WarmOriginal( nint originalPtr )
        {
            if (originalPtr != nint.Zero)
            {
                cachedNextDelegate = DelegateCache<TDelegate>.Get(originalPtr);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TDelegate ResolveOriginalSlow( HookChain chain )
        {
            var resolved = DelegateCache<TDelegate>.Get(chain.OriginalFunctionAddress);
            cachedNextDelegate = resolved;
            return resolved;
        }

        public override void Build( HookNode? nextNode, HookChain chain )
        {
            ClearCache();

            Func<TDelegate> nextGetter;
            if (nextNode is not null)
            {
                if (nextNode.BuiltDelegate is TDelegate typedNext)
                {
                    cachedNextDelegate = typedNext;
                }
                else if (TryRebindManagedDelegate(nextNode.BuiltDelegate!, out var rebound))
                {
                    cachedNextDelegate = rebound;
                }
                else
                {
                    if (nextNode.BuiltPointer == nint.Zero)
                    {
                        nextNode.BuiltPointer = Marshal.GetFunctionPointerForDelegate(nextNode.BuiltDelegate!);
                    }
                    cachedNextDelegate = CreateCalliBridge(nextNode.BuiltPointer);
                }

                var directTarget = cachedNextDelegate!;
                nextGetter = () => directTarget;
            }
            else
            {
                nextGetter = () => cachedNextDelegate ?? ResolveOriginalSlow(chain);
            }

            BuiltDelegate = CallbackBuilder(nextGetter);
        }

        private static bool TryRebindManagedDelegate( Delegate source, out TDelegate? result )
        {
            if (source.GetInvocationList().Length == 1)
            {
                var bound = source.Target is not null
                    ? Delegate.CreateDelegate(typeof(TDelegate), source.Target, source.Method, throwOnBindFailure: false)
                    : Delegate.CreateDelegate(typeof(TDelegate), source.Method, throwOnBindFailure: false);
                if (bound is TDelegate typed)
                {
                    result = typed;
                    return true;
                }
            }

            result = null;
            return false;
        }

        private static TDelegate CreateCalliBridge( nint targetPtr )
        {
            var invoke = typeof(TDelegate).GetMethod("Invoke")!;
            var parms = invoke.GetParameters();
            var paramTypes = new Type[parms.Length];
            for (var i = 0; i < parms.Length; i++)
            {
                paramTypes[i] = parms[i].ParameterType;
            }

            var attr = typeof(TDelegate).GetCustomAttribute<UnmanagedFunctionPointerAttribute>();
            var callConv = attr?.CallingConvention ?? CallingConvention.Winapi;

            var dm = new DynamicMethod(
                "SwHookCalliBridge",
                invoke.ReturnType,
                paramTypes,
                typeof(HookManager).Module,
                skipVisibility: true);

            var il = dm.GetILGenerator();
            for (var i = 0; i < paramTypes.Length; i++)
            {
                il.Emit(OpCodes.Ldarg, i);
            }
            il.Emit(OpCodes.Ldc_I8, (long)targetPtr);
            il.Emit(OpCodes.Conv_I);
            il.EmitCalli(OpCodes.Calli, callConv, invoke.ReturnType, paramTypes);
            il.Emit(OpCodes.Ret);

            return dm.CreateDelegate<TDelegate>();
        }
    }

    private class MidHookNode
    {
        public required Guid Id { get; init; }
        public nint HookHandle { get; set; }
        public required MidHookDelegate BuiltDelegate { get; init; }
    }

    private class HookChain
    {
        public bool Hooked { get; set; } = false;
        public required nint FunctionAddress { get; set; }
        public nint HookHandle { get; set; }
        public nint OriginalFunctionAddress { get; set; }
        public Delegate? EntryDelegate { get; set; }
        public List<HookNode> Nodes { get; } = [];
    }

    private class MidHookChain
    {
        public bool Hooked { get; set; } = false;
        public required nint Address { get; set; }
        public nint HookHandle { get; set; }
        public List<MidHookNode> Nodes { get; } = [];
        public MidHookNode[] Snapshot = [];
        public MidHookInternalDelegate? InternalCallback { get; set; } // Keep delegate alive
    }

    private readonly Lock sync = new();
    private readonly ConcurrentDictionary<nint, HookChain> chains = new();
    private readonly ConcurrentDictionary<nint, MidHookChain> midChains = new();

    public bool IsMidHooked( nint address )
    {
        return midChains.TryGetValue(address, out var chain) && chain.Hooked;
    }

    public bool IsHooked( nint functionAddress )
    {
        return chains.TryGetValue(functionAddress, out var chain) && chain.Hooked;
    }

    public nint GetOriginal( nint functionAddress )
    {
        return chains.TryGetValue(functionAddress, out var chain)
            ? (!chain.Hooked ? functionAddress : chain.OriginalFunctionAddress)
            : nint.Zero;
    }

    public Guid AddMidHook( nint address, MidHookDelegate callback )
    {
        lock (sync)
        {
            var node = new MidHookNode {
                Id = Guid.NewGuid(),
                BuiltDelegate = callback,
            };

            if (!midChains.TryGetValue(address, out var chain))
            {
                chain = new MidHookChain {
                    Address = address,
                    HookHandle = NativeHooks.AllocateMHook()
                };

                MidHookInternalDelegate internalCallback;

                unsafe
                {
                    internalCallback = ( contextPtr ) =>
                    {
                        ref var ctx = ref Unsafe.AsRef<MidHookContext>(contextPtr);
                        var snap = Volatile.Read(ref chain.Snapshot);
                        for (var i = 0; i < snap.Length; i++)
                        {
                            try
                            {
                                snap[i].BuiltDelegate(ref ctx);
                            }
                            catch (Exception e)
                            {
                                AnsiConsole.WriteException(e);
                            }
                        }
                    };
                }

                // Keep delegate alive to prevent GC
                chain.InternalCallback = internalCallback;
                var callbackPtr = Marshal.GetFunctionPointerForDelegate(internalCallback);

                NativeHooks.SetMHook(chain.HookHandle, address, callbackPtr);
                midChains[address] = chain;
            }

            chain.Nodes.Add(node);
            Volatile.Write(ref chain.Snapshot, [.. chain.Nodes]);

            if (!chain.Hooked)
            {
                NativeHooks.EnableMHook(chain.HookHandle);
                chain.Hooked = true;
            }

            return node.Id;
        }
    }

    public Guid AddHook<TDelegate>( nint functionAddress, Func<Func<TDelegate>, TDelegate> callbackBuilder )
        where TDelegate : Delegate
    {
        lock (sync)
        {
            var node = new HookNode<TDelegate> {
                Id = Guid.NewGuid(),
                CallbackBuilder = callbackBuilder,
            };

            var createdChain = false;
            if (!chains.TryGetValue(functionAddress, out var chain))
            {
                chain = new HookChain { FunctionAddress = functionAddress };
                chains[functionAddress] = chain;
                createdChain = true;
            }
            chain.Nodes.Add(node);
            try
            {
                RebuildChain(chain);
            }
            catch
            {
                _ = chain.Nodes.Remove(node);
                if (chain.Nodes.Count == 0)
                {
                    if (createdChain)
                    {
                        _ = chains.TryRemove(functionAddress, out _);
                    }
                }
                else
                {
                    try
                    {
                        RebuildChain(chain);
                    }
                    catch (Exception rollbackEx)
                    {
                        AnsiConsole.WriteException(rollbackEx);
                    }
                }
                throw;
            }

            return node.Id;
        }
    }

    public void RemoveMidHook( List<Guid> nodeIds )
    {
        if (nodeIds.Count == 0) return;

        lock (sync)
        {
            foreach (var chain in midChains.Values)
            {
                if (chain.Nodes.RemoveAll(n => nodeIds.Contains(n.Id)) == 0)
                    continue;

                Volatile.Write(ref chain.Snapshot, [.. chain.Nodes]);

                // Disable rather than deallocate: the removal may come from inside the hook callback itself.
                if (chain.Nodes.Count == 0 && chain.Hooked)
                {
                    NativeHooks.DisableMHook(chain.HookHandle);
                    chain.Hooked = false;
                }
            }
        }
    }

    public void Remove( List<Guid> nodeIds )
    {
        if (nodeIds.Count == 0) return;

        lock (sync)
        {
            foreach (var chain in chains.Values)
            {
                if (chain.Nodes.RemoveAll(n => nodeIds.Contains(n.Id)) == 0)
                    continue;

                RebuildChain(chain);
            }
        }
    }

    private static void RebuildChain( HookChain chain )
    {
        for (var i = 0; i < chain.Nodes.Count; i++)
        {
            chain.Nodes[i].Reset();
        }
        chain.EntryDelegate = null;
        chain.OriginalFunctionAddress = 0;

        if (chain.HookHandle != 0)
        {
            NativeHooks.DeallocateHook(chain.HookHandle);
            chain.HookHandle = 0;
        }
        chain.Hooked = false;

        var count = chain.Nodes.Count;
        if (count == 0)
        {
            return;
        }

        try
        {
            // Build from tail (calls C++ original) back to head (entered from single native SafetyHook detour).
            for (var i = count - 1; i >= 0; i--)
            {
                var nextNode = (i + 1 < count) ? chain.Nodes[i + 1] : null;
                chain.Nodes[i].Build(nextNode, chain);
            }

            var head = chain.Nodes[0];
            chain.EntryDelegate = head.BuiltDelegate;
            head.BuiltPointer = Marshal.GetFunctionPointerForDelegate(head.BuiltDelegate!);

            chain.HookHandle = NativeHooks.AllocateHook();
            NativeHooks.SetHook(chain.HookHandle, chain.FunctionAddress, head.BuiltPointer);
            chain.OriginalFunctionAddress = NativeHooks.GetHookOriginal(chain.HookHandle);
            chain.Nodes[count - 1].WarmOriginal(chain.OriginalFunctionAddress);
            NativeHooks.EnableHook(chain.HookHandle);
            chain.Hooked = true;
        }
        catch
        {
            for (var i = 0; i < chain.Nodes.Count; i++)
            {
                chain.Nodes[i].Reset();
            }
            chain.EntryDelegate = null;
            chain.OriginalFunctionAddress = 0;
            if (chain.HookHandle != 0)
            {
                NativeHooks.DeallocateHook(chain.HookHandle);
                chain.HookHandle = 0;
            }
            chain.Hooked = false;
            throw;
        }
    }
}
