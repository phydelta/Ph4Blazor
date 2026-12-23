using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Default icon of <see cref="SortableHandle"/> (#33): six dots ("grip-vertical"), decorative inline SVG
/// (<c>aria-hidden</c>) of <c>1em</c>, like those of <see cref="FormIcons"/>, so as not to depend on <c>Phydelta.Ph4Blazor.Icons</c>.
/// </summary>
internal static class SortableIcons
{
    /// <summary>Six dots in two columns.</summary>
    public static readonly RenderFragment Grip = builder => builder.AddMarkupContent(0,
        "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1em\" height=\"1em\" viewBox=\"0 0 24 24\" fill=\"currentColor\" "
        + "aria-hidden=\"true\" focusable=\"false\"><circle cx=\"9\" cy=\"5\" r=\"1.75\"></circle><circle cx=\"15\" cy=\"5\" r=\"1.75\"></circle>"
        + "<circle cx=\"9\" cy=\"12\" r=\"1.75\"></circle><circle cx=\"15\" cy=\"12\" r=\"1.75\"></circle>"
        + "<circle cx=\"9\" cy=\"19\" r=\"1.75\"></circle><circle cx=\"15\" cy=\"19\" r=\"1.75\"></circle></svg>");
}
