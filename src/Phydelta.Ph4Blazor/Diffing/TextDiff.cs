using System.Text;

namespace Phydelta.Ph4Blazor.Diffing;

/// <summary>
/// Differences between two versions of a text, by line and, within each changed line, by word. It is computed
/// in C# (Myers algorithm in linear space) and does not depend on the UI: it also works in services, tests, or to
/// generate a patch (<see cref="ToUnifiedDiff(int, string, string)"/>). It is rendered by <see cref="DiffView"/>.
/// </summary>
/// <example>
/// <code>
/// var diff = TextDiff.Compare(previousVersion, currentVersion);
/// if (diff.HasChanges)
/// {
///     Console.WriteLine($"+{diff.Additions} -{diff.Deletions}");
///     foreach (var hunk in diff.GetHunks(context: 3)) { /* hunk.Header, hunk.Lines */ }
/// }
/// </code>
/// </example>
/// <remarks>
/// <para>Lines are split by <c>\n</c>, <c>\r\n</c>, or <c>\r</c>; a final line break does not count as one more empty line
/// (<see cref="SplitLines(string?)"/>). Cost O((N + M) · D) in time and O(N + M) in memory (D = number of
/// distinct lines): thousands of lines with few changes are compared in milliseconds.</para>
/// <para>Immutable and thread-safe once created.</para>
/// </remarks>
public sealed class TextDiff
{
    private TextDiff(IReadOnlyList<DiffBlock> blocks, int oldLineCount, int newLineCount)
    {
        Blocks = blocks;
        OldLineCount = oldLineCount;
        NewLineCount = newLineCount;
        foreach (var block in blocks)
        {
            if (block.Kind == DiffBlockKind.Changed)
            {
                Deletions += block.OldLines.Count;
                Additions += block.NewLines.Count;
            }
        }
    }

    /// <summary>Blocks of the comparison, in order: they alternate between equal lines (<see cref="DiffBlockKind.Unchanged"/>) and changed ones.</summary>
    public IReadOnlyList<DiffBlock> Blocks { get; }

    /// <summary>Number of lines in the original text.</summary>
    public int OldLineCount { get; }

    /// <summary>Number of lines in the new text.</summary>
    public int NewLineCount { get; }

    /// <summary>Added lines.</summary>
    public int Additions { get; }

    /// <summary>Deleted lines.</summary>
    public int Deletions { get; }

    /// <summary>Whether the texts differ in any way (with the <see cref="DiffOptions"/> used).</summary>
    public bool HasChanges => Additions + Deletions > 0;

    /// <summary>All lines in unified order (equal, deleted, and added).</summary>
    public IEnumerable<DiffLine> Lines => Blocks.SelectMany(b => b.Lines);

    /// <summary>All rows of the side-by-side view.</summary>
    public IEnumerable<DiffRow> Rows => Blocks.SelectMany(b => b.Rows);

    /// <summary>Compares two texts line by line (and word by word within the changed lines).</summary>
    /// <param name="oldText">Original text; <see langword="null"/> is treated as empty.</param>
    /// <param name="newText">New text; <see langword="null"/> is treated as empty.</param>
    /// <param name="options">Options; if omitted, <see cref="DiffOptions.Default"/>.</param>
    public static TextDiff Compare(string? oldText, string? newText, DiffOptions? options = null) =>
        Compare(SplitLines(oldText), SplitLines(newText), options);

