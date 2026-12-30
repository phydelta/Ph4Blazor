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

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task InteractivePanel_Keyboard_ReachesControlsAndEscapeReturnsFocus(string query)
    {
        await using var sesion = await AbrirAsync($"{Ruta}?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var cita = pagina.Locator("a.cita[data-p4b-preview=evans2003]");
        var siguiente = pagina.Locator("a.cita[data-p4b-preview=fowler2002]");
        var panel = pagina.Locator("[data-p4b-link-preview-panel]");
        var boton = panel.GetByRole(AriaRole.Button, new() { Name = "Abrir al lado" });
        var enlace = panel.GetByRole(AriaRole.Link, new() { Name = "Ir a la referencia" });

        await EnfocarAsync(cita, panel);
        await Assertions.Expect(panel).ToHaveAttributeAsync("role", "dialog");
        await Assertions.Expect(panel).ToHaveAttributeAsync("aria-label", "Cita");
        await Assertions.Expect(cita).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(cita).ToHaveAttributeAsync("aria-controls", (await panel.GetAttributeAsync("id"))!);
        await Assertions.Expect(cita).Not.ToHaveAttributeAsync("aria-describedby", new System.Text.RegularExpressions.Regex(".*"));

        // Tab enters the panel, Shift+Tab goes back to the link and Escape closes and returns the focus.
        await pagina.Keyboard.PressAsync("Tab");
        await Assertions.Expect(boton).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Shift+Tab");
        await Assertions.Expect(cita).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Tab");
        await pagina.Keyboard.PressAsync("Tab");
        await Assertions.Expect(enlace).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        await Assertions.Expect(cita).ToBeFocusedAsync();
        await Assertions.Expect(cita).Not.ToHaveAttributeAsync("aria-expanded", "true");

        // The button works with the keyboard; closing from .NET also returns the focus to the link.
        await EnfocarAsync(cita, panel);
        await pagina.Keyboard.PressAsync("Tab");
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(pagina.GetByText("Abierta al lado: evans2003")).ToBeVisibleAsync();
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        await Assertions.Expect(cita).ToBeFocusedAsync();

        // Tab on the last control goes on to what follows the link.
        await EnfocarAsync(cita, panel);
        await pagina.Keyboard.PressAsync("Tab");
        await pagina.Keyboard.PressAsync("Tab");
        await pagina.Keyboard.PressAsync("Tab");
        await Assertions.Expect(siguiente).ToBeFocusedAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task InteractivePanel_LastLinkOfContainer_TabDoesNotGetTrapped()
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=server");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var panel = pagina.Locator("[data-p4b-link-preview-panel]");
        var ultimo = pagina.Locator("a:not(.cita)[data-p4b-preview=evans2003]");

        // In the DOM, what follows this link is the panel itself.
        await EnfocarAsync(ultimo, panel);
        for (var i = 0; i < 3; i++)
        {
            await pagina.Keyboard.PressAsync("Tab");
        }

        await Assertions.Expect(panel).ToHaveCountAsync(0);
        await Assertions.Expect(ultimo).Not.ToBeFocusedAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Touch_TapSelector_OpensWithoutNavigatingAndClosesOutside(string query)
    {
        await using var sesion = await AbrirAsync($"{Ruta}?{query}", tactil: true);
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var url = pagina.Url;
        var cita = pagina.Locator("a.cita[data-p4b-preview=evans2003]");
        var panel = pagina.Locator("[data-p4b-link-preview-panel]");
        await EsperarModuloAsync(pagina);

        // The tap opens the preview and it stays open; a tap on its text does not close it.
        await cita.TapAsync();
        await Assertions.Expect(panel).ToContainTextAsync("Domain-Driven Design");
        await pagina.WaitForTimeoutAsync(600);
        await panel.GetByText("Domain-Driven Design").TapAsync();
        await pagina.WaitForTimeoutAsync(600);
        await Assertions.Expect(panel).ToBeVisibleAsync();
        Assert.Equal(url, pagina.Url);

        // Another citation replaces it, and a tap outside closes it.
        await pagina.Locator("a.cita[data-p4b-preview=fowler2002]").TapAsync();
        await Assertions.Expect(panel).ToContainTextAsync("Enterprise Application");
        await pagina.Locator("h1").TapAsync();
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        Assert.Equal(url, pagina.Url);

        // The buttons of the panel work with a tap.
        await cita.TapAsync();
        await panel.GetByRole(AriaRole.Button, new() { Name = "Abrir al lado" }).TapAsync();
        await Assertions.Expect(pagina.GetByText("Abierta al lado: evans2003")).ToBeVisibleAsync();
        await Assertions.Expect(panel).ToHaveCountAsync(0);

        // With the preview open, a second tap follows the link.
        await cita.TapAsync();
        await Assertions.Expect(panel).ToBeVisibleAsync();
        await Assertions.Expect(panel).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await cita.TapAsync();
        await Assertions.Expect(pagina).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/iconos"));
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("a:not(.cita)[data-p4b-preview=evans2003]")] // not in TapSelector
    [InlineData("a.cita[data-p4b-preview=sin-datos]")] // nothing to show
    public async Task Touch_LinkWithoutTapPreview_IsFollowed(string selector)
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=server", tactil: true);
        await EsperarInteractivoAsync(sesion.Pagina);
        await EsperarModuloAsync(sesion.Pagina);

        await sesion.Pagina.Locator(selector).TapAsync();

        await Assertions.Expect(sesion.Pagina).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/iconos"));
        sesion.SinErroresDeConsola();
    }

    // The module on its own, inside a focusable ancestor (such as a modal) and with a panel that is not interactive.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Touch_Module_InsideFocusableAncestor(bool conContenido)
    {
        await using var sesion = await AbrirAsync($"{Ruta}?modo=ssr", tactil: true);
        var pagina = sesion.Pagina;
        await pagina.EvaluateAsync("""
            async conContenido => {
              const { create } = await import(new URL('_content/Phydelta.Ph4Blazor/Components/LinkPreview/LinkPreview.razor.js', document.baseURI).href);
              document.body.innerHTML = `<div tabindex="-1"><h1>Outside</h1><div id="host"><a id="link" href="#followed" data-p4b-preview="x">Link</a></div>
                <div id="panel" style="position: fixed">Panel text</div></div>`;
              const panel = document.getElementById('panel');
              window.calls = [];
              const handle = create(document.getElementById('host'), {
                invokeMethodAsync: async (method, ...args) => {
                  window.calls.push(method);
                  if (conContenido && method === 'OnLinkPreviewRequested') {
                    await handle.show(args[1], panel);
                    panel.dataset.shown = '';
                  }
                },
              }, { tapSelector: 'a', openDelay: 400, closeDelay: 50 });
            }
            """, conContenido);
        var enlace = pagina.Locator("#link");
        var cerrada = "() => window.calls.includes('OnLinkPreviewClosed')";

        await enlace.TapAsync();
        Assert.DoesNotContain("#followed", pagina.Url, StringComparison.Ordinal);
        if (conContenido)
        {
            // Tapping the text of the panel focuses the ancestor: it stays open, and a tap outside still closes it.
            await pagina.Locator("#panel[data-shown]").TapAsync();
            await pagina.WaitForTimeoutAsync(400);
            Assert.False(await pagina.EvaluateAsync<bool>(cerrada));
            await pagina.Locator("h1").TapAsync();
            await pagina.WaitForFunctionAsync(cerrada);
        }
        else
        {
            // The content never arrives: the second tap follows the link.
            await enlace.TapAsync();
            await Assertions.Expect(pagina).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("#followed$"));
        }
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

    // As PasarPorAsync, with the keyboard focus.
    private static async Task EnfocarAsync(ILocator enlace, ILocator panel)
    {
        for (var intento = 0; ; intento++)
        {
            await enlace.BlurAsync();
            await enlace.FocusAsync();
            try
            {
                await Assertions.Expect(panel).ToHaveClassAsync(
                    new System.Text.RegularExpressions.Regex(@"\bshow\b"), new() { Timeout = 5_000 });
                return;
            }
            catch (PlaywrightException) when (intento < 5)
            {
                // The module was not connected yet: another attempt.
            }
        }
    }

    // A tap before the module connects follows the link: it waits until focusing a link opens its preview, and closes it.
    private static async Task EsperarModuloAsync(IPage pagina)
    {
        var cita = pagina.Locator("a.cita[data-p4b-preview=evans2003]");
        var panel = pagina.Locator("[data-p4b-link-preview-panel]");
        await EnfocarAsync(cita, panel);
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(panel).ToHaveCountAsync(0);
        await cita.BlurAsync();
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
