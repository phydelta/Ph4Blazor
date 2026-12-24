using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Integrations.Maps;

namespace Phydelta.Ph4Blazor.Tests.IntegrationMaps;

// LeafletMap (#37): Leaflet map with markers, Blazor popups, clusters, colour filter by theme and events.
public class LeafletMapTests : Ph4BlazorTestContext
{
    private static readonly MapMarker[] Marcadores =
    [
        new("york", new LatLng(53.96, -1.08)) { Title = "Alba Moreno", Popup = "Calle de la Prueba 1" },
        new("leeds", new LatLng(53.8008, -1.5491)) { Title = "Bruno Salas", Popup = "Calle de la Prueba 2" },
    ];

    private LeafletJs ConfigurarJs(ColorScheme esquema = ColorScheme.Light, bool sistemaOscuro = false) =>
        LeafletJs.Configurar(JSInterop, esquema, sistemaOscuro);

    // ---------------------------------------------------------------------------------------------------
    // Render
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_ByDefault_AccessibleRegionWithLeafletContainerAndHiddenStore()
    {
        ConfigurarJs();

        var cut = Render<LeafletMap>();

        var region = cut.Find("[role=region]");
        region.ShouldHaveClasses("p4b-leaflet-map").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Mapa");
        Assert.Single(region.Children);
        Assert.All(["class", "style", "id", "role", "aria-label"], a => Assert.False(region.Children[0].HasAttribute(a), a));
        Assert.True(cut.FindAll("div[hidden]").Single().HasAttribute("hidden"));
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void Render_ClassStyleIdAndAttributes_GoToOuterContainer()
    {
        ConfigurarJs();

        var cut = Render<LeafletMap>(p => p
            .Add(x => x.Id, "mapa")
            .Add(x => x.Class, "h-100 rounded-3")
            .Add(x => x.Style, "min-height: 220px")
            .AddUnmatched("data-prueba", "1"));

        var region = cut.Find("[role=region]");
        Assert.Equal("mapa", region.Id);
        region.ShouldHaveClasses("p4b-leaflet-map", "h-100", "rounded-3").ShouldHaveNoDuplicateClasses();
        Assert.Equal("min-height: 220px", region.GetAttribute("style"));
        Assert.Equal("1", region.GetAttribute("data-prueba"));
        Assert.False(region.Children[0].HasAttribute("class"));
    }

    [Fact]
    public void Render_AriaLabel_ParameterOrAttribute()
    {
        ConfigurarJs();

        Assert.Equal("Tiendas", Render<LeafletMap>(p => p.Add(x => x.AriaLabel, "Tiendas")).Find("[role=region]").GetAttribute("aria-label"));
        Assert.Equal("Clientes", Render<LeafletMap>(p => p.AddUnmatched("aria-label", "Clientes")).Find("[role=region]").GetAttribute("aria-label"));
    }

    [Fact]
    public void Render_DerivedProvider_UsesItsMapClasses()
    {
        Services.AddSingleton<Phydelta.Ph4Blazor.Styling.IStyleProvider, ProveedorDeMapa>();
        ConfigurarJs();

        var cut = Render<LeafletMap>();

        cut.Find("[role=region]").ShouldHaveClasses("p4b-leaflet-map", "bg-custom-map");
    }

    private sealed class ProveedorDeMapa : Phydelta.Ph4Blazor.Styling.Bootstrap5StyleProvider
    {
        public override string LeafletMap() => base.LeafletMap() + " bg-custom-map";
    }

    [Fact]
    public void Render_PopupTemplate_OneSlotPerMarkerWithSingleChild()
    {
        ConfigurarJs();

        var cut = Render<LeafletMap>(p => p
            .Add(x => x.Markers, Marcadores)
            .Add(x => x.PopupTemplate, m => $"<h6 class=\"mb-1\">{m.Title}</h6><p>{m.Popup}</p>"));

        var huecos = cut.FindAll("div[hidden] > [data-p4b-popup]");
        Assert.Equal(["york", "leeds"], huecos.Select(h => h.GetAttribute("data-p4b-popup")));
        Assert.All(huecos, h => Assert.Single(h.Children));
        Assert.Equal("Alba Moreno", huecos[0].QuerySelector("h6")!.TextContent);
    }

    [Fact]
    public void Render_WithoutTemplate_EmptyStore()
    {
        ConfigurarJs();

        var cut = Render<LeafletMap>(p => p.Add(x => x.Markers, Marcadores));

        Assert.Empty(cut.Find("div[hidden]").Children);
    }

    [Fact]
    public void Render_RepeatedIds_Throws()
    {
        ConfigurarJs();
        MapMarker[] repetidos = [new("a", new LatLng(0, 0)), new("a", new LatLng(1, 1))];

        var error = Assert.Throws<InvalidOperationException>(() => Render<LeafletMap>(p => p.Add(x => x.Markers, repetidos)));
        Assert.Contains("'a'", error.Message, StringComparison.Ordinal);
    }

    // ---------------------------------------------------------------------------------------------------
    // Render modes
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_OnlyFallbackContentWithoutJsOrStore()
    {
        UsarStaticSsr();

        var cut = Render<LeafletMap>(p => p
            .Add(x => x.Class, "h-100")
            .Add(x => x.Markers, Marcadores)
            .Add(x => x.PopupTemplate, m => $"<b>{m.Title}</b>")
            .Add(x => x.StaticContent, "<address>Calle de la Prueba 1</address>"));

        var region = cut.Find("[role=region]");
        region.ShouldHaveClasses("p4b-leaflet-map", "p4b-leaflet-map-static", "d-flex", "h-100").ShouldHaveNoDuplicateClasses()
            .ShouldHaveAria("label", "Mapa");
        Assert.Equal("Calle de la Prueba 1", region.QuerySelector("address")!.TextContent);
        Assert.Empty(cut.FindAll("div[hidden]"));
        Assert.Empty(cut.FindAll("button, a, [tabindex]"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Render<LeafletMap>(p => p
            .Add(x => x.StaticContent, "<address>x</address>")
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        var region = cut.Find("[role=region]");
        region.ShouldNotHaveClasses("p4b-leaflet-map-static");
        Assert.Empty(region.QuerySelectorAll("address"));
        Assert.Single(region.Children);
        Assert.Empty(JSInterop.Invocations);
    }

    // ---------------------------------------------------------------------------------------------------
    // JS: creation and options
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Create_ByDefault_OpenStreetMapWithAttributionAndLocalizedTexts()
    {
        var js = ConfigurarJs();

        var cut = Render<LeafletMap>(p => p.Add(x => x.Center, new LatLng(25.659195, 30.182691)).Add(x => x.Zoom, 3));

        var o = js.OpcionesDeCreate;
        Assert.Equal(25.659195, o["latitude"]);
        Assert.Equal(30.182691, o["longitude"]);
        Assert.Equal(3d, o["zoom"]);
        Assert.Equal(true, o["zoomControl"]);
        Assert.Equal(true, o["keyboard"]);
        Assert.Equal("Acercar", o["zoomInTitle"]);
        Assert.Equal("Alejar", o["zoomOutTitle"]);
        Assert.Equal("Cerrar", o["closeLabel"]);
        Assert.Empty((string[])o["colorFilter"]!);
        var capa = Assert.Single((Dictionary<string, object?>[])o["tileLayers"]!);
        Assert.Equal("https://tile.openstreetmap.org/{z}/{x}/{y}.png", capa["url"]);
        Assert.Contains("OpenStreetMap", (string)capa["attribution"]!, StringComparison.Ordinal);
        Assert.Equal(19, capa["maxZoom"]);
        Assert.True(cut.Instance.IsReady);
    }

    [Fact]
    public void Create_Options_ZoomKeysLayersAndClusters()
    {
        var js = ConfigurarJs();
        var carto = new MapTileLayer("https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}{r}.png", "&copy; CARTO") { Name = "CARTO" };

        Render<LeafletMap>(p => p
            .Add(x => x.MinZoom, 1.4)
            .Add(x => x.MaxZoom, 18)
            .Add(x => x.ZoomSnap, 0.1)
            .Add(x => x.ZoomControl, false)
            .Add(x => x.ScrollWheelZoom, false)
            .Add(x => x.Keyboard, false)
            .Add(x => x.TileLayers, [MapTileLayer.OpenStreetMap, carto])
            .Add(x => x.Cluster, true)
            .Add(x => x.ClusterOptions, new MapClusterOptions { SpiderfyOnMaxZoom = false, MaxClusterRadius = 40 })
            .Add(x => x.MarkerIcon, new MapMarkerIcon("data:image/png;base64,AAA", 25, 41))
            .Add(x => x.PopupMinWidth, 180)
            .Add(x => x.Markers, Marcadores));

        var o = js.OpcionesDeCreate;
        Assert.Equal(1.4, o["minZoom"]);
        Assert.Equal(18d, o["maxZoom"]);
        Assert.Equal(0.1, o["zoomSnap"]);
        Assert.Equal(false, o["zoomControl"]);
        Assert.Equal(false, o["scrollWheelZoom"]);
        Assert.Equal(false, o["keyboard"]);
        Assert.Equal(["OpenStreetMap", "CARTO"], ((Dictionary<string, object?>[])o["tileLayers"]!).Select(c => c["name"]));
        var opciones = (Dictionary<string, object?>)o["markerOptions"]!;
        Assert.Equal(true, opciones["cluster"]);
        Assert.Equal(180, opciones["popupMinWidth"]);
        var cluster = (Dictionary<string, object?>)opciones["clusterOptions"]!;
        Assert.Equal(false, cluster["spiderfyOnMaxZoom"]);
        Assert.Equal(40, cluster["maxClusterRadius"]);
        Assert.Equal(41, ((Dictionary<string, object?>)opciones["icon"]!)["height"]);
    }

    [Fact]
    public void Create_Markers_DataWithoutDataAndWithPopupText()
    {
        var js = ConfigurarJs();

        Render<LeafletMap>(p => p.Add(x => x.Markers, Marcadores));

        var datos = (Dictionary<string, object?>[])js.OpcionesDeCreate["markers"]!;
        Assert.Equal(2, datos.Length);
        Assert.Equal("york", datos[0]["id"]);
        Assert.Equal(53.96, datos[0]["latitude"]);
        Assert.Equal("Alba Moreno", datos[0]["title"]);
        Assert.Equal("Calle de la Prueba 1", datos[0]["popup"]);
        Assert.Equal(false, datos[0]["template"]);
        Assert.False(datos[0].ContainsKey("data"));
    }

    [Fact]
    public void Create_WithTemplate_PopupIsNotSentAsText()
    {
        var js = ConfigurarJs();

        Render<LeafletMap>(p => p.Add(x => x.Markers, Marcadores).Add(x => x.PopupTemplate, m => $"<b>{m.Title}</b>"));

        var datos = (Dictionary<string, object?>[])js.OpcionesDeCreate["markers"]!;
        Assert.All(datos, d =>
        {
            Assert.Null(d["popup"]);
            Assert.Equal(true, d["template"]);
        });
    }

    [Fact]
    public void Create_WithoutChanges_SendsNothingAgain()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>(p => p.Add(x => x.Markers, Marcadores));

        cut.Render();

        Assert.Empty(js.Llamadas(LeafletMap.SetMarkersFunction));
        Assert.Empty(js.Llamadas(LeafletMap.SetTileLayersFunction));
        Assert.Empty(js.Llamadas(LeafletMap.SetViewFunction));
        Assert.Empty(js.Llamadas(LeafletMap.SetColorFilterFunction));
    }

    // ---------------------------------------------------------------------------------------------------
    // JS: parameter changes
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Parameters_NewMarkers_SentAfterRender()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>(p => p.Add(x => x.Markers, Marcadores));

        cut.Render(p => p.Add(x => x.Markers, Marcadores.Take(1).ToArray()));

        var llamada = Assert.Single(js.Llamadas(LeafletMap.SetMarkersFunction));
        Assert.Single((Dictionary<string, object?>[])llamada.Arguments[0]!);
    }

    [Fact]
    public void Parameters_Clusters_ResendMarkers()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>(p => p.Add(x => x.Markers, Marcadores));

        cut.Render(p => p.Add(x => x.Cluster, true));

        var llamada = Assert.Single(js.Llamadas(LeafletMap.SetMarkersFunction));
        Assert.Equal(true, ((Dictionary<string, object?>)llamada.Arguments[1]!)["cluster"]);
    }

    [Fact]
    public void Parameters_CenterAndZoom_MoveMap()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>();

        cut.Render(p => p.Add(x => x.Center, new LatLng(40.4168, -3.7038)).Add(x => x.Zoom, 6));

        var llamada = Assert.Single(js.Llamadas(LeafletMap.SetViewFunction));
        Assert.Equal([40.4168, -3.7038, 6d], llamada.Arguments.Select(a => (double)a!));
    }

