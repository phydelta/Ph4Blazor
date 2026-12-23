namespace Phydelta.Ph4Blazor.Diffing;

/// <summary>Comparison options for <see cref="TextDiff.Compare(string?, string?, DiffOptions?)"/> and <see cref="TextMerge"/>.</summary>
public sealed record DiffOptions
{
    /// <summary>Default options: case and spaces are significant, with word-level differences.</summary>
    public static DiffOptions Default { get; } = new();

    /// <summary>Compares without distinguishing uppercase from lowercase (ordinal).</summary>
    public bool IgnoreCase { get; init; }

    /// <summary>
    /// Compares ignoring whitespace: two lines that differ only in leading or trailing spaces, or in how many spaces
    /// separate their words, are considered equal (like <c>diff -b</c> plus the edges). The text
    /// of the new side is shown.
    /// </summary>
    public bool IgnoreWhitespace { get; init; }

    /// <summary>
    /// Computes, within each pair of changed lines, which words change (<see cref="DiffLine.Segments"/>). Default
    /// <see langword="true"/>.
    /// </summary>
    public bool WordDiff { get; init; } = true;

    /// <summary>
    /// Minimum part of the text that must match (0–1, default 0.4) to pair two changed lines with word-level
    /// differences. Below it, the lines are treated as different (highlighting almost every word
    /// does not help reading).
    /// </summary>
    public double WordDiffThreshold { get; init; } = 0.4;

    /// <summary>Maximum line length (in characters) for word-level differences; default 2000.</summary>
    public int WordDiffMaxLineLength { get; init; } = 2000;
}

/// <summary>Kind of a line in a comparison.</summary>
public enum DiffLineKind
{
    /// <summary>Equal in both texts.</summary>
    Unchanged,

    /// <summary>Only in the original text: it was removed.</summary>
    Deleted,

    /// <summary>Only in the new text: it was added.</summary>
    Inserted,
}

/// <summary>Segment of a line in word-level differences.</summary>
/// <param name="Text">Text of the segment.</param>
/// <param name="Changed">
/// Whether it is part of the change: removed in a <see cref="DiffLineKind.Deleted"/> line, added in an
/// <see cref="DiffLineKind.Inserted"/> one.
/// </param>
public readonly record struct DiffSegment(string Text, bool Changed);

/// <summary>A line of a comparison, with its number in each text.</summary>
public sealed class DiffLine
{
    internal DiffLine(DiffLineKind kind, int? oldNumber, int? newNumber, string text)
    {
        Kind = kind;
        OldNumber = oldNumber;
        NewNumber = newNumber;
        Text = text;
    }

    /// <summary>Whether the line is equal, deleted, or added.</summary>
    public DiffLineKind Kind { get; }

    /// <summary>Number of the line (from 1) in the original text, or <see langword="null"/> if it was added.</summary>
    public int? OldNumber { get; }

    /// <summary>Number of the line (from 1) in the new text, or <see langword="null"/> if it was removed.</summary>
    public int? NewNumber { get; }

    /// <summary>Text of the line, without the line break.</summary>
    public string Text { get; }

    /// <summary>
    /// Word-level differences with the paired line on the other side (the segments, joined, are <see cref="Text"/>), or
    /// <see langword="null"/> if it has no pair or they are too dissimilar (see <see cref="DiffOptions.WordDiffThreshold"/>).
    /// </summary>
    public IReadOnlyList<DiffSegment>? Segments { get; internal set; }
}

/// <summary>A row of the side-by-side view: the original line on the left and the new-text line on the right.</summary>
/// <param name="Old">Line of the original, or <see langword="null"/> if the row is an unpaired added line.</param>
/// <param name="New">Line of the new text, or <see langword="null"/> if the row is an unpaired removed line.</param>
public readonly record struct DiffRow(DiffLine? Old, DiffLine? New);

/// <summary>Kind of a <see cref="DiffBlock"/>.</summary>
public enum DiffBlockKind
{
    /// <summary>Lines equal in both texts.</summary>
    Unchanged,

