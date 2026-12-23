using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Phydelta.Ph4Blazor.Demo.Seguridad;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>The demo with the strict CSP mode (<c>Demo:StrictCsp</c>) and the recommended policy of <c>docs/csp.md</c>.</summary>
public sealed class NavegadorCspFixture : NavegadorFixture
{
    protected override DemoFactory CrearDemo() =>
        new() { Configuracion = new Dictionary<string, string?> { [DemoCsp.EnabledSetting] = "true" } };
}

/// <summary>
/// The demo with an even stricter CSP: without <c>style-src-attr 'unsafe-inline'</c>, to check that the
/// interactive components do not generate their own <c>style</c> attributes.
/// </summary>
public sealed class NavegadorCspSinAtributosFixture : NavegadorFixture
{
    protected override DemoFactory CrearDemo() =>
        new()
        {
            Configuracion = new Dictionary<string, string?>
            {
                [DemoCsp.EnabledSetting] = "true",
                [DemoCsp.StyleAttributesSetting] = "false",
            },
        };
}

/// <summary>
/// Strict Content Security Policy (issue #75): the demo with the recommended policy (<c>script-src</c> with nonce,
/// <c>style-src 'self'</c> and <c>style-src-attr 'unsafe-inline'</c>) causes no violation on the
/// main pages in Static SSR, Server, WebAssembly and Auto. Violations are collected with the
/// <c>securitypolicyviolation</c> event (a Playwright init script, which is not subject to the CSP) and with the console.
/// Skipped if there is no browser (see <see cref="NavegadorFixture"/>).
/// </summary>
public sealed partial class CspE2ETests(NavegadorCspFixture fixture) : IClassFixture<NavegadorCspFixture>
{
    private const float Espera = 60_000; // WebAssembly downloads the runtime on the first visit.

    public static TheoryData<string, string> PaginasYModos()
    {
        var datos = new TheoryData<string, string>();
        foreach (var pagina in new[]
        {
            "", "componentes/modales", "componentes/tooltips", "componentes/popovers", "componentes/collapse",
            "componentes/acordeon", "componentes/dropdowns", "componentes/offcanvas", "componentes/carrusel",
            "componentes/split-pane", "componentes/progreso", "componentes/migas", "layout", "layout/barra-superior",
            "layout/personalizacion", "tema", "autenticacion/tarjeta/login", "autenticacion/dividido/login",
            "integraciones/editor-de-codigo", "integraciones/diagramas",
        })
        {
            foreach (var modo in new[] { "ssr", "server", "wasm", "auto" })
            {
                datos.Add(pagina, modo);
            }
        }
        return datos;
    }

    [Fact]
    public async Task Header_StrictCspMode_CarriesPolicyAndThemeScriptRunsWithNonce()
    {
        await using var sesion = await CspSesion.AbrirAsync(fixture, "tema?modo=ssr");

        var cabecera = await sesion.Respuesta!.HeaderValueAsync("content-security-policy");
        Assert.NotNull(cabecera);
        Assert.Contains("style-src 'self'", cabecera, StringComparison.Ordinal);
        Assert.Contains("style-src-attr 'unsafe-inline'", cabecera, StringComparison.Ordinal);
        var scriptSrc = cabecera.Split(';').Select(d => d.Trim()).Single(d => d.StartsWith("script-src ", StringComparison.Ordinal));
        Assert.DoesNotContain("'unsafe-inline'", scriptSrc, StringComparison.Ordinal);
        Assert.DoesNotContain("'unsafe-eval'", scriptSrc, StringComparison.Ordinal);
        var nonce = Nonce().Match(cabecera).Groups[1].Value;
        Assert.NotEmpty(nonce);
        // The theme's inline script has run (with the nonce): window.ph4blazorTheme and data-bs-theme.
        Assert.True(await sesion.Pagina.EvaluateAsync<bool>("() => !!window.ph4blazorTheme"));
        await Assertions.Expect(sesion.Pagina.Locator("html")).ToHaveAttributeAsync("data-bs-theme", new Regex("^(light|dark)$"));
        await sesion.SinViolacionesAsync();
    }

    [Theory]
    [MemberData(nameof(PaginasYModos))]
    public async Task Page_WithRecommendedCsp_HasNoViolations(string pagina, string modo)
    {
        await using var sesion = await CspSesion.AbrirAsync(fixture, $"{pagina}?modo={modo}");
        if (modo != "ssr")
        {
            await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
                .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        }

        await sesion.SinViolacionesAsync();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Interactions_WithRecommendedCsp_WorkWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirAsync(fixture, $"componentes/modales?{query}");
        await Interacciones.ModalesApiladosAsync(sesion.Pagina);
        await sesion.SinViolacionesAsync();
    }

