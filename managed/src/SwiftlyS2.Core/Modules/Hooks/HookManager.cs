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
            Volatile.Write(ref cachedNextDelegate, null);
        }

        public override void WarmOriginal( nint originalPtr )
        {
            if (originalPtr != nint.Zero)
            {
                Volatile.Write(ref cachedNextDelegate, DelegateCache<TDelegate>.Get(originalPtr));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TDelegate ResolveOriginalSlow( HookChain chain )
        {
            var origAddr = chain.Hooked ? chain.OriginalFunctionAddress : nint.Zero;
            if (origAddr != nint.Zero)
            {
                return DelegateCache<TDelegate>.Get(origAddr);
            }

            // Re-entrant hook removal detached the detour before next() ran: invoke the unhooked target directly.
            return DelegateCache<TDelegate>.Get(chain.FunctionAddress);
        }

        public override void Build( HookNode? nextNode, HookChain chain )
        {
            ClearCache();

            Func<TDelegate> nextGetter;
            if (nextNode is not null)
            {
                if (nextNode.BuiltDelegate is TDelegate typedNext)
                {
                    Volatile.Write(ref cachedNextDelegate, typedNext);
                }
                else if (TryRebindManagedDelegate(nextNode.BuiltDelegate!, out var rebound))
                {
                    Volatile.Write(ref cachedNextDelegate, rebound);
                }
                else
                {
                    if (nextNode.BuiltPointer == nint.Zero)
                    {
                        nextNode.BuiltPointer = Marshal.GetFunctionPointerForDelegate(nextNode.BuiltDelegate!);
                    }
                    Volatile.Write(ref cachedNextDelegate, CreateCalliBridge(nextNode.BuiltDelegate!, nextNode.BuiltPointer));
                }

                var directTarget = Volatile.Read(ref cachedNextDelegate)!;
                nextGetter = () => directTarget;
            }
            else
            {
                nextGetter = () => Volatile.Read(ref cachedNextDelegate) ?? ResolveOriginalSlow(chain);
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

        private static bool IsBlittableValueType( Type type )
        {
            if (type.IsPointer || type.IsEnum || type == typeof(nint) || type == typeof(nuint))
            {
                return true;
            }

            if (type.IsPrimitive)
            {
                return type != typeof(bool) && type != typeof(char);
            }

            if (!type.IsValueType || type.IsGenericTypeDefinition || type.IsAutoLayout)
            {
                return false;
            }

            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (!IsBlittableValueType(field.FieldType))
                {
                    return false;
                }
            }

            return true;
        }

        private static Type GetUnmanagedBoolType( ParameterInfo parameter )
        {
            return parameter.GetCustomAttribute<MarshalAsAttribute>()?.Value switch {
                UnmanagedType.I1 or UnmanagedType.U1 => typeof(byte),
                UnmanagedType.VariantBool => typeof(short),
                _ => typeof(int),
            };
        }

        private static TDelegate CreateCalliBridge( Delegate targetDelegate, nint targetPtr )
        {
            var invoke = typeof(TDelegate).GetMethod("Invoke")!;
            var parms = invoke.GetParameters();
            var managedParamTypes = new Type[parms.Length];
            var calliParamTypes = new Type[parms.Length];

            for (var i = 0; i < parms.Length; i++)
            {
                var paramType = parms[i].ParameterType;
                managedParamTypes[i] = paramType;

                if (paramType == typeof(bool))
                {
                    calliParamTypes[i] = GetUnmanagedBoolType(parms[i]);
                }
                else if (paramType.IsByRef)
                {
                    var elemType = paramType.GetElementType()!;
                    if (!IsBlittableValueType(elemType))
                    {
                        throw new NotSupportedException(
                            $"Cannot bridge incompatible hook delegate '{typeof(TDelegate).Name}' across non-blittable byref parameter '{parms[i].Name}' ({elemType.Name}).");
                    }
                    calliParamTypes[i] = typeof(nint);
                }
                else if (IsBlittableValueType(paramType))
                {
                    calliParamTypes[i] = paramType;
                }
                else
                {
                    throw new NotSupportedException(
                        $"Cannot bridge incompatible hook delegate '{typeof(TDelegate).Name}' across non-blittable parameter '{parms[i].Name}' ({paramType.Name}).");
                }
            }

            var managedReturnType = invoke.ReturnType;
            Type calliReturnType;
            if (managedReturnType == typeof(void))
            {
                calliReturnType = typeof(void);
            }
            else if (managedReturnType == typeof(bool))
            {
                calliReturnType = GetUnmanagedBoolType(invoke.ReturnParameter);
            }
            else if (IsBlittableValueType(managedReturnType))
            {
                calliReturnType = managedReturnType;
            }
            else
            {
                throw new NotSupportedException(
                    $"Cannot bridge incompatible hook delegate '{typeof(TDelegate).Name}' across non-blittable return type '{managedReturnType.Name}'.");
            }

            var attr = typeof(TDelegate).GetCustomAttribute<UnmanagedFunctionPointerAttribute>();
            var callConv = attr?.CallingConvention ?? CallingConvention.Winapi;

            // Bind targetDelegate as hidden arg 0 so the bridge delegate roots the underlying UMEntryThunk.
            var dmParamTypes = new Type[managedParamTypes.Length + 1];
            dmParamTypes[0] = typeof(object);
            managedParamTypes.CopyTo(dmParamTypes, 1);

            var dm = new DynamicMethod(
                "SwHookCalliBridge",
                managedReturnType,
                dmParamTypes,
                typeof(HookManager).Module,
                skipVisibility: true);

            var il = dm.GetILGenerator();
            for (var i = 0; i < managedParamTypes.Length; i++)
            {
                var paramType = managedParamTypes[i];
                var argIndex = i + 1;
                if (paramType == typeof(bool))
                {
                    il.Emit(OpCodes.Ldarg, argIndex);
                    il.Emit(OpCodes.Ldc_I4_0);
                    il.Emit(OpCodes.Cgt_Un);
                    if (calliParamTypes[i] == typeof(short))
                    {
                        il.Emit(OpCodes.Neg);
                    }
                }
                else if (paramType.IsByRef)
                {
                    var pinnedLocal = il.DeclareLocal(paramType, pinned: true);
                    il.Emit(OpCodes.Ldarg, argIndex);
                    il.Emit(OpCodes.Stloc, pinnedLocal);
                    il.Emit(OpCodes.Ldloc, pinnedLocal);
                    il.Emit(OpCodes.Conv_I);
                }
                else
                {
                    il.Emit(OpCodes.Ldarg, argIndex);
                }
            }

            il.Emit(OpCodes.Ldc_I8, (long)targetPtr);
            il.Emit(OpCodes.Conv_I);
            il.EmitCalli(OpCodes.Calli, callConv, calliReturnType, calliParamTypes);

            if (managedReturnType == typeof(bool))
            {
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Cgt_Un);
            }

            il.Emit(OpCodes.Ret);

            return dm.CreateDelegate<TDelegate>(targetDelegate);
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
        private bool hooked;
        private nint originalFunctionAddress;

        public bool Hooked
        {
            get => Volatile.Read(ref hooked);
            set => Volatile.Write(ref hooked, value);
        }

        public required nint FunctionAddress { get; set; }
        public nint HookHandle { get; set; }

        public nint OriginalFunctionAddress
        {
            get => Volatile.Read(ref originalFunctionAddress);
            set => Volatile.Write(ref originalFunctionAddress, value);
        }

        public Delegate? EntryDelegate { get; set; }
        public List<Delegate>? ActiveDelegates { get; set; }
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
        if (!chains.TryGetValue(functionAddress, out var chain))
            return nint.Zero;

        if (!chain.Hooked)
            return functionAddress;

        var orig = chain.OriginalFunctionAddress;
        return orig != nint.Zero ? orig : functionAddress;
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
                List<HookNode>? removed = null;
                for (var i = chain.Nodes.Count - 1; i >= 0; i--)
                {
                    if (nodeIds.Contains(chain.Nodes[i].Id))
                    {
                        (removed ??= []).Add(chain.Nodes[i]);
                        chain.Nodes.RemoveAt(i);
                    }
                }

                if (removed is null)
                    continue;

                RebuildChain(chain, removed);
            }
        }
    }

    private static void RebuildChain( HookChain chain, List<HookNode>? removedNodes = null )
    {
        var oldRoots = chain.ActiveDelegates;
        var oldEntry = chain.EntryDelegate;

        chain.Hooked = false;
        chain.OriginalFunctionAddress = 0;

        if (chain.HookHandle != 0)
        {
            NativeHooks.DeallocateHook(chain.HookHandle);
            chain.HookHandle = 0;
        }

        // Keep prior entry and chained delegates rooted until SafetyHook has detached the live detour.
        GC.KeepAlive(oldRoots);
        GC.KeepAlive(oldEntry);

        chain.ActiveDelegates = null;
        chain.EntryDelegate = null;

        for (var i = 0; i < chain.Nodes.Count; i++)
        {
            chain.Nodes[i].Reset();
        }
        if (removedNodes is not null)
        {
            for (var i = 0; i < removedNodes.Count; i++)
            {
                removedNodes[i].Reset();
            }
        }

        var count = chain.Nodes.Count;
        if (count == 0)
        {
            return;
        }

        try
        {
            // Build from tail (calls C++ original) back to head (entered from single native SafetyHook detour).
            var newRoots = new List<Delegate>(count);
            for (var i = count - 1; i >= 0; i--)
            {
                var nextNode = (i + 1 < count) ? chain.Nodes[i + 1] : null;
                chain.Nodes[i].Build(nextNode, chain);
                newRoots.Add(chain.Nodes[i].BuiltDelegate!);
            }

            var head = chain.Nodes[0];
            chain.ActiveDelegates = newRoots;
            chain.EntryDelegate = head.BuiltDelegate;
            head.BuiltPointer = Marshal.GetFunctionPointerForDelegate(head.BuiltDelegate!);

            chain.HookHandle = NativeHooks.AllocateHook();
            NativeHooks.SetHook(chain.HookHandle, chain.FunctionAddress, head.BuiltPointer);
            var origAddr = NativeHooks.GetHookOriginal(chain.HookHandle);
            if (origAddr == nint.Zero)
            {
                throw new InvalidOperationException($"Failed to obtain original trampoline address for hook at 0x{chain.FunctionAddress:X}.");
            }

            chain.OriginalFunctionAddress = origAddr;
            chain.Nodes[count - 1].WarmOriginal(origAddr);
            NativeHooks.EnableHook(chain.HookHandle);
            chain.Hooked = true;
        }
        catch
        {
            var failedRoots = chain.ActiveDelegates;
            var failedEntry = chain.EntryDelegate;

            chain.Hooked = false;
            chain.OriginalFunctionAddress = 0;
            if (chain.HookHandle != 0)
            {
                NativeHooks.DeallocateHook(chain.HookHandle);
                chain.HookHandle = 0;
            }

            GC.KeepAlive(failedRoots);
            GC.KeepAlive(failedEntry);

            chain.ActiveDelegates = null;
            chain.EntryDelegate = null;
            for (var i = 0; i < chain.Nodes.Count; i++)
            {
                chain.Nodes[i].Reset();
            }
            throw;
        }
    }
}
