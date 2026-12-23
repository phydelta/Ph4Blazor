using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Header of an <see cref="Offcanvas"/> (<c>&lt;div class="offcanvas-header"&gt;</c>), usually with an
/// <see cref="OffcanvasTitle"/>, and the X that closes the panel.
/// </summary>
/// <remarks>
/// The X requires interactivity: in <b>Static SSR</b> it is not rendered, unless it has <see cref="CloseHref"/>, which
/// turns it into a link. In prerendering it does appear, and it closes as soon as interactivity arrives.
/// </remarks>
public partial class OffcanvasHeader
{
    /// <summary>Header content (the title).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Shows the X that closes the panel (default).</summary>
    [Parameter] public bool Dismissible { get; set; } = true;

    /// <summary>Accessible name of the X. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>White X, for headers with a dark background (<c>data-bs-theme="dark"</c>).</summary>
    [Parameter] public bool CloseWhite { get; set; }

    /// <summary>
    /// Address the X leads to in Static SSR (a link instead of a button that would do nothing). With
    /// interactivity it is not used: the X closes the panel.
    /// </summary>
    [Parameter] public string? CloseHref { get; set; }

    [CascadingParameter] private Offcanvas? Parent { get; set; }
}
