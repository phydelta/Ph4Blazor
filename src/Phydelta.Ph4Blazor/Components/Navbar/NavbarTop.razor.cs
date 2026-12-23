using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Top navbar: a single navbar
/// that takes the shape of the menu position of the <see cref="Ph4Layout"/> (vertical, horizontal, combo or dual),
/// with a normal or slim shape and a normal or dark appearance. It goes in the <c>TopNav</c> parameter of the layout.
/// </summary>
/// <remarks>
/// <para><b>Positions</b> (<see cref="Position"/> or that of the layout, <see cref="Ph4LayoutContext.Position"/>):</para>
/// <list type="bullet">
///   <item><see cref="NavbarPosition.Vertical"/>: bar always expanded (<c>navbar-expand</c>) with the logo and the
///   <see cref="NavbarToggler"/> of the side menu, the search (<see cref="Search"/>) and <see cref="End"/>.</item>
///   <item><see cref="NavbarPosition.Horizontal"/>: logo, the menu (<see cref="NavbarTopMenu"/>) in the panel
///   <c>navbarTopCollapse</c> and <see cref="End"/>; below <see cref="Breakpoint"/> the menu is a panel that opens with
///   the <see cref="NavbarToggler"/> and closes when navigating.</item>
///   <item><see cref="NavbarPosition.Combo"/>: like the horizontal one, next to the <see cref="NavbarVertical"/>; below
///   the breakpoint the hamburger opens the side menu, which also shows a copy of the top menu.</item>
///   <item><see cref="NavbarPosition.Dual"/>: two rows, the first with the logo, the search and <see cref="End"/>, and the
///   second with the menu. It has no slim shape.</item>
/// </list>
/// <para><b>Shape and appearance</b>: <see cref="Shape"/> and <see cref="Appearance"/> or, if not given,
/// <see cref="ThemeSettings.NavbarTopShape"/> and <see cref="ThemeSettings.NavbarTopStyle"/> of the theme. The slim one
/// (<c>navbar-slim</c>) does not show the search in the vertical position; the dark one sets
/// <c>data-navbar-appearance="darker"</c>, which the theme interprets. The menu takes it from
/// <see cref="Ph4LayoutContext.TopMenu"/> (or from <see cref="Menu"/>).</para>
/// <para><b>On scroll</b> (<see cref="ScrollEffect"/>): shadow from <see cref="ScrollOffset"/> pixels or a
/// background that becomes opaque gradually. The <see cref="ThemeInitScript"/> script does this.</para>
/// <para><b>Render modes</b>: markup only, the same in Static SSR, in prerendering and with interactivity. The position,
/// shape and appearance of the first HTML come from the theme cookie. The menu dropdowns, the "More" dropdown and the scroll
/// effects are always handled by the <see cref="ThemeInitScript"/> script; the hamburger is handled by the script until
/// interactivity arrives (see <see cref="NavbarToggler"/>).</para>
/// <para>Accessibility: <c>&lt;nav aria-label&gt;</c>; the rest is in <see cref="NavbarTopMenu"/> and
/// <see cref="NavbarToggler"/>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/> (by default one for each shape: <c>navbarDefault</c>,
/// <c>topNavSlim</c>, <c>navbarTop</c>, <c>navbarTopSlim</c>, <c>navbarCombo</c>, <c>navbarComboSlim</c> or
/// <c>dualNav</c>), <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <c>&lt;nav&gt;</c>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;Ph4Layout&gt;
///   &lt;VerticalNav&gt;&lt;NavbarVertical /&gt;&lt;/VerticalNav&gt;
///   &lt;TopNav&gt;
///     &lt;NavbarTop&gt;
///       &lt;Brand&gt;&lt;img src="logo.png" alt="" width="27" /&gt; My app&lt;/Brand&gt;
///       &lt;Search&gt;&lt;input class="form-control form-control-sm" type="search" placeholder="Search…" /&gt;&lt;/Search&gt;
///       &lt;End&gt;&lt;ul class="navbar-nav navbar-nav-icons flex-row"&gt;…&lt;/ul&gt;&lt;/End&gt;
///     &lt;/NavbarTop&gt;
///   &lt;/TopNav&gt;
///   &lt;ChildContent&gt;@Body&lt;/ChildContent&gt;
/// &lt;/Ph4Layout&gt;
/// </code>
/// </example>
public partial class NavbarTop
{
    [CascadingParameter] private Ph4LayoutContext? Layout { get; set; }

