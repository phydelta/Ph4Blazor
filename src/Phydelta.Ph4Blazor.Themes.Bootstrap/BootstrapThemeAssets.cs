namespace Phydelta.Ph4Blazor.Themes.Bootstrap;

/// <summary>
/// Paths of the package's static assets, relative to the application root (with <c>&lt;base href="/"&gt;</c>). Pass them
/// through <c>Assets[...]</c> to get the URL with the fingerprint of <c>MapStaticAssets</c>:
/// <c>&lt;link rel="stylesheet" href="@Assets[BootstrapThemeAssets.Stylesheet]" /&gt;</c>.
/// </summary>
public static class BootstrapThemeAssets
{
    /// <summary>Prefix of the package's static web assets.</summary>
    public const string BasePath = "_content/Phydelta.Ph4Blazor.Themes.Bootstrap/";

    /// <summary>Bootstrap 5.3 unmodified, minified (light/dark with <c>data-bs-theme</c>).</summary>
    public const string Stylesheet = BasePath + "css/bootstrap.min.css";

    /// <summary>Bootstrap 5.3 unmodified, minified, for <c>dir="rtl"</c>.</summary>
    public const string StylesheetRtl = BasePath + "css/bootstrap.rtl.min.css";

    /// <summary>
    /// Compatibility layer with Ph4Blazor's extensions (<c>btn-subtle-*</c>, <c>p4b-badge-soft-*</c>, avatars, navbars…). A
    /// single stylesheet for both directions: it uses logical properties.
    /// </summary>
    public const string CompatStylesheet = BasePath + "css/ph4blazor-compat.css";

    /// <summary>
    /// Layer that applies the palettes and typographies (<see cref="Ph4BlazorOptions.Palettes"/>) to Bootstrap. It goes after
    /// <see cref="CompatStylesheet"/> and has no effect without one chosen.
    /// </summary>
    public const string VariantsStylesheet = BasePath + "css/ph4blazor-variants.css";

    /// <summary>
    /// Path of the Bootstrap stylesheet according to the direction and minification:
    /// <c>…/css/bootstrap[.rtl][.min].css</c>.
    /// </summary>
    /// <param name="rtl">Version for <c>dir="rtl"</c>.</param>
    /// <param name="minified">Minified version.</param>
    public static string StylesheetPath(bool rtl, bool minified) =>
        $"{BasePath}css/bootstrap{(rtl ? ".rtl" : "")}{(minified ? ".min" : "")}.css";
}
