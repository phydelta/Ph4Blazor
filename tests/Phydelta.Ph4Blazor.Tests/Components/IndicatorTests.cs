using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class IndicatorTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_IsSpanWithPrimaryDot()
    {
        var cut = Render<Indicator>(p => p.AddChildContent("<svg></svg>"));

        cut.MarkupMatches("<span class=\"icon-indicator icon-indicator-primary\"><svg></svg></span>");
    }

    [Fact]
    public void Render_WithCountAndLabel_ShowsHiddenNumberAndAccessibleText()
    {
        var cut = Render<Indicator>(p => p
            .Add(i => i.Count, 3)
            .Add(i => i.AriaLabel, "3 artículos en el carrito"));

        var numero = cut.Find(".icon-indicator-number");
        Assert.Equal("3", numero.TextContent);
        Assert.Equal("true", numero.GetAttribute("aria-hidden"));
        Assert.Equal("3 artículos en el carrito", cut.Find(".visually-hidden").TextContent);
    }

    [Fact]
    public void Render_CountWithoutLabel_NumberIsReadable()
    {
        var cut = Render<Indicator>(p => p.Add(i => i.Count, 5));

        Assert.False(cut.Find(".icon-indicator-number").HasAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_CountAboveMaxCount_ShowsMaxWithPlus()
    {
        var cut = Render<Indicator>(p => p.Add(i => i.Count, 150).Add(i => i.MaxCount, 99));

        Assert.Equal("99+", cut.Find(".icon-indicator-number").TextContent);
    }

    [Fact]
    public void Render_SmallAndColor_AddsSmAndColor()
    {
        var cut = Render<Indicator>(p => p.Add(i => i.Small, true).Add(i => i.Color, Color.Danger));

        cut.Find("span").ShouldHaveClasses("icon-indicator", "icon-indicator-danger", "icon-indicator-sm");
    }

    [Fact]
    public void Render_WithHrefAndClass_IsLinkWithCombinedClasses()
    {
        var cut = Render<Indicator>(p => p
            .Add(i => i.Href, "/carrito")
            .Add(i => i.Class, "nav-link px-2 icon-indicator")
            .AddUnmatched("role", "button"));

        var a = cut.Find("a");
        a.ShouldHaveClasses("nav-link", "px-2", "icon-indicator", "icon-indicator-primary").ShouldHaveNoDuplicateClasses()
            .ShouldHaveRole("button");
        Assert.Equal("/carrito", a.GetAttribute("href"));
    }

    [Fact]
    public void Click_WithOnClick_IsButtonThatNotifies()
    {
        var pulsado = false;
        var cut = Render<Indicator>(p => p.Add(i => i.OnClick, (MouseEventArgs _) => pulsado = true));

        var boton = cut.Find("button");
        Assert.Equal("button", boton.GetAttribute("type"));
        boton.Click();

        Assert.True(pulsado);
    }

    [Fact]
    public void Render_ShowFalse_RemovesDotNumberAndText()
    {
        var cut = Render<Indicator>(p => p
            .Add(i => i.Show, false)
            .Add(i => i.Count, 2)
            .Add(i => i.AriaLabel, "Avisos")
            .Add(i => i.Class, "nav-link")
            .AddChildContent("Icono"));

        cut.MarkupMatches("<span class=\"nav-link\">Icono</span>");
    }
}
