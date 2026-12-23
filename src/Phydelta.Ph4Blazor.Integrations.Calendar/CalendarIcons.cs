using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Integrations.Calendar;

/// <summary>
/// Toolbar icons: inline SVG from Feather (MIT), like the core ones, so as not to depend on
/// <c>Phydelta.Ph4Blazor.Icons</c>. Decorative (<c>aria-hidden</c>); in RTL the package stylesheet flips them.
/// </summary>
internal static class CalendarIcons
{
    public static readonly RenderFragment ChevronLeft = Svg("<polyline points=\"15 18 9 12 15 6\"></polyline>");

    public static readonly RenderFragment ChevronRight = Svg("<polyline points=\"9 18 15 12 9 6\"></polyline>");

    private static RenderFragment Svg(string content)
    {
        var markup = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"16\" height=\"16\" viewBox=\"0 0 24 24\" fill=\"none\" " +
            "stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" " +
            $"focusable=\"false\" class=\"p4b-calendar-icon\">{content}</svg>";
        return builder => builder.AddMarkupContent(0, markup);
    }
}
