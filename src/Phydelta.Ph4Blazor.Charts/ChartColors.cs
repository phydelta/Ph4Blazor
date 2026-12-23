using System.Globalization;

namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// Theme colors for chart options. They are CSS strings with
/// <c>var(--…)</c>: the chart's JS module resolves them in the browser with the variables of the active scheme
/// (<c>--p4b-theme-*</c>, declared by the theme, with a <c>--bs-*</c> fallback) and resolves them again when switching from
/// light to dark. They can be used anywhere in the options where ECharts expects a color.
/// </summary>
/// <remarks>
/// Any string with <c>var(--</c> is treated the same way, so you can also use your own variables
/// (<c>"var(--my-color)"</c>) or a color with transparency (<see cref="WithAlpha"/>). Colors only: do not use
/// <c>var()</c> for sizes or fonts.
/// </remarks>
public static class ChartColors
{
    /// <summary>Color of a theme variable: <c>var(--p4b-theme-{name}, var(--bs-{name}))</c>.</summary>
    /// <param name="name">Name without prefix: <c>primary</c>, <c>body-color</c>, <c>border-color</c>…</param>
    public static string Theme(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return $"var(--p4b-theme-{name}, var(--bs-{name}))";
    }

    /// <summary>
    /// Color of a theme variable with transparency: <c>rgba(var(--p4b-theme-{name}-rgb, var(--bs-{name}-rgb)), alpha)</c>.
    /// Only for colors with an <c>-rgb</c> variable.
    /// </summary>
    /// <param name="name">Name without prefix or <c>-rgb</c>: <c>primary</c>, <c>info</c>, <c>body-color</c>…</param>
    /// <param name="alpha">Opacity between 0 and 1.</param>
    public static string WithAlpha(string name, double alpha)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var a = Math.Clamp(alpha, 0, 1).ToString("0.###", CultureInfo.InvariantCulture);
        return $"rgba(var(--p4b-theme-{name}-rgb, var(--bs-{name}-rgb)), {a})";
    }

    /// <summary>Primary.</summary>
    public static string Primary { get; } = Theme("primary");

    /// <summary>Secondary.</summary>
    public static string Secondary { get; } = Theme("secondary");

    /// <summary>Success.</summary>
    public static string Success { get; } = Theme("success");

    /// <summary>Information.</summary>
    public static string Info { get; } = Theme("info");

    /// <summary>Warning.</summary>
    public static string Warning { get; } = Theme("warning");

    /// <summary>Danger.</summary>
    public static string Danger { get; } = Theme("danger");

    /// <summary>Normal text (<c>body-color</c>).</summary>
    public static string BodyColor { get; } = Theme("body-color");

    /// <summary>Emphasized text (<c>emphasis-color</c>).</summary>
    public static string EmphasisColor { get; } = Theme("emphasis-color");

    /// <summary>Secondary text (<c>secondary-color</c>).</summary>
    public static string SecondaryColor { get; } = Theme("secondary-color");

    /// <summary>Tertiary text (<c>tertiary-color</c>).</summary>
    public static string TertiaryColor { get; } = Theme("tertiary-color");

    /// <summary>Softer text (<c>quaternary-color</c> of the theme or, if not, <c>tertiary-color</c>).</summary>
    public static string QuaternaryColor { get; } = "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))";

    /// <summary>Page background (<c>body-bg</c>).</summary>
    public static string BodyBg { get; } = Theme("body-bg");

    /// <summary>Highlighted background (<c>body-highlight-bg</c> of the theme or, if not, <c>body-bg</c>).</summary>
    public static string BodyHighlightBg { get; } = "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))";

    /// <summary>Secondary background (<c>secondary-bg</c>).</summary>
    public static string SecondaryBg { get; } = Theme("secondary-bg");

    /// <summary>Tertiary background (<c>tertiary-bg</c>).</summary>
    public static string TertiaryBg { get; } = Theme("tertiary-bg");

    /// <summary>Borders (<c>border-color</c>).</summary>
    public static string BorderColor { get; } = Theme("border-color");

    /// <summary>
    /// Default palette of the series: primary, success, warning, danger, information, and secondary (the order of the
    /// Bootstrap contextual colors). A theme can change the one the chart uses with
    /// <c>--p4b-chart-color-1</c> … <c>--p4b-chart-color-6</c>; this list is the library's.
    /// </summary>
    public static IReadOnlyList<string> Palette { get; } = [Primary, Success, Warning, Danger, Info, Secondary];
}
