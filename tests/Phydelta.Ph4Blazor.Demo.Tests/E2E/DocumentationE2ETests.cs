using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Live documentation (#38) in a browser: the copy button puts the code on the clipboard and announces it (Server
/// and WebAssembly), is disabled in Static SSR, and the parameter table renders the same in WebAssembly (reflection and
/// embedded XML documentation). Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class DocumentationE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.
    private const string Ruta = "componentes/botones";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Copy_PutsCodeOnClipboardAndAnnouncesIt(string query)
    {
        await using var sesion = await AbrirAsync($"{Ruta}?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var bloque = sesion.Pagina.Locator(".bloque-de-codigo").First;
        var codigo = await bloque.Locator("code").InnerTextAsync();

        // The first block is under the fixed top bar: a DOM click, like the keyboard one.
        await bloque.Locator("button").EvaluateAsync("b => b.click()");

        await Assertions.Expect(bloque.Locator("[role=status]")).ToHaveTextAsync("Código copiado al portapapeles.");
        Assert.Equal(codigo, await sesion.Pagina.EvaluateAsync<string>("navigator.clipboard.readText()"));
        // The confirmation disappears by itself.
        await Assertions.Expect(bloque.Locator("[role=status]")).ToHaveTextAsync("", new() { Timeout = 5_000 });
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Copy_StaticSsr_IsDisabled()
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=ssr");

        await Assertions.Expect(sesion.Pagina.Locator(".bloque-de-codigo button").First).ToBeDisabledAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task ParameterTable_InWebAssembly_WithTypesValuesAndDescriptions()
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=wasm&prerender=false");
        await EsperarInteractivoAsync(sesion.Pagina); // Without prerendering, the table does not exist until WebAssembly starts.
        var tabla = sesion.Pagina.Locator("section[aria-labelledby=parametros-button]");
        var href = tabla.Locator("tbody tr").Filter(new() { Has = sesion.Pagina.Locator("th code", new() { HasTextString = "Href" }) }).First;

        await Assertions.Expect(href.Locator("td").Nth(0)).ToHaveTextAsync("string?");
        await Assertions.Expect(href.Locator("td").Nth(2)).ToContainTextAsync("link");
        var color = tabla.Locator("tbody tr").Filter(new() { Has = sesion.Pagina.Locator("th code", new() { HasTextString = "Color" }) }).First;
        await Assertions.Expect(color.Locator("td").Nth(1)).ToHaveTextAsync("Color.Primary");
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
            Permissions = ["clipboard-read", "clipboard-write"],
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
