using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// "Hamburger" button of the top bar that opens and closes the side menu on small screens
/// (<c>navbar-toggler-humburger-icon</c>). It is placed in the top navbar, inside a
/// <see cref="Ph4Layout"/>.
/// </summary>
/// <remarks>
/// <para>With a side menu (vertical and combo positions) it controls the panel
/// <see cref="Ph4LayoutContext.VerticalNavCollapseId"/> of the <see cref="NavbarVertical"/>
/// (<see cref="Ph4LayoutContext.SetVerticalNavOpenAsync"/>); without it (horizontal and dual), the panel
/// <see cref="Ph4LayoutContext.TopNavCollapseId"/> of the <see cref="NavbarTop"/> menu
/// (<see cref="Ph4LayoutContext.SetTopNavOpenAsync"/>). The theme hides it from the breakpoint of the
/// corresponding navbar.</para>
/// <para>Render modes: in Static SSR and before interactivity it is handled by the script of
/// <see cref="ThemeInitScript"/> (attribute <c>data-p4b-collapse</c>: toggles <c>show</c> on the panel and
/// <c>aria-expanded</c>), so the menu can be opened on mobile without interactivity.</para>
/// <para>Accessibility: <c>aria-controls</c>, <c>aria-expanded</c> and <c>aria-label</c>.</para>
/// </remarks>
public partial class NavbarToggler
{
    [CascadingParameter] private Ph4LayoutContext? Layout { get; set; }

    /// <summary>Accessible name of the button. Without a value, the localized text (<see cref="Ph4TextKeys.NavbarTogglerAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    private bool ControlsTopNav => Layout is { HasVerticalNavbar: false };

    private string Target => Layout is null ? "navbarVerticalCollapse"
        : ControlsTopNav ? Layout.TopNavCollapseId : Layout.VerticalNavCollapseId;

    private bool IsOpen => ControlsTopNav ? Layout!.IsTopNavOpen : Layout?.IsVerticalNavOpen == true;

    private Task ToggleAsync() => Layout is null ? Task.CompletedTask
        : ControlsTopNav ? Layout.SetTopNavOpenAsync(!IsOpen) : Layout.SetVerticalNavOpenAsync(!IsOpen);
}
