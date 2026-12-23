using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavbarIconsTests : Ph4BlazorTestContext
{
    private static RenderFragment ConTema(ThemeSettings tema, RenderFragment contenido) => b =>
    {
        b.OpenComponent<CascadingValue<ThemeSettings>>(0);
        b.AddComponentParameter(1, "Value", tema);
        b.AddComponentParameter(2, "ChildContent", contenido);
        b.CloseComponent();
    };

    private static RenderFragment Iconos(bool? slim, RenderFragment? hijos = null) => b =>
    {
        b.OpenComponent<NavbarIcons>(0);
        if (slim is not null)
        {
            b.AddComponentParameter(1, nameof(NavbarIcons.Slim), slim);
        }
        b.AddComponentParameter(2, nameof(NavbarIcons.ChildContent), hijos ?? (RenderFragment)(_ => { }));
        b.CloseComponent();
    };

    [Fact]
    public void Render_Default_RendersIconListWithClasses()
    {
        var cut = Render<NavbarIcons>(p => p
            .Add(c => c.Class, "extra")
            .Add(c => c.Id, "iconos")
            .AddUnmatched("data-prueba", "x")
            .Add(c => c.ChildContent, (RenderFragment)(b => b.AddMarkupContent(0, "<li class=\"nav-item\">A</li>"))));

        var ul = cut.Find("ul");
        ul.ShouldHaveClasses("navbar-nav", "navbar-nav-icons", "flex-row", "extra").ShouldHaveNoDuplicateClasses();
        Assert.Equal("iconos", ul.Id);
        Assert.Equal("x", ul.GetAttribute("data-prueba"));
        Assert.Equal("A", cut.Find("ul > li").TextContent);
        Assert.False(cut.Instance.IsSlim);
    }

    [Theory]
    [InlineData(NavbarTopShape.Slim, NavbarPosition.Horizontal, true)]
    [InlineData(NavbarTopShape.Slim, NavbarPosition.Vertical, true)]
    [InlineData(NavbarTopShape.Slim, NavbarPosition.Dual, false)]
    [InlineData(NavbarTopShape.Default, NavbarPosition.Horizontal, false)]
    public void IsSlim_ByThemeShape_FollowsSlimBar(NavbarTopShape forma, NavbarPosition posicion, bool esperado)
    {
        var tema = ThemeSettings.Default with { NavbarTopShape = forma, NavbarPosition = posicion };

        var cut = Render(ConTema(tema, Iconos(slim: null)));

        Assert.Equal(esperado, cut.FindComponent<NavbarIcons>().Instance.IsSlim);
    }

    [Fact]
    public void IsSlim_SlimParameter_TakesPrecedenceOverTheme()
    {
        var tema = ThemeSettings.Default with { NavbarTopShape = NavbarTopShape.Slim };

        var cut = Render(ConTema(tema, Iconos(slim: false)));

        Assert.False(cut.FindComponent<NavbarIcons>().Instance.IsSlim);
    }

    [Fact]
    public void Render_WithSlim_WidgetsUseSlimVariant()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render(Iconos(slim: true, b =>
        {
            b.OpenComponent<AppLauncher>(0);
            b.CloseComponent();
        }));

        // The trigger goes in its <li class="nav-item dropdown"> and uses the small icon of the narrow bar.
        var li = cut.Find("ul.navbar-nav-icons > li");
        li.ShouldHaveClasses("nav-item", "dropdown");
        Assert.Equal("10", li.QuerySelector("svg")!.GetAttribute("width"));
    }

    [Fact]
    public void StaticSsr_Render_RendersSameMarkupWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<NavbarIcons>();

        cut.Find("ul.navbar-nav-icons");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_Render_RendersSameMarkupWithoutJs()
    {
        UsarPrerender();

        var cut = Render<NavbarIcons>(ps => ps.SetAssignedRenderMode(RenderMode.InteractiveServer));

        cut.Find("ul.navbar-nav-icons");
        Assert.Empty(JSInterop.Invocations);
    }
}
