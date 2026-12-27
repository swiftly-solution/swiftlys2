using System.Runtime.CompilerServices;
using System.Text;

namespace SwiftlyS2.Shared.Misc;

public static class MurmurHash2
{
    /// <summary>
    /// Compute MurmurHash2 (32-bit) of a byte array with an optional seed.
    /// </summary>
    public static uint Hash(byte[] data, uint seed = 0x31415926)
    {
        const uint m = 0x5bd1e995;
        const int r = 24;

        var length = (uint)data.Length;
        var h = seed ^ length;

        var index = 0;
        while (length >= 4)
        {
            var k = BitConverter.ToUInt32(data, index);

            k *= m;
            k ^= k >> r;
            k *= m;

            h *= m;
            h ^= k;

            index += 4;
            length -= 4;
        }

        switch (length)
        {
            case 3:
                h ^= (uint)(data[index + 2] << 16);
                goto case 2;
            case 2:
                h ^= (uint)(data[index + 1] << 8);
                goto case 1;
            case 1:
                h ^= data[index];
                h *= m;
                break;
        }

        h ^= h >> 13;
        h *= m;
        h ^= h >> 15;

        return h;
    }

    /// <summary>
    /// Convenience method for strings (UTF8).
    /// </summary>
    public static uint HashString(string text, uint seed = 0x31415926)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Ascii.IsValid(text)
            ? HashAscii(text, seed, toLower: false)
            : Hash(Encoding.UTF8.GetBytes(text), seed);
    }

    /// <summary>
    /// Convert a string to lowercase and then hash it.
    /// </summary>
    public static uint HashStringLowercase(string text, uint seed = 0x31415926)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Ascii.IsValid(text)
            ? HashAscii(text, seed, toLower: true)
            : Hash(Encoding.UTF8.GetBytes(text.ToLowerInvariant()), seed);
    }

    public static uint HashLowercaseAscii(ReadOnlySpan<byte> data, uint seed = 0x31415926)
    {
        const uint m = 0x5bd1e995;
        const int r = 24;

        var length = (uint)data.Length;
        var h = seed ^ length;

        var index = 0;
        while (length >= 4)
        {
            var k = (uint)(LowerAscii(data[index]) | (LowerAscii(data[index + 1]) << 8) | (LowerAscii(data[index + 2]) << 16) | (LowerAscii(data[index + 3]) << 24));

            k *= m;
            k ^= k >> r;
            k *= m;

            h *= m;
            h ^= k;

            index += 4;
            length -= 4;
        }

        switch (length)
        {
            case 3:
                h ^= (uint)(LowerAscii(data[index + 2]) << 16);
                goto case 2;
            case 2:
                h ^= (uint)(LowerAscii(data[index + 1]) << 8);
                goto case 1;
            case 1:
                h ^= (uint)LowerAscii(data[index]);
                h *= m;
                break;
        }

        h ^= h >> 13;
        h *= m;
        h ^= h >> 15;

        return h;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint HashAscii( ReadOnlySpan<char> data, uint seed, bool toLower )
    {
        const uint m = 0x5bd1e995;
        const int r = 24;

        var length = (uint)data.Length;
        var h = seed ^ length;

        var index = 0;
        while (length >= 4)
        {
            var k = toLower
                ? LowerAscii(data[index])
                    | (LowerAscii(data[index + 1]) << 8)
                    | (LowerAscii(data[index + 2]) << 16)
                    | (LowerAscii(data[index + 3]) << 24)
                : data[index]
                    | ((uint)data[index + 1] << 8)
                    | ((uint)data[index + 2] << 16)
                    | ((uint)data[index + 3] << 24);

            k *= m;
            k ^= k >> r;
            k *= m;

            h *= m;
            h ^= k;

            index += 4;
            length -= 4;
        }

        switch (length)
        {
            case 3:
                h ^= (toLower ? LowerAscii(data[index + 2]) : data[index + 2]) << 16;
                goto case 2;
            case 2:
                h ^= (toLower ? LowerAscii(data[index + 1]) : data[index + 1]) << 8;
                goto case 1;
            case 1:
                h ^= toLower ? LowerAscii(data[index]) : data[index];
                h *= m;
                break;
            default:
                break;
        }

        h ^= h >> 13;
        h *= m;
        h ^= h >> 15;

        return h;
    }

    private static uint LowerAscii( char value ) => (uint)(value is >= 'A' and <= 'Z' ? value + 32 : value);

    private static int LowerAscii(byte value) => value is >= (byte)'A' and <= (byte)'Z' ? value + 32 : value;
}