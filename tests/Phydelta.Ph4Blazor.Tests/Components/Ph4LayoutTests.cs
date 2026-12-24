using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class Ph4LayoutTests : Ph4BlazorTestContext
{
    private static readonly NavMenuItem Inicio = new() { Title = "Inicio", Href = "", Match = NavLinkMatch.All };
    private static readonly NavMenuItem Pedidos = new() { Title = "Pedidos", Href = "pedidos" };
    private static readonly NavMenuItem Ventas = new() { Title = "Ventas", Children = [Pedidos] };
    private static readonly NavMenu Menu = new([Inicio, Ventas]);

    private IRenderedComponent<Ph4Layout> RenderLayout(Action<ComponentParameterCollectionBuilder<Ph4Layout>>? extra = null) =>
        Render<Ph4Layout>(p =>
        {
            p.Add(x => x.VerticalNav, "<nav class=\"navbar-vertical\"></nav>")
                .Add(x => x.TopNav, "<nav class=\"navbar-top\"></nav>")
                .Add(x => x.Footer, "<footer class=\"footer\"></footer>")
                .AddChildContent("<p>Página</p>");
            extra?.Invoke(p);
        });

    [Fact]
    public void Render_Default_MainWithNavbarsContentAndFooterInExpectedOrder()
    {
        var cut = RenderLayout();

        cut.MarkupMatches("""
            <main id="top" class="main">
              <nav class="navbar-vertical"></nav>
              <nav class="navbar-top"></nav>
              <div class="content">
                <p>Página</p>
                <footer class="footer"></footer>
              </div>
            </main>
            """);
    }

    [Theory]
    [InlineData(NavbarPosition.Vertical, true)]
    [InlineData(NavbarPosition.Combo, true)]
    [InlineData(NavbarPosition.Horizontal, false)]
    [InlineData(NavbarPosition.Dual, false)]
    public void Render_WithPosition_RendersSideMenuOnlyIfPositionRequiresIt(NavbarPosition posicion, bool lateral)
    {
        var cut = RenderLayout(p => p.Add(x => x.Position, posicion));

        Assert.Equal(lateral, cut.FindAll("nav.navbar-vertical").Count == 1);
        Assert.Single(cut.FindAll("nav.navbar-top"));
        Assert.Equal(posicion, cut.Instance.Context.Position);
        Assert.Equal(lateral, cut.Instance.Context.HasVerticalNavbar);
    }

    [Fact]
    public void Render_WithoutPosition_UsesThemeCascade()
    {
        var ajustes = ThemeSettings.Default with { NavbarPosition = NavbarPosition.Horizontal };

        var cut = Render<CascadingValue<ThemeSettings>>(p => p
            .Add(x => x.Value, ajustes)
            .AddChildContent<Ph4Layout>(l => l.Add(x => x.VerticalNav, "<nav class=\"navbar-vertical\"></nav>")));

        Assert.Empty(cut.FindAll("nav.navbar-vertical"));
        Assert.Equal(NavbarPosition.Horizontal, cut.FindComponent<Ph4Layout>().Instance.Context.Position);
    }

    [Fact]
    public void Render_ThemePositionChanges_RerendersWithNew()
    {
        var cut = Render<CascadingValue<ThemeSettings>>(p => p
            .Add(x => x.Value, ThemeSettings.Default)
            .AddChildContent<Ph4Layout>(l => l.Add(x => x.VerticalNav, "<nav class=\"navbar-vertical\"></nav>")));
        Assert.Single(cut.FindAll("nav.navbar-vertical"));

        cut.Render(p => p.Add(x => x.Value, ThemeSettings.Default with { NavbarPosition = NavbarPosition.Dual }));

        Assert.Empty(cut.FindAll("nav.navbar-vertical"));
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_CombinesOnMain()
    {
        var cut = RenderLayout(p => p
            .Add(x => x.Id, "shell")
            .Add(x => x.Class, "main extra")
            .Add(x => x.Style, "color: red")
            .Add(x => x.ContentClass, "pb-0")
            .AddUnmatched("data-prueba", "1"));

        var main = cut.Find("main");
        Assert.Equal("shell", main.Id);
        main.ShouldHaveClasses("main", "extra").ShouldHaveNoDuplicateClasses();
        Assert.Equal("color: red", main.GetAttribute("style"));
        Assert.Equal("1", main.GetAttribute("data-prueba"));
        cut.Find("div.content").ShouldHaveClasses("content", "pb-0");
    }

    [Fact]
    public void Render_WithAfterContent_RendersAfterContentInsideMain()
    {
        var cut = RenderLayout(p => p.Add(x => x.AfterContent, "<div id=\"despues\"></div>"));

        var hijos = cut.Find("main").Children;
        Assert.Equal("despues", hijos[^1].Id);
    }

    [Fact]
    public void Render_WithMenu_CascadesActiveRoute()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("pedidos");

        var cut = Render(b =>
        {
            b.OpenComponent<Ph4Layout>(0);
            b.AddComponentParameter(1, nameof(Ph4Layout.Menu), Menu);
            b.AddComponentParameter(2, nameof(Ph4Layout.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<SondaDeLayout>(3);
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        var contexto = cut.FindComponent<SondaDeLayout>().Instance.Contexto!;
        Assert.Same(Menu, contexto.Menu);
        Assert.Equal([Ventas, Pedidos], contexto.ActivePath);
        Assert.Same(Pedidos, contexto.ActiveItem);
        Assert.True(contexto.IsActive(Pedidos));
        Assert.False(contexto.IsActive(Ventas));
        Assert.True(contexto.IsInActivePath(Ventas));
        Assert.False(contexto.IsInActivePath(Inicio));
    }

    [Fact]
    public void LocationChanged_UpdatesActiveRouteAndRerenders()
    {
        var navegacion = Services.GetRequiredService<NavigationManager>();
        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));
        Assert.Same(Inicio, cut.Instance.Context.ActiveItem);

        navegacion.NavigateTo("pedidos");

        cut.WaitForAssertion(() => Assert.Same(Pedidos, cut.Instance.Context.ActiveItem));
    }

    [Fact]
    public void LocationChanged_WithoutRouteChange_KeepsSameContext()
    {
        var navegacion = Services.GetRequiredService<NavigationManager>();
        navegacion.NavigateTo("pedidos");
        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));
        var antes = cut.Instance.Context;

        navegacion.NavigateTo("pedidos?pagina=2");

        Assert.Same(antes, cut.Instance.Context);
    }

    [Fact]
    public void Render_WithoutMenuAndRegisteredProvider_UsesProviderMenu()
    {
        Services.AddPh4Blazor().UseNavMenu(Menu);

        var cut = RenderLayout();

        Assert.Same(Menu, cut.Instance.Context.Menu);
    }

    [Fact]
    public void Render_WithoutMenuOrProvider_UsesEmptyMenu()
    {
        var cut = RenderLayout();

        Assert.Same(NavMenu.Empty, cut.Instance.Context.Menu);
        Assert.Empty(cut.Instance.Context.ActivePath);
        Assert.Null(cut.Instance.Context.ActiveItem);
    }

    [Fact]
    public void Render_WithMenuParameterAndProvider_ParameterPrevails()
    {
        Services.AddPh4Blazor().UseNavMenu(NavMenu.Empty);

        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));

        Assert.Same(Menu, cut.Instance.Context.Menu);
    }

    [Fact]
    public void Render_MenuChanges_RecalculatesContext()
    {
        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));
        var otro = new NavMenu([Pedidos]);

        cut.Render(p => p.Add(x => x.Menu, otro));

        Assert.Same(otro, cut.Instance.Context.Menu);
    }

    [Fact]
    public void Render_InStaticSsr_RendersSameMarkup()
    {
        UsarStaticSsr();

        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));

        Assert.Single(cut.FindAll("main.main > div.content"));
        Assert.Same(Inicio, cut.Instance.Context.ActiveItem);
    }

    [Fact]
    public async Task Dispose_StopsListeningToNavigation()
    {
        var navegacion = Services.GetRequiredService<NavigationManager>();
        var layout = RenderLayout(p => p.Add(x => x.Menu, Menu)).Instance;
        var contexto = layout.Context;

        await DisposeComponentsAsync();
        navegacion.NavigateTo("pedidos");

        Assert.Same(contexto, layout.Context);
    }

    private sealed class SondaDeLayout : ComponentBase
    {
        [CascadingParameter] public Ph4LayoutContext? Contexto { get; set; }
    }

    [Fact]
    public void Render_WithoutTopMenu_TopMenuIsMain()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("pedidos");

        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));

        Assert.Same(Menu, cut.Instance.Context.TopMenu);
        Assert.Equal(cut.Instance.Context.ActivePath, cut.Instance.Context.TopActivePath);
        Assert.Equal("navbarTopCollapse", cut.Instance.Context.TopNavCollapseId);
        Assert.False(cut.Instance.Context.IsTopNavOpen);
    }

    [Fact]
    public void Render_WithTopMenu_ComputesActiveRouteAndMarksItems()
    {
        var informes = new NavMenuItem { Title = "Informes", Href = "informes" };
        var superior = new NavMenu([informes]);
        Services.GetRequiredService<NavigationManager>().NavigateTo("informes");

        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu).Add(x => x.TopMenu, superior));

        var contexto = cut.Instance.Context;
        Assert.Same(superior, contexto.TopMenu);
        Assert.Equal([informes], contexto.TopActivePath);
        Assert.Empty(contexto.ActivePath);
        Assert.True(contexto.IsActive(informes));
        Assert.True(contexto.IsInActivePath(informes));
        Assert.False(contexto.IsActive(Pedidos));
    }

    [Fact]
    public void Render_TopMenuChanges_RecalculatesContext()
    {
        var cut = RenderLayout(p => p.Add(x => x.Menu, Menu));
        var antes = cut.Instance.Context;
        var superior = new NavMenu([Pedidos]);

        cut.Render(p => p.Add(x => x.Menu, Menu).Add(x => x.TopMenu, superior));

        Assert.NotSame(antes, cut.Instance.Context);
        Assert.Same(superior, cut.Instance.Context.TopMenu);
    }
}
