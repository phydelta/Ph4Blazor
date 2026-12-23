using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// MermaidDiagram (#126) in a browser with the demo's strict CSP (<c>style-src 'self'</c>, no nonce for Mermaid
/// styles): the eight diagram types of the gallery are drawn with their styles (adopted sheets, no &lt;style&gt;
/// in the SVG or in &lt;head&gt;) and with the theme's font (Mermaid measures with its styles), without violations or errors. If a
/// new Mermaid version changes how it creates its &lt;style&gt;, these tests fail. Also: click and keyboard on the nodes,
/// syntax errors in the live editor, dark mode, export and Static SSR. Skipped if there is no browser.
/// </summary>
public sealed partial class MermaidE2ETests(NavegadorCspFixture fixture) : IClassFixture<NavegadorCspFixture>
{
    private const string Ruta = "integraciones/diagramas";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto&prerender=false")]
    public async Task Diagrams_WithStrictCsp_DrawWithTheirStylesWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?{query}");
        var pagina = sesion.Pagina;
        var galeria = pagina.Locator("[data-galeria-diagramas] .p4b-mermaid-canvas");
        await Assertions.Expect(galeria).ToHaveCountAsync(8);
        await Assertions.Expect(galeria.Locator("svg")).ToHaveCountAsync(8);

