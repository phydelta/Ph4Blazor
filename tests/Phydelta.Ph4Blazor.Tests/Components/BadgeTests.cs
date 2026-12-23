using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class BadgeTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersSolidPrimarySpan()
    {
        var cut = Render<Badge>(p => p.AddChildContent("Nuevo"));

        cut.MarkupMatches("<span class=\"badge text-bg-primary\">Nuevo</span>");
    }

    [Theory]
    [InlineData(BadgeVariant.Soft, Color.Success, false, "badge p4b-badge-soft p4b-badge-soft-success")]
    [InlineData(BadgeVariant.Subtle, Color.Info, true, "badge bg-info-subtle text-info-emphasis rounded-pill")]
    [InlineData(BadgeVariant.Solid, Color.Danger, true, "badge text-bg-danger rounded-pill")]
    public void Render_VariantColorAndPill_UsesProviderClasses(BadgeVariant variante, Color color, bool pill, string esperado)
    {
        var cut = Render<Badge>(p => p.Add(c => c.Variant, variante).Add(c => c.Color, color).Add(c => c.Pill, pill));

        Assert.Equal(esperado, cut.Find("span").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithIcon_WrapsTextInBadgeLabelAndPlacesIconBehind()
    {
        var cut = Render<Badge>(p => p.Add(c => c.Variant, BadgeVariant.Soft).AddChildContent("Pendiente")
            .Add(c => c.IconEnd, (RenderFragment)(b => b.AddMarkupContent(0, "<svg class=\"icono\"></svg>"))));

        cut.MarkupMatches(
            "<span class=\"badge p4b-badge-soft p4b-badge-soft-primary\"><span class=\"badge-label\">Pendiente</span><span class=\"ms-1\"><svg class=\"icono\"></svg></span></span>");
    }

    [Fact]
    public void Render_WithHref_RendersLink()
    {
        var cut = Render<Badge>(p => p.Add(c => c.Href, "/etiquetas/nuevo").AddChildContent("Nuevo"));

        var enlace = cut.Find("a").ShouldHaveClasses("badge");
        Assert.Equal("/etiquetas/nuevo", enlace.GetAttribute("href"));
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_Merges()
    {
        var cut = Render<Badge>(p => p.Add(c => c.Class, "ms-2 badge").Add(c => c.Style, "font-size: .8rem")
            .Add(c => c.Id, "contador").AddUnmatched("aria-label", "4 notificaciones"));

        var insignia = cut.Find("span").ShouldHaveClasses("badge", "text-bg-primary", "ms-2").ShouldHaveNoDuplicateClasses()
            .ShouldHaveAria("label", "4 notificaciones");
        Assert.Equal("contador", insignia.Id);
        Assert.Equal("font-size: .8rem", insignia.GetAttribute("style"));
    }
}
