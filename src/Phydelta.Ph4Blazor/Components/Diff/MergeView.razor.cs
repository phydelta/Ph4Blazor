using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Phydelta.Ph4Blazor.Diffing;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Three-way merge: the common base and two versions that branch from it, in three columns. Changes made on only one
/// side are taken automatically; blocks that both sides changed differently are marked as a conflict and, for each
/// one, you choose the base, one side or both. Exposes the merged text (<c>@bind-Value</c>) and whether all are resolved
/// (<c>@bind-AllResolved</c>). The calculation is in C# (<see cref="TextMerge"/>), without JavaScript.
/// </summary>
/// <example>
/// <code>
/// &lt;MergeView BaseText="@base" LeftText="@current" RightText="@mine" @bind-Value="merged" @bind-AllResolved="ready"
///            LeftVersion="@(new DiffVersion { Title = "Current", Author = "Ana" })"
///            RightVersion="@(new DiffVersion { Title = "Yours" })" /&gt;
/// &lt;Button Disabled="@(!ready)" OnClick="Save"&gt;Save&lt;/Button&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Use cases: concurrent change on save (the base, the version saved by someone else, and yours) and conflict resolution
/// between two proposals (common, A and B). Choices can be read and set with <c>@bind-Resolutions</c>
/// (by <see cref="MergeChunk.ConflictIndex"/>). Choosing the option already marked undoes it.</para>
/// <para><see cref="Value"/> is the merged text with the choices made; unresolved conflicts are shown with markers
/// <c>&lt;&lt;&lt;&lt;&lt;&lt;&lt;</c>/<c>=======</c>/<c>&gt;&gt;&gt;&gt;&gt;&gt;&gt;</c> (with the column titles).
/// <see cref="ValueChanged"/> and <see cref="AllResolvedChanged"/> are raised when choosing and also when the texts change,
/// if the bound value does not match.</para>
/// <para>Accessibility: named region, each conflict bar as a named group ("Conflict 1 of 3" (es: "Conflicto 1 de 3")), buttons with
/// <c>aria-pressed</c>, merge status in <c>role="status"</c> and, as in <see cref="DiffView"/>, visible marks
/// and hidden text on each changed line (not only color).</para>
/// <para>Render modes: <b>requires interactivity to choose</b>. In Static SSR it paints the three columns, the
/// conflicts and the result with the choices of <see cref="Resolutions"/>, with the buttons disabled and the
/// folded runs as <c>&lt;details&gt;</c>. During prerendering the markup is the interactive one.</para>
/// </remarks>
public partial class MergeView
{
    private readonly Dictionary<int, MergeChoice> _choices = [];
    private readonly HashSet<int> _expanded = [];
    private readonly string _baseId = ElementIds.Next("merge");
    private List<Section> _sections = [];
    private TextMerge _merge = TextMerge.Compute("", "", "");
    private string _text = "";
    private (string? Base, string? Left, string? Right, DiffOptions? Options, TextMerge? Merge, int? Context)? _lastInputs;
    private IReadOnlyDictionary<int, MergeChoice>? _lastResolutions;

    /// <summary>Common version both sides start from. <see langword="null"/> means empty.</summary>
    [Parameter] public string? BaseText { get; set; }

    /// <summary>Version of the left side (e.g. the one saved by someone else, "A").</summary>
    [Parameter] public string? LeftText { get; set; }

    /// <summary>Version of the right side (e.g. yours, "B").</summary>
    [Parameter] public string? RightText { get; set; }

    /// <summary>Merge already computed (<see cref="TextMerge.Compute(string?, string?, string?, DiffOptions?)"/>); if given, the texts are ignored.</summary>
    [Parameter] public TextMerge? Merge { get; set; }

    /// <summary>Comparison options.</summary>
    [Parameter] public DiffOptions? Options { get; set; }

    /// <summary>Merged text (<c>@bind-Value</c>); the component calculates it, it does not read it.</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>Raised with the merged text when choosing and when the texts change.</summary>
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    /// <summary>Choice for each conflict by <see cref="MergeChunk.ConflictIndex"/> (<c>@bind-Resolutions</c>).</summary>
    [Parameter] public IReadOnlyDictionary<int, MergeChoice>? Resolutions { get; set; }

