using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// List of icons at the end of the top bar:
/// <c>&lt;ul class="navbar-nav navbar-nav-icons flex-row"&gt;</c> for the <see cref="NavbarTop.End"/> parameter. The
/// widgets placed inside (<see cref="ThemeToggle"/>, <see cref="NotificationDropdown"/>,
/// <see cref="AppLauncher"/>, <see cref="UserDropdown"/>) wrap themselves in their <c>&lt;li class="nav-item"&gt;</c> and
/// use the slim variant when the bar is slim (<see cref="IsSlim"/>).
/// </summary>
/// <remarks>
/// <para>Markup only: the same in Static SSR, in prerendering and with interactivity. What each widget does without
/// interactivity is in its documentation.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;ul&gt;</c>. Other own content goes in an <c>&lt;li class="nav-item"&gt;</c> (class
/// <see cref="Styling.IStyleProvider.NavbarIconsItem"/>).</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;NavbarTop&gt;
///   &lt;End&gt;
///     &lt;NavbarIcons&gt;
///       &lt;ThemeToggle /&gt;
///       &lt;NotificationDropdown Items="notices" HistoryHref="notifications" /&gt;
///       &lt;AppLauncher Items="apps" /&gt;
///       &lt;UserDropdown Name="Ana Pérez" AvatarSrc="img/ana.webp" Links="links" SignOutHref="signout" /&gt;
///     &lt;/NavbarIcons&gt;
///   &lt;/End&gt;
/// &lt;/NavbarTop&gt;
/// </code>
/// </example>
public partial class NavbarIcons
{
    [CascadingParameter] private ThemeSettings? ThemeSettings { get; set; }

    [CascadingParameter] private Ph4LayoutContext? Layout { get; set; }

    /// <summary>Widgets of the bar.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Slim variant of the widgets. If not given, that of the bar: slim if the theme is slim
    /// (<see cref="ThemeSettings.NavbarTopShape"/>), except with the dual position, which has no slim shape.
    /// </summary>
    [Parameter] public bool? Slim { get; set; }

    /// <summary>Whether the widgets use their slim variant.</summary>
    public bool IsSlim => Slim
        ?? ((Layout?.Position ?? ThemeSettings?.NavbarPosition) != NavbarPosition.Dual
            && ThemeSettings?.NavbarTopShape == NavbarTopShape.Slim);
}
