using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ButtonTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersSolidPrimaryButtonOfTypeButton()
    {
        var cut = Render<Button>(p => p.AddChildContent("Guardar"));

        var boton = cut.Find("button");
        Assert.Equal("btn btn-primary", boton.GetAttribute("class"));
        Assert.Equal("button", boton.GetAttribute("type"));
        Assert.Equal("Guardar", boton.TextContent);
        Assert.False(boton.HasAttribute("disabled"));
        boton.ShouldNotHaveAria("busy");
    }

    [Theory]
    [InlineData(ButtonVariant.Outline, Color.Danger, Size.Small, "btn btn-outline-danger btn-sm")]
    [InlineData(ButtonVariant.Subtle, Color.Success, Size.Large, "btn btn-subtle-success btn-lg")]
    [InlineData(ButtonVariant.Link, Color.Secondary, Size.Medium, "btn btn-link text-secondary")]
    public void Render_VariantColorAndSize_UsesProviderClasses(ButtonVariant variante, Color color, Size tamano, string esperado)
    {
        var cut = Render<Button>(p => p.Add(c => c.Variant, variante).Add(c => c.Color, color).Add(c => c.Size, tamano));

        Assert.Equal(esperado, cut.Find("button").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithPhoenixTheme_UsesBtnPhoenix()
    {
        Services.AddPh4Blazor().AddPhoenixTheme();

        var cut = Render<Button>(p => p.Add(c => c.Variant, ButtonVariant.Neutral).Add(c => c.Color, Color.Secondary));

        cut.Find("button").ShouldHaveClasses("btn", "btn-phoenix-secondary");
    }

    [Fact]
    public void Render_PillAndBlock_AddsRoundedPillAndFullWidth()
    {
        var cut = Render<Button>(p => p.Add(c => c.Pill, true).Add(c => c.Block, true));

        cut.Find("button").ShouldHaveClasses("btn", "btn-primary", "rounded-pill", "w-100");
    }

    [Theory]
    [InlineData(ButtonType.Submit, "submit")]
    [InlineData(ButtonType.Reset, "reset")]
    public void Render_Type_EmitsTypeAttribute(ButtonType tipo, string esperado)
    {
        var cut = Render<Button>(p => p.Add(c => c.Type, tipo));

        Assert.Equal(esperado, cut.Find("button").GetAttribute("type"));
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutReplacing()
    {
        var cut = Render<Button>(p => p.Add(c => c.Class, "me-1 mb-1 btn").Add(c => c.Pill, true));

        cut.Find("button").ShouldHaveClasses("btn", "btn-primary", "rounded-pill", "me-1", "mb-1").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_IdStyleAndAdditionalAttributes_AppliedToButton()
    {
        var cut = Render<Button>(p => p.Add(c => c.Id, "guardar").Add(c => c.Style, "width: 10rem")
            .AddUnmatched("title", "Guardar cambios").AddUnmatched("data-prueba", "1"));

        var boton = cut.Find("button");
        Assert.Equal("guardar", boton.Id);
        Assert.Equal("width: 10rem", boton.GetAttribute("style"));
        Assert.Equal("Guardar cambios", boton.GetAttribute("title"));
        Assert.Equal("1", boton.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Click_Enabled_RaisesOnClick()
    {
        var clics = 0;
        var cut = Render<Button>(p => p.Add(c => c.OnClick, (MouseEventArgs _) => clics++));

        cut.Find("button").Click();

        Assert.Equal(1, clics);
    }

    [Fact]
    public void Render_Disabled_EmitsDisabledAndDoesNotRaiseOnClick()
    {
        var clics = 0;
        var cut = Render<Button>(p => p.Add(c => c.Disabled, true).Add(c => c.OnClick, (MouseEventArgs _) => clics++));

        var boton = cut.Find("button");
        Assert.True(boton.HasAttribute("disabled"));
        boton.Click();
        Assert.Equal(0, clics);
    }

    [Fact]
    public void Render_Loading_ShowsDecorativeSpinnerMarksAriaBusyAndDisables()
    {
        var clics = 0;
        var cut = Render<Button>(p => p.Add(c => c.Loading, true).AddChildContent("Enviando")
            .Add(c => c.IconStart, (RenderFragment)(b => b.AddMarkupContent(0, "<i class=\"icono\"></i>")))
            .Add(c => c.OnClick, (MouseEventArgs _) => clics++));

        var boton = cut.Find("button").ShouldHaveAria("busy", "true");
        Assert.True(boton.HasAttribute("disabled"));
        var spinner = boton.QuerySelector("span")!;
        spinner.ShouldHaveClasses("spinner-border", "spinner-border-sm", "me-1").ShouldHaveAria("hidden", "true");
        Assert.Empty(boton.QuerySelectorAll(".icono"));
        Assert.Equal("Enviando", boton.TextContent);
        boton.Click();
        Assert.Equal(0, clics);
    }

    [Fact]
    public void Render_IconsWithText_WrapsThemWithSpacing()
    {
        var cut = Render<Button>(p => p.AddChildContent("Borrar")
            .Add(c => c.IconStart, (RenderFragment)(b => b.AddMarkupContent(0, "<i class=\"inicio\"></i>")))
            .Add(c => c.IconEnd, (RenderFragment)(b => b.AddMarkupContent(0, "<i class=\"fin\"></i>"))));

        cut.Find("button").MarkupMatches(
            "<button type=\"button\" class=\"btn btn-primary\"><span class=\"me-1\"><i class=\"inicio\"></i></span>Borrar<span class=\"ms-1\"><i class=\"fin\"></i></span></button>");
    }

    [Fact]
    public void Render_IconOnly_AddsNoSpacing()
    {
        var cut = Render<Button>(p => p.AddUnmatched("aria-label", "Añadir")
            .Add(c => c.IconStart, (RenderFragment)(b => b.AddMarkupContent(0, "<i class=\"inicio\"></i>"))));

        var envoltorio = cut.Find("button > span");
        Assert.False(envoltorio.HasAttribute("class"));
        cut.Find("button").ShouldHaveAria("label", "Añadir");
    }

    [Fact]
    public void Render_WithHref_RendersLinkWithRoleButton()
    {
        var cut = Render<Button>(p => p.Add(c => c.Href, "/pedidos").Add(c => c.Type, ButtonType.Submit).AddChildContent("Pedidos"));

        var enlace = cut.Find("a").ShouldHaveRole("button").ShouldNotHaveAria("disabled");
        Assert.Equal("/pedidos", enlace.GetAttribute("href"));
        Assert.False(enlace.HasAttribute("type"));
        Assert.False(enlace.HasAttribute("tabindex"));
        enlace.ShouldHaveClasses("btn", "btn-primary").ShouldNotHaveClasses("disabled");
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void Render_DisabledLink_RemovesHrefAndMarksAriaDisabledAndTabindex()
    {
        var clics = 0;
        var cut = Render<Button>(p => p.Add(c => c.Href, "/pedidos").Add(c => c.Disabled, true)
            .Add(c => c.OnClick, (MouseEventArgs _) => clics++));

        var enlace = cut.Find("a").ShouldHaveAria("disabled", "true").ShouldHaveClasses("disabled");
        Assert.False(enlace.HasAttribute("href"));
        Assert.Equal("-1", enlace.GetAttribute("tabindex"));
        enlace.Click();
        Assert.Equal(0, clics);
    }

    [Fact]
    public void Render_LinkWithConsumerTabindex_KeepsItWhenNotDisabled()
    {
        var cut = Render<Button>(p => p.Add(c => c.Href, "#").AddUnmatched("tabindex", "2"));

        Assert.Equal("2", cut.Find("a").GetAttribute("tabindex"));
    }

    [Fact]
    public void Render_ParameterChange_UpdatesClasses()
    {
        var cut = Render<Button>(p => p.Add(c => c.Color, Color.Primary));

        cut.Render(p => p.Add(c => c.Color, Color.Danger).Add(c => c.Loading, true));

        cut.Find("button").ShouldHaveClasses("btn-danger").ShouldNotHaveClasses("btn-primary").ShouldHaveAria("busy", "true");
    }
}
