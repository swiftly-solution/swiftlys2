using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace SwiftlyS2.Core.Natives;

internal ref struct ScopedCString
{
    private const int InlineCapacity = 128;
    private const int MaxGuaranteedInlineChars = (InlineCapacity - 1) / 3;

    [InlineArray(InlineCapacity)]
    private struct InlineBuffer128
    {
        private byte _element0;
    }

    private static readonly ArrayPool<byte> Pool = ArrayPool<byte>.Shared;

    private byte[]? _buffer;
    private int _length;
    private InlineBuffer128 _inline;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ScopedCString( string value )
    {
        Unsafe.SkipInit(out _inline);

        var charLen = value.Length;
        if (charLen <= MaxGuaranteedInlineChars)
        {
            _buffer = null;
            Span<byte> dest = _inline;
            var written = Encoding.UTF8.GetBytes(value.AsSpan(), dest);
            dest[written] = 0;
            _length = written + 1;
            return;
        }

        if (charLen < InlineCapacity)
        {
            Span<byte> dest = _inline;
            if (Encoding.UTF8.TryGetBytes(value.AsSpan(), dest.Slice(0, InlineCapacity - 1), out var written))
            {
                _buffer = null;
                dest[written] = 0;
                _length = written + 1;
                return;
            }
        }

        AllocatePooled(value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void AllocatePooled( string value )
    {
        _buffer = null;
        _length = 0;

        var byteCount = Encoding.UTF8.GetByteCount(value);
        var buffer = Pool.Rent(byteCount + 1);

        try
        {
            var bytesWritten = Encoding.UTF8.GetBytes(value.AsSpan(), buffer.AsSpan(0, byteCount));
            buffer[bytesWritten] = 0;

            _buffer = buffer;
            _length = bytesWritten + 1;
        }
        catch
        {
            Pool.Return(buffer);
            throw;
        }
    }

    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref byte GetPinnableReference()
    {
        return ref (_buffer is not null
            ? ref MemoryMarshal.GetArrayDataReference(_buffer)
            : ref _inline[0]);
    }

    [UnscopedRef]
    public Span<byte> Span => _buffer is not null
        ? _buffer.AsSpan(0, _length)
        : MemoryMarshal.CreateSpan(ref _inline[0], _length);

    public readonly int Length => _length;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        var buffer = _buffer;
        if (buffer is not null)
        {
            _buffer = null;
            _length = 0;
            Pool.Return(buffer);
        }
    }
}
