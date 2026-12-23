namespace Phydelta.Ph4Blazor.Tests.Components;

public class TocEntriesTests
{
    [Fact]
    public void FromHtml_Headings_ReturnsIdTextAndLevelInOrder()
    {
        var entradas = TocEntries.FromHtml(
            """
            <h1 id="guia">Guía</h1>
            <p>Texto</p>
            <h2 id="instalar">Instalación</h2>
            <H3 ID='requisitos' class="x">Requisitos</H3>
            <h6 id=final>Final</h6>
            """);

        Assert.Equal(
            [new("guia", "Guía", 1), new("instalar", "Instalación", 2), new("requisitos", "Requisitos", 3), new("final", "Final", 6)],
            entradas);
    }

    [Fact]
    public void FromHtml_WithoutId_AreSkipped()
    {
        var entradas = TocEntries.FromHtml("""<h2>Sin id</h2><h2 id="">Vacío</h2><h2 id="si">Sí</h2>""");

        Assert.Equal([new TocEntry("si", "Sí", 2)], entradas);
    }

    [Fact]
    public void FromHtml_InnerTagsAndEntities_DecodedPlainText()
    {
        var entradas = TocEntries.FromHtml(
            "<h2 id=\"api\">La API de <code>&lt;Prose&gt;</code> &amp; <em>Toc</em>&nbsp;&#8212;\n   <strong>ya</strong><br>fin</h2>");

        Assert.Equal("La API de <Prose> & Toc — ya fin", Assert.Single(entradas).Text);
    }

    [Fact]
    public void FromHtml_IdWithEntities_IsDecoded()
    {
        Assert.Equal("a&b", Assert.Single(TocEntries.FromHtml("<h2 id=\"a&amp;b\">X</h2>")).Id);
    }

    [Theory]
    [InlineData("""<h2 id="uso"><a class="header-anchor" href="#uso">¶</a> Uso</h2>""")]
    [InlineData("""<h2 id="uso">Uso <a class="anchor" href="#uso">#</a></h2>""")]
    [InlineData("""<h2 id="uso"><a href="#uso" aria-hidden="true"><svg><path d="M0"/></svg></a>Uso</h2>""")]
    public void FromHtml_AnchorLinks_AreNotInTheText(string html)
    {
        Assert.Equal(new TocEntry("uso", "Uso", 2), Assert.Single(TocEntries.FromHtml(html)));
    }

    [Fact]
    public void FromHtml_NormalLinkInside_KeepsItsText()
    {
        Assert.Equal("Ver la guía", Assert.Single(TocEntries.FromHtml("""<h2 id="x">Ver <a href="/guia">la guía</a></h2>""")).Text);
    }

    [Fact]
    public void FromHtml_IdOnInnerElement_UsesIt()
    {
        var entrada = Assert.Single(TocEntries.FromHtml("""<h2><a id="user-content-uso" class="anchor" href="#uso"></a>Uso</h2>"""));

        Assert.Equal(new TocEntry("user-content-uso", "Uso", 2), entrada);
    }

    [Fact]
    public void FromHtml_CommentsScriptsAndTemplates_AreSkipped()
    {
        var entradas = TocEntries.FromHtml(
            """
            <!-- <h2 id="comentado">No</h2> -->
            <script>document.write('<h2 id="script">No</h2>')</script>
            <style>h2::before { content: "<h2 id='css'>"; }</style>
            <template><h2 id="plantilla">No</h2></template>
            <pre><code>&lt;h2 id="codigo"&gt;No&lt;/h2&gt;</code></pre>
            <h2 id="si">Sí<!-- comentario --></h2>
            """);

        Assert.Equal([new TocEntry("si", "Sí", 2)], entradas);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("texto sin etiquetas")]
    [InlineData("<h2 id=\"x\">Sin cierre")]
    [InlineData("<h2 id=\"x>Comillas sin cerrar</h2>")]
    [InlineData("< h2 id=x>no es etiqueta</h2> <<>> </ <!-- sin cerrar")]
    [InlineData("<h2 id=\"vacio\">  <span></span> </h2>")]
    public void FromHtml_IncompleteOrMalformedMarkup_DoesNotFailOrReturnAnything(string? html)
    {
        Assert.Empty(TocEntries.FromHtml(html));
    }

    [Fact]
    public void FromHtml_UnclosedHeadingFollowedByOthers_KeepsReading()
    {
        var entradas = TocEntries.FromHtml("""<h2 id="a">A<p>texto</p><h2 id="b">B</h2>""");

        // The first is closed by the </h2> of the second (as in a tolerant parser): the document is not lost.
        Assert.Contains(entradas, e => e.Id == "a");
    }

    [Fact]
    public void FromHtml_UnquotedAttributesAndOtherElements_AreNotConfused()
    {
        var entradas = TocEntries.FromHtml("""<header id="cabecera">No</header><hr id="linea"><h2 data-x=1 id=dos>Dos</h2><h20 id="no">No</h20>""");

        Assert.Equal([new TocEntry("dos", "Dos", 2)], entradas);
    }
}
