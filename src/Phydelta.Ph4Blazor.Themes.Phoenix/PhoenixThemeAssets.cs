
namespace Phydelta.Ph4Blazor.Themes.Phoenix;

/// <summary>
/// Paths of the package's static resources, relative to the application root (with
/// <c>&lt;base href="/"&gt;</c>). Pass them through <c>Assets[...]</c> to get the URL with fingerprint
/// <c>MapStaticAssets</c>: <c>&lt;img src="@Assets[PhoenixThemeAssets.Logo]" /&gt;</c>.
/// </summary>
public static class PhoenixThemeAssets
{
    /// <summary>Prefix of the package's static web assets.</summary>
    public const string BasePath = "_content/Phydelta.Ph4Blazor.Themes.Phoenix/";

    /// <summary>Minified main stylesheet (Bootstrap 5.3 with the theme tokens, light/dark).</summary>
    public const string Stylesheet = BasePath + "css/phoenix.min.css";

    /// <summary>Minified main stylesheet for <c>dir="rtl"</c>.</summary>
    public const string StylesheetRtl = BasePath + "css/phoenix.rtl.min.css";

    /// <summary>
    /// Ph4Blazor's own stylesheet for the Phoenix theme: the styles of the <c>p4b-*</c> classes of
    /// <see cref="Styling.IStyleProvider"/> that are not in <c>phoenix.css</c> (e.g. the accordion falling back to
    /// <c>&lt;details&gt;</c> in Static SSR). A single stylesheet for LTR and RTL (logical properties).
    /// </summary>
    public const string ComponentsStylesheet = BasePath + "css/ph4blazor.css";

    /// <summary>
    /// Self-hosted Nunito Sans <c>@font-face</c> (variable font, weights 200–1000, latin,
    /// latin-ext, cyrillic, cyrillic-ext and vietnamese subsets).
    /// </summary>
    public const string FontStylesheet = BasePath + "fonts/nunito-sans/nunito-sans.css";

    /// <summary>Nunito Sans file of the latin subset, the one that is preloaded.</summary>
    public const string FontLatin = BasePath + "fonts/nunito-sans/nunito-sans-latin-wght-normal.woff2";

    /// <summary>Google Fonts stylesheet with Nunito Sans.</summary>
    public const string GoogleFontsStylesheet =
        "https://fonts.googleapis.com/css2?family=Nunito+Sans:wght@300;400;600;700;800;900&display=swap";

    /// <summary>Phoenix logo (<c>img/icons/logo.png</c>).</summary>
    public const string Logo = BasePath + "img/icons/logo.png";

    /// <summary>White Phoenix logo, for dark backgrounds (<c>img/icons/logo-white.png</c>).</summary>
    public const string LogoWhite = BasePath + "img/icons/logo-white.png";

    /// <summary>Generic avatar (<c>img/team/avatar.webp</c>).</summary>
    public const string Avatar = BasePath + "img/team/avatar.webp";

    /// <summary>Placeholder avatar for users without a photo (<c>img/team/avatar-placeholder.webp</c>).</summary>
    public const string AvatarPlaceholder = BasePath + "img/team/avatar-placeholder.webp";

    /// <summary>Generic round avatar (<c>img/team/avatar-rounded.webp</c>).</summary>
    public const string AvatarRounded = BasePath + "img/team/avatar-rounded.webp";

    /// <summary>
    /// Path of a theme stylesheet according to the direction and minification: <c>phoenix</c> →
    /// <c>…/css/phoenix[.rtl][.min].css</c>.
    /// </summary>
    /// <param name="name">Name of the stylesheet without extension (<c>phoenix</c>).</param>
    /// <param name="rtl">Version for <c>dir="rtl"</c>.</param>
    /// <param name="minified">Minified version.</param>
    public static string StylesheetPath(string name, bool rtl, bool minified)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return $"{BasePath}css/{name}{(rtl ? ".rtl" : "")}{(minified ? ".min" : "")}.css";
    }
}
