using SwiftlyS2.Shared.Schemas;

namespace SwiftlyS2.Core.Schemas;

internal class SchemaUtlStringFixedArray( nint handle, ulong hash, int elementCount, int elementSize, int elementAlignment ) : SchemaFixedArray<nint>(handle, hash, elementCount, elementSize, elementAlignment), ISchemaUtlStringFixedArray
{
    public new string this[int index] {
        get {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, ElementCount);
            return Schema.GetCUtlString(base[index]);
        }
        set {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, ElementCount);
            Schema.SetCUtlString(_Handle, (nint)index * ElementSize, value);
        }
    }
}