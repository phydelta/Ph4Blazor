using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Phydelta.Ph4Blazor.Diffing;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Differences between two versions of a text, side by side or unified, with line numbers, foldable context and the
/// changed words highlighted within each line. The calculation is in C# (<see cref="TextDiff"/>), without JavaScript.
/// </summary>
/// <example>
/// <code>
/// &lt;DiffView OldText="@previous" NewText="@current" Mode="DiffViewMode.Unified" Context="3"
///           OldVersion="@(new DiffVersion { Title = "Revision 11", Author = "Ana", Date = date11 })"
///           NewVersion="@(new DiffVersion { Title = "Revision 12" })" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Use cases: history and versions of a page, review of a proposal in the two views
/// (<see cref="ShowModeSwitch"/> or <c>@bind-Mode</c>), and any text comparison. For a custom calculation (other
/// options, reusing it between views) pass <see cref="Diff"/> instead of the texts.</para>
/// <para>Accessibility: named region (<see cref="Ph4TextKeys.DiffLabel"/>, or the <c>aria-label</c> passed in).
/// Changes are not indicated by color alone: each line has a visible mark (<c>+</c>/<c>-</c>) and hidden text
/// for screen readers ("Added", "Removed"), and the changed words are in <c>&lt;ins&gt;</c>/<c>&lt;del&gt;</c>.
/// Folded runs are expanded with a button (<c>aria-expanded</c>, <c>aria-controls</c>).</para>
/// <para>Performance: folding (<see cref="Context"/>) only paints the changes and their context; to show whole files of
/// thousands of lines, <see cref="Virtualize"/> paints only the visible rows (with interactivity).</para>
/// <para>Render modes: works in <b>Static SSR</b> without JavaScript: folded runs are native
/// <c>&lt;details&gt;</c>/<c>&lt;summary&gt;</c>; the view switch (<see cref="ShowModeSwitch"/>) is not painted
/// (it uses <see cref="Mode"/> with links, e.g. <c>?vista=unificada</c>) and <see cref="Virtualize"/> does not apply. During
/// prerendering the markup is the interactive one.</para>
/// <para>Classes of <see cref="Styling.IStyleProvider.DiffView"/> and following; the colors (theme variables, light and
/// dark) are in the theme stylesheets.</para>
/// </remarks>
public partial class DiffView
{
    private readonly HashSet<int> _expanded = [];
    private readonly string _baseId = ElementIds.Next("diff");
    private List<Section> _sections = [];
    private List<Item> _items = [];
    private TextDiff _diff = TextDiff.Compare("", "");
    private DiffViewMode _mode;
    private DiffViewMode? _lastModeParameter;
    private (string? Old, string? New, DiffOptions? Options, TextDiff? Diff, int? Context)? _lastInputs;

    /// <summary>Original text (left column). <see langword="null"/> means empty.</summary>
    [Parameter] public string? OldText { get; set; }

    /// <summary>New text (right column). <see langword="null"/> means empty.</summary>
    [Parameter] public string? NewText { get; set; }

    /// <summary>
    /// Comparison already computed (<see cref="TextDiff.Compare(string?, string?, DiffOptions?)"/>); if given, the
    /// <see cref="OldText"/>, <see cref="NewText"/> and <see cref="Options"/> are ignored.
    /// </summary>
    [Parameter] public TextDiff? Diff { get; set; }

    /// <summary>Comparison options (ignore case or spaces, word-level differences).</summary>
    [Parameter] public DiffOptions? Options { get; set; }

    /// <summary>View: <see cref="DiffViewMode.SideBySide"/> (default) or <see cref="DiffViewMode.Unified"/>.</summary>
    [Parameter] public DiffViewMode Mode { get; set; }

    /// <summary>Raised when switching view with the buttons of <see cref="ShowModeSwitch"/> (<c>@bind-Mode</c>).</summary>
    [Parameter] public EventCallback<DiffViewMode> ModeChanged { get; set; }

    /// <summary>Shows the buttons to switch between side by side and unified in the top bar (not in Static SSR).</summary>
    [Parameter] public bool ShowModeSwitch { get; set; }

