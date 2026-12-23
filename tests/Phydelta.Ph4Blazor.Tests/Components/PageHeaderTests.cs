using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class PageHeaderTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithTitle_RendersH2WithPhoenixClasses()
    {
        var cut = Render<PageHeader>(p => p.Add(x => x.Title, "Pedidos"));

        cut.MarkupMatches("""
            <header class="mb-5">
              <div class="row g-3 justify-content-between align-items-end">
                <div class="col-auto">
                  <h2 class="text-bold text-body-emphasis mb-0">Pedidos</h2>
                </div>
              </div>
            </header>
            """);
    }

    [Fact]
    public void Render_WithSubtitleAndActions_RendersThemInRow()
    {
        var cut = Render<PageHeader>(p => p
            .Add(x => x.Title, "Pedidos")
            .Add(x => x.Subtitle, "Últimos 30 días")
            .Add(x => x.Actions, "<button>Nuevo</button>"));

        cut.Find("h2").ShouldHaveClasses("mb-2").ShouldNotHaveClasses("mb-0");
        Assert.Equal("Últimos 30 días", cut.Find("p.text-body-tertiary").TextContent);
        var acciones = cut.Find("div.col-auto.d-flex");
        acciones.ShouldHaveClasses("flex-wrap", "gap-2");
        Assert.NotNull(acciones.QuerySelector("button"));
    }

    [Fact]
    public void Render_WithTemplates_TakePrecedenceOverTexts()
    {
        var cut = Render<PageHeader>(p => p
            .Add(x => x.Title, "Texto")
            .Add(x => x.TitleContent, "<span class=\"t\">Con marcado</span>")
            .Add(x => x.Subtitle, "Texto")
            .Add(x => x.SubtitleContent, "<em>Sub</em>"));

        Assert.Equal("Con marcado", cut.Find("h2 span.t").TextContent);
        Assert.Equal("Sub", cut.Find("p em").TextContent);
    }

    [Theory]
    [InlineData(1, "h1")]
    [InlineData(2, "h2")]
    [InlineData(3, "h3")]
    [InlineData(7, "h2")]
    public void Render_WithHeadingLevel_UsesThatHeading(int nivel, string etiqueta)
    {
        var cut = Render<PageHeader>(p => p.Add(x => x.Title, "T").Add(x => x.HeadingLevel, nivel));

        Assert.Equal("T", cut.Find(etiqueta).TextContent);
    }

    [Fact]
    public void Render_WithBreadcrumbItems_RendersBreadcrumbAboveTitle()
    {
        var cut = Render<PageHeader>(p => p
            .Add(x => x.Title, "Pedidos")
            .Add(x => x.BreadcrumbItems, new BreadcrumbItemModel[] { new("Inicio", "/"), new("Pedidos") }));

        var primero = cut.Find("header").FirstElementChild!;
        Assert.Equal("NAV", primero.TagName);
        primero.ShouldHaveClasses("mb-3");
        Assert.Equal(2, primero.QuerySelectorAll("li.breadcrumb-item").Length);
    }

    [Fact]
    public void Render_WithBreadcrumbAndChildContent_RendersBeforeAndAfterRow()
    {
        var cut = Render<PageHeader>(p => p
            .Add(x => x.Title, "T")
            .Add(x => x.Breadcrumb, "<nav id=\"migas\"></nav>")
            .AddChildContent("<div id=\"filtros\"></div>"));

        var hijos = cut.Find("header").Children;
        Assert.Equal("migas", hijos[0].Id);
        Assert.Equal("filtros", hijos[^1].Id);
    }

    [Fact]
    public void Render_WithIdClassAndAttributes_CombinesOnHeader()
    {
        var cut = Render<PageHeader>(p => p
            .Add(x => x.Title, "T")
            .Add(x => x.Id, "cabecera")
            .Add(x => x.Class, "mb-5 sticky-top")
            .AddUnmatched("aria-label", "Cabecera"));

        var header = cut.Find("header");
        Assert.Equal("cabecera", header.Id);
        header.ShouldHaveClasses("mb-5", "sticky-top").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Cabecera");
    }

    [Fact]
    public void Render_WithTitle_SetsDocumentTitle()
    {
        var cut = RenderConHead(b => b.AddComponentParameter(1, nameof(PageHeader.Title), "Pedidos"));

        Assert.Equal("Pedidos", cut.Find("title").TextContent);
    }

    [Fact]
    public void Render_WithDocumentTitleAndFormat_UsesOptionsFormat()
    {
        Services.Configure<Ph4BlazorOptions>(o => o.DocumentTitleFormat = "{0} · Mi app");

        var cut = RenderConHead(b =>
        {
            b.AddComponentParameter(1, nameof(PageHeader.Title), "Pedidos");
            b.AddComponentParameter(2, nameof(PageHeader.DocumentTitle), "Lista de pedidos");
        });

        Assert.Equal("Lista de pedidos · Mi app", cut.Find("title").TextContent);
    }

    [Fact]
    public void Render_WithUpdateDocumentTitleFalse_DoesNotSetTitle()
    {
        var cut = RenderConHead(b =>
        {
            b.AddComponentParameter(1, nameof(PageHeader.Title), "Pedidos");
            b.AddComponentParameter(2, nameof(PageHeader.UpdateDocumentTitle), false);
        });

        Assert.Empty(cut.FindAll("title"));
    }

    private IRenderedComponent<IComponent> RenderConHeadOutlet(RenderFragment fragmento)
    {
        // HeadOutlet reads the <title> the page already had.
        JSInterop.Setup<string>("Blazor._internal.PageTitle.getAndRemoveExistingTitle").SetResult("");
        return Render(fragmento);
    }

    // HeadOutlet collects the PageTitle (as in the <head> of App.razor).
    private IRenderedComponent<IComponent> RenderConHead(Action<Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder> parametros) =>
        RenderConHeadOutlet(b =>
        {
            b.OpenComponent<HeadOutlet>(0);
            b.CloseComponent();
            b.OpenComponent<PageHeader>(10);
            parametros(b);
            b.CloseComponent();
        });
}
