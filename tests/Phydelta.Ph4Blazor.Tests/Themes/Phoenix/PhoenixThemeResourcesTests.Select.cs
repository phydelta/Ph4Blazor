using Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// Classes of Select and MultiSelect (#21): the p4b-select-* ones come from the shared layer ph4blazor-compat.css, which goes into
// the compiled sheet phoenix.css; the Bootstrap ones (form-select) are already in it.
public partial class PhoenixThemeResourcesTests
{
    [Fact]
    public void CompiledSheet_OwnSelectClasses_AreDefined()
    {
        var definidas = DefinidasEnLaHojaCompilada();
        var propias = BootstrapThemeResourcesTests.ClasesDeSelect(new PhoenixStyleProvider())
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .ToArray();

        Assert.Equal(18, propias.Length);
        Assert.All(propias, c => Assert.Contains(c, definidas));
    }
}
