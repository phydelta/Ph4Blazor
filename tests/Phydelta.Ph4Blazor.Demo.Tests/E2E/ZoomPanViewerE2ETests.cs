using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// ZoomPanViewer (#108) in a browser: view fitted by CSSOM, keyboard, buttons, Ctrl + wheel, dragging, full
/// screen, SVG without its own width (like Mermaid's ones) and Static SSR without controls. Skipped if there is no browser (see
/// <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class ZoomPanViewerE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    private const string Organigrama = "[role=group][aria-label='Organigrama de la empresa']";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task ZoomPanViewer_InteractiveMode_ZoomsPansAndFits(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/visor-ampliable?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var visor = pagina.Locator(Organigrama);
        var raiz = pagina.Locator("[data-p4b-zoom-pan]").Filter(new() { Has = visor });
        var contenido = visor.Locator("[data-p4b-zoom-pan-content]");
        await visor.ScrollIntoViewIfNeededAsync();

        // Initial view fitted: the 1600 px SVG fits in the viewer (scale < 1), applied via CSSOM.
        await Assertions.Expect(contenido).ToHaveAttributeAsync("style", new Regex("scale\\(0\\.\\d+"));
        var ajustada = await EscalaAsync(contenido);
        Assert.InRange(ajustada, 0.2, 0.95);
        var caja = await visor.BoundingBoxAsync();
        var dibujo = await contenido.BoundingBoxAsync();
        Assert.True(dibujo!.Width <= caja!.Width + 1 && dibujo.Height <= caja.Height + 1, "El organigrama no cabe en el visor.");

        // Keyboard: + zooms in; 0 fits again.
        await visor.FocusAsync();
        await pagina.Keyboard.PressAsync("+");
        await EsperarEscalaAsync(contenido, e => e > ajustada * 1.2);
        await pagina.Keyboard.PressAsync("0");
        await EsperarEscalaAsync(contenido, e => Math.Abs(e - ajustada) < 0.01);

        // "Tamaño real" button and the bar's level.
        await raiz.Locator("[data-p4b-zoom-pan-command=actual-size]").ClickAsync();
        await EsperarEscalaAsync(contenido, e => Math.Abs(e - 1) < 0.001);
        await Assertions.Expect(raiz.Locator("[data-p4b-zoom-pan-level]")).ToHaveTextAsync(new Regex("^100\\s?%$"));

        // Dragging: the content moves with the pointer.
        var antes = await contenido.BoundingBoxAsync();
        var centro = (X: caja.X + (caja.Width / 2), Y: caja.Y + (caja.Height / 2));
        await pagina.Mouse.MoveAsync(centro.X, centro.Y);
        await pagina.Mouse.DownAsync();
        await pagina.Mouse.MoveAsync(centro.X - 120, centro.Y - 60, new() { Steps = 6 });
        await pagina.Mouse.UpAsync();
        var despues = await contenido.BoundingBoxAsync();
        Assert.True(despues!.X < antes!.X - 60, $"El contenido estaba en x={antes.X} y está en x={despues.X}.");

        // Ctrl + wheel zooms in; the wheel alone does not change the scale.
        await pagina.Mouse.WheelAsync(0, 200);
        await pagina.WaitForTimeoutAsync(200);
        Assert.Equal(1, await EscalaAsync(contenido), 3);
        await pagina.Keyboard.DownAsync("Control");
        await pagina.Mouse.WheelAsync(0, -200);
        await pagina.Keyboard.UpAsync("Control");
        await EsperarEscalaAsync(contenido, e => e > 1.1);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task ZoomPanViewer_Fullscreen_FillsWindowAndExits()
    {
        await using var sesion = await AbrirAsync("componentes/visor-ampliable?modo=server");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var visor = pagina.Locator("[role=group][aria-label='Flujo de aprobación de un pedido']");
        var raiz = pagina.Locator("[data-p4b-zoom-pan]").Filter(new() { Has = visor });

        // The SVG only has viewBox and width="100%": it receives the viewBox size via CSSOM.
        await Assertions.Expect(visor.Locator("svg")).ToHaveAttributeAsync("style", new Regex("width: 2000px"));

        var boton = raiz.Locator("[data-p4b-zoom-pan-command=fullscreen]");
        await boton.ClickAsync();
        await Assertions.Expect(raiz).ToHaveClassAsync(new Regex("p4b-zoom-pan-fullscreen"));
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-pressed", "true");
        var caja = await raiz.BoundingBoxAsync();
        Assert.True(caja!.Width >= 1400 && caja.Height >= 850, $"El visor mide {caja.Width} × {caja.Height}.");

        await boton.ClickAsync();
        await Assertions.Expect(raiz).Not.ToHaveClassAsync(new Regex("p4b-zoom-pan-fullscreen"));
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task ZoomPanViewer_StaticSsr_ContentWithScrollbarsWithoutControls()
    {
        await using var sesion = await AbrirAsync("componentes/visor-ampliable?modo=ssr");
        var pagina = sesion.Pagina;
        var visor = pagina.Locator(Organigrama);

        await Assertions.Expect(visor).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator("[data-p4b-zoom-pan] [role=toolbar]")).ToHaveCountAsync(0);
        Assert.Null(await visor.GetAttributeAsync("tabindex"));
        Assert.Equal("auto", await visor.EvaluateAsync<string>("e => getComputedStyle(e).overflowX"));
        Assert.Null(await visor.Locator("[data-p4b-zoom-pan-content]").GetAttributeAsync("style"));
        sesion.SinErroresDeConsola();
    }

    private static async Task<double> EscalaAsync(ILocator contenido)
    {
        var transformacion = await contenido.EvaluateAsync<string>("e => e.style.transform");
        var inicio = transformacion.IndexOf("scale(", StringComparison.Ordinal);
        Assert.True(inicio >= 0, $"Sin escala: «{transformacion}».");
        var fin = transformacion.IndexOf(')', inicio);
        return double.Parse(transformacion[(inicio + 6)..fin], CultureInfo.InvariantCulture);
    }

    private static async Task EsperarEscalaAsync(ILocator contenido, Func<double, bool> condicion)
    {
        var limite = DateTime.UtcNow.AddSeconds(10);
        var escala = await EscalaAsync(contenido);
        while (!condicion(escala) && DateTime.UtcNow < limite)
        {
            await Task.Delay(100);
            escala = await EscalaAsync(contenido);
        }

        Assert.True(condicion(escala), $"Escala inesperada: {escala}.");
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

    private static async Task EsperarInteractivoAsync(IPage pagina) =>
        await Assertions.Expect(pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });

    private sealed class Sesion(IBrowserContext contexto, IPage pagina) : IAsyncDisposable
    {
        public IPage Pagina { get; } = pagina;

        public List<string> Errores { get; } = [];

        public void SinErroresDeConsola() =>
            Assert.True(Errores.Count == 0, "Errores en la consola:\n" + string.Join('\n', Errores));

        public async ValueTask DisposeAsync() => await contexto.DisposeAsync();
    }
}

