using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Index of the headings of a document (a <see cref="Prose"/>, a documentation page): a list nested by levels of links to each
/// section, which marks the section being viewed with a <see cref="Scrollspy"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;div class="row"&gt;
///   &lt;div class="col-lg-9"&gt;&lt;Prose Html="@html" /&gt;&lt;/div&gt;
///   &lt;div class="col-lg-3"&gt;
///     &lt;TableOfContents Entries="@TocEntries.FromHtml(html)" Sticky="true" Offset="80" Smooth="true"
///                      @bind-ActiveSection="section" /&gt;
///   &lt;/div&gt;
/// &lt;/div&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The entries (<see cref="Entries"/>) are written by hand or taken from HTML generated with
/// <see cref="TocEntries.FromHtml(string)"/>. Only those of the levels from <see cref="MinLevel"/> to
/// <see cref="MaxLevel"/> are shown (by default, <c>h2</c> and <c>h3</c>); each hangs from the previous one of a lower level, so
/// a level jump (<c>h2</c> → <c>h4</c>) only nests one step. With fewer than <see cref="MinEntries"/> entries nothing is
/// rendered.</para>
/// <para>Markup: a <c>&lt;nav&gt;</c> with <c>aria-label</c> (<see cref="AriaLabel"/>, or the localized text
/// <see cref="Ph4TextKeys.TableOfContentsLabel"/>), an optional title (<see cref="Title"/>), and nested
/// <c>&lt;ul&gt;</c> lists of <c>#id</c> links. The link of the active section has the active class and
/// <c>aria-current="true"</c>. Classes from <see cref="Styling.IStyleProvider.TableOfContents"/> and
/// <c>TableOfContents*</c>; the rules are in the theme style sheets. With <see cref="Sticky"/> the index stays fixed
/// when scrolling (for a side panel) and, if it is taller than the window, it scrolls on its own; the distance to the top edge
/// is changed with the CSS variable <c>--p4b-toc-sticky-top</c>.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): marking the active section while scrolling requires
/// interactivity (the internal <see cref="Scrollspy"/>, with <c>IntersectionObserver</c>). In <b>Static SSR</b> and in
/// <b>prerendering</b> it is a list of normal anchors that lead to each section, without highlighting (except the one in
/// <see cref="ActiveSection"/>, if given) and without JavaScript.</para>
/// </remarks>
public partial class TableOfContents
{
    private IReadOnlyList<TocNode> _tree = [];
    private int _count;

    /// <summary>Headings of the document, in order (from <see cref="TocEntries.FromHtml(string)"/> or by hand).</summary>
    [Parameter, EditorRequired] public IReadOnlyList<TocEntry> Entries { get; set; } = default!;

    /// <summary>Minimum heading level shown, from 1 to 6. Default 2 (<c>h2</c>).</summary>
    [Parameter] public int MinLevel { get; set; } = 2;

    /// <summary>Maximum heading level shown, from <see cref="MinLevel"/> to 6. Default 3 (<c>h3</c>).</summary>
    [Parameter] public int MaxLevel { get; set; } = 3;

    /// <summary>
    /// Minimum number of entries (of the levels shown) to paint the index; with fewer, nothing is painted. Default 2.
    /// </summary>
    [Parameter] public int MinEntries { get; set; } = 2;

    /// <summary>Id of the active section (without <c>#</c>), or none. Supports <c>@bind-ActiveSection</c>.</summary>
    [Parameter] public string? ActiveSection { get; set; }

    /// <summary>
    /// Fires when the active section changes through scrolling (with <see langword="null"/> if there is none). Requires
    /// interactivity.
    /// </summary>
    [Parameter] public EventCallback<string?> ActiveSectionChanged { get; set; }

    /// <summary>
    /// Distance in px from the top edge (of the window or the container) at which a section counts as reached: the height of a
    /// fixed header (<see cref="Scrollspy.Offset"/>). Default 0.
    /// </summary>
    [Parameter] public int Offset { get; set; }

    /// <summary>Smooth scrolling when pressing the links (<see cref="Scrollspy.Smooth"/>).</summary>
    [Parameter] public bool Smooth { get; set; }

    /// <summary>
    /// Id of the element that scrolls with the document (<see cref="Scrollspy.ContainerId"/>), or
    /// <see langword="null"/> for the window (default).
    /// </summary>
    [Parameter] public string? ContainerId { get; set; }

    /// <summary>Fixed variant (<c>position: sticky</c>) for side panels.</summary>
    [Parameter] public bool Sticky { get; set; }

    /// <summary>Visible title above the list ("On this page" (es: "En esta página")), or none (default).</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>
    /// Accessible name of the <c>&lt;nav&gt;</c>. Without a value, the localized text
    /// (<see cref="Ph4TextKeys.TableOfContentsLabel"/>).
    /// </summary>
    [Parameter] public string? AriaLabel { get; set; }

    private bool Visible => _count > 0 && _count >= MinEntries;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (MinLevel is < 1 or > 6 || MaxLevel is < 1 or > 6 || MaxLevel < MinLevel)
        {
            throw new InvalidOperationException(
                $"{nameof(TableOfContents)}: {nameof(MinLevel)} and {nameof(MaxLevel)} must be between 1 and 6, with " +
                $"{nameof(MinLevel)} ≤ {nameof(MaxLevel)} (they are {MinLevel} and {MaxLevel}).");
        }

        var entries = (Entries ?? [])
            .Where(e => e is not null && !string.IsNullOrEmpty(e.Id) && e.Level >= MinLevel && e.Level <= MaxLevel)
            .ToArray();
        _count = entries.Length;
        _tree = BuildTree(entries);
    }

    // Each entry hangs under the last preceding one with a lower level than its own.
    internal static IReadOnlyList<TocNode> BuildTree(IEnumerable<TocEntry> entries)
    {
        var roots = new List<TocNode>();
        var stack = new Stack<TocNode>();
        foreach (var entry in entries)
        {
            while (stack.Count > 0 && stack.Peek().Entry.Level >= entry.Level)
            {
                stack.Pop();
            }

            var node = new TocNode(entry, []);
            (stack.Count == 0 ? roots : stack.Peek().Children).Add(node);
            stack.Push(node);
        }
        return roots;
    }

    // TocLink is internal: Razor does not find it as a component, so it is opened by hand.
    private static RenderFragment RenderLink(TocEntry entry) => builder =>
    {
        builder.OpenComponent<TocLink>(0);
        builder.AddComponentParameter(1, nameof(TocLink.Section), entry.Id);
        builder.AddComponentParameter(2, nameof(TocLink.Text), entry.Text);
        builder.CloseComponent();
    };

    internal sealed record TocNode(TocEntry Entry, List<TocNode> Children);
}
