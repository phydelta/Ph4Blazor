using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// SplitPane (#70) and keyboard shortcuts (#71) in a browser: keyboard and dragging of the splitter (sizes via CSSOM),
/// decorative splitter in Static SSR, global shortcuts, text fields and the help with "?". Skipped if there is no
/// browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class SplitPaneShortcutsE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=server&prerender=false")]
    public async Task SplitPane_InteractiveMode_KeyboardAndDragChangeSize(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/split-pane?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var separador = pagina.Locator("[role=separator][aria-controls=panel-editor]");
        var editor = pagina.Locator("#panel-editor");

        // The initial sizes arrive via CSSOM (flex-grow), not in the HTML.
        await Assertions.Expect(separador).ToHaveAttributeAsync("aria-valuenow", "60");
        await pagina.WaitForFunctionAsync("() => document.getElementById('panel-editor').style.flexGrow === '60'");

        await separador.FocusAsync();
        await pagina.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(separador).ToHaveAttributeAsync("aria-valuenow", "65");
        await pagina.Keyboard.PressAsync("Home");
        var minimo = await separador.GetAttributeAsync("aria-valuemin");
        await Assertions.Expect(separador).ToHaveAttributeAsync("aria-valuenow", minimo!);

        // Enter collapses the preview (the next panel is collapsible) and expands it again.
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(pagina.Locator("#panel-vista-previa")).ToBeHiddenAsync();
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(pagina.Locator("#panel-vista-previa")).ToBeVisibleAsync();

        // Mouse dragging: 150 px to the right enlarges the editor.
        await separador.ScrollIntoViewIfNeededAsync();
        var antes = await editor.BoundingBoxAsync();
        var caja = await separador.BoundingBoxAsync();
        await pagina.Mouse.MoveAsync(caja!.X + (caja.Width / 2), caja.Y + (caja.Height / 2));
        await pagina.Mouse.DownAsync();
        await pagina.Mouse.MoveAsync(caja.X + 150, caja.Y + (caja.Height / 2), new() { Steps = 5 });
        await pagina.Mouse.UpAsync();
        await Assertions.Expect(separador).Not.ToHaveAttributeAsync("aria-valuenow", minimo!);
        var despues = await editor.BoundingBoxAsync();
        Assert.True(despues!.Width > antes!.Width + 100, $"El editor medía {antes.Width} px y mide {despues.Width} px.");
        Assert.NotEqual("60", await editor.EvaluateAsync<string>("e => e.style.flexGrow"));
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task SplitPane_StaticSsr_DecorativeSplitterWithoutFocus()
    {
        await using var sesion = await AbrirAsync("componentes/split-pane?modo=ssr");
        var pagina = sesion.Pagina;

        Assert.Equal(0, await pagina.Locator("[role=separator]").CountAsync());
        var separador = pagina.Locator("[data-p4b-split-separator]").First;
        await Assertions.Expect(separador).ToHaveAttributeAsync("aria-hidden", "true");
        await Assertions.Expect(separador).Not.ToHaveAttributeAsync("tabindex", "0");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Shortcuts_InteractiveMode_FireExceptInFieldsAndOpenHelp(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/atajos-de-teclado?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var ultimo = pagina.Locator("strong", new() { HasTextRegex = new("^(ninguno|buscar|guardar|ir a la búsqueda|siguiente)$") });

        await pagina.Locator("h1").ClickAsync();
        await pagina.Keyboard.PressAsync("ControlOrMeta+k");
        await Assertions.Expect(ultimo).ToHaveTextAsync("buscar");

        // In a text field "/" is typed; Mod+S (AllowInInputs) fires and does not save the page.
        var campo = pagina.Locator("#campo-atajos");
        await campo.FocusAsync();
        await pagina.Keyboard.PressAsync("/");
        await Assertions.Expect(campo).ToHaveValueAsync("/");
        await pagina.Keyboard.PressAsync("ControlOrMeta+s");
        await Assertions.Expect(ultimo).ToHaveTextAsync("guardar");

        // "?" outside a field opens the help with the active shortcuts; Escape closes it.
        await pagina.Locator("h1").ClickAsync();
        await pagina.Keyboard.PressAsync("Shift+?");
        var modal = pagina.Locator(".modal.show");
        await Assertions.Expect(modal).ToBeVisibleAsync();
        await Assertions.Expect(modal.Locator(".modal-title")).ToHaveTextAsync("Atajos de teclado");
        await Assertions.Expect(modal.Locator("td", new() { HasText = "Buscar" }).First).ToBeVisibleAsync();
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(modal).ToBeHiddenAsync();
        sesion.SinErroresDeConsola();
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