    // Editor (#35): TinyMCE (hosted by the demo in lib/tinymce) loads, is typed into and updates the model without violating the
    // recommended CSP (scripts, skins and iframe of its own origin; without content_style).
    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Editor_WithRecommendedCsp_LoadsTinyMceAndTypesWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirAsync(fixture, $"formularios/editor?{query}");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator(".tox-tinymce")).ToHaveCountAsync(4, new() { Timeout = Espera });
        await Assertions.Expect(pagina.Locator("iframe.tox-edit-area__iframe").First).ToBeVisibleAsync();

        await pagina.Locator("iframe.tox-edit-area__iframe").Nth(1).ContentFrame.Locator("body").ClickAsync();
        await pagina.Keyboard.TypeAsync("Hola");

        await Assertions.Expect(pagina.GetByText("<p>Hola</p>")).ToBeVisibleAsync(new() { Timeout = 10_000 });
        await sesion.SinViolacionesAsync();
    }

    [GeneratedRegex(@"'nonce-([^']+)'")]
    private static partial Regex Nonce();
}

/// <summary>
/// Without <c>style-src-attr 'unsafe-inline'</c> (the <c>style-src 'self'</c> also applies to attributes): opening
/// stacked modals, animating a <c>Collapse</c> and showing tooltips and popovers adds no violation. The
/// page already carries the <c>style</c> attributes of the demo itself (the search box of the bar, examples with
/// <c>Style</c>), so it is compared with the violations present before interacting.
/// </summary>
public sealed class CspWithoutAttributesE2ETests(NavegadorCspSinAtributosFixture fixture) : IClassFixture<NavegadorCspSinAtributosFixture>
{
    public static TheoryData<string> Modos => new() { "modo=server", "modo=wasm", "modo=wasm&prerender=false" };

    [Theory]
    [MemberData(nameof(Modos))]
    public async Task Modals_WithoutStyleSrcAttr_OpenAndStackDoNotEmitStyleAttributes(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"componentes/modales?{query}");
        var antes = await sesion.ViolacionesAsync();

        await Interacciones.ModalesApiladosAsync(sesion.Pagina);

        Assert.Equal(antes, await sesion.ViolacionesAsync());
    }

    [Theory]
    [MemberData(nameof(Modos))]
    public async Task Collapse_WithoutStyleSrcAttr_AnimatesViaCssomWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"componentes/collapse?{query}");
        var antes = await sesion.ViolacionesAsync();
        var pagina = sesion.Pagina;
        var contenido = pagina.Locator("#collapseExample");
        var boton = pagina.Locator("button[aria-controls='collapseExample']");

        // It opens: during the animation the height is set by Collapse.razor.js through CSSOM; at the end it is not left inline.
        await boton.ClickAsync();
        await Assertions.Expect(contenido).ToHaveClassAsync("collapse show");
        await Assertions.Expect(contenido).Not.ToHaveAttributeAsync("style", new Regex("height"));
        Assert.True(await contenido.EvaluateAsync<double>("e => e.getBoundingClientRect().height") > 0);

        // It closes.
        await boton.ClickAsync();
        await Assertions.Expect(contenido).ToHaveClassAsync("collapse");
        await Assertions.Expect(contenido).Not.ToHaveAttributeAsync("style", new Regex("height"));

        Assert.Equal(antes, await sesion.ViolacionesAsync());
    }

    [Theory]
    [MemberData(nameof(Modos))]
    public async Task Tooltip_WithoutStyleSrcAttr_PositionsWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"componentes/tooltips?{query}");
        var antes = await sesion.ViolacionesAsync();
        var pagina = sesion.Pagina;
        var boton = pagina.GetByRole(AriaRole.Button, new() { Name = "Tooltip arriba", Exact = true });
        var tooltip = pagina.Locator("div.tooltip[role='tooltip']");

        await boton.HoverAsync();
        await Assertions.Expect(tooltip).ToHaveClassAsync(new Regex(@"\bshow\b"));
        await Assertions.Expect(tooltip).ToHaveClassAsync(new Regex(@"\bp4b-floating\b"));
        var cajaBoton = (await boton.BoundingBoxAsync())!;
        var cajaTooltip = (await tooltip.BoundingBoxAsync())!;
        Assert.True(cajaTooltip.Y + cajaTooltip.Height <= cajaBoton.Y + 1, "El tooltip debe quedar encima del botón.");

        Assert.Equal(antes, await sesion.ViolacionesAsync());
    }
}

