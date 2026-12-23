using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class TableOfContentsTests : Ph4BlazorTestContext
{
    private static readonly TocEntry[] Documento =
    [
        new("titulo", "Título", 1),
        new("intro", "Introducción", 2),
        new("instalar", "Instalación", 2),
        new("requisitos", "Requisitos", 3),
        new("detalle", "Detalle", 4),
        new("paquete", "Paquete", 3),
        new("uso", "Uso", 2),
    ];

    private IRenderedComponent<TableOfContents> Indice(
        Action<ComponentParameterCollectionBuilder<TableOfContents>>? parametros = null,
        IReadOnlyList<TocEntry>? entradas = null) =>
        Render<TableOfContents>(p =>
        {
            p.Add(c => c.Entries, entradas ?? Documento);
            parametros?.Invoke(p);
        });

    private static IElement Enlace(IRenderedComponent<TableOfContents> cut, string id) => cut.Find($"a[href='#{id}']");

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_NavWithNestedListOfLevels2And3()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice();

        var nav = cut.Find("nav");
        Assert.Equal("p4b-toc", nav.GetAttribute("class"));
        cut.Find("nav > div > ul.p4b-toc-list").MarkupMatches(
            """
            <ul class="p4b-toc-list">
              <li class="p4b-toc-item"><a class="p4b-toc-link" href="#intro">Introducción</a></li>
              <li class="p4b-toc-item"><a class="p4b-toc-link" href="#instalar">Instalación</a>
                <ul class="p4b-toc-list p4b-toc-sublist">
                  <li class="p4b-toc-item"><a class="p4b-toc-link" href="#requisitos">Requisitos</a></li>
                  <li class="p4b-toc-item"><a class="p4b-toc-link" href="#paquete">Paquete</a></li>
                </ul>
              </li>
              <li class="p4b-toc-item"><a class="p4b-toc-link" href="#uso">Uso</a></li>
            </ul>
            """);
    }

    [Fact]
    public void Render_MinLevelAndMaxLevel_FilterLevels()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p.Add(c => c.MinLevel, 1).Add(c => c.MaxLevel, 4));

        Assert.Equal(7, cut.FindAll("a.p4b-toc-link").Count);
        // h1 > h2 > h3 > h4: four depth lists.
        Assert.NotNull(cut.Find("ul > li > ul > li > ul > li > ul > li > a[href='#detalle']"));
        Assert.Equal(3, cut.FindAll("ul.p4b-toc-sublist").Count);
    }

    [Fact]
    public void Render_LevelJump_NestsOnlyOneStep()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p.Add(c => c.MaxLevel, 4), [new("a", "A", 2), new("b", "B", 4), new("c", "C", 3), new("d", "D", 2)]);

        var raiz = cut.Find("nav ul.p4b-toc-list:not(.p4b-toc-sublist)");
        Assert.Equal(2, raiz.Children.Length);
        var hijos = raiz.Children[0].QuerySelector("ul")!.Children;
        Assert.Equal(["#b", "#c"], hijos.Select(li => li.QuerySelector("a")!.GetAttribute("href")));
    }

    [Fact]
    public void Render_StartsDeeperLevel_KeepsItAtRoot()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(entradas: [new("a", "A", 3), new("b", "B", 2), new("c", "C", 3)]);

        var raiz = cut.Find("nav ul.p4b-toc-list:not(.p4b-toc-sublist)");
        Assert.Equal(2, raiz.Children.Length);
        Assert.NotNull(raiz.Children[1].QuerySelector("ul a[href='#c']"));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(2, 7)]
    [InlineData(4, 3)]
    public void Render_InvalidLevels_Throws(int minimo, int maximo)
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            Indice(p => p.Add(c => c.MinLevel, minimo).Add(c => c.MaxLevel, maximo)));

        Assert.Contains("MinLevel", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_FewerEntriesThanMinEntries_RendersNothing()
    {
        var cut = Indice(entradas: [new("titulo", "Título", 1), new("unica", "Única", 2)]);

        Assert.Empty(cut.Markup.Trim());
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_MinEntries1_RendersSingleEntry()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p.Add(c => c.MinEntries, 1), [new("unica", "Única", 2)]);

        Assert.Single(cut.FindAll("a.p4b-toc-link"));
    }

    [Fact]
    public void Render_WithoutEntries_RendersNothing()
    {
        var cut = Render<TableOfContents>(p => p.Add(c => c.Entries, null!).Add(c => c.MinEntries, 0));

        Assert.Empty(cut.Markup.Trim());
    }

    [Fact]
    public void Render_ClassStyleAndAttributes_GoToNav()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p
            .Add(c => c.Id, "indice")
            .Add(c => c.Class, "mi-indice")
            .Add(c => c.Style, "max-width: 20rem")
            .AddUnmatched("data-prueba", "toc"));

        var nav = cut.Find("nav");
        Assert.Equal("indice", nav.Id);
        nav.ShouldHaveClasses("p4b-toc", "mi-indice");
        Assert.Equal("max-width: 20rem", nav.GetAttribute("style"));
        Assert.Equal("toc", nav.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_Sticky_AddsStickyVariantClass()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p.Add(c => c.Sticky, true));

        cut.Find("nav").ShouldHaveClasses("p4b-toc", "p4b-toc-sticky");
    }

    [Fact]
    public void Render_Title_RendersTitleAboveList()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p.Add(c => c.Title, "En esta página"));

        var titulo = cut.Find("nav > .p4b-toc-title");
        Assert.Equal("En esta página", titulo.TextContent);
        Assert.Empty(Indice().FindAll(".p4b-toc-title"));
    }

    [Fact]
    public void Render_IdsWithSpaces_EscapesAnchor()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(entradas: [new("mi sección", "Mi sección", 2), new("otra", "Otra", 2)]);

        Assert.Equal("#mi%20secci%C3%B3n", cut.FindAll("a.p4b-toc-link")[0].GetAttribute("href"));
    }

    [Fact]
    public void Render_PageWithPathAndQuery_AnchorRelativeToPage()
    {
        CarruselJs.Configurar(JSInterop);
        Services.GetRequiredService<NavigationManager>().NavigateTo("docs/guia?v=2#uso");

        var cut = Indice();

        Assert.Equal("docs/guia?v=2#intro", cut.FindAll("a.p4b-toc-link")[0].GetAttribute("href"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Accessibility and texts
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("es-ES", "Índice")]
    [InlineData("en-US", "Table of contents")]
    public void AriaLabel_WithoutValue_UsesCultureText(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);
        CarruselJs.Configurar(JSInterop);

        var cut = Indice();

        cut.Find("nav").ShouldHaveAria("label", esperado);
    }

    [Fact]
    public void AriaLabel_WithValue_UsesIt()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Indice(p => p.Add(c => c.AriaLabel, "En esta página"));

        cut.Find("nav").ShouldHaveAria("label", "En esta página");
    }

    // -----------------------------------------------------------------------------------------------------
    // Scrollspy
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Interactive_FollowsSectionsWithOptions()
    {
        var js = CarruselJs.Configurar(JSInterop);

        Indice(p => p.Add(c => c.Offset, 80).Add(c => c.Smooth, true).Add(c => c.ContainerId, "documento"));

        Assert.Equal(1, js.Llamadas(OverlayJsModule.ScrollSpyFunction));
        Assert.Equal("documento", js.Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments[1]);
        var opciones = js.OpcionesDelScrollspy();
        Assert.Equal(["intro", "instalar", "requisitos", "paquete", "uso"], Assert.IsType<string[]>(opciones["ids"]));
        Assert.Equal(80, opciones["offset"]);
        Assert.Equal(true, opciones["smooth"]);
    }

    [Fact]
    public async Task SectionReached_MarksItsLinkAndNotifies()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cambios = new List<string?>();
        var cut = Indice(p => p.Add(c => c.ActiveSectionChanged, s => cambios.Add(s)));
        var callbacks = js.CallbacksDelScrollspy();

        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate("requisitos"));

        Enlace(cut, "requisitos").ShouldHaveClasses("p4b-toc-link", "active").ShouldHaveAria("current", "true");
        Enlace(cut, "intro").ShouldNotHaveClasses("active").ShouldNotHaveAria("current");
        Assert.Equal(["requisitos"], cambios);

        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate("uso"));

        Enlace(cut, "uso").ShouldHaveClasses("active");
        Enlace(cut, "requisitos").ShouldNotHaveClasses("active");
        Assert.Equal(["requisitos", "uso"], cambios);
    }

    [Fact]
    public void ActiveSection_FromParent_MarksLink()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Indice();

        cut.Render(p => p.Add(c => c.ActiveSection, "paquete"));

        Enlace(cut, "paquete").ShouldHaveClasses("active").ShouldHaveAria("current", "true");
    }

    [Fact]
    public async Task Entries_Change_UpdateSectionsWithoutReconnecting()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Indice();

        cut.Render(p => p.Add(c => c.Entries, new TocEntry[] { new("a", "A", 2), new("b", "B", 2) }));
        await cut.InvokeAsync(() => Task.CompletedTask);

        Assert.Equal(1, js.Llamadas(OverlayJsModule.ScrollSpyFunction));
        var opciones = Assert.IsType<Dictionary<string, object?>>(js.Scrollspy.Invocations[OverlayJsHandle.UpdateFunction][^1].Arguments[0]);
        Assert.Equal(["a", "b"], Assert.IsType<string[]>(opciones["ids"]));
        Assert.Equal(["#a", "#b"], cut.FindAll("a.p4b-toc-link").Select(a => a.GetAttribute("href")));
    }

    [Fact]
    public async Task Dispose_ReleasesObserver()
    {
        var js = CarruselJs.Configurar(JSInterop);
        Indice();

        await DisposeComponentsAsync();

        Assert.Equal(1, CarruselJs.Liberaciones(js.Scrollspy));
    }

    [Fact]
    public void Hiding_ForLackOfEntries_ReleasesObserver()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Indice();

        cut.Render(p => p.Add(c => c.Entries, new TocEntry[] { new("a", "A", 2) }));

        Assert.Empty(cut.FindAll("nav"));
        Assert.Equal(1, CarruselJs.Liberaciones(js.Scrollspy));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_NormalAnchorsWithoutHighlightOrJs()
    {
        UsarStaticSsr();

        var cut = Indice();

        Assert.Equal(5, cut.FindAll("a.p4b-toc-link").Count);
        Assert.Empty(cut.FindAll("a.active"));
        Assert.Empty(cut.FindAll("[aria-current]"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupWithoutJs()
    {
        UsarPrerender();

        var cut = Indice(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal("#intro", Enlace(cut, "intro").GetAttribute("href"));
        Assert.Empty(JSInterop.Invocations);
    }
}
