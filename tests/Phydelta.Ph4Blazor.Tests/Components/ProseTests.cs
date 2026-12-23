using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ProseTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersContainerWithContent()
    {
        var cut = Render<Prose>(p => p.AddChildContent("<h1>Título</h1><p>Texto</p>"));

        cut.MarkupMatches("""<div class="p4b-prose"><h1>Título</h1><p>Texto</p></div>""");
        Assert.Empty(JSInterop.Invocations);
    }

    [Theory]
    [InlineData(Size.Small, false, "p4b-prose p4b-prose-sm")]
    [InlineData(Size.Medium, false, "p4b-prose")]
    [InlineData(Size.Large, true, "p4b-prose p4b-prose-lg p4b-prose-full")]
    public void Render_SizeAndWidth_AddTheirClasses(Size tamano, bool completo, string esperado)
    {
        var cut = Render<Prose>(p => p.Add(x => x.Size, tamano).Add(x => x.FullWidth, completo));

        Assert.Equal(esperado, cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithHtml_RendersItAsIsAfterContent()
    {
        var cut = Render<Prose>(p => p
            .AddChildContent("<p>Antes</p>")
            .Add(x => x.Html, "<ul class=\"contains-task-list\"><li class=\"task-list-item\">Uno</li></ul>"));

        cut.MarkupMatches("""
            <div class="p4b-prose"><p>Antes</p><ul class="contains-task-list"><li class="task-list-item">Uno</li></ul></div>
            """);
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesThem()
    {
        var cut = Render<Prose>(p => p
            .Add(x => x.Id, "articulo")
            .Add(x => x.Class, "mx-auto p4b-prose")
            .Add(x => x.Style, "max-width: 50ch")
            .AddUnmatched("lang", "es")
            .AddUnmatched("aria-label", "Artículo"));

        var div = cut.Find("div");
        Assert.Equal("articulo", div.Id);
        div.ShouldHaveClasses("p4b-prose", "mx-auto");
        div.ShouldHaveNoDuplicateClasses();
        Assert.Equal("max-width: 50ch", div.GetAttribute("style"));
        Assert.Equal("es", div.GetAttribute("lang"));
        div.ShouldHaveAria("label", "Artículo");
    }

    [Fact]
    public void Render_StaticSsr_SameMarkupWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<Prose>(p => p.Add(x => x.Html, "<p>Hola</p>"));

        cut.MarkupMatches("""<div class="p4b-prose"><p>Hola</p></div>""");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Prerender_SameMarkup()
    {
        UsarPrerender();

        var cut = Render<Prose>(p => p.Add(x => x.Html, "<p>Hola</p>").SetAssignedRenderMode(RenderMode.InteractiveServer));

        cut.MarkupMatches("""<div class="p4b-prose"><p>Hola</p></div>""");
        Assert.Empty(JSInterop.Invocations);
    }
}
