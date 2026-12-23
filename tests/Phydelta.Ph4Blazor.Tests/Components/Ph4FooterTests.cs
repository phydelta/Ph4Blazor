namespace Phydelta.Ph4Blazor.Tests.Components;

public class Ph4FooterTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithStartAndEnd_RendersPhoenixTwoColumns()
    {
        var cut = Render<Ph4Footer>(p => p
            .AddChildContent("Gracias por usar Ph4Blazor")
            .Add(x => x.End, "v1.0"));

        cut.MarkupMatches("""
            <footer class="footer position-absolute">
              <div class="row g-0 justify-content-between align-items-center h-100">
                <div class="col-12 col-sm-auto text-center">
                  <p class="mb-0 mt-2 mt-sm-0 text-body">Gracias por usar Ph4Blazor</p>
                </div>
                <div class="col-12 col-sm-auto text-center">
                  <p class="mb-0 text-body-tertiary">v1.0</p>
                </div>
              </div>
            </footer>
            """);
    }

    [Fact]
    public void Render_WithoutEnd_OnlyOneColumn()
    {
        var cut = Render<Ph4Footer>(p => p.AddChildContent("©"));

        Assert.Single(cut.FindAll("div.col-12"));
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_CombinesOnFooter()
    {
        var cut = Render<Ph4Footer>(p => p
            .Add(x => x.Id, "pie")
            .Add(x => x.Class, "footer bg-body")
            .Add(x => x.Style, "z-index: 1")
            .AddUnmatched("data-prueba", "1"));

        var footer = cut.Find("footer");
        Assert.Equal("pie", footer.Id);
        footer.ShouldHaveClasses("footer", "position-absolute", "bg-body").ShouldHaveNoDuplicateClasses();
        Assert.Equal("z-index: 1", footer.GetAttribute("style"));
        Assert.Equal("1", footer.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_InStaticSsr_RendersSameMarkup()
    {
        UsarStaticSsr();

        var cut = Render<Ph4Footer>(p => p.AddChildContent("©"));

        Assert.Single(cut.FindAll("footer.footer"));
    }
}
