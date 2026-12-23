using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Body of a <see cref="Card"/> (<c>&lt;div class="card-body"&gt;</c>).</summary>
/// <remarks>Works in all render modes, including Static SSR.</remarks>
public partial class CardBody
{
    /// <summary>Content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
