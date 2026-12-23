
namespace Phydelta.Ph4Blazor.Tests.Components;

public class NavbarTogglerTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_AccessibleHamburgerButton()
    {
        var cut = Render<NavbarToggler>();

        cut.MarkupMatches("""
            <button type="button" class="btn navbar-toggler navbar-toggler-humburger-icon hover-bg-transparent"
                    aria-controls="navbarVerticalCollapse" aria-expanded="false" aria-label="Mostrar u ocultar el menú">
              <span class="navbar-toggle-icon"><span class="toggle-line"></span></span>
            </button>
            """);
    }

    [Fact]
    public void Click_OutsideLayout_DoesNothing()
    {
        var cut = Render<NavbarToggler>();

        cut.Find("button").Click();

        cut.Find("button").ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public void Render_WithIdClassAndAttributes_CombinesOnButton()
    {
        var cut = Render<NavbarToggler>(p => p
            .Add(x => x.Id, "hamburguesa")
            .Add(x => x.Class, "btn me-2")
            .Add(x => x.AriaLabel, "Menú")
            .AddUnmatched("data-prueba", "1"));

        var boton = cut.Find("button");
        Assert.Equal("hamburguesa", boton.Id);
        boton.ShouldHaveClasses("btn", "me-2").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Menú");
        Assert.Equal("1", boton.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_InStaticSsr_HandledByThemeScript()
    {
        UsarStaticSsr();

        var cut = Render<NavbarToggler>();

        Assert.Equal("", cut.Find("button").GetAttribute("data-p4b-collapse"));
    }

    [Theory]
    [InlineData(NavbarPosition.Horizontal)]
    [InlineData(NavbarPosition.Dual)]
    public void Click_InLayoutWithoutSideMenu_OpensAndClosesTopMenu(NavbarPosition posicion)
    {
        var cut = Render<Ph4Layout>(p => p
            .Add(x => x.Position, posicion)
            .Add<NavbarToggler>(x => x.TopNav));
        var boton = cut.Find("button");
        boton.ShouldHaveAria("controls", "navbarTopCollapse").ShouldHaveAria("expanded", "false");

        boton.Click();

        Assert.True(cut.Instance.Context.IsTopNavOpen);
        Assert.False(cut.Instance.Context.IsVerticalNavOpen);
        cut.Find("button").ShouldHaveAria("expanded", "true");

        cut.Find("button").Click();

        Assert.False(cut.Instance.Context.IsTopNavOpen);
    }

    [Theory]
    [InlineData(NavbarPosition.Vertical)]
    [InlineData(NavbarPosition.Combo)]
    public void Click_InLayoutWithSideMenu_OpensSideMenu(NavbarPosition posicion)
    {
        var cut = Render<Ph4Layout>(p => p
            .Add(x => x.Position, posicion)
            .Add<NavbarToggler>(x => x.TopNav));

        cut.Find("button").ShouldHaveAria("controls", "navbarVerticalCollapse").Click();

        Assert.True(cut.Instance.Context.IsVerticalNavOpen);
        Assert.False(cut.Instance.Context.IsTopNavOpen);
    }
}
