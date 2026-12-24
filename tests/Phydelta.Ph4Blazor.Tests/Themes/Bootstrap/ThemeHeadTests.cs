using AngleSharp.Dom;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

public class ThemeHeadTests : Ph4BlazorTestContext
{
    private const string Css = "_content/Phydelta.Ph4Blazor.Themes.Bootstrap/css/";

    public ThemeHeadTests() => Services.AddPh4Blazor().AddBootstrapTheme();

    private static IElement HojaDeBootstrap(IRenderedComponent<ThemeHead> cut) =>
        cut.Find("link[rel=stylesheet][data-p4b-href-ltr]");

    [Fact]
    public void Render_ByDefault_EmitsMetaScriptBootstrapAndCompatInThatOrder()
    {
        var cut = Render<ThemeHead>();

        var elementos = cut.Nodes.OfType<IElement>()
            .Select(e => $"{e.LocalName}:{e.GetAttribute("rel") ?? e.GetAttribute("name")}")
            .ToArray();
        Assert.Equal(["meta:color-scheme", "script:", "link:stylesheet", "link:stylesheet"], elementos);
        Assert.Equal(
            [Css + "bootstrap.min.css", Css + "ph4blazor-compat.css"],
            cut.FindAll("link").Select(l => l.GetAttribute("href")));
        Assert.Equal("light dark", cut.Find("meta[name=color-scheme]").GetAttribute("content"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_ByDefault_ScriptComesBeforeAllLinks()
    {
        var cut = Render<ThemeHead>();

        var script = cut.Find("script");
        Assert.All(cut.FindAll("link"), link =>
            Assert.True(script.CompareDocumentPosition(link).HasFlag(DocumentPositions.Following)));
    }

    [Fact]
    public void Render_ByDefault_LinksMinifiedLtrBootstrapWithBothUrls()
    {
        var cut = Render<ThemeHead>();

        var hoja = HojaDeBootstrap(cut);
        Assert.Equal(Css + "bootstrap.min.css", hoja.GetAttribute("href"));
        Assert.Equal(Css + "bootstrap.min.css", hoja.GetAttribute(ThemeInitScript.LtrHrefAttribute));
        Assert.Equal(Css + "bootstrap.rtl.min.css", hoja.GetAttribute(ThemeInitScript.RtlHrefAttribute));
    }

    [Fact]
    public void Render_ByDefault_CompatLayerDoesNotChangeWithDirection()
    {
        var cut = Render<ThemeHead>();

        var compat = Assert.Single(cut.FindAll($"link[href='{BootstrapThemeAssets.CompatStylesheet}']"));
        Assert.False(compat.HasAttribute(ThemeInitScript.LtrHrefAttribute));
        Assert.False(compat.HasAttribute(ThemeInitScript.RtlHrefAttribute));
    }

    [Fact]
    public void Render_CookieWithRtl_LinksBootstrapRtlAndSameCompat()
    {
        Services.AddPh4Blazor().UseThemeCookie((_, _) => "rtl=true");

        var cut = Render<ThemeHead>();

        var hoja = HojaDeBootstrap(cut);
        Assert.Equal(Css + "bootstrap.rtl.min.css", hoja.GetAttribute("href"));
        Assert.Equal(Css + "bootstrap.min.css", hoja.GetAttribute(ThemeInitScript.LtrHrefAttribute));
        Assert.Single(cut.FindAll($"link[href='{BootstrapThemeAssets.CompatStylesheet}']"));
    }

    [Fact]
    public void Render_RtlDefaultTheme_LinksBootstrapRtl()
    {
        Services.Configure<Ph4BlazorOptions>(o => o.DefaultTheme = ThemeSettings.Default with { IsRtl = true });

        var cut = Render<ThemeHead>();

        Assert.Equal(Css + "bootstrap.rtl.min.css", HojaDeBootstrap(cut).GetAttribute("href"));
    }

    [Fact]
    public void Render_WithoutMinify_LinksExpandedBootstrap()
    {
        Services.Configure<BootstrapThemeOptions>(o => o.Minified = false);

        var cut = Render<ThemeHead>();

        var hoja = HojaDeBootstrap(cut);
        Assert.Equal(Css + "bootstrap.css", hoja.GetAttribute("href"));
        Assert.Equal(Css + "bootstrap.rtl.css", hoja.GetAttribute(ThemeInitScript.RtlHrefAttribute));
        Assert.Single(cut.FindAll($"link[href='{BootstrapThemeAssets.CompatStylesheet}']"));
    }

    [Fact]
    public void Render_WithoutCompat_OnlyLinksBootstrap()
    {
        Services.Configure<BootstrapThemeOptions>(o => o.IncludeCompat = false);

        var cut = Render<ThemeHead>();

        Assert.Equal([Css + "bootstrap.min.css"], cut.FindAll("link").Select(l => l.GetAttribute("href")));
    }

    [Fact]
    public void Render_ByDefault_LinksNoFont()
    {
        var cut = Render<ThemeHead>();

        Assert.Empty(cut.FindAll("link[rel=preload], link[rel=preconnect]"));
        Assert.DoesNotContain(cut.FindAll("link"),
            l => l.GetAttribute("href")!.Contains("font", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Render_WithVariants_LinksLayerAndTheirSheetsAfterCompat()
    {
        Services.Configure<Ph4BlazorOptions>(o =>
        {
            o.Palettes.Add(BootstrapPalettes.Amethyst);
            o.Palettes.Add(new ThemeVariant("own", "Own", "css/own.css"));
            o.Palettes.Add(new ThemeVariant("linked-by-the-app", "Linked by the app"));
            o.Typographies.Add(BootstrapTypographies.Editorial);
        });

        var cut = Render<ThemeHead>();

        Assert.Equal(
            [
                Css + "bootstrap.min.css", Css + "ph4blazor-compat.css", Css + "ph4blazor-variants.css",
                Css + "palettes/amethyst.css", "css/own.css", Css + "typographies/editorial.css",
            ],
            cut.FindAll("link").Select(l => l.GetAttribute("href")));
    }

    [Fact]
    public void Render_WithNonce_PassesItToScript()
    {
        var cut = Render<ThemeHead>(p => p.Add(c => c.Nonce, "abc"));

        Assert.Equal("abc", cut.Find("script").GetAttribute("nonce"));
    }

    [Fact]
    public void StylesheetPath_ByDirectionAndMinified_BuildsPath()
    {
        Assert.Equal(BootstrapThemeAssets.Stylesheet, BootstrapThemeAssets.StylesheetPath(rtl: false, minified: true));
        Assert.Equal(BootstrapThemeAssets.StylesheetRtl, BootstrapThemeAssets.StylesheetPath(rtl: true, minified: true));
        Assert.Equal(Css + "bootstrap.css", BootstrapThemeAssets.StylesheetPath(rtl: false, minified: false));
        Assert.Equal(Css + "bootstrap.rtl.css", BootstrapThemeAssets.StylesheetPath(rtl: true, minified: false));
    }
}