    [CascadingParameter] private ThemeSettings? ThemeSettings { get; set; }

    /// <summary>Content of the brand link (logo and name). Without it the link is not painted.</summary>
    [Parameter] public RenderFragment? Brand { get; set; }

    /// <summary>Destination of the brand link (default, the application root).</summary>
    [Parameter] public string BrandHref { get; set; } = "";

    /// <summary>Search: in the center in the vertical position (except slim) and in the first row of the dual one.</summary>
    [Parameter] public RenderFragment? Search { get; set; }

    /// <summary>Content at the end of the bar (icons, notifications, user…).</summary>
    [Parameter] public RenderFragment? End { get; set; }

    /// <summary>Additional content at the end of the <c>&lt;nav&gt;</c>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Position. If not given, that of the <see cref="Ph4Layout"/> (or the theme's outside a layout).</summary>
    [Parameter] public NavbarPosition? Position { get; set; }

    /// <summary>Shape. If not given, the theme's (<see cref="ThemeSettings.NavbarTopShape"/>).</summary>
    [Parameter] public NavbarTopShape? Shape { get; set; }

    /// <summary>Appearance. If not given, the theme's (<see cref="ThemeSettings.NavbarTopStyle"/>).</summary>
    [Parameter] public NavbarAppearance? Appearance { get; set; }

    /// <summary>
    /// Breakpoint from which the menu is expanded on the bar (horizontal, combo and dual positions; by
    /// default <c>lg</c>).
    /// </summary>
    [Parameter] public Breakpoint Breakpoint { get; set; } = Breakpoint.Large;

    /// <summary>
    /// Menu of the bar (horizontal, combo and dual positions). If not given, <see cref="Ph4LayoutContext.TopMenu"/>.
    /// </summary>
    [Parameter] public NavMenu? Menu { get; set; }

    /// <summary>Whether to paint the <see cref="NavbarToggler"/> next to the logo (default, yes).</summary>
    [Parameter] public bool ShowToggler { get; set; } = true;

    /// <summary>Whether the menu dropdowns open on hover (see <see cref="NavbarTopMenu.OpenOnHover"/>).</summary>
    [Parameter] public bool OpenOnHover { get; set; } = true;

    /// <summary>Whether it groups the menu items that do not fit under "More" (see <see cref="NavbarTopMenu.ShowMore"/>).</summary>
    [Parameter] public bool ShowMore { get; set; } = true;

    /// <summary>Text of the "More" dropdown. Without a value, the localized text (<see cref="Ph4TextKeys.More"/>).</summary>
    [Parameter] public string? MoreText { get; set; }

    /// <summary>Effect on page scroll (default, none).</summary>
    [Parameter] public NavbarScrollEffect ScrollEffect { get; set; }

    /// <summary>Scroll offset in pixels from which the shadow appears (<see cref="NavbarScrollEffect.Shadow"/>; default 300).</summary>
    [Parameter] public int ScrollOffset { get; set; } = 300;

    /// <summary>Accessible name of the <c>&lt;nav&gt;</c>. Without a value, the localized text (<see cref="Ph4TextKeys.NavbarTopAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    private NavbarPosition EffectivePosition =>
        Position ?? Layout?.Position ?? ThemeSettings?.NavbarPosition ?? NavbarPosition.Vertical;

    private bool IsSlim =>
        EffectivePosition != NavbarPosition.Dual
        && (Shape ?? ThemeSettings?.NavbarTopShape ?? NavbarTopShape.Default) == NavbarTopShape.Slim;

    private NavbarAppearance EffectiveAppearance =>
        Appearance ?? ThemeSettings?.NavbarTopStyle ?? NavbarAppearance.Default;

    private string DefaultId => (EffectivePosition, IsSlim) switch
    {
        (NavbarPosition.Vertical, false) => "navbarDefault",
        (NavbarPosition.Vertical, true) => "topNavSlim",
        (NavbarPosition.Horizontal, false) => "navbarTop",
        (NavbarPosition.Horizontal, true) => "navbarTopSlim",
        (NavbarPosition.Combo, false) => "navbarCombo",
        (NavbarPosition.Combo, true) => "navbarComboSlim",
        _ => "dualNav",
    };
}
