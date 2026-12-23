using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// Wizard (#24): the structure classes emitted by PhoenixStyleProvider are in the compiled sheet phoenix.css (shared layer
// ph4blazor-compat.css) and the theme needs no own rules in ph4blazor.css. Kept apart from the main file.
public partial class PhoenixThemeResourcesTests
{
    [Fact]
    public void CompiledSheet_Wizard_DefinesProviderClasses()
    {
        var definidas = DefinidasEnLaHojaCompilada();
        var p = new PhoenixStyleProvider();
        var clases = new[] { p.WizardStepCircleParent(), p.WizardStepCircle(), p.WizardStepIcon(), p.WizardStepCheck() }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Concat(["nav-item-title", "done", "complete", "nav-wizard-success", "nav-wizard-vertical-md"])
            .Distinct()
            .ToArray();

        Assert.NotEmpty(clases);
        Assert.All(clases, c => Assert.Contains(c, definidas));
        Assert.DoesNotContain("p4b-", string.Join(' ', p.Wizard(), p.WizardNav(true, Breakpoint.Medium, true), p.WizardPager()), StringComparison.Ordinal);
    }
}
