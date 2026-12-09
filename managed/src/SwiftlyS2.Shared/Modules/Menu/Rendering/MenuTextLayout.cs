namespace SwiftlyS2.Shared.Menu;

/// <summary>
/// What a component does with text wider than the space it is given.
/// </summary>
public enum MenuTextOverflow
{
    /// <summary>Leave the text alone and let the renderer deal with it.</summary>
    None,

    /// <summary>Cut the tail off and append an ellipsis.</summary>
    TruncateEnd,

    /// <summary>Keep the middle and drop both ends.</summary>
    TruncateBothEnds,

    /// <summary>Scroll towards the start, stopping once the tail is reached.</summary>
    ScrollLeftFade,

    /// <summary>Scroll towards the end, stopping once the head is reached.</summary>
    ScrollRightFade,

    /// <summary>Scroll towards the start, wrapping around forever.</summary>
    ScrollLeftLoop,

    /// <summary>Scroll towards the end, wrapping around forever.</summary>
    ScrollRightLoop
}

/// <summary>
/// One player's scroll position for one piece of animated text.
/// </summary>
/// <remarks>
/// Held in <see cref="IMenuSession"/> state so a single component instance animates independently
/// for every player looking at it.
/// </remarks>
public sealed class MenuTextScrollState
{
    /// <summary>
    /// How many characters the window has moved.
    /// </summary>
    public int Offset { get; set; }

    /// <summary>
    /// When the offset last advanced.
    /// </summary>
    public DateTime LastUpdate { get; set; }

    /// <summary>
    /// When the pause at the end of a cycle expires.
    /// </summary>
    public DateTime PauseUntil { get; set; }
}

/// <summary>
/// Fits text into a width budget, scrolling it when asked.
/// </summary>
/// <remarks>
/// Widths are measured with <see cref="Helper.EstimateTextWidth"/>, which weighs wide scripts more
/// than latin characters, so a budget is roughly "this many capital letters" rather than a plain
/// character count.
/// </remarks>
public static class MenuTextLayout
{
    /// <summary>
    /// The shortest interval an animation may advance at.
    /// </summary>
    public const int MinimumIntervalMs = 15;

    private const string Ellipsis = "...";
    private static readonly float EllipsisWidth = Helper.EstimateTextWidth(Ellipsis);

    /// <summary>
    /// Fits text into a width budget, advancing the animation when one is running.
    /// </summary>
    /// <param name="text">The text to fit.</param>
    /// <param name="overflow">What to do when the text does not fit.</param>
    /// <param name="maxWidth">The width budget. Values below one disable fitting.</param>
    /// <param name="state">This player's scroll position. Ignored by the truncating modes.</param>
    /// <param name="now">The current time.</param>
    /// <param name="updateIntervalMs">How often the animation advances.</param>
    /// <param name="pauseIntervalMs">How long to rest at the end of a cycle.</param>
    /// <returns>The text to display.</returns>
    public static string Apply(
        string text,
        MenuTextOverflow overflow,
        float maxWidth,
        MenuTextScrollState state,
        DateTime now,
        int updateIntervalMs = 120,
        int pauseIntervalMs = 1000 )
    {
        if (overflow == MenuTextOverflow.None || maxWidth < 1f || string.IsNullOrEmpty(text))
        {
            return text;
        }

        if (overflow == MenuTextOverflow.TruncateBothEnds)
        {
            var totalWidth = Helper.EstimateTextWidth(text);
            if (totalWidth <= maxWidth)
            {
                state.Offset = 0;
                return text;
            }

            return TruncateBothEnds(text, maxWidth, totalWidth);
        }

        if (!ExceedsWidth(text, maxWidth))
        {
            state.Offset = 0;
            return text;
        }

        return overflow == MenuTextOverflow.TruncateEnd
            ? TruncateEnd(text, maxWidth)
            : Scroll(text, overflow, maxWidth, state, now, updateIntervalMs, pauseIntervalMs);
    }

