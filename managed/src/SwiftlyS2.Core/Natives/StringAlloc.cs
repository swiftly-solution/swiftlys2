using System.Runtime.InteropServices;

namespace SwiftlyS2.Core.Natives;

internal static class StringAlloc
{
    public static string CreateCSharpString( nint cstrPtr, int length )
    {
        return cstrPtr == 0 || length == 0 ? "" : Marshal.PtrToStringUTF8(cstrPtr, length);
    }

    public static string CreateCSharpString( nint cstrPtr )
    {
        return cstrPtr == 0 ? "" : Marshal.PtrToStringUTF8(cstrPtr) ?? "(null)";
    }
}
