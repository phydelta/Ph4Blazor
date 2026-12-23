using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// LeafletMap (#37) in a browser: Leaflet and its plugins load only once, clusters, Blazor popups (with events
/// inside the popup), click on the map and Static SSR. The tiles are served with an empty image (no network). Skipped if no
/// browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class MapsE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    // 1×1 transparent PNG.
    private static readonly byte[] TeselaVacia = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=");

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Dashboard_LeafletOnceWithClustersAndAttribution(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"mapas?{query}");
        var pagina = sesion.Pagina;
        var mapa = pagina.Locator("[role=region][aria-label='Clientes por región']");

        await Assertions.Expect(mapa.Locator(".marker-cluster").First).ToBeVisibleAsync();
        await Assertions.Expect(mapa.Locator(".leaflet-control-zoom-in")).ToHaveAttributeAsync("title", "Acercar");
        await Assertions.Expect(mapa.Locator(".leaflet-control-attribution")).ToContainTextAsync("OpenStreetMap");
        await Assertions.Expect(mapa.Locator(".leaflet-control-attribution")).ToBeVisibleAsync();
        // Five maps on the page, but Leaflet and each plugin load once.
        Assert.Equal(3, await pagina.Locator("script[data-p4b-leaflet]").CountAsync());
        Assert.Equal(3, await pagina.Locator("link[data-p4b-leaflet]").CountAsync());
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Popup_BlazorTemplateWithEventsAndReturnsOnClose(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"mapas?{query}");
        var pagina = sesion.Pagina;
        var mapa = pagina.Locator("[role=region][aria-label='Oficinas']");

        await mapa.Locator("img.leaflet-marker-icon[alt=Madrid]").ClickAsync();
        var popup = mapa.Locator(".leaflet-popup");
        await Assertions.Expect(popup.Locator("h6")).ToHaveTextAsync("Madrid");
        await Assertions.Expect(popup.Locator(".leaflet-popup-close-button")).ToHaveAttributeAsync("aria-label", "Cerrar");
        await popup.GetByRole(AriaRole.Button, new() { Name = "Visitar (0)" }).ClickAsync();
        await Assertions.Expect(popup.GetByRole(AriaRole.Button, new() { Name = "Visitar (1)" })).ToBeVisibleAsync();

        // On close, the content goes back to its slot in the hidden store (and keeps its state).
        await popup.Locator(".leaflet-popup-close-button").ClickAsync();
        await Assertions.Expect(popup).ToHaveCountAsync(0);
        await Assertions.Expect(pagina.Locator("[data-p4b-popup=madrid] button")).ToHaveTextAsync("Visitar (1)");

        // With the keyboard: Enter on the marker opens the popup.
        await mapa.Locator("img.leaflet-marker-icon[alt=Bilbao]").FocusAsync();
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(popup.Locator("h6")).ToHaveTextAsync("Bilbao");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Events_MapClick_AddsMarker()
    {
        await using var sesion = await AbrirInteractivoAsync("mapas?modo=server");
        var pagina = sesion.Pagina;
        var mapa = pagina.Locator("[role=region][aria-label='Mapa de eventos']");
        await mapa.ScrollIntoViewIfNeededAsync();

        var caja = await mapa.BoundingBoxAsync();
        await pagina.Mouse.ClickAsync(caja!.X + (caja.Width / 2), caja.Y + (caja.Height / 2));

        await Assertions.Expect(mapa.Locator("img.leaflet-marker-icon[alt='Punto 1']")).ToBeAttachedAsync();
        await Assertions.Expect(pagina.Locator("dd").First).ToContainTextAsync("clic en");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task StaticSsr_WithoutLeafletShowsFallbackContent()
    {
        await using var sesion = await AbrirAsync("mapas?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator("[role=region][aria-label='Clientes por región']"))
            .ToContainTextAsync("necesita interactividad");
        Assert.Equal(0, await pagina.Locator(".leaflet-container").CountAsync());
        Assert.Equal(0, await pagina.Locator("script[data-p4b-leaflet]").CountAsync());
        sesion.SinErroresDeConsola();
    }

    private async Task<Sesion> AbrirInteractivoAsync(string ruta)
    {
        var sesion = await AbrirAsync(ruta);
        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        await Assertions.Expect(sesion.Pagina.Locator(".leaflet-container").First).ToBeAttachedAsync();
        return sesion;
    }

    private async Task<Sesion> AbrirAsync(string ruta)
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");

        var contexto = await fixture.Navegador.NewContextAsync(new()
        {
            BaseURL = fixture.UrlBase.ToString(),
            ColorScheme = Microsoft.Playwright.ColorScheme.Light,
            Locale = "es-ES",
            ViewportSize = new() { Width = 1440, Height = 900 },
        });
        contexto.SetDefaultTimeout(Espera);
        // Tiles without network: an empty image for OpenStreetMap and CARTO.
        await contexto.RouteAsync(new System.Text.RegularExpressions.Regex(@"tile\.openstreetmap\.org|basemaps\.cartocdn\.com"),
            r => r.FulfillAsync(new() { ContentType = "image/png", BodyBytes = TeselaVacia }));
        var pagina = await contexto.NewPageAsync();
        var sesion = new Sesion(contexto, pagina);
        pagina.Console += (_, m) =>
        {
            if (m.Type == "error")
            {
                sesion.Errores.Add($"{m.Text} ({m.Location})");
            }
        };
        await pagina.GotoAsync(ruta);
        return sesion;
    }

    private sealed class Sesion(IBrowserContext contexto, IPage pagina) : IAsyncDisposable
    {
        public IPage Pagina { get; } = pagina;

        public List<string> Errores { get; } = [];

        public void SinErroresDeConsola() =>
            Assert.True(Errores.Count == 0, "Errores en la consola:\n" + string.Join('\n', Errores));

        public async ValueTask DisposeAsync() => await contexto.DisposeAsync();
    }
}
