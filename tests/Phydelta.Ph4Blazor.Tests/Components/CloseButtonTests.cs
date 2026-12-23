using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class CloseButtonTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersBtnCloseWithAriaLabelClose()
    {
        var cut = Render<CloseButton>();

        cut.MarkupMatches("<button type=\"button\" class=\"btn-close\" aria-label=\"Cerrar\"></button>");
    }

    [Fact]
    public void Render_OwnAriaLabel_UsesIt()
    {
        var cut = Render<CloseButton>(p => p.Add(c => c.AriaLabel, "Cerrar el aviso"));

        cut.Find("button").ShouldHaveAria("label", "Cerrar el aviso");
    }

    [Fact]
    public void Render_White_EmitsDataBsThemeDark()
    {
        var cut = Render<CloseButton>(p => p.Add(c => c.White, true));

        Assert.Equal("dark", cut.Find("button").GetAttribute("data-bs-theme"));
    }

    [Fact]
    public void Render_WithoutWhite_KeepsConsumerDataBsTheme()
    {
        var cut = Render<CloseButton>(p => p.AddUnmatched("data-bs-theme", "light"));

        Assert.Equal("light", cut.Find("button").GetAttribute("data-bs-theme"));
    }

    [Fact]
    public void Click_Enabled_RaisesOnClick()
    {
        var clics = 0;
        var cut = Render<CloseButton>(p => p.Add(c => c.OnClick, (MouseEventArgs _) => clics++));

        cut.Find("button").Click();

        Assert.Equal(1, clics);
    }

    [Fact]
    public void Click_Disabled_EmitsDisabledAndDoesNotRaiseOnClick()
    {
        var clics = 0;
        var cut = Render<CloseButton>(p => p.Add(c => c.Disabled, true).Add(c => c.OnClick, (MouseEventArgs _) => clics++));

        var boton = cut.Find("button");
        Assert.True(boton.HasAttribute("disabled"));
        boton.Click();
        Assert.Equal(0, clics);
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutReplacing()
    {
        var cut = Render<CloseButton>(p => p.Add(c => c.Class, "ms-auto btn-close").Add(c => c.Id, "cerrar"));

        var boton = cut.Find("button").ShouldHaveClasses("btn-close", "ms-auto").ShouldHaveNoDuplicateClasses();
        Assert.Equal("cerrar", boton.Id);
    }
}
