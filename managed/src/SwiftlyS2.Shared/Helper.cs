using System.Buffers;
using System.Collections.Frozen;
using System.Globalization;
using SwiftlyS2.Shared.Schemas;
using SwiftlyS2.Shared.NetMessages;

namespace SwiftlyS2.Shared;

public static class Helper
{
    private const int MinColorCodeLength = 3;
    private const int MaxColorCodeLength = 13;
    private const int StackAllocThreshold = 512;

    private static readonly FrozenDictionary<string, char> ColorCodes = new Dictionary<string, char>(23, StringComparer.Ordinal) {
        { "[default]", '\x01' },
        { "[/]", '\x01' },
        { "[white]", '\x01' },
        { "[darkred]", '\x02' },
        { "[lightpurple]", '\x03' },
        { "[green]", '\x04' },
        { "[olive]", '\x05' },
        { "[lime]", '\x06' },
        { "[red]", '\x07' },
        { "[gray]", '\x08' },
        { "[grey]", '\x08' },
        { "[lightyellow]", '\x09' },
        { "[yellow]", '\x09' },
        { "[silver]", '\x0A' },
        { "[bluegrey]", '\x0A' },
        { "[lightblue]", '\x0B' },
        { "[blue]", '\x0B' },
        { "[darkblue]", '\x0C' },
        { "[purple]", '\x0E' },
        { "[magenta]", '\x0E' },
        { "[lightred]", '\x0F' },
        { "[gold]", '\x10' },
        { "[orange]", '\x10' }
    }.ToFrozenDictionary(StringComparer.Ordinal);

    public static class ChatColors
    {
        public static string Default = "[/]";
        public static string White = "[white]";
        public static string DarkRed = "[darkred]";
        public static string Green = "[green]";
        public static string LightYellow = "[lightyellow]";
        public static string LightBlue = "[lightblue]";
        public static string Olive = "[olive]";
        public static string Lime = "[lime]";
        public static string Red = "[red]";
        public static string LightPurple = "[lightpurple]";
        public static string Purple = "[purple]";
        public static string Grey = "[grey]";
        public static string Yellow = "[yellow]";
        public static string Gold = "[gold]";
        public static string Silver = "[silver]";
        public static string Blue = "[blue]";
        public static string DarkBlue = "[darkblue]";
        public static string BlueGrey = "[bluegrey]";
        public static string Magenta = "[magenta]";
        public static string LightRed = "[lightred]";
        public static string Orange = "[orange]";
    }

    /// <summary>
    /// Replace the color codes in the text with the corresponding color codes.
    /// </summary>
    /// <param name="text">The text to replace the color codes in.</param>
    /// <returns>The text with the color codes replaced.</returns>
    public static string Colored( this string text )
    {
        if (text.Length == 0)
        {
            return text;
        }

        var span = text.AsSpan();
        var prependSpace = span[0] == '[';
        var open = prependSpace ? 0 : span.IndexOf('[');
        if (open < 0)
        {
            return text;
        }

        var lookup = ColorCodes.GetAlternateLookup<ReadOnlySpan<char>>();
        if (!TryFindNextColorCode(span, open, lookup, out var firstOpen, out var firstClose, out var firstCode))
        {
            return prependSpace ? string.Concat(" ", text) : text;
        }

        return ReplaceColorCodes(span, prependSpace, firstOpen, firstClose, firstCode, lookup);
    }

