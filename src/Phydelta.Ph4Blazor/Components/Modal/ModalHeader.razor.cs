using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Header of a <see cref="Modal"/> (<c>&lt;div class="modal-header"&gt;</c>), usually with a
/// <see cref="ModalTitle"/>, and the X that closes the modal (<see cref="CloseButton"/>).
/// </summary>
/// <remarks>
/// <para>The X requires interactivity: in <b>Static SSR</b> it is not rendered, unless it has
/// <see cref="CloseHref"/>, which turns it into a link (the alternative without events: a page without the modal). In the
/// prerendering it does appear and closes as soon as interactivity arrives.</para>
/// </remarks>
public partial class ModalHeader
{
    /// <summary>Content of the header (the title).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Shows the X that closes the modal (default).</summary>
    [Parameter] public bool Dismissible { get; set; } = true;

    /// <summary>Accessible name of the X. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>White X, for headers on a dark background (<c>data-bs-theme="dark"</c>).</summary>
    [Parameter] public bool CloseWhite { get; set; }

    /// <summary>
    /// Address the X leads to in Static SSR (a link instead of a button that would do nothing), for example the
    /// same page without the parameter that opens the modal. With interactivity it is not used: the X closes the modal.
    /// </summary>
    [Parameter] public string? CloseHref { get; set; }

    [CascadingParameter] private Modal? Parent { get; set; }

    private string? CloseLinkClass =>
        new CssBuilder(StyleProvider.CloseButton()).AddClass(StyleProvider.ModalCloseButton()).Build();
}
