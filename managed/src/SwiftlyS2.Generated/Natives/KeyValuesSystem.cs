#pragma warning disable CS0649
#pragma warning disable CS0169

using System.Buffers;
using System.Text;
using System.Threading;
using SwiftlyS2.Shared.Natives;

namespace SwiftlyS2.Core.Natives;

internal static class NativeKeyValuesSystem
{

    private unsafe static delegate* unmanaged<byte*, uint> _GetSymbolForString;

    public unsafe static uint GetSymbolForString(string str)
    {
        using var strStr = new ScopedCString(str);
        fixed (byte* strBufferPtr = strStr)
        {
            var ret = _GetSymbolForString(strBufferPtr);
            return ret;
        }
    }

    private unsafe static delegate* unmanaged<int*, uint, byte*> _GetStringForSymbol;

    public unsafe static string GetStringForSymbol(uint symbol)
    {
        var length = 0;
        var returnedPtr = _GetStringForSymbol(&length, symbol);
        var outString = StringAlloc.CreateCSharpString((nint)returnedPtr, length);
        NativeAllocator.Free((nint)returnedPtr);
        return outString;
    }

    private unsafe static delegate* unmanaged<nint, byte*, uint> _GetSymbol;

    public unsafe static uint GetSymbol(nint system, string name)
    {
        using var nameStr = new ScopedCString(name);
        fixed (byte* nameBufferPtr = nameStr)
        {
            var ret = _GetSymbol(system, nameBufferPtr);
            return ret;
        }
    }

    private unsafe static delegate* unmanaged<nint, uint, nint> _GetSymbolName;

    public unsafe static nint GetSymbolName(nint system, uint symbol)
    {
        var ret = _GetSymbolName(system, symbol);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, void> _Clear;

    public unsafe static void Clear(nint key)
    {
        _Clear(key);
    }

    private unsafe static delegate* unmanaged<nint, uint, nint> _CreateKey;

    public unsafe static nint CreateKey(nint system, uint symbol)
    {
        var ret = _CreateKey(system, symbol);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, byte*, void> _SetString;

    public unsafe static void SetString(nint key, string value)
    {
        using var valueStr = new ScopedCString(value);
        fixed (byte* valueBufferPtr = valueStr)
        {
            _SetString(key, valueBufferPtr);
        }
    }
}
