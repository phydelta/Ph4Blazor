using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavbarTopTests : Ph4BlazorTestContext
{
    private static readonly NavMenuItem Inicio = new() { Title = "Inicio", Href = "", Match = NavLinkMatch.All };
    private static readonly NavMenuItem Productos = new() { Title = "Productos", Href = "comercio/productos" };
    private static readonly NavMenuItem Clientes = new() { Title = "Clientes", Href = "crm/clientes" };
    private static readonly NavMenu Menu = new(new NavMenuSection([Inicio]), new NavMenuSection("Apps", [Productos, Clientes]));

    private static void ParametrosDeLaBarra(ComponentParameterCollectionBuilder<NavbarTop> p) => p
        .Add(x => x.Brand, "<span id=\"marca\">Mi app</span>")
        .Add(x => x.Search, "<input id=\"buscar\" />")
        .Add(x => x.End, "<ul id=\"iconos\"></ul>");

    private IRenderedComponent<Ph4Layout> RenderEnLayout(
        NavbarPosition posicion,
        Action<ComponentParameterCollectionBuilder<NavbarTop>>? parametros = null,
        string? url = null)
    {
        if (url is not null)
        {
            Services.GetRequiredService<NavigationManager>().NavigateTo(url);
        }

        return Render<Ph4Layout>(p => p
            .Add(x => x.Menu, Menu)
            .Add(x => x.Position, posicion)
            .Add(x => x.VerticalNav, (RenderFragment)(b =>
            {
                b.OpenComponent<NavbarVertical>(0);
                b.AddComponentParameter(1, nameof(NavbarVertical.ShowCollapseToggle), false);
                b.CloseComponent();
            }))
            .Add<NavbarTop>(x => x.TopNav, n =>
            {
                ParametrosDeLaBarra(n);
                parametros?.Invoke(n);
            }));
    }

    private IRenderedComponent<NavbarTop> RenderSolo(Action<ComponentParameterCollectionBuilder<NavbarTop>>? parametros = null) =>
        Render<NavbarTop>(p =>
        {
            ParametrosDeLaBarra(p);
            parametros?.Invoke(p);
        });

    [Fact]
    public void Render_VerticalPosition_BarAlwaysExpandedWithLogoSearchAndIcons()
    {
        var cut = RenderEnLayout(NavbarPosition.Vertical);

        var nav = cut.Find("nav.navbar-top");
        Assert.Equal("navbarDefault", nav.Id);
        nav.ShouldHaveClasses("navbar", "navbar-top", "fixed-top", "navbar-expand").ShouldNotHaveClasses("navbar-expand-lg", "navbar-slim");
        nav.ShouldHaveAria("label", "Barra superior");
        var barra = cut.Find("nav.navbar-top > div.collapse.navbar-collapse.justify-content-between");
        Assert.Equal(["navbar-logo", "d-none d-lg-block", ""], barra.Children.Select(c => c.ClassName ?? ""));
        cut.Find("nav.navbar-top .navbar-logo > button.navbar-toggler").ShouldHaveAria("controls", "navbarVerticalCollapse");
        var marca = cut.Find("nav.navbar-top .navbar-logo > a.navbar-brand");
        marca.ShouldHaveClasses("me-1", "me-sm-3");
        Assert.Equal("", marca.GetAttribute("href"));
        Assert.NotNull(marca.QuerySelector("#marca"));
        Assert.NotNull(barra.QuerySelector(".d-none.d-lg-block > #buscar"));
        Assert.Empty(cut.FindAll("nav.navbar-top .navbar-nav-top"));
    }

    [Fact]
    public void Render_NarrowVerticalPosition_NoSearchAndPhoenixId()
    {
        var cut = RenderEnLayout(NavbarPosition.Vertical, p => p.Add(x => x.Shape, NavbarTopShape.Slim));

        var nav = cut.Find("nav.navbar-top");
        Assert.Equal("topNavSlim", nav.Id);
        nav.ShouldHaveClasses("navbar-slim", "navbar-expand").ShouldNotHaveClasses("justify-content-between");
        Assert.Empty(cut.FindAll("#buscar"));
        cut.Find("a.navbar-brand").ShouldNotHaveClasses("me-1");
    }

    [Fact]
    public void Render_HorizontalPosition_LogoMenuIconsWithPhoenixPanel()
    {
        var cut = RenderEnLayout(NavbarPosition.Horizontal);

        var nav = cut.Find("nav.navbar-top");
        Assert.Equal("navbarTop", nav.Id);
        nav.ShouldHaveClasses("navbar-expand-lg").ShouldNotHaveClasses("navbar-expand");
        Assert.Equal(3, nav.Children.Length);
        nav.Children[0].ShouldHaveClasses("navbar-logo");
        var panel = nav.Children[1];
        Assert.Equal("navbarTopCollapse", panel.Id);
        panel.ShouldHaveClasses("collapse", "navbar-collapse", "navbar-top-collapse", "order-1", "order-lg-0", "justify-content-center")
            .ShouldNotHaveClasses("show");
        Assert.NotNull(panel.QuerySelector(":scope > ul.navbar-nav.navbar-nav-top"));
        Assert.Equal("iconos", nav.Children[2].Id);
        cut.Find("button.navbar-toggler").ShouldHaveAria("controls", "navbarTopCollapse");
        Assert.Empty(cut.FindAll("#buscar"));
    }

    [Fact]
    public void Render_NarrowHorizontalPosition_SlimAndJustifyContentBetween()
    {
        var cut = RenderEnLayout(NavbarPosition.Horizontal, p => p.Add(x => x.Shape, NavbarTopShape.Slim));

        var nav = cut.Find("nav.navbar-top");
        Assert.Equal("navbarTopSlim", nav.Id);
        nav.ShouldHaveClasses("navbar-slim", "justify-content-between", "navbar-expand-lg");
    }

    [Fact]
    public void Render_ComboPosition_HamburgerOpensSideWithMenuCopy()
    {
        var cut = RenderEnLayout(NavbarPosition.Combo);

        Assert.Equal("navbarCombo", cut.Find("nav.navbar-top").Id);
        cut.Find("button.navbar-toggler").ShouldHaveAria("controls", "navbarVerticalCollapse");
        var copia = cut.Find("nav.navbar-vertical div.move-container");
        copia.ShouldHaveClasses("d-lg-none");
        Assert.NotNull(copia.QuerySelector(":scope > div.navbar-vertical-divider > hr.navbar-vertical-hr"));
        var lista = copia.QuerySelector(":scope > ul.navbar-nav-top")!;
        Assert.False(lista.HasAttribute("data-p4b-nav-overflow"));
        Assert.False(lista.HasAttribute("data-p4b-nav-hover"));
        Assert.All(lista.QuerySelectorAll("[id]"), e => Assert.StartsWith("navbarComboMenu-", e.Id, StringComparison.Ordinal));
        Assert.Equal(2, cut.FindAll("ul.navbar-nav-top").Count);
    }

    [Theory]
    [InlineData(NavbarPosition.Vertical)]
    [InlineData(NavbarPosition.Horizontal)]
    [InlineData(NavbarPosition.Dual)]
    public void Render_WithoutCombo_SideHasNoMenuCopy(NavbarPosition posicion)
    {
        var cut = RenderEnLayout(posicion);

        Assert.Empty(cut.FindAll(".move-container"));
    }

    [Fact]
    public void Render_DualPosition_TwoRowsAndNoNarrowShape()
    {
        var cut = RenderEnLayout(NavbarPosition.Dual, p => p.Add(x => x.Shape, NavbarTopShape.Slim));

        var nav = cut.Find("nav.navbar-top");
        Assert.Equal("dualNav", nav.Id);
        nav.ShouldHaveClasses("navbar-expand-lg").ShouldNotHaveClasses("navbar-slim");
        var contenedor = cut.Find("nav.navbar-top > div.w-100");
        var primera = contenedor.Children[0];
        primera.ShouldHaveClasses("d-flex", "flex-between-center", "dual-nav-first-layer");
        Assert.Equal(["navbar-logo", "d-none d-lg-block", ""], primera.Children.Select(c => c.ClassName ?? ""));
        var panel = contenedor.Children[1];
        Assert.Equal("navbarTopCollapse", panel.Id);
        panel.ShouldHaveClasses("navbar-top-collapse", "justify-content-center").ShouldNotHaveClasses("order-1");
        cut.Find("button.navbar-toggler").ShouldHaveAria("controls", "navbarTopCollapse");
    }

    [Fact]
    public void Click_HamburgerInHorizontal_OpensMenuAndNavigationCloses()
    {
        var cut = RenderEnLayout(NavbarPosition.Horizontal, url: "comercio/productos");

        cut.Find("button.navbar-toggler").Click();

        cut.Find("#navbarTopCollapse").ShouldHaveClasses("show");
        cut.Find("button.navbar-toggler").ShouldHaveAria("expanded", "true");
        Assert.True(cut.Instance.Context.IsTopNavOpen);
        Assert.False(cut.Instance.Context.IsVerticalNavOpen);

        Services.GetRequiredService<NavigationManager>().NavigateTo("crm/clientes");

        cut.WaitForAssertion(() => cut.Find("#navbarTopCollapse").ShouldNotHaveClasses("show"));
    }

    [Fact]
    public void Click_HamburgerInCombo_DoesNotOpenTopPanel()
    {
        var cut = RenderEnLayout(NavbarPosition.Combo);

        cut.Find("button.navbar-toggler").Click();

        cut.Find("#navbarVerticalCollapse").ShouldHaveClasses("show");
        cut.Find("#navbarTopCollapse").ShouldNotHaveClasses("show");
    }

    [Fact]
    public void Render_WithActiveRoute_MarksTopMenuLink()
    {
        var cut = RenderEnLayout(NavbarPosition.Horizontal, url: "crm/clientes");

        var activos = cut.FindAll("nav.navbar-top a[aria-current=page]");
        Assert.NotEmpty(activos);
        Assert.All(activos, a => Assert.Contains("Clientes", a.TextContent, StringComparison.Ordinal));
    }

    [Fact]
    public void Render_OutsideLayout_UsesThemePositionShapeAndAppearance()
    {
        var ajustes = ThemeSettings.Default with
        {
            NavbarPosition = NavbarPosition.Horizontal,
            NavbarTopShape = NavbarTopShape.Slim,
            NavbarTopStyle = NavbarAppearance.Darker,
        };

        var cut = Render<CascadingValue<ThemeSettings>>(p => p
            .Add(x => x.Value, ajustes)
            .AddChildContent<NavbarTop>(n => n.Add(x => x.Menu, Menu)));

        var nav = cut.Find("nav");
        Assert.Equal("navbarTopSlim", nav.Id);
        nav.ShouldHaveClasses("navbar-slim", "navbar-expand-lg");
        Assert.Equal("darker", nav.GetAttribute("data-navbar-appearance"));
        Assert.NotNull(cut.Find("#navbarTopCollapse > ul.navbar-nav-top"));
    }

    [Fact]
    public void Render_WithParameters_PreferredOverTheme()
    {
        var ajustes = ThemeSettings.Default with { NavbarTopShape = NavbarTopShape.Slim, NavbarTopStyle = NavbarAppearance.Darker };

        var cut = Render<CascadingValue<ThemeSettings>>(p => p
            .Add(x => x.Value, ajustes)
            .AddChildContent<NavbarTop>(n => n
                .Add(x => x.Position, NavbarPosition.Dual)
                .Add(x => x.Shape, NavbarTopShape.Default)
                .Add(x => x.Appearance, NavbarAppearance.Default)));

        var nav = cut.Find("nav");
        Assert.Equal("dualNav", nav.Id);
        nav.ShouldNotHaveClasses("navbar-slim");
        Assert.False(nav.HasAttribute("data-navbar-appearance"));
    }

    [Fact]
    public void Render_Default_VerticalPositionWithoutAppearance()
    {
        var cut = RenderSolo();

        var nav = cut.Find("nav");
        Assert.Equal("navbarDefault", nav.Id);
        Assert.False(nav.HasAttribute("data-navbar-appearance"));
        Assert.False(nav.HasAttribute("data-p4b-scroll-shadow"));
        Assert.False(nav.HasAttribute("data-p4b-scroll-soft"));
    }

    [Fact]
    public void Render_WithBreakpoint_ChangesNavbarExpand()
    {
        var cut = RenderSolo(p => p.Add(x => x.Position, NavbarPosition.Horizontal).Add(x => x.Breakpoint, Breakpoint.ExtraLarge));

        cut.Find("nav").ShouldHaveClasses("navbar-expand-xl").ShouldNotHaveClasses("navbar-expand-lg");
    }

    [Fact]
    public void Render_WithShadowOnScroll_AttributesForScript()
    {
        var cut = RenderSolo(p => p.Add(x => x.ScrollEffect, NavbarScrollEffect.Shadow).Add(x => x.ScrollOffset, 40));

        var nav = cut.Find("nav");
        Assert.Equal("navbar-shadow", nav.GetAttribute("data-p4b-scroll-shadow"));
        Assert.Equal("40", nav.GetAttribute("data-p4b-scroll-offset"));
        Assert.False(nav.HasAttribute("data-p4b-scroll-soft"));
        nav.ShouldNotHaveClasses("navbar-shadow", "navbar-soft");
    }

    [Fact]
    public void Render_WithBackgroundOnScroll_ClassAndAttributeForScript()
    {
        var cut = RenderSolo(p => p.Add(x => x.ScrollEffect, NavbarScrollEffect.Soft));

        var nav = cut.Find("nav");
        nav.ShouldHaveClasses("navbar-soft");
        Assert.True(nav.HasAttribute("data-p4b-scroll-soft"));
        Assert.False(nav.HasAttribute("data-p4b-scroll-shadow"));
    }

    [Fact]
    public void Render_WithoutTogglerOrBrand_OnlyEmptyLogo()
    {
        var cut = Render<NavbarTop>(p => p.Add(x => x.ShowToggler, false));

        Assert.Empty(cut.Find(".navbar-logo").Children);
    }

    [Fact]
    public void Render_WithBrandHrefAndMenuOptions_PassesThem()
    {
        var cut = RenderSolo(p => p
            .Add(x => x.Position, NavbarPosition.Horizontal)
            .Add(x => x.Menu, Menu)
            .Add(x => x.BrandHref, "/inicio")
            .Add(x => x.OpenOnHover, false)
            .Add(x => x.ShowMore, false));

        Assert.Equal("/inicio", cut.Find("a.navbar-brand").GetAttribute("href"));
        var lista = cut.Find("ul.navbar-nav-top");
        Assert.False(lista.HasAttribute("data-p4b-nav-hover"));
        Assert.False(lista.HasAttribute("data-p4b-nav-overflow"));
    }

    [Fact]
    public void Render_WithIdClassStyleAttributesAndChildContent_CombinesOnNav()
    {
        var cut = RenderSolo(p => p
            .Add(x => x.Id, "barra")
            .Add(x => x.Class, "navbar extra")
            .Add(x => x.Style, "z-index: 5")
            .Add(x => x.AriaLabel, "Cabecera")
            .AddUnmatched("data-prueba", "1")
            .AddChildContent("<div id=\"extra\"></div>"));

        var nav = cut.Find("nav");
        Assert.Equal("barra", nav.Id);
        nav.ShouldHaveClasses("navbar-top", "extra").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Cabecera");
        Assert.Equal("z-index: 5", nav.GetAttribute("style"));
        Assert.Equal("1", nav.GetAttribute("data-prueba"));
        Assert.Equal("extra", nav.Children[^1].Id);
    }

    [Fact]
    public void Render_InStaticSsr_SameMarkupWithScriptAttributes()
    {
        UsarStaticSsr();

        var cut = RenderEnLayout(NavbarPosition.Horizontal);

        Assert.Equal("", cut.Find("button.navbar-toggler").GetAttribute("data-p4b-collapse"));
        Assert.NotEmpty(cut.FindAll("nav.navbar-top [data-p4b-nav-dropdown]"));
        Assert.Equal("navbarTop", cut.Find("nav.navbar-top").Id);
    }
}
