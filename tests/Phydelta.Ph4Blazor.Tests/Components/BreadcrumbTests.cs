using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class BreadcrumbTests : Ph4BlazorTestContext
{
    private static readonly BreadcrumbItemModel[] Ruta =
    [
        new("Inicio", "/"),
        new("Componentes", "/componentes"),
        new("Migas"),
    ];

    [Fact]
    public void Render_WithItems_LastIsCurrentPageWithoutLink()
    {
        var cut = Render<Breadcrumb>(p => p.Add(b => b.Items, Ruta));

        cut.MarkupMatches("""
            <nav aria-label="Ruta de navegación">
              <ol class="breadcrumb">
                <li class="breadcrumb-item"><a href="/">Inicio</a></li>
                <li class="breadcrumb-item"><a href="/componentes">Componentes</a></li>
                <li class="breadcrumb-item active" aria-current="page">Migas</li>
              </ol>
            </nav>
            """);
    }

    [Fact]
    public void Render_LastItemWithHref_DoesNotRenderLink()
    {
        var cut = Render<Breadcrumb>(p => p.Add(b => b.Items, new BreadcrumbItemModel[] { new("Inicio", "/"), new("Biblioteca", "/biblioteca") }));

        var ultimo = cut.FindAll("li")[^1];
        ultimo.ShouldHaveAria("current", "page");
        Assert.Empty(ultimo.QuerySelectorAll("a"));
    }

    [Fact]
    public void Render_WithChildContent_UsesBreadcrumbItem()
    {
        var cut = Render<Breadcrumb>(p => p
            .AddChildContent<BreadcrumbItem>(i => i.Add(x => x.Href, "/").AddChildContent("Inicio"))
            .AddChildContent<BreadcrumbItem>(i => i.Add(x => x.Active, true).AddChildContent("Biblioteca")));

        var items = cut.FindAll("li.breadcrumb-item");
        Assert.Equal(2, items.Count);
        Assert.Equal("/", items[0].QuerySelector("a")!.GetAttribute("href"));
        items[0].ShouldNotHaveAria("current");
        items[1].ShouldHaveClasses("active").ShouldHaveAria("current", "page");
    }

    [Fact]
    public void Render_WithAriaLabelClassAndListClass_AppliesToNavAndList()
    {
        var cut = Render<Breadcrumb>(p => p
            .Add(b => b.AriaLabel, "breadcrumb")
            .Add(b => b.Class, "mb-4")
            .Add(b => b.ListClass, "mb-0")
            .Add(b => b.Items, Ruta));

        cut.Find("nav").ShouldHaveAria("label", "breadcrumb").ShouldHaveClasses("mb-4");
        cut.Find("ol").ShouldHaveClasses("breadcrumb", "mb-0").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithDivider_DefinesQuotedThemeVariable()
    {
        var cut = Render<Breadcrumb>(p => p.Add(b => b.Divider, ">>").Add(b => b.Style, "font-size: 1rem"));

        Assert.Equal("--bs-breadcrumb-divider: '>>'; font-size: 1rem", cut.Find("nav").GetAttribute("style"));
    }

    [Fact]
    public void Render_WithDividerCss_UsesLiteralValue()
    {
        var cut = Render<Breadcrumb>(p => p.Add(b => b.Divider, ">").Add(b => b.DividerCss, "none"));

        Assert.Equal("--bs-breadcrumb-divider: none", cut.Find("nav").GetAttribute("style"));
    }

    [Fact]
    public void Render_WithoutDivider_EmitsNoStyle()
    {
        var cut = Render<Breadcrumb>(p => p.Add(b => b.Items, Ruta));

        Assert.False(cut.Find("nav").HasAttribute("style"));
    }

    [Fact]
    public void Render_DerivedProvider_UsesItsDividerVariable()
    {
        Services.AddSingleton<IStyleProvider, ProveedorDeRuta>();

        var cut = Render<Breadcrumb>(p => p.Add(b => b.Divider, "/"));

        Assert.Equal("--custom-breadcrumb-divider: '/'", cut.Find("nav").GetAttribute("style"));
    }

    [Theory]
    [InlineData(">", "'>'")]
    [InlineData("it's", "'it\\'s'")]
    [InlineData("a\\b", "'a\\\\b'")]
    public void CssString_Text_QuotesAndEscapesIt(string texto, string esperado)
    {
        Assert.Equal(esperado, Breadcrumb.CssString(texto));
    }

    [Fact]
    public void BreadcrumbItem_WithoutHref_IsTextWithoutAriaCurrent()
    {
        var cut = Render<BreadcrumbItem>(p => p.AddChildContent("Texto").Add(i => i.Class, "breadcrumb-item fw-bold"));

        cut.MarkupMatches("<li class=\"breadcrumb-item fw-bold\">Texto</li>");
    }

    private sealed class ProveedorDeRuta : Bootstrap5StyleProvider
    {
        public override string BreadcrumbDividerProperty() => "--custom-breadcrumb-divider";
    }
}
