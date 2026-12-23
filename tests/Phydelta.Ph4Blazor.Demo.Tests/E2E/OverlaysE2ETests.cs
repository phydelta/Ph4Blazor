using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Modal, Offcanvas and Toast in a real browser (issue #17), on Server and WebAssembly (with and without prerender): opening and
/// closing with animation, Escape, backdrop, focus trapped and returned, stacking, <c>ModalService</c>, auto-close of the
/// notifications, degradation in Static SSR and console without errors. Skipped if there is no browser (see
/// <see cref="NavegadorFixture"/>).
/// </summary>
public sealed partial class OverlaysE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    public static TheoryData<string> ModosInteractivos => new()
    {
        "modo=server",
        "modo=server&prerender=false",
        "modo=wasm",
        "modo=wasm&prerender=false",
    };

    [GeneratedRegex(@"\bshow\b")]
    private static partial Regex ClaseShow();

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Modal_InteractiveMode_OpensTrapsFocusAndClosesWithEscapeAndBackdrop(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/modales?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var boton = pagina.Locator("#abrir-basico");
        var modal = pagina.Locator("#modal-basico");

        // Opens with the animation (fade → show), with backdrop, ARIA, locked scroll and focus inside.
        await boton.ClickAsync();
        await Assertions.Expect(modal).ToHaveClassAsync(ClaseShow());
        await Assertions.Expect(modal).ToBeVisibleAsync();
        await Assertions.Expect(modal).ToHaveAttributeAsync("aria-modal", "true");
        await Assertions.Expect(modal).ToHaveAttributeAsync("role", "dialog");
        var titulo = await modal.Locator(".modal-title").GetAttributeAsync("id");
        await Assertions.Expect(modal).ToHaveAttributeAsync("aria-labelledby", titulo!);
        await Assertions.Expect(pagina.Locator(".modal-backdrop.show")).ToHaveCountAsync(1);
        await Assertions.Expect(pagina.Locator("body")).ToHaveCSSAsync("overflow", "hidden");
        await EsperarFocoDentroAsync(pagina, "#modal-basico");

        // Tab and Shift+Tab do not leave the modal.
        for (var i = 0; i < 5; i++)
        {
            await pagina.Keyboard.PressAsync("Tab");
            Assert.True(await FocoDentroAsync(pagina, "#modal-basico"), "El foco ha salido del modal con Tab.");
        }
        await pagina.Keyboard.PressAsync("Shift+Tab");
        Assert.True(await FocoDentroAsync(pagina, "#modal-basico"), "El foco ha salido del modal con Mayús+Tab.");

        // Escape: it closes, leaves the DOM and focus returns to the button.
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(modal).ToHaveCountAsync(0);
        await Assertions.Expect(pagina.Locator(".modal-backdrop")).ToHaveCountAsync(0);
        await Assertions.Expect(boton).ToBeFocusedAsync();
        await Assertions.Expect(pagina.Locator("body")).Not.ToHaveCSSAsync("overflow", "hidden");

        // Click on the backdrop (the .modal around the dialog): it closes.
        await boton.ClickAsync();
        await Assertions.Expect(modal).ToHaveClassAsync(ClaseShow());
        await modal.ClickAsync(new() { Position = new() { X = 5, Y = 5 } });
        await Assertions.Expect(modal).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Modal_StaticBackdrop_ClosesWithEscapeNotOutsideClick(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/modales?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var modal = sesion.Pagina.Locator("#modal-estatico");

        await sesion.Pagina.Locator("#abrir-estatico").ClickAsync();
        await Assertions.Expect(modal).ToHaveClassAsync(ClaseShow());
        await EsperarFocoDentroAsync(sesion.Pagina, "#modal-estatico");
        await modal.ClickAsync(new() { Position = new() { X = 5, Y = 5 } });

        await Assertions.Expect(modal).ToHaveClassAsync(new Regex(@"\bmodal-static\b"));
        await Assertions.Expect(modal).Not.ToHaveClassAsync(new Regex(@"\bmodal-static\b"));
        await Assertions.Expect(modal).ToBeVisibleAsync();
        await sesion.Pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(modal).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Modal_Stacked_EscapeClosesOnlyTopAndFocusReturnsToFirst(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/modales?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var primero = pagina.Locator("#modal-primero");
        var segundo = pagina.Locator("#modal-segundo");

        await pagina.Locator("#abrir-primero").ClickAsync();
        await Assertions.Expect(primero).ToHaveClassAsync(ClaseShow());
        await pagina.Locator("#abrir-segundo").ClickAsync();
        await Assertions.Expect(segundo).ToHaveClassAsync(ClaseShow());
        await EsperarFocoDentroAsync(pagina, "#modal-segundo");
        Assert.True(int.Parse(await segundo.EvaluateAsync<string>("e => getComputedStyle(e).zIndex"), System.Globalization.CultureInfo.InvariantCulture)
            > int.Parse(await primero.EvaluateAsync<string>("e => getComputedStyle(e).zIndex"), System.Globalization.CultureInfo.InvariantCulture));

        await pagina.Keyboard.PressAsync("Escape");

        await Assertions.Expect(segundo).ToHaveCountAsync(0);
        await Assertions.Expect(primero).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator("#abrir-segundo")).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(primero).ToHaveCountAsync(0);
        await Assertions.Expect(pagina.Locator("#abrir-primero")).ToBeFocusedAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task ModalService_InteractiveMode_OpensComponentAndReturnsResult(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/modales?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;

        await pagina.Locator("#abrir-servicio").ClickAsync();
        var modal = pagina.Locator(".modal.show");
        await Assertions.Expect(modal.Locator(".modal-title")).ToHaveTextAsync("Borrar fichero");
        await Assertions.Expect(modal).ToContainTextAsync("informe.pdf");
        await pagina.Locator("#confirmar-borrado").ClickAsync();

        await Assertions.Expect(pagina.Locator("#resultado-modal")).ToHaveTextAsync("Borrado (informe.pdf)");
        await Assertions.Expect(pagina.Locator(".modal")).ToHaveCountAsync(0);

        // With the X: cancelled.
        await pagina.Locator("#abrir-servicio").ClickAsync();
        await pagina.Locator(".modal.show .btn-close").ClickAsync();
        await Assertions.Expect(pagina.Locator("#resultado-modal")).ToHaveTextAsync("Cancelado");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Modal_StaticSsr_ButtonsDisabledAndServerModalWithCloseLink()
    {
        await using var sesion = await AbrirAsync("componentes/modales?modo=ssr");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-renderer", "Static");
        await Assertions.Expect(pagina.Locator("#abrir-basico")).ToBeDisabledAsync();
        await Assertions.Expect(pagina.Locator(".modal")).ToHaveCountAsync(0);

        await pagina.Locator("a[href*='modal=abierto']").ClickAsync();
        var modal = pagina.Locator("#modal-ssr");
        await Assertions.Expect(modal).ToBeVisibleAsync();
        await Assertions.Expect(modal.Locator("button.btn-close")).ToHaveCountAsync(0);
        await modal.Locator("a.btn-close").ClickAsync();

        await Assertions.Expect(pagina.Locator("#modal-ssr")).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Offcanvas_InteractiveMode_OpensWithBackdropAndClosesWithEscapeAndBackdrop(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/offcanvas?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var boton = pagina.Locator("#abrir-offcanvas");
        var panel = pagina.Locator("#offcanvas-ejemplo");
        await Assertions.Expect(panel).ToBeHiddenAsync();

        await boton.ClickAsync();
        await Assertions.Expect(panel).ToHaveClassAsync(new Regex(@"\bshow\b(?!.*\bshowing\b)"));
        await Assertions.Expect(panel).ToBeVisibleAsync();
        await Assertions.Expect(panel).ToHaveAttributeAsync("role", "dialog");
        await Assertions.Expect(pagina.Locator(".offcanvas-backdrop.show")).ToHaveCountAsync(1);
        await EsperarFocoDentroAsync(pagina, "#offcanvas-ejemplo");

        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(panel).ToBeHiddenAsync();
        await Assertions.Expect(panel).Not.ToHaveAttributeAsync("role", "dialog");
        await Assertions.Expect(pagina.Locator(".offcanvas-backdrop")).ToHaveCountAsync(0);
        await Assertions.Expect(boton).ToBeFocusedAsync();

        await boton.ClickAsync();
        await Assertions.Expect(pagina.Locator(".offcanvas-backdrop.show")).ToHaveCountAsync(1);
        await pagina.Locator(".offcanvas-backdrop").ClickAsync(new() { Position = new() { X = 600, Y = 300 } });
        await Assertions.Expect(panel).ToBeHiddenAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task OffcanvasContent_InteractiveMode_ScrollsWithShowAndBackdropClosesIt(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/offcanvas?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var panel = pagina.Locator("#offcanvas-filtros");

        await pagina.Locator("#abrir-filtros").ClickAsync();
        await Assertions.Expect(panel).ToHaveClassAsync(ClaseShow());
        await Assertions.Expect(pagina.Locator("#offcanvas-filtros ~ [class*='offcanvas-backdrop']")).ToHaveCSSAsync("position", "fixed");

        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(panel).Not.ToHaveClassAsync(ClaseShow());
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Offcanvas_StaticSsr_DisabledButtonAndLinkOpeningFromServer()
    {
        await using var sesion = await AbrirAsync("componentes/offcanvas?modo=ssr");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator("#abrir-offcanvas")).ToBeDisabledAsync();
        await Assertions.Expect(pagina.Locator("#offcanvas-ejemplo")).ToBeHiddenAsync();

        await pagina.Locator("a.btn", new() { HasText = "Enlace con href" }).ClickAsync();

        await Assertions.Expect(pagina.Locator("#offcanvas-ejemplo")).ToBeVisibleAsync();
        await pagina.Locator("#offcanvas-ejemplo a.btn-close").ClickAsync();
        await Assertions.Expect(pagina.Locator("#offcanvas-ejemplo")).ToBeHiddenAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Toast_InteractiveMode_AppearsAndHidesItself(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/toasts?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var toast = pagina.Locator("#liveToast");
        await Assertions.Expect(toast).ToHaveCountAsync(0);

        await pagina.Locator("#liveToastBtn").ClickAsync();
        await Assertions.Expect(toast).ToBeVisibleAsync();
        await Assertions.Expect(toast).ToHaveAttributeAsync("role", "alert");
        await Assertions.Expect(toast).Not.ToHaveClassAsync(new Regex(@"\bshowing\b"));

        // Auto-close after 5 s (default Delay).
        await Assertions.Expect(toast).ToHaveCountAsync(0, new() { Timeout = 15_000 });
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task ToastService_InteractiveMode_StacksNotificationsAndCrossClosesThem(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/toasts?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var lanzadas = pagina.Locator(".toast-container.position-fixed.bottom-0.end-0 .toast");

        await pagina.Locator("#lanzar-toast").ClickAsync();
        await pagina.Locator("#lanzar-toast").ClickAsync();
        await Assertions.Expect(lanzadas).ToHaveCountAsync(2);
        await Assertions.Expect(lanzadas.First).ToContainTextAsync("Notificación número 1.");
        await Assertions.Expect(lanzadas.First).ToHaveAttributeAsync("role", "status");

        await lanzadas.First.Locator(".btn-close").ClickAsync();
        await Assertions.Expect(lanzadas).ToHaveCountAsync(1);
        await Assertions.Expect(lanzadas.First).ToContainTextAsync("Notificación número 2.");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Toast_StaticSsr_StaticOnesVisibleWithoutCrossesOrActiveButtons()
    {
        await using var sesion = await AbrirAsync("componentes/toasts?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator(".toast.show").First).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator(".toast .btn-close")).ToHaveCountAsync(0);
        await Assertions.Expect(pagina.Locator("#liveToastBtn")).ToBeDisabledAsync();
        await Assertions.Expect(pagina.Locator("#lanzar-toast")).ToBeDisabledAsync();
        sesion.SinErroresDeConsola();
    }

    private static Task<bool> FocoDentroAsync(IPage pagina, string selector) =>
        pagina.EvaluateAsync<bool>("s => !!document.querySelector(s)?.contains(document.activeElement)", selector);

    private static async Task EsperarFocoDentroAsync(IPage pagina, string selector) =>
        await pagina.WaitForFunctionAsync("s => !!document.querySelector(s)?.contains(document.activeElement)", selector);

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
