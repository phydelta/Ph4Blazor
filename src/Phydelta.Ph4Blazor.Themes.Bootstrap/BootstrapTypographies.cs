namespace Phydelta.Ph4Blazor.Themes.Bootstrap;

/// <summary>
/// Typographies of the package, to register in <see cref="Ph4BlazorOptions.Typographies"/> like
/// <see cref="BootstrapPalettes"/>. The fonts are served by the application (<c>font-src 'self'</c>) and the browser only
/// downloads those of the chosen typography.
/// </summary>
public static class BootstrapTypographies
{
    /// <summary>Inter for everything (<c>inter</c>).</summary>
    public static ThemeVariant Inter { get; } = Create("inter", "Inter");

    /// <summary>Literata (serif) for the headings and Inter for the text (<c>editorial</c>).</summary>
    public static ThemeVariant Editorial { get; } = Create("editorial", "Editorial");

    /// <summary>All the typographies of the package.</summary>
    public static IReadOnlyList<ThemeVariant> All { get; } = [Inter, Editorial];

    private static ThemeVariant Create(string name, string displayName) =>
        new(name, displayName, $"{BootstrapThemeAssets.BasePath}css/typographies/{name}.css");
}
