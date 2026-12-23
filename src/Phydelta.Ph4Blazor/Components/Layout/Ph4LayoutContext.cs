
namespace Phydelta.Ph4Blazor;

/// <summary>
/// State of the shell that <see cref="Ph4Layout"/> passes down in cascade to the navbars and the page: menu position,
/// the menu and its active route according to the current URL.
/// </summary>
/// <remarks>
/// Immutable: the layout creates a new one each time something changes (navigation, theme, menu), and the components that
/// receive it with <c>[CascadingParameter]</c> re-render.
/// </remarks>
public sealed class Ph4LayoutContext
{
    private readonly HashSet<NavMenuItem> _activeSet;

    private readonly Func<bool, Task>? _setVerticalNavOpen;

    private readonly Func<bool, Task>? _setTopNavOpen;

    internal Ph4LayoutContext(
        NavbarPosition position,
        NavMenu menu,
        IReadOnlyList<NavMenuItem> activePath,
        bool isVerticalNavOpen = false,
        Func<bool, Task>? setVerticalNavOpen = null,
        NavMenu? topMenu = null,
        IReadOnlyList<NavMenuItem>? topActivePath = null,
        bool isTopNavOpen = false,
        Func<bool, Task>? setTopNavOpen = null)
    {
        _setVerticalNavOpen = setVerticalNavOpen;
        _setTopNavOpen = setTopNavOpen;
        IsVerticalNavOpen = isVerticalNavOpen;
        IsTopNavOpen = isTopNavOpen;
        Position = position;
        Menu = menu;
        ActivePath = activePath;
        TopMenu = topMenu ?? menu;
        TopActivePath = topActivePath ?? (ReferenceEquals(TopMenu, menu) ? activePath : []);
        _activeSet = new HashSet<NavMenuItem>(activePath, ReferenceEqualityComparer.Instance);
        _activeSet.UnionWith(TopActivePath);
    }

    /// <summary>Effective position of the main menu.</summary>
    public NavbarPosition Position { get; }

    /// <summary>
    /// Whether the position includes a side menu (<see cref="NavbarPosition.Vertical"/> and <see cref="NavbarPosition.Combo"/>).
    /// </summary>
    public bool HasVerticalNavbar => Position is NavbarPosition.Vertical or NavbarPosition.Combo;

    /// <summary>
    /// Id of the collapsible panel of the side menu on small screens (the <c>aria-controls</c> of the
    /// <see cref="NavbarToggler"/>): <c>navbarVerticalCollapse</c>.
    /// </summary>
    public string VerticalNavCollapseId => "navbarVerticalCollapse";

    /// <summary>
    /// Whether the side menu is expanded on small screens (below the navbar's breakpoint). It is opened and closed by the
    /// <see cref="NavbarToggler"/> of the top bar, and closes by itself when navigating.
    /// </summary>
    public bool IsVerticalNavOpen { get; }

    /// <summary>Opens or closes the side menu on small screens (requires interactivity).</summary>
    public Task SetVerticalNavOpenAsync(bool open) => _setVerticalNavOpen?.Invoke(open) ?? Task.CompletedTask;

    /// <summary>
    /// Id of the collapsible panel of the top menu on small screens (the <c>aria-controls</c> of the
    /// <see cref="NavbarToggler"/> in the horizontal and dual positions): <c>navbarTopCollapse</c>.
    /// </summary>
    public string TopNavCollapseId => "navbarTopCollapse";

    /// <summary>
    /// Whether the top menu is expanded on small screens (horizontal and dual positions). It is opened and closed by the
    /// <see cref="NavbarToggler"/> and closes by itself when navigating.
    /// </summary>
    public bool IsTopNavOpen { get; }

    /// <summary>Opens or closes the top menu on small screens (requires interactivity).</summary>
    public Task SetTopNavOpenAsync(bool open) => _setTopNavOpen?.Invoke(open) ?? Task.CompletedTask;

    /// <summary>Main menu (empty if there is none).</summary>
    public NavMenu Menu { get; }

    /// <summary>
    /// Menu of the top navbar (<see cref="NavbarTopMenu"/>) in the horizontal, combo and dual positions: the
    /// <see cref="Ph4Layout.TopMenu"/> of the layout or, if not given, the same <see cref="Menu"/>.
    /// </summary>
    public NavMenu TopMenu { get; }

    /// <summary>
    /// Active route of <see cref="TopMenu"/> (the same as <see cref="ActivePath"/> if the two menus are the same).
    /// </summary>
    public IReadOnlyList<NavMenuItem> TopActivePath { get; }

    /// <summary>
    /// Ancestor groups of the active item and, at the end, the item itself (<see cref="NavMenu.FindActivePath"/>).
    /// Empty if the URL does not match any item.
    /// </summary>
    public IReadOnlyList<NavMenuItem> ActivePath { get; }

    /// <summary>Active item, or <see langword="null"/>.</summary>
    public NavMenuItem? ActiveItem => ActivePath.Count > 0 ? ActivePath[^1] : null;

    /// <summary>Whether the item is the active one (of <see cref="Menu"/> or of <see cref="TopMenu"/>).</summary>
    public bool IsActive(NavMenuItem item) =>
        ReferenceEquals(item, ActiveItem) || (TopActivePath.Count > 0 && ReferenceEquals(item, TopActivePath[^1]));

    /// <summary>
    /// Whether the item is the active one or one of its ancestors (in <see cref="Menu"/> or in <see cref="TopMenu"/>): groups for which this is <see langword="true"/> are
    /// shown expanded and marked.
    /// </summary>
    public bool IsInActivePath(NavMenuItem item) => _activeSet.Contains(item);
}
