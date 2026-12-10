using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using Spectre.Console;
using SwiftlyS2.Core.Memory;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Shared.Memory;

namespace SwiftlyS2.Core.Hooks;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void MidHookInternalDelegate( void* contextPtr );

internal class HookManager
{
    private sealed class HookGeneration
    {
        private static readonly ConcurrentDictionary<HookGeneration, byte> retiredGenerations = new();

        private int activeCalls;
        private int graceElapsed;
        private int reclaimed;

        public nint HookHandle;
        public Delegate? InnerDelegate;
        public Delegate? EntryDelegate;
        public nint OriginalFunctionAddress;
        public Delegate? OriginalDelegate;
        public List<Delegate>? ActiveDelegates;

        public void Enter()
        {
            _ = Interlocked.Increment(ref activeCalls);
        }

        public void Exit()
        {
            if (Interlocked.Decrement(ref activeCalls) == 0 && Volatile.Read(ref graceElapsed) != 0)
            {
                TryReclaim();
            }
        }

        public void Retire( HookChain chain )
        {
            var handle = Volatile.Read(ref HookHandle);
            if (handle != 0)
            {
                NativeHooks.DisableHook(handle);
            }

            chain.ActiveGeneration = null;
            retiredGenerations[this] = 0;
            SchedulerManager.NextWorldUpdate(MarkGraceElapsed, CancellationToken.None);
        }

        private void MarkGraceElapsed()
        {
            // Full fence prevents reordering with the activeCalls check below.
            _ = Interlocked.Exchange(ref graceElapsed, 1);
            if (Volatile.Read(ref activeCalls) == 0)
            {
                TryReclaim();
            }
        }

        private void TryReclaim()
        {
            if (Interlocked.Exchange(ref reclaimed, 1) != 0)
            {
                return;
            }

            var handle = Interlocked.Exchange(ref HookHandle, 0);
            if (handle != 0)
            {
                NativeHooks.DeallocateHook(handle);
            }

            InnerDelegate = null;
            EntryDelegate = null;
            ActiveDelegates = null;
            OriginalDelegate = null;
            _ = retiredGenerations.TryRemove(this, out _);
        }
    }

    private static readonly MethodInfo HookGenerationEnterMethod =
        typeof(HookGeneration).GetMethod(nameof(HookGeneration.Enter), BindingFlags.Instance | BindingFlags.Public)!;
    private static readonly MethodInfo HookGenerationExitMethod =
        typeof(HookGeneration).GetMethod(nameof(HookGeneration.Exit), BindingFlags.Instance | BindingFlags.Public)!;
    private static readonly FieldInfo HookGenerationInnerDelegateField =
        typeof(HookGeneration).GetField(nameof(HookGeneration.InnerDelegate), BindingFlags.Instance | BindingFlags.Public)!;

    private abstract class HookNode
    {
        public required Guid Id { get; init; }
        public Delegate? BuiltDelegate { get; set; }
        public nint BuiltPointer { get; set; }

        public abstract void Build( HookNode? nextNode, HookGeneration generation );
        public abstract Delegate WrapEntry( HookGeneration generation );

        public void Reset()
        {
            BuiltDelegate = null;
            BuiltPointer = nint.Zero;
        }
    }

    private sealed class HookNode<TDelegate> : HookNode where TDelegate : Delegate
    {
        public required Func<Func<TDelegate>, TDelegate> CallbackBuilder { get; init; }

        public override void Build( HookNode? nextNode, HookGeneration generation )
        {
            TDelegate directTarget;
            if (nextNode is null)
            {
                directTarget = DelegateCache<TDelegate>.Get(generation.OriginalFunctionAddress);
                generation.OriginalDelegate = directTarget;
            }
            else if (nextNode.BuiltDelegate is TDelegate typedNext)
            {
                directTarget = typedNext;
            }
            else if (TryRebindManagedDelegate(nextNode.BuiltDelegate!, out var rebound))
            {
                directTarget = rebound!;
            }
            else
            {
                if (nextNode.BuiltPointer == nint.Zero)
                {
                    nextNode.BuiltPointer = Marshal.GetFunctionPointerForDelegate(nextNode.BuiltDelegate!);
                }
                directTarget = CreateCalliBridge(nextNode.BuiltDelegate!, nextNode.BuiltPointer);
            }

            // The entry guard protects the entire chain, including an eagerly resolved next().
            BuiltDelegate = CallbackBuilder(() => directTarget)
                ?? throw new InvalidOperationException("The hook builder returned a null callback.");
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

        private sealed class OriginalCall( HookChain chain, TDelegate unhooked )
        {
            public TDelegate Acquire( out HookGeneration? lease )
            {
                lease = null;
                while (chain.ActiveGeneration is { } current)
                {
                    current.Enter();
                    // Retirement can race the first read. Only use a still-published trampoline.
                    if (chain.ActiveGeneration == current)
                    {
                        lease = current;
                        return current.OriginalDelegate as TDelegate
                            ?? DelegateCache<TDelegate>.Get(current.OriginalFunctionAddress);
                    }
                    current.Exit();
                }
                return unhooked;
            }
        }

        private static readonly Lazy<DynamicMethod> EntryGuard = new(() => CreateGuard(false));
        private static readonly Lazy<DynamicMethod> OriginalGuard = new(() => CreateGuard(true));

        public override Delegate WrapEntry( HookGeneration generation ) =>
            EntryGuard.Value.CreateDelegate<TDelegate>(generation);

        public static TDelegate WrapOriginal( HookChain chain, TDelegate unhooked ) =>
            OriginalGuard.Value.CreateDelegate<TDelegate>(new OriginalCall(chain, unhooked));

        private static DynamicMethod CreateGuard( bool original )
        {
            var invoke = typeof(TDelegate).GetMethod("Invoke")!;
            var parms = invoke.GetParameters();
            var dmParamTypes = new Type[parms.Length + 1];
            dmParamTypes[0] = original ? typeof(OriginalCall) : typeof(HookGeneration);
            for (var i = 0; i < parms.Length; i++)
            {
                dmParamTypes[i + 1] = parms[i].ParameterType;
            }

            var returnType = invoke.ReturnType;
            var dm = new DynamicMethod(
                original ? "SwHookOriginalGuard" : "SwHookActiveGuard",
                returnType,
                dmParamTypes,
                typeof(HookManager).Module,
                skipVisibility: true);

            var il = dm.GetILGenerator();
            var returnLocal = returnType != typeof(void) ? il.DeclareLocal(returnType) : null;

            var lease = original ? il.DeclareLocal(typeof(HookGeneration)) : null;
            if (lease is not null)
            {
                _ = il.BeginExceptionBlock();
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldloca, lease);
                il.Emit(OpCodes.Call, typeof(OriginalCall).GetMethod(nameof(OriginalCall.Acquire))!);
            }
            else
            {
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Call, HookGenerationEnterMethod);
                _ = il.BeginExceptionBlock();
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldfld, HookGenerationInnerDelegateField);
                il.Emit(OpCodes.Castclass, typeof(TDelegate));
            }
            for (var i = 0; i < parms.Length; i++)
            {
                il.Emit(OpCodes.Ldarg, i + 1);
            }
            il.Emit(OpCodes.Callvirt, invoke);
            if (returnLocal is not null)
            {
                il.Emit(OpCodes.Stloc, returnLocal);
            }