        var diagramas = await pagina.EvaluateAsync<DiagramaDibujado[]>("""
            () => [...document.querySelectorAll('.p4b-mermaid-canvas')].filter(c => c.querySelector('svg')).map(c => {
              const svg = c.querySelector('svg');
              const texto = svg.querySelector('.nodeLabel, .label text, text.actor, .taskText, text');
              return {
                titulo: c.getAttribute('aria-label'),
                tipo: svg.getAttribute('aria-roledescription') ?? '',
                estilos: svg.querySelectorAll('style').length,
                fuente: texto ? getComputedStyle(texto).fontFamily : '',
              };
            })
            """);
        Assert.True(diagramas.Length >= 12, $"Solo {diagramas.Length} diagramas dibujados.");
        foreach (var d in diagramas)
        {
            Assert.True(d.Estilos == 0, $"{d.Titulo}: el SVG lleva <style>.");
            // With Mermaid's styles applied the text uses the theme's font, not the browser's default serif.
            Assert.DoesNotContain("Times", d.Fuente, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Contains(diagramas, d => d.Tipo == "sequence");
        Assert.Contains(diagramas, d => d.Tipo == "mindmap");
        Assert.Contains(diagramas, d => d.Tipo == "gantt");

        // The styles go in adopted sheets (one per diagram) and there is no <style> in <head> (Cytoscape does not inject one either).
        Assert.True(await pagina.EvaluateAsync<int>("() => document.adoptedStyleSheets.length") >= diagramas.Length);
        Assert.Equal(0, await pagina.EvaluateAsync<int>("() => document.querySelectorAll('head style:not([nonce])').length"));

        // Theme colors (Auto): a flowchart node does not keep the SVG default black.
        var relleno = await pagina.Locator("[aria-label='Proceso de publicación'] g.node rect, [aria-label='Proceso de publicación'] g.node path")
            .First.EvaluateAsync<string>("e => getComputedStyle(e).fill");
        Assert.NotEqual("rgb(0, 0, 0)", relleno);

        await sesion.SinViolacionesAsync();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Nodes_ClickAndKeyboard_AnnounceNodeId(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?{query}");
        var pagina = sesion.Pagina;
        var diagrama = pagina.Locator("[aria-label='Proceso de publicación']");
        await Assertions.Expect(diagrama).ToHaveAttributeAsync("role", "group");
        var revision = diagrama.Locator("g.node[role=button]", new() { HasText = "Revisión" });
        await Assertions.Expect(revision).ToHaveAttributeAsync("tabindex", "0");

        await revision.ClickAsync();
        await Assertions.Expect(pagina.Locator("[data-nodo-pulsado]")).ToContainTextAsync("Nodo B («Revisión», flowchart-v2)");

        await diagrama.Locator("g.node[role=button]", new() { HasText = "Aprobado" }).FocusAsync();
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(pagina.Locator("[data-nodo-pulsado]")).ToContainTextAsync("Nodo C («Aprobado»");

        await sesion.SinViolacionesAsync();
    }

    [Fact]
    public async Task LiveEditor_SyntaxError_KeepsDiagramAndShowsLine()
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?modo=server");
        var pagina = sesion.Pagina;
        var diagrama = pagina.Locator(".p4b-mermaid").First;
        await Assertions.Expect(diagrama.Locator("svg g.node")).ToHaveCountAsync(5);

        // A broken line at the end: the previous diagram is kept and the error appears with the line.
        var editor = pagina.Locator(".p4b-code-editor .cm-content").First;
        await editor.ClickAsync();
        await pagina.Keyboard.PressAsync("Control+End");
        await pagina.Keyboard.PressAsync("Enter");
        await pagina.Keyboard.TypeAsync("  E --> --> F");
        var error = diagrama.Locator("[role=alert]");
        await Assertions.Expect(error).ToContainTextAsync(new Regex(@"Error en el diagrama \(línea \d+\)"));
        await Assertions.Expect(diagrama.Locator("svg g.node")).ToHaveCountAsync(5);
        await Assertions.Expect(pagina.Locator("[data-estado-diagrama]")).ToContainTextAsync("Error en la línea");

        // It is fixed: the error disappears and the new node is drawn.
        for (var i = 0; i < "--> F".Length; i++)
        {
            await pagina.Keyboard.PressAsync("Backspace");
        }
        await pagina.Keyboard.TypeAsync("F[Archivar]");
        await Assertions.Expect(error).ToHaveCountAsync(0);
        await Assertions.Expect(diagrama.Locator("svg g.node")).ToHaveCountAsync(6);
        await Assertions.Expect(pagina.Locator("[data-estado-diagrama]")).ToContainTextAsync("Diagrama válido.");

        await sesion.SinViolacionesAsync();
    }

    [Fact]
    public async Task DarkMode_RedrawsWithSchemeColors()
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?modo=server");
        var pagina = sesion.Pagina;
        var nodo = pagina.Locator("[aria-label='Proceso de publicación'] g.node :is(rect, path)").First;
        await Assertions.Expect(nodo).ToBeVisibleAsync();
        var claro = await nodo.EvaluateAsync<string>("e => getComputedStyle(e).fill");

        await pagina.GetByRole(AriaRole.Switch, new() { Name = "Modo oscuro" }).ClickAsync();
        await Assertions.Expect(pagina.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
        await pagina.WaitForFunctionAsync(
            "c => { const n = document.querySelector(\"[aria-label='Proceso de publicación'] g.node :is(rect, path)\"); return n && getComputedStyle(n).fill !== c; }",
            claro);

        await sesion.SinViolacionesAsync();
    }

    [Fact]
    public async Task Toolbar_DownloadsSvgWithStylesAndPng()
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?modo=server");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator(".p4b-mermaid").First.Locator("svg")).ToBeVisibleAsync();

        var svg = await pagina.RunAndWaitForDownloadAsync(() =>
            pagina.GetByRole(AriaRole.Button, new() { Name = "Descargar SVG" }).ClickAsync());
        Assert.Equal("flujo-de-alta.svg", svg.SuggestedFilename);
        var contenido = await File.ReadAllTextAsync((await svg.PathAsync())!, TestContext.Current.CancellationToken);
        Assert.Contains("<svg", contenido, StringComparison.Ordinal);
        Assert.Contains("<style", contenido, StringComparison.Ordinal);
        // Labels in SVG text (htmlLabels: false, #137): each word goes in its own <tspan>, without foreignObject.
        Assert.Matches(@"Guardar(<[^>]+>|\s)*cliente", contenido);
        Assert.DoesNotContain("<foreignObject", contenido, StringComparison.Ordinal);

        var png = await pagina.RunAndWaitForDownloadAsync(() =>
            pagina.GetByRole(AriaRole.Button, new() { Name = "Descargar PNG" }).ClickAsync());
        Assert.Equal("flujo-de-alta.png", png.SuggestedFilename);
        var bytes = await File.ReadAllBytesAsync((await png.PathAsync())!, TestContext.Current.CancellationToken);
        Assert.True(bytes.Length > 1000);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, bytes[..4]);