    /// <summary>
    /// Whether the animation would advance if a frame were drawn now.
    /// </summary>
    /// <param name="text">The text being fitted.</param>
    /// <param name="overflow">The overflow mode in use.</param>
    /// <param name="maxWidth">The width budget.</param>
    /// <param name="state">This player's scroll position.</param>
    /// <param name="now">The current time.</param>
    /// <param name="updateIntervalMs">How often the animation advances.</param>
    /// <returns><see langword="true"/> when a redraw would show something different.</returns>
    public static bool NeedsRedraw(
        string text,
        MenuTextOverflow overflow,
        float maxWidth,
        MenuTextScrollState state,
        DateTime now,
        int updateIntervalMs = 120 )
    {
        if (!IsScrolling(overflow) || maxWidth < 1f || string.IsNullOrEmpty(text))
        {
            return false;
        }

        if (now < state.PauseUntil || (now - state.LastUpdate).TotalMilliseconds < Math.Max(MinimumIntervalMs, updateIntervalMs))
        {
            return false;
        }

        return ExceedsWidth(text, maxWidth);
    }

    /// <summary>
    /// Whether an overflow mode animates over time.
    /// </summary>
    /// <param name="overflow">The mode to test.</param>
    /// <returns><see langword="true"/> for the scrolling modes.</returns>
    public static bool IsScrolling( MenuTextOverflow overflow )
        => overflow is MenuTextOverflow.ScrollLeftFade
            or MenuTextOverflow.ScrollRightFade
            or MenuTextOverflow.ScrollLeftLoop
            or MenuTextOverflow.ScrollRightLoop;

    private static bool ExceedsWidth( string text, float maxWidth )
    {
        double sum = 0;
        for (var i = 0; i < text.Length; i++)
        {
            sum += Helper.GetCharWidth(text[i]);
            if ((float)sum > maxWidth)
            {
                return true;
            }
        }

        return !((float)sum <= maxWidth);
    }

    private static string Scroll(
        string text,
        MenuTextOverflow overflow,
        float maxWidth,
        MenuTextScrollState state,
        DateTime now,
        int updateIntervalMs,
        int pauseIntervalMs )
    {
        var loops = overflow is MenuTextOverflow.ScrollLeftLoop or MenuTextOverflow.ScrollRightLoop;
        var towardsStart = overflow is MenuTextOverflow.ScrollLeftFade or MenuTextOverflow.ScrollLeftLoop;

        var trimmedStart = 0;
        var trimmedLength = text.Length;
        if (loops)
        {
            if (towardsStart)
            {
                while (trimmedLength > 0 && char.IsWhiteSpace(text[trimmedLength - 1]))
                {
                    trimmedLength--;
                }
            }
            else
            {
                while (trimmedStart < text.Length && char.IsWhiteSpace(text[trimmedStart]))
                {
                    trimmedStart++;
                }

                trimmedLength = text.Length - trimmedStart;
            }
        }

        var cycle = trimmedLength + 1;
        var interval = Math.Max(MinimumIntervalMs, updateIntervalMs);
        var pause = Math.Max(MinimumIntervalMs, pauseIntervalMs);

        if (now >= state.PauseUntil && (now - state.LastUpdate).TotalMilliseconds >= interval)
        {
            state.LastUpdate = now;
            state.Offset = cycle <= 0 ? 0 : (state.Offset + 1) % cycle;

            if (state.Offset == 0)
            {
                state.PauseUntil = now.AddMilliseconds(pause);
            }
        }

        var offset = cycle <= 0 ? 0 : Math.Clamp(state.Offset, 0, cycle - 1);

        return loops
            ? WindowLooping(text, trimmedStart, trimmedLength, maxWidth, offset, towardsStart)
            : WindowFading(text, maxWidth, offset, towardsStart);
    }

