using S2BinLib;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Shared.Memory;

namespace SwiftlyS2.Core.Memory;

internal sealed class S2BinLibService : IS2BinLib
{
    // One instance behind one lock: S2BinLib isn't thread-safe and the wrapper throws on concurrent calls.
    private static readonly Lock Gate = new();
    private static readonly NativeS2BinLib Native = Bind();

    private static NativeS2BinLib Bind()
    {
        var native = new NativeS2BinLib();
        native.Init(GlobalState.S2BinLibPtr);
        return native;
    }

    private static T Locked<T>( Func<T> call )
    {
        lock (Gate)
        {
            return call();
        }
    }

    private static T? Ok<T>( int ret, T value ) where T : struct => ret == 0 ? value : null;

    private static nint? Addr( int ret, nint value ) => ret == 0 ? value : null;

    private static ulong? Rva( int ret, nint value ) => ret == 0 ? (ulong)value : null;

    private static byte[]? Read( int size, Func<Memory<byte>, int> read )
    {
        var buffer = new byte[size];
        return read(buffer) == 0 ? buffer : null;
    }

    public nint? GetModuleBase( string binary ) => Locked(() => Addr(Native.GetModuleBaseAddress(binary, out var r), r));

    public bool SetModuleBase( string binary, nint pointerInsideModule ) => Locked(() => Native.SetModuleBaseFromPointer(binary, pointerInsideModule) == 0);

    public bool ClearModuleBase( string binary ) => Locked(() => Native.ClearModuleBaseAddress(binary) == 0);

    public bool SetCustomBinaryPath( string binary, string path, string os ) => Locked(() => Native.SetCustomBinaryPath(binary, path, os) == 0);

    public string? GetBinaryPath( string binary ) => Locked(() => Native.GetBinaryPath(binary, out var path) == 0 ? path : null);

    public bool IsBinaryLoaded( string binary ) => Locked(() => Native.IsBinaryLoaded(binary) == 1);

    public bool LoadBinary( string binary ) => Locked(() => Native.LoadBinary(binary) == 0);

    public bool UnloadBinary( string binary ) => Locked(() => Native.UnloadBinary(binary) == 0);

    public nint? PatternScan( string binary, string pattern ) => Locked(() => Addr(Native.PatternScan(binary, pattern, out var r), r));

    public ulong? PatternScanRva( string binary, string pattern ) => Locked(() => Rva(Native.PatternScanRva(binary, pattern, out var r), r));

    public IReadOnlyList<nint> PatternScanAll( string binary, string pattern )
    {
        lock (Gate)
        {
            var results = new List<nint>();
            Native.PatternScanAll(binary, pattern, ( _, address ) =>
            {
                results.Add(address);
                return false;
            });
            return results;
        }
    }

    public IReadOnlyList<ulong> PatternScanAllRva( string binary, string pattern )
    {
        lock (Gate)
        {
            var results = new List<ulong>();
            Native.PatternScanAllRva(binary, pattern, ( _, rva ) =>
            {
                results.Add((ulong)rva);
                return false;
            });
            return results;
        }
    }

    public nint? FindVTable( string binary, string vtableName )
    {
        lock (Gate)
        {
            var classes = vtableName.Split("::");
            return classes.Length switch {
                1 => Addr(Native.FindVtable(binary, vtableName, out var r), r),
                2 => Addr(Native.FindVtableNested2(binary, classes[0], classes[1], out var r), r),
                _ => throw new ArgumentException("Vtable has too many nested classes, which is not supported for now.", nameof(vtableName))
            };
        }
    }

    public ulong? FindVTableRva( string binary, string vtableName )
    {
        lock (Gate)
        {
            var classes = vtableName.Split("::");
            return classes.Length switch {
                1 => Rva(Native.FindVtableRva(binary, vtableName, out var r), r),
                2 => Rva(Native.FindVtableNested2Rva(binary, classes[0], classes[1], out var r), r),
                _ => throw new ArgumentException("Vtable has too many nested classes, which is not supported for now.", nameof(vtableName))
            };
        }
    }

    public nint? FindVTableMangled( string binary, string mangledName ) => Locked(() => Addr(Native.FindVtableMangled(binary, mangledName, out var r), r));

