using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Footer of a <see cref="Card"/> (<c>&lt;div class="card-footer"&gt;</c>).</summary>
/// <remarks>Works in all render modes, including Static SSR.</remarks>
public partial class CardFooter
{
    /// <summary>Content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
