using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Languages in a browser. The whole demo (#81) is shown in the browser's language or in the one of the top bar's selector
/// in all modes. In <c>/localizacion</c> (#74) the ES/EN switch also changes the content of the
/// page (inside <c>Ph4Culture</c>) in Static SSR (links) and in each interactive mode (without reloading), and the rest of
/// the demo stays in its language. In WebAssembly it also checks that the texts of the other language are loaded (satellite
/// assemblies). Skipped if there is no browser (see
/// <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class LocalizationE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    public static TheoryData<string> Modos =>
        ["modo=ssr", "modo=server", "modo=wasm", "modo=wasm&prerender=false", "modo=auto"];

    [Theory]
    [MemberData(nameof(Modos))]
    public async Task Switch_ChangesOnlyExamplesAndBack(string query)
    {
        var interactivo = query != "modo=ssr";
        await using var sesion = await AbrirAsync("es-ES", $"localizacion?{query}");
        var pagina = sesion.Pagina;
        if (interactivo)
        {
            await EsperarInteractivoAsync(pagina);
        }
        var ejemplos = pagina.Locator("#ejemplos-localizados");
        await Assertions.Expect(ejemplos).ToHaveAttributeAsync("data-cultura", "es");
        await Assertions.Expect(ejemplos.Locator("[role=status] .visually-hidden").First).ToHaveTextAsync("Cargando...");
        await Assertions.Expect(ejemplos.Locator("h1")).ToHaveTextAsync("Iniciar sesión");
        await Assertions.Expect(pagina.Locator("#idioma-etiqueta")).ToHaveTextAsync("Idioma de la página:");
        await Assertions.Expect(pagina.Locator("#sin-leer")).ToHaveTextAsync("4 notificaciones sin leer");

        await pagina.Locator("a[data-idioma='en']").ClickAsync();

        await Assertions.Expect(ejemplos).ToHaveAttributeAsync("data-cultura", "en");
        await Assertions.Expect(pagina).ToHaveURLAsync(new Regex($"localizacion\\?{Regex.Escape(query)}&idioma=en$"));
        await Assertions.Expect(ejemplos.Locator("[role=status] .visually-hidden").First).ToHaveTextAsync("Loading...");
        await Assertions.Expect(ejemplos.Locator("h1")).ToHaveTextAsync("Sign in");
        await Assertions.Expect(ejemplos.Locator("nav[aria-label='Pagination']")).ToHaveCountAsync(1);
        await Assertions.Expect(ejemplos.Locator(".notification-dropdown-menu")).ToContainTextAsync("August 7, 2021");
        await Assertions.Expect(pagina.Locator("a[data-idioma='en']")).ToHaveAttributeAsync("aria-current", "true");
        // The page's own texts (Localizacion.resx, ADR-018), also in WebAssembly without reloading.
        await Assertions.Expect(pagina.Locator("#idioma-etiqueta")).ToHaveTextAsync("Page language:");
        await Assertions.Expect(pagina.Locator("#sin-leer")).ToHaveTextAsync("4 unread notifications");
        await Assertions.Expect(ejemplos.Locator(".notification-dropdown-menu")).ToContainTextAsync("Mentioned you in a comment.");

        // Outside Ph4Culture nothing changes: the document, the top bar and the column in Spanish.
        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("lang", "es");
        await Assertions.Expect(Campana(pagina)).ToHaveAttributeAsync("title", "Notificaciones");
        await Assertions.Expect(pagina.Locator("#columnas-es-en [data-cultura='es'] [role=status] .visually-hidden")).ToHaveTextAsync("Cargando...");
        await Assertions.Expect(pagina.Locator("#columnas-es-en [data-cultura='en'] [role=status] .visually-hidden")).ToHaveTextAsync("Loading...");
        if (interactivo)
        {
            // Without reloading: the same interactivity (the router repaints the page with the new ?idioma=).
            await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-interactivo", "true");
            await Assertions.Expect(ejemplos.Locator(".carousel")).ToHaveAttributeAsync("aria-roledescription", "carousel");
        }

        await pagina.Locator("a[data-idioma='es']").ClickAsync();
        await Assertions.Expect(ejemplos).ToHaveAttributeAsync("data-cultura", "es");
        await Assertions.Expect(ejemplos.Locator("h1")).ToHaveTextAsync("Iniciar sesión");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [MemberData(nameof(Modos))]
    public async Task SignInForm_InEnglish_ValidatesInEnglish(string query)
    {
        await using var sesion = await AbrirAsync("es-ES", $"localizacion?{query}&idioma=en");
        var pagina = sesion.Pagina;
        if (query != "modo=ssr")
        {
            await EsperarInteractivoAsync(pagina);
        }
        var formulario = pagina.Locator("#ejemplos-localizados form");

        // In Static SSR it is a POST to the same URL (with ?idioma=en): the server validates in English.
        await formulario.Locator("button[type=submit]").ClickAsync();

        await Assertions.Expect(formulario.Locator("#signin-localizacion-email-error")).ToHaveTextAsync("Enter your email.");
        await Assertions.Expect(formulario.Locator("#signin-localizacion-password-error")).ToHaveTextAsync("Enter your password.");
        await Assertions.Expect(Campana(pagina)).ToHaveAttributeAsync("title", "Notificaciones");
        sesion.SinErroresDeConsola();
    }

    public static TheoryData<string> ModosInteractivos =>
        ["modo=server", "modo=server&prerender=false", "modo=wasm", "modo=wasm&prerender=false", "modo=auto"];

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task BrowserInEnglish_DemoInEnglishAlsoInteractive(string query)
    {
        // The prerender language (Accept-Language) is the Server circuit's (session cookie) and WebAssembly's
        // (<html lang>): the texts the interactive mode renders come out in English, also without prerender (#81).
        await using var sesion = await AbrirAsync("en-US", $"componentes/botones?{query}");
        var pagina = sesion.Pagina;

        await EsperarInteractivoAsync(pagina);

        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("lang", "en");
        await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToContainTextAsync("Requested mode:");
        await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToContainTextAsync("(interactive)");
        await Assertions.Expect(Campana(pagina)).ToHaveAttributeAsync("title", "Notifications");
        await Assertions.Expect(pagina.Locator(".navbar-vertical a[href='componentes/botones']").First).ToContainTextAsync("Buttons");
        await Assertions.Expect(pagina.Locator(".notification-dropdown-menu").First).ToContainTextAsync("Mentioned you in a comment.");
        await Assertions.Expect(pagina.Locator(".notification-dropdown-menu").First).ToContainTextAsync("August 7, 2021");
        await Assertions.Expect(pagina.Locator("[data-idioma-demo='en']")).ToHaveAttributeAsync("aria-current", "true");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=ssr")]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto")]
    public async Task LanguageSelector_ChangesWholeDemoAndRemembersIt(string query)
    {
        var interactivo = query != "modo=ssr";
        await using var sesion = await AbrirAsync("en-US", $"componentes/botones?{query}");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("lang", "en");

        // Full reload (endpoint /demo/idioma/es), back to the same page and the same mode.
        await pagina.Locator("[data-idioma-demo='es']").ClickAsync();

        await Assertions.Expect(pagina).ToHaveURLAsync(new Regex($"componentes/botones\\?{Regex.Escape(query)}$"));
        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("lang", "es");
        if (interactivo)
        {
            await EsperarInteractivoAsync(pagina);
            await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToContainTextAsync("(interactivo)");
        }
        await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToContainTextAsync("Modo pedido:");
        await Assertions.Expect(Campana(pagina)).ToHaveAttributeAsync("title", "Notificaciones");
        await Assertions.Expect(pagina.Locator(".navbar-vertical a[href='componentes/botones']").First).ToContainTextAsync("Botones");
        await Assertions.Expect(pagina.Locator("[data-idioma-demo='es']")).ToHaveAttributeAsync("aria-current", "true");

        // The cookie takes precedence over the browser in later visits.
        await pagina.GotoAsync($"componentes/alertas?{query}");
        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("lang", "es");
        await Assertions.Expect(pagina.Locator("h1")).ToHaveTextAsync("Alertas");

        await pagina.Locator("[data-idioma-demo='en']").ClickAsync();
        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("lang", "en");
        await Assertions.Expect(pagina.Locator("h1")).ToHaveTextAsync("Alerts");
        sesion.SinErroresDeConsola();
    }

    private async Task<Sesion> AbrirAsync(string idioma, string ruta)
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");

        var contexto = await fixture.Navegador.NewContextAsync(new()
        {
            BaseURL = fixture.UrlBase.ToString(),
            ColorScheme = Microsoft.Playwright.ColorScheme.Light,
            Locale = idioma,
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

    /// <summary>The notifications bell of the top bar (its <c>title</c> is a text of the library).</summary>
    private static ILocator Campana(IPage pagina) => pagina.Locator(".navbar-top .nav-link[title^='Notif']");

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
