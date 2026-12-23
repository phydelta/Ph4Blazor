using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Application shell: a
/// <c>&lt;main class="main" id="top"&gt;</c> with the navbars and, behind them, the content area (<c>.content</c>) with the
/// page and the footer. It is used inside the application layout (<c>MainLayout.razor</c>).
/// </summary>
/// <remarks>
/// <para>Composes the navbars according to the menu position (<see cref="Position"/> or, if not given,
/// <see cref="ThemeSettings.NavbarPosition"/> of the <see cref="ThemeState"/>, which the customization panel changes):
/// <see cref="VerticalNav"/> only in <see cref="NavbarPosition.Vertical"/> and <see cref="NavbarPosition.Combo"/>;
/// <see cref="TopNav"/> always (the <see cref="NavbarTop"/> adapts its shape to the position by reading the
/// <see cref="Ph4LayoutContext"/>). The markup order (vertical navbar, top and content, siblings) is the one
/// that the theme rules expect in order to place the content.</para>
/// <para>Menu: <see cref="Menu"/> or, if not given, that of the <see cref="INavMenuProvider"/> registered with
/// <c>UseNavMenu(...)</c>. The layout computes the active route from the URL (also after enhanced navigation in
/// Static SSR, which re-renders the layout, and on each interactive navigation) and passes it down in cascade as
/// <see cref="Ph4LayoutContext"/> to the navbars and the page.</para>
/// <para>Render modes: markup only, works the same in Static SSR, prerendering and interactive. The position
/// arrives in Static SSR and prerendering from the theme cookie (<c>UseThemeCookie</c>), so the first HTML is already
/// the correct one. Without interactivity, changes in the customization panel do not re-render it: reload
/// the page.</para>
/// <para><see cref="Ph4ComponentBase.Id"/> (default <c>top</c>, the "back to top" anchor),
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <c>&lt;main&gt;</c>; the classes of the content area,
/// in <see cref="ContentClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;Ph4Layout&gt;
///   &lt;VerticalNav&gt;…&lt;/VerticalNav&gt;
///   &lt;TopNav&gt;…&lt;/TopNav&gt;
///   &lt;ChildContent&gt;@Body&lt;/ChildContent&gt;
///   &lt;Footer&gt;&lt;Ph4Footer&gt;© 2026 My company&lt;/Ph4Footer&gt;&lt;/Footer&gt;
/// &lt;/Ph4Layout&gt;
/// </code>
/// </example>
public partial class Ph4Layout
{
    private readonly CancellationTokenSource _disposed = new();
    private Ph4LayoutContext _context = new(NavbarPosition.Vertical, NavMenu.Empty, []);
    private NavMenu _menu = NavMenu.Empty;
    private NavMenu? _menuParameter;
    private bool _menuLoaded;
    private bool _verticalNavOpen;
    private bool _topNavOpen;
    private bool _contextBuilt;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>Content of the page (usually <c>@Body</c>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Side menu; only rendered if the position includes it (vertical or combo).</summary>
    [Parameter] public RenderFragment? VerticalNav { get; set; }

    /// <summary>Top navbar; rendered in all positions.</summary>
    [Parameter] public RenderFragment? TopNav { get; set; }

    /// <summary>Footer, inside the content area (usually a <see cref="Ph4Footer"/>).</summary>
    [Parameter] public RenderFragment? Footer { get; set; }

    /// <summary>
    /// Content behind the content area, inside the <c>&lt;main&gt;</c> (search modals, panels…).
    /// </summary>
    [Parameter] public RenderFragment? AfterContent { get; set; }

    /// <summary>Additional classes of the content area (<c>.content</c>).</summary>
    [Parameter] public string? ContentClass { get; set; }

    /// <summary>
    /// Menu position. If not given, the theme's (<see cref="ThemeSettings.NavbarPosition"/>), which the user can
    /// change.
    /// </summary>
    [Parameter] public NavbarPosition? Position { get; set; }

    /// <summary>Main menu. If not given, that of the registered <see cref="INavMenuProvider"/> (if there is one).</summary>
    [Parameter] public NavMenu? Menu { get; set; }

    /// <summary>
    /// Top navbar menu in the horizontal, combo and dual positions (<see cref="NavbarTopMenu"/>). If not
    /// given, the same <see cref="Menu"/>. In combo it is better to use a different one (the side menu already shows the main one).
    /// </summary>
    [Parameter] public NavMenu? TopMenu { get; set; }

    [CascadingParameter] private ThemeSettings? ThemeSettings { get; set; }

    /// <summary>Current state of the shell (the one passed down in cascade).</summary>
    internal Ph4LayoutContext Context => _context;

    /// <inheritdoc />
    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (!_menuLoaded || !ReferenceEquals(Menu, _menuParameter))
        {
            _menuParameter = Menu;
            _menu = Menu ?? await LoadMenuAsync();
            _menuLoaded = true;
        }

        UpdateContext();
    }

    private async Task<NavMenu> LoadMenuAsync()
    {
        var provider = Services.GetService<INavMenuProvider>();
        if (provider is null)
        {
            return NavMenu.Empty;
        }

        try
        {
            return await provider.GetMenuAsync(_disposed.Token) ?? NavMenu.Empty;
        }
        catch (OperationCanceledException) when (_disposed.IsCancellationRequested)
        {
            return NavMenu.Empty;
        }
    }

    private bool UpdateContext()
    {
        var position = Position ?? ThemeSettings?.NavbarPosition ?? NavbarPosition.Vertical;
        var activePath = _menu.FindActivePath(Navigation.Uri, Navigation.BaseUri);
        var topMenu = TopMenu ?? _menu;
        var topActivePath = ReferenceEquals(topMenu, _menu)
            ? activePath
            : topMenu.FindActivePath(Navigation.Uri, Navigation.BaseUri);
        // The initial context has no panel callbacks: it is always replaced the first time.
        if (_contextBuilt && position == _context.Position && ReferenceEquals(_menu, _context.Menu)
            && ReferenceEquals(topMenu, _context.TopMenu)
            && _verticalNavOpen == _context.IsVerticalNavOpen && _topNavOpen == _context.IsTopNavOpen
            && activePath.SequenceEqual(_context.ActivePath) && topActivePath.SequenceEqual(_context.TopActivePath))
        {
            return false;
        }

        _context = new Ph4LayoutContext(position, _menu, activePath, _verticalNavOpen, SetVerticalNavOpenAsync,
            topMenu, topActivePath, _topNavOpen, SetTopNavOpenAsync);
        _contextBuilt = true;
        return true;
    }

    private Task SetTopNavOpenAsync(bool open) => InvokeAsync(() =>
    {
        _topNavOpen = open;
        if (UpdateContext())
        {
            StateHasChanged();
        }
    });

    private Task SetVerticalNavOpenAsync(bool open) => InvokeAsync(() =>
    {
        _verticalNavOpen = open;
        if (UpdateContext())
        {
            StateHasChanged();
        }
    });

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) =>
        _ = InvokeAsync(() =>
        {
            // On small screens the dropdown menus close when a page is chosen.
            _verticalNavOpen = false;
            _topNavOpen = false;
            if (UpdateContext())
            {
                StateHasChanged();
            }
        });

    /// <inheritdoc />
    public void Dispose()
    {
        Navigation.LocationChanged -= OnLocationChanged;
        _disposed.Cancel();
        _disposed.Dispose();
    }
}
