using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// LinkPreview (#107) in a browser: event delegation over the generated HTML, panel placed by CSSOM next to the
/// link, <c>aria-describedby</c>, the panel stays open with the pointer over it, Escape, <c>null</c> content and Static
/// SSR without preview. Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class LinkPreviewE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.
    private const string Ruta = "componentes/vista-previa-de-enlaces";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task InteractiveMode_PointerAndFocus_OpenPreviewNextToLink(string query)
    {
        await using var sesion = await AbrirAsync($"{Ruta}?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var prosa = pagina.Locator("a[data-p4b-preview=prosa]");
        var panel = pagina.Locator("[data-p4b-link-preview-panel]");

        // Pointer: after the delay and the simulated load the panel appears, placed (show) and described by the link.
        await PasarPorAsync(pagina, prosa, panel);
        await Assertions.Expect(panel).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await Assertions.Expect(panel).ToContainTextAsync("Prosa");
        await Assertions.Expect(panel).ToContainTextAsync("Componente");
        var id = await panel.GetAttributeAsync("id");
        await Assertions.Expect(prosa).ToHaveAttributeAsync("aria-describedby", id!);
        Assert.Equal("fixed", await panel.EvaluateAsync<string>("e => e.style.position"));
        var enlace = await prosa.BoundingBoxAsync();
        var caja = await panel.BoundingBoxAsync();
        Assert.True(caja!.Y >= enlace!.Y + enlace.Height, $"El panel ({caja.Y}) no está debajo del enlace ({enlace.Y}).");

        // The panel stays open with the pointer over it; when leaving both it closes and aria-describedby is removed.
        await pagina.Mouse.MoveAsync(caja.X + (caja.Width / 2), caja.Y + (caja.Height / 2), new() { Steps = 4 });
        await pagina.WaitForTimeoutAsync(500);
        await Assertions.Expect(panel).ToBeVisibleAsync();
        await pagina.Mouse.MoveAsync(5, 5);
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        await Assertions.Expect(prosa).Not.ToHaveAttributeAsync("aria-describedby", id!);

        // Null content: nothing is shown.
        await pagina.Locator("a[data-p4b-preview=sin-resumen]").HoverAsync();
        await pagina.WaitForTimeoutAsync(1200);
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        await pagina.Mouse.MoveAsync(5, 5);

        // Keyboard focus: it opens; Escape closes it.
        await pagina.Locator("a[data-p4b-preview=popovers]").FocusAsync();
        await Assertions.Expect(panel).ToContainTextAsync("Popovers");
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task InteractiveMode_ShowLoading_ShowsIndicatorThenContent()
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=server");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var panel = pagina.Locator("[data-p4b-link-preview-panel]");

        await PasarPorAsync(pagina, pagina.Locator("a[data-p4b-preview=iconos]"), panel);
        await Assertions.Expect(panel.Locator(".p4b-link-preview-loading")).ToHaveTextAsync("Cargando vista previa…");
        await Assertions.Expect(panel).ToContainTextAsync("Catálogo de los juegos de iconos");
        await Assertions.Expect(panel).Not.ToHaveAttributeAsync("aria-busy", "true");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task StaticSsr_LinksWithoutPreview()
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=ssr");
        var pagina = sesion.Pagina;

        await pagina.Locator("a[data-p4b-preview=prosa]").HoverAsync();
        await pagina.WaitForTimeoutAsync(1200);

        await Assertions.Expect(pagina.Locator("[data-p4b-link-preview-panel]")).ToHaveCountAsync(0);
        await Assertions.Expect(pagina.Locator("a[data-p4b-preview=prosa]")).ToHaveAttributeAsync("href", "componentes/prosa");
        sesion.SinErroresDeConsola();
    }

    // The module connects on the first interactive render, a little after the demo's mark: if the pointer is already
    // over the link, there is no pointerenter. It is left and re-entered until it opens.
    private static async Task PasarPorAsync(IPage pagina, ILocator enlace, ILocator panel)
    {
        for (var intento = 0; ; intento++)
        {
            await pagina.Mouse.MoveAsync(5, 5);
            await enlace.HoverAsync();
            try
            {
                await Assertions.Expect(panel).ToBeVisibleAsync(new() { Timeout = 5_000 });
                return;
            }
            catch (PlaywrightException) when (intento < 5)
            {
                // The panel has not appeared yet: another attempt.
            }
        }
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
