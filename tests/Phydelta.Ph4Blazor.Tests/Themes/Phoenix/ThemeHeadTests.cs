using AngleSharp.Dom;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

public class ThemeHeadTests : Ph4BlazorTestContext
{
    private const string Css = "_content/Phydelta.Ph4Blazor.Themes.Phoenix/css/";

    public ThemeHeadTests() => Services.AddPh4Blazor().AddPhoenixTheme();

    private static IElement[] HojasDelTema(IRenderedComponent<ThemeHead> cut) =>
        [.. cut.FindAll("link[rel=stylesheet][data-p4b-href-ltr]")];

    [Fact]
    public void Render_ByDefault_EmitsMetaScriptFontAndMainSheetInThatOrder()
    {
        var cut = Render<ThemeHead>();

        var elementos = cut.Nodes.OfType<IElement>()
            .Select(e => $"{e.LocalName}:{e.GetAttribute("rel") ?? e.GetAttribute("name")}")
            .ToArray();
        Assert.Equal(
            ["meta:color-scheme", "script:", "link:preload", "link:stylesheet", "link:stylesheet", "link:stylesheet"],
            elementos);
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
    public void Render_ByDefault_LinksMinifiedLtrSheetWithBothUrls()
    {
        var cut = Render<ThemeHead>();

        var hoja = Assert.Single(HojasDelTema(cut));
        Assert.Equal(Css + "phoenix.min.css", hoja.GetAttribute("href"));
        Assert.Equal(Css + "phoenix.min.css", hoja.GetAttribute(ThemeInitScript.LtrHrefAttribute));
        Assert.Equal(Css + "phoenix.rtl.min.css", hoja.GetAttribute(ThemeInitScript.RtlHrefAttribute));
    }

    [Fact]
    public void Render_CookieWithRtl_LinksRtlSheet()
    {
        Services.AddPh4Blazor().UseThemeCookie((_, _) => "rtl=true");

        var cut = Render<ThemeHead>();

        var hoja = Assert.Single(HojasDelTema(cut));
        Assert.Equal(Css + "phoenix.rtl.min.css", hoja.GetAttribute("href"));
        Assert.Equal(Css + "phoenix.min.css", hoja.GetAttribute(ThemeInitScript.LtrHrefAttribute));
    }

    [Fact]
    public void Render_RtlDefaultTheme_LinksRtlSheet()
    {
        Services.Configure<Ph4BlazorOptions>(o => o.DefaultTheme = ThemeSettings.Default with { IsRtl = true });

        var cut = Render<ThemeHead>();

        Assert.Equal(Css + "phoenix.rtl.min.css", Assert.Single(HojasDelTema(cut)).GetAttribute("href"));
    }

    [Fact]
    public void Render_WithoutMinify_LinksExpandedSheets()
    {
        Services.Configure<PhoenixThemeOptions>(o => o.Minified = false);

        var cut = Render<ThemeHead>();

        var hoja = Assert.Single(HojasDelTema(cut));
        Assert.Equal(Css + "phoenix.css", hoja.GetAttribute("href"));
        Assert.Equal(Css + "phoenix.rtl.css", hoja.GetAttribute(ThemeInitScript.RtlHrefAttribute));
    }

    [Fact]
    public void Render_SelfHostedFont_PreloadsWoff2AndLinksItsSheet()
    {
        var cut = Render<ThemeHead>();

        var precarga = cut.Find("link[rel=preload]");
        Assert.Equal(PhoenixThemeAssets.FontLatin, precarga.GetAttribute("href"));
        Assert.Equal("font", precarga.GetAttribute("as"));
        Assert.Equal("font/woff2", precarga.GetAttribute("type"));
        Assert.True(precarga.HasAttribute("crossorigin"));
        Assert.Single(cut.FindAll($"link[rel=stylesheet][href='{PhoenixThemeAssets.FontStylesheet}']"));
        Assert.DoesNotContain(cut.FindAll("link"),
            l => l.GetAttribute("href")!.Contains("googleapis", StringComparison.Ordinal));
    }

    [Fact]
    public void Render_GoogleFonts_LinksGoogleFontsWithPreconnect()
    {
        Services.Configure<PhoenixThemeOptions>(o => o.Font = PhoenixFont.GoogleFonts);

        var cut = Render<ThemeHead>();

        Assert.Equal(
            ["https://fonts.googleapis.com", "https://fonts.gstatic.com"],
            cut.FindAll("link[rel=preconnect]").Select(l => l.GetAttribute("href")));
        Assert.Single(cut.FindAll("link[rel=stylesheet]"),
            l => l.GetAttribute("href") == PhoenixThemeAssets.GoogleFontsStylesheet);
        Assert.Empty(cut.FindAll("link[rel=preload]"));
        Assert.DoesNotContain(cut.FindAll("link"), l => l.GetAttribute("href") == PhoenixThemeAssets.FontStylesheet);
    }

    [Fact]
    public void Render_WithoutFont_OnlyLinksThemeSheet()
    {
        Services.Configure<PhoenixThemeOptions>(o => o.Font = PhoenixFont.None);

        var cut = Render<ThemeHead>();

        Assert.Equal([Css + "phoenix.min.css", Css + "ph4blazor.css"], cut.FindAll("link").Select(l => l.GetAttribute("href")));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Render_ComponentSheet_ComesLastAndIsSameInLtrAndRtl(bool rtl)
    {
        Services.Configure<Ph4BlazorOptions>(o => o.DefaultTheme = ThemeSettings.Default with { IsRtl = rtl });

        var cut = Render<ThemeHead>();

        var ultima = cut.FindAll("link[rel=stylesheet]")[^1];
        Assert.Equal(PhoenixThemeAssets.ComponentsStylesheet, ultima.GetAttribute("href"));
        Assert.Equal(Css + "ph4blazor.css", PhoenixThemeAssets.ComponentsStylesheet);
        // Logical properties: a single sheet, without the alternative URLs that the direction script switches.
        Assert.False(ultima.HasAttribute(ThemeInitScript.LtrHrefAttribute));
        Assert.False(ultima.HasAttribute(ThemeInitScript.RtlHrefAttribute));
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
        Assert.Equal(PhoenixThemeAssets.Stylesheet, PhoenixThemeAssets.StylesheetPath("phoenix", rtl: false, minified: true));
        Assert.Equal(PhoenixThemeAssets.StylesheetRtl, PhoenixThemeAssets.StylesheetPath("phoenix", rtl: true, minified: true));
        Assert.Equal(Css + "phoenix.rtl.css", PhoenixThemeAssets.StylesheetPath("phoenix", rtl: true, minified: false));
    }
}
