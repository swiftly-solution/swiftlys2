using SwiftlyS2.Shared.Schemas;

namespace SwiftlyS2.Core.Schemas;

internal class SchemaStringFixedArray( nint handle, ulong hash, int elementCount, int elementSize, int elementAlignment ) : SchemaFixedArray<nint>(handle, hash, elementCount, elementSize, elementAlignment), ISchemaStringFixedArray
{
    public new string this[int index] {
        get {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, ElementCount);
            return Schema.GetString(base[index]);
        }
        set {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, ElementCount);
            Schema.SetString(_Handle, (nint)index * ElementSize, value);
        }
    }
}

