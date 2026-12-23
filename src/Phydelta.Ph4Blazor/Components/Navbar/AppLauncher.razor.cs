using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// App launcher of the top bar (<i>app launcher</i>): a
/// <see cref="Dropdown"/> with the nine-dots icon and a three-column grid with the logo (or icon) and the
/// name of each application (<see cref="Items"/>), or free content (<see cref="ChildContent"/>).
/// </summary>
/// <remarks>
/// <para><b>Render modes</b>: the dropdown requires interactivity, like <see cref="Dropdown"/>. In <b>Static
/// SSR</b> the icon is a <b>link</b> to <see cref="Href"/> (e.g. a page with all the applications) or, without it,
/// a <b>disabled</b> button; no JavaScript is loaded. In <b>prerendering</b> the markup is the interactive one.</para>
/// <para>Accessibility: the button has <c>aria-label</c> (<see cref="AriaLabel"/>), <c>aria-haspopup</c> and
/// <c>aria-expanded</c>; the menu is a <c>role="dialog"</c> with the same name. The logos are decorative
/// (<c>alt=""</c>): the application name is the link text.</para>
/// <para>Inside <see cref="NavbarIcons"/> it is wrapped in its <c>&lt;li class="nav-item dropdown"&gt;</c> and uses the
/// small icon in the slim bar. <see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container
/// of the <see cref="Dropdown"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;AppLauncher Items="@([new AppLauncherItem { Title = "Mail", Href = "mail", ImageSrc = "img/mail.webp" }])" /&gt;
/// </code>
/// </example>
public partial class AppLauncher
{
    private IReadOnlyList<AppLauncherItem> _items = [];

    [CascadingParameter] private NavbarIcons? Icons { get; set; }

    /// <summary>Applications.</summary>
    [Parameter] public IEnumerable<AppLauncherItem>? Items { get; set; }

    /// <summary>Free content of the card (replaces the grid of <see cref="Items"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>In Static SSR, target of the icon (which cannot open the menu).</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Whether the menu is open. Supports <c>@bind-Open</c>.</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Raised when the menu opens or closes.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Accessible name of the button (and its <c>title</c>) and of the menu. Without a value, the localized text (<see cref="Ph4TextKeys.AppLauncherAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    private string AriaLabelOrDefault => AriaLabel ?? GetText(Ph4TextKeys.AppLauncherAriaLabel);

    /// <summary>Icon of the button (default, nine dots).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Small icon for the slim bar. If not given, that of the containing <see cref="NavbarIcons"/>.</summary>
    [Parameter] public bool? Slim { get; set; }

    private bool IsSlim => Slim ?? Icons?.IsSlim ?? false;

    /// <inheritdoc />
    protected override void OnParametersSet() => _items = Items as IReadOnlyList<AppLauncherItem> ?? Items?.ToList() ?? [];
}