/// <summary>Interactions shared by the two test classes.</summary>
internal static partial class Interacciones
{
    [GeneratedRegex(@"\bshow\b")]
    private static partial Regex ClaseShow();

    /// <summary>Opens two stacked modals and checks that the top one (and its backdrop) sit above the first.</summary>
    public static async Task ModalesApiladosAsync(IPage pagina)
    {
        var primero = pagina.Locator("#modal-primero");
        var segundo = pagina.Locator("#modal-segundo");

        await pagina.Locator("#abrir-primero").ClickAsync();
        await Assertions.Expect(primero).ToHaveClassAsync(ClaseShow());
        await Assertions.Expect(primero).ToBeVisibleAsync();
        await pagina.Locator("#abrir-segundo").ClickAsync();
        await Assertions.Expect(segundo).ToHaveClassAsync(ClaseShow());
        await Assertions.Expect(segundo).ToBeVisibleAsync();

        var zPrimero = await ZIndexAsync(primero);
        var zSegundo = await ZIndexAsync(segundo);
        var zFondoSegundo = await ZIndexAsync(pagina.Locator(".modal-backdrop").Last);
        Assert.True(zFondoSegundo > zPrimero, $"El fondo del segundo modal ({zFondoSegundo}) debe tapar el primero ({zPrimero}).");
        Assert.True(zSegundo > zFondoSegundo);

        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(segundo).ToHaveCountAsync(0);
        await pagina.Keyboard.PressAsync("Escape");
        await Assertions.Expect(primero).ToHaveCountAsync(0);
    }

    private static async Task<int> ZIndexAsync(ILocator elemento) =>
        int.Parse(await elemento.EvaluateAsync<string>("e => getComputedStyle(e).zIndex"), CultureInfo.InvariantCulture);
}

/// <summary>Browser page that collects the CSP violations (event and console) and the errors.</summary>
internal sealed class CspSesion : IAsyncDisposable
{
    private const float Espera = 60_000;

    // Playwright init scripts run before the page and are not subject to the CSP.
    private const string Recolector = """
        window.__p4bCsp = [];
        document.addEventListener('securitypolicyviolation', e => window.__p4bCsp.push(
          e.violatedDirective + ' ' + (e.blockedURI || '') + ' ' + (e.sourceFile || '') + ':' + e.lineNumber));
        """;

    private readonly IBrowserContext _contexto;

    private CspSesion(IBrowserContext contexto, IPage pagina)
    {
        _contexto = contexto;
        Pagina = pagina;
    }

    public IPage Pagina { get; }

    public IResponse? Respuesta { get; private set; }

    public List<string> Errores { get; } = [];

    public static async Task<CspSesion> AbrirAsync(NavegadorFixture fixture, string ruta)
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");

        var contexto = await fixture.Navegador.NewContextAsync(new() { BaseURL = fixture.UrlBase.ToString(), ColorScheme = Microsoft.Playwright.ColorScheme.Light, Locale = "es-ES" });
        contexto.SetDefaultTimeout(Espera);
        await contexto.AddInitScriptAsync(Recolector);
        var pagina = await contexto.NewPageAsync();
        var sesion = new CspSesion(contexto, pagina);
        pagina.Console += (_, m) =>
        {
            if (m.Type == "error")
            {
                sesion.Errores.Add($"{m.Text} ({m.Location})");
            }
        };
        pagina.PageError += (_, e) => sesion.Errores.Add(e);
        sesion.Respuesta = await pagina.GotoAsync(ruta, new() { WaitUntil = WaitUntilState.NetworkIdle });
        return sesion;
    }

    public static async Task<CspSesion> AbrirInteractivoAsync(NavegadorFixture fixture, string ruta)
    {
        var sesion = await AbrirAsync(fixture, ruta);
        await Assertions.Expect(sesion.Pagina.Locator("#p4b-demo-render"))
            .ToHaveAttributeAsync("data-interactivo", "true", new() { Timeout = Espera });
        return sesion;
    }

    /// <summary>Violations collected so far (after a moment so that pending events arrive).</summary>
    public async Task<string[]> ViolacionesAsync()
    {
        await Pagina.WaitForTimeoutAsync(300);
        return await Pagina.EvaluateAsync<string[]>("() => window.__p4bCsp.slice()");
    }

    public async Task SinViolacionesAsync()
    {
        var violaciones = await ViolacionesAsync();
        Assert.True(violaciones.Length == 0, "Violaciones de la CSP:\n" + string.Join('\n', violaciones));
        Assert.True(Errores.Count == 0, "Errores en la consola:\n" + string.Join('\n', Errores));
    }

    public async ValueTask DisposeAsync() => await _contexto.DisposeAsync();
}