    public ulong? FindVTableMangledRva( string binary, string mangledName ) => Locked(() => Rva(Native.FindVtableMangledRva(binary, mangledName, out var r), r));

    public int? GetVTableFuncCount( string binary, string vtableName ) => Locked(() => Ok(Native.GetVtableVfuncCount(binary, vtableName, out var count), count));

    public int? GetVTableFuncCount( string binary, ulong vtableRva ) => Locked(() => Ok(Native.GetVtableVfuncCountByRva(binary, vtableRva, out var count), count));

    public nint? FindVFunc( string binary, string vtableName, int index ) => Locked(() => Addr(Native.FindVfuncByVtbname(binary, vtableName, index, out var r), r));

    public ulong? FindVFuncRva( string binary, string vtableName, int index ) => Locked(() => Rva(Native.FindVfuncByVtbnameRva(binary, vtableName, index, out var r), r));

    public nint? FindVFunc( nint vtable, int index ) => Locked(() => Addr(Native.FindVfuncByVtbptr(vtable, index, out var r), r));

    public ulong? FindVFuncRva( nint vtable, int index ) => Locked(() => Rva(Native.FindVfuncByVtbptrRva(vtable, index, out var r), r));

    public S2VFunc? FindVFuncContaining( string binary, ulong rva ) =>
        Locked(() => Ok(Native.FindVfuncStart(binary, rva, out var name, out var index, out var address), new S2VFunc(name, index, address)));

    public S2VFuncRva? FindVFuncContainingRva( string binary, ulong rva ) =>
        Locked(() => Ok(Native.FindVfuncStartRva(binary, rva, out var name, out var index, out var funcRva), new S2VFuncRva(name, index, funcRva)));

    public S2VFunc? FindVFuncWithString( string binary, string value ) =>
        Locked(() => Ok(Native.FindVfuncWithString(binary, value, out var name, out var index, out var address), new S2VFunc(name, index, address)));

    public S2VFuncRva? FindVFuncWithStringRva( string binary, string value ) =>
        Locked(() => Ok(Native.FindVfuncWithStringRva(binary, value, out var name, out var index, out var funcRva), new S2VFuncRva(name, index, funcRva)));

    public int? FindNetworkVarStateChangedIndex( ulong vtableAddress ) => Locked(() => Ok(Native.FindNetworkvarVtableStatechanged(vtableAddress, out var r), (int)r));

    public int? FindNetworkVarStateChangedIndexRva( ulong vtableRva ) => Locked(() => Ok(Native.FindNetworkvarVtableStatechangedRva(vtableRva, out var r), (int)r));

    public bool DumpVTables( string binary ) => Locked(() => Native.DumpVtables(binary) == 0);

    public string? GetObjectPtrVtableName( nint objectPtr ) =>
        Locked(() => Native.GetObjectPtrVtableName(objectPtr, out var name) == 0 && name != string.Empty ? name : null);

    public bool ObjectPtrHasVtable( nint objectPtr ) => Locked(() => Native.ObjectPtrHasVtable(objectPtr) == 1);

    public bool ObjectPtrHasBaseClass( nint objectPtr, string baseClassName ) => Locked(() => Native.ObjectPtrHasBaseClass(objectPtr, baseClassName) == 1);

    public nint? FindSymbol( string binary, string symbolName ) => Locked(() => Addr(Native.FindSymbol(binary, symbolName, out var r), r));

    public ulong? FindSymbolRva( string binary, string symbolName ) => Locked(() => Rva(Native.FindSymbolRva(binary, symbolName, out var r), r));

    public nint? FindExport( string binary, string exportName ) => Locked(() => Addr(Native.FindExport(binary, exportName, out var r), r));

    public ulong? FindExportRva( string binary, string exportName ) => Locked(() => Rva(Native.FindExportRva(binary, exportName, out var r), r));

    public nint? FindString( string binary, string value ) => Locked(() => Addr(Native.FindString(binary, value, out var r), r));

    public ulong? FindStringRva( string binary, string value ) => Locked(() => Rva(Native.FindStringRva(binary, value, out var r), r));

    public byte[]? ReadByFileOffset( string binary, ulong fileOffset, int size ) =>
        Locked(() => Read(size, buffer => Native.ReadByFileOffset(binary, fileOffset, buffer.Span)));

