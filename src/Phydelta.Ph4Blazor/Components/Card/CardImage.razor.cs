using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Image of a <see cref="Card"/>: at the top (<c>card-img-top</c>), at the bottom (<c>card-img-bottom</c>), or as a
/// background with the content overlaid (<c>card-img</c> + <c>&lt;div class="card-img-overlay"&gt;</c>).
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;img&gt;</c>; for the overlaid content use <see cref="OverlayClass"/>.</para>
/// </remarks>
public partial class CardImage
{
    /// <summary>Image URL.</summary>
    [Parameter, EditorRequired] public string Src { get; set; } = default!;

    /// <summary>Alternative text; empty string if the image is decorative.</summary>
    [Parameter, EditorRequired] public string Alt { get; set; } = string.Empty;

    /// <summary>Image position (default: top).</summary>
    [Parameter] public CardImagePosition Position { get; set; } = CardImagePosition.Top;

    /// <summary>Content overlaid on the image; only used with <see cref="CardImagePosition.Overlay"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Additional classes of the overlay container (<c>card-img-overlay</c>).</summary>
    [Parameter] public string? OverlayClass { get; set; }
}