/// <summary>
/// ZoomPanViewer (#108) without <c>style-src-attr 'unsafe-inline'</c>: the fitted view, zooming, dragging and the full screen
/// (transform, height and size of the SVG via CSSOM) add no CSP violation.
/// </summary>
public sealed class ZoomPanViewerCspE2ETests(NavegadorCspSinAtributosFixture fixture) : IClassFixture<NavegadorCspSinAtributosFixture>
{
    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task ZoomPanViewer_WithoutStyleSrcAttr_ZoomsAndPansWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"componentes/visor-ampliable?{query}");
        var antes = await sesion.ViolacionesAsync();
        var pagina = sesion.Pagina;
        var visor = pagina.Locator("[role=group][aria-label='Organigrama de la empresa']");
        var raiz = pagina.Locator("[data-p4b-zoom-pan]").Filter(new() { Has = visor });
        var contenido = visor.Locator("[data-p4b-zoom-pan-content]");

        await Assertions.Expect(contenido).ToHaveAttributeAsync("style", new Regex("scale\\("));
        await visor.ScrollIntoViewIfNeededAsync();
        await raiz.Locator("[data-p4b-zoom-pan-command=zoom-in]").ClickAsync();
        var caja = (await visor.BoundingBoxAsync())!;
        await pagina.Mouse.MoveAsync(caja.X + (caja.Width / 2), caja.Y + (caja.Height / 2));
        await pagina.Mouse.DownAsync();
        await pagina.Mouse.MoveAsync(caja.X + (caja.Width / 2) - 80, caja.Y + (caja.Height / 2), new() { Steps = 4 });
        await pagina.Mouse.UpAsync();
        await raiz.Locator("[data-p4b-zoom-pan-command=fullscreen]").ClickAsync();
        await Assertions.Expect(raiz).ToHaveClassAsync(new Regex("p4b-zoom-pan-fullscreen"));
        await raiz.Locator("[data-p4b-zoom-pan-command=fullscreen]").ClickAsync();
        await Assertions.Expect(raiz).Not.ToHaveClassAsync(new Regex("p4b-zoom-pan-fullscreen"));

        Assert.Equal(antes, await sesion.ViolacionesAsync());
    }
}
