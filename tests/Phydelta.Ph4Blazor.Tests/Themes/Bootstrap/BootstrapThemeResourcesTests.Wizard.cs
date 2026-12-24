using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the Wizard classes (#24). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_WizardClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDelWizard(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_Wizard_IndicatorWithStatesLinesAndVertical()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("Wizard (#24)", compat, StringComparison.Ordinal);
        Assert.Contains(".theme-wizard .nav-wizard .nav-link.done .nav-item-circle {", compat, StringComparison.Ordinal);
        Assert.Contains(".theme-wizard .nav-wizard .nav-item:not(:last-child) .nav-link.complete::before", compat, StringComparison.Ordinal);
        Assert.Contains(".theme-wizard .nav-wizard-success { --p4b-wizard-complete-color: var(--bs-success); --p4b-wizard-complete-contrast: var(--p4b-theme-success-contrast, #fff); }", compat, StringComparison.Ordinal);
        Assert.Contains(".theme-wizard .nav-wizard-vertical-xs { flex-direction: column; }", compat, StringComparison.Ordinal);
        Assert.Contains("@media (min-width: 768px) {\n  .theme-wizard .nav-wizard-vertical-md { flex-direction: column; }", compat.ReplaceLineEndings("\n"), StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDelWizard(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.Wizard(), p.WizardHeader(), p.WizardBody(), p.WizardFooter(), p.WizardVerticalLayout(), p.WizardVerticalNavScroll(),
            p.WizardNavItem(), p.WizardStepCircleParent(), p.WizardStepCircle(), p.WizardStepIcon(), p.WizardStepCheck(),
            p.WizardStepOptional(), p.WizardPager(), p.WizardPagerEnd(), p.WizardPreviousButton(), p.WizardSkipButton(),
            p.WizardNextButton(), p.WizardButtonIcon(end: false), p.WizardButtonIcon(end: true), p.TabContent(), p.TabPane(),
        };

        foreach (var punto in Enum.GetValues<Breakpoint>())
        {
            foreach (var vertical in new[] { false, true })
            {
                cadenas.Add(p.WizardNav(vertical, punto, success: true));
                cadenas.Add(p.WizardNavLink(vertical, punto, done: true, complete: true));
                cadenas.Add(p.WizardNavLinkContent(vertical, punto));
                cadenas.Add(p.WizardStepTitle(vertical, punto));
            }

            cadenas.Add(p.WizardVerticalNavColumn(punto));
            cadenas.Add(p.WizardVerticalContentColumn(punto));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
