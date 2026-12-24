using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Theming;

public class ThemeInitScriptTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_ByDefault_EmitsScriptWithKeyAndDefaultValues()
    {
        var cut = Render<ThemeInitScript>();

        var script = cut.Find("script");
        Assert.Equal(Ph4BlazorOptions.DefaultThemeStorageKey, script.GetAttribute("data-key"));
        Assert.Equal(ThemeSettingsSerializer.Serialize(ThemeSettings.Default), script.GetAttribute("data-defaults"));
        Assert.False(script.HasAttribute("nonce"));
        Assert.Contains("data-bs-theme", script.TextContent, StringComparison.Ordinal);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Script_SheetsWithRtlVersion_UsesPublishedAttributes()
    {
        // The script builds 'data-p4b-href-' + dir: the constants must follow that pattern.
        Assert.Equal("data-p4b-href-ltr", ThemeInitScript.LtrHrefAttribute);
        Assert.Equal("data-p4b-href-rtl", ThemeInitScript.RtlHrefAttribute);
        Assert.Contains(
            $"link[{ThemeInitScript.LtrHrefAttribute}][{ThemeInitScript.RtlHrefAttribute}]",
            ThemeInitScript.Script,
            StringComparison.Ordinal);
        Assert.Contains("'data-p4b-href-' + targetDir", ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_WithVariants_GivesTheirNamesToTheScript()
    {
        Services.Configure<Ph4BlazorOptions>(o =>
        {
            o.Palettes.Add(new ThemeVariant("one", "One"));
            o.Palettes.Add(new ThemeVariant("two", "Two"));
        });

        var script = Render<ThemeInitScript>().Find("script");

        Assert.Equal("one two", script.GetAttribute("data-palettes"));
        Assert.False(script.HasAttribute("data-typographies"));
    }

    [Fact]
    public void Script_PaletteAndTypography_AreRestoredAndAppliedInPlace()
    {
        Assert.Contains("'data-p4b-palette': variant('palette')", ThemeInitScript.Script, StringComparison.Ordinal);
        Assert.Contains("'data-p4b-typography': variant('typography')", ThemeInitScript.Script, StringComparison.Ordinal);
        Assert.Contains("'data-p4b-palette', 'data-p4b-typography']", ThemeInitScript.Script, StringComparison.Ordinal);
        Assert.Contains("inPlace = ['color-scheme', 'rtl', 'palette', 'typography']", ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_WithOptionsAndNonce_ReflectsThemInAttributes()
    {
        Services.Configure<Ph4BlazorOptions>(o =>
        {
            o.ThemeStorageKey = "mi-tema";
            o.DefaultTheme = ThemeSettings.Default with { ColorScheme = ColorScheme.Auto };
        });

        var cut = Render<ThemeInitScript>(p => p.Add(c => c.Nonce, "abc"));

        var script = cut.Find("script");
        Assert.Equal("mi-tema", script.GetAttribute("data-key"));
        Assert.Equal("abc", script.GetAttribute("nonce"));
        Assert.StartsWith("color-scheme=auto&", script.GetAttribute("data-defaults"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("[data-p4b-collapse]")]
    [InlineData("[data-p4b-navbar-vertical-toggle]")]
    [InlineData("data-p4b-collapsed-icon")]
    [InlineData("'navbar-vertical-collapsed', String(!collapsed)")]
    public void Script_HandlesSideMenuControlsWithoutInteractivity(string fragmento)
    {
        Assert.Contains(fragmento, ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("[data-p4b-nav-dropdown]")]
    [InlineData("[data-p4b-nav-hover] > li > [data-p4b-nav-dropdown]")]
    [InlineData("[data-p4b-nav-overflow]")]
    [InlineData("[data-p4b-nav-more]")]
    [InlineData("[data-p4b-nav-more-item]")]
    [InlineData("[data-p4b-nav-menu] a[href]")]
    [InlineData("'Escape'")]
    [InlineData("[data-p4b-scroll-shadow]")]
    [InlineData("data-p4b-scroll-offset")]
    [InlineData("[data-p4b-scroll-soft]")]
    [InlineData("--p4b-scroll-progress")]
    public void Script_HandlesTopMenuAndScrollEffects(string fragmento)
    {
        Assert.Contains(fragmento, ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Fact]
    public void Script_DualNavbar_DoesNotApplyNarrowShape()
    {
        Assert.Contains("=== 'slim' && nav !== 'dual-nav' ? 'slim' : 'default'", ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Fact]
    public void Script_AcceptsDualAliasAsServer()
    {
        // ThemeSettingsSerializer accepts "dual" as well as "dual-nav"; the script must still set data-navigation-type="dual".
        Assert.Contains("if (nav === 'dual') nav = 'dual-nav';", ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("input[data-p4b-theme-setting]")]
    [InlineData("el.type === 'checkbox' ? value === 'true' : el.value === value")]
    [InlineData("var inPlace = ['color-scheme', 'rtl', 'palette', 'typography'];")]
    [InlineData("if (inPlace.indexOf(setting) < 0) location.reload();")]
    [InlineData("[data-p4b-theme-reset]")]
    public void Script_HandlesSettingsPanelWithoutInteractivity(string fragmento)
    {
        Assert.Contains(fragmento, ThemeInitScript.Script, StringComparison.Ordinal);
    }

    [Fact]
    public void Script_Reset_SavesAndAppliesDefaultsBeforeReloading()
    {
        Assert.Contains("write(defaults);\n    apply(defaults);\n    location.reload();", ThemeInitScript.Script.ReplaceLineEndings("\n"), StringComparison.Ordinal);
    }
}
