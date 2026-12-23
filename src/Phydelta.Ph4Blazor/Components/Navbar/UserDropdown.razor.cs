using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// User menu of the top bar: a
/// <see cref="Dropdown"/> with the user's <see cref="Avatar"/> and a card with their avatar and name, free content
/// (<see cref="ChildContent"/>, e.g. a status field), the profile links (<see cref="Links"/>), those of the footer
/// (<see cref="FooterLinks"/>), sign-out (<see cref="SignOut"/> or <see cref="SignOutHref"/>) and the footer
/// (<see cref="FooterContent"/>).
/// </summary>
/// <remarks>
/// <para>Sign-out is a <b>slot</b> (<see cref="SignOut"/>) so the application can put what its authentication needs (a <c>POST</c> form
/// with antiforgery, a button with <c>OnClick</c>…); with
/// <see cref="SignOutHref"/> a sign-out button is painted as a link.</para>
/// <para><b>Render modes</b>: the dropdown requires interactivity, like <see cref="Dropdown"/>. In <b>Static
/// SSR</b> the avatar is a <b>link</b> to <see cref="Href"/> (e.g. the profile page) or, without it, a button
/// <b>disabled</b>; no JavaScript is loaded. In <b>prerendering</b> the markup is the interactive one.</para>
/// <para>Accessibility: the button has <c>aria-label</c> (<see cref="AriaLabel"/>), <c>aria-haspopup</c> and
/// <c>aria-expanded</c>; the menu is a <c>role="dialog"</c>. Escape closes it and returns focus to the avatar; a click
/// inside does not close it. Disabled links (<see cref="NavMenuItem.Disabled"/>) have no <c>href</c> and get
/// <c>aria-disabled</c>.</para>
/// <para>Inside <see cref="NavbarIcons"/> it is wrapped in its <c>&lt;li class="nav-item dropdown"&gt;</c>; in the slim bar
/// it shows the name with an arrow instead of the avatar. <see cref="Ph4ComponentBase.Id"/>,
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container of the <see cref="Dropdown"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;UserDropdown Name="Ana Pérez" AvatarSrc="img/ana.webp" Links="links" Href="profile"&gt;
///   &lt;SignOut&gt;
///     &lt;form method="post" action="account/signout"&gt;&lt;AntiforgeryToken /&gt;&lt;button class="btn btn-outline-secondary w-100"&gt;Sign out&lt;/button&gt;&lt;/form&gt;
///   &lt;/SignOut&gt;
/// &lt;/UserDropdown&gt;
/// </code>
/// </example>
public partial class UserDropdown
{
    private IReadOnlyList<NavMenuItem> _links = [];
    private IReadOnlyList<NavMenuItem> _footerLinks = [];

    [CascadingParameter] private NavbarIcons? Icons { get; set; }

    /// <summary>User's name (header, avatar initials without an image, and text in the slim bar).</summary>
    [Parameter] public string? Name { get; set; }

    /// <summary>Avatar image.</summary>
    [Parameter] public string? AvatarSrc { get; set; }

    /// <summary>Avatar status (online, away…).</summary>
    [Parameter] public AvatarStatus AvatarStatus { get; set; }

    /// <summary>Size of the avatar in the bar (default <see cref="AvatarSize.Large"/>).</summary>
    [Parameter] public AvatarSize ToggleAvatarSize { get; set; } = AvatarSize.Large;

    /// <summary>Size of the avatar in the menu header (default <see cref="AvatarSize.ExtraLarge"/>).</summary>
    [Parameter] public AvatarSize HeaderAvatarSize { get; set; } = AvatarSize.ExtraLarge;

    /// <summary>Content below the name in the header (email, role…).</summary>
    [Parameter] public RenderFragment? Subtitle { get; set; }

    /// <summary>Free content below the header (e.g. a field "update your status").</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Profile links (<see cref="NavMenuItem.Title"/>, <see cref="NavMenuItem.Href"/> and <see cref="NavMenuItem.Icon"/>).</summary>
    [Parameter] public IEnumerable<NavMenuItem>? Links { get; set; }

    /// <summary>Footer links, above sign-out ("Add another account").</summary>
    [Parameter] public IEnumerable<NavMenuItem>? FooterLinks { get; set; }

    /// <summary>Sign-out slot (form, button…). Takes precedence over <see cref="SignOutHref"/>.</summary>
    [Parameter] public RenderFragment? SignOut { get; set; }

    /// <summary>Destination of the default sign-out button (if <see cref="SignOut"/> is not given).</summary>
    [Parameter] public string? SignOutHref { get; set; }

    /// <summary>Text of the default sign-out button. Without a value, the localized text (<see cref="Ph4TextKeys.UserDropdownSignOut"/>).</summary>
    [Parameter] public string? SignOutText { get; set; }

    /// <summary>Content at the end of the footer (legal links).</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

    /// <summary>In Static SSR, destination of the avatar (which cannot open the menu): e.g. the profile page.</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Whether the menu is open. Supports <c>@bind-Open</c>.</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Raised when the menu opens or closes.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Accessible name of the button and the menu. By default, "Account of {Name}" (es: "Cuenta de {Name}") or "User account" (es: "Cuenta de usuario").</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Name and arrow instead of the avatar (slim bar). If not given, that of the containing <see cref="NavbarIcons"/>.</summary>
    [Parameter] public bool? Slim { get; set; }

    private bool IsSlim => Slim ?? Icons?.IsSlim ?? false;

    private string ToggleLabel => AriaLabel ?? (string.IsNullOrWhiteSpace(Name)
        ? GetText(Ph4TextKeys.UserDropdownAriaLabel)
        : FormatText(Ph4TextKeys.UserDropdownAriaLabelNamed, Name));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _links = Links as IReadOnlyList<NavMenuItem> ?? Links?.ToList() ?? [];
        _footerLinks = FooterLinks as IReadOnlyList<NavMenuItem> ?? FooterLinks?.ToList() ?? [];
    }
}