    /// <summary>Raised with the choices (a copy) when choosing.</summary>
    [Parameter] public EventCallback<IReadOnlyDictionary<int, MergeChoice>> ResolutionsChanged { get; set; }

    /// <summary>Whether all conflicts are resolved (<c>@bind-AllResolved</c>); the component calculates it, it does not read it.</summary>
    [Parameter] public bool AllResolved { get; set; }

    /// <summary>Raised when whether all conflicts are resolved changes.</summary>
    [Parameter] public EventCallback<bool> AllResolvedChanged { get; set; }

    /// <summary>Raised when choosing in a conflict: the chunk and the choice (<see langword="null"/> if undone).</summary>
    [Parameter] public EventCallback<MergeConflictChoice> OnChoose { get; set; }

    /// <summary>Title, author and date of the base; without a title, <see cref="Ph4TextKeys.MergeBaseTitle"/>.</summary>
    [Parameter] public DiffVersion? BaseVersion { get; set; }

    /// <summary>Title, author and date of the left side; without a title, <see cref="Ph4TextKeys.MergeLeftTitle"/>.</summary>
    [Parameter] public DiffVersion? LeftVersion { get; set; }

    /// <summary>Title, author and date of the right side; without a title, <see cref="Ph4TextKeys.MergeRightTitle"/>.</summary>
    [Parameter] public DiffVersion? RightVersion { get; set; }

    /// <summary>Template for each column's header; without it, the title and below it the author, date and description.</summary>
    [Parameter] public RenderFragment<DiffHeaderContext>? HeaderTemplate { get; set; }

    /// <summary>Shows the column headers (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowHeader { get; set; } = true;

    /// <summary>Own content at the end of the top bar (e.g. the save button).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Equal lines shown around each change (default 3); <see langword="null"/> shows all.</summary>
    [Parameter] public int? Context { get; set; } = 3;

    /// <summary>Shows the line numbers of each column (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowLineNumbers { get; set; } = true;

    /// <summary>Shows the merged text below (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowResult { get; set; } = true;

    /// <summary>Offers to keep both sides (left and then right) in each conflict (default <see langword="true"/>).</summary>
    [Parameter] public bool AllowBoth { get; set; } = true;

    /// <summary>Offers to go back to the base (discard both changes) in each conflict (default <see langword="false"/>).</summary>
    [Parameter] public bool AllowBase { get; set; }

    /// <summary>The merge being shown.</summary>
    public TextMerge Result => _merge;

    /// <summary>Current choices by <see cref="MergeChunk.ConflictIndex"/>.</summary>
    public IReadOnlyDictionary<int, MergeChoice> Choices => _choices;

    /// <summary>Merged text with the current choices.</summary>
    public string Text => _text;

    private bool IsResolved => _merge.IsResolved(_choices);

    private string RegionLabel => GetAdditionalAttribute("aria-label") as string ?? GetText(Ph4TextKeys.MergeLabel);

    private string BaseTitle => BaseVersion?.Title ?? GetText(Ph4TextKeys.MergeBaseTitle);

    private string LeftTitle => LeftVersion?.Title ?? GetText(Ph4TextKeys.MergeLeftTitle);

    private string RightTitle => RightVersion?.Title ?? GetText(Ph4TextKeys.MergeRightTitle);

    private string StatusText =>
        !_merge.HasConflicts ? GetText(Ph4TextKeys.MergeNoConflicts)
        : IsResolved ? GetText(Ph4TextKeys.MergeResolved)
        : Unresolved == 1 ? GetText(Ph4TextKeys.MergeUnresolvedOne)
        : FormatText(Ph4TextKeys.MergeUnresolved, Unresolved);

