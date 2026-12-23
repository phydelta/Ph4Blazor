using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace Phydelta.Ph4Blazor.Themes.Phoenix;

/// <summary>
/// Phoenix theme header for the <c>&lt;head&gt;</c> of <c>App.razor</c>: <c>&lt;meta name="color-scheme"&gt;</c>,
/// <see cref="ThemeInitScript"/> (before the stylesheets), the Nunito Sans font (from wherever
/// <see cref="PhoenixThemeOptions.Font"/> says, or none) and <c>phoenix.min.css</c> (<c>phoenix.css</c> without
/// <see cref="PhoenixThemeOptions.Minified"/>, and the RTL version when needed), and finally <c>ph4blazor.css</c>
/// (<see cref="PhoenixThemeAssets.ComponentsStylesheet"/>), the components' own styles that are not in Phoenix.
/// </summary>
/// <remarks>
/// <para>The initial stylesheet (LTR or RTL) comes from <see cref="ThemeState"/>, which on the server reads the theme cookie
/// (<c>UseThemeCookie</c>). Each <c>&lt;link&gt;</c> carries both URLs in
/// <see cref="ThemeInitScript.LtrHrefAttribute"/> and <see cref="ThemeInitScript.RtlHrefAttribute"/>, and the core's script
/// switches the stylesheet when <c>dir</c> changes, without ever painting unstyled.</para>
/// <para>The URLs are resolved with <c>Assets[...]</c>: with <c>MapStaticAssets()</c> and <c>MapRazorComponents&lt;App&gt;()</c>
/// they carry a fingerprint (<c>phoenix.min.{fingerprint}.css</c>, immutable cache); without them, they are the
/// <c>_content/Phydelta.Ph4Blazor.Themes.Phoenix/…</c> paths as they are (<see cref="PhoenixThemeAssets"/>). It requires
/// <c>&lt;base href="/"&gt;</c>.</para>
/// <para>The package does not provide JavaScript: the only script is the inline one from <see cref="ThemeInitScript"/>.</para>
/// </remarks>
public partial class ThemeHead : ComponentBase
{
    [Inject] private IOptions<PhoenixThemeOptions> Options { get; set; } = default!;

    [Inject] private ThemeState Theme { get; set; } = default!;

    /// <summary>
    /// <c>nonce</c> attribute of the <see cref="ThemeInitScript"/> script, for a <em>Content Security Policy</em>.
    /// </summary>
    [Parameter] public string? Nonce { get; set; }

    private bool IsRtl => Theme.Settings.IsRtl;

    private IEnumerable<(string Ltr, string Rtl)> Hojas
    {
        get
        {
            yield return Hoja("phoenix", Options.Value.Minified);
        }
    }

    private (string Ltr, string Rtl) Hoja(string name, bool minified) =>
        (Assets[PhoenixThemeAssets.StylesheetPath(name, rtl: false, minified)],
         Assets[PhoenixThemeAssets.StylesheetPath(name, rtl: true, minified)]);
}
