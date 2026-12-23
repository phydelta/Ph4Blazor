namespace Phydelta.Ph4Blazor.Tests.Components;

public class SpinnerTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersBorderSpinnerWithStatusRoleAndHiddenText()
    {
        var cut = Render<Spinner>();

        cut.MarkupMatches(
            "<span class=\"spinner-border\" role=\"status\"><span class=\"visually-hidden\">Cargando...</span></span>");
    }

    [Theory]
    [InlineData(SpinnerType.Grow, null, Size.Medium, "spinner-grow")]
    [InlineData(SpinnerType.Border, Color.Danger, Size.Small, "spinner-border spinner-border-sm text-danger")]
    [InlineData(SpinnerType.Grow, Color.Success, Size.Small, "spinner-grow spinner-grow-sm text-success")]
    public void Render_TypeColorAndSize_UsesProviderClasses(SpinnerType tipo, Color? color, Size tamano, string esperado)
    {
        var cut = Render<Spinner>(p => p.Add(c => c.Type, tipo).Add(c => c.Color, color).Add(c => c.Size, tamano));

        Assert.Equal(esperado, cut.Find("[role=status]").GetAttribute("class"));
    }

    [Fact]
    public void Render_OwnLabel_UsesItAsHiddenText()
    {
        var cut = Render<Spinner>(p => p.Add(c => c.AriaLabel, "Guardando..."));

        Assert.Equal("Guardando...", cut.Find(".visually-hidden").TextContent);
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesWithoutDuplicates()
    {
        var cut = Render<Spinner>(p => p.Add(c => c.Class, "me-2 spinner-border").Add(c => c.Style, "width: 3rem")
            .Add(c => c.Id, "carga").AddUnmatched("aria-hidden", "true"));

        var spinner = cut.Find("[role=status]").ShouldHaveClasses("spinner-border", "me-2").ShouldHaveNoDuplicateClasses()
            .ShouldHaveAria("hidden", "true");
        Assert.Equal("carga", spinner.Id);
        Assert.Equal("width: 3rem", spinner.GetAttribute("style"));
    }
}
