namespace Phydelta.Ph4Blazor.Tests.Components;

public class CardTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_IsCardDivWithContent()
    {
        var cut = Render<Card>(p => p.AddChildContent("Hola"));

        cut.MarkupMatches("<div class=\"card\">Hola</div>");
    }

    [Fact]
    public void Render_WithBackgroundAndBorder_AddsTextBgAndBorder()
    {
        var cut = Render<Card>(p => p
            .Add(c => c.Background, Color.Primary)
            .Add(c => c.BorderColor, Color.Danger));

        cut.Find("div").ShouldHaveClasses("card", "text-bg-primary", "border-danger");
    }

    [Fact]
    public void Render_BodyBackground_UsesBgUtility()
    {
        var cut = Render<Card>(p => p.Add(c => c.Background, Color.BodyHighlight));

        cut.Find("div").ShouldHaveClasses("card", "bg-body-highlight").ShouldNotHaveClasses("text-bg-body-highlight");
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_MergesWithoutDuplicates()
    {
        var cut = Render<Card>(p => p
            .Add(c => c.Class, "card overflow-hidden")
            .Add(c => c.Style, "max-width: 20rem")
            .Add(c => c.Id, "tarjeta")
            .AddUnmatched("data-prueba", "1")
            .AddUnmatched("aria-labelledby", "titulo"));

        var div = cut.Find("div");
        div.ShouldHaveClasses("card", "overflow-hidden").ShouldHaveNoDuplicateClasses().ShouldHaveAria("labelledby", "titulo");
        Assert.Equal("max-width: 20rem", div.GetAttribute("style"));
        Assert.Equal("tarjeta", div.Id);
        Assert.Equal("1", div.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_Sections_UseTheirClasses()
    {
        var cut = Render<Card>(p => p
            .AddChildContent<CardHeader>(h => h.AddChildContent("Cabecera"))
            .AddChildContent<CardBody>(b => b.AddChildContent("Cuerpo").Add(c => c.Class, "p-3"))
            .AddChildContent<CardFooter>(f => f.AddChildContent("Pie")));

        cut.MarkupMatches("""
            <div class="card">
              <div class="card-header">Cabecera</div>
              <div class="card-body p-3">Cuerpo</div>
              <div class="card-footer">Pie</div>
            </div>
            """);
    }

    [Fact]
    public void CardTitle_Default_IsH5CardTitle()
    {
        var cut = Render<CardTitle>(p => p.AddChildContent("Título"));

        cut.MarkupMatches("<h5 class=\"card-title\">Título</h5>");
    }

    [Theory]
    [InlineData(2, "h2")]
    [InlineData(4, "h4")]
    [InlineData(0, "h1")]
    [InlineData(9, "h6")]
    public void CardTitle_WithLevel_UsesHeadingLimitedTo1And6(int nivel, string etiqueta)
    {
        var cut = Render<CardTitle>(p => p.Add(c => c.Level, nivel).AddChildContent("T"));

        Assert.Equal(etiqueta, cut.Find(".card-title").LocalName);
    }

    [Fact]
    public void CardTitle_InCardWithBackground_InheritsColorWithTextReset()
    {
        var cut = Render<Card>(p => p
            .Add(c => c.Background, Color.Success)
            .AddChildContent<CardTitle>(t => t.AddChildContent("T")));

        cut.Find(".card-title").ShouldHaveClasses("card-title", "text-reset");
    }

    [Fact]
    public void CardTitle_InCardWithoutBackground_AddsNoTextReset()
    {
        var cut = Render<Card>(p => p.AddChildContent<CardTitle>(t => t.AddChildContent("T")));

        cut.Find(".card-title").ShouldNotHaveClasses("text-reset");
    }

    [Fact]
    public void CardTitle_WhenBackgroundRemoved_RemovesTextReset()
    {
        var cut = Render<Card>(p => p
            .Add(c => c.Background, Color.Success)
            .AddChildContent<CardTitle>(t => t.AddChildContent("T")));

        cut.Render(p => p.Add(c => c.Background, (Color?)null));

        cut.Find(".card-title").ShouldNotHaveClasses("text-reset");
    }

    [Fact]
    public void CardText_WithClass_IsCardTextParagraph()
    {
        var cut = Render<CardText>(p => p.Add(c => c.Class, "card-text mb-0").AddChildContent("Texto"));

        cut.MarkupMatches("<p class=\"card-text mb-0\">Texto</p>");
    }

    [Theory]
    [InlineData(CardImagePosition.Top, "card-img-top")]
    [InlineData(CardImagePosition.Bottom, "card-img-bottom")]
    public void CardImage_TopOrBottom_IsImageWithoutOverlay(CardImagePosition posicion, string clase)
    {
        var cut = Render<CardImage>(p => p
            .Add(c => c.Src, "/img/1.jpg")
            .Add(c => c.Alt, "Paisaje")
            .Add(c => c.Position, posicion)
            .AddChildContent("No se muestra"));

        cut.MarkupMatches($"<img src=\"/img/1.jpg\" alt=\"Paisaje\" class=\"{clase}\" />");
    }

    [Fact]
    public void CardImage_Overlaid_RendersContentInCardImgOverlay()
    {
        var cut = Render<CardImage>(p => p
            .Add(c => c.Src, "/img/1.jpg")
            .Add(c => c.Alt, "")
            .Add(c => c.Position, CardImagePosition.Overlay)
            .Add(c => c.Class, "opacity-75")
            .Add(c => c.OverlayClass, "d-flex align-items-end")
            .AddChildContent("<h4>Encima</h4>"));

        cut.MarkupMatches("""
            <img src="/img/1.jpg" alt="" class="card-img opacity-75" />
            <div class="card-img-overlay d-flex align-items-end"><h4>Encima</h4></div>
            """);
    }

    [Fact]
    public void CardGroup_WithCards_IsCardGroupDiv()
    {
        var cut = Render<CardGroup>(p => p
            .AddChildContent<Card>(c => c.AddChildContent("1"))
            .AddChildContent<Card>(c => c.AddChildContent("2")));

        cut.MarkupMatches("<div class=\"card-group\"><div class=\"card\">1</div><div class=\"card\">2</div></div>");
    }
}
