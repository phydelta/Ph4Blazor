using Phydelta.Ph4Blazor.Styling;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class AlertTests : Ph4BlazorTestContext
{
    private static readonly RenderFragment IconoDePrueba = b => b.AddMarkupContent(0, "<svg class=\"icono\"></svg>");

    [Fact]
    public void Render_Default_RendersSoftPrimaryAlertWithRoleAlert()
    {
        var cut = Render<Alert>(p => p.AddChildContent("Mensaje"));

        cut.MarkupMatches("<div class=\"alert alert-primary\" role=\"alert\">Mensaje</div>");
    }

    [Theory]
    [InlineData(AlertVariant.Subtle, "alert-custom-subtle-warning")]
    [InlineData(AlertVariant.Solid, "alert-custom-solid-warning")]
    [InlineData(AlertVariant.Outline, "alert-custom-outline-warning")]
    [InlineData(AlertVariant.Neutral, "alert-custom-neutral-warning")]
    public void Render_DerivedProvider_UsesItsVariantClasses(AlertVariant variante, string clase)
    {
        Services.AddPh4Blazor().UseStyleProvider<ProveedorDeAlertas>();

        var cut = Render<Alert>(p => p.Add(c => c.Variant, variante).Add(c => c.Color, Color.Warning));

        Assert.Equal($"alert {clase}", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithTitle_RendersAlertHeadingBeforeContent()
    {
        var cut = Render<Alert>(p => p.Add(c => c.HeadingContent, "¡Bien hecho!").AddChildContent("<p>Texto</p>"));

        var titulo = cut.Find("div > h4");
        Assert.Equal("alert-heading", titulo.GetAttribute("class"));
        Assert.Equal("¡Bien hecho!", titulo.TextContent);
        Assert.Equal("h4", cut.Find("div").FirstElementChild!.LocalName);
    }

    [Fact]
    public void Render_TitleLevel_UsesIndicatedElement()
    {
        var cut = Render<Alert>(p => p.Add(c => c.HeadingContent, "Título").Add(c => c.HeadingLevel, 2));

        Assert.Equal("Título", cut.Find("h2.alert-heading").TextContent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Render_TitleLevelOutOfRange_Throws(int nivel)
    {
        Assert.Throws<InvalidOperationException>(() => Render<Alert>(p => p.Add(c => c.HeadingLevel, nivel)));
    }

    [Fact]
    public void Render_Dismissible_AddsAlertDismissibleFadeShowAndCloseButton()
    {
        var cut = Render<Alert>(p => p.Add(c => c.Dismissible, true).AddChildContent("Aviso"));

        cut.Find("div").ShouldHaveClasses("alert", "alert-primary", "alert-dismissible", "fade", "show");
        cut.Find("div > button.btn-close").ShouldHaveAria("label", "Cerrar");
    }

    [Fact]
    public void Click_CloseButton_RemovesAlertAndNotifiesOnDismiss()
    {
        var cerradas = 0;
        var cut = Render<Alert>(p => p.Add(c => c.Dismissible, true).Add(c => c.CloseLabel, "Cerrar aviso")
            .Add(c => c.OnHidden, () => cerradas++));

        cut.Find("button[aria-label='Cerrar aviso']").Click();

        Assert.Empty(cut.FindAll("[role=alert]"));
        Assert.Equal(1, cerradas);
    }

    [Fact]
    public void Render_NoLongerDismissibleAfterClose_ShowsAgain()
    {
        var cut = Render<Alert>(p => p.Add(c => c.Dismissible, true));
        cut.Find("button").Click();

        cut.Render(p => p.Add(c => c.Dismissible, false));

        Assert.Single(cut.FindAll("[role=alert]"));
    }

    [Fact]
    public void Render_WithIcon_PlacesIconContentAndCloseInRowWithoutAlertDismissible()
    {
        var cut = Render<Alert>(p => p.Add(c => c.Variant, AlertVariant.Outline).Add(c => c.Color, Color.Success)
            .Add(c => c.IconStart, IconoDePrueba).Add(c => c.Dismissible, true).AddChildContent("Hecho"));

        var alerta = cut.Find("[role=alert]")
            .ShouldHaveClasses("alert", "alert-outline-success", "d-flex", "align-items-center", "fade", "show")
            .ShouldNotHaveClasses("alert-dismissible");
        var hijos = alerta.Children;
        Assert.Equal(3, hijos.Length);
        hijos[0].ShouldHaveClasses("fs-3", "me-3");
        Assert.NotNull(hijos[0].QuerySelector("svg.icono"));
        hijos[1].ShouldHaveClasses("flex-grow-1");
        Assert.Equal("Hecho", hijos[1].TextContent);
        hijos[2].ShouldHaveClasses("btn-close");
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_MergesWithoutDuplicates()
    {
        var cut = Render<Alert>(p => p.Add(c => c.Class, "mb-0 alert").Add(c => c.Style, "max-width: 30rem")
            .Add(c => c.Id, "aviso").AddUnmatched("data-prueba", "1").AddUnmatched("role", "status"));

        var alerta = cut.Find("div").ShouldHaveClasses("alert", "alert-primary", "mb-0").ShouldHaveNoDuplicateClasses()
            .ShouldHaveRole("alert");
        Assert.Equal("aviso", alerta.Id);
        Assert.Equal("max-width: 30rem", alerta.GetAttribute("style"));
        Assert.Equal("1", alerta.GetAttribute("data-prueba"));
    }

    private sealed class ProveedorDeAlertas : Bootstrap5StyleProvider
    {
        protected override string AlertVariantClass(AlertVariant variant, Color color) =>
            $"alert-custom-{variant.ToString().ToLowerInvariant()}-{color.ToCssName()}";
    }
}