    private int Unresolved => _merge.Conflicts.Count(c => !_choices.ContainsKey(c.ConflictIndex));

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        var inputs = (BaseText, LeftText, RightText, Options, Merge, Context);
        var changed = false;
        if (_lastInputs != inputs)
        {
            var sameMerge = _lastInputs is { } last && last.Base == BaseText && last.Left == LeftText &&
                last.Right == RightText && Equals(last.Options, Options) && ReferenceEquals(last.Merge, Merge);
            _lastInputs = inputs;
            if (!sameMerge)
            {
                _merge = Merge ?? TextMerge.Compute(BaseText, LeftText, RightText, Options);
                _choices.Clear();
                _lastResolutions = null;
                changed = true;
            }

            _expanded.Clear();
            BuildSections();
        }

        if (!ReferenceEquals(_lastResolutions, Resolutions))
        {
            _lastResolutions = Resolutions;
            _choices.Clear();
            foreach (var (index, choice) in Resolutions ?? new Dictionary<int, MergeChoice>())
            {
                if (index >= 0 && index < _merge.Conflicts.Count)
                {
                    _choices[index] = choice;
                }
            }
            changed = true;
        }

        if (changed)
        {
            _text = _merge.GetText(_choices, LeftTitle, RightTitle);
            if (ValueChanged.HasDelegate && !string.Equals(_text, Value, StringComparison.Ordinal))
            {
                await ValueChanged.InvokeAsync(_text);
            }

            if (AllResolvedChanged.HasDelegate && AllResolved != IsResolved)
            {
                await AllResolvedChanged.InvokeAsync(IsResolved);
            }
        }
    }

    private async Task ChooseAsync(MergeChunk chunk, MergeChoice choice)
    {
        var wasResolved = IsResolved;
        MergeChoice? chosen = choice;
        if (_choices.TryGetValue(chunk.ConflictIndex, out var current) && current == choice)
        {
            _choices.Remove(chunk.ConflictIndex);
            chosen = null;
        }
        else
        {
            _choices[chunk.ConflictIndex] = choice;
        }

        _text = _merge.GetText(_choices, LeftTitle, RightTitle);
        var copy = new Dictionary<int, MergeChoice>(_choices);
        if (ResolutionsChanged.HasDelegate)
        {
            // With @bind-Resolutions the parent returns this copy: it is not an external change.
            _lastResolutions = copy;
        }

        await OnChoose.InvokeAsync(new MergeConflictChoice(chunk, chosen));
        await ResolutionsChanged.InvokeAsync(copy);
        await ValueChanged.InvokeAsync(_text);
        if (wasResolved != IsResolved)
        {
            await AllResolvedChanged.InvokeAsync(IsResolved);
        }
    }

    private void ToggleGap(int id)
    {
        if (!_expanded.Remove(id))
        {
            _expanded.Add(id);
        }
    }

    private void BuildSections()
    {
        _sections = [];
        var chunks = _merge.Chunks;
        for (var c = 0; c < chunks.Count; c++)
        {
            var chunk = chunks[c];
            if (chunk.Kind != MergeChunkKind.Unchanged)
            {
                _sections.Add(new Section(c, chunk, 0, RowCount(chunk), Hidden: false));
                continue;
            }

            var length = chunk.BaseLines.Count;
            var (head, hidden, tail) = DiffFolding.Fold(length, c > 0, c < chunks.Count - 1, Context);
            if (head > 0)
            {
                _sections.Add(new Section(c, chunk, 0, head, Hidden: false));
            }

            if (hidden > 0)
            {
                _sections.Add(new Section(c, chunk, head, hidden, Hidden: true));
            }

            if (tail > 0)
            {
                _sections.Add(new Section(c, chunk, length - tail, tail, Hidden: false));
            }
        }
    }

    private static int RowCount(MergeChunk chunk) =>
        Math.Max(chunk.BaseLines.Count, Math.Max(chunk.LeftLines.Count, chunk.RightLines.Count));

    private string GapId(Section section) => $"{_baseId}-gap-{section.Id}";

    private string ConflictLabelId(MergeChunk chunk) => $"{_baseId}-conflict-{chunk.ConflictIndex}";

    private string ResultTitleId => $"{_baseId}-result";

    private DiffHeaderContext HeaderContext(DiffColumn column) => column switch
    {
        DiffColumn.Base => new DiffHeaderContext(column, BaseTitle, BaseVersion),
        DiffColumn.Left => new DiffHeaderContext(column, LeftTitle, LeftVersion),
        _ => new DiffHeaderContext(column, RightTitle, RightVersion),
    };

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

    // State of the cells of a column in a span.
    private DiffCellKind KindOf(MergeChunk chunk, DiffColumn column)
    {
        switch (chunk.Kind)
        {
            case MergeChunkKind.Unchanged:
                return DiffCellKind.Unchanged;
            case MergeChunkKind.Conflict:
                if (!_choices.TryGetValue(chunk.ConflictIndex, out var choice))
                {
                    return DiffCellKind.Conflict;
                }

                var taken = choice switch
                {
                    MergeChoice.Base => column == DiffColumn.Base,
                    MergeChoice.Left => column == DiffColumn.Left,
                    MergeChoice.Right => column == DiffColumn.Right,
                    _ => column != DiffColumn.Base,
                };
                return taken ? DiffCellKind.Inserted : DiffCellKind.Discarded;
            default:
                if (column == DiffColumn.Base)
                {
                    return DiffCellKind.Deleted;
                }

                var changed = chunk.Kind == MergeChunkKind.BothChangedSame ||
                    (column == DiffColumn.Left) == (chunk.Kind == MergeChunkKind.LeftChanged);
                return changed ? DiffCellKind.Inserted : DiffCellKind.Unchanged;
        }
    }

    private string? HiddenLabel(DiffCellKind kind) => kind switch
    {
        DiffCellKind.Deleted => GetText(Ph4TextKeys.DiffDeleted) + ": ",
        DiffCellKind.Inserted => GetText(Ph4TextKeys.DiffInserted) + ": ",
        DiffCellKind.Conflict => GetText(Ph4TextKeys.MergeInConflict) + ": ",
        DiffCellKind.Discarded => GetText(Ph4TextKeys.MergeDiscarded) + ": ",
        _ => null,
    };

    private void RenderRow(RenderTreeBuilder builder, Section section, int index)
    {
        var chunk = section.Chunk;
        var row = section.Start + index;
        var visuallyHidden = StyleProvider.VisuallyHidden();
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", StyleProvider.DiffRow());
        RenderCell(builder, 2, chunk, DiffColumn.Base, chunk.BaseLines, chunk.BaseStart, row, visuallyHidden);
        RenderCell(builder, 3, chunk, DiffColumn.Left, chunk.LeftLines, chunk.LeftStart, row, visuallyHidden);
        RenderCell(builder, 4, chunk, DiffColumn.Right, chunk.RightLines, chunk.RightStart, row, visuallyHidden);
        builder.CloseElement();
    }

    private void RenderCell(RenderTreeBuilder builder, int sequence, MergeChunk chunk, DiffColumn column,
        IReadOnlyList<string> lines, int start, int row, string visuallyHidden)
    {
        var exists = row < lines.Count;
        var kind = exists ? KindOf(chunk, column) : DiffCellKind.Empty;
        builder.OpenRegion(sequence);
        if (ShowLineNumbers)
        {
            DiffMarkup.Number(builder, StyleProvider, kind, exists ? start + row + 1 : null);
        }
        builder.OpenRegion(1);
        DiffMarkup.Code(builder, StyleProvider, kind, exists ? lines[row] : null, null, HiddenLabel(kind), visuallyHidden);
        builder.CloseRegion();
        builder.CloseRegion();
    }

    // View span: a whole changed span or a piece of an unchanged one (visible or folded).
    private readonly record struct Section(int Id, MergeChunk Chunk, int Start, int Count, bool Hidden);
}

/// <summary>Argument of <see cref="MergeView.OnChoose"/>: the conflict and the choice (<see langword="null"/> if undone).</summary>
/// <param name="Chunk">Conflicting chunk.</param>
/// <param name="Choice">Choice, or <see langword="null"/> if undone and unresolved again.</param>
public sealed record MergeConflictChoice(MergeChunk Chunk, MergeChoice? Choice);
