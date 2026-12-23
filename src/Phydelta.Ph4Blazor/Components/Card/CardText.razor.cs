using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Paragraph of a <see cref="Card"/> (<c>&lt;p class="card-text"&gt;</c>).</summary>
/// <remarks>Works in all render modes, including Static SSR.</remarks>
public partial class CardText
{
    /// <summary>Text.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