    /// <summary>Compares two lists of lines (without line breaks).</summary>
    /// <param name="oldLines">Lines of the original.</param>
    /// <param name="newLines">Lines of the new text.</param>
    /// <param name="options">Options; if omitted, <see cref="DiffOptions.Default"/>.</param>
    public static TextDiff Compare(IReadOnlyList<string> oldLines, IReadOnlyList<string> newLines, DiffOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(oldLines);
        ArgumentNullException.ThrowIfNull(newLines);
        options ??= DiffOptions.Default;

        var (deleted, inserted) = CompareLines(oldLines, newLines, options);
        var blocks = new List<DiffBlock>();
        int i = 0, j = 0;
        while (i < oldLines.Count || j < newLines.Count)
        {
            int si = i, sj = j;
            while (i < oldLines.Count && j < newLines.Count && !deleted[i] && !inserted[j])
            {
                i++;
                j++;
            }

            if (i > si)
            {
                var lines = new DiffLine[i - si];
                for (var k = 0; k < lines.Length; k++)
                {
                    lines[k] = new DiffLine(DiffLineKind.Unchanged, si + k + 1, sj + k + 1, newLines[sj + k]);
                }
                blocks.Add(new DiffBlock(DiffBlockKind.Unchanged, si, sj, lines, lines));
            }

            si = i;
            sj = j;
            while (i < oldLines.Count && deleted[i])
            {
                i++;
            }

            while (j < newLines.Count && inserted[j])
            {
                j++;
            }

            if (i > si || j > sj)
            {
                var removed = new DiffLine[i - si];
                for (var k = 0; k < removed.Length; k++)
                {
                    removed[k] = new DiffLine(DiffLineKind.Deleted, si + k + 1, null, oldLines[si + k]);
                }

                var added = new DiffLine[j - sj];
                for (var k = 0; k < added.Length; k++)
                {
                    added[k] = new DiffLine(DiffLineKind.Inserted, null, sj + k + 1, newLines[sj + k]);
                }

                if (options.WordDiff)
                {
                    PairWords(removed, added, options);
                }

                blocks.Add(new DiffBlock(DiffBlockKind.Changed, si, sj, removed, added));
            }
        }

        return new TextDiff(blocks, oldLines.Count, newLines.Count);
    }

    /// <summary>
    /// Splits a text into lines by <c>\n</c>, <c>\r\n</c>, or <c>\r</c>, without the breaks. A trailing break does not add
    /// an empty line (<c>"a\nb\n"</c> is two lines), and empty text or <see langword="null"/> has none.
    /// </summary>
    public static IReadOnlyList<string> SplitLines(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return [];
        }

