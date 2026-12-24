using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace Phydelta.Ph4Blazor.Themes.Bootstrap;

/// <summary>
/// Bootstrap theme header for the <c>&lt;head&gt;</c> of <c>App.razor</c>: <c>&lt;meta name="color-scheme"&gt;</c>,
/// <see cref="ThemeInitScript"/> (before the stylesheets), <c>bootstrap.min.css</c> (or its RTL version), and
/// <c>ph4blazor-compat.css</c> unless it is turned off in <see cref="BootstrapThemeOptions"/>. If the application registers
/// palettes or typographies (<see cref="Ph4BlazorOptions.Palettes"/>), also <c>ph4blazor-variants.css</c> and their stylesheets.
/// </summary>
/// <remarks>
/// <para>The initial stylesheet (LTR or RTL) comes from <see cref="ThemeState"/>, which on the server reads the theme cookie
/// (<c>UseThemeCookie</c>). Bootstrap's <c>&lt;link&gt;</c> carries both URLs in
/// <see cref="ThemeInitScript.LtrHrefAttribute"/> and <see cref="ThemeInitScript.RtlHrefAttribute"/>, and the core's script
/// switches the stylesheet when <c>dir</c> changes, without ever painting unstyled. The compatibility layer uses logical
/// properties and serves both directions.</para>
/// <para>The URLs are resolved with <c>Assets[...]</c>: with <c>MapStaticAssets()</c> and <c>MapRazorComponents&lt;App&gt;()</c>
/// they carry a fingerprint (immutable cache); without them, they are the <c>_content/Phydelta.Ph4Blazor.Themes.Bootstrap/…</c>
/// paths as they are (<see cref="BootstrapThemeAssets"/>). It requires <c>&lt;base href="/"&gt;</c>.</para>
/// <para>It does not link any font (Bootstrap uses the system's; <see cref="BootstrapTypographies"/> bring theirs), and the package does not provide JavaScript: the only
/// script is the inline one from <see cref="ThemeInitScript"/>.</para>
/// </remarks>
public partial class ThemeHead : ComponentBase
{
    [Inject] private IOptions<BootstrapThemeOptions> Options { get; set; } = default!;

    [Inject] private IOptions<Ph4BlazorOptions> CoreOptions { get; set; } = default!;

    [Inject] private ThemeState Theme { get; set; } = default!;

    /// <summary>
    /// <c>nonce</c> attribute of the <see cref="ThemeInitScript"/> script, for a <em>Content Security Policy</em>.
    /// </summary>
    [Parameter] public string? Nonce { get; set; }

    private bool HasVariants => CoreOptions.Value.Palettes.Count + CoreOptions.Value.Typographies.Count > 0;

    private static IEnumerable<string> Stylesheets(IEnumerable<ThemeVariant> variants) =>
        variants.Select(v => v.Stylesheet).OfType<string>().Distinct();

    private bool IsRtl => Theme.Settings.IsRtl;

    private string BootstrapLtr => Assets[BootstrapThemeAssets.StylesheetPath(rtl: false, Options.Value.Minified)];

    private string BootstrapRtl => Assets[BootstrapThemeAssets.StylesheetPath(rtl: true, Options.Value.Minified)];
}
