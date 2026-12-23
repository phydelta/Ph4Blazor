namespace Phydelta.Ph4Blazor.Diffing;

/// <summary>Kind of a <see cref="MergeChunk"/> of a three-way merge.</summary>
public enum MergeChunkKind
{
    /// <summary>Equal in the base and in both sides.</summary>
    Unchanged,

    /// <summary>Only the left side changes it: the left one is taken.</summary>
    LeftChanged,

    /// <summary>Only the right side changes it: the right one is taken.</summary>
    RightChanged,

    /// <summary>Both sides make the same change: it is taken once.</summary>
    BothChangedSame,

    /// <summary>Both sides change it differently: a choice is needed (<see cref="MergeChoice"/>).</summary>
    Conflict,
}

/// <summary>How a conflict of a three-way merge is resolved.</summary>
public enum MergeChoice
{
    /// <summary>The lines of the left side.</summary>
    Left,

    /// <summary>The lines of the right side.</summary>
    Right,

    /// <summary>Both: first the lines of the left side, then those of the right side.</summary>
    Both,

    /// <summary>The lines of the base (discards both changes).</summary>
    Base,
}

/// <summary>
/// Chunk of a three-way merge (<see cref="TextMerge"/>): the lines of the base and of each side that
/// correspond to each other.
/// </summary>
public sealed class MergeChunk
{
    internal MergeChunk(MergeChunkKind kind, int index, int conflictIndex, int baseStart, int leftStart, int rightStart,
        IReadOnlyList<string> baseLines, IReadOnlyList<string> leftLines, IReadOnlyList<string> rightLines)
    {
        Kind = kind;
        Index = index;
        ConflictIndex = conflictIndex;
        BaseStart = baseStart;
        LeftStart = leftStart;
        RightStart = rightStart;
        BaseLines = baseLines;
        LeftLines = leftLines;
        RightLines = rightLines;
    }

    /// <summary>Whether it is equal, a change on one side, the same change on both, or a conflict.</summary>
    public MergeChunkKind Kind { get; }

    /// <summary>Position (from 0) of the chunk in <see cref="TextMerge.Chunks"/>.</summary>
    public int Index { get; }

    /// <summary>Position (from 0) of the conflict in <see cref="TextMerge.Conflicts"/>, or -1 if it is not a conflict.</summary>
    public int ConflictIndex { get; }

    /// <summary>Whether it is a conflict.</summary>
    public bool IsConflict => Kind == MergeChunkKind.Conflict;

    /// <summary>Index (from 0) of the first line of the chunk in the base.</summary>
    public int BaseStart { get; }

    /// <summary>Index (from 0) of the first line of the chunk in the left side.</summary>
    public int LeftStart { get; }

    /// <summary>Index (from 0) of the first line of the chunk in the right side.</summary>
    public int RightStart { get; }

    /// <summary>Lines of the base.</summary>
    public IReadOnlyList<string> BaseLines { get; }

    /// <summary>Lines of the left side.</summary>
    public IReadOnlyList<string> LeftLines { get; }

    /// <summary>Lines of the right side.</summary>
    public IReadOnlyList<string> RightLines { get; }

    /// <summary>
    /// Lines that go to the result without asking (the base, the side that changes, or the common change), or
    /// <see langword="null"/> in a conflict.
    /// </summary>
    public IReadOnlyList<string>? ResolvedLines => Kind switch
    {
        MergeChunkKind.Unchanged => BaseLines,
        MergeChunkKind.LeftChanged or MergeChunkKind.BothChangedSame => LeftLines,
        MergeChunkKind.RightChanged => RightLines,
        _ => null,
    };

    /// <summary>Lines of the chunk according to <paramref name="choice"/>.</summary>
    public IReadOnlyList<string> GetLines(MergeChoice choice) => choice switch
    {
        MergeChoice.Left => LeftLines,
        MergeChoice.Right => RightLines,
        MergeChoice.Both => [.. LeftLines, .. RightLines],
        MergeChoice.Base => BaseLines,
        _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, null),
    };
}

/// <summary>
/// Three-way merge (<i>diff3</i>) of two versions of a text that start from a common base: it takes only the
/// changes made by one side, joins the equal ones, and marks as a conflict the sections that both change differently.
/// Computed in C#, without UI; it is rendered by <see cref="MergeView"/>.
/// </summary>
/// <example>
/// <code>
/// var merge = TextMerge.Compute(base, actual, mine);
/// var choices = new Dictionary&lt;int, MergeChoice&gt; { [0] = MergeChoice.Right };
/// if (merge.IsResolved(choices)) { var text = merge.GetText(choices); }
/// </code>
/// </example>
/// <remarks>
/// <para>Compares the base with each side by line (<see cref="TextDiff"/>) and groups the changes that overlap or touch
/// (like <c>diff3</c> and <c>git merge</c>: two changes on adjacent lines are also a conflict).</para>
/// <para>Choices are indicated by <see cref="MergeChunk.ConflictIndex"/>. Unresolved conflicts come out in
/// <see cref="GetText"/> with conflict markers <c>&lt;&lt;&lt;&lt;&lt;&lt;&lt;</c>/<c>=======</c>/<c>&gt;&gt;&gt;&gt;&gt;&gt;&gt;</c>.</para>
/// <para>Immutable and thread-safe once created.</para>
/// </remarks>
public sealed class TextMerge
{
    private TextMerge(IReadOnlyList<MergeChunk> chunks, string newLine, bool trailingNewLine)
    {
        Chunks = chunks;
        Conflicts = [.. chunks.Where(c => c.IsConflict)];
        NewLine = newLine;
        TrailingNewLine = trailingNewLine;
    }

