using System.Globalization;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ProgressBarTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersBootstrap53Markup()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 70));

        cut.MarkupMatches(
            "<div class=\"progress\" role=\"progressbar\" aria-valuenow=\"70\" aria-valuemin=\"0\" aria-valuemax=\"100\">"
            + "<div class=\"progress-bar\" style=\"width: 70%\"></div></div>");
    }

    [Fact]
    public void Render_OwnMinAndMax_ComputesPercentageAndExposesInAria()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 15).Add(c => c.Min, 10).Add(c => c.Max, 30));

        cut.Find("[role=progressbar]").ShouldHaveAria("valuenow", "15").ShouldHaveAria("valuemin", "10").ShouldHaveAria("valuemax", "30");
        Assert.Equal("width: 25%", cut.Find(".progress-bar").GetAttribute("style"));
    }

    [Theory]
    [InlineData(-5, "width: 0%")]
    [InlineData(150, "width: 100%")]
    [InlineData(33.333, "width: 33.33%")]
    public void Render_ValueOutOfRangeOrDecimal_ClampsAndFormatsWidth(double valor, string esperado)
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, valor));

        Assert.Equal(esperado, cut.Find(".progress-bar").GetAttribute("style"));
    }

    [Fact]
    public void Render_CultureWithDecimalComma_UsesDotInAriaAndStyle()
    {
        var anterior = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("es-ES");
        try
        {
            var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 12.5));

            cut.Find("[role=progressbar]").ShouldHaveAria("valuenow", "12.5");
            Assert.Equal("width: 12.5%", cut.Find(".progress-bar").GetAttribute("style"));
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    [Fact]
    public void Render_MaxEqualToMin_RendersZero()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 5).Add(c => c.Min, 5).Add(c => c.Max, 5));

        Assert.Equal("width: 0%", cut.Find(".progress-bar").GetAttribute("style"));
    }

    [Fact]
    public void Render_ColorStripesAndAnimation_UsesProviderClasses()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 40).Add(c => c.Color, Color.Info).Add(c => c.Animated, true)
            .Add(c => c.BarClass, "rounded-3"));

        cut.Find(".progress-bar").ShouldHaveClasses("progress-bar", "bg-info", "progress-bar-striped", "progress-bar-animated", "rounded-3");
    }

    [Fact]
    public void Render_ShowValue_ShowsPercentage()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 50).Add(c => c.ShowValue, true));

        Assert.Equal("50%", cut.Find(".progress-bar").TextContent);
    }

    [Fact]
    public void Render_WithLabel_UsesItInsteadOfPercentage()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 50).Add(c => c.ShowValue, true).AddChildContent("Mitad"));

        Assert.Equal("Mitad", cut.Find(".progress-bar").TextContent);
    }

    [Fact]
    public void Render_HeightAndAriaLabel_AppliedToProgressbarElement()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 10).Add(c => c.Height, "15px").Add(c => c.AriaLabel, "Subida"));

        var barra = cut.Find("[role=progressbar]").ShouldHaveAria("label", "Subida");
        Assert.Equal("height: 15px", barra.GetAttribute("style"));
    }

    [Fact]
    public void Render_AriaLabelInExtraAttributes_KeepsIt()
    {
        var cut = Render<ProgressBar>(p => p.AddUnmatched("aria-label", "Del consumidor"));

        cut.Find("[role=progressbar]").ShouldHaveAria("label", "Del consumidor");
    }

    [Fact]
    public void Render_WithClassAndStyle_CombinesOnContainer()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Class, "mb-3 progress").Add(c => c.Style, "height: 1px").Add(c => c.Height, "10px"));

        var barra = cut.Find("[role=progressbar]").ShouldHaveClasses("progress", "mb-3").ShouldHaveNoDuplicateClasses();
        Assert.Equal("height: 1px", barra.GetAttribute("style"));
    }

    [Fact]
    public void Render_ValueChange_UpdatesWidthAndAria()
    {
        var cut = Render<ProgressBar>(p => p.Add(c => c.Value, 10));

        cut.Render(p => p.Add(c => c.Value, 80));

        cut.Find("[role=progressbar]").ShouldHaveAria("valuenow", "80");
        Assert.Equal("width: 80%", cut.Find(".progress-bar").GetAttribute("style"));
    }
}

public class ProgressTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_SeveralBars_RendersProgressStackedWithOneProgressPerSegment()
    {
        var cut = Render<Progress>(p => p.Add(c => c.Height, "15px")
            .AddChildContent<ProgressBar>(b => b.Add(c => c.Value, 15).Add(c => c.AriaLabel, "Uno"))
            .AddChildContent<ProgressBar>(b => b.Add(c => c.Value, 30).Add(c => c.Color, Color.Success).Add(c => c.AriaLabel, "Dos")));

        cut.MarkupMatches(
            "<div class=\"progress-stacked\" style=\"height: 15px\">"
            + "<div class=\"progress\" style=\"width: 15%; height: 15px\" role=\"progressbar\" aria-label=\"Uno\" aria-valuenow=\"15\" aria-valuemin=\"0\" aria-valuemax=\"100\"><div class=\"progress-bar\"></div></div>"
            + "<div class=\"progress\" style=\"width: 30%; height: 15px\" role=\"progressbar\" aria-label=\"Dos\" aria-valuenow=\"30\" aria-valuemin=\"0\" aria-valuemax=\"100\"><div class=\"progress-bar bg-success\"></div></div>"
            + "</div>");
    }

    [Fact]
    public void Render_SegmentWithOwnHeight_TakesPrecedenceOverContainer()
    {
        var cut = Render<Progress>(p => p.Add(c => c.Height, "15px")
            .AddChildContent<ProgressBar>(b => b.Add(c => c.Value, 50).Add(c => c.Height, "20px")));

        Assert.Equal("width: 50%; height: 20px", cut.Find(".progress").GetAttribute("style"));
    }

    [Fact]
    public void Render_WithoutHeight_EmitsNoStyle()
    {
        var cut = Render<Progress>(p => p.AddChildContent<ProgressBar>(b => b.Add(c => c.Value, 50)));

        Assert.False(cut.Find(".progress-stacked").HasAttribute("style"));
        Assert.Equal("width: 50%", cut.Find(".progress").GetAttribute("style"));
    }

    [Fact]
    public void Render_WithClassAndAttributes_CombinesWithoutDuplicates()
    {
        var cut = Render<Progress>(p => p.Add(c => c.Class, "mb-3 progress-stacked").Add(c => c.Id, "pila").AddUnmatched("data-prueba", "1"));

        var pila = cut.Find("div").ShouldHaveClasses("progress-stacked", "mb-3").ShouldHaveNoDuplicateClasses();
        Assert.Equal("pila", pila.Id);
        Assert.Equal("1", pila.GetAttribute("data-prueba"));
    }
}
