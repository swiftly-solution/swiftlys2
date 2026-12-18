using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Schemas;

namespace SwiftlyS2.Core.Misc;

internal sealed class LazySchema(ulong hash)
{
    private nint _offset = -1;

    public nint Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _offset != -1 ? _offset : Init();
    }

    // Kept out of line so the cached path stays small enough to inline.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private nint Init() => _offset = Schema.GetOffset(hash);
}