    /// <summary>
    /// Equal lines shown around each change (default 3); the rest is folded into a button that expands them.
    /// <see langword="null"/> shows all.
    /// </summary>
    [Parameter] public int? Context { get; set; } = 3;

    /// <summary>Shows the line numbers (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowLineNumbers { get; set; } = true;

    /// <summary>Shows the summary of added and removed lines in the top bar (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowStats { get; set; } = true;

    /// <summary>Shows the column headers (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowHeader { get; set; } = true;

    /// <summary>Title, author and date of the original; without a title, <see cref="Ph4TextKeys.DiffOldTitle"/>.</summary>
    [Parameter] public DiffVersion? OldVersion { get; set; }

    /// <summary>Title, author and date of the new text; without a title, <see cref="Ph4TextKeys.DiffNewTitle"/>.</summary>
    [Parameter] public DiffVersion? NewVersion { get; set; }

    /// <summary>Template for each column's header; without it, the title and below it the author, date and description.</summary>
    [Parameter] public RenderFragment<DiffHeaderContext>? HeaderTemplate { get; set; }

    /// <summary>Own content at the end of the top bar (e.g. the buttons to accept or reject a proposal).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Content when the texts are equal; without it, <see cref="Ph4TextKeys.DiffNoChanges"/>.</summary>
    [Parameter] public RenderFragment? NoChangesContent { get; set; }

    /// <summary>
    /// Paints only the visible rows with Blazor's <c>Virtualize</c>, inside a body with a maximum height (CSS variable
    /// <c>--p4b-diff-max-height</c>, 70vh by default). For files of thousands of lines with <see cref="Context"/> set to
    /// <see langword="null"/>. No effect in Static SSR.
    /// </summary>
    [Parameter] public bool Virtualize { get; set; }

    /// <summary>Estimated height of a row in pixels for <see cref="Virtualize"/> (default 24).</summary>
    [Parameter] public float ItemSize { get; set; } = 24;

    /// <summary>The comparison being shown.</summary>
    public TextDiff Result => _diff;

    private bool IsVirtualized => Virtualize && !IsStaticRendering;

    private bool ShowSwitch => ShowModeSwitch && !IsStaticRendering;