            il.BeginFinallyBlock();
            if (lease is not null)
            {
                var done = il.DefineLabel();
                il.Emit(OpCodes.Ldloc, lease);
                il.Emit(OpCodes.Brfalse, done);
                il.Emit(OpCodes.Ldloc, lease);
                il.Emit(OpCodes.Call, HookGenerationExitMethod);
                il.MarkLabel(done);
            }
            else
            {
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Call, HookGenerationExitMethod);
            }
            il.EndExceptionBlock();

            if (returnLocal is not null)
            {
                il.Emit(OpCodes.Ldloc, returnLocal);
            }
            il.Emit(OpCodes.Ret);

            return dm;
        }
    }

    private class MidHookNode
    {
        public required Guid Id { get; init; }
        public nint HookHandle { get; set; }
        public required MidHookDelegate BuiltDelegate { get; init; }
    }

    private sealed class HookChain
    {
        public required nint FunctionAddress { get; init; }
        public volatile HookGeneration? ActiveGeneration;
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

    // A cached CallOriginal delegate follows this same chain through removal and reinstallation.
    private HookChain GetChain( nint address ) =>
        chains.GetOrAdd(address, static key => new HookChain { FunctionAddress = key });

    public TDelegate CreateOriginalCaller<TDelegate>( nint address, TDelegate unhooked ) where TDelegate : Delegate =>
        HookNode<TDelegate>.WrapOriginal(GetChain(address), unhooked);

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

            var chain = GetChain(functionAddress);
            chain.Nodes.Add(node);
            try
            {
                RebuildChain(chain);
            }
            catch
            {
                _ = chain.Nodes.Remove(node);
                if (chain.Nodes.Count != 0)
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
        // Stop new entries before unpublishing the old trampoline and starting its grace period.
        chain.ActiveGeneration?.Retire(chain);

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

        var newRoots = new List<Delegate>(count);
        var newGeneration = new HookGeneration { ActiveDelegates = newRoots };
        try
        {
            // SetHook creates a disabled hook. Resolve the trampoline before calling any builder.
            var head = chain.Nodes[0];
            var guardedEntry = head.WrapEntry(newGeneration);
            newGeneration.EntryDelegate = guardedEntry;
            var entryPointer = Marshal.GetFunctionPointerForDelegate(guardedEntry);

            newGeneration.HookHandle = NativeHooks.AllocateHook();
            NativeHooks.SetHook(newGeneration.HookHandle, chain.FunctionAddress, entryPointer);
            var origAddr = NativeHooks.GetHookOriginal(newGeneration.HookHandle);
            if (origAddr == nint.Zero)
            {
                throw new InvalidOperationException($"Failed to obtain original trampoline address for hook at 0x{chain.FunctionAddress:X}.");
            }

            newGeneration.OriginalFunctionAddress = origAddr;
            for (var i = count - 1; i >= 0; i--)
            {
                var nextNode = i + 1 < count ? chain.Nodes[i + 1] : null;
                chain.Nodes[i].Build(nextNode, newGeneration);
                newRoots.Add(chain.Nodes[i].BuiltDelegate!);
            }

            newGeneration.InnerDelegate = head.BuiltDelegate;
            chain.ActiveGeneration = newGeneration;
            NativeHooks.EnableHook(newGeneration.HookHandle);
        }
        catch
        {
            if (chain.ActiveGeneration == newGeneration)
            {
                // CallOriginal may already have acquired this generation.
                newGeneration.Retire(chain);
            }
            else if (newGeneration.HookHandle != 0)
            {
                NativeHooks.DeallocateHook(newGeneration.HookHandle);
            }

            for (var i = 0; i < chain.Nodes.Count; i++)
            {
                chain.Nodes[i].Reset();
            }
            throw;
        }
    }
}
