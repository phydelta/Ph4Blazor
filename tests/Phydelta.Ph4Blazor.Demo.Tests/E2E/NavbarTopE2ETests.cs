using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Top navbar menu (#27) in a browser: dropdowns, submenus, Escape, click outside, opening when hovering the
/// mouse, "Más" and the hamburger. The theme's script handles it, so it must work the same in Static SSR and with
/// interactivity. The horizontal position is set with the <c>theme-control</c> parameters (which the script
/// stores in the cookie) and a second load. Also the loose menu with the vertical position and the collapsed side. Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed class NavbarTopE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    private const string Horizontal =
        "theme-control=true&navigation-type=horizontal&horizontal-navbar-shape=default&horizontal-navbar-appearance=default";

    private const string Vertical = "theme-control=true&navigation-type=vertical&navbar-vertical-collapsed=false";

    private const string VerticalContraido = "theme-control=true&navigation-type=vertical&navbar-vertical-collapsed=true";

    [Theory]
    [InlineData("modo=ssr")]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task TopMenu_DropdownsSubmenusEscapeAndOutsideClick(string modo)
    {
        await using var sesion = await AbrirHorizontalAsync(modo, 1440);
        var pagina = sesion.Pagina;
        var recursos = pagina.Locator("#navbarTopCollapse > ul > li[data-p4b-nav-item] > button:has-text('Recursos')");
        var menuRecursos = pagina.Locator("#" + await recursos.GetAttributeAsync("aria-controls"));

        await recursos.ClickAsync();
        await Assertions.Expect(menuRecursos).ToBeVisibleAsync();
        await Assertions.Expect(recursos).ToHaveAttributeAsync("aria-expanded", "true");

        var layout = menuRecursos.Locator("button.dropdown-item:has-text('Layout')");
        var submenu = pagina.Locator("#" + await layout.GetAttributeAsync("aria-controls"));
        await layout.ClickAsync();
        await Assertions.Expect(submenu).ToBeVisibleAsync();

        // Escape closes the open submenu and returns focus to its button; the dropdown stays open.
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(submenu).ToBeHiddenAsync();
        await Assertions.Expect(layout).ToBeFocusedAsync();
        await Assertions.Expect(menuRecursos).ToBeVisibleAsync();

        // A click outside closes everything.
        await pagina.Locator("h2").First.ClickAsync();
        await Assertions.Expect(menuRecursos).ToBeHiddenAsync();
        await Assertions.Expect(recursos).ToHaveAttributeAsync("aria-expanded", "false");
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=ssr")]
    [InlineData("modo=server")]
    public async Task TopMenu_Hover_OpensMegaMenuAndLeavingClosesIt(string modo)
    {
        await using var sesion = await AbrirHorizontalAsync(modo, 1440);
        var pagina = sesion.Pagina;
        var componentes = pagina.Locator("#navbarTopCollapse > ul > li[data-p4b-nav-item] > button:has-text('Componentes')");
        var mega = pagina.Locator("#" + await componentes.GetAttributeAsync("aria-controls"));

        await componentes.HoverAsync();
        await Assertions.Expect(mega).ToBeVisibleAsync();
        await Assertions.Expect(mega).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("dropdown-menu-card"));

        await pagina.Mouse.MoveAsync(10, 600);
        await Assertions.Expect(mega).ToBeHiddenAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=ssr")]
    [InlineData("modo=server")]
    public async Task TopMenu_ChooseLink_NavigatesAndClosesDropdown(string modo)
    {
        await using var sesion = await AbrirHorizontalAsync(modo, 1440);
        var pagina = sesion.Pagina;
        var recursos = pagina.Locator("#navbarTopCollapse > ul > li[data-p4b-nav-item] > button:has-text('Recursos')");

        await recursos.ClickAsync();
        await pagina.Locator("#navbarTopCollapse a.dropdown-item:has-text('Iconos')").First.ClickAsync();

        await pagina.WaitForURLAsync("**/iconos");
        await Assertions.Expect(pagina.Locator("#navbarTopCollapse .dropdown-menu.show")).ToHaveCountAsync(0);
        await Assertions.Expect(pagina.Locator("#navbarTopCollapse a.dropdown-item[aria-current=page]:has-text('Iconos')").First)
            .ToBeAttachedAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task TopMenu_NoSpace_GroupsWhatDoesNotFitIntoMore()
    {
        await using var sesion = await AbrirHorizontalAsync("modo=ssr", 1000);
        var pagina = sesion.Pagina;
        var mas = pagina.Locator("#navbarTopCollapse [data-p4b-nav-more]");
        // Takes room from the row, so that the test does not depend on how much the demo puts in the bar.
        await pagina.Locator("#navbarTopCollapse").EvaluateAsync("e => { e.parentElement.style.paddingInlineEnd = '250px'; }");

        await Assertions.Expect(mas).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator("#navbarTopCollapse > ul > li[data-p4b-nav-item]:has-text('Recursos')")).ToBeHiddenAsync();
        await mas.Locator(":scope > button").ClickAsync();
        await Assertions.Expect(mas.Locator("[data-p4b-nav-more-item]:has-text('Recursos')")).ToBeVisibleAsync();

        // With room to spare, all of them go back to the bar.
        await pagina.SetViewportSizeAsync(1600, 900);
        await Assertions.Expect(mas).ToBeHiddenAsync();
        await Assertions.Expect(pagina.Locator("#navbarTopCollapse > ul > li[data-p4b-nav-item]:has-text('Recursos')")).ToBeVisibleAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task TopMenu_MobileWithoutInteractivity_HamburgerOpensMenu()
    {
        await using var sesion = await AbrirHorizontalAsync("modo=ssr", 390);
        var pagina = sesion.Pagina;
        var panel = pagina.Locator("#navbarTopCollapse");

        await Assertions.Expect(panel).ToBeHiddenAsync();
        await pagina.Locator("button.navbar-toggler").ClickAsync();

        await Assertions.Expect(panel).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator("button.navbar-toggler")).ToHaveAttributeAsync("aria-expanded", "true");
        // In a column nothing is grouped under "Más".
        await Assertions.Expect(pagina.Locator("#navbarTopCollapse [data-p4b-nav-more]")).ToBeHiddenAsync();
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task StandaloneMenu_VerticalMenu_MegaMenuHasColumnsInRow()
    {
        // The theme styles the top menu only inside .navbar-top in horizontal, combo or dual: the NavbarTopMenu
        // loose one in /layout (with the vertical menu) came out narrow and with the columns one on top of another.
        await using var sesion = await AbrirAsync("modo=ssr", 1440, Vertical, "nav.navbar-vertical");
        var pagina = sesion.Pagina;
        var componentes = pagina.Locator("nav.border button:has-text('Componentes')");
        var mega = pagina.Locator("#" + await componentes.GetAttributeAsync("aria-controls"));

        await componentes.ClickAsync();
        await Assertions.Expect(mega).ToBeVisibleAsync();

        var caja = await mega.BoundingBoxAsync();
        Assert.NotNull(caja);
        Assert.True(caja.Width >= 550, $"El mega menu mide {caja.Width}px de ancho.");
        var filas = await mega.Locator(".row > div").EvaluateAllAsync<double[]>("cs => cs.map(c => Math.round(c.getBoundingClientRect().top))");
        Assert.True(filas.Length > 1 && filas.Distinct().Count() == 1, "Las columnas no están en la misma fila: " + string.Join(", ", filas));
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task SideMenuCollapsed_WhenScrollingPage_StaysFixed()
    {
        // The collapsed menu must stay fixed: with position: absolute it moved with the scrolling.
        await using var sesion = await AbrirAsync("modo=ssr", 1440, VerticalContraido, "nav.navbar-vertical");
        var pagina = sesion.Pagina;

        await pagina.EvaluateAsync("window.scrollTo(0, 1500)");
        await pagina.WaitForFunctionAsync("window.scrollY > 0");

        var top = await pagina.Locator("nav.navbar-vertical").EvaluateAsync<double>("n => n.getBoundingClientRect().top");
        Assert.True(top >= 0, $"El menú lateral se ha desplazado con la página (top = {top}).");
        await Assertions.Expect(pagina.Locator("nav.navbar-vertical .navbar-vertical-content .nav-link").First).ToBeInViewportAsync();
        sesion.SinErroresDeConsola();
    }

    private Task<Sesion> AbrirHorizontalAsync(string modo, int ancho) => AbrirAsync(modo, ancho, Horizontal, "nav#navbarTop");

    private async Task<Sesion> AbrirAsync(string modo, int ancho, string tema, string navbar)
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");

        var contexto = await fixture.Navegador.NewContextAsync(new()
        {
            BaseURL = fixture.UrlBase.ToString(),
            ColorScheme = Microsoft.Playwright.ColorScheme.Light,
            Locale = "es-ES",
            ViewportSize = new() { Width = ancho, Height = 900 },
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

        // The first load stores the position in the cookie; the second one is already rendered by the server.
        await pagina.GotoAsync($"layout?{modo}&{tema}");
        await pagina.GotoAsync($"layout?{modo}");
        if (modo != "modo=ssr")
        {
            await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        }

        await Assertions.Expect(pagina.Locator(navbar)).ToBeVisibleAsync();
        await pagina.EvaluateAsync("document.fonts.ready");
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
