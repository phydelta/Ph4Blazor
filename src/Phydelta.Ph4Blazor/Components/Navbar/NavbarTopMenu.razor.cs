using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Horizontal menu of the top navbar: it paints a
/// <see cref="NavMenu"/> as first-level dropdowns with nested submenus, <i>mega menu</i> and a "More" dropdown
/// with the items that do not fit. It is used by <see cref="NavbarTop"/> (and <see cref="NavbarVertical"/> in the
/// combo position); it can also be placed on its own inside a custom navbar.
/// </summary>
/// <remarks>
/// <para><b>Structure</b>: each labeled section is a first-level dropdown with its items (with the
/// <see cref="NavMenuSection.Icon"/> in front); the items of a section without a label go directly in the bar
/// (links or dropdowns). Nested groups are submenus that open to the side (or below, below the breakpoint of the
/// navbar). With <see cref="NavMenuSection.MegaMenu"/> (or <see cref="NavMenuItem.MegaMenu"/> in a first-level group)
/// the dropdown is a <i>mega menu</i>: one column per group with its title and all its links.</para>
/// <para><b>"More"</b> (<see cref="ShowMore"/>, the equivalent of <c>responsiveNavItems.js</c>): when the bar is in
/// horizontal and the items do not fit, the theme script hides the last ones and shows them in a dropdown
/// <see cref="MoreText"/> at the end. It is recalculated when the navbar is resized.</para>
/// <para><b>Behavior</b> (the <see cref="ThemeInitScript"/> script, in <b>all</b> render modes:
/// the menu is markup only and works the same in Static SSR, in prerendering and with interactivity): clicking a
/// dropdown opens it and closes the others at the same level; with <see cref="OpenOnHover"/> the first-level ones open
/// also on hover when the bar is horizontal; clicking outside, clicking
/// a link or Escape close them (Escape returns focus to the button). Without <see cref="ThemeInitScript"/> on the page,
/// the dropdowns do not open.</para>
/// <para>Accessibility: WAI-ARIA <i>disclosure</i> navigation pattern: each dropdown is a
/// <c>&lt;button&gt;</c> with <c>aria-expanded</c> and <c>aria-controls</c>; current link with
/// <c>aria-current="page"</c>; disabled items without <c>href</c> and with <c>aria-disabled</c>. Closed menus
/// are not visible, so the tab key only goes through what is shown.</para>
/// <para>Active route: that of the <see cref="Ph4LayoutContext"/> (<see cref="Ph4LayoutContext.IsActive"/>), so
/// with a <see cref="Menu"/> of its own that is not the layout's, no link is marked.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;ul&gt;</c>.</para>
/// </remarks>
public partial class NavbarTopMenu
{
    private const string DefaultIdPrefix = "navbarTopMenu";

    private readonly Dictionary<object, int> _groupIndexes = new(ReferenceEqualityComparer.Instance);
    private List<Entry> _entries = [];
    private NavMenu? _indexedMenu;
    private string? _indexedPrefix;

    [CascadingParameter] private Ph4LayoutContext? Layout { get; set; }

    /// <summary>
    /// Menu to paint. If not given, the top menu of the containing <see cref="Ph4Layout"/>
    /// (<see cref="Ph4LayoutContext.TopMenu"/>).
    /// </summary>
    [Parameter] public NavMenu? Menu { get; set; }

    /// <summary>
    /// Prefix of the dropdown ids (default <c>navbarTopMenu</c>). Change it if there are two menus on the
    /// same page.
    /// </summary>
    [Parameter] public string? IdPrefix { get; set; }

    /// <summary>Whether the first-level dropdowns open on hover when the bar is horizontal (default, yes).</summary>
    [Parameter] public bool OpenOnHover { get; set; } = true;

    /// <summary>Whether it groups the items that do not fit into a "More" dropdown (default, yes).</summary>
    [Parameter] public bool ShowMore { get; set; } = true;

    /// <summary>Text of the dropdown with the items that do not fit. Without a value, the localized text (<see cref="Ph4TextKeys.More"/>).</summary>
    [Parameter] public string? MoreText { get; set; }

