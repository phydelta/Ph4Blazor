using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// Classes of ZoomPanViewer (#108) in ph4blazor.css. Kept apart from the main file.
public partial class PhoenixThemeResourcesTests
{
    [Fact]
    public void ComponentSheet_ZoomPanViewerClasses_AreDefined()
    {
        var p = new PhoenixStyleProvider();
        var propias = new[]
            {
                p.ZoomPanViewer(interactive: false, fullscreen: true), p.ZoomPanViewerToolbar(), p.ZoomPanViewerButton(),
                p.ZoomPanViewerLevel(), p.ZoomPanViewerViewport(), p.ZoomPanViewerContent(),
            }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct()
            .ToArray();
        var definidas = SelectorDeClase().Matches(Css()).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(8, propias.Length);
        Assert.All(propias, c => Assert.Contains(c, definidas));
    }

    [Fact]
    public void ComponentSheet_ZoomPanViewer_UsesPhoenixVariablesAndRespectsReducedMotion()
    {
        var css = Css();

        Assert.Contains("border: var(--phoenix-border-width) solid var(--phoenix-border-color)", css, StringComparison.Ordinal);
        Assert.Contains("block-size: var(--p4b-zoom-pan-height, 24rem)", css, StringComparison.Ordinal);
        var movimiento = css[css.LastIndexOf("@media (prefers-reduced-motion: reduce)", StringComparison.Ordinal)..];
        Assert.Contains(".p4b-zoom-pan-content[data-p4b-animate]", movimiento, StringComparison.Ordinal);
    }
}
