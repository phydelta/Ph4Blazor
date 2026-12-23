using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavbarVerticalTests : Ph4BlazorTestContext
{
    private static readonly NavMenuItem Inicio = new() { Title = "Inicio", Href = "", Match = NavLinkMatch.All };
    private static readonly NavMenuItem Productos = new() { Title = "Productos", Href = "comercio/productos" };
    private static readonly NavMenuItem Pedidos = new() { Title = "Pedidos", Href = "comercio/ventas/pedidos", Badge = "nuevo", BadgeColor = Color.Success };
    private static readonly NavMenuItem Ventas = new() { Title = "Ventas", Children = [Pedidos] };
    private static readonly NavMenuItem Comercio = new() { Title = "Comercio", Children = [Productos, Ventas] };
    private static readonly NavMenuItem Clientes = new() { Title = "Clientes", Href = "crm/clientes" };
    private static readonly NavMenuItem Crm = new() { Title = "CRM", Children = [Clientes] };
    private static readonly NavMenuItem Pronto = new() { Title = "Pronto", Href = "pronto", Disabled = true };

    private static readonly NavMenu Menu = new(
        new NavMenuSection([Inicio]),
        new NavMenuSection("Apps", [Comercio, Crm, Pronto]));

    private BunitJSModuleInterop? _modulo;

    private void ConfigurarTema()
    {
        _modulo = JSInterop.SetupModule(ThemeState.ModulePath);
        _modulo.Setup<string?>(ThemeState.ReadFunction, _ => true).SetResult(null);
        _modulo.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(false);
        _modulo.SetupVoid(ThemeState.WriteFunction, _ => true).SetVoidResult();
        _modulo.SetupModule(ThemeState.WatchFunction, _ => true).SetupVoid(ThemeState.DisposeFunction).SetVoidResult();
    }

    private IRenderedComponent<Ph4Layout> RenderEnLayout(string? url = null)
    {
        if (url is not null)
        {
            Services.GetRequiredService<NavigationManager>().NavigateTo(url);
        }

        return Render<Ph4Layout>(p => p
            .Add(x => x.Menu, Menu)
            .Add(x => x.VerticalNav, (RenderFragment)(b =>
            {
                b.OpenComponent<NavbarVertical>(0);
                b.AddComponentParameter(1, nameof(NavbarVertical.ShowCollapseToggle), false);
                b.CloseComponent();
            }))
            .Add(x => x.TopNav, (RenderFragment)(b =>
            {
                b.OpenComponent<NavbarToggler>(0);
                b.CloseComponent();
            })));
    }

    private IRenderedComponent<NavbarVertical> RenderSolo(Action<ComponentParameterCollectionBuilder<NavbarVertical>>? parametros = null) =>
        Render<NavbarVertical>(p =>
        {
            p.Add(x => x.Menu, Menu).Add(x => x.ShowCollapseToggle, false);
            parametros?.Invoke(p);
        });

    private static AngleSharp.Dom.IElement BotonDe(IRenderedComponent<IComponent> cut, string titulo) =>
        cut.FindAll("button.dropdown-indicator").Single(b => b.TextContent.Contains(titulo, StringComparison.Ordinal));

    [Fact]
    public void Render_WithMenu_RendersPhoenixStructure()
    {
        var cut = RenderSolo();

        var nav = cut.Find("nav");
        nav.ShouldHaveClasses("navbar", "navbar-vertical", "navbar-expand-lg").ShouldHaveAria("label", "Menú principal");
        var collapse = cut.Find("nav > div#navbarVerticalCollapse");
        collapse.ShouldHaveClasses("collapse", "navbar-collapse").ShouldNotHaveClasses("show");
        cut.Find("div.navbar-vertical-content > ul.navbar-nav.flex-column");
        Assert.Equal(2, cut.FindAll("ul.navbar-nav > li.nav-item").Count);
        Assert.Equal("Apps", cut.Find("p.navbar-vertical-label").TextContent);
        cut.Find("p.navbar-vertical-label + hr.navbar-vertical-line");
    }

    [Fact]
    public void Render_TopLevelLink_HasLabel1AndTextWrapper()
    {
        var cut = RenderSolo();

        var enlace = cut.Find("div.nav-item-wrapper > a.nav-link");
        enlace.ShouldHaveClasses("label-1");
        Assert.Equal("", enlace.GetAttribute("href"));
        Assert.Equal("Inicio", enlace.QuerySelector(".nav-link-text-wrapper > .nav-link-text")!.TextContent);
    }

    [Fact]
    public void Render_Group_IsButtonWithAriaAndCollapsedList()
    {
        var cut = RenderSolo();

        var boton = cut.FindAll("div.nav-item-wrapper > button")[0];
        boton.ShouldHaveClasses("nav-link", "dropdown-indicator", "label-1").ShouldHaveAria("expanded", "false");
        var lista = cut.Find("#" + boton.GetAttribute("aria-controls"));
        lista.ShouldHaveClasses("nav", "collapse", "parent").ShouldNotHaveClasses("show");
        lista.ParentElement!.ShouldHaveClasses("parent-wrapper", "label-1");
        Assert.Equal("Comercio", lista.QuerySelector("li.collapsed-nav-item-title.d-none")!.TextContent);
        Assert.NotNull(boton.QuerySelector(".dropdown-indicator-icon-wrapper .dropdown-indicator-icon svg"));
    }

    [Fact]
    public void Render_WithActiveRoute_ExpandsGroupsAndMarksLink()
    {
        var cut = RenderEnLayout(url: "comercio/ventas/pedidos");

        var comercio = BotonDe(cut, "Comercio");
        var ventas = BotonDe(cut, "Ventas");
        comercio.ShouldHaveAria("expanded", "true");
        ventas.ShouldHaveAria("expanded", "true");
        ventas.ShouldNotHaveClasses("label-1");
        cut.Find("#" + ventas.GetAttribute("aria-controls")).ShouldHaveClasses("show");
        cut.Find("#" + ventas.GetAttribute("aria-controls")).ParentElement!.ShouldNotHaveClasses("label-1");
        var activo = cut.Find("a.nav-link.active");
        activo.ShouldHaveAria("current", "page");
        Assert.Contains("Pedidos", activo.TextContent, StringComparison.Ordinal);
        BotonDe(cut, "CRM").ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public void Click_TopLevelGroup_ExpandsAndClosesOthers()
    {
        var cut = RenderEnLayout(url: "comercio/productos");

        BotonDe(cut, "CRM").Click();

        BotonDe(cut, "CRM").ShouldHaveAria("expanded", "true");
        BotonDe(cut, "Comercio").ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public void Click_ExpandedGroup_Collapses()
    {
        var cut = RenderEnLayout(url: "comercio/productos");

        BotonDe(cut, "Comercio").Click();

        BotonDe(cut, "Comercio").ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public void Click_NestedGroup_DoesNotCloseParent()
    {
        var cut = RenderEnLayout(url: "comercio/productos");

        BotonDe(cut, "Ventas").Click();

        BotonDe(cut, "Ventas").ShouldHaveAria("expanded", "true");
        BotonDe(cut, "Comercio").ShouldHaveAria("expanded", "true");
    }

    [Fact]
    public void LocationChanged_ExpandsGroupOfNewPage()
    {
        var cut = RenderEnLayout(url: "comercio/productos");

        Services.GetRequiredService<NavigationManager>().NavigateTo("crm/clientes");

        cut.WaitForAssertion(() => BotonDe(cut, "CRM").ShouldHaveAria("expanded", "true"));
        BotonDe(cut, "Comercio").ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public void Render_DisabledItem_NoHrefAndAriaDisabled()
    {
        var cut = RenderSolo();

        var enlace = cut.FindAll("a.nav-link").Single(a => a.TextContent.Contains("Pronto", StringComparison.Ordinal));
        Assert.False(enlace.HasAttribute("href"));
        enlace.ShouldHaveClasses("nav-link-disable").ShouldHaveAria("disabled", "true");
    }

    [Fact]
    public void Render_WithBadge_UsesPhoenixBadge()
    {
        var cut = RenderEnLayout(url: "comercio/ventas/pedidos");

        var insignia = cut.Find("a.nav-link.active .badge");
        insignia.ShouldHaveClasses("p4b-badge-soft", "p4b-badge-soft-success", "ms-2").ShouldNotHaveClasses("nav-link-badge");
        Assert.Equal("nuevo", insignia.TextContent);
    }

    [Fact]
    public void Render_WithBreakpoint_ChangesNavbarExpand()
    {
        var cut = RenderSolo(p => p.Add(x => x.Breakpoint, Breakpoint.ExtraLarge));

        cut.Find("nav").ShouldHaveClasses("navbar-expand-xl").ShouldNotHaveClasses("navbar-expand-lg");
    }

    [Fact]
    public void Render_WithAppearanceDarker_SetsThemeAttribute()
    {
        var cut = RenderSolo(p => p.Add(x => x.Appearance, NavbarAppearance.Darker));

        Assert.Equal("darker", cut.Find("nav").GetAttribute("data-navbar-appearance"));
    }

    [Fact]
    public void Render_WithoutAppearance_UsesThemeCascade()
    {
        var cut = Render<CascadingValue<ThemeSettings>>(p => p
            .Add(x => x.Value, ThemeSettings.Default with { NavbarVerticalStyle = NavbarAppearance.Darker })
            .AddChildContent<NavbarVertical>(n => n.Add(x => x.Menu, Menu).Add(x => x.ShowCollapseToggle, false)));

        Assert.Equal("darker", cut.Find("nav").GetAttribute("data-navbar-appearance"));
    }

    [Fact]
    public void Render_Default_WithoutAppearanceAttribute()
    {
        var cut = RenderSolo();

        Assert.False(cut.Find("nav").HasAttribute("data-navbar-appearance"));
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_CombinesOnNav()
    {
        var cut = RenderSolo(p => p
            .Add(x => x.Id, "lateral")
            .Add(x => x.Class, "navbar extra")
            .Add(x => x.Style, "top: 0")
            .Add(x => x.AriaLabel, "Navegación")
            .AddUnmatched("data-prueba", "1"));

        var nav = cut.Find("nav");
        Assert.Equal("lateral", nav.Id);
        nav.ShouldHaveClasses("navbar", "extra").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Navegación");
        Assert.Equal("top: 0", nav.GetAttribute("style"));
        Assert.Equal("1", nav.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_WithHeaderAndChildContent_RendersAroundList()
    {
        var cut = RenderSolo(p => p.Add(x => x.HeaderContent, "<div id=\"cabecera\"></div>").AddChildContent("<div id=\"final\"></div>"));

        var hijos = cut.Find("div.navbar-vertical-content").Children;
        Assert.Equal("cabecera", hijos[0].Id);
        Assert.Equal("final", hijos[^1].Id);
    }

    [Fact]
    public void Render_WithShowCollapseToggle_RendersFooterWithButton()
    {
        ConfigurarTema();

        var cut = Render<NavbarVertical>(p => p.Add(x => x.Menu, Menu).Add(x => x.CollapseText, "Contraer"));

        var boton = cut.Find("nav > div.navbar-vertical-footer > button.navbar-vertical-toggle");
        boton.ShouldHaveAria("pressed", "false");
        Assert.Equal("Contraer", boton.QuerySelector(".navbar-vertical-footer-text")!.TextContent);
        Assert.False(boton.QuerySelector("[data-p4b-collapsed-icon=false]")!.HasAttribute("hidden"));
        Assert.True(boton.QuerySelector("[data-p4b-collapsed-icon=true]")!.HasAttribute("hidden"));
        Assert.False(boton.HasAttribute("data-p4b-navbar-vertical-toggle"));
    }

    [Fact]
    public void Click_CollapseButton_SavesStateInTheme()
    {
        ConfigurarTema();
        var cut = Render<NavbarVertical>(p => p.Add(x => x.Menu, Menu));

        cut.Find("button.navbar-vertical-toggle").Click();

        Assert.True(Services.GetRequiredService<ThemeState>().Settings.IsNavbarVerticalCollapsed);
        cut.WaitForAssertion(() => cut.Find("button.navbar-vertical-toggle").ShouldHaveAria("pressed", "true"));
        Assert.NotEmpty(_modulo!.Invocations[ThemeState.WriteFunction]);
    }

    [Fact]
    public void Click_TopBarToggler_OpensPanelAndNavigationCloses()
    {
        var cut = RenderEnLayout(url: "comercio/productos");
        var toggler = cut.Find("button.navbar-toggler");
        toggler.ShouldHaveAria("controls", "navbarVerticalCollapse").ShouldHaveAria("expanded", "false");

        toggler.Click();

        cut.Find("#navbarVerticalCollapse").ShouldHaveClasses("show");
        cut.Find("button.navbar-toggler").ShouldHaveAria("expanded", "true");

        Services.GetRequiredService<NavigationManager>().NavigateTo("crm/clientes");

        cut.WaitForAssertion(() => cut.Find("#navbarVerticalCollapse").ShouldNotHaveClasses("show"));
    }

    [Fact]
    public void Render_InStaticSsr_SameMarkupWithScriptAttributes()
    {
        UsarStaticSsr();

        var cut = Render<NavbarVertical>(p => p.Add(x => x.Menu, Menu));

        var grupos = cut.FindAll("button.dropdown-indicator");
        Assert.All(grupos.Where(g => g.ClassList.Contains("label-1")),
            g => Assert.Equal("navbarVerticalCollapse", g.GetAttribute("data-p4b-collapse")));
        Assert.All(grupos.Where(g => !g.ClassList.Contains("label-1")),
            g => Assert.Equal("", g.GetAttribute("data-p4b-collapse")));
        Assert.True(cut.Find("button.navbar-vertical-toggle").HasAttribute("data-p4b-navbar-vertical-toggle"));
    }

    [Fact]
    public void Render_InPrerender_ScriptHandlesItUntilInteractive()
    {
        UsarPrerender();

        var cut = Render<NavbarVertical>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer).Add(x => x.Menu, Menu));

        Assert.All(cut.FindAll("button.dropdown-indicator"), g => Assert.True(g.HasAttribute("data-p4b-collapse")));
        Assert.True(cut.Find("button.navbar-vertical-toggle").HasAttribute("data-p4b-navbar-vertical-toggle"));
    }

    [Fact]
    public void Render_Interactive_WithoutScriptAttributes()
    {
        var cut = RenderSolo();

        Assert.Empty(cut.FindAll("[data-p4b-collapse]"));
    }

    [Fact]
    public void Render_WithOwnMenuDifferentFromLayout_DoesNotMarkActiveRoute()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("comercio/productos");
        var otro = new NavMenu([new NavMenuItem { Title = "Productos", Href = "comercio/productos" }]);

        var cut = Render<Ph4Layout>(p => p
            .Add(x => x.Menu, Menu)
            .Add(x => x.VerticalNav, (RenderFragment)(b =>
            {
                b.OpenComponent<NavbarVertical>(0);
                b.AddComponentParameter(1, nameof(NavbarVertical.Menu), otro);
                b.AddComponentParameter(2, nameof(NavbarVertical.ShowCollapseToggle), false);
                b.CloseComponent();
            })));

        Assert.Empty(cut.FindAll("a.nav-link.active"));
    }

    [Fact]
    public async Task Dispose_StopsListeningToTheme()
    {
        ConfigurarTema();
        var cut = Render<NavbarVertical>(p => p.Add(x => x.Menu, Menu));
        var estado = Services.GetRequiredService<ThemeState>();

        await DisposeComponentsAsync();
        await estado.SetAsync(ThemeSettings.Default with { IsNavbarVerticalCollapsed = true });

        Assert.True(estado.Settings.IsNavbarVerticalCollapsed);
    }
}
