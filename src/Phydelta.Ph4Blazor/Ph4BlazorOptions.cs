
namespace Phydelta.Ph4Blazor;

/// <summary>
/// Global options of Ph4Blazor, configured with <c>AddPh4Blazor(o =&gt; …)</c>.
/// </summary>
/// <remarks>
/// In a Blazor Web App with WebAssembly or Auto, configure the same thing in both the server's and the
/// client's <c>Program.cs</c>.
/// </remarks>
public sealed class Ph4BlazorOptions
{
    /// <summary>Default name of the <c>localStorage</c> key and of the theme cookie.</summary>
    public const string DefaultThemeStorageKey = "ph4blazor-theme";

    /// <summary>
    /// Theme configuration when the user has not saved any (and the one that <see cref="ThemeState.ResetAsync"/>
    /// restores). Default: <see cref="ThemeSettings.Default"/>.
    /// </summary>
    public ThemeSettings DefaultTheme { get; set; } = ThemeSettings.Default;

    /// <summary>
    /// Color palettes the user can choose from (<see cref="ThemeSettings.Palette"/>), empty by default. The
    /// <c>&lt;ThemeHead /&gt;</c> of the theme links their stylesheets and <see cref="SettingsPanel"/> offers them. The initial
    /// one is set in <see cref="DefaultTheme"/>.
    /// </summary>
    public IList<ThemeVariant> Palettes { get; } = [];

    /// <summary>Typographies the user can choose from (<see cref="ThemeSettings.Typography"/>); like <see cref="Palettes"/>.</summary>
    public IList<ThemeVariant> Typographies { get; } = [];

    /// <summary>
    /// <c>localStorage</c> key and cookie name where the theme is saved. Default:
    /// <see cref="DefaultThemeStorageKey"/>. It must be a valid cookie name (letters, digits, <c>-</c>, <c>_</c>).
    /// </summary>
    public string ThemeStorageKey { get; set; } = DefaultThemeStorageKey;

    /// <summary>
    /// Format of the document title that <see cref="PageHeader"/> sets, with <c>{0}</c> in place of the page
    /// title (for example <c>"{0} · My app"</c>). Default: <see langword="null"/>, the title as is.
    /// </summary>
    public string? DocumentTitleFormat { get; set; }
}
