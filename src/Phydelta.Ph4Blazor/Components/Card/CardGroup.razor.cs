using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Group of joined cards, of the same height and width (<c>&lt;div class="card-group"&gt;</c>); on small
/// screens they stack.
/// </summary>
/// <remarks>Works in all render modes, including Static SSR.</remarks>
public partial class CardGroup
{
    /// <summary>The <see cref="Card"/>s of the group.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
