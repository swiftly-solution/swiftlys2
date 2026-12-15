using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using SwiftlyS2.Core.Extensions;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.SchemaDefinitions;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.Schemas;

namespace SwiftlyS2.Core.EntitySystem;

internal static class EntityManager
{
    internal const uint EntityCapacity = 1 << 15;
    private const int AddrTableCapacity = 1 << 16;
    private const int AddrTableMask = AddrTableCapacity - 1;

    internal sealed class DesignerBucket( string designerName, Type concreteType, Func<nint, CEntityInstanceImpl> factory )
    {
        public readonly string DesignerName = designerName;
        public readonly Type ConcreteType = concreteType;
        public readonly Func<nint, CEntityInstanceImpl> Factory = factory;
        public CEntityInstanceImpl[] Items = new CEntityInstanceImpl[8];
        public int Count;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add( CEntityInstanceImpl entity )
        {
            if (Count == Items.Length)
            {
                Array.Resize(ref Items, Items.Length << 1);
            }
            entity._designerBucket = this;
            entity._bucketPosition = Count;
            Items[Count++] = entity;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Remove( CEntityInstanceImpl entity )
        {
            int pos = entity._bucketPosition;
            if (pos < 0) return;

            int last = --Count;
            if (pos != last)
            {
                var moved = Items[last];
                Items[pos] = moved;
                moved._bucketPosition = pos;
            }
            Items[last] = null!;
            entity._bucketPosition = -1;
            entity._designerBucket = null;
        }
    }

    private static class ClassBucketCache<T> where T : class
    {
        public static DesignerBucket[] MatchingBuckets = [];
        public static int ScannedCount;
    }

    private static readonly CEntityInstanceImpl?[] _bySlot = new CEntityInstanceImpl?[EntityCapacity];
    private static readonly CEntityInstance[] _dense = new CEntityInstance[EntityCapacity];
    private static int _count;

    private static readonly nint[] _addrKeys = new nint[AddrTableCapacity];
    private static readonly ushort[] _addrSlots = new ushort[AddrTableCapacity];
    private static ulong _addrSeq;

    private static readonly Dictionary<nint, DesignerBucket> _bucketBySymbol = new(256);
    private static readonly Dictionary<string, DesignerBucket> _bucketByName = new(256, StringComparer.Ordinal);
    private static readonly List<DesignerBucket> _allBuckets = new(256);
    private static readonly Dictionary<nint, string> _extraSymbols = new(64);

    private static readonly Lock _lock = new();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int HashAddress( nint address )
    {
        ulong x = (ulong)address;
        x ^= x >> 33;
        x *= 0xFF51AFD7ED558CCDUL;
        x ^= x >> 33;
        return (int)(x & AddrTableMask);
    }

