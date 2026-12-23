using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Default icons of the authentication forms: inline Feather SVGs (MIT), like those of
/// <c>ThemeToggle</c>, so as not to depend on <c>Phydelta.Ph4Blazor.Icons</c>. All are decorative
/// (<c>aria-hidden</c>).
/// </summary>
internal static class AuthIcons
{
    public static readonly RenderFragment User =
        Svg("<path d=\"M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2\"></path><circle cx=\"12\" cy=\"7\" r=\"4\"></circle>", 14);

    public static readonly RenderFragment Key =
        Svg("<path d=\"M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4\"></path>", 14);

    public static readonly RenderFragment ChevronRight = Svg("<polyline points=\"9 18 15 12 9 6\"></polyline>");

    public static readonly RenderFragment ChevronLeft = Svg("<polyline points=\"15 18 9 12 15 6\"></polyline>");

    // DatePicker (#22).
    public static readonly RenderFragment Calendar =
        Svg("<rect x=\"3\" y=\"4\" width=\"18\" height=\"18\" rx=\"2\" ry=\"2\"></rect><line x1=\"16\" y1=\"2\" x2=\"16\" y2=\"6\"></line><line x1=\"8\" y1=\"2\" x2=\"8\" y2=\"6\"></line><line x1=\"3\" y1=\"10\" x2=\"21\" y2=\"10\"></line>");

    public static readonly RenderFragment Clock =
        Svg("<circle cx=\"12\" cy=\"12\" r=\"10\"></circle><polyline points=\"12 6 12 12 16 14\"></polyline>");

    /// <summary>24×24 SVG with the Feather stroke and the given content.</summary>
    public static RenderFragment Svg(string content, int size = 16)
    {
        var markup = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{size}\" height=\"{size}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\">{content}</svg>";
        return builder => builder.AddMarkupContent(0, markup);
    }
}
