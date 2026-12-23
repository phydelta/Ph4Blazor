namespace Phydelta.Ph4Blazor;

/// <summary>
/// Main menu of the application: sections (<see cref="NavMenuSection"/>) with hierarchical items
/// (<see cref="NavMenuItem"/>). It is received by <see cref="Ph4Layout"/> (the <c>Menu</c> parameter or a
/// <see cref="INavMenuProvider"/>) and rendered by the navbars.
/// </summary>
/// <remarks>Immutable and stateless: the same menu can be shared among users.</remarks>
public sealed class NavMenu
{
    /// <summary>Menu with no items.</summary>
    public static NavMenu Empty { get; } = new();

    /// <summary>Creates a menu with its sections.</summary>
    /// <param name="sections">Sections, in order.</param>
    public NavMenu(params IEnumerable<NavMenuSection> sections)
    {
        ArgumentNullException.ThrowIfNull(sections);
        Sections = [.. sections];
    }

    /// <summary>Creates a menu with a single section with no label.</summary>
    /// <param name="items">Items of the section.</param>
    public NavMenu(IReadOnlyList<NavMenuItem> items)
        : this(new NavMenuSection(items))
    {
    }

    /// <summary>Sections of the menu, in order.</summary>
    public IReadOnlyList<NavMenuSection> Sections { get; }

    /// <summary>All items in depth and in order (each group before its children).</summary>
    public IEnumerable<NavMenuItem> Descendants() => Sections.SelectMany(s => Flatten(s.Items));

    /// <summary>
    /// Path to the active item for a URL: its ancestor groups and, at the end, the item itself. Empty if
    /// none matches.
    /// </summary>
    /// <param name="currentUri">Current absolute URL (<c>NavigationManager.Uri</c>).</param>
    /// <param name="baseUri">
    /// Base URL of the application (<c>NavigationManager.BaseUri</c>), to resolve the relative <see cref="NavMenuItem.Href"/>
    /// relativos.
    /// </param>
    /// <remarks>
    /// An enabled item matches <see cref="NavMenuItem.Href"/> according to its <see cref="NavMenuItem.Match"/>
    /// (the query, the fragment, the trailing slash, and case are ignored). If several match, the one with the longest
    /// URL wins (the most specific: <c>orders/detail</c> before <c>orders</c>) and, on a tie, the first one.
    /// </remarks>
    public IReadOnlyList<NavMenuItem> FindActivePath(string currentUri, string baseUri)
    {
        ArgumentNullException.ThrowIfNull(currentUri);
        ArgumentNullException.ThrowIfNull(baseUri);

        var current = UrlMatcher.PathOf(currentUri);
        var root = new Uri(baseUri, UriKind.Absolute);
        NavMenuItem[]? best = null;
        var bestLength = -1;
        var path = new List<NavMenuItem>();

        foreach (var section in Sections)
        {
            Visit(section.Items);
        }

        return best ?? [];

        void Visit(IReadOnlyList<NavMenuItem> items)
        {
            foreach (var item in items)
            {
                path.Add(item);
                if (item.Href is not null && !item.Disabled)
                {
                    var target = UrlMatcher.PathOf(new Uri(root, item.Href).AbsoluteUri);
                    if (target.Length > bestLength && UrlMatcher.Matches(current, target, item.Match))
                    {
                        best = [.. path];
                        bestLength = target.Length;
                    }
                }

                Visit(item.Children);
                path.RemoveAt(path.Count - 1);
            }
        }
    }

    private static IEnumerable<NavMenuItem> Flatten(IReadOnlyList<NavMenuItem> items) =>
        items.SelectMany(i => Flatten(i.Children).Prepend(i));
}
