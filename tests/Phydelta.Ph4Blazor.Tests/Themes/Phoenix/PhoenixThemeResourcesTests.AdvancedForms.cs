using Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// FileDropZone, Rating and RangeSlider (#23): their p4b-* classes are in the compiled sheet
// (shared layer ph4blazor-compat.css) and the Phoenix theme utilities the provider uses, in the compiled sheet
// phoenix.css. Kept apart from the main file.
public partial class PhoenixThemeResourcesTests
{
    private static IEnumerable<string> ClasesAvanzadas() =>
        BootstrapThemeResourcesTests.ClasesDeFormulariosAvanzados(new PhoenixStyleProvider());

    [Fact]
    public void CompiledSheet_AdvancedFormClasses_AreAll()
    {
        // The CSS is generated at build time (not versioned); without Node (PhoenixSkipScss) it may not exist.
        var definidas = DefinidasEnLaHojaCompilada();

        var faltan = ClasesAvanzadas().Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
        Assert.Equal(54, ClasesAvanzadas().Count(c => c.StartsWith("p4b-", StringComparison.Ordinal)));
    }
}
