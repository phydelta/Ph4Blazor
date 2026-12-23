using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavMenuTests
{
    private const string Base = "http://localhost/";

    private static readonly NavMenuItem Inicio = new() { Title = "Inicio", Href = "", Match = NavLinkMatch.All };
    private static readonly NavMenuItem Productos = new() { Title = "Productos", Href = "comercio/productos" };
    private static readonly NavMenuItem Pedidos = new() { Title = "Pedidos", Href = "comercio/pedidos" };
    private static readonly NavMenuItem DetalleDePedido = new() { Title = "Detalle", Href = "comercio/pedidos/detalle" };
    private static readonly NavMenuItem Deshabilitado = new() { Title = "Pronto", Href = "pronto", Disabled = true };
    private static readonly NavMenuItem Comercio = new()
    {
        Title = "Comercio",
        Children = [Productos, new() { Title = "Ventas", Children = [Pedidos, DetalleDePedido] }],
    };

    private static readonly NavMenu Menu = new(
        new NavMenuSection([Inicio]),
        new NavMenuSection("Apps", [Comercio, Deshabilitado]));

    [Fact]
    public void FindActivePath_SecondLevelItem_ReturnsAncestorsAndItem()
    {
        var ruta = Menu.FindActivePath(Base + "comercio/productos", Base);

        Assert.Equal([Comercio, Productos], ruta);
    }

    [Fact]
    public void FindActivePath_ThirdLevelItem_ReturnsFullPath()
    {
        var ruta = Menu.FindActivePath(Base + "comercio/pedidos", Base);

        Assert.Equal(3, ruta.Count);
        Assert.Same(Comercio, ruta[0]);
        Assert.Equal("Ventas", ruta[1].Title);
        Assert.Same(Pedidos, ruta[2]);
    }

    [Fact]
    public void FindActivePath_SeveralMatch_MostSpecificWins()
    {
        var ruta = Menu.FindActivePath(Base + "comercio/pedidos/detalle/7", Base);

        Assert.Same(DetalleDePedido, ruta[^1]);
    }

    [Fact]
    public void FindActivePath_ByPrefix_MarksParentOfSubroute()
    {
        var ruta = Menu.FindActivePath(Base + "comercio/productos/42", Base);

        Assert.Same(Productos, ruta[^1]);
    }

    [Theory]
    [InlineData("comercio/productos?pagina=2")]
    [InlineData("comercio/productos#lista")]
    [InlineData("comercio/productos/")]
    [InlineData("Comercio/Productos")]
    public void FindActivePath_IgnoresQueryFragmentSlashAndCase(string url)
    {
        Assert.Same(Productos, Menu.FindActivePath(Base + url, Base)[^1]);
    }

    [Fact]
    public void FindActivePath_HomeWithMatchAll_OnlyAtRoot()
    {
        Assert.Equal([Inicio], Menu.FindActivePath(Base, Base));
        Assert.Empty(Menu.FindActivePath(Base + "otra", Base));
    }

    [Fact]
    public void FindActivePath_WithBaseInSubfolder_ResolvesRelativeHrefs()
    {
        const string baseApp = "http://localhost/app/";

        Assert.Same(Productos, Menu.FindActivePath(baseApp + "comercio/productos", baseApp)[^1]);
        Assert.Empty(Menu.FindActivePath(Base + "comercio/productos", baseApp));
    }

    [Fact]
    public void FindActivePath_DisabledItem_IsNotActive()
    {
        Assert.Empty(Menu.FindActivePath(Base + "pronto", Base));
    }

    [Fact]
    public void FindActivePath_EmptyMenu_ReturnsEmptyPath()
    {
        Assert.Empty(NavMenu.Empty.FindActivePath(Base + "x", Base));
    }

    [Fact]
    public void Descendants_WalksDepthFirstWithGroupsBeforeChildren()
    {
        var titulos = Menu.Descendants().Select(i => i.Title);

        Assert.Equal(["Inicio", "Comercio", "Productos", "Ventas", "Pedidos", "Detalle", "Pronto"], titulos);
    }

    [Fact]
    public void Constructor_WithItemList_CreatesSectionWithoutLabel()
    {
        var menu = new NavMenu([Inicio, Productos]);

        var seccion = Assert.Single(menu.Sections);
        Assert.Null(seccion.Label);
        Assert.Equal([Inicio, Productos], seccion.Items);
    }

    [Fact]
    public void NavMenuItem_Default_WarningBadgePrefixAndNoChildren()
    {
        var item = new NavMenuItem { Title = "X" };

        Assert.Equal(NavLinkMatch.Prefix, item.Match);
        Assert.Equal(Color.Warning, item.BadgeColor);
        Assert.False(item.HasChildren);
        Assert.Empty(item.Children);
    }

    [Fact]
    public async Task UseNavMenu_WithFixedMenu_RegistersProviderReturningIt()
    {
        var services = new ServiceCollection();
        services.AddPh4Blazor().UseNavMenu(Menu);

        var proveedor = services.BuildServiceProvider().GetRequiredService<INavMenuProvider>();

        Assert.Same(Menu, await proveedor.GetMenuAsync(Xunit.TestContext.Current.CancellationToken));
    }

    [Fact]
    public void UseNavMenu_WithOwnProvider_RegistersScopedAndReplacesPrevious()
    {
        var services = new ServiceCollection();
        services.AddPh4Blazor().UseNavMenu(Menu).UseNavMenu<ProveedorDePrueba>();

        var descriptor = Assert.Single(services, d => d.ServiceType == typeof(INavMenuProvider));
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        Assert.Equal(typeof(ProveedorDePrueba), descriptor.ImplementationType);
    }

    private sealed class ProveedorDePrueba : INavMenuProvider
    {
        public ValueTask<NavMenu> GetMenuAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Menu);
    }
}
