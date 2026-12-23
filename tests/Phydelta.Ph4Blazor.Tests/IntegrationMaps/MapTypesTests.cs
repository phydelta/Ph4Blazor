using Phydelta.Ph4Blazor.Integrations.Maps;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.IntegrationMaps;

// Types of Phydelta.Ph4Blazor.Integrations.Maps (#37) and the LeafletMap* classes of the two providers.
public class MapTypesTests
{
    [Fact]
    public void LatLngBounds_FromPoints_MinimalRectangle()
    {
        var limites = LatLngBounds.FromPoints([new LatLng(53.9, -1.08), new LatLng(40.4, -3.7), new LatLng(48.8, 2.35)]);

        Assert.Equal(new LatLngBounds(new LatLng(40.4, -3.7), new LatLng(53.9, 2.35)), limites);
        Assert.Equal(40.4, limites.South);
        Assert.Equal(2.35, limites.East);
        Assert.True(limites.Contains(new LatLng(45, 0)));
        Assert.False(limites.Contains(new LatLng(60, 0)));
    }

    [Fact]
    public void LatLngBounds_FromPoints_WithoutPoints_Throws()
    {
        Assert.Throws<ArgumentException>(() => LatLngBounds.FromPoints([]));
    }

    [Fact]
    public void LatLng_ToString_Invariant()
    {
        using var _ = new CulturaDePrueba("es-ES");

        Assert.Equal("40.4168, -3.7038", new LatLng(40.4168, -3.7038).ToString());
    }

    [Fact]
    public void MapTileLayer_OpenStreetMap_WithRequiredAttribution()
    {
        var osm = MapTileLayer.OpenStreetMap;

        Assert.Equal("https://tile.openstreetmap.org/{z}/{x}/{y}.png", osm.UrlTemplate);
        Assert.Contains("https://www.openstreetmap.org/copyright", osm.Attribution, StringComparison.Ordinal);
        Assert.Equal(19, osm.MaxZoom);
    }

    [Fact]
    public void Providers_LeafletMap()
    {
        Assert.Equal("p4b-leaflet-map", new Bootstrap5StyleProvider().LeafletMap());
        Assert.Equal("p4b-leaflet-map bg-body-emphasis", new PhoenixStyleProvider().LeafletMap());
        Assert.Equal("p4b-leaflet-map-static d-flex align-items-center justify-content-center text-center p-3 text-body-secondary",
            new Bootstrap5StyleProvider().LeafletMapStatic());
        Assert.EndsWith("text-body-tertiary", new PhoenixStyleProvider().LeafletMapStatic(), StringComparison.Ordinal);
    }

    [Fact]
    public void Package_LeafletAndPluginsCopiedWithLicenses()
    {
        var vendor = Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Integrations.Maps", "wwwroot", "vendor");
        string[] ficheros =
        [
            "leaflet/leaflet.js", "leaflet/leaflet.css", "leaflet/LICENSE.txt", "leaflet/images/marker-icon.png",
            "leaflet/images/marker-icon-2x.png", "leaflet/images/marker-shadow.png", "leaflet/images/layers.png",
            "leaflet.markercluster/leaflet.markercluster.js", "leaflet.markercluster/MarkerCluster.css",
            "leaflet.markercluster/MarkerCluster.Default.css", "leaflet.markercluster/LICENSE.txt",
            "leaflet.tilelayer.colorfilter/leaflet-tilelayer-colorfilter.js", "leaflet.tilelayer.colorfilter/LICENSE.txt",
        ];

        Assert.All(ficheros, f => Assert.True(File.Exists(Path.Combine(vendor, f)), f));
        Assert.Contains("window.L=", File.ReadAllText(Path.Combine(vendor, "leaflet", "leaflet.js")), StringComparison.Ordinal);
        Assert.Contains("updateColorFilter", File.ReadAllText(Path.Combine(vendor, "leaflet.tilelayer.colorfilter", "leaflet-tilelayer-colorfilter.js")),
            StringComparison.Ordinal);
        Assert.DoesNotContain("sourceMappingURL", File.ReadAllText(Path.Combine(vendor, "leaflet.markercluster", "leaflet.markercluster.js")),
            StringComparison.Ordinal);
    }

    [Fact]
    public void Module_WithoutEvalOrCdn()
    {
        var modulo = File.ReadAllText(Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Integrations.Maps", "LeafletMap.razor.js"));

        Assert.DoesNotContain("eval(", modulo, StringComparison.Ordinal);
        Assert.DoesNotContain("new Function", modulo, StringComparison.Ordinal);
        Assert.DoesNotContain("innerHTML", modulo, StringComparison.Ordinal);
        Assert.DoesNotContain("setAttribute('style'", modulo, StringComparison.Ordinal);
        Assert.DoesNotContain("https://", modulo, StringComparison.Ordinal);
    }

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
