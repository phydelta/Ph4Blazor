using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// GanttChart (#152, Phydelta.Ph4Blazor.Integrations.Gantt) in a browser: DHTMLX Gantt loads with the styles of the
/// package and the culture's language, the toolbar changes the scale, double-clicking a task opens the detail
/// of the application (not the DHTMLX lightbox), dragging a bar reaches .NET and in Static SSR the task table is left.
/// Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class GanttE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.
    private const string Principal = "#gantt-principal";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Draws_WithStylesLanguageAndScales(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/gantt?{query}");
        var pagina = sesion.Pagina;

        // Package styles: the DHTMLX container takes the theme's background and the page's font (not Inter).
        var contenedor = pagina.Locator($"{Principal} .gantt_container");
        Assert.NotEqual("Inter", (await contenedor.EvaluateAsync<string>("e => getComputedStyle(e).fontFamily")).Split(',')[0].Trim('"'));
        // Grid headers with the Ph4Blazor texts and the months in Spanish (DHTMLX i18n).
        await Assertions.Expect(pagina.Locator($"{Principal} .gantt_grid_head_cell", new() { HasText = "Tarea" })).ToHaveCountAsync(1);
        Assert.Equal(0, await pagina.Locator(".gantt_cal_light").CountAsync());

        var mes = pagina.Locator($"{Principal} button[data-p4b-scale=month]");
        await mes.ClickAsync();
        await Assertions.Expect(mes).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(pagina.Locator("#gantt-estado")).ToContainTextAsync("mes");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task DoubleClick_OpensDetailWithoutLightbox(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/gantt?{query}");
        var pagina = sesion.Pagina;

        await pagina.Locator($"{Principal} .gantt_row", new() { HasText = "Maquetas de la home" }).First.DblClickAsync();
        var detalle = pagina.Locator("#gantt-detalle");
        await Assertions.Expect(detalle).ToBeVisibleAsync();
        await Assertions.Expect(detalle).ToContainTextAsync("Maquetas de la home");
        Assert.Equal(0, await pagina.Locator(".gantt_cal_light").CountAsync());
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task ReadOnlyTask_OpensWithDoubleClickEnterAndDeleteDoesNotRemoveIt()
    {
        await using var sesion = await AbrirInteractivoAsync("apps/gantt?modo=server");
        var pagina = sesion.Pagina;
        var detalle = pagina.Locator("#gantt-detalle");
        var fila = pagina.Locator($"{Principal} .gantt_row", new() { HasText = "Aprobación legal" }).First;

        await fila.DblClickAsync();
        await Assertions.Expect(detalle).ToBeVisibleAsync();
        await Assertions.Expect(detalle).ToContainTextAsync("Aprobación legal");
        await detalle.Locator(".modal-footer button").First.ClickAsync();
        await Assertions.Expect(detalle).ToBeHiddenAsync();

        // Keyboard: Del does not delete (nor open the DHTMLX dialog) and Ctrl+Enter does not create tasks; Enter opens the detail.
        var filas = await pagina.Locator($"{Principal} .gantt_row").CountAsync();
        await fila.ClickAsync();
        await pagina.Keyboard.PressAsync("Delete");
        await pagina.Keyboard.PressAsync("Control+Enter");
        Assert.Equal(0, await pagina.Locator(".gantt_modal_box").CountAsync());
        Assert.Equal(filas, await pagina.Locator($"{Principal} .gantt_row").CountAsync());
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(detalle).ToBeVisibleAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task DragBar_ArrivesAtNet(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/gantt?{query}");
        var pagina = sesion.Pagina;
        var barra = pagina.Locator($"{Principal} .gantt_task_line", new() { HasText = "Maquetas de la home" }).First;

        await barra.ScrollIntoViewIfNeededAsync();
        var caja = await barra.BoundingBoxAsync();
        var x = caja!.X + (caja.Width / 2);
        var y = caja.Y + (caja.Height / 2);
        await pagina.Mouse.MoveAsync(x, y);
        await pagina.Mouse.DownAsync();
        await pagina.Mouse.MoveAsync(x + 20, y, new() { Steps = 3 });
        await pagina.Mouse.MoveAsync(x + 150, y, new() { Steps = 12 });
        await pagina.Mouse.UpAsync();

        await Assertions.Expect(pagina.Locator("#gantt-ultimo-cambio")).Not.ToContainTextAsync("—");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task StaticSsr_TaskTableWithoutDhtmlx()
    {
        await using var sesion = await AbrirAsync("apps/gantt?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator($"{Principal} table th[scope=row]", new() { HasText = "Maquetas de la home" })).ToHaveCountAsync(1);
        Assert.Equal(0, await pagina.Locator(".gantt_container").CountAsync());
        Assert.Equal(0, await pagina.Locator($"{Principal} button").CountAsync());
        sesion.SinErroresDeConsola();
    }

    private async Task<Sesion> AbrirInteractivoAsync(string ruta)
    {
        var sesion = await AbrirAsync(ruta);
        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        // DHTMLX is created on the first interactive render.
        await Assertions.Expect(sesion.Pagina.Locator($"{Principal} .gantt_task_line").First).ToBeVisibleAsync();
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
        var pagina = await contexto.NewPageAsync();
        var sesion = new Sesion(contexto, pagina);
        pagina.Console += (_, m) =>
        {
            if (m.Type == "error")
            {
                sesion.Errores.Add($"{m.Text} ({m.Location})");
            }
        };
        pagina.PageError += (_, e) => sesion.Errores.Add(e);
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

/// <summary>GanttChart with the recommended CSP of <c>docs/csp.md</c> (with <c>style-src-attr 'unsafe-inline'</c>): no violations.</summary>
public sealed class GanttCspE2ETests(NavegadorCspFixture fixture) : IClassFixture<NavegadorCspFixture>
{
    [Theory]
    [InlineData("server")]
    [InlineData("wasm")]
    public async Task RecommendedCsp_NoViolations(string modo)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"apps/gantt?modo={modo}");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator("#gantt-principal .gantt_task_line").First).ToBeVisibleAsync();
        await sesion.SinViolacionesAsync();
    }
}
