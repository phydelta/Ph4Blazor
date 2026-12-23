using Microsoft.AspNetCore.Components.Rendering;
using Phydelta.Ph4Blazor.Diffing;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Common markup of the cells of <see cref="DiffView"/> and <see cref="MergeView"/>: number, mark (<c>+</c>/<c>-</c>…) and
/// code with text hidden from screen readers and the changed words in <c>&lt;del&gt;</c>/<c>&lt;ins&gt;</c>.
/// Written with <see cref="RenderTreeBuilder"/> (without a component per cell) so that thousands of lines render fast.
/// </summary>
internal static class DiffMarkup
{
    /// <summary>Visible mark for each state (the state is not indicated by color alone).</summary>
    public static string Marker(DiffCellKind kind) => kind switch
    {
        DiffCellKind.Deleted => "-",
        DiffCellKind.Inserted => "+",
        DiffCellKind.Conflict => "!",
        DiffCellKind.Discarded => "×",
        _ => "",
    };

    /// <summary>State of the cell of a line of a <see cref="TextDiff"/> (or a gap if there is no line).</summary>
    public static DiffCellKind KindOf(DiffLine? line) => line?.Kind switch
    {
        null => DiffCellKind.Empty,
        DiffLineKind.Deleted => DiffCellKind.Deleted,
        DiffLineKind.Inserted => DiffCellKind.Inserted,
        _ => DiffCellKind.Unchanged,
    };

    /// <summary>Cell with the line number (empty in a gap).</summary>
    public static void Number(RenderTreeBuilder builder, IStyleProvider styles, DiffCellKind kind, int? number)
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "class", styles.DiffLineNumber(kind));
        if (number is { } n)
        {
            builder.AddContent(2, n);
        }
        builder.CloseElement();
    }

    /// <summary>Mark and code of a line.</summary>
    /// <param name="builder">Tree builder.</param>
    /// <param name="styles">Class provider.</param>
    /// <param name="kind">State of the cell.</param>
    /// <param name="text">Text of the line (<see langword="null"/> in a gap).</param>
    /// <param name="segments">Changed words, or <see langword="null"/> to highlight the whole line.</param>
    /// <param name="hiddenLabel">Text for screen readers before the code ("Added:"), or <see langword="null"/>.</param>
    /// <param name="visuallyHidden">Class that hides from view (<see cref="IStyleProvider.VisuallyHidden"/>).</param>
    public static void Code(RenderTreeBuilder builder, IStyleProvider styles, DiffCellKind kind, string? text,
        IReadOnlyList<DiffSegment>? segments, string? hiddenLabel, string visuallyHidden)
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "class", styles.DiffMarker(kind));
        builder.AddAttribute(2, "aria-hidden", "true");
        builder.AddContent(3, Marker(kind));
        builder.CloseElement();

        builder.OpenElement(4, "span");
        builder.AddAttribute(5, "class", styles.DiffCode(kind));
        if (hiddenLabel is not null)
        {
            builder.OpenElement(6, "span");
            builder.AddAttribute(7, "class", visuallyHidden);
            builder.AddContent(8, hiddenLabel);
            builder.CloseElement();
        }

        if (segments is not null && kind is DiffCellKind.Deleted or DiffCellKind.Inserted)
        {
            var inserted = kind == DiffCellKind.Inserted;
            foreach (var segment in segments)
            {
                if (segment.Changed)
                {
                    builder.OpenElement(9, inserted ? "ins" : "del");
                    builder.AddAttribute(10, "class", styles.DiffWord(inserted));
                    builder.AddContent(11, segment.Text);
                    builder.CloseElement();
                }
                else
                {
                    builder.AddContent(12, segment.Text);
                }
            }
        }
        else
        {
            builder.AddContent(13, text);
        }
        builder.CloseElement();
    }
}

/// <summary>Folding of the context: which part of a run of equal lines is shown and which is hidden.</summary>
internal static class DiffFolding
{
    /// <summary>Minimum number of lines to fold: a button must not take the space of a single line.</summary>
    public const int MinHidden = 2;

    /// <summary>
    /// Visible lines at the start, hidden lines, and visible lines at the end of an equal run of <paramref name="length"/> lines.
    /// Without <paramref name="context"/> nothing is folded.
    /// </summary>
    public static (int Head, int Hidden, int Tail) Fold(int length, bool changeBefore, bool changeAfter, int? context)
    {
        if (context is not { } c || c < 0)
        {
            return (length, 0, 0);
        }

        var head = changeBefore ? Math.Min(c, length) : 0;
        var tail = changeAfter ? Math.Min(c, length - head) : 0;
        var hidden = length - head - tail;
        return hidden < MinHidden ? (length, 0, 0) : (head, hidden, tail);
    }
}