    /// <summary>Lines removed, added, or replaced.</summary>
    Changed,
}

/// <summary>
/// Run of consecutive lines of a comparison: either all equal or all changed. A <see cref="TextDiff"/> is a
/// sequence of blocks that alternate between the two kinds.
/// </summary>
public sealed class DiffBlock
{
    private IReadOnlyList<DiffRow>? _rows;
    private IReadOnlyList<DiffLine>? _lines;

    internal DiffBlock(DiffBlockKind kind, int oldStart, int newStart, IReadOnlyList<DiffLine> oldLines, IReadOnlyList<DiffLine> newLines)
    {
        Kind = kind;
        OldStart = oldStart;
        NewStart = newStart;
        OldLines = oldLines;
        NewLines = newLines;
    }

    /// <summary>Whether the block contains equal or changed lines.</summary>
    public DiffBlockKind Kind { get; }

    /// <summary>Index (from 0) of the first line of the block in the original text.</summary>
    public int OldStart { get; }

    /// <summary>Index (from 0) of the first line of the block in the new text.</summary>
    public int NewStart { get; }

    /// <summary>
    /// Lines of the original: the equal ones in an <see cref="DiffBlockKind.Unchanged"/> block (the same instances as
    /// <see cref="NewLines"/>), or the removed ones in a <see cref="DiffBlockKind.Changed"/> block.
    /// </summary>
    public IReadOnlyList<DiffLine> OldLines { get; }

    /// <summary>Lines of the new text: the equal or the added ones.</summary>
    public IReadOnlyList<DiffLine> NewLines { get; }

    /// <summary>
    /// Side-by-side rows: in a changed block, the i-th removed line next to the i-th added line, and the extra
    /// lines on one side with the other side empty.
    /// </summary>
    public IReadOnlyList<DiffRow> Rows => _rows ??= BuildRows();

    /// <summary>Lines of the unified view: the equal ones or, in a changed block, the removed lines followed by the added ones.</summary>
    public IReadOnlyList<DiffLine> Lines => _lines ??= Kind == DiffBlockKind.Unchanged ? OldLines : [.. OldLines, .. NewLines];

    private DiffRow[] BuildRows()
    {
        if (Kind == DiffBlockKind.Unchanged)
        {
            return [.. OldLines.Select(l => new DiffRow(l, l))];
        }

        var rows = new DiffRow[Math.Max(OldLines.Count, NewLines.Count)];
        for (var i = 0; i < rows.Length; i++)
        {
            rows[i] = new DiffRow(i < OldLines.Count ? OldLines[i] : null, i < NewLines.Count ? NewLines[i] : null);
        }
        return rows;
    }
}

/// <summary>
/// A section of a comparison with its context lines, like the <c>@@ -a,b +c,d @@</c> of a unified patch
/// (<see cref="TextDiff.GetHunks(int)"/>).
/// </summary>
public sealed class DiffHunk
{
    internal DiffHunk(int oldStart, int oldCount, int newStart, int newCount, IReadOnlyList<DiffLine> lines)
    {
        OldStart = oldStart;
        OldCount = oldCount;
        NewStart = newStart;
        NewCount = newCount;
        Lines = lines;
    }

    /// <summary>Number (from 1) of the first line of the hunk in the original (0 if the hunk has no lines from it).</summary>
    public int OldStart { get; }

    /// <summary>Number of original lines in the hunk.</summary>
    public int OldCount { get; }

    /// <summary>Number (from 1) of the first line of the hunk in the new text (0 if it has no lines from it).</summary>
    public int NewStart { get; }

    /// <summary>Number of new-text lines in the hunk.</summary>
    public int NewCount { get; }

    /// <summary>Lines of the hunk in unified order (context, removed, and added).</summary>
    public IReadOnlyList<DiffLine> Lines { get; }

    /// <summary>Header in unified format: <c>@@ -12,7 +12,8 @@</c>.</summary>
    public string Header => string.Create(System.Globalization.CultureInfo.InvariantCulture,
        $"@@ -{OldStart},{OldCount} +{NewStart},{NewCount} @@");
}
