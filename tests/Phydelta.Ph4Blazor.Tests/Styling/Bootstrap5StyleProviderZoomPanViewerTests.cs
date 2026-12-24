using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of ZoomPanViewer (#108): IStyleProvider.ZoomPanViewer* in the Bootstrap provider.
public class Bootstrap5StyleProviderZoomPanViewerTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();

    [Fact]
    public void ZoomPanViewer_Container_WithStaticAndFullscreen()
    {
        Assert.Equal("p4b-zoom-pan", _bootstrap.ZoomPanViewer());
        Assert.Equal("p4b-zoom-pan p4b-zoom-pan-static", _bootstrap.ZoomPanViewer(interactive: false));
        Assert.Equal("p4b-zoom-pan p4b-zoom-pan-fullscreen", _bootstrap.ZoomPanViewer(fullscreen: true));
    }

    [Fact]
    public void ZoomPanViewer_Parts_OwnClasses()
    {
        Assert.Equal("p4b-zoom-pan-toolbar", _bootstrap.ZoomPanViewerToolbar());
        Assert.Equal("p4b-zoom-pan-viewport", _bootstrap.ZoomPanViewerViewport());
        Assert.Equal("p4b-zoom-pan-content", _bootstrap.ZoomPanViewerContent());
        Assert.Equal("p4b-zoom-pan-level small text-body-secondary", _bootstrap.ZoomPanViewerLevel());
    }

    [Fact]
    public void ZoomPanViewerButton_NeutralSecondarySmall()
    {
        Assert.Equal("btn btn-outline-secondary btn-sm p4b-zoom-pan-button", _bootstrap.ZoomPanViewerButton());
    }
}
