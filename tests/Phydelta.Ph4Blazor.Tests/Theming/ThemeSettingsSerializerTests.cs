
namespace Phydelta.Ph4Blazor.Tests.Theming;

public class ThemeSettingsSerializerTests
{
    private static readonly ThemeSettings Completa = new()
    {
        ColorScheme = ColorScheme.Auto,
        IsRtl = true,
        NavbarPosition = NavbarPosition.Dual,
        NavbarVerticalStyle = NavbarAppearance.Darker,
        NavbarTopShape = NavbarTopShape.Slim,
        NavbarTopStyle = NavbarAppearance.Darker,
        IsNavbarVerticalCollapsed = true,
        Palette = "amethyst",
        Typography = "editorial",
    };

    [Fact]
    public void Serialize_DefaultValues_UsesExpectedKeysAndValues()
    {
        Assert.Equal(
            "color-scheme=light&rtl=false&navigation-type=vertical&vertical-navbar-appearance=default"
            + "&horizontal-navbar-shape=default&horizontal-navbar-appearance=default&navbar-vertical-collapsed=false"
            + "&palette=default&typography=default",
            ThemeSettingsSerializer.Serialize(ThemeSettings.Default));
    }

    [Fact]
    public void Deserialize_SerializedValue_RecoversSameConfiguration()
    {
        var texto = ThemeSettingsSerializer.Serialize(Completa);

        Assert.Equal(Completa, ThemeSettingsSerializer.Deserialize(texto, ThemeSettings.Default));
    }

    [Fact]
    public void Deserialize_UrlEncoded_Decodes()
    {
        var cookie = Uri.EscapeDataString(ThemeSettingsSerializer.Serialize(Completa));

        Assert.Equal(Completa, ThemeSettingsSerializer.Deserialize(cookie, ThemeSettings.Default));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("basura")]
    [InlineData("color-scheme=morado&rtl=quizas&otra=1")]
    public void Deserialize_MissingOrInvalidValue_ReturnsDefaults(string? valor)
    {
        var defaults = ThemeSettings.Default with { NavbarPosition = NavbarPosition.Combo };

        Assert.Equal(defaults, ThemeSettingsSerializer.Deserialize(valor, defaults));
    }

    [Theory]
    [InlineData("default", null)]
    [InlineData("amethyst", "amethyst")]
    [InlineData("my-palette-2", "my-palette-2")]
    [InlineData("", "initial")]
    [InlineData("a b", "initial")]
    [InlineData("x\"onload", "initial")]
    [InlineData("Amethyst", "initial")]
    public void Deserialize_Palette_AcceptsOnlyValidNames(string token, string? expected)
    {
        var defaults = ThemeSettings.Default with { Palette = "initial" };

        var result = ThemeSettingsSerializer.Deserialize($"color-scheme=dark&palette={Uri.EscapeDataString(token)}", defaults);

        Assert.Equal(expected, result.Palette);
    }

    [Fact]
    public void Deserialize_ValueSavedBeforePalettes_KeepsDefaultPalette()
    {
        var defaults = ThemeSettings.Default with { Palette = "amethyst", Typography = "inter" };

        var result = ThemeSettingsSerializer.Deserialize("color-scheme=dark&rtl=false", defaults);

        Assert.Equal(("amethyst", "inter"), (result.Palette, result.Typography));
    }

    [Fact]
    public void Serialize_InvalidPalette_WritesDefault()
    {
        Assert.Contains("&palette=default&", ThemeSettingsSerializer.Serialize(ThemeSettings.Default with { Palette = "a&rtl=true" }), StringComparison.Ordinal);
    }

    [Fact]
    public void Deserialize_PartialConfiguration_CompletesWithDefaults()
    {
        var defaults = ThemeSettings.Default with { IsRtl = true };

        var resultado = ThemeSettingsSerializer.Deserialize("color-scheme=DARK", defaults);

        Assert.Equal(defaults with { ColorScheme = ColorScheme.Dark }, resultado);
    }

    [Fact]
    public void FromQuery_WithoutThemeControl_ReturnsNull()
    {
        Assert.Null(ThemeSettingsSerializer.FromQuery("?color-scheme=dark", ThemeSettings.Default));
        Assert.Null(ThemeSettingsSerializer.FromQuery(null, ThemeSettings.Default));
    }

    [Fact]
    public void FromQuery_WithThemeControl_ResetsDefaultsAndAppliesParameters()
    {
        var defaults = ThemeSettings.Default with { IsRtl = true };

        var resultado = ThemeSettingsSerializer.FromQuery(
            "?theme-control=true&navigation-type=horizontal&horizontal-navbar-shape=slim&horizontal-navbar-appearance=darker",
            defaults);

        Assert.Equal(defaults with
        {
            NavbarPosition = NavbarPosition.Horizontal,
            NavbarTopShape = NavbarTopShape.Slim,
            NavbarTopStyle = NavbarAppearance.Darker,
        }, resultado);
    }
}