    private NavMenu EffectiveMenu => Menu ?? Layout?.TopMenu ?? NavMenu.Empty;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        var menu = EffectiveMenu;
        if (ReferenceEquals(menu, _indexedMenu) && _indexedPrefix == IdPrefix)
        {
            return;
        }

        _indexedMenu = menu;
        _indexedPrefix = IdPrefix;
        _groupIndexes.Clear();
        _entries = [];
        foreach (var section in menu.Sections)
        {
            if (section.Label is not null)
            {
                _entries.Add(new Entry(section, section.Label, section.Icon, null, section.Items, section.MegaMenu));
            }
            else
            {
                _entries.AddRange(section.Items.Select(item =>
                    new Entry(item, item.Title, item.Icon, item, item.Children, item.MegaMenu)));
            }
        }

        var index = 0;
        foreach (var entry in _entries.Where(e => e.IsGroup))
        {
            _groupIndexes[entry.Key] = index++;
            foreach (var group in entry.Children.SelectMany(Groups))
            {
                _groupIndexes.TryAdd(group, index++);
            }
        }
    }

    private bool IsActive(NavMenuItem item) => Layout?.IsActive(item) ?? false;

    private string MenuId(object key, bool more) =>
        $"{IdPrefix ?? DefaultIdPrefix}-{(more ? "m" : "d")}{(_groupIndexes.TryGetValue(key, out var i) ? i : 0)}";

    private static IEnumerable<NavMenuItem> Groups(NavMenuItem item) =>
        item.HasChildren ? item.Children.SelectMany(Groups).Prepend(item) : [];

    private static IEnumerable<NavMenuItem> Leaves(NavMenuItem item) =>
        item.HasChildren ? item.Children.SelectMany(Leaves) : [item];

    /// <summary>
    /// Groups of the <i>mega menu</i> split into columns (at most <see cref="MegaMenuMaxColumns"/>), in order and with
    /// a similar number of links in each one. Loose links form a first group with the title of the
    /// dropdown.
    /// </summary>
    internal static List<List<MegaMenuGroup>> MegaMenuColumns(string title, IReadOnlyList<NavMenuItem> children)
    {
        var groups = new List<MegaMenuGroup>();
        var loose = children.Where(c => !c.HasChildren).ToList();
        if (loose.Count > 0)
        {
            groups.Add(new MegaMenuGroup(title, null, loose));
        }

        groups.AddRange(children.Where(c => c.HasChildren)
            .Select(g => new MegaMenuGroup(g.Title, g.Icon, Leaves(g).ToList())));

        var columns = new List<List<MegaMenuGroup>>();
        var target = (int)Math.Ceiling(groups.Sum(g => g.Links.Count + 1) / (double)Math.Min(MegaMenuMaxColumns, Math.Max(1, groups.Count)));
        var size = 0;
        for (var i = 0; i < groups.Count; i++)
        {
            var weight = groups[i].Links.Count + 1;
            var groupsLeft = groups.Count - i;
            var columnsLeft = MegaMenuMaxColumns - columns.Count;
            if (columns.Count == 0 || (size + weight > target && columnsLeft > 0) || groupsLeft <= columnsLeft - 1)
            {
                columns.Add([]);
                size = 0;
            }

            columns[^1].Add(groups[i]);
            size += weight;
        }

        return columns;
    }

    private const int MegaMenuMaxColumns = 3;

    /// <summary>Group of one column of the <i>mega menu</i>: title, icon and links.</summary>
    internal sealed record MegaMenuGroup(string Title, RenderFragment? Icon, IReadOnlyList<NavMenuItem> Links);

    /// <summary>First-level item: a labeled section or an item of a section without a label.</summary>
    private sealed record Entry(
        object Key,
        string Title,
        RenderFragment? Icon,
        NavMenuItem? Item,
        IReadOnlyList<NavMenuItem> Children,
        bool MegaMenu)
    {
        public bool IsGroup => Item is null || Item.HasChildren;

        public bool Disabled => Item?.Disabled == true;
    }
}
