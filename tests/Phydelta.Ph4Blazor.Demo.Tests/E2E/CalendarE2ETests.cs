using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// EventCalendar (#36, Phydelta.Ph4Blazor.Integrations.Calendar) in a browser: FullCalendar loads with the styles of the
/// package, the toolbar changes period and view, clicking an event opens the detail, clicking a day
/// opens the new-item form, dragging an event calls .NET (which can cancel it), the range events come from .NET and in Static
/// SSR the list is left without FullCalendar. Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class CalendarE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.
    private const string App = "#calendario-app";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto&prerender=false")]
    public async Task Toolbar_ChangesPeriodAndView(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/calendario?{query}");
        var pagina = sesion.Pagina;
        var titulo = pagina.Locator($"{App} .p4b-calendar-title");

        await Assertions.Expect(titulo).Not.ToBeEmptyAsync();
        var inicial = await titulo.TextContentAsync();
        // The package styles are applied (cell background and title with a minimum width).
        Assert.Equal("220px", await titulo.EvaluateAsync<string>("e => getComputedStyle(e).minWidth"));
        Assert.Equal("fixed", await pagina.Locator($"{App} .fc-scrollgrid").First.EvaluateAsync<string>("e => getComputedStyle(e).tableLayout"));

        await pagina.Locator($"{App} [role=toolbar] button[aria-label=Siguiente]").ClickAsync();
        await Assertions.Expect(titulo).Not.ToHaveTextAsync(inicial!);
        await pagina.Locator($"{App} [role=toolbar] button", new() { HasText = "Hoy" }).ClickAsync();
        await Assertions.Expect(titulo).ToHaveTextAsync(inicial!);

        var semana = pagina.Locator($"{App} button[data-p4b-view=timeGridWeek]");
        await semana.ClickAsync();
        await Assertions.Expect(semana).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(pagina.Locator($"{App} .fc-timeGridWeek-view")).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator("#calendario-ultimo-cambio")).ToContainTextAsync("Vista: Week");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task ClickOnEventAndDay_OpenDetailAndCreate(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/calendario?{query}");
        var pagina = sesion.Pagina;

        await pagina.Locator($"{App} .fc-event", new() { HasText = "Reunión" }).First.ClickAsync();
        var detalle = pagina.Locator("#calendario-detalle");
        await Assertions.Expect(detalle).ToBeVisibleAsync();
        await Assertions.Expect(detalle).ToContainTextAsync("Repaso de los proyectos");
        await detalle.Locator(".modal-footer button", new() { HasText = "Cerrar" }).ClickAsync();
        await Assertions.Expect(detalle).ToBeHiddenAsync();

        await pagina.Locator($"{App} .fc-daygrid-day:not(.fc-day-other)").Nth(20).Locator(".fc-daygrid-day-frame").ClickAsync(
            new() { Position = new() { X = 5, Y = 60 } });
        var alta = pagina.Locator("#calendario-alta");
        await Assertions.Expect(alta).ToBeVisibleAsync();
        await alta.Locator("input.form-control").First.FillAsync("Revisión E2E");
        await alta.Locator("#calendario-guardar").ClickAsync();
        await Assertions.Expect(alta).ToBeHiddenAsync();
        await Assertions.Expect(pagina.Locator($"{App} .fc-event", new() { HasText = "Revisión E2E" })).ToHaveCountAsync(1);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Drag_CallsNetAndCanBeCancelled(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/calendario?{query}");
        var pagina = sesion.Pagina;
        var estado = pagina.Locator("#calendario-ultimo-cambio");

        // A free working day of the second week as the target.
        var evento = pagina.Locator($"{App} .fc-event", new() { HasText = "Reunión" }).First;
        var destino = pagina.Locator($"{App} .fc-daygrid-day.fc-day-tue:not(.fc-day-other)").Nth(1);
        await ArrastrarAsync(pagina, evento, destino);
        await Assertions.Expect(estado).ToContainTextAsync("«Reunión» movido");

        // With the lock, dropping on a Sunday is cancelled and the event goes back to its place.
        await pagina.GetByLabel("No permitir mover eventos a sábado o domingo").CheckAsync();
        var domingo = pagina.Locator($"{App} .fc-daygrid-day.fc-day-sun:not(.fc-day-other)").Nth(1);
        await ArrastrarAsync(pagina, evento, domingo);
        await Assertions.Expect(estado).ToContainTextAsync("cancelado");
        Assert.Equal(0, await domingo.Locator(".fc-event", new() { HasText = "Reunión" }).CountAsync());
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task EventsByRange_ArriveFromNet(string query)
    {
        await using var sesion = await AbrirInteractivoAsync($"apps/calendario?{query}");
        var pagina = sesion.Pagina;
        var rango = pagina.Locator("#calendario-rango");

        await Assertions.Expect(rango.Locator(".fc-timeGridWeek-view")).ToBeVisibleAsync();
        await Assertions.Expect(rango.Locator(".fc-event", new() { HasText = "Reunión diaria" })).ToHaveCountAsync(5);
        await rango.Locator("[role=toolbar] button[aria-label=Siguiente]").ClickAsync();
        await Assertions.Expect(pagina.Locator("#calendario-rango-estado")).ToContainTextAsync("Periodo:");
        await Assertions.Expect(rango.Locator(".fc-event", new() { HasText = "Reunión diaria" })).ToHaveCountAsync(5);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task StaticSsr_EventListWithoutFullCalendar()
    {
        await using var sesion = await AbrirAsync("apps/calendario?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator($"{App} li", new() { HasText = "Campamento intensivo" })).ToHaveCountAsync(1);
        Assert.Equal(0, await pagina.Locator(".fc").CountAsync());
        Assert.Equal(0, await pagina.Locator($"{App} button").CountAsync());
        await Assertions.Expect(pagina.Locator("#calendario-nuevo")).ToBeDisabledAsync();
        sesion.SinErroresDeConsola();
    }

    private static async Task ArrastrarAsync(IPage pagina, ILocator origen, ILocator destino)
    {
        await origen.ScrollIntoViewIfNeededAsync();
        var a = await origen.BoundingBoxAsync();
        var b = await destino.BoundingBoxAsync();
        await pagina.Mouse.MoveAsync(a!.X + (a.Width / 2), a.Y + (a.Height / 2));
        await pagina.Mouse.DownAsync();
        await pagina.Mouse.MoveAsync(a.X + (a.Width / 2) + 10, a.Y + (a.Height / 2) + 10, new() { Steps = 3 });
        await pagina.Mouse.MoveAsync(b!.X + (b.Width / 2), b.Y + (b.Height / 2), new() { Steps = 12 });
        await Task.Delay(200, TestContext.Current.CancellationToken);
        await pagina.Mouse.UpAsync();
    }

    private async Task<Sesion> AbrirInteractivoAsync(string ruta)
    {
        var sesion = await AbrirAsync(ruta);
        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        // FullCalendar is created on the first interactive render.
        await Assertions.Expect(sesion.Pagina.Locator($"{App} .fc-event").First).ToBeVisibleAsync();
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

/// <summary>EventCalendar with the strict CSP of <c>docs/csp.md</c>: FullCalendar causes no violations.</summary>
public sealed class CalendarCspE2ETests(NavegadorCspFixture fixture) : IClassFixture<NavegadorCspFixture>
{
    [Theory]
    [InlineData("server")]
    [InlineData("wasm")]
    public async Task StrictCsp_NoViolationsAndWithStyles(string modo)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"apps/calendario?modo={modo}");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator("#calendario-app .fc-event").First).ToBeVisibleAsync();
        Assert.Equal("fixed", await pagina.Locator("#calendario-app .fc-scrollgrid").First.EvaluateAsync<string>("e => getComputedStyle(e).tableLayout"));
        Assert.Equal(0, await pagina.Locator("style[data-fullcalendar]").CountAsync());
        await sesion.SinViolacionesAsync();
    }
}