    private string RegionLabel => GetAdditionalAttribute("aria-label") as string ?? GetText(Ph4TextKeys.DiffLabel);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_lastModeParameter != Mode)
        {
            _lastModeParameter = Mode;
            _mode = Mode;
        }

        var inputs = (OldText, NewText, Options, Diff, Context);
        if (_lastInputs != inputs)
        {
            var sameDiff = _lastInputs is { } last && last.Old == OldText && last.New == NewText &&
                Equals(last.Options, Options) && ReferenceEquals(last.Diff, Diff);
            _lastInputs = inputs;
            if (!sameDiff)
            {
                _diff = Diff ?? TextDiff.Compare(OldText, NewText, Options);
            }

            _expanded.Clear();
            BuildSections();
        }

        BuildItems();
    }

    private async Task SetModeAsync(DiffViewMode mode)
    {
        if (_mode == mode)
        {
            return;
        }

        _mode = mode;
        BuildItems();
        await ModeChanged.InvokeAsync(mode);
    }

    private void ToggleGap(int id)
    {
        if (!_expanded.Remove(id))
        {
            _expanded.Add(id);
        }
        BuildItems();
    }

    private void BuildSections()
    {
        _sections = [];
        var blocks = _diff.Blocks;
        for (var b = 0; b < blocks.Count; b++)
        {
            var block = blocks[b];
            if (block.Kind == DiffBlockKind.Changed)
            {
                _sections.Add(new Section(b, block, 0, -1, Hidden: false));
                continue;
            }

            var length = block.OldLines.Count;
            var (head, hidden, tail) = DiffFolding.Fold(length, b > 0, b < blocks.Count - 1, Context);
            if (head > 0)
            {
                _sections.Add(new Section(b, block, 0, head, Hidden: false));
            }

            if (hidden > 0)
            {
                _sections.Add(new Section(b, block, head, hidden, Hidden: true));
            }

            if (tail > 0)
            {
                _sections.Add(new Section(b, block, length - tail, tail, Hidden: false));
            }
        }
    }

    private void BuildItems()
    {
        _items = [];
        if (!IsVirtualized)
        {
            return;
        }

        foreach (var section in _sections)
        {
            if (section.Hidden)
            {
                _items.Add(new Item(section, -1));
                if (!_expanded.Contains(section.Id))
                {
                    continue;
                }
            }

            var count = CountOf(section);
            for (var i = 0; i < count; i++)
            {
                _items.Add(new Item(section, i));
            }
        }
    }

    private int CountOf(Section section) => section.Count >= 0 ? section.Count
        : _mode == DiffViewMode.Unified ? section.Block.Lines.Count : section.Block.Rows.Count;

    private string GapId(Section section) => $"{_baseId}-gap-{section.Id}";

    private string? HiddenLabel(DiffCellKind kind) => kind switch
    {
        DiffCellKind.Deleted => GetText(Ph4TextKeys.DiffDeleted) + ": ",
        DiffCellKind.Inserted => GetText(Ph4TextKeys.DiffInserted) + ": ",
        _ => null,
    };

    private DiffHeaderContext HeaderContext(DiffColumn column) => column == DiffColumn.Old
        ? new DiffHeaderContext(column, OldVersion?.Title ?? GetText(Ph4TextKeys.DiffOldTitle), OldVersion)
        : new DiffHeaderContext(column, NewVersion?.Title ?? GetText(Ph4TextKeys.DiffNewTitle), NewVersion);

    private string? Meta(DiffVersion? version)
    {
        if (version is null)
        {
            return null;
        }

        var parts = new List<string>(2);
        if (!string.IsNullOrEmpty(version.Author))
        {
            parts.Add(version.Author);
        }

        if (version.Date is { } date)
        {
            parts.Add(date.ToString("g", Culture));
        }

        return parts.Count == 0 ? null : string.Join(" · ", parts);
    }

    // A row of the section (index within it).
    private void RenderRow(RenderTreeBuilder builder, Section section, int index)
    {
        var visuallyHidden = StyleProvider.VisuallyHidden();
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", StyleProvider.DiffRow());
        if (_mode == DiffViewMode.Unified)
        {
            var line = section.Block.Lines[section.Start + index];
            var kind = DiffMarkup.KindOf(line);
            builder.OpenRegion(2);
            if (ShowLineNumbers)
            {
                DiffMarkup.Number(builder, StyleProvider, kind, line.OldNumber);
                builder.OpenRegion(3);
                DiffMarkup.Number(builder, StyleProvider, kind, line.NewNumber);
                builder.CloseRegion();
            }
            builder.OpenRegion(4);
            DiffMarkup.Code(builder, StyleProvider, kind, line.Text, line.Segments, HiddenLabel(kind), visuallyHidden);
            builder.CloseRegion();
            builder.CloseRegion();
        }
        else
        {
            var row = section.Block.Rows[section.Start + index];
            RenderSide(builder, 5, row.Old, row.Old?.OldNumber, visuallyHidden);
            RenderSide(builder, 6, row.New, row.New?.NewNumber, visuallyHidden);
        }
        builder.CloseElement();
    }

    private void RenderSide(RenderTreeBuilder builder, int sequence, DiffLine? line, int? number, string visuallyHidden)
    {
        var kind = DiffMarkup.KindOf(line);
        builder.OpenRegion(sequence);
        if (ShowLineNumbers)
        {
            DiffMarkup.Number(builder, StyleProvider, kind, number);
        }
        builder.OpenRegion(1);
        DiffMarkup.Code(builder, StyleProvider, kind, line?.Text, line?.Segments, HiddenLabel(kind), visuallyHidden);
        builder.CloseRegion();
        builder.CloseRegion();
    }

    // View span: a whole changed block or a piece of an unchanged one (visible or folded).
    private readonly record struct Section(int Id, DiffBlock Block, int Start, int Count, bool Hidden);

    // Item of the virtualized list: a row (Index ≥ 0) or the button of a folded span (Index = -1).
    private readonly record struct Item(Section Section, int Index);
}