    private static bool TryFindNextColorCode(
        ReadOnlySpan<char> span,
        int open,
        FrozenDictionary<string, char>.AlternateLookup<ReadOnlySpan<char>> lookup,
        out int matchOpen,
        out int matchClose,
        out char matchCode )
    {
        while (open >= 0)
        {
            var remaining = span.Length - open - 1;
            if (remaining < MinColorCodeLength - 1)
            {
                break;
            }

            if (span[open + 1] == '[')
            {
                var nonOpen = span[(open + 1)..].IndexOfAnyExcept('[');
                if (nonOpen < 0)
                {
                    break;
                }

                open += nonOpen;
                continue;
            }

            var limit = open + 1 + Math.Min(MaxColorCodeLength - 1, remaining);
            var hit = -1;
            for (var i = open + 1; i < limit; i++)
            {
                var c = span[i];
                if (c is '[' or ']')
                {
                    hit = i;
                    break;
                }
            }

            if (hit < 0)
            {
                if (limit >= span.Length)
                {
                    break;
                }

                var nextRel = span[limit..].IndexOf('[');
                open = nextRel < 0 ? -1 : limit + nextRel;
                continue;
            }
            if (span[hit] == '[')
            {
                open = hit;
                continue;
            }

            var tokenLength = hit - open + 1;
            if (tokenLength >= MinColorCodeLength && lookup.TryGetValue(span.Slice(open, tokenLength), out var code))
            {
                matchOpen = open;
                matchClose = hit;
                matchCode = code;
                return true;
            }

            var afterClose = hit + 1;
            if (afterClose >= span.Length)
            {
                break;
            }

            var afterRel = span[afterClose..].IndexOf('[');
            open = afterRel < 0 ? -1 : afterClose + afterRel;
        }

        matchOpen = -1;
        matchClose = -1;
        matchCode = default;
        return false;
    }

    private static string ReplaceColorCodes(
        ReadOnlySpan<char> span,
        bool prependSpace,
        int matchOpen,
        int matchClose,
        char matchCode,
        FrozenDictionary<string, char>.AlternateLookup<ReadOnlySpan<char>> lookup )
    {
        var maxLength = span.Length + (prependSpace ? 1 : 0);
        char[]? rented = null;
        var buffer = maxLength <= StackAllocThreshold
            ? stackalloc char[maxLength]
            : (rented = ArrayPool<char>.Shared.Rent(maxLength));

        try
        {
            var written = 0;
            if (prependSpace)
            {
                buffer[written++] = ' ';
            }

            var last = 0;
            while (true)
            {
                var literalLength = matchOpen - last;
                if (literalLength > 0)
                {
                    span.Slice(last, literalLength).CopyTo(buffer[written..]);
                    written += literalLength;
                }

                buffer[written++] = matchCode;
                last = matchClose + 1;

                if (last >= span.Length)
                {
                    break;
                }

                var nextRel = span[last..].IndexOf('[');
                if (nextRel < 0
                    || !TryFindNextColorCode(span, last + nextRel, lookup, out matchOpen, out matchClose, out matchCode))
                {
                    break;
                }
            }

            if (last < span.Length)
            {
                var tail = span[last..];
                tail.CopyTo(buffer[written..]);
                written += tail.Length;
            }

            return new string(buffer[..written]);
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }
    }

    /// <summary>
    /// Convert the pointer to the schema class.
    /// </summary>
    /// <typeparam name="T">The schema class to convert to.</typeparam>
    /// <param name="ptr">The pointer to the schema class.</param>
    /// <returns>The schema class.</returns>
    public static T AsSchema<T>( nint ptr ) where T : ISchemaClass<T>
    {
        return T.From(ptr);
    }

    /// <summary>
    /// Convert the pointer to the protobuf class.
    /// </summary>
    /// <typeparam name="T">The protobuf class to convert to.</typeparam>
    /// <param name="ptr">The pointer to the protobuf class.</param>
    /// <param name="manuallyAllocated">Whether the pointer is manually allocated.</param>
    /// <returns>The protobuf class.</returns>
    public static T AsProtobuf<T>( nint ptr, bool manuallyAllocated ) where T : ITypedProtobuf<T>
    {
        return T.Wrap(ptr, manuallyAllocated);
    }

    /// <summary>
    /// Get the size of a schema class.
    /// </summary>
    /// <typeparam name="T">The schema class to get the size of.</typeparam>
    /// <returns>The size of the schema class.</returns>
    public static int GetSchemaSize<T>() where T : ISchemaClass<T>
    {
        return T.Size;
    }

