using System.Runtime.InteropServices;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Schemas;

namespace SwiftlyS2.Core.Schemas;

internal class SchemaFixedString : SchemaFixedArray<byte>, ISchemaFixedString, IFormattable
{

    public SchemaFixedString( nint handle, int elementCount, int elementSize, int elementAlignment ) : base(handle, elementCount, elementSize, elementAlignment)
    {
    }

    public string Value {
        get {
            return StringAlloc.CreateCSharpString(_Handle);
        }
        set {
            using var bytes = new ScopedCString(value);
            if (bytes.Length > ElementCount)
            {
                throw new ArgumentException("Value is too long for the fixed string.");
            }

            unsafe
            {
                fixed (byte* p = bytes)
                {
                    NativeMemory.Copy(p, (byte*)_Handle, (nuint)bytes.Length);
                }
            }
        }
    }

    public static implicit operator string( SchemaFixedString str ) => str.Value;

    public string ToString( string? format, IFormatProvider? formatProvider )
    {
        return Value;
    }
}
