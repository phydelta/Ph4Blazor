using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Side menu: paints the <see cref="NavMenu"/> of the
/// <see cref="Ph4Layout"/> with its sections, collapsible groups (down to the level the menu has) and the button
/// to collapse. It goes in the <c>VerticalNav</c> parameter of the layout.
/// </summary>
/// <remarks>
/// <para><b>Groups</b>: each group is a button with <c>aria-expanded</c>/<c>aria-controls</c>. Those of the active route
/// come out expanded (and expand when navigating). The first-level ones behave like an accordion (opening one closes
/// the others); the nested ones do not.</para>
/// <para><b>Collapsed</b>: the button in the footer changes <see cref="ThemeSettings.IsNavbarVerticalCollapsed"/> (it is saved
/// with the theme, also in the cookie). Collapsed, the menu only shows the icons and the theme expands each group into
/// a floating panel on hover (CSS only).</para>
/// <para><b>Small screens</b>: below <see cref="Breakpoint"/> the menu is a collapsible panel
/// (<c>id="navbarVerticalCollapse"</c>) that the <see cref="NavbarToggler"/> of the top bar opens and closes when
/// navigating.</para>
/// <para><b>Combo</b>: in <see cref="NavbarPosition.Combo"/> and below the breakpoint it adds at the end a copy
/// of the top menu (<see cref="NavbarTopMenu"/>), which the <see cref="NavbarTop"/> hides at that size
/// (<see cref="ShowComboMenu"/>).</para>
/// <para><b>Appearance</b>: <see cref="Appearance"/> or, if not given, <see cref="ThemeSettings.NavbarVerticalStyle"/>;
/// <see cref="NavbarAppearance.Darker"/> sets <c>data-navbar-appearance="darker"</c>, which the theme interprets.</para>
/// <para><b>Render modes</b>: the markup is the same in Static SSR, prerendering and interactive; the initial render (groups
/// open, collapsed, appearance) comes from the URL and the theme cookie. Without interactivity, clicks on the
/// groups and on the collapse button are handled by the <see cref="ThemeInitScript"/> script (attributes
/// <c>data-p4b-collapse</c> and <c>data-p4b-navbar-vertical-toggle</c>), as with <see cref="ThemeToggle"/>; without
/// <see cref="ThemeInitScript"/> on the page they do nothing in Static SSR.</para>
/// <para>Accessibility: <c>&lt;nav aria-label&gt;</c>, current link with <c>aria-current="page"</c>, disabled items
/// without <c>href</c> and with <c>aria-disabled</c>, collapse button with <c>aria-pressed</c>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;nav&gt;</c>.</para>
/// </remarks>
public partial class NavbarVertical
{
    private readonly HashSet<NavMenuItem> _expanded = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<NavMenuItem, string> _groupIds = new(ReferenceEqualityComparer.Instance);
    private NavMenu? _indexedMenu;
    private IReadOnlyList<NavMenuItem> _lastActivePath = [];

    [Inject] private ThemeState Theme { get; set; } = default!;

    [CascadingParameter] private Ph4LayoutContext? Layout { get; set; }

    [CascadingParameter] private ThemeSettings? ThemeSettings { get; set; }

    /// <summary>
    /// Menu to paint. If not given, the one of the containing <see cref="Ph4Layout"/> (with the active route).
    /// </summary>
    [Parameter] public NavMenu? Menu { get; set; }

    /// <summary>Breakpoint from which the menu stays fixed at the side (default <c>lg</c>).</summary>
    [Parameter] public Breakpoint Breakpoint { get; set; } = Breakpoint.Large;

    /// <summary>Appearance. If not given, the theme's (<see cref="ThemeSettings.NavbarVerticalStyle"/>).</summary>
    [Parameter] public NavbarAppearance? Appearance { get; set; }

    /// <summary>Whether it shows the collapse button in the footer (default, yes).</summary>
    [Parameter] public bool ShowCollapseToggle { get; set; } = true;

    /// <summary>
    /// In the combo position, whether it shows below the breakpoint a copy of the top menu
    /// (<see cref="Ph4LayoutContext.TopMenu"/>) below its own, because the top navbar hides it (default, yes).
    /// </summary>
    [Parameter] public bool ShowComboMenu { get; set; } = true;

    /// <summary>Text of the collapse button. Without a value, the localized text (<see cref="Ph4TextKeys.NavbarVerticalCollapse"/>).</summary>
    [Parameter] public string? CollapseText { get; set; }

    private string CollapseTextOrDefault => CollapseText ?? GetText(Ph4TextKeys.NavbarVerticalCollapse);

    /// <summary>Accessible name of the <c>&lt;nav&gt;</c>. Without a value, the localized text (<see cref="Ph4TextKeys.NavbarVerticalAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Content above the list (inside the scrollable area).</summary>
    [Parameter] public RenderFragment? HeaderContent { get; set; }

    /// <summary>Content below the list (inside the scrollable area).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private NavMenu EffectiveMenu => Menu ?? Layout?.Menu ?? NavMenu.Empty;

    private NavbarAppearance EffectiveAppearance =>
        Appearance ?? ThemeSettings?.NavbarVerticalStyle ?? NavbarAppearance.Default;

    private bool IsCollapsed => ThemeSettings?.IsNavbarVerticalCollapsed ?? Theme.Settings.IsNavbarVerticalCollapsed;

    private string CollapseId => Layout?.VerticalNavCollapseId ?? "navbarVerticalCollapse";

    /// <inheritdoc />
    protected override void OnInitialized() => Theme.Changed += OnThemeChanged;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        var menu = EffectiveMenu;
        if (!ReferenceEquals(menu, _indexedMenu))
        {
            _indexedMenu = menu;
            _expanded.Clear();
            _groupIds.Clear();
            _lastActivePath = [];
            var i = 0;
            foreach (var item in menu.Descendants().Where(d => d.HasChildren))
            {
                _groupIds[item] = $"{CollapseId}-g{i++}";
            }
        }

        var activePath = ActivePath();
        if (!activePath.SequenceEqual(_lastActivePath))
        {
            _lastActivePath = activePath;
            foreach (var group in activePath.Where(i => i.HasChildren))
            {
                Expand(group);
            }
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive && ShowCollapseToggle)
        {
            await Theme.InitializeAsync();
        }
    }

    // With its own Menu, the active route only counts if it is the layout's same menu.
    private IReadOnlyList<NavMenuItem> ActivePath() =>
        Layout is not null && ReferenceEquals(EffectiveMenu, Layout.Menu) ? Layout.ActivePath : [];

    private string GroupId(NavMenuItem item) => _groupIds.TryGetValue(item, out var id) ? id : CollapseId + "-g";

    private bool IsExpanded(NavMenuItem item) => _expanded.Contains(item);

    private bool IsTopLevel(NavMenuItem item) => EffectiveMenu.Sections.Any(s => s.Items.Contains(item));

    private void Expand(NavMenuItem item)
    {
        if (IsTopLevel(item))
        {
            // First level: accordion.
            _expanded.RemoveWhere(IsTopLevel);
        }

        _expanded.Add(item);
    }

    private void ToggleGroup(NavMenuItem item)
    {
        if (!_expanded.Remove(item))
        {
            Expand(item);
        }
    }

    private Task ToggleCollapsedAsync() =>
        Theme.UpdateAsync(s => s with { IsNavbarVerticalCollapsed = !s.IsNavbarVerticalCollapsed });

    private void OnThemeChanged() => _ = InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    public void Dispose() => Theme.Changed -= OnThemeChanged;
}
