using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using S2BinLib;
using SwiftlyS2.Core.Memory;

namespace SwiftlyS2.Core.Services;

// Keep in sync with FuncSearchReader in signatures.cpp.
internal sealed unsafe class FuncSearchReader : IDisposable
{
    private readonly List<nint> _allocations = [];

    public int Find( string library, JsonElement value, out nint address )
    {
        var searches = Read(value, out var count);
        return S2BinLibService.FindFuncBySearch(library, searches, count, out address);
    }

    public void Dispose()
    {
        foreach (var allocation in _allocations)
        {
            NativeMemory.Free((void*)allocation);
        }
        _allocations.Clear();
    }

    private S2FuncSearch* Read( JsonElement value, out nuint count )
    {
        var searches = new List<S2FuncSearch>();
        foreach (var item in Items(value))
        {
            var search = new S2FuncSearch();
            search.Refs = ReadRefs(item, out search.RefCount, "argument", "call");

            if (item.TryGetProperty("argument", out var argument))
            {
                search.Arguments = ReadRefs(argument, out search.ArgumentCount, "base");
                if (search.ArgumentCount == 0) throw new FormatException("'argument' has nothing to search for");
                if (argument.TryGetProperty("base", out var callers)) search.Callers = Read(callers, out search.CallerCount);
            }

            if (item.TryGetProperty("call", out var call))
            {
                foreach (var property in call.EnumerateObject())
                {
                    if (property.Name == "base") search.CallBases = Read(property.Value, out search.CallBaseCount);
                    else if (property.Name == "after") search.After = ReadRefs(property.Value, out search.AfterCount);
                    else throw new FormatException($"unknown field 'call.{property.Name}'");
                }
                if (search.CallBaseCount == 0) throw new FormatException("'call' has no 'base'");
            }

            if (search.RefCount == 0 && search.ArgumentCount == 0 && search.CallBaseCount == 0) throw new FormatException("search has no conditions");
            searches.Add(search);
        }
        return Copy(CollectionsMarshal.AsSpan(searches), out count);
    }

    private S2FuncRef* ReadRefs( JsonElement value, out nuint count, params ReadOnlySpan<string> otherKeys )
    {
        if (value.ValueKind != JsonValueKind.Object) throw new FormatException("expected an object");

        var refs = new List<S2FuncRef>();
        foreach (var property in value.EnumerateObject())
        {
            if (otherKeys.Contains(property.Name)) continue;

            var kind = property.Name switch {
                "string" => 0,
                "convar" => 1,
                "concommand" => 2,
                "vtable" => 3,
                "vfunc" => 4,
                _ => throw new FormatException($"unknown field '{property.Name}'")
            };
            foreach (var item in Items(property.Value))
            {
                refs.Add(new S2FuncRef { Kind = kind, Value = Copy<byte>(Encoding.UTF8.GetBytes(item.GetString() + '\0'), out _) });
            }
        }
        return Copy(CollectionsMarshal.AsSpan(refs), out count);
    }

    private static IEnumerable<JsonElement> Items( JsonElement value ) => value.ValueKind == JsonValueKind.Array ? value.EnumerateArray() : [value];

    private T* Copy<T>( Span<T> items, out nuint count ) where T : unmanaged
    {
        count = (nuint)items.Length;
        var copy = (T*)NativeMemory.Alloc(count, (nuint)sizeof(T));
        _allocations.Add((nint)copy);
        items.CopyTo(new Span<T>(copy, items.Length));
        return copy;
    }
}