    [Fact]
    public void Parameters_CenterReturnedByMap_IsNotMovedBack()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>();

        cut.InvokeAsync(() => cut.Instance.OnViewChangedFromJs("moveend", 10, 20, 5, 0, 10, 20, 30));
        cut.Render(p => p.Add(x => x.Center, new LatLng(10, 20)).Add(x => x.Zoom, 5));

        Assert.Empty(js.Llamadas(LeafletMap.SetViewFunction));
    }

    [Fact]
    public void Parameters_ConstantCenter_DoesNotUndoUserMove()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>(p => p.Add(x => x.Center, new LatLng(40.2, -3.7)).Add(x => x.Zoom, 5));

        cut.InvokeAsync(() => cut.Instance.OnViewChangedFromJs("moveend", 41, -2, 5, 40, -3, 42, -1));
        cut.Render(p => p.Add(x => x.Center, new LatLng(40.2, -3.7)).Add(x => x.Zoom, 5));

        Assert.Empty(js.Llamadas(LeafletMap.SetViewFunction));
    }

    [Fact]
    public void Parameters_TileLayer_Changes()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>();

        cut.Render(p => p.Add(x => x.TileLayer, new MapTileLayer("https://tiles.example/{z}/{x}/{y}.png", "Ejemplo")));

        var llamada = Assert.Single(js.Llamadas(LeafletMap.SetTileLayersFunction));
        Assert.Equal("https://tiles.example/{z}/{x}/{y}.png", ((Dictionary<string, object?>[])llamada.Arguments[0]!)[0]["url"]);
    }

    // ---------------------------------------------------------------------------------------------------
    // Light/dark theme
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Theme_Dark_AppliesDarkFilter()
    {
        var js = ConfigurarJs(ColorScheme.Dark);

        Render<LeafletMap>();

        Assert.Equal(MapColorFilters.Dark, (string[])js.OpcionesDeCreate["colorFilter"]!);
    }

    [Fact]
    public void Theme_AutoWithDarkSystem_DarkFilter()
    {
        var js = ConfigurarJs(ColorScheme.Auto, sistemaOscuro: true);

        Render<LeafletMap>(p => p.Add(x => x.DarkColorFilter, ["invert:100%"]));

        Assert.Equal(["invert:100%"], (string[])js.OpcionesDeCreate["colorFilter"]!);
    }

    [Fact]
    public void Theme_NotFollowingTheme_AlwaysLight()
    {
        var js = ConfigurarJs(ColorScheme.Dark);

        Render<LeafletMap>(p => p.Add(x => x.FollowTheme, false).Add(x => x.LightColorFilter, MapColorFilters.Light));

        Assert.Equal(MapColorFilters.Light, (string[])js.OpcionesDeCreate["colorFilter"]!);
    }

    [Fact]
    public async Task Theme_ThemeChange_UpdatesMapFilter()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>();
        var tema = Services.GetRequiredService<ThemeState>();

        await cut.InvokeAsync(() => tema.SetColorSchemeAsync(ColorScheme.Dark));
        cut.WaitForAssertion(() => Assert.Single(js.Llamadas(LeafletMap.SetColorFilterFunction)));
        await cut.InvokeAsync(() => tema.SetColorSchemeAsync(ColorScheme.Light));

        cut.WaitForAssertion(() =>
        {
            var llamadas = js.Llamadas(LeafletMap.SetColorFilterFunction);
            Assert.Equal(2, llamadas.Count);
            Assert.Equal(MapColorFilters.Dark, (string[])llamadas[0].Arguments[0]!);
            Assert.Empty((string[])llamadas[1].Arguments[0]!);
        });
    }

    // ---------------------------------------------------------------------------------------------------
    // Events
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Events_MapClick_WithPoint()
    {
        var js = ConfigurarJs();
        MapClickEventArgs? clic = null;
        var cut = Render<LeafletMap>(p => p.Add(x => x.OnClick, (MapClickEventArgs e) => clic = e));

        await cut.InvokeAsync(() => cut.Instance.OnMapClickFromJs(40.5, -3.5));

        Assert.Equal(new LatLng(40.5, -3.5), clic!.LatLng);
        Assert.Equal(true, js.OpcionesDeCreate["notifyClick"]);
        Assert.Equal(false, js.OpcionesDeCreate["notifyMarkerClick"]);
    }

    [Fact]
    public async Task Events_MarkerClick_MarkerWithItsData()
    {
        var js = ConfigurarJs();
        MapMarker? marcador = null;
        var conDatos = new MapMarker("a", new LatLng(1, 2)) { Data = 42 };
        var cut = Render<LeafletMap>(p => p
            .Add(x => x.Markers, [conDatos])
            .Add(x => x.OnMarkerClick, (MapMarker m) => marcador = m));

        await cut.InvokeAsync(() => cut.Instance.OnMarkerClickFromJs("a"));
        await cut.InvokeAsync(() => cut.Instance.OnMarkerClickFromJs("desconocido"));

        Assert.Same(conDatos, marcador);
        Assert.Equal(true, js.OpcionesDeCreate["notifyMarkerClick"]);
    }

    [Fact]
    public async Task Events_MoveAndZoom_CenterZoomAndBounds()
    {
        ConfigurarJs();
        var movimientos = new List<MapViewEventArgs>();
        var zooms = new List<MapViewEventArgs>();
        var cut = Render<LeafletMap>(p => p
            .Add(x => x.OnMoveEnd, (MapViewEventArgs e) => movimientos.Add(e))
            .Add(x => x.OnZoomEnd, (MapViewEventArgs e) => zooms.Add(e)));

        await cut.InvokeAsync(() => cut.Instance.OnViewChangedFromJs("zoomend", 40, -3, 7, 39, -4, 41, -2));
        await cut.InvokeAsync(() => cut.Instance.OnViewChangedFromJs("moveend", 40, -3, 7, 39, -4, 41, -2));

        var vista = Assert.Single(movimientos);
        Assert.Single(zooms);
        Assert.Equal(new LatLng(40, -3), vista.Center);
        Assert.Equal(7, vista.Zoom);
        Assert.Equal(new LatLngBounds(new LatLng(39, -4), new LatLng(41, -2)), vista.Bounds);
        Assert.Equal(vista, cut.Instance.View);
    }

    [Fact]
    public void Events_OnReady_AfterCreatingMap()
    {
        ConfigurarJs();
        var listo = false;

        Render<LeafletMap>(p => p.Add(x => x.OnReady, () => listo = true));

        Assert.True(listo);
    }

    // ---------------------------------------------------------------------------------------------------
    // Public methods
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Methods_SetViewFitBoundsAndInvalidateSize_CallMap()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>();

        await cut.InvokeAsync(() => cut.Instance.SetViewAsync(new LatLng(1, 2), 9));
        await cut.InvokeAsync(() => cut.Instance.FitBoundsAsync(new LatLngBounds(new LatLng(1, 2), new LatLng(3, 4)), 20));
        await cut.InvokeAsync(() => cut.Instance.InvalidateSizeAsync());

        Assert.Equal([1d, 2d, 9d], js.Llamadas(LeafletMap.SetViewFunction).Single().Arguments.Select(a => (double)a!));
        Assert.Equal([1d, 2d, 3d, 4d, 20d], js.Llamadas(LeafletMap.FitBoundsFunction).Single().Arguments.Select(Convert.ToDouble));
        Assert.Single(js.Llamadas(LeafletMap.InvalidateSizeFunction));
    }

    [Fact]
    public async Task Methods_WithoutMap_DoNothing()
    {
        UsarStaticSsr();
        var cut = Render<LeafletMap>();

        await cut.Instance.SetViewAsync(new LatLng(1, 2));
        await cut.Instance.FitBoundsAsync(new LatLngBounds(new LatLng(1, 2), new LatLng(3, 4)));

        Assert.False(cut.Instance.IsReady);
        Assert.Empty(JSInterop.Invocations);
    }

    // ---------------------------------------------------------------------------------------------------
    // Dispose
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Dispose_RemovesMapAndStopsListeningToTheme()
    {
        var js = ConfigurarJs();
        var cut = Render<LeafletMap>();

        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());
        await cut.InvokeAsync(() => Services.GetRequiredService<ThemeState>().SetColorSchemeAsync(ColorScheme.Dark));
        await cut.InvokeAsync(() => cut.Instance.OnMapClickFromJs(1, 1));
        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());

        Assert.Single(js.Llamadas(LeafletMap.DisposeFunction));
        Assert.Empty(js.Llamadas(LeafletMap.SetColorFilterFunction));
        Assert.False(cut.Instance.IsReady);
    }

    [Fact]
    public async Task Dispose_DisconnectedCircuit_DoesNotThrow()
    {
        var js = ConfigurarJs();
        js.Mapa.SetupVoid(LeafletMap.DisposeFunction).SetException(new JSDisconnectedException("desconectado"));
        var cut = Render<LeafletMap>();

        var error = await Record.ExceptionAsync(() => cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask()));

        Assert.Null(error);
    }

    [Fact]
    public async Task Dispose_WhenComponentIsRemoved()
    {
        var js = ConfigurarJs();
        Render<LeafletMap>();

        await DisposeComponentsAsync();

        Assert.Single(js.Llamadas(LeafletMap.DisposeFunction));
    }

    // ---------------------------------------------------------------------------------------------------
    // Localization
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Texts_InEnglish()
    {
        using var _ = new CulturaDePrueba("en-US");
        var js = ConfigurarJs();

        var cut = Render<LeafletMap>();

        cut.Find("[role=region]").ShouldHaveAria("label", "Map");
        Assert.Equal("Zoom in", js.OpcionesDeCreate["zoomInTitle"]);
        Assert.Equal("Zoom out", js.OpcionesDeCreate["zoomOutTitle"]);
        Assert.Equal("Close", js.OpcionesDeCreate["closeLabel"]);
    }

    [Fact]
    public void Texts_Parameters()
    {
        var js = ConfigurarJs();

        Render<LeafletMap>(p => p.Add(x => x.ZoomInLabel, "Más").Add(x => x.ZoomOutLabel, "Menos").Add(x => x.CloseLabel, "Fuera"));

        Assert.Equal("Más", js.OpcionesDeCreate["zoomInTitle"]);
        Assert.Equal("Menos", js.OpcionesDeCreate["zoomOutTitle"]);
        Assert.Equal("Fuera", js.OpcionesDeCreate["closeLabel"]);
    }
}