    /// <summary>Chunks in order.</summary>
    public IReadOnlyList<MergeChunk> Chunks { get; }

    /// <summary>Chunks in conflict, in order (their position is <see cref="MergeChunk.ConflictIndex"/>).</summary>
    public IReadOnlyList<MergeChunk> Conflicts { get; }

    /// <summary>Whether there is any conflict.</summary>
    public bool HasConflicts => Conflicts.Count > 0;

    /// <summary>Line break of the result: the first one that appears in the left side, the base, or the right side (<c>\n</c> if none).</summary>
    public string NewLine { get; }

    /// <summary>Whether the result ends with a line break (if the left side does or, if it is empty, the right side).</summary>
    public bool TrailingNewLine { get; }

    /// <summary>Merges three texts.</summary>
    /// <param name="baseText">Common version both sides start from; <see langword="null"/> is treated as empty.</param>
    /// <param name="leftText">Version of the left side (for example, the one saved by someone else).</param>
    /// <param name="rightText">Version of the right side (for example, yours).</param>
    /// <param name="options">Comparison options; if omitted, <see cref="DiffOptions.Default"/>.</param>
    public static TextMerge Compute(string? baseText, string? leftText, string? rightText, DiffOptions? options = null)
    {
        var newLine = DetectNewLine(leftText) ?? DetectNewLine(baseText) ?? DetectNewLine(rightText) ?? "\n";
        var trailing = string.IsNullOrEmpty(leftText) ? EndsWithNewLine(rightText) : EndsWithNewLine(leftText);
        return Compute(TextDiff.SplitLines(baseText), TextDiff.SplitLines(leftText), TextDiff.SplitLines(rightText), options,
            newLine, trailing);
    }

    /// <summary>Merges three lists of lines (without breaks). The result of <see cref="GetText"/> uses <c>\n</c>.</summary>
    public static TextMerge Compute(IReadOnlyList<string> baseLines, IReadOnlyList<string> leftLines,
        IReadOnlyList<string> rightLines, DiffOptions? options = null) =>
        Compute(baseLines, leftLines, rightLines, options, "\n", false);

    private static TextMerge Compute(IReadOnlyList<string> baseLines, IReadOnlyList<string> leftLines,
        IReadOnlyList<string> rightLines, DiffOptions? options, string newLine, bool trailing)
    {
        ArgumentNullException.ThrowIfNull(baseLines);
        ArgumentNullException.ThrowIfNull(leftLines);
        ArgumentNullException.ThrowIfNull(rightLines);
        options ??= DiffOptions.Default;

        var hunks = new List<Hunk>();
        hunks.AddRange(Hunks(baseLines, leftLines, options, right: false));
        hunks.AddRange(Hunks(baseLines, rightLines, options, right: true));
        hunks.Sort((x, y) => x.BaseStart != y.BaseStart ? x.BaseStart.CompareTo(y.BaseStart) : x.Right.CompareTo(y.Right));

        var chunks = new List<MergeChunk>();
        var conflicts = 0;
        int basePos = 0, offsetLeft = 0, offsetRight = 0;

        var h = 0;
        while (h < hunks.Count)
        {
            int groupStart = hunks[h].BaseStart, groupEnd = hunks[h].BaseEnd;
            int leftDelta = 0, rightDelta = 0;
            bool leftChanged = false, rightChanged = false;
            while (h < hunks.Count && hunks[h].BaseStart <= groupEnd)
            {
                var hunk = hunks[h];
                groupEnd = Math.Max(groupEnd, hunk.BaseEnd);
                if (hunk.Right)
                {
                    rightChanged = true;
                    rightDelta += hunk.SideCount - (hunk.BaseEnd - hunk.BaseStart);
                }
                else
                {
                    leftChanged = true;
                    leftDelta += hunk.SideCount - (hunk.BaseEnd - hunk.BaseStart);
                }
                h++;
            }

            if (groupStart > basePos)
            {
                chunks.Add(Unchanged(chunks.Count, basePos, groupStart, offsetLeft, offsetRight, baseLines));
            }

            var leftStart = groupStart + offsetLeft;
            var rightStart = groupStart + offsetRight;
            offsetLeft += leftDelta;
            offsetRight += rightDelta;
            var baseSlice = Slice(baseLines, groupStart, groupEnd);
            var leftSlice = Slice(leftLines, leftStart, groupEnd + offsetLeft);
            var rightSlice = Slice(rightLines, rightStart, groupEnd + offsetRight);

            var kind = leftChanged && rightChanged
                ? leftSlice.SequenceEqual(rightSlice, StringComparer.Ordinal) ? MergeChunkKind.BothChangedSame : MergeChunkKind.Conflict
                : leftChanged ? MergeChunkKind.LeftChanged : MergeChunkKind.RightChanged;

            chunks.Add(new MergeChunk(kind, chunks.Count, kind == MergeChunkKind.Conflict ? conflicts++ : -1,
                groupStart, leftStart, rightStart, baseSlice, leftSlice, rightSlice));
            basePos = groupEnd;
        }

        if (basePos < baseLines.Count)
        {
            chunks.Add(Unchanged(chunks.Count, basePos, baseLines.Count, offsetLeft, offsetRight, baseLines));
        }

        return new TextMerge(chunks, newLine, trailing);
    }