        var lines = new List<string>();
        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c is '\n' or '\r')
            {
                lines.Add(text[start..i]);
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }
                start = i + 1;
            }
        }

        if (start < text.Length)
        {
            lines.Add(text[start..]);
        }

        return lines;
    }

    /// <summary>
    /// Word-level differences between two lines: the segments of each one (joined, they are the line), marking what was removed in
    /// <paramref name="oldLine"/> and what was added in <paramref name="newLine"/>. Words are sequences of letters,
    /// digits, and <c>_</c>; spaces and each punctuation sign are separate units.
    /// </summary>
    public static (IReadOnlyList<DiffSegment> Old, IReadOnlyList<DiffSegment> New) CompareWords(
        string oldLine, string newLine, DiffOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(oldLine);
        ArgumentNullException.ThrowIfNull(newLine);
        var (old, @new, _) = WordSegments(oldLine, newLine, options ?? DiffOptions.Default);
        return (old, @new);
    }

    /// <summary>
    /// Hunks with <paramref name="context"/> equal lines around each change (changes closer than
    /// <c>2 × context</c> lines go in the same hunk), as in a unified patch.
    /// </summary>
    /// <param name="context">Equal lines before and after each change (0 or more).</param>
    public IReadOnlyList<DiffHunk> GetHunks(int context = 3)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(context);

        var hunks = new List<DiffHunk>();
        List<DiffLine>? current = null;
        int oldBefore = 0, newBefore = 0;

        for (var b = 0; b < Blocks.Count; b++)
        {
            var block = Blocks[b];
            if (block.Kind == DiffBlockKind.Changed)
            {
                if (current is null)
                {
                    current = [];
                    oldBefore = block.OldStart;
                    newBefore = block.NewStart;
                    if (b > 0)
                    {
                        var previous = Blocks[b - 1].Lines;
                        var take = Math.Min(context, previous.Count);
                        current.AddRange(previous.Skip(previous.Count - take));
                        oldBefore -= take;
                        newBefore -= take;
                    }
                }
                current.AddRange(block.Lines);
            }
            else if (current is not null)
            {
                var isLast = b == Blocks.Count - 1;
                if (!isLast && block.Lines.Count <= 2 * context)
                {
                    current.AddRange(block.Lines);
                }
                else
                {
                    current.AddRange(block.Lines.Take(context));
                    hunks.Add(CreateHunk(current, oldBefore, newBefore));
                    current = null;
                }
            }
        }

        if (current is not null)
        {
            hunks.Add(CreateHunk(current, oldBefore, newBefore));
        }

        return hunks;
    }

    /// <summary>
    /// The patch in unified format (<c>diff -u</c>): <c>---</c>/<c>+++</c> headers and one hunk for each group of
    /// changes (<see cref="GetHunks(int)"/>), with <c>\n</c> line breaks. An empty string if there are no changes.
    /// </summary>
    /// <param name="context">Equal lines around each change.</param>
    /// <param name="oldName">Name of the original in the <c>---</c> header.</param>
    /// <param name="newName">Name of the new text in the <c>+++</c> header.</param>
    public string ToUnifiedDiff(int context = 3, string oldName = "a", string newName = "b")
    {
        var hunks = GetHunks(context);
        if (hunks.Count == 0)
        {
            return "";
        }

        var sb = new StringBuilder();
        sb.Append("--- ").Append(oldName).Append('\n');
        sb.Append("+++ ").Append(newName).Append('\n');
        foreach (var hunk in hunks)
        {
            sb.Append(hunk.Header).Append('\n');
            foreach (var line in hunk.Lines)
            {
                sb.Append(line.Kind switch
                {
                    DiffLineKind.Deleted => '-',
                    DiffLineKind.Inserted => '+',
                    _ => ' ',
                }).Append(line.Text).Append('\n');
            }
        }
        return sb.ToString();
    }

    private static DiffHunk CreateHunk(List<DiffLine> lines, int oldBefore, int newBefore)
    {
        var oldCount = lines.Count(l => l.OldNumber is not null);
        var newCount = lines.Count(l => l.NewNumber is not null);
        return new DiffHunk(oldCount > 0 ? oldBefore + 1 : oldBefore, oldCount, newCount > 0 ? newBefore + 1 : newBefore, newCount, lines);
    }

    // ---------------------------------------------------------------------------------------------------
    // Lines
    // ---------------------------------------------------------------------------------------------------

    internal static (bool[] Deleted, bool[] Inserted) CompareLines(IReadOnlyList<string> oldLines, IReadOnlyList<string> newLines, DiffOptions options)
    {
        var ids = new Dictionary<string, int>(options.IgnoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var a = ToIds(oldLines, ids, options.IgnoreWhitespace);
        var b = ToIds(newLines, ids, options.IgnoreWhitespace);
        return MyersDiff.Compute(a, b);
    }

    private static int[] ToIds(IReadOnlyList<string> lines, Dictionary<string, int> ids, bool ignoreWhitespace)
    {
        var result = new int[lines.Count];
        for (var i = 0; i < result.Length; i++)
        {
            var key = ignoreWhitespace ? CollapseWhitespace(lines[i]) : lines[i];
            if (!ids.TryGetValue(key, out var id))
            {
                id = ids.Count;
                ids.Add(key, id);
            }
            result[i] = id;
        }
        return result;
    }

    private static string CollapseWhitespace(string line)
    {
        var sb = new StringBuilder(line.Length);
        var pendingSpace = false;
        foreach (var c in line)
        {
            if (char.IsWhiteSpace(c))
            {
                pendingSpace = sb.Length > 0;
            }
            else
            {
                if (pendingSpace)
                {
                    sb.Append(' ');
                    pendingSpace = false;
                }
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    // ---------------------------------------------------------------------------------------------------
    // Words
    // ---------------------------------------------------------------------------------------------------

    private static void PairWords(DiffLine[] removed, DiffLine[] added, DiffOptions options)
    {
        var pairs = Math.Min(removed.Length, added.Length);
        for (var k = 0; k < pairs; k++)
        {
            var (oldText, newText) = (removed[k].Text, added[k].Text);
            if (oldText.Length > options.WordDiffMaxLineLength || newText.Length > options.WordDiffMaxLineLength)
            {
                continue;
            }

            var (old, @new, similarity) = WordSegments(oldText, newText, options);
            if (similarity >= options.WordDiffThreshold)
            {
                removed[k].Segments = old;
                added[k].Segments = @new;
            }
        }
    }

    private static (DiffSegment[] Old, DiffSegment[] New, double Similarity) WordSegments(string oldLine, string newLine, DiffOptions options)
    {
        var oldTokens = Tokenize(oldLine);
        var newTokens = Tokenize(newLine);
        var ids = new Dictionary<string, int>(options.IgnoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var a = TokenIds(oldTokens, ids, options.IgnoreWhitespace);
        var b = TokenIds(newTokens, ids, options.IgnoreWhitespace);
        var (deleted, inserted) = MyersDiff.Compute(a, b);

        Cleanup(oldTokens, deleted);
        Cleanup(newTokens, inserted);

        var common = 0;
        for (var i = 0; i < oldTokens.Count; i++)
        {
            if (!deleted[i])
            {
                common += oldTokens[i].Length;
            }
        }

        var longest = Math.Max(oldLine.Length, newLine.Length);
        var similarity = longest == 0 ? 1 : (double)common / longest;
        return (Merge(oldTokens, deleted), Merge(newTokens, inserted), similarity);
    }

    // An equal space between two changed words is marked as changed: "[uno dos]" reads better than "[uno] [dos]".
    private static void Cleanup(List<string> tokens, bool[] changed)
    {
        for (var i = 1; i < tokens.Count - 1; i++)
        {
            if (!changed[i] && changed[i - 1] && changed[i + 1] && string.IsNullOrWhiteSpace(tokens[i]))
            {
                changed[i] = true;
            }
        }
    }

    private static DiffSegment[] Merge(List<string> tokens, bool[] changed)
    {
        var segments = new List<DiffSegment>();
        var sb = new StringBuilder();
        for (var i = 0; i < tokens.Count; i++)
        {
            if (i > 0 && changed[i] != changed[i - 1])
            {
                segments.Add(new DiffSegment(sb.ToString(), changed[i - 1]));
                sb.Clear();
            }
            sb.Append(tokens[i]);
        }

        if (tokens.Count > 0)
        {
            segments.Add(new DiffSegment(sb.ToString(), changed[^1]));
        }

        return [.. segments];
    }

    private static int[] TokenIds(List<string> tokens, Dictionary<string, int> ids, bool ignoreWhitespace)
    {
        var result = new int[tokens.Count];
        for (var i = 0; i < result.Length; i++)
        {
            var key = ignoreWhitespace && string.IsNullOrWhiteSpace(tokens[i]) ? " " : tokens[i];
            if (!ids.TryGetValue(key, out var id))
            {
                id = ids.Count;
                ids.Add(key, id);
            }
            result[i] = id;
        }
        return result;
    }

    internal static List<string> Tokenize(string line)
    {
        var tokens = new List<string>();
        var i = 0;
        while (i < line.Length)
        {
            var start = i;
            var c = line[i];
            if (IsWordChar(c))
            {
                while (i < line.Length && IsWordChar(line[i]))
                {
                    i++;
                }
            }
            else if (char.IsWhiteSpace(c))
            {
                while (i < line.Length && char.IsWhiteSpace(line[i]))
                {
                    i++;
                }
            }
            else
            {
                i += char.IsHighSurrogate(c) && i + 1 < line.Length && char.IsLowSurrogate(line[i + 1]) ? 2 : 1;
            }
            tokens.Add(line[start..i]);
        }
        return tokens;
    }

    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';
}
