using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// SortableList (#33) in a browser: mouse dragging within a list and between lists of the group, dragging
/// by touch with a long press (Chromium touch events over CDP), keyboard and a fixed list in Static SSR. Skipped if
/// there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class SortableE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    private const string ListaUno = "[role=list][aria-label='Lista 1']";
    private const string ListaDos = "[role=list][aria-label='Lista 2']";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=server&prerender=false")]
    public async Task Mouse_WithinAndBetweenLists_ReordersAndMovesItem(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"componentes/sortable?{query}");
        var pagina = sesion.Pagina;

        // Item1 below Item3 in the same list.
        await ArrastrarAsync(pagina, Elemento(pagina, ListaUno, "Item1"), Elemento(pagina, ListaUno, "Item3"), abajo: true);
        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item2", "Item3", "Item1"]);
        await Assertions.Expect(pagina.Locator(".p4b-sortable-mirror")).ToHaveCountAsync(0);

        // Item2 to the second list, above Item5.
        await ArrastrarAsync(pagina, Elemento(pagina, ListaUno, "Item2"), Elemento(pagina, ListaDos, "Item5"), abajo: false);
        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item3", "Item1"]);
        await Assertions.Expect(Textos(pagina, ListaDos)).ToHaveTextAsync(["Item4", "Item2", "Item5"]);
        await Assertions.Expect(pagina.Locator("body")).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("p4b-sortable-dragging"));
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Keyboard_SpaceArrowsAndSpace_ReordersAndAnnounces(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"componentes/sortable?{query}");
        var pagina = sesion.Pagina;
        var item = Elemento(pagina, ListaUno, "Item1");

        await item.FocusAsync();
        await pagina.Keyboard.PressAsync("Space");
        await Assertions.Expect(pagina.Locator("[data-p4b-sortable-grabbed]")).ToHaveCountAsync(1);
        await pagina.Keyboard.PressAsync("ArrowDown");
        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item2", "Item1", "Item3"]);
        // Focus stays on the picked element (Blazor has moved it in the DOM).
        await Assertions.Expect(Elemento(pagina, ListaUno, "Item1")).ToBeFocusedAsync();

        // Right arrow: to the second list; Space drops it there.
        await pagina.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(Textos(pagina, ListaDos)).ToHaveTextAsync(["Item4", "Item1", "Item5"]);
        // With Server the focus arrives after the render (a round trip): it is waited for before dropping.
        await Assertions.Expect(Elemento(pagina, ListaDos, "Item1")).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Space");
        await Assertions.Expect(pagina.Locator("[data-p4b-sortable-grabbed]")).ToHaveCountAsync(0);
        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item2", "Item3"]);
        await Assertions.Expect(Textos(pagina, ListaDos)).ToHaveTextAsync(["Item4", "Item1", "Item5"]);
        await Assertions.Expect(pagina.Locator($"{ListaDos} ~ [aria-live]")).ToHaveTextAsync("Item1 soltado en Lista 2, posición 2 de 3.");

        // Escape cancels.
        await Elemento(pagina, ListaDos, "Item4").FocusAsync();
        await pagina.Keyboard.PressAsync("Space");
        await Assertions.Expect(pagina.Locator("[data-p4b-sortable-grabbed]")).ToHaveCountAsync(1);
        await pagina.Keyboard.PressAsync("ArrowDown");
        await Assertions.Expect(Textos(pagina, ListaDos)).ToHaveTextAsync(["Item1", "Item4", "Item5"]);
        await Assertions.Expect(Elemento(pagina, ListaDos, "Item4")).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(Textos(pagina, ListaDos)).ToHaveTextAsync(["Item4", "Item1", "Item5"]);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Touch_LongPress_DragsItem()
    {
        await using var sesion = await AbrirInteractivoAsync("componentes/sortable?modo=server", tactil: true);
        var pagina = sesion.Pagina;
        var cdp = await pagina.Context.NewCDPSessionAsync(pagina);
        var origen = await Elemento(pagina, ListaUno, "Item1").BoundingBoxAsync();
        var destino = await Elemento(pagina, ListaUno, "Item3").BoundingBoxAsync();
        var x = origen!.X + (origen.Width / 2);

        await Tocar(cdp, "touchStart", x, origen.Y + (origen.Height / 2));
        await Task.Delay(400, TestContext.Current.CancellationToken);
        var pasos = 8;
        for (var i = 1; i <= pasos; i++)
        {
            var y = origen.Y + (origen.Height / 2) + ((destino!.Y + (destino.Height * 0.9) - origen.Y - (origen.Height / 2)) * i / pasos);
            await Tocar(cdp, "touchMove", x, y);
            await Task.Delay(50, TestContext.Current.CancellationToken);
        }

        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item2", "Item3", "Item1"]);
        await cdp.SendAsync("Input.dispatchTouchEvent", new Dictionary<string, object> { ["type"] = "touchEnd", ["touchPoints"] = Array.Empty<object>() });
        await Assertions.Expect(pagina.Locator(".p4b-sortable-mirror")).ToHaveCountAsync(0);
        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item2", "Item3", "Item1"]);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task StaticSsr_ListInOrderWithoutFocus()
    {
        await using var sesion = await AbrirAsync("componentes/sortable?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(Textos(pagina, ListaUno)).ToHaveTextAsync(["Item1", "Item2", "Item3"]);
        Assert.Equal(0, await pagina.Locator("[data-p4b-sortable-item][tabindex]").CountAsync());
        Assert.Equal(0, await pagina.Locator("[data-p4b-sortable] ~ [aria-live]").CountAsync());
        sesion.SinErroresDeConsola();
    }

    private static ILocator Elemento(IPage pagina, string lista, string texto) =>
        pagina.Locator($"{lista} > [role=listitem]", new() { HasText = texto });

    private static ILocator Textos(IPage pagina, string lista) => pagina.Locator($"{lista} > [role=listitem]:not([aria-hidden=true])");

    // Mouse dragging in several steps to the upper or lower half of the target.
    private static async Task ArrastrarAsync(IPage pagina, ILocator origen, ILocator destino, bool abajo)
    {
        await origen.ScrollIntoViewIfNeededAsync();
        var a = await origen.BoundingBoxAsync();
        var b = await destino.BoundingBoxAsync();
        await pagina.Mouse.MoveAsync(a!.X + (a.Width / 2), a.Y + (a.Height / 2));
        await pagina.Mouse.DownAsync();
        await pagina.Mouse.MoveAsync(a.X + (a.Width / 2), a.Y + (a.Height / 2) + 10, new() { Steps = 3 });
        var y = b!.Y + (b.Height * (abajo ? 0.9f : 0.1f));
        await pagina.Mouse.MoveAsync(b.X + (b.Width / 2), y, new() { Steps = 12 });
        await Task.Delay(300, TestContext.Current.CancellationToken);
        await pagina.Mouse.MoveAsync(b.X + (b.Width / 2), y + 1);
        await Task.Delay(300, TestContext.Current.CancellationToken);
        await pagina.Mouse.UpAsync();
    }

    private static Task Tocar(ICDPSession cdp, string tipo, double x, double y) =>
        cdp.SendAsync("Input.dispatchTouchEvent", new Dictionary<string, object>
        {
            ["type"] = tipo,
            ["touchPoints"] = new[] { new Dictionary<string, object> { ["x"] = x, ["y"] = y } },
        });

    private async Task<Sesion> AbrirInteractivoAsync(string ruta, bool tactil = false)
    {
        var sesion = await AbrirAsync(ruta, tactil);
        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        // The module connects on the first interactive render.
        await Assertions.Expect(sesion.Pagina.Locator("[data-p4b-sortable][data-p4b-sortable-ready]").First).ToBeAttachedAsync();
        return sesion;
    }

    private async Task<Sesion> AbrirAsync(string ruta, bool tactil = false)
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");

        var contexto = await fixture.Navegador.NewContextAsync(new()
        {
            BaseURL = fixture.UrlBase.ToString(),
            ColorScheme = Microsoft.Playwright.ColorScheme.Light,
            Locale = "es-ES",
            ViewportSize = new() { Width = 1440, Height = 900 },
            HasTouch = tactil,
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

    private sealed class Sesion(IBrowserContext contexto, IPage pagina) : IAsyncDisposable
    {
        public IPage Pagina { get; } = pagina;

        public List<string> Errores { get; } = [];

        public void SinErroresDeConsola() =>
            Assert.True(Errores.Count == 0, "Errores en la consola:\n" + string.Join('\n', Errores));

        public async ValueTask DisposeAsync() => await contexto.DisposeAsync();
    }
}
