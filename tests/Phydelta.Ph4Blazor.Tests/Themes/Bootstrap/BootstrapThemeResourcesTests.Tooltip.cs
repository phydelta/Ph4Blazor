using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the Tooltip and Popover classes (M2, issue #16). Kept apart from the main file so as not to mix them with the
// other components.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_TooltipAndPopoverClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeTooltip(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Theory]
    [InlineData("tooltip")]
    [InlineData("popover")]
    public void BootstrapCss_SideAttribute_IsTheOneWrittenByPositioning(string componente)
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet));

        var atributo = new Bootstrap5StyleProvider().TooltipPlacementAttribute();

        foreach (var lado in new[] { "top", "right", "bottom", "left" })
        {
            Assert.Contains($".bs-{componente}-auto[{atributo}^={lado}]", css, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void CompatCss_TooltipLight_ChangesTooltipBackground()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Matches(@"\.tooltip-light\s*\{[^}]*--bs-tooltip-bg:", css);
    }

    private static IEnumerable<string> ClasesDeTooltip(IStyleProvider p) =>
        new[]
        {
            p.TooltipTrigger(), p.Tooltip(light: true), p.TooltipArrow(), p.TooltipInner(),
            p.Popover(), p.PopoverArrow(), p.PopoverHeader(), p.PopoverBody(),
        }
        .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .Distinct();
}
