using Phydelta.Ph4Blazor.Icons;

namespace Phydelta.Ph4Blazor.Tests.Icons;

public class IconSetsTests
{
    [Fact]
    public void FeatherIcons_SameProperty_ReturnsSameInstance()
    {
        Assert.Same(FeatherIcons.Home, FeatherIcons.Home);
        Assert.Equal("feather feather-home", FeatherIcons.Home.CssClass);
    }

    [Fact]
    public void FeatherIconCatalog_All_ContainsAllIconsSortedAndUnique()
    {
        var todos = FeatherIconCatalog.All;

        Assert.Equal(287, todos.Count);
        Assert.Equal(todos.Select(e => e.Name).Order(StringComparer.Ordinal), todos.Select(e => e.Name));
        Assert.Equal(todos.Count, todos.Select(e => e.MemberName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(todos, e => Assert.IsType<SvgIconSource>(e.Source));
    }

    [Fact]
    public void FeatherIconCatalog_Entry_ReferencesFeatherIconsProperty()
    {
        var entrada = Assert.Single(FeatherIconCatalog.All, e => e.Name == "arrow-down-circle");

        Assert.Equal(nameof(FeatherIcons.ArrowDownCircle), entrada.MemberName);
        Assert.Same(FeatherIcons.ArrowDownCircle, entrada.Source);
    }

    [Fact]
    public void FeatherIconCatalog_TryGet_FindsByNameAndFailsIfMissing()
    {
        Assert.True(FeatherIconCatalog.TryGet("bell", out var campana));
        Assert.Same(FeatherIcons.Bell, campana);
        Assert.False(FeatherIconCatalog.TryGet("no-existe", out var ninguno));
        Assert.Null(ninguno);
    }

    [Fact]
    public void FeatherIconCatalog_Search_FiltersByNameAndTagIgnoringCase()
    {
        Assert.Equal(FeatherIconCatalog.All.Count, FeatherIconCatalog.Search("  ").Count());
        Assert.Contains(FeatherIconCatalog.Search("ALERT"), e => e.Name == "alert-circle");
        // "pulse" is a label of "activity", not part of its name.
        Assert.Contains(FeatherIconCatalog.Search("pulse"), e => e.Name == "activity");
        Assert.Empty(FeatherIconCatalog.Search("zzzz-ningun-icono"));
    }

    [Theory]
    [InlineData("house", "fa-solid fa-house")]
    [InlineData("fa-house", "fa-solid fa-house")]
    [InlineData(" bell ", "fa-solid fa-bell")]
    public void FontAwesomeIcons_Solid_GeneratesClasses(string nombre, string esperado) =>
        Assert.Equal(esperado, FontAwesomeIcons.Solid(nombre).CssClass);

    [Fact]
    public void FontAwesomeIcons_RegularAndBrands_GenerateClasses()
    {
        Assert.Equal("fa-regular fa-bell", FontAwesomeIcons.Regular("bell").CssClass);
        Assert.Equal("fa-brands fa-github", FontAwesomeIcons.Brands("github").CssClass);
        Assert.Equal("_content/Phydelta.Ph4Blazor.Icons/fontawesome/css/all.min.css", FontAwesomeIcons.StylesheetPath);
    }

    [Theory]
    [InlineData("bell", "uil uil-bell")]
    [InlineData("uil-bell", "uil uil-bell")]
    public void UniconsIcons_Line_GeneratesClasses(string nombre, string esperado) =>
        Assert.Equal(esperado, UniconsIcons.Line(nombre).CssClass);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Helpers_EmptyName_Throw(string nombre)
    {
        Assert.Throws<ArgumentException>(() => FontAwesomeIcons.Solid(nombre));
        Assert.Throws<ArgumentException>(() => UniconsIcons.Line(nombre));
        Assert.Throws<ArgumentException>(() => IconSource.Css(nombre));
        Assert.Throws<ArgumentException>(() => IconSource.Svg(nombre));
    }
}
