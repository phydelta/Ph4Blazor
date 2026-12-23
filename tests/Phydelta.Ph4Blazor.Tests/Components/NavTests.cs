using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersNavListWithNavItems()
    {
        var cut = Render<Nav>(p => p.AddChildContent<NavItem>(i => i.Add(x => x.Href, "#").Add(x => x.Active, true).AddChildContent("Activo"))
            .AddChildContent<NavItem>(i => i.Add(x => x.Href, "#").AddChildContent("Enlace")));

        cut.MarkupMatches("""
            <ul class="nav">
              <li class="nav-item"><a class="nav-link active" href="#" aria-current="page">Activo</a></li>
              <li class="nav-item"><a class="nav-link" href="#">Enlace</a></li>
            </ul>
            """);
    }

    [Theory]
    [InlineData("componentes/scrollspy?modo=ssr", "componentes/scrollspy?modo=ssr#seccion")]
    [InlineData("componentes/scrollspy#otra", "componentes/scrollspy#seccion")]
    [InlineData("", "#seccion")]
    public void Href_PageAnchor_ResolvesAgainstCurrentPageNotBase(string actual, string esperado)
    {
        // With <base href="/"> the browser would resolve "#seccion" against the root and leave the page.
        Services.GetRequiredService<NavigationManager>().NavigateTo(actual);

        var cut = Render<NavItem>(p => p.Add(x => x.Href, "#seccion").AddChildContent("Sección"));

        Assert.Equal(esperado, cut.Find("a").GetAttribute("href"));
    }

    [Fact]
    public void Href_NotAnAnchor_RendersAsIs()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("componentes/scrollspy");

        var cut = Render<NavItem>(p => p.Add(x => x.Href, "pedidos#lista").AddChildContent("Pedidos"));

        Assert.Equal("pedidos#lista", cut.Find("a").GetAttribute("href"));
    }

    [Theory]
    [InlineData(NavVariant.Default, false, NavFill.None, "nav")]
    [InlineData(NavVariant.Tabs, false, NavFill.None, "nav nav-tabs")]
    [InlineData(NavVariant.Pills, false, NavFill.Fill, "nav nav-pills nav-fill")]
    [InlineData(NavVariant.Pills, false, NavFill.Justified, "nav nav-pills nav-justified")]
    [InlineData(NavVariant.Underline, true, NavFill.None, "nav nav-underline flex-column")]
    [InlineData(NavVariant.Segmented, false, NavFill.None, "nav p4b-nav-segmented")]
    public void Render_VariantOrientationAndDistribution_UsesClasses(NavVariant variante, bool vertical, NavFill reparto, string esperado)
    {
        var cut = Render<Nav>(p => p.Add(n => n.Variant, variante).Add(n => n.Vertical, vertical).Add(n => n.Fill, reparto));

        Assert.Equal(esperado, cut.Find("ul").GetAttribute("class"));
    }

    [Fact]
    public void Render_NavWithClassAndAttributes_CombinesWithoutDuplicates()
    {
        var cut = Render<Nav>(p => p.Add(n => n.Class, "nav mb-3").Add(n => n.Id, "menu").AddUnmatched("aria-label", "Secciones"));

        cut.Find("ul#menu").ShouldHaveClasses("nav", "mb-3").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Secciones");
    }

    [Fact]
    public void Render_NavItemWithClassAndAttributes_GoToLinkAndItemClassToLi()
    {
        var cut = Render<NavItem>(p => p.Add(x => x.Href, "/a").Add(x => x.Class, "px-2 nav-link").Add(x => x.ItemClass, "ms-auto")
            .Add(x => x.Id, "enlace").AddUnmatched("title", "Título"));

        cut.Find("li").ShouldHaveClasses("nav-item", "ms-auto");
        var a = cut.Find("li > a#enlace").ShouldHaveClasses("nav-link", "px-2").ShouldHaveNoDuplicateClasses();
        Assert.Equal("Título", a.GetAttribute("title"));
    }

    [Fact]
    public void Render_DisabledLink_NoHrefWithAriaDisabledAndTabindex()
    {
        var cut = Render<NavItem>(p => p.Add(x => x.Href, "/a").Add(x => x.Disabled, true).AddChildContent("No"));

        var a = cut.Find("a").ShouldHaveClasses("nav-link", "disabled").ShouldHaveAria("disabled", "true");
        Assert.False(a.HasAttribute("href"));
        Assert.Equal("-1", a.GetAttribute("tabindex"));
    }

    [Fact]
    public void Render_ConsumerTabindex_IsKeptWhenNotDisabled()
    {
        var cut = Render<NavItem>(p => p.Add(x => x.Href, "/a").AddUnmatched("tabindex", "3"));

        Assert.Equal("3", cut.Find("a").GetAttribute("tabindex"));
    }

    [Fact]
    public void Render_WithoutHref_RendersButtonThatFiresOnClick()
    {
        var clics = 0;
        var cut = Render<NavItem>(p => p.Add(x => x.OnClick, () => clics++).AddChildContent("Botón"));

        var boton = cut.Find("li > button.nav-link");
        Assert.Equal("button", boton.GetAttribute("type"));
        boton.Click();
        Assert.Equal(1, clics);
    }

    [Fact]
    public void Render_ButtonWithOnClickInStaticSsr_RendersDisabled()
    {
        UsarStaticSsr();

        var cut = Render<NavItem>(p => p.Add(x => x.OnClick, () => { }).AddChildContent("Botón"));

        Assert.True(cut.Find("button.nav-link").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_ButtonWithOnClickInPrerender_RendersEnabled()
    {
        UsarPrerender();

        var cut = Render<NavItem>(p => p.Add(x => x.OnClick, () => { }).AddChildContent("Botón")
            .SetAssignedRenderMode(RenderMode.InteractiveWebAssembly));

        Assert.False(cut.Find("button.nav-link").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_LinkWithOnClickInStaticSsr_KeepsHref()
    {
        UsarStaticSsr();

        var cut = Render<NavItem>(p => p.Add(x => x.Href, "/pedidos").Add(x => x.OnClick, () => { }).AddChildContent("Pedidos"));

        var enlace = cut.Find("a.nav-link");
        Assert.Equal("/pedidos", enlace.GetAttribute("href"));
        Assert.False(enlace.HasAttribute("aria-disabled"));
    }

    [Fact]
    public void Render_LinkWithMatchInStaticSsr_MarkedActiveByUrl()
    {
        UsarStaticSsr();
        Services.GetRequiredService<NavigationManager>().NavigateTo("pedidos");

        var cut = Render<NavItem>(p => p.Add(x => x.Href, "pedidos").Add(x => x.Match, NavLinkMatch.All).AddChildContent("Pedidos"));

        Assert.Equal("page", cut.Find("a").ShouldHaveClasses("active").GetAttribute("aria-current"));
    }

    [Fact]
    public void Click_DisabledButton_DoesNotFireOnClick()
    {
        var clics = 0;
        var cut = Render<NavItem>(p => p.Add(x => x.OnClick, () => clics++).Add(x => x.Disabled, true));

        var boton = cut.Find("button");
        Assert.True(boton.HasAttribute("disabled"));
        boton.Click();
        Assert.Equal(0, clics);
    }

    [Theory]
    [InlineData("pedidos", NavLinkMatch.All, "http://localhost/pedidos", true)]
    [InlineData("pedidos", NavLinkMatch.All, "http://localhost/pedidos/?filtro=1#x", true)]
    [InlineData("pedidos", NavLinkMatch.All, "http://localhost/pedidos/3", false)]
    [InlineData("pedidos", NavLinkMatch.Prefix, "http://localhost/pedidos/3", true)]
    [InlineData("pedidos", NavLinkMatch.Prefix, "http://localhost/pedidosviejos", false)]
    [InlineData("pedidos", NavLinkMatch.All, "http://localhost/clientes", false)]
    public void Render_WithMatch_IsActiveByUrl(string href, NavLinkMatch match, string url, bool activo)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(url);

        var cut = Render<NavItem>(p => p.Add(x => x.Href, href).Add(x => x.Match, match));

        Assert.Equal(activo, cut.Find("a").ClassList.Contains("active"));
        Assert.Equal(activo ? "page" : null, cut.Find("a").GetAttribute("aria-current"));
    }

    [Fact]
    public void LocationChanged_WithMatch_UpdatesActiveState()
    {
        var navegacion = Services.GetRequiredService<NavigationManager>();
        var cut = Render<NavItem>(p => p.Add(x => x.Href, "pedidos").Add(x => x.Match, NavLinkMatch.Prefix));
        Assert.False(cut.Find("a").ClassList.Contains("active"));

        navegacion.NavigateTo("pedidos/7");

        cut.WaitForAssertion(() => Assert.True(cut.Find("a").ClassList.Contains("active")));
    }

    [Fact]
    public void Render_WithoutMatch_DoesNotDependOnUrl()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("pedidos");

        var cut = Render<NavItem>(p => p.Add(x => x.Href, "pedidos"));

        Assert.False(cut.Find("a").ClassList.Contains("active"));
    }

    [Fact]
    public async Task Dispose_WithMatch_StopsListeningToNavigation()
    {
        var navegacion = Services.GetRequiredService<NavigationManager>();
        Render<NavItem>(p => p.Add(x => x.Href, "pedidos").Add(x => x.Match, NavLinkMatch.All));

        await DisposeComponentsAsync();

        navegacion.NavigateTo("pedidos"); // must not throw when there is no component
    }
}
