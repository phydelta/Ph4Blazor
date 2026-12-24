using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class AppLauncherTests : Ph4BlazorTestContext
{
    private static readonly AppLauncherItem[] Apps =
    [
        new() { Title = "Correo", Href = "/correo", ImageSrc = "/img/correo.webp" },
        new() { Title = "Slack", Href = "https://slack.com", Target = "_blank", ImageSrc = "/img/slack.webp", ImageWidth = 20 },
        new() { Title = "Mapas", Href = "/mapas", Icon = b => b.AddMarkupContent(0, "<svg class=\"icono\"></svg>") },
        new() { Title = "Otra", Href = "/otra" },
    ];

    private static IElement Toggle(IRenderedComponent<AppLauncher> cut) => cut.Find(".dropdown > .nav-link");

    private static IElement Menu(IRenderedComponent<AppLauncher> cut) => cut.Find(".p4b-app-launcher-menu");

    [Fact]
    public void Render_WithApps_RendersNineDotsAndClosedGrid()
    {
        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps));

        var toggle = Toggle(cut);
        toggle.ShouldHaveAria("label", "Aplicaciones").ShouldHaveAria("expanded", "false");
        Assert.Equal("16", toggle.QuerySelector("svg")!.GetAttribute("width"));
        var menu = Menu(cut);
        menu.ShouldHaveRole("dialog").ShouldHaveAria("label", "Aplicaciones").ShouldNotHaveClasses("show");
        cut.Find(".p4b-app-launcher-menu .card.bg-body-emphasis .card-body.p4b-dropdown-scroll");
        Assert.Equal(4, cut.FindAll(".p4b-app-launcher-menu .row > div > a").Count);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Items_RendersImageIconOrTitleOnly()
    {
        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps));

        var enlaces = cut.FindAll(".p4b-app-launcher-menu .row > div > a");
        Assert.Equal("/correo", enlaces[0].GetAttribute("href"));
        var img = enlaces[0].QuerySelector("img")!;
        Assert.Equal("/img/correo.webp", img.GetAttribute("src"));
        Assert.Equal("", img.GetAttribute("alt"));
        Assert.Equal("30", img.GetAttribute("width"));
        Assert.Equal("_blank", enlaces[1].GetAttribute("target"));
        Assert.Equal("20", enlaces[1].QuerySelector("img")!.GetAttribute("width"));
        Assert.NotNull(enlaces[2].QuerySelector("span[aria-hidden=true] svg.icono"));
        Assert.Equal("Otra", enlaces[3].QuerySelector("p")!.TextContent);
        enlaces[0].QuerySelector("p")!.ShouldHaveClasses("pt-1");
        enlaces[3].QuerySelector("p")!.ShouldNotHaveClasses("pt-1");
    }

    [Fact]
    public void Render_ChildContent_ReplacesGrid()
    {
        var cut = Render<AppLauncher>(p => p
            .Add(c => c.Items, Apps)
            .Add(c => c.ChildContent, (RenderFragment)(b => b.AddMarkupContent(0, "<p id=\"propio\">Mis apps</p>"))));

        cut.Find(".p4b-app-launcher-menu #propio");
        Assert.Empty(cut.FindAll(".p4b-app-launcher-menu .row"));
    }

    [Fact]
    public void Render_OwnIconAndAriaLabel_AppliedToButton()
    {
        var cut = Render<AppLauncher>(p => p
            .Add(c => c.AriaLabel, "Apps")
            .Add(c => c.Icon, (RenderFragment)(b => b.AddMarkupContent(0, "<i id=\"icono\"></i>"))));

        var toggle = Toggle(cut);
        toggle.ShouldHaveAria("label", "Apps");
        Assert.NotNull(toggle.QuerySelector("#icono"));
    }

    [Fact]
    public void Render_Slim_UsesSmallDots()
    {
        var cut = Render<AppLauncher>(p => p.Add(c => c.Slim, true));

        Assert.Equal("10", Toggle(cut).QuerySelector("svg")!.GetAttribute("width"));
    }

    [Fact]
    public void Click_OnDots_OpensGrid()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps));

        Toggle(cut).Click();

        Menu(cut).ShouldHaveClasses("show");
        Toggle(cut).ShouldHaveAria("expanded", "true");
        Assert.Equal(1, js.Llamadas(OverlayJsModule.NavigateFunction));
    }

    [Fact]
    public async Task Dispose_Open_ReleasesDropdownJs()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps));
        Toggle(cut).Click();

        await DisposeComponentsAsync();

        Assert.Equal(1, DesplegableJs.Liberaciones(js.Posicion));
    }

    [Fact]
    public void StaticSsr_WithHref_DotsAreLink()
    {
        UsarStaticSsr();

        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps).Add(c => c.Href, "/aplicaciones"));

        Assert.Equal("/aplicaciones", Toggle(cut).GetAttribute("href"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithoutHref_DotsAreDisabled()
    {
        UsarStaticSsr();

        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps));

        Assert.True(Toggle(cut).HasAttribute("disabled"));
    }

    [Fact]
    public void Prerender_Render_RendersClosedGridWithoutJs()
    {
        UsarPrerender();

        var cut = Render<AppLauncher>(p => p.Add(c => c.Items, Apps).SetAssignedRenderMode(RenderMode.InteractiveServer));

        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Empty(JSInterop.Invocations);
    }
}
