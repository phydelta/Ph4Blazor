using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavbarTopMenuTests : Ph4BlazorTestContext
{
    private static readonly NavMenuItem Inicio = new() { Title = "Inicio", Href = "", Match = NavLinkMatch.All };
    private static readonly NavMenuItem Informes = new() { Title = "Informes", Href = "informes", Badge = "3", BadgeColor = Color.Info };
    private static readonly NavMenuItem Productos = new() { Title = "Productos", Href = "comercio/productos" };
    private static readonly NavMenuItem Pedidos = new() { Title = "Pedidos", Href = "comercio/ventas/pedidos" };
    private static readonly NavMenuItem Facturas = new() { Title = "Facturas", Href = "comercio/ventas/facturas" };
    private static readonly NavMenuItem Ventas = new() { Title = "Ventas", Children = [Pedidos, Facturas] };
    private static readonly NavMenuItem Comercio = new() { Title = "Comercio", Children = [Productos, Ventas] };
    private static readonly NavMenuItem Clientes = new() { Title = "Clientes", Href = "crm/clientes" };
    private static readonly NavMenuItem Pronto = new() { Title = "Pronto", Href = "pronto", Disabled = true };

    private static readonly NavMenu Menu = new(
        new NavMenuSection([Inicio, Informes]),
        new NavMenuSection("Apps", [Comercio, Clientes, Pronto]) { Icon = (RenderFragment)(b => b.AddMarkupContent(0, "<svg id=\"icono-apps\"></svg>")) });

    private IRenderedComponent<NavbarTopMenu> RenderSolo(
        Action<ComponentParameterCollectionBuilder<NavbarTopMenu>>? parametros = null,
        NavMenu? menu = null) =>
        Render<NavbarTopMenu>(p =>
        {
            p.Add(x => x.Menu, menu ?? Menu);
            parametros?.Invoke(p);
        });

    private IRenderedComponent<Ph4Layout> RenderEnLayout(string url, NavMenu? topMenu = null)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(url);
        return Render<Ph4Layout>(p => p
            .Add(x => x.Menu, Menu)
            .Add(x => x.TopMenu, topMenu)
            .Add(x => x.Position, NavbarPosition.Horizontal)
            .Add(x => x.TopNav, (RenderFragment)(b =>
            {
                b.OpenComponent<NavbarTopMenu>(0);
                b.CloseComponent();
            })));
    }

    private static AngleSharp.Dom.IElement Desplegable(IRenderedComponent<IComponent> cut, string titulo) =>
        cut.FindAll("ul.navbar-nav-top > li.nav-item:not([data-p4b-nav-more]) > [data-p4b-nav-dropdown]")
            .Single(b => b.TextContent.Contains(titulo, StringComparison.Ordinal));

    [Fact]
    public void Render_WithMenu_RendersPhoenixListWithScriptAttributes()
    {
        var cut = RenderSolo();

        var lista = cut.Find("ul");
        lista.ShouldHaveClasses("navbar-nav", "navbar-nav-top");
        Assert.True(lista.HasAttribute("data-p4b-nav-menu"));
        Assert.True(lista.HasAttribute("data-p4b-nav-hover"));
        Assert.True(lista.HasAttribute("data-p4b-nav-overflow"));
        // Home, Reports (section without label) and Apps (section with label).
        Assert.Equal(3, cut.FindAll("ul.navbar-nav-top > li[data-p4b-nav-item]").Count);
    }

    [Fact]
    public void Render_SectionWithoutLabel_ItemsGoDirectlyInBar()
    {
        var cut = RenderSolo();

        var enlaces = cut.FindAll("ul.navbar-nav-top > li.nav-item:not(.dropdown) > a");
        Assert.Equal(["Inicio", "Informes3"], enlaces.Select(a => a.TextContent.Trim()));
        enlaces[1].ShouldHaveClasses("nav-link", "lh-1").ShouldNotHaveClasses("dropdown-toggle");
        Assert.Equal("informes", enlaces[1].GetAttribute("href"));
        enlaces[1].QuerySelector("span.badge")!.ShouldHaveClasses("p4b-badge-soft", "p4b-badge-soft-info", "ms-2");
    }

    [Fact]
    public void Render_SectionWithLabel_IsAccessibleDropdownWithIcon()
    {
        var cut = RenderSolo();

        var boton = Desplegable(cut, "Apps");
        Assert.Equal("BUTTON", boton.TagName);
        Assert.Equal("button", boton.GetAttribute("type"));
        boton.ShouldHaveClasses("nav-link", "dropdown-toggle", "lh-1").ShouldHaveAria("expanded", "false");
        boton.QuerySelector("span.fs-8.me-2 > svg#icono-apps")!.ParentElement!.ShouldHaveAria("hidden", "true");
        var menu = cut.Find("#" + boton.GetAttribute("aria-controls"));
        Assert.Equal("UL", menu.TagName);
        menu.ShouldHaveClasses("dropdown-menu", "navbar-dropdown-caret").ShouldNotHaveClasses("show");
        Assert.Same(boton.ParentElement, menu.ParentElement);
        boton.ParentElement!.ShouldHaveClasses("nav-item", "dropdown");
    }

    [Fact]
    public void Render_NestedGroup_IsSubmenuWithArrow()
    {
        var cut = RenderSolo();

        var submenu = cut.FindAll("ul.navbar-nav-top > li[data-p4b-nav-item] li.dropdown > button.dropdown-item")
            .Single(b => b.TextContent.Contains("Comercio", StringComparison.Ordinal));
        submenu.ShouldHaveClasses("dropdown-item", "dropdown-toggle").ShouldHaveAria("expanded", "false");
        Assert.True(submenu.HasAttribute("data-p4b-nav-dropdown"));
        var wrapper = submenu.QuerySelector(":scope > span.dropdown-item-wrapper")!;
        wrapper.QuerySelector(":scope > span.dropdown-indicator-icon > svg")!.ParentElement!.ShouldHaveAria("hidden", "true");
        var menu = cut.Find("#" + submenu.GetAttribute("aria-controls"));
        menu.ShouldHaveClasses("dropdown-menu").ShouldNotHaveClasses("navbar-dropdown-caret");
        Assert.Contains(menu.QuerySelectorAll("button.dropdown-toggle"), b => b.TextContent.Contains("Ventas", StringComparison.Ordinal));
    }

    [Fact]
    public void Render_DropdownLink_IsDropdownItemWithWrapper()
    {
        var cut = RenderSolo();

        var enlace = cut.FindAll("a.dropdown-item").First(a => a.TextContent.Contains("Productos", StringComparison.Ordinal));
        enlace.ShouldNotHaveClasses("dropdown-toggle", "active");
        Assert.Equal("comercio/productos", enlace.GetAttribute("href"));
        Assert.NotNull(enlace.QuerySelector(":scope > span.dropdown-item-wrapper"));
    }

    [Fact]
    public void Render_DisabledItem_NoHrefAndAriaDisabled()
    {
        var cut = RenderSolo();

        var enlace = cut.FindAll("a.dropdown-item").First(a => a.TextContent.Contains("Pronto", StringComparison.Ordinal));
        enlace.ShouldHaveClasses("disabled").ShouldHaveAria("disabled", "true");
        Assert.False(enlace.HasAttribute("href"));
    }

    [Fact]
    public void Render_InLayoutWithActiveRoute_MarksLinkWithAriaCurrent()
    {
        var cut = RenderEnLayout("comercio/ventas/pedidos");

        var activos = cut.FindAll("[aria-current=page]");
        Assert.All(activos, a => a.ShouldHaveClasses("active"));
        // The dropdown link and its copy in "Más".
        Assert.Equal(2, activos.Count);
        Assert.All(activos, a => Assert.Contains("Pedidos", a.TextContent, StringComparison.Ordinal));
    }

    [Fact]
    public void Render_InLayoutWithoutMenu_UsesLayoutTopMenu()
    {
        var superior = new NavMenu([new NavMenuItem { Title = "Solo arriba", Href = "arriba" }, Clientes]);

        var cut = RenderEnLayout("crm/clientes", superior);

        Assert.Equal(["Solo arriba", "Clientes"],
            cut.FindAll("ul.navbar-nav-top > li[data-p4b-nav-item] > a").Select(a => a.TextContent.Trim()));
        cut.FindAll("ul.navbar-nav-top > li[data-p4b-nav-item] > a")[1].ShouldHaveClasses("active");
    }

    [Fact]
    public void Render_WithOwnMenuDifferentFromLayout_DoesNotMarkActiveRoute()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("crm/clientes");
        var propio = new NavMenu([new NavMenuItem { Title = "Clientes", Href = "crm/clientes" }]);

        var cut = Render<Ph4Layout>(p => p
            .Add(x => x.Menu, Menu)
            .Add(x => x.TopNav, (RenderFragment)(b =>
            {
                b.OpenComponent<NavbarTopMenu>(0);
                b.AddComponentParameter(1, nameof(NavbarTopMenu.Menu), propio);
                b.CloseComponent();
            })));

        Assert.Empty(cut.FindAll("[aria-current]"));
    }

    [Fact]
    public void Render_SectionWithMegaMenu_RendersColumnPerGroupWithLinks()
    {
        var menu = new NavMenu(new NavMenuSection("Apps", [Clientes, Comercio]) { MegaMenu = true });

        var cut = RenderSolo(p => p.Add(x => x.ShowMore, false), menu);

        var boton = Desplegable(cut, "Apps");
        var mega = cut.Find("#" + boton.GetAttribute("aria-controls"));
        Assert.Equal("DIV", mega.TagName);
        mega.ShouldHaveClasses("dropdown-menu", "navbar-dropdown-caret", "dropdown-menu-card", "py-0");
        cut.Find(".dropdown-menu-card > .border-0.scrollbar > .img-dropdown > .row.gx-4.gy-5");
        var columnas = cut.FindAll(".dropdown-menu-card .row > .col-12.col-sm-6.col-md-4");
        Assert.Equal(2, columnas.Count);
        // Loose links in the first column, with the dropdown title.
        Assert.Equal("Apps", columnas[0].QuerySelector(".dropdown-item-group > h6.dropdown-item-title")!.TextContent);
        Assert.Equal(["Clientes"], columnas[0].QuerySelectorAll("a.dropdown-link").Select(a => a.TextContent.Trim()));
        // A group: its title and all its links, including those of nested groups.
        Assert.Equal("Comercio", columnas[1].QuerySelector(".dropdown-item-group > h6.dropdown-item-title")!.TextContent);
        Assert.Equal(["Productos", "Pedidos", "Facturas"],
            columnas[1].QuerySelectorAll("a.dropdown-link").Select(a => a.TextContent.Trim()));
    }

    [Fact]
    public void MegaMenuColumns_SplitIntoThreeColumnsInOrderAndBalanced()
    {
        static NavMenuItem Grupo(string titulo, int enlaces) => new()
        {
            Title = titulo,
            Children = [.. Enumerable.Range(1, enlaces).Select(i => new NavMenuItem { Title = $"{titulo} {i}", Href = $"{titulo}/{i}" })],
        };

        var columnas = NavbarTopMenu.MegaMenuColumns("Módulos",
            [Grupo("Formularios", 15), Grupo("Componentes", 20), Grupo("Tablas", 3), Grupo("Utilidades", 12)]);

        Assert.Equal([["Formularios"], ["Componentes"], ["Tablas", "Utilidades"]],
            columnas.Select(c => c.Select(g => g.Title).ToArray()).ToArray());
    }

    [Fact]
    public void MegaMenuColumns_WithFewGroups_OneColumnPerGroup()
    {
        var columnas = NavbarTopMenu.MegaMenuColumns("Apps", [Clientes, Comercio]);

        Assert.Equal([["Apps"], ["Comercio"]], columnas.Select(c => c.Select(g => g.Title).ToArray()).ToArray());
        Assert.Equal([Productos, Pedidos, Facturas], columnas[1][0].Links);
    }

    [Fact]
    public void Render_MegaMenu_GroupsStackedWithSeparation()
    {
        var pequeno = new NavMenuItem { Title = "Pequeño", Children = [Clientes] };
        var menu = new NavMenu(new NavMenuSection("Apps", [Comercio, Ventas, pequeno, new NavMenuItem { Title = "Otro", Children = [Clientes] }]) { MegaMenu = true });

        var cut = RenderSolo(p => p.Add(x => x.ShowMore, false), menu);

        var cabeceras = cut.FindAll(".dropdown-menu-card .row > div > .dropdown-item-group");
        Assert.All(cabeceras.Where(c => c.PreviousElementSibling is null), c => c.ShouldNotHaveClasses("mt-5"));
        Assert.All(cabeceras.Where(c => c.PreviousElementSibling is not null), c => c.ShouldHaveClasses("mt-5"));
        Assert.Contains(cabeceras, c => c.PreviousElementSibling is not null);
    }

    [Fact]
    public void Render_TopLevelGroupWithMegaMenu_ExpandsInColumns()
    {
        var comercio = new NavMenuItem { Title = "Comercio", MegaMenu = true, Children = [Ventas] };

        var cut = RenderSolo(menu: new NavMenu([comercio]));

        Assert.NotNull(cut.Find("ul.navbar-nav-top > li[data-p4b-nav-item] > div.dropdown-menu-card"));
    }

    [Fact]
    public void Render_WithShowMore_HiddenCopyOfEachItemInMore()
    {
        var cut = RenderSolo(p => p.Add(x => x.MoreText, "Otros"));

        var mas = cut.Find("ul.navbar-nav-top > li[data-p4b-nav-more]");
        Assert.True(mas.HasAttribute("hidden"));
        mas.ShouldHaveClasses("nav-item", "dropdown");
        var boton = mas.QuerySelector(":scope > button[data-p4b-nav-dropdown]")!;
        Assert.Equal("Otros", boton.TextContent.Trim());
        var copias = cut.FindAll("#" + boton.GetAttribute("aria-controls") + " > li[data-p4b-nav-more-item]");
        Assert.Equal(3, copias.Count);
        Assert.All(copias, c => Assert.True(c.HasAttribute("hidden")));
        // The copied dropdowns open inside the "Más" menu.
        copias[2].ShouldHaveClasses("dropdown", "dropdown-inside");
        Assert.Equal("informes", copias[1].QuerySelector("a.dropdown-item")!.GetAttribute("href"));
    }

    [Fact]
    public void Render_WithoutShowMore_NoMoreOrFitAttributes()
    {
        var cut = RenderSolo(p => p.Add(x => x.ShowMore, false));

        Assert.Empty(cut.FindAll("[data-p4b-nav-more]"));
        Assert.Empty(cut.FindAll("[data-p4b-nav-item]"));
        Assert.False(cut.Find("ul").HasAttribute("data-p4b-nav-overflow"));
    }

    [Fact]
    public void Render_WithoutOpenOnHover_NoHoverAttribute()
    {
        var cut = RenderSolo(p => p.Add(x => x.OpenOnHover, false));

        Assert.False(cut.Find("ul").HasAttribute("data-p4b-nav-hover"));
    }

    [Fact]
    public void Render_DropdownIds_UniqueAndWithPrefix()
    {
        var cut = RenderSolo(p => p.Add(x => x.IdPrefix, "menuArriba"));

        // Without the section's test icon, which has its own id and also appears in the "Más" copy.
        var ids = cut.FindAll("[id]").Select(e => e.Id!).Where(id => id != "icono-apps").ToList();
        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
        Assert.All(ids, id => Assert.StartsWith("menuArriba-", id, StringComparison.Ordinal));
        Assert.All(cut.FindAll("[aria-controls]"), b => Assert.NotNull(cut.Find("#" + b.GetAttribute("aria-controls"))));
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_CombinesOnList()
    {
        var cut = RenderSolo(p => p
            .Add(x => x.Id, "arriba")
            .Add(x => x.Class, "navbar-nav extra")
            .Add(x => x.Style, "gap: 1rem")
            .AddUnmatched("data-prueba", "1"));

        var lista = cut.Find("ul");
        Assert.Equal("arriba", lista.Id);
        lista.ShouldHaveClasses("navbar-nav-top", "extra").ShouldHaveNoDuplicateClasses();
        Assert.Equal("gap: 1rem", lista.GetAttribute("style"));
        Assert.Equal("1", lista.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_EmptyMenu_ListWithoutItems()
    {
        var cut = RenderSolo(menu: NavMenu.Empty);

        Assert.Empty(cut.Find("ul").Children);
    }

    [Fact]
    public void Render_InStaticSsrAndPrerender_SameMarkupAsInteractive()
    {
        var interactivo = RenderSolo().Markup;

        UsarStaticSsr();
        var estatico = RenderSolo().Markup;
        UsarPrerender();
        var prerender = Render<NavbarTopMenu>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer).Add(x => x.Menu, Menu)).Markup;

        Assert.Equal(interactivo, estatico);
        Assert.Equal(interactivo, prerender);
    }
}