    /// <summary>
    /// Whether, with <paramref name="resolutions"/> (choice by <see cref="MergeChunk.ConflictIndex"/>), all conflicts
    /// are resolved. With no conflicts, always <see langword="true"/>.
    /// </summary>
    public bool IsResolved(IReadOnlyDictionary<int, MergeChoice>? resolutions) =>
        Conflicts.All(c => resolutions is not null && resolutions.ContainsKey(c.ConflictIndex));

    /// <summary>
    /// Merged text with the choices in <paramref name="resolutions"/> (by <see cref="MergeChunk.ConflictIndex"/>).
    /// Each unresolved conflict comes out with conflict markers, like <c>git merge</c>:
    /// <c>&lt;&lt;&lt;&lt;&lt;&lt;&lt; {leftLabel}</c>, the left side, <c>=======</c>, the right one, and
    /// <c>&gt;&gt;&gt;&gt;&gt;&gt;&gt; {rightLabel}</c>.
    /// </summary>
    /// <param name="resolutions">Choice for each conflict; if omitted, all unresolved.</param>
    /// <param name="leftLabel">Name of the left side in the markers.</param>
    /// <param name="rightLabel">Name of the right side in the markers.</param>
    public string GetText(IReadOnlyDictionary<int, MergeChoice>? resolutions = null, string leftLabel = "left", string rightLabel = "right")
    {
        var lines = new List<string>();
        foreach (var chunk in Chunks)
        {
            if (chunk.ResolvedLines is { } resolved)
            {
                lines.AddRange(resolved);
            }
            else if (resolutions is not null && resolutions.TryGetValue(chunk.ConflictIndex, out var choice))
            {
                lines.AddRange(chunk.GetLines(choice));
            }
            else
            {
                lines.Add("<<<<<<< " + leftLabel);
                lines.AddRange(chunk.LeftLines);
                lines.Add("=======");
                lines.AddRange(chunk.RightLines);
                lines.Add(">>>>>>> " + rightLabel);
            }
        }

        var text = string.Join(NewLine, lines);
        return TrailingNewLine && lines.Count > 0 ? text + NewLine : text;
    }

    private static MergeChunk Unchanged(int index, int start, int end, int offsetLeft, int offsetRight, IReadOnlyList<string> baseLines)
    {
        var slice = Slice(baseLines, start, end);
        return new MergeChunk(MergeChunkKind.Unchanged, index, -1, start, start + offsetLeft, start + offsetRight, slice, slice, slice);
    }

    private static string[] Slice(IReadOnlyList<string> lines, int start, int end)
    {
        var result = new string[end - start];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = lines[start + i];
        }
        return result;
    }

    private static List<Hunk> Hunks(IReadOnlyList<string> baseLines, IReadOnlyList<string> side, DiffOptions options, bool right)
    {
        var (deleted, inserted) = TextDiff.CompareLines(baseLines, side, options);
        var hunks = new List<Hunk>();
        int i = 0, j = 0;
        while (i < baseLines.Count || j < side.Count)
        {
            while (i < baseLines.Count && j < side.Count && !deleted[i] && !inserted[j])
            {
                i++;
                j++;
            }

            int si = i, sj = j;
            while (i < baseLines.Count && deleted[i])
            {
                i++;
            }

            while (j < side.Count && inserted[j])
            {
                j++;
            }

            if (i > si || j > sj)
            {
                hunks.Add(new Hunk(si, i, j - sj, right));
            }
        }
        return hunks;
    }

    private static string? DetectNewLine(string? text)
    {
        if (text is null)
        {
            return null;
        }

        var i = text.AsSpan().IndexOfAny('\r', '\n');
        return i < 0 ? null : text[i] == '\n' ? "\n" : i + 1 < text.Length && text[i + 1] == '\n' ? "\r\n" : "\r";
    }

    private static bool EndsWithNewLine(string? text) => text is { Length: > 0 } && text[^1] is '\n' or '\r';

    private readonly record struct Hunk(int BaseStart, int BaseEnd, int SideCount, bool Right);
}
