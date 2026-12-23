using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the Collapse, Accordion and Nav/Tabs classes (M2, issue #14). Kept apart from the main file so as not
// to mix them with those of the other components.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_NavigationClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeNavegacion(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_AccordionDegradation_GivesSummaryOpenButtonLook()
    {
        // AccordionItem in Static SSR (<details>/<summary>): the rules live in the theme, not in the core (ADR-001).
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");
        var resumen = new Bootstrap5StyleProvider().AccordionSummary().Split(' ').Single(c => c.StartsWith("p4b-", StringComparison.Ordinal));

        Assert.Contains($".{resumen}::-webkit-details-marker", css, StringComparison.Ordinal);
        Assert.Contains($"[open] > .{resumen} > .accordion-button.collapsed {{", css, StringComparison.Ordinal);
        Assert.Contains("var(--bs-accordion-active-bg)", css, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDeNavegacion(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.Collapse(), p.Collapse(horizontal: true), p.Collapsing(), p.Collapsing(horizontal: true),
            p.AccordionItem(), p.AccordionHeader(), p.AccordionSummary(), p.AccordionButton(collapsed: true), p.AccordionCollapse(), p.AccordionBody(),
            p.NavItem(), p.NavLink(active: true, disabled: true), p.TabContent(), p.TabPane(), p.TabsVertical(), p.TabsVerticalNav(),
            // State classes that the components add.
            "show", "fade", "active",
        };

        foreach (var icono in Enum.GetValues<AccordionIcon>())
        {
            cadenas.Add(p.Accordion(flush: true, icono));
        }

        foreach (var variante in Enum.GetValues<NavVariant>())
        {
            cadenas.AddRange(Enum.GetValues<NavFill>().Select(f => p.Nav(variante, vertical: true, f)));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
