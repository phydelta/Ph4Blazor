using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Select and MultiSelect (#21) in a real browser, on Server and WebAssembly: opening, keyboard (Enter picks and does not submit the
/// form), clicking outside, labels, remote search, scrolling the virtualized list to the active option and
/// console without errors. Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class AdvancedSelectE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    public static TheoryData<string> ModosInteractivos => new()
    {
        "modo=server",
        "modo=wasm",
    };

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Simple_KeyboardAndOutsideClick_SelectsWithoutSubmittingForm(string query)
    {
        await using var sesion = await AbrirAsync($"formularios/select-avanzado?{query}");
        var pagina = sesion.Pagina;
        var campo = pagina.Locator("#organizador");
        var lista = pagina.Locator($"#{await campo.GetAttributeAsync("aria-controls")}");

        await campo.ClickAsync();
        await Assertions.Expect(campo).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(lista.Locator("[role=option]")).ToHaveCountAsync(4);
        await Assertions.Expect(lista).ToBeVisibleAsync();

        await pagina.Keyboard.PressAsync("ArrowDown");
        await pagina.Keyboard.PressAsync("Enter");

        await Assertions.Expect(campo).ToHaveValueAsync("University of Chicago");
        await Assertions.Expect(campo).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(pagina.GetByText("Enviado:")).ToHaveCountAsync(0);

        // Typing replaces the text (it is selected on focus) and filters; a click outside closes without changing the value.
        await pagina.Keyboard.PressAsync("ArrowDown");
        await pagina.Keyboard.TypeAsync("techn");
        await Assertions.Expect(lista.Locator("[role=option]")).ToHaveCountAsync(2);
        await pagina.Locator("h1").ClickAsync();
        await Assertions.Expect(campo).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(campo).ToHaveValueAsync("University of Chicago");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Multiple_TagsWithClickAndBackspace(string query)
    {
        await using var sesion = await AbrirAsync($"formularios/select-avanzado?{query}");
        var pagina = sesion.Pagina;
        var campo = pagina.Locator("#organizadores");
        var caja = pagina.Locator(".p4b-select-control", new() { Has = campo });
        var lista = pagina.Locator($"#{await campo.GetAttributeAsync("aria-controls")}");

        await campo.ClickAsync();
        await lista.Locator("[role=option]").Nth(0).ClickAsync();
        await lista.Locator("[role=option]").Nth(0).ClickAsync();

        await Assertions.Expect(caja.Locator(".p4b-select-tag")).ToHaveCountAsync(2);
        await Assertions.Expect(campo).ToBeFocusedAsync();
        await Assertions.Expect(lista.Locator("[role=option]")).ToHaveCountAsync(2);

        await pagina.Keyboard.PressAsync("Escape");
        await pagina.Keyboard.PressAsync("Backspace");
        await Assertions.Expect(caja.Locator(".p4b-select-tag")).ToHaveCountAsync(1);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task RemoteSearch_WaitsAndShowsResults(string query)
    {
        await using var sesion = await AbrirAsync($"formularios/select-avanzado?{query}");
        var pagina = sesion.Pagina;
        var campo = pagina.Locator("#pais");
        var lista = pagina.Locator($"#{await campo.GetAttributeAsync("aria-controls")}");

        await campo.ClickAsync();
        await pagina.Keyboard.TypeAsync("port");
        await Assertions.Expect(lista.Locator("[role=option]")).ToHaveTextAsync(["Portugal"]);
        await pagina.Keyboard.PressAsync("Enter");

        await Assertions.Expect(campo).ToHaveValueAsync("Portugal");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Virtualize_WithKeyboard_ListReachesActiveOption(string query)
    {
        await using var sesion = await AbrirAsync($"formularios/select-avanzado?{query}");
        var pagina = sesion.Pagina;
        var campo = pagina.Locator("#elemento");
        var lista = pagina.Locator($"#{await campo.GetAttributeAsync("aria-controls")}");

        await campo.ClickAsync();
        for (var i = 0; i < 5; i++)
        {
            await pagina.Keyboard.PressAsync("PageDown");
        }

        // 1 + 5 × 10: option 51 ("Elemento 0051"), rendered by Virtualize and within the visible area of the list.
        var activa = lista.Locator(".p4b-select-option-active");
        await Assertions.Expect(activa).ToHaveTextAsync("Elemento 0051");
        await Assertions.Expect(campo).ToHaveAttributeAsync("aria-activedescendant", (await activa.GetAttributeAsync("id"))!);
        await Assertions.Expect(activa).ToBeInViewportAsync();
        var dentro = await activa.EvaluateAsync<bool>(
            "o => { const l = o.closest('[role=listbox]').getBoundingClientRect(); const r = o.getBoundingClientRect(); return r.top >= l.top - 1 && r.bottom <= l.bottom + 1; }");
        Assert.True(dentro, "La opción activa no está dentro de la zona visible de la lista.");

        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(campo).ToHaveValueAsync("Elemento 0051");
        sesion.SinErroresDeConsola();
    }

    private async Task<Sesion> AbrirAsync(string ruta)
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");

        var contexto = await fixture.Navegador.NewContextAsync(new() { BaseURL = fixture.UrlBase.ToString(), ColorScheme = Microsoft.Playwright.ColorScheme.Light, Locale = "es-ES" });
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
        await Assertions.Expect(pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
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
