using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Text, icon, or checkbox attached to a control inside an <see cref="InputGroup"/> (<c>input-group-text</c>): a prefix
/// ("@", "$", "https://example.com/"), a suffix ("@example.com", ".00"), or a <see cref="FormCheck"/> with
/// <see cref="FormCheck.Standalone"/>.
/// </summary>
/// <remarks>
/// If the text describes the control (for example, a URL prefix), give it a <see cref="Ph4ComponentBase.Id"/> and link
/// it from the control with <c>aria-describedby</c>. Markup only: the same in all render modes.
/// </remarks>
public partial class InputGroupText
{
        /// <summary>Content: text, an icon, or a checkbox.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
