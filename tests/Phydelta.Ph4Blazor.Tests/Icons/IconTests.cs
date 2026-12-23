using Phydelta.Ph4Blazor.Icons;

namespace Phydelta.Ph4Blazor.Tests.Icons;

public class IconTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_SvgSource_RendersInlineSvgWithFeatherAttributes()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FeatherIcons.Home));

        var svg = cut.Find("svg");
        svg.ShouldHaveClasses("p4b-icon", "feather", "feather-home").ShouldHaveNoDuplicateClasses();
        Assert.Equal("0 0 24 24", svg.GetAttribute("viewBox"));
        Assert.Equal("1em", svg.GetAttribute("width"));
        Assert.Equal("1em", svg.GetAttribute("height"));
        Assert.Equal("none", svg.GetAttribute("fill"));
        Assert.Equal("currentColor", svg.GetAttribute("stroke"));
        Assert.Equal("2", svg.GetAttribute("stroke-width"));
        Assert.NotEmpty(svg.QuerySelectorAll("path"));
        Assert.Empty(cut.FindAll("span"));
    }

    [Fact]
    public void Render_CssSource_RendersSpanWithIconClasses()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FontAwesomeIcons.Solid("house")));

        var span = cut.Find("span");
        span.ShouldHaveClasses("p4b-icon", "fa-solid", "fa-house").ShouldHaveNoDuplicateClasses();
        Assert.Empty(span.Children);
        Assert.Empty(cut.FindAll("svg"));
    }

    [Fact]
    public void Render_SvgWithoutTitle_IsDecorative()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FeatherIcons.Bell));

        var svg = cut.Find("svg").ShouldHaveAria("hidden", "true").ShouldNotHaveAria("label");
        Assert.False(svg.HasAttribute("role"));
        Assert.Empty(svg.GetElementsByTagName("title"));
    }

    [Fact]
    public void Render_SvgWithTitle_ExposedAsImageWithTitleAndAriaLabel()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FeatherIcons.Bell).Add(c => c.Title, "Notificaciones"));

        var svg = cut.Find("svg").ShouldHaveRole("img").ShouldHaveAria("label", "Notificaciones").ShouldNotHaveAria("hidden");
        var titulo = Assert.Single(svg.GetElementsByTagName("title"));
        Assert.Equal("Notificaciones", titulo.TextContent);
        Assert.Same(svg.FirstElementChild, titulo);
    }

    [Fact]
    public void Render_CssWithTitle_ExposedAsImageWithAriaLabel()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, UniconsIcons.Line("bell")).Add(c => c.Title, "Avisos"));

        cut.Find("span")
            .ShouldHaveClasses("uil", "uil-bell")
            .ShouldHaveRole("img")
            .ShouldHaveAria("label", "Avisos")
            .ShouldNotHaveAria("hidden");
    }

    [Fact]
    public void Render_CssWithoutTitle_IsDecorative()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FontAwesomeIcons.Brands("github")));

        var span = cut.Find("span").ShouldHaveAria("hidden", "true").ShouldNotHaveAria("label");
        Assert.False(span.HasAttribute("role"));
    }

    [Fact]
    public void Render_WithClassStyleIdAndAttributes_MergesWithoutReplacingGenerated()
    {
        var cut = Render<Icon>(p => p
            .Add(c => c.Source, FeatherIcons.Home)
            .Add(c => c.Id, "inicio")
            .Add(c => c.Class, "me-2 feather p4b-icon")
            .Add(c => c.Style, "height: 70px; width: 70px")
            .AddUnmatched("data-prueba", "1"));

        var svg = cut.Find("svg")
            .ShouldHaveClasses("p4b-icon", "feather", "feather-home", "me-2")
            .ShouldHaveNoDuplicateClasses();
        Assert.Equal("inicio", svg.Id);
        Assert.Equal("height: 70px; width: 70px", svg.GetAttribute("style"));
        Assert.Equal("1", svg.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_ConsumerAttributes_OverrideIconAttributes()
    {
        var cut = Render<Icon>(p => p
            .Add(c => c.Source, FeatherIcons.Home)
            .AddUnmatched("width", "16px")
            .AddUnmatched("stroke-width", "1.5")
            .AddUnmatched("aria-hidden", "false"));

        var svg = cut.Find("svg");
        Assert.Equal("16px", svg.GetAttribute("width"));
        Assert.Equal("1.5", svg.GetAttribute("stroke-width"));
        // Accessibility is decided by Title, not by a loose attribute.
        svg.ShouldHaveAria("hidden", "true");
    }

    [Fact]
    public void Render_ClassOnCssIcon_DoesNotDuplicateFontClasses()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FontAwesomeIcons.Solid("bell")).Add(c => c.Class, "fa-solid text-danger fs-3"));

        cut.Find("span")
            .ShouldHaveClasses("fa-solid", "fa-bell", "text-danger", "fs-3")
            .ShouldHaveNoDuplicateClasses();
    }

    [Theory]
    [InlineData(IconSize.ExtraSmall, "p4b-icon-xs")]
    [InlineData(IconSize.Small, "p4b-icon-sm")]
    [InlineData(IconSize.Large, "p4b-icon-lg")]
    [InlineData(IconSize.ExtraLarge, "p4b-icon-xl")]
    [InlineData(IconSize.Double, "p4b-icon-2x")]
    [InlineData(IconSize.Triple, "p4b-icon-3x")]
    public void Render_WithSize_AddsSizeClass(IconSize size, string clase)
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FeatherIcons.Home).Add(c => c.Size, size));

        cut.Find("svg").ShouldHaveClasses(clase);
    }

    [Fact]
    public void Render_WithoutSizeOrColor_AddsNoSizeOrColorClasses()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FontAwesomeIcons.Solid("house")));

        Assert.Equal("p4b-icon fa-solid fa-house", cut.Find("span").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithColor_UsesProviderTextColor()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FeatherIcons.Bell).Add(c => c.Color, Color.Danger));

        cut.Find("svg").ShouldHaveClasses("text-danger");
    }

    [Fact]
    public void Render_ParameterChange_UpdatesIcon()
    {
        var cut = Render<Icon>(p => p.Add(c => c.Source, FeatherIcons.Home));

        cut.Render(p => p.Add(c => c.Source, FontAwesomeIcons.Regular("bell")).Add(c => c.Title, "Campana"));

        Assert.Empty(cut.FindAll("svg"));
        cut.Find("span").ShouldHaveClasses("fa-regular", "fa-bell").ShouldHaveRole("img");
    }

    [Fact]
    public void Render_WithoutSource_Throws()
    {
        var excepcion = Assert.Throws<InvalidOperationException>(() => Render<Icon>());

        Assert.Contains(nameof(Icon.Source), excepcion.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_OwnSvg_UsesItsViewBoxAndAttributes()
    {
        var fuente = IconSource.Svg("""<circle cx="8" cy="8" r="8"/>""", "0 0 16 16", "mi-icono",
            new Dictionary<string, object> { ["fill"] = "currentColor" });

        var cut = Render<Icon>(p => p.Add(c => c.Source, fuente));

        var svg = cut.Find("svg").ShouldHaveClasses("p4b-icon", "mi-icono");
        Assert.Equal("0 0 16 16", svg.GetAttribute("viewBox"));
        Assert.Equal("currentColor", svg.GetAttribute("fill"));
        Assert.Single(svg.GetElementsByTagName("circle"));
    }
}
