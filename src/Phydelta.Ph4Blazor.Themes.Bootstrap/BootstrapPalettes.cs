namespace Phydelta.Ph4Blazor.Themes.Bootstrap;

/// <summary>
/// Color palettes of the package, with light and dark colors, to register in <see cref="Ph4BlazorOptions.Palettes"/>:
/// <code>
/// builder.Services.AddPh4Blazor(o =&gt;
/// {
///     o.Palettes.Add(BootstrapPalettes.Amethyst);
///     o.DefaultTheme = ThemeSettings.Default with { Palette = BootstrapPalettes.Amethyst.Name }; // Optional: the initial one.
/// }).AddBootstrapTheme();
/// </code>
/// </summary>
public static class BootstrapPalettes
{
    /// <summary>Violet on cool neutrals (<c>amethyst</c>).</summary>
    public static ThemeVariant Amethyst { get; } = Create("amethyst", "Amethyst");

    /// <summary>Burnt orange on warm neutrals (<c>terracotta</c>).</summary>
    public static ThemeVariant Terracotta { get; } = Create("terracotta", "Terracotta");

    /// <summary>All the palettes of the package.</summary>
    public static IReadOnlyList<ThemeVariant> All { get; } = [Amethyst, Terracotta];

    private static ThemeVariant Create(string name, string displayName) =>
        new(name, displayName, $"{BootstrapThemeAssets.BasePath}css/palettes/{name}.css");
}
