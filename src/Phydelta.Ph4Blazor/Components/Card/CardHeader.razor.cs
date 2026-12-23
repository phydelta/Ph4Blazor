using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Header of a <see cref="Card"/> (<c>&lt;div class="card-header"&gt;</c>).</summary>
/// <remarks>Works in all render modes, including Static SSR.</remarks>
public partial class CardHeader
{
    /// <summary>Content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
