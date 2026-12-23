using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the ZoomPanViewer classes (#108). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_ZoomPanViewerClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        var p = new Bootstrap5StyleProvider();

        var faltan = new[]
            {
                p.ZoomPanViewer(interactive: false, fullscreen: true), p.ZoomPanViewerToolbar(), p.ZoomPanViewerButton(),
                p.ZoomPanViewerLevel(), p.ZoomPanViewerViewport(), p.ZoomPanViewerContent(),
            }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Distinct()
            .Where(c => !definidas.Contains(c))
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_ZoomPanViewer_HeightByDragVariableAndReducedMotion()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        foreach (var fragmento in new[]
        {
            "block-size: var(--p4b-zoom-pan-height, 24rem)", ".p4b-zoom-pan-viewport[data-p4b-dragging]",
            ".p4b-zoom-pan-content[data-p4b-animate]", ".p4b-zoom-pan-static > .p4b-zoom-pan-viewport",
            "touch-action: none",
        })
        {
            Assert.Contains(fragmento, compat, StringComparison.Ordinal);
        }

        var movimiento = compat[compat.LastIndexOf("@media (prefers-reduced-motion: reduce)", StringComparison.Ordinal)..];
        Assert.Contains(".p4b-zoom-pan-content[data-p4b-animate]", movimiento, StringComparison.Ordinal);
    }
}