        await sesion.SinViolacionesAsync();
    }

    [Fact]
    public async Task Zoomable_DiagramInsideViewer()
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?modo=server");
        var visor = sesion.Pagina.Locator(".p4b-zoom-pan", new() { Has = sesion.Pagina.Locator("[aria-label='Arquitectura de S-Brain']") });
        await Assertions.Expect(visor.Locator(".p4b-zoom-pan-content svg")).ToBeVisibleAsync();
        await Assertions.Expect(visor.GetByRole(AriaRole.Toolbar)).ToBeVisibleAsync();
        await sesion.SinViolacionesAsync();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task Elk_RegisteredByApp_DrawsWithoutErrors(string query)
    {
        // The demo hosts @mermaid-js/layout-elk (wwwroot/lib/mermaid-layout-elk) and registers it with AddMermaidDiagrams. If it
        // were not registered, Layout="elk" would reach the ELK fragment of the package, which throws an error (it would show in role=alert).
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?{query}");
        var pagina = sesion.Pagina;
        var elk = pagina.Locator(".p4b-mermaid", new() { Has = pagina.Locator("[aria-label='Dependencias con ELK']") });
        var dagre = pagina.Locator(".p4b-mermaid", new() { Has = pagina.Locator("[aria-label='Dependencias con dagre']") });
        await Assertions.Expect(elk.Locator("svg g.node")).ToHaveCountAsync(10);
        await Assertions.Expect(dagre.Locator("svg g.node")).ToHaveCountAsync(10);
        await Assertions.Expect(elk.Locator("[role=alert]")).ToHaveCountAsync(0);

        // Different layouts: the same nodes do not end up in the same place.
        var posiciones = await pagina.EvaluateAsync<string[]>("""
            () => ['Dependencias con dagre', 'Dependencias con ELK'].map(t =>
              [...document.querySelectorAll(`[aria-label='${t}'] svg g.node`)].map(n => n.getAttribute('transform')).join('|'))
            """);
        Assert.NotEqual(posiciones[0], posiciones[1]);

        await sesion.SinViolacionesAsync();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    public async Task TextConfiguration_DoesNotChangeProtectedKeys(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?{query}");
        var pagina = sesion.Pagina;
        var directiva = pagina.Locator("[aria-label='Directiva con claves protegidas']");
        var frontmatter = pagina.Locator("[aria-label='Frontmatter ignorado']");
        await Assertions.Expect(directiva.Locator("svg g.node")).ToHaveCountAsync(3);
        await Assertions.Expect(frontmatter.Locator("svg g.node")).ToHaveCountAsync(3);

        var resultado = await pagina.EvaluateAsync<ConfiguracionDibujada>("""
            () => {
              const datos = t => {
                const svg = document.querySelector(`[aria-label='${t}'] svg`);
                const forma = svg.querySelector('g.node :is(rect, path, polygon)');
                return { html: svg.querySelectorAll('foreignObject').length, relleno: getComputedStyle(forma).fill, texto: svg.textContent };
              };
              const d = datos('Directiva con claves protegidas');
              const f = datos('Frontmatter ignorado');
              const hojas = [...document.adoptedStyleSheets].flatMap(s => [...s.cssRules].map(r => r.cssText)).join('\n');
              return {
                htmlDirectiva: d.html, rellenoDirectiva: d.relleno,
                htmlFrontmatter: f.html, rellenoFrontmatter: f.relleno, textoFrontmatter: f.texto,
                themeCssInyectado: hojas.includes('255, 0, 0'),
              };
            }
            """);

        // htmlLabels: true and the directive's themeCSS are not applied: labels in SVG text and without the red fill.
        Assert.Equal(0, resultado.HtmlDirectiva);
        Assert.NotEqual("rgb(255, 0, 0)", resultado.RellenoDirectiva);
        Assert.False(resultado.ThemeCssInyectado);

        // AllowDiagramConfiguration=false: the frontmatter config (red primaryColor) is ignored; the title is kept.
        Assert.Equal(0, resultado.HtmlFrontmatter);
        Assert.NotEqual("rgb(255, 0, 0)", resultado.RellenoFrontmatter);
        Assert.Contains("Título del frontmatter", resultado.TextoFrontmatter, StringComparison.Ordinal);

        await sesion.SinViolacionesAsync();
    }

    [Fact]
    public async Task StaticSsr_ShowsDiagramText()
    {
        await using var sesion = await CspSesion.AbrirAsync(fixture, $"{Ruta}?modo=ssr");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator(".p4b-mermaid svg")).ToHaveCountAsync(0);
        var fuente = pagina.Locator("pre.p4b-mermaid-source").First;
        await Assertions.Expect(fuente).ToBeVisibleAsync();
        await Assertions.Expect(fuente).ToContainTextAsync("flowchart LR");
        await sesion.SinViolacionesAsync();
    }

    private sealed class ConfiguracionDibujada
    {
        public int HtmlDirectiva { get; set; }

        public string RellenoDirectiva { get; set; } = "";

        public int HtmlFrontmatter { get; set; }

        public string RellenoFrontmatter { get; set; } = "";

        public string TextoFrontmatter { get; set; } = "";

        public bool ThemeCssInyectado { get; set; }
    }

    private sealed class DiagramaDibujado
    {
        public string Titulo { get; set; } = "";

        public string Tipo { get; set; } = "";

        public int Estilos { get; set; }

        public string Fuente { get; set; } = "";
    }
}
