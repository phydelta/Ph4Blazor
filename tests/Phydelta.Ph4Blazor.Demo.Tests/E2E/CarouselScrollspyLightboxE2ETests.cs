using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Carousel, Scrollspy and Lightbox in a real browser (issue #18), on Server and WebAssembly (with and without prerender):
/// controls, indicators, keyboard and carousel pause; the active scrollspy section when scrolling (window and
/// container); opening, navigating and closing the gallery; degradation in Static SSR and console without errors. Skipped if there is no
/// browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed partial class CarouselScrollspyLightboxE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    public static TheoryData<string> ModosInteractivos => new()
    {
        "modo=server",
        "modo=server&prerender=false",
        "modo=wasm",
        "modo=wasm&prerender=false",
    };

    [GeneratedRegex(@"\bactive\b")]
    private static partial Regex ClaseActive();

    [GeneratedRegex(@"\bshow\b")]
    private static partial Regex ClaseShow();

    // -----------------------------------------------------------------------------------------------------
    // Carousel
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Carousel_InteractiveMode_SlidesWithControlsIndicatorsAndKeyboard(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/carrusel?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var carrusel = pagina.Locator("#carouselExampleCaptions");
        var diapositivas = carrusel.Locator(".carousel-item");
        var indicadores = carrusel.Locator(".carousel-indicators > button");

        await Assertions.Expect(carrusel).ToHaveAttributeAsync("role", "region");
        await Assertions.Expect(carrusel).ToHaveAttributeAsync("aria-roledescription", "carrusel");
        await Assertions.Expect(diapositivas.Nth(0)).ToHaveAttributeAsync("aria-roledescription", "diapositiva");
        await Assertions.Expect(diapositivas.Nth(0)).ToHaveAttributeAsync("aria-label", "1 de 3");
        await Assertions.Expect(diapositivas.Nth(0)).ToHaveClassAsync(ClaseActive());

        // Next: the animation ends with a single active slide, the second one, and its indicator marked.
        await carrusel.Locator(".carousel-control-next").ClickAsync();
        await Assertions.Expect(diapositivas.Nth(1)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(carrusel.Locator(".carousel-item.active")).ToHaveCountAsync(1);
        await Assertions.Expect(indicadores.Nth(1)).ToHaveAttributeAsync("aria-current", "true");

        // Left arrow with focus inside (on the control): goes back to the first.
        await pagina.Keyboard.PressAsync("ArrowLeft");
        await Assertions.Expect(diapositivas.Nth(0)).ToHaveClassAsync("carousel-item active");

        // Left arrow again: wraps around to the last one.
        await pagina.Keyboard.PressAsync("ArrowLeft");
        await Assertions.Expect(diapositivas.Nth(2)).ToHaveClassAsync("carousel-item active");

        // Indicator: jumps to the one pressed.
        await indicadores.Nth(1).ClickAsync();
        await Assertions.Expect(diapositivas.Nth(1)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(carrusel.Locator(".carousel-item.active")).ToHaveCountAsync(1);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Carousel_Bound_UpdatesIndexAndDoesNotLoopWithoutWrap(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/carrusel?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var carrusel = pagina.Locator("#carrusel-enlazado");

        var diapositivas = carrusel.Locator(".carousel-item");
        var indice = pagina.Locator("#indice-carrusel");

        // Wrap="false": from the first one, "previous" does nothing.
        await carrusel.Locator(".carousel-control-prev").ClickAsync();
        await pagina.WaitForTimeoutAsync(900);
        await Assertions.Expect(diapositivas.Nth(0)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(indice).ToHaveTextAsync("Diapositiva 1 de 4 · pasos completados: 0");

        // @bind-ActiveIndex and OnSlid (when the animation ends).
        await carrusel.Locator(".carousel-control-next").ClickAsync();
        await Assertions.Expect(indice).ToHaveTextAsync("Diapositiva 2 de 4 · pasos completados: 1");
        await pagina.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(diapositivas.Nth(2)).ToHaveClassAsync("carousel-item active");
        await pagina.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(diapositivas.Nth(3)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(indice).ToHaveTextAsync("Diapositiva 4 de 4 · pasos completados: 3");

        // On the last one, "next" does not wrap either; the outside buttons go to any slide.
        await pagina.Keyboard.PressAsync("ArrowRight");
        await pagina.WaitForTimeoutAsync(900);
        await Assertions.Expect(diapositivas.Nth(3)).ToHaveClassAsync("carousel-item active");
        await pagina.GetByRole(AriaRole.Button, new() { Name = "2", Exact = true }).ClickAsync();
        await Assertions.Expect(diapositivas.Nth(1)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(indice).ToHaveTextAsync("Diapositiva 2 de 4 · pasos completados: 4");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task Carousel_AutoPlay_AdvancesAndPausesWithButton(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/carrusel?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var carrusel = pagina.Locator("#carouselExampleControls");
        var pausa = carrusel.Locator(".p4b-carousel-pause");

        await Assertions.Expect(pausa).ToHaveAttributeAsync("aria-label", "Pausar el carrusel");
        await Assertions.Expect(carrusel.Locator(".carousel-inner")).ToHaveAttributeAsync("aria-live", "off");
        // Without pointer or focus inside, it advances by itself after 5 s.
        await pagina.Mouse.MoveAsync(0, 0);
        await Assertions.Expect(carrusel.Locator(".carousel-item").Nth(1)).ToHaveClassAsync("carousel-item active", new() { Timeout = 15_000 });

        await pausa.ClickAsync();
        await Assertions.Expect(pausa).ToHaveAttributeAsync("aria-label", "Reanudar el carrusel");
        await Assertions.Expect(carrusel.Locator(".carousel-inner")).ToHaveAttributeAsync("aria-live", "polite");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Carousel_StaticSsr_FirstSlideWithoutControlsAndIndicatorsDisabled()
    {
        await using var sesion = await AbrirAsync("componentes/carrusel?modo=ssr");
        var carrusel = sesion.Pagina.Locator("#carouselExampleControls");

        await Assertions.Expect(carrusel.Locator(".carousel-item").Nth(0)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(carrusel.Locator(".carousel-control-next")).ToHaveCountAsync(0);
        await Assertions.Expect(carrusel.Locator(".p4b-carousel-pause")).ToHaveCountAsync(0);
        await Assertions.Expect(carrusel.Locator(".carousel-indicators > button").Nth(1)).ToBeDisabledAsync();
        sesion.SinErroresDeConsola();
    }

    // -----------------------------------------------------------------------------------------------------
    // Scrollspy
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Scrollspy_InteractiveMode_MarksLinkOfVisibleSection(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/scrollspy?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var enlace = (string seccion) => pagina.Locator($"#v-pills a[href$='#v-pills-{seccion}']");
        // The web font changes the text height on load: scrolling earlier would move the section under the line.
        await pagina.EvaluateAsync("() => document.fonts.ready.then(() => new Promise(r => requestAnimationFrame(() => r())))");

        await pagina.Locator("#v-pills-messages").EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
        await Assertions.Expect(enlace("messages")).ToHaveClassAsync(ClaseActive());
        await Assertions.Expect(enlace("messages")).ToHaveAttributeAsync("aria-current", "true");
        await Assertions.Expect(pagina.Locator("#v-pills a.active")).ToHaveCountAsync(1);
        await Assertions.Expect(pagina.Locator("#seccion-activa")).ToHaveTextAsync("v-pills-messages");

        // Click on a link (smooth scrolling): reaches its section and it is marked.
        await enlace("profile").ClickAsync();
        await Assertions.Expect(enlace("profile")).ToHaveClassAsync(ClaseActive());
        await Assertions.Expect(enlace("messages")).Not.ToHaveClassAsync(ClaseActive());

        // Own container with ListGroup.
        await pagina.Locator("#list-item-3").EvaluateAsync("e => e.scrollIntoView({ block: 'start' })");
        await Assertions.Expect(pagina.Locator("#lista-scrollspy a[href$='#list-item-3']")).ToHaveClassAsync(ClaseActive());
        await Assertions.Expect(pagina.Locator("#lista-scrollspy a.active")).ToHaveCountAsync(1);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Scrollspy_StaticSsr_LinksAreAnchorsToTheirSection()
    {
        await using var sesion = await AbrirAsync("componentes/scrollspy?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator("#v-pills a.active")).ToHaveCountAsync(0);
        await pagina.Locator("#v-pills a[href$='#v-pills-settings']").ClickAsync();
        await Assertions.Expect(pagina).ToHaveURLAsync(new Regex("#v-pills-settings$"));
        // Scrolling may be smooth (the theme's scroll-behavior): wait until the section is in view.
        await pagina.WaitForFunctionAsync(
            "() => { const r = document.getElementById('v-pills-settings').getBoundingClientRect(); return r.top >= 0 && r.top < window.innerHeight; }");
        sesion.SinErroresDeConsola();
    }

    // -----------------------------------------------------------------------------------------------------
    // Lightbox
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Lightbox_InteractiveMode_OpensNavigatesAndClosesWithEscape(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/lightbox?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var miniatura = pagina.Locator("#galeria-rejilla > a").Nth(1);
        var modal = pagina.Locator("#galeria-rejilla-modal");

        await Assertions.Expect(miniatura).ToHaveAttributeAsync("aria-haspopup", "dialog");
        await miniatura.ClickAsync();
        await Assertions.Expect(modal).ToHaveClassAsync(ClaseShow());
        await Assertions.Expect(modal).ToHaveAttributeAsync("role", "dialog");
        await Assertions.Expect(modal.Locator(".modal-title")).ToHaveTextAsync("Galería de ejemplo: 2 / 8");
        await Assertions.Expect(modal.Locator(".carousel-item.active img")).ToHaveAttributeAsync("alt", "Árbol junto al lago");
        await pagina.WaitForFunctionAsync("() => !!document.querySelector('#galeria-rejilla-modal')?.contains(document.activeElement)");
        Assert.Equal("/componentes/lightbox", new Uri(pagina.Url).AbsolutePath);

        // Keyboard arrows and the next control.
        await pagina.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(modal.Locator(".modal-title")).ToHaveTextAsync("Galería de ejemplo: 3 / 8");
        // As in Bootstrap, it does not accept another step while it is moving: wait for the end of the transition.
        await Assertions.Expect(modal.Locator(".carousel-item").Nth(2)).ToHaveClassAsync("carousel-item active");
        await Assertions.Expect(modal.Locator(".carousel-item.active")).ToHaveCountAsync(1);
        await modal.Locator(".carousel-control-next").ClickAsync();
        await Assertions.Expect(modal.Locator(".modal-title")).ToHaveTextAsync("Galería de ejemplo: 4 / 8");
        await Assertions.Expect(modal.Locator(".carousel-item.active img")).ToHaveAttributeAsync("alt", "Ciudad de noche");
        await Assertions.Expect(modal.Locator(".carousel-item.active p")).ToHaveTextAsync("Ciudad de noche");

        // Escape: it closes and focus returns to the thumbnail.
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(modal).ToHaveCountAsync(0);
        await Assertions.Expect(miniatura).ToBeFocusedAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Lightbox_StaticSsr_ThumbnailIsLinkToImage()
    {
        await using var sesion = await AbrirAsync("componentes/lightbox?modo=ssr");
        var pagina = sesion.Pagina;
        var miniatura = pagina.Locator("#galeria-rejilla > a").Nth(0);

        await Assertions.Expect(miniatura).ToHaveAttributeAsync("href", "img/ejemplos/galeria-1.svg");
        await Assertions.Expect(miniatura).Not.ToHaveAttributeAsync("aria-haspopup", "dialog");
        await Assertions.Expect(pagina.Locator(".modal")).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();

        await miniatura.ClickAsync();
        await Assertions.Expect(pagina).ToHaveURLAsync(new Regex("img/ejemplos/galeria-1\\.svg$"));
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