    private static string WindowFading( string text, float maxWidth, int offset, bool towardsStart )
    {
        var width = 0f;

        if (towardsStart)
        {
            var end = offset;
            for (; end < text.Length; end++)
            {
                var charWidth = Helper.GetCharWidth(text[end]);

                if (width + charWidth > maxWidth)
                {
                    break;
                }

                width += charWidth;
            }

            return end <= offset ? string.Empty : text.Substring(offset, end - offset);
        }

        var last = text.Length - offset - 1;
        if (last < 0)
        {
            return string.Empty;
        }

        var start = last + 1;
        for (var index = last; index >= 0; index--)
        {
            var charWidth = Helper.GetCharWidth(text[index]);

            if (width + charWidth > maxWidth)
            {
                break;
            }

            width += charWidth;
            start = index;
        }

        return start > last ? string.Empty : text.Substring(start, last - start + 1);
    }

    private static string WindowLooping(
        string text,
        int trimmedStart,
        int trimmedLength,
        float maxWidth,
        int offset,
        bool towardsStart )
    {
        var length = trimmedLength + 1;
        var start = towardsStart ? offset : (length - offset) % length;
        var width = 0f;
        var count = 0;

        for (var step = 0; step < length; step++)
        {
            var index = start + step;
            if (index >= length)
            {
                index -= length;
            }

            var charWidth = Helper.GetCharWidth(GetLoopChar(text, trimmedStart, trimmedLength, towardsStart, index));

            if (width + charWidth > maxWidth)
            {
                break;
            }

            width += charWidth;
            count++;
        }

        if (count == 0)
        {
            return string.Empty;
        }

        if (towardsStart && start + count <= trimmedLength)
        {
            return text.Substring(trimmedStart + start, count);
        }

        if (!towardsStart && start > 0 && start + count <= length)
        {
            return text.Substring(trimmedStart + start - 1, count);
        }

        return string.Create(count, (text, trimmedStart, trimmedLength, length, start, towardsStart), static ( dst, state ) =>
        {
            for (var i = 0; i < dst.Length; i++)
            {
                var index = state.start + i;
                if (index >= state.length)
                {
                    index -= state.length;
                }

                dst[i] = GetLoopChar(state.text, state.trimmedStart, state.trimmedLength, state.towardsStart, index);
            }
        });
    }

    private static char GetLoopChar( string text, int trimmedStart, int trimmedLength, bool towardsStart, int index )
    {
        return towardsStart
            ? (index < trimmedLength ? text[trimmedStart + index] : ' ')
            : (index == 0 ? ' ' : text[trimmedStart + index - 1]);
    }

    private static string TruncateEnd( string text, float maxWidth )
    {
        var budget = maxWidth - EllipsisWidth;

        if (budget <= 0f)
        {
            return Ellipsis;
        }

        var end = 0;
        var width = 0f;

        for (; end < text.Length; end++)
        {
            var charWidth = Helper.GetCharWidth(text[end]);

            if (width + charWidth > budget)
            {
                break;
            }

            width += charWidth;
        }

        return end == 0 ? Ellipsis : string.Concat(text.AsSpan(0, end), Ellipsis);
    }

    private static string TruncateBothEnds( string text, float maxWidth, float totalWidth )
    {
        var excess = totalWidth - maxWidth;

        if (excess <= 0f)
        {
            return text;
        }

        var skip = 0;
        var skipped = 0f;
        var halfExcess = excess / 2f;

        while (skip < text.Length && skipped < halfExcess)
        {
            skipped += Helper.GetCharWidth(text[skip]);
            skip++;
        }

        var end = skip;
        var width = 0f;

        for (; end < text.Length; end++)
        {
            var charWidth = Helper.GetCharWidth(text[end]);

            if (width + charWidth > maxWidth)
            {
                break;
            }

            width += charWidth;
        }

        return end <= skip ? string.Empty : text.Substring(skip, end - skip);
    }
}
