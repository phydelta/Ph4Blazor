namespace Phydelta.Ph4Blazor.Tests.Components;

public class PlaceholderTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersDecorativeSpan()
    {
        var cut = Render<Placeholder>();

        cut.MarkupMatches("<span class=\"placeholder\" aria-hidden=\"true\"></span>");
    }

    [Fact]
    public void Render_ColumnsColorAndSize_UsesProviderClasses()
    {
        var cut = Render<Placeholder>(p => p.Add(c => c.Columns, 12).Add(c => c.Color, Color.Primary).Add(c => c.Size, PlaceholderSize.Large));

        Assert.Equal("placeholder col-12 bg-primary placeholder-lg", cut.Find("span").GetAttribute("class"));
    }

    [Fact]
    public void Render_ColumnsOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Render<Placeholder>(p => p.Add(c => c.Columns, 13)));
    }

    [Fact]
    public void Render_WidthByClassOrStyle_CombinesThem()
    {
        var cut = Render<Placeholder>(p => p.Add(c => c.Class, "w-75 placeholder").Add(c => c.Style, "width: 25%").Add(c => c.Id, "linea"));

        var marcador = cut.Find("span").ShouldHaveClasses("placeholder", "w-75").ShouldHaveNoDuplicateClasses();
        Assert.Equal("width: 25%", marcador.GetAttribute("style"));
        Assert.Equal("linea", marcador.Id);
    }
}

public class PlaceholderGroupTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersDivWithPlaceholderGlow()
    {
        var cut = Render<PlaceholderGroup>(p => p.AddChildContent<Placeholder>(c => c.Add(x => x.Columns, 12)));

        cut.MarkupMatches(
            "<div class=\"placeholder-glow\"><span class=\"placeholder col-12\" aria-hidden=\"true\"></span></div>");
    }

    [Fact]
    public void Render_WaveAndElement_UsesPlaceholderWaveAndTag()
    {
        var cut = Render<PlaceholderGroup>(p => p.Add(c => c.Animation, PlaceholderAnimation.Wave).Add(c => c.TagName, "h5"));

        Assert.Equal("placeholder-wave", cut.Find("h5").GetAttribute("class"));
    }

    [Fact]
    public void Render_EmptyTagName_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<PlaceholderGroup>(p => p.Add(c => c.TagName, " ")));
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesWithoutDuplicates()
    {
        var cut = Render<PlaceholderGroup>(p => p.Add(c => c.Class, "card-title placeholder-glow").Add(c => c.Style, "margin: 0")
            .Add(c => c.Id, "titulo").AddUnmatched("aria-busy", "true"));

        var grupo = cut.Find("div").ShouldHaveClasses("placeholder-glow", "card-title").ShouldHaveNoDuplicateClasses()
            .ShouldHaveAria("busy", "true");
        Assert.Equal("titulo", grupo.Id);
        Assert.Equal("margin: 0", grupo.GetAttribute("style"));
    }
}