    /// <summary>
    /// Estimates the display width of a character based on its type.
    /// Inspired by: https://github.com/spectreconsole/wcwidth
    /// </summary>
    /// <param name="c">The character to measure.</param>
    /// <returns>The estimated display width in relative units.</returns>
    public static float GetCharWidth( char c ) => c switch {
        >= '\u4E00' and <= '\u9FFF' => 2.0f, // CJK Unified Ideographs
        >= '\u3000' and <= '\u303F' => 2.0f, // CJK Symbols and Punctuation
        >= '\uFF00' and <= '\uFFEF' => 2.0f, // Halfwidth and Fullwidth Forms
        >= '\uAC00' and <= '\uD7AF' => 2.2f, // Hangul Syllables
        >= '\u1100' and <= '\u11FF' => 2.2f, // Hangul Jamo
        >= '\u3130' and <= '\u318F' => 2.2f, // Hangul Compatibility Jamo
        >= '\u3040' and <= '\u309F' => 2.05f, // Hiragana
        >= '\u30A0' and <= '\u30FF' => 2.05f, // Katakana
        >= '\u31F0' and <= '\u31FF' => 2.05f, // Katakana Phonetic Extensions
        >= 'A' and <= 'Z' => 1.2f,
        >= 'a' and <= 'z' => 1.0f,
        >= '0' and <= '9' => 1.0f,
        ' ' => 0.5f,
        >= '!' and <= '/' => 0.8f,
        >= ':' and <= '@' => 0.8f,
        >= '[' and <= '`' => 0.8f,
        >= '{' and <= '~' => 0.8f,
        _ => 1.0f
    };

    /// <summary>
    /// Estimates the display width of a text string based on character types.
    /// </summary>
    /// <param name="text">The text string to measure.</param>
    /// <returns>The estimated display width in relative units.</returns>
    public static float EstimateTextWidth( string text )
    {
        ArgumentNullException.ThrowIfNull(text);

        double sum = 0;
        for (var i = 0; i < text.Length; i++)
        {
            sum += GetCharWidth(text[i]);
        }

        return (float)sum;
    }

    /// <summary>
    /// Parses a hex color string and returns the RGBA color components.
    /// </summary>
    /// <param name="hexColor">The hex color string to parse.</param>
    /// <param name="alphaFirst">Whether alpha component comes first (ARGB format). Default is false (RGBA format).</param>
    /// <returns>Color components (R, G, B, A) or nulls if invalid. Alpha defaults to 255 for RGB format.</returns>
    public static (int? r, int? g, int? b, int? a) ParseHexColor( string hexColor, bool alphaFirst = false )
    {
        if (string.IsNullOrWhiteSpace(hexColor) || hexColor[0] != '#')
        {
            return (null, null, null, null);
        }

        var hexPart = hexColor.AsSpan(1);
        if (hexPart.Length == 0)
        {
            return (null, null, null, null);
        }

        for (var i = 0; i < hexPart.Length; i++)
        {
            if (!char.IsAsciiHexDigit(hexPart[i]))
            {
                return (null, null, null, null);
            }
        }

        if (hexPart.Length % 3 == 0)
        {
            var groupSize = hexPart.Length / 3;
            if (TryParseHexByte(hexPart.Slice(0, groupSize), out var r)
                && TryParseHexByte(hexPart.Slice(groupSize, groupSize), out var g)
                && TryParseHexByte(hexPart.Slice(groupSize * 2, groupSize), out var b))
            {
                return (r, g, b, 255);
            }
        }

        if (hexPart.Length % 4 == 0)
        {
            var groupSize = hexPart.Length / 4;
            if (TryParseHexByte(hexPart.Slice(0, groupSize), out var g0)
                && TryParseHexByte(hexPart.Slice(groupSize, groupSize), out var g1)
                && TryParseHexByte(hexPart.Slice(groupSize * 2, groupSize), out var g2)
                && TryParseHexByte(hexPart.Slice(groupSize * 3, groupSize), out var g3))
            {
                return alphaFirst ? (g1, g2, g3, g0) : (g0, g1, g2, g3);
            }
        }

        return (null, null, null, null);
    }

    private static bool TryParseHexByte( ReadOnlySpan<char> slice, out int value )
    {
        return int.TryParse(slice, NumberStyles.HexNumber, null, out value) && value is >= 0 and <= 255;
    }
}