    private static Func<nint, CEntityInstanceImpl> CompileFactory( Type concreteType )
    {
        var ctor = concreteType.GetConstructor([typeof(nint)]);
        if (ctor == null)
        {
            return static handle => new CEntityInstanceImpl(handle);
        }

        var param = Expression.Parameter(typeof(nint), "handle");
        var body = Expression.New(ctor, param);
        return Expression.Lambda<Func<nint, CEntityInstanceImpl>>(body, param).Compile();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsSlotOccupiedBy( uint slot, CEntityInstance instance )
    {
        return ReferenceEquals(Volatile.Read(ref _bySlot[slot]), instance);
    }

    internal static void ClearSymbolCaches()
    {
        lock (_lock)
        {
            _bucketBySymbol.Clear();
            _extraSymbols.Clear();
        }
    }

    internal static string ResolveDesignerNameSymbol( nint symPtr )
    {
        if (symPtr == 0) return string.Empty;

        lock (_lock)
        {
            if (_bucketBySymbol.TryGetValue(symPtr, out var bucket))
            {
                return bucket.DesignerName;
            }
            if (_extraSymbols.TryGetValue(symPtr, out var cached))
            {
                return cached;
            }
            var decoded = StringAlloc.CreateCSharpString(symPtr);
            _extraSymbols[symPtr] = decoded;
            return decoded;
        }
    }

    public static CEntityInstance OnEntityCreated( nint entityPtr )
    {
        if (entityPtr == 0) return new CEntityInstanceImpl(0);

        var identPtr = CEntityInstanceImpl.ReadIdentityPtr(entityPtr);
        if (identPtr == 0)
        {
            return GetEntityByAddress(entityPtr) ?? new CEntityInstanceImpl(entityPtr);
        }

        uint rawHandle = identPtr.Read<uint>(0x10);
        uint slot = rawHandle & 0x7FFFu;
        if (slot >= EntityCapacity)
        {
            return new CEntityInstanceImpl(entityPtr);
        }

        var existingAtSlot = Volatile.Read(ref _bySlot[slot]);
        if (existingAtSlot != null && existingAtSlot.Address == entityPtr)
        {
            return existingAtSlot;
        }

        var symPtr = CEntityInstanceImpl.ReadDesignerSymbolPtr(identPtr);

        lock (_lock)
        {
            var existingByAddr = LookupByAddressLocked(entityPtr);
            if (existingByAddr != null)
            {
                if (existingByAddr._registeredSlot == slot)
                {
                    return existingByAddr;
                }
                RemoveEntityLocked(existingByAddr);
            }

            if (_bySlot[slot] is { } prevAtSlot)
            {
                RemoveEntityLocked(prevAtSlot);
            }

            CEntityInstanceImpl entity;
            if (symPtr == 0 || !_bucketBySymbol.TryGetValue(symPtr, out var bucket))
            {
                var designerName = symPtr != 0 ? StringAlloc.CreateCSharpString(symPtr) : string.Empty;
                if (!_bucketByName.TryGetValue(designerName, out bucket))
                {
                    entity = (CEntityInstanceImpl)ClassConvertor.ConvertEntityByDesignerName(entityPtr, designerName);
                    var concreteType = entity.GetType();
                    bucket = new DesignerBucket(designerName, concreteType, CompileFactory(concreteType));
                    _bucketByName[designerName] = bucket;
                    _allBuckets.Add(bucket);
                    if (symPtr != 0)
                    {
                        _bucketBySymbol[symPtr] = bucket;
                    }
                }
                else
                {
                    if (symPtr != 0)
                    {
                        _bucketBySymbol[symPtr] = bucket;
                    }
                    entity = bucket.Factory(entityPtr);
                }
            }
            else
            {
                entity = bucket.Factory(entityPtr);
            }

            entity._cachedDesignerSymbolPtr = symPtr;
            entity._cachedDesignerName = bucket.DesignerName;

            entity._densePosition = _count;
            _dense[_count++] = entity;
            bucket.Add(entity);

            ulong seq = _addrSeq;
            Volatile.Write(ref _addrSeq, seq + 1);
            AddrTableInsertOrAssignLocked(entityPtr, (ushort)slot);
            Volatile.Write(ref _addrSeq, seq + 2);

            Volatile.Write(ref entity._registeredSlot, slot);
            Volatile.Write(ref _bySlot[slot], entity);
            return entity;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static CEntityInstance? GetEntityByIndex( uint index )
    {
        return index < EntityCapacity ? Volatile.Read(ref _bySlot[index]) : null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static CEntityInstance? GetEntityByAddress( nint address )
    {
        if (address == 0) return null;

        ulong v1 = Volatile.Read(ref _addrSeq);
        if ((v1 & 1UL) == 0)
        {
            int idx = HashAddress(address);
            for (int step = 0; step < AddrTableCapacity; step++)
            {
                var k = Volatile.Read(ref _addrKeys[idx]);
                if (k == address)
                {
                    uint slot = Volatile.Read(ref _addrSlots[idx]);
                    if (Volatile.Read(ref _addrSeq) == v1)
                    {
                        var ent = Volatile.Read(ref _bySlot[slot]);
                        return ent != null && ent.Address == address ? ent : null;
                    }
                    break;
                }
                if (k == 0)
                {
                    if (Volatile.Read(ref _addrSeq) == v1)
                    {
                        return null;
                    }
                    break;
                }
                idx = (idx + 1) & AddrTableMask;
            }
        }

        lock (_lock)
        {
            return LookupByAddressLocked(address);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsAddressValid( nint address )
    {
        return GetEntityByAddress(address) != null;
    }

    public static void OnEntityDeleted( nint entityPtr )
    {
        if (entityPtr == 0) return;

        lock (_lock)
        {
            var target = LookupByAddressLocked(entityPtr);
            if (target != null)
            {
                RemoveEntityLocked(target);
            }
        }
    }

    public static IEnumerable<CEntityInstance> GetAllEntities()
    {
        lock (_lock)
        {
            var result = new List<CEntityInstance>(_count);
            CollectionsMarshal.SetCount(result, _count);
            _dense.AsSpan(0, _count).CopyTo(CollectionsMarshal.AsSpan(result));
            return result;
        }
    }

    internal static T? GetFirstByDesignerName<T>( string designerName ) where T : class, ISchemaClass<T>
    {
        lock (_lock)
        {
            if (!_bucketByName.TryGetValue(designerName, out var bucket) || bucket.Count == 0)
            {
                return null;
            }
            return bucket.Items[0] as T;
        }
    }

    internal static T[] GetAllEntitiesByDesignerName<T>( string designerName ) where T : class, ISchemaClass<T>
    {
        lock (_lock)
        {
            if (!_bucketByName.TryGetValue(designerName, out var bucket) || bucket.Count == 0)
            {
                return [];
            }

            int count = bucket.Count;
            var src = bucket.Items;
            var result = new T[count];
            if (src[0] is T)
            {
                ref var dstRef = ref Unsafe.As<T, CEntityInstanceImpl>(ref MemoryMarshal.GetArrayDataReference(result));
                src.AsSpan(0, count).CopyTo(MemoryMarshal.CreateSpan(ref dstRef, count));
            }
            return result;
        }
    }

    internal static T[] GetAllEntitiesByClass<T>() where T : class, ISchemaClass<T>
    {
        lock (_lock)
        {
            int allCount = _allBuckets.Count;
            if (ClassBucketCache<T>.ScannedCount < allCount)
            {
                UpdateClassBucketCacheLocked<T>(allCount);
            }

            var matching = ClassBucketCache<T>.MatchingBuckets;
            int total = 0;
            for (int i = 0; i < matching.Length; i++)
            {
                total += matching[i].Count;
            }

            if (total == 0)
            {
                return [];
            }

            var result = new T[total];
            ref var dstBase = ref Unsafe.As<T, CEntityInstanceImpl>(ref MemoryMarshal.GetArrayDataReference(result));
            int outIdx = 0;
            for (int b = 0; b < matching.Length; b++)
            {
                var bucket = matching[b];
                int c = bucket.Count;
                if (c == 0) continue;

                bucket.Items.AsSpan(0, c).CopyTo(MemoryMarshal.CreateSpan(ref Unsafe.Add(ref dstBase, outIdx), c));
                outIdx += c;
            }
            return result;
        }
    }

    private static void UpdateClassBucketCacheLocked<T>( int allCount ) where T : class
    {
        var current = ClassBucketCache<T>.MatchingBuckets;
        List<DesignerBucket>? added = null;

        for (int i = ClassBucketCache<T>.ScannedCount; i < allCount; i++)
        {
            var bucket = _allBuckets[i];
            if (typeof(T).IsAssignableFrom(bucket.ConcreteType))
            {
                added ??= [];
                added.Add(bucket);
            }
        }

        if (added is { Count: > 0 })
        {
            var next = new DesignerBucket[current.Length + added.Count];
            if (current.Length > 0)
            {
                Array.Copy(current, next, current.Length);
            }
            for (int i = 0; i < added.Count; i++)
            {
                next[current.Length + i] = added[i];
            }
            ClassBucketCache<T>.MatchingBuckets = next;
        }

        ClassBucketCache<T>.ScannedCount = allCount;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CEntityInstanceImpl? LookupByAddressLocked( nint address )
    {
        int idx = HashAddress(address);
        while (true)
        {
            var k = _addrKeys[idx];
            if (k == 0) return null;
            if (k == address)
            {
                return _bySlot[_addrSlots[idx]];
            }
            idx = (idx + 1) & AddrTableMask;
        }
    }

    private static void RemoveEntityLocked( CEntityInstanceImpl target )
    {
        uint slot = target._registeredSlot;
        if (slot < EntityCapacity && ReferenceEquals(_bySlot[slot], target))
        {
            Volatile.Write(ref _bySlot[slot], null);
        }
        Volatile.Write(ref target._registeredSlot, CEntityInstanceImpl.DeletedSlot);

        ulong seq = _addrSeq;
        Volatile.Write(ref _addrSeq, seq + 1);
        AddrTableRemoveLocked(target.Address);
        Volatile.Write(ref _addrSeq, seq + 2);

        int pos = target._densePosition;
        if (pos >= 0)
        {
            int last = --_count;
            if (pos != last)
            {
                var moved = (CEntityInstanceImpl)_dense[last];
                _dense[pos] = moved;
                moved._densePosition = pos;
            }
            _dense[last] = null!;
            target._densePosition = -1;
        }

        target._designerBucket?.Remove(target);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AddrTableInsertOrAssignLocked( nint address, ushort slot )
    {
        int idx = HashAddress(address);
        while (true)
        {
            var k = _addrKeys[idx];
            if (k == 0)
            {
                _addrSlots[idx] = slot;
                Volatile.Write(ref _addrKeys[idx], address);
                return;
            }
            if (k == address)
            {
                _addrSlots[idx] = slot;
                return;
            }
            idx = (idx + 1) & AddrTableMask;
        }
    }

    private static void AddrTableRemoveLocked( nint address )
    {
        int idx = HashAddress(address);
        while (true)
        {
            var k = _addrKeys[idx];
            if (k == 0) return;
            if (k == address) break;
            idx = (idx + 1) & AddrTableMask;
        }

        int hole = idx;
        int scan = (hole + 1) & AddrTableMask;
        while (true)
        {
            var scanKey = _addrKeys[scan];
            if (scanKey == 0) break;

            int ideal = HashAddress(scanKey);
            if (((scan - ideal) & AddrTableMask) >= ((scan - hole) & AddrTableMask))
            {
                _addrSlots[hole] = _addrSlots[scan];
                Volatile.Write(ref _addrKeys[hole], scanKey);
                hole = scan;
            }
            scan = (scan + 1) & AddrTableMask;
        }

        Volatile.Write(ref _addrKeys[hole], 0);
    }
}