    public byte[]? ReadByRva( string binary, ulong rva, int size ) =>
        Locked(() => Read(size, buffer => Native.ReadByRva(binary, rva, buffer.Span)));

    public byte[]? ReadByAddress( string binary, ulong address, int size ) =>
        Locked(() => Read(size, buffer => Native.ReadByMemAddress(binary, address, buffer.Span)));

    public bool DumpXrefs( string binary ) => Locked(() => Native.DumpXrefs(binary) == 0);

    public IReadOnlyList<nint> GetXrefs( string binary, ulong targetRva )
    {
        lock (Gate)
        {
            var count = Native.GetXrefsCount(binary, (nint)targetRva);
            if (count <= 0)
            {
                return [];
            }

            var buffer = new nint[count];
            var ret = Native.GetXrefsCached(binary, (nint)targetRva, buffer);
            return ret < 0 ? [] : buffer;
        }
    }

    public nint? FollowXref( nint address ) => Locked(() => Addr(Native.FollowXrefMemToMem(address, out var r), r));

    public nint? FollowXrefRvaToAddress( string binary, ulong rva ) => Locked(() => Addr(Native.FollowXrefRvaToMem(binary, rva, out var r), r));

    public ulong? FollowXrefRva( string binary, ulong rva ) => Locked(() => Ok(Native.FollowXrefRvaToRva(binary, rva, out var r), r));

    public nint? FindFuncStart( string binary, ulong rva ) => Locked(() => Addr(Native.FindFuncStart(binary, rva, out var r), r));

    public ulong? FindFuncStartRva( string binary, ulong rva ) => Locked(() => Ok(Native.FindFuncStartRva(binary, rva, out var r), r));

    public nint? FindXrefFuncStart( string binary, ulong rva ) => Locked(() => Addr(Native.FindXrefFuncStart(binary, rva, out var r), r));

    public ulong? FindXrefFuncStartRva( string binary, ulong rva ) => Locked(() => Ok(Native.FindXrefFuncStartRva(binary, rva, out var r), r));

    public nint? FindFuncWithString( string binary, string value ) => Locked(() => Addr(Native.FindFuncWithString(binary, value, out var r), r));

    public ulong? FindFuncWithStringRva( string binary, string value ) => Locked(() => Ok(Native.FindFuncWithStringRva(binary, value, out var r), r));

    public nint? FindXrefFuncWithString( string binary, string value ) => Locked(() => Addr(Native.FindXrefFuncWithString(binary, value, out var r), r));

    public ulong? FindXrefFuncWithStringRva( string binary, string value ) => Locked(() => Ok(Native.FindXrefFuncWithStringRva(binary, value, out var r), r));

    public nint? FindCallWithXrefArg( string binary, nint funcStart, nint target ) => Locked(() => Addr(Native.FindCallWithXrefArg(binary, funcStart, target, out var r), r));

    public ulong? FindCallWithXrefArgRva( string binary, ulong funcStartRva, ulong targetRva ) => Locked(() => Ok(Native.FindCallWithXrefArgRva(binary, funcStartRva, targetRva, out var r), r));

    public nint? FindCallWithStringArg( string binary, nint funcStart, string value ) => Locked(() => Addr(Native.FindCallWithStringArg(binary, funcStart, value, out var r), r));

    public ulong? FindCallWithStringArgRva( string binary, ulong funcStartRva, string value ) => Locked(() => Ok(Native.FindCallWithStringArgRva(binary, funcStartRva, value, out var r), r));

    /// <returns>0 on success, -5 when the searches match several functions, another negative value on failure.</returns>
    internal static unsafe int FindFuncBySearch( string binary, S2FuncSearch* searches, nuint count, out nint address )
    {
        lock (Gate)
        {
            return Native.FindFuncBySearch(binary, searches, count, out address);
        }
    }

    public string? MakeSignature( string binary, ulong funcRva ) => Locked(() => Native.MakeSigRva(binary, funcRva, out var signature) == 0 ? signature : null);

    public nint? InstallTrampoline( nint address ) => Locked(() => Addr(Native.InstallTrampoline(address, out var r), r));
}
