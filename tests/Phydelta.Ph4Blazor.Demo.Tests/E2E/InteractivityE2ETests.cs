using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Real interactivity in a browser (issue #60): events on Server, WebAssembly and Auto (with and without prerender),
/// degradation in Static SSR, mode change with the selector and the theme switch after enhanced navigation.
/// All of them also check that the console has no errors. Skipped if there is no browser (see
/// <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class InteractivityE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    public static TheoryData<string, string> ModosInteractivos => new()
    {
        { "modo=server", "Server" },
        { "modo=server&prerender=false", "Server" },
        { "modo=wasm", "WebAssembly" },
        { "modo=wasm&prerender=false", "WebAssembly" },
        { "modo=auto", "" },
        { "modo=auto&prerender=false", "" },
    };

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public async Task Interactivity_InteractiveMode_ButtonAddsAndRendererIsExpected(string query, string renderizador)
    {
        await using var sesion = await AbrirAsync($"guia/modos-de-render?{query}");

        var estado = await EsperarInteractivoAsync(sesion.Pagina);
        if (renderizador.Length > 0)
        {
            Assert.Equal(renderizador, await estado.GetAttributeAsync("data-renderer"));
        }
        else
        {
            Assert.Contains(await estado.GetAttributeAsync("data-renderer"), new[] { "Server", "WebAssembly" });
        }

        await sesion.Pagina.Locator("#sumar").ClickAsync();
        await Assertions.Expect(sesion.Pagina.Locator("#clics")).ToHaveTextAsync("Clics: 1");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Interactivity_StaticSsr_ButtonWithOnClickIsDisabled()
    {
        await using var sesion = await AbrirAsync("guia/modos-de-render?modo=ssr");

        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-renderer", "Static");
        await Assertions.Expect(sesion.Pagina.Locator("#sumar")).ToBeDisabledAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Alerts_InteractiveMode_CloseCrossDismissesAlert(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/alertas?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);

        var cerrar = sesion.Pagina.Locator("button.btn-close");
        var antes = await cerrar.CountAsync();
        Assert.True(antes > 0);
        await cerrar.First.ClickAsync();

        await Assertions.Expect(cerrar).ToHaveCountAsync(antes - 1);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Alerts_StaticSsr_NoDeadCrosses()
    {
        await using var sesion = await AbrirAsync("componentes/alertas?modo=ssr");

        await Assertions.Expect(sesion.Pagina.Locator("button.btn-close")).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Selector_FromServerToWebAssembly_ReloadsInNewMode()
    {
        await using var sesion = await AbrirAsync("demo/modo/server?volver=%2Fcomponentes%2Fbotones");
        await EsperarInteractivoAsync(sesion.Pagina);
        Assert.Equal("Server", await sesion.Pagina.Locator("#p4b-demo-render").GetAttributeAsync("data-renderer"));

        // From an interactive mode the router does not know /demo/modo/… and forces a reload.
        await sesion.Pagina.Locator("a[data-p4b-demo-modo='wasm']").ClickAsync();

        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-renderer", "WebAssembly", new() { Timeout = Espera });
        Assert.EndsWith("/componentes/botones", sesion.Pagina.Url, StringComparison.Ordinal);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task ThemeToggle_StaticSsrAfterEnhancedNavigation_KeepsSwitchingTheme()
    {
        await using var sesion = await AbrirAsync("demo/modo/ssr?volver=%2Fcomponentes");
        var html = sesion.Pagina.Locator("html");
        await Assertions.Expect(html).ToHaveAttributeAsync("data-bs-theme", "light");

        // Enhanced navigation (fetch + DOM merge), without a full reload.
        await sesion.Pagina.Locator("nav[aria-label='Principal'] a[href='tema']").ClickAsync();
        await Assertions.Expect(sesion.Pagina.Locator("h1")).ToHaveTextAsync("Tema y layout");
        await sesion.Pagina.Locator(".navbar-top button[role='switch']").ClickAsync();

        await Assertions.Expect(html).ToHaveAttributeAsync("data-bs-theme", "dark");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server&prerender=false")]
    [InlineData("modo=wasm&prerender=false")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto&prerender=false")]
    public async Task DemoTheme_InteractiveMode_UsesChosenEvenWithoutPrerender(string query)
    {
        await using var sesion = await AbrirAsync("demo/tema/Bootstrap?volver=%2Ftema%3F" + Uri.EscapeDataString(query));
        await EsperarInteractivoAsync(sesion.Pagina);

        await Assertions.Expect(sesion.Pagina.Locator("#tema-activo")).ToHaveTextAsync("Bootstrap");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    [InlineData("modo=auto")]
    public async Task ThemeState_InteractiveMode_RestoresSavedTheme(string query)
    {
        // theme-control stores "oscuro" in localStorage and in the cookie; the interactive ThemeToggle must reflect it.
        await using var sesion = await AbrirAsync($"guia/modos-de-render?theme-control=true&color-scheme=dark&{query}");
        await EsperarInteractivoAsync(sesion.Pagina);

        await Assertions.Expect(sesion.Pagina.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
        await Assertions.Expect(sesion.Pagina.Locator(".navbar-top button[role='switch']")).ToHaveAttributeAsync("aria-checked", "true");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Auto_SecondVisit_SwitchesFromServerToWebAssemblyKeepingTheme()
    {
        await using var sesion = await AbrirAsync("guia/modos-de-render?theme-control=true&color-scheme=dark&modo=auto");
        await EsperarInteractivoAsync(sesion.Pagina);
        var estado = sesion.Pagina.Locator("#p4b-demo-render");

        // Auto uses WebAssembly as soon as the runtime is downloaded (on the first visit, Server in the meantime).
        var renderizador = await estado.GetAttributeAsync("data-renderer");
        for (var intento = 0; renderizador != "WebAssembly" && intento < 20; intento++)
        {
            await Task.Delay(500, TestContext.Current.CancellationToken);
            await sesion.Pagina.GotoAsync("guia/modos-de-render?modo=auto");
            await EsperarInteractivoAsync(sesion.Pagina);
            renderizador = await estado.GetAttributeAsync("data-renderer");
        }

        Assert.Equal("WebAssembly", renderizador);
        await Assertions.Expect(sesion.Pagina.Locator(".navbar-top button[role='switch']")).ToHaveAttributeAsync("aria-checked", "true");
        await sesion.Pagina.Locator("#sumar").ClickAsync();
        await Assertions.Expect(sesion.Pagina.Locator("#clics")).ToHaveTextAsync("Clics: 1");
        sesion.SinErroresDeConsola();
    }

    // Collapse, Accordion and Tabs (#14).

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    [InlineData("modo=auto")]
    public async Task Collapse_InteractiveMode_OpensAnimatedAndEndsWithTransitionEnd(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/collapse?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var contenido = sesion.Pagina.Locator("#collapseExample");
        await Assertions.Expect(contenido).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"show"));

        await sesion.Pagina.Locator("button[aria-controls='collapseExample']").ClickAsync();

        // collapsing → collapse show when transitionend arrives (or the fallback timer): JS module and own event.
        await Assertions.Expect(contenido).ToHaveClassAsync("collapse show");
        await Assertions.Expect(sesion.Pagina.Locator("button[aria-controls='collapseExample']")).ToHaveAttributeAsync("aria-expanded", "true");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Collapse_StaticSsr_OpenButtonIsDisabled()
    {
        await using var sesion = await AbrirAsync("componentes/collapse?modo=ssr");

        await Assertions.Expect(sesion.Pagina.Locator("button[aria-controls='collapseExample']")).ToBeDisabledAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Accordion_InteractiveMode_OpeningOneClosesPrevious(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/acordeon?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var botones = sesion.Pagina.Locator("#accordionExample button.accordion-button");

        await botones.Nth(1).ClickAsync();

        await Assertions.Expect(botones.Nth(1)).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(botones.Nth(0)).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(sesion.Pagina.Locator("#accordionExample .accordion-collapse.show")).ToHaveCountAsync(1);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Accordion_StaticSsr_DetailsOpenedAndClosedByBrowserWithoutJavaScript()
    {
        await using var sesion = await AbrirAsync("componentes/acordeon?modo=ssr");
        var details = sesion.Pagina.Locator("#accordionExample details");
        await Assertions.Expect(details).ToHaveCountAsync(3);
        await Assertions.Expect(sesion.Pagina.Locator("#accordionExample button")).ToHaveCountAsync(0);

        await details.Nth(1).Locator("summary").ClickAsync();

        // They share a name: opening the second one closes the first.
        await Assertions.Expect(details.Nth(1)).ToHaveAttributeAsync("open", "");
        await Assertions.Expect(details.Nth(0)).Not.ToHaveAttributeAsync("open", "");
        // The theme gives the open summary the look of the open button (without a native marker).
        var listStyle = await details.Nth(1).Locator("summary").EvaluateAsync<string>("e => getComputedStyle(e).listStyleType");
        Assert.Equal("none", listStyle);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task Tabs_InteractiveMode_ClickAndArrowsSwitchTab(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/navs-y-tabs?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var lista = sesion.Pagina.Locator("[role=tablist][aria-label='Ejemplo']");

        await lista.GetByRole(AriaRole.Tab, new() { Name = "Perfil" }).ClickAsync();
        await Assertions.Expect(lista.GetByRole(AriaRole.Tab, new() { Name = "Perfil" })).ToHaveAttributeAsync("aria-selected", "true");
        await sesion.Pagina.Keyboard.PressAsync("ArrowRight");

        var contacto = lista.GetByRole(AriaRole.Tab, new() { Name = "Contacto" });
        await Assertions.Expect(contacto).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(contacto).ToBeFocusedAsync();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=server&prerender=false")]
    [InlineData("modo=wasm")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task Dropdown_InteractiveMode_OpensWithClickAndClosesWithEscapeAndOutsideClick(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/dropdowns?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var boton = sesion.Pagina.GetByRole(AriaRole.Button, new() { Name = "Botón desplegable", Exact = true });
        var menu = sesion.Pagina.Locator($"div.dropdown-menu[aria-labelledby='{await boton.GetAttributeAsync("id")}']");

        // Click: it opens and Floating UI places it (the overlay.js module has also been resolved in WebAssembly).
        await boton.ClickAsync();
        await Assertions.Expect(menu).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(menu).ToHaveAttributeAsync("data-p4b-placement", new System.Text.RegularExpressions.Regex("^bottom"));
        await Assertions.Expect(menu).ToBeVisibleAsync();

        // Escape: it closes and focus returns to the button.
        await sesion.Pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(menu).ToBeHiddenAsync();
        await Assertions.Expect(boton).ToBeFocusedAsync();

        // Click outside: it closes.
        await boton.ClickAsync();
        await Assertions.Expect(menu).ToBeVisibleAsync();
        await sesion.Pagina.Locator("h1").ClickAsync();
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(menu).ToBeHiddenAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Tabs_StaticSsr_InactiveTabsAreDisabled()
    {
        await using var sesion = await AbrirAsync("componentes/navs-y-tabs?modo=ssr");
        var lista = sesion.Pagina.Locator("[role=tablist][aria-label='Ejemplo']");

        await Assertions.Expect(lista.GetByRole(AriaRole.Tab, new() { Name = "Inicio" })).ToBeEnabledAsync();
        await Assertions.Expect(lista.GetByRole(AriaRole.Tab, new() { Name = "Perfil" })).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Dropdown_StaticSsr_DisabledButtonAndNavigatingLink()
    {
        await using var sesion = await AbrirAsync("componentes/dropdowns?modo=ssr");

        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-renderer", "Static");
        await Assertions.Expect(sesion.Pagina.GetByRole(AriaRole.Button, new() { Name = "Botón desplegable", Exact = true }))
            .ToBeDisabledAsync();
        var enlace = sesion.Pagina.Locator("a.dropdown-toggle", new() { HasText = "Enlace desplegable" });
        await Assertions.Expect(enlace).ToHaveAttributeAsync("href", "componentes");
        await enlace.ClickAsync();
        await Assertions.Expect(sesion.Pagina.Locator("h1")).ToHaveTextAsync("Componentes");
        sesion.SinErroresDeConsola();
    }

    // Tooltip and Popover (#16).

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task Tooltip_InteractiveMode_OpensOnPointerHoverAndFocus(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/tooltips?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var boton = sesion.Pagina.GetByRole(AriaRole.Button, new() { Name = "Tooltip arriba", Exact = true });
        var tooltip = sesion.Pagina.Locator("div.tooltip[role='tooltip']");

        // Pointer: it opens on top, with the arrow placed, and the button is described by the tooltip.
        await boton.HoverAsync();
        await Assertions.Expect(tooltip).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await Assertions.Expect(tooltip).ToHaveTextAsync("Tooltip arriba");
        await Assertions.Expect(tooltip).ToHaveAttributeAsync("data-popper-placement", new System.Text.RegularExpressions.Regex("^top"));
        await Assertions.Expect(tooltip.Locator(".tooltip-arrow")).ToHaveAttributeAsync("style", new System.Text.RegularExpressions.Regex(@"left: \d+px"));
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-describedby", (await tooltip.GetAttributeAsync("id"))!);
        var cajaBoton = (await boton.BoundingBoxAsync())!;
        var cajaTooltip = (await tooltip.BoundingBoxAsync())!;
        Assert.True(cajaTooltip.Y + cajaTooltip.Height <= cajaBoton.Y + 1, "El tooltip debe quedar encima del botón.");

        // When the pointer leaves it closes and aria-describedby is removed.
        await sesion.Pagina.Locator("h1").HoverAsync();
        await Assertions.Expect(tooltip).ToHaveCountAsync(0);
        await Assertions.Expect(boton).Not.ToHaveAttributeAsync("aria-describedby", new System.Text.RegularExpressions.Regex(".+"));

        // Focus: it opens, and Escape closes it.
        await boton.FocusAsync();
        await Assertions.Expect(tooltip).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await sesion.Pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(tooltip).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Tooltip_StaticSsr_UsesNativeTitle()
    {
        await using var sesion = await AbrirAsync("componentes/tooltips?modo=ssr");

        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-renderer", "Static");
        var boton = sesion.Pagina.GetByRole(AriaRole.Button, new() { Name = "Tooltip arriba", Exact = true });
        await Assertions.Expect(boton.Locator("xpath=..")).ToHaveAttributeAsync("title", "Tooltip arriba");
        await boton.HoverAsync();
        await Assertions.Expect(sesion.Pagina.Locator("div.tooltip")).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=server&prerender=false")]
    [InlineData("modo=wasm")]
    public async Task Popover_InteractiveMode_OpensWithClickAndClosesWithEscapeAndOutsideClick(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/popovers?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var boton = sesion.Pagina.GetByRole(AriaRole.Button, new() { Name = "Popover derecha", Exact = true });
        var popover = sesion.Pagina.Locator("div.popover");

        await boton.ClickAsync();
        await Assertions.Expect(popover).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await Assertions.Expect(popover.Locator(".popover-body")).ToHaveTextAsync("Popover derecha");
        await Assertions.Expect(popover).ToHaveAttributeAsync("data-popper-placement", new System.Text.RegularExpressions.Regex("^right"));
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-expanded", "true");
        var cajaBoton = (await boton.BoundingBoxAsync())!;
        var cajaPopover = (await popover.BoundingBoxAsync())!;
        Assert.True(cajaPopover.X >= cajaBoton.X + cajaBoton.Width - 1, "El popover debe quedar a la derecha del botón.");

        // A click inside does not close it; Escape does.
        await popover.ClickAsync();
        await Assertions.Expect(popover).ToBeVisibleAsync();
        await boton.FocusAsync();
        await sesion.Pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(popover).ToHaveCountAsync(0);
        await Assertions.Expect(boton).ToHaveAttributeAsync("aria-expanded", "false");

        // Click outside: it closes.
        await boton.ClickAsync();
        await Assertions.Expect(popover).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await sesion.Pagina.Locator("h1").ClickAsync();
        await Assertions.Expect(popover).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Popover_TriggerFocus_ClosesOnOutsidePress(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/popovers?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var enlace = sesion.Pagina.GetByRole(AriaRole.Button, new() { Name = "Popover descartable", Exact = true });
        var popover = sesion.Pagina.Locator("div.popover");

        await enlace.FocusAsync();
        await Assertions.Expect(popover.Locator(".popover-header")).ToHaveTextAsync("Popover descartable");
        await Assertions.Expect(popover).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bshow\b"));
        await sesion.Pagina.Locator("h1").ClickAsync();
        await Assertions.Expect(popover).ToHaveCountAsync(0);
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
        return sesion;
    }

    private static async Task<ILocator> EsperarInteractivoAsync(IPage pagina)
    {
        var estado = pagina.Locator("#p4b-demo-render");
        await Assertions.Expect(estado).ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        return estado;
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
