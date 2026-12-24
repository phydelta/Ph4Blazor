using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the charts (#34): IStyleProvider.Chart/ChartCanvas in the Bootstrap provider.
public class Bootstrap5StyleProviderChartsTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();

    [Fact]
    public void Chart_Container_And_Fallback_Of_Static_SSR()
    {
        Assert.Equal("p4b-chart", _bootstrap.Chart());
        Assert.Equal("p4b-chart p4b-chart-fallback", _bootstrap.Chart(staticFallback: true));
    }

    [Fact]
    public void ChartCanvas_Drawing_And_Gap_Of_Static_SSR()
    {
        Assert.Equal("p4b-chart-canvas", _bootstrap.ChartCanvas());
        Assert.Equal("p4b-chart-canvas bg-body-tertiary rounded", _bootstrap.ChartCanvas(placeholder: true));
    }
}
