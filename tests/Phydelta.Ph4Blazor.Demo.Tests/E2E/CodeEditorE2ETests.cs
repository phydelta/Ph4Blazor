using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// CodeEditor (#68, CodeMirror 6) in a browser and with the demo's strict CSP: the editor mounts with its styles
/// (the CodeMirror &lt;style&gt; carries the nonce of the &lt;meta property="csp-nonce"&gt;), the autocompletion of
/// <c>[[enlaces]]</c> comes from C#, the preview is updated with the bound value, the diagnostics are shown and there are no
/// violations of the CSP or errors. In Static SSR, a &lt;textarea&gt;. Skipped if there is no browser.
/// </summary>
public sealed partial class CodeEditorE2ETests(NavegadorCspFixture fixture) : IClassFixture<NavegadorCspFixture>
{
    private const string Ruta = "integraciones/editor-de-codigo";

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto&prerender=false")]
    public async Task Editor_InteractiveMode_AutocompletesPreviewAndDiagnosticsWithoutViolations(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?{query}");
        var pagina = sesion.Pagina;
        var nota = pagina.Locator(".p4b-code-editor").First;
        var contenido = nota.Locator(".cm-content");
        await Assertions.Expect(contenido).ToBeVisibleAsync();

        // CodeMirror base styles applied (injected with the nonce) and accessible editable area.
        Assert.Equal("flex", await nota.Locator(".cm-gutters").EvaluateAsync<string>("e => getComputedStyle(e).display"));
        await Assertions.Expect(contenido).ToHaveAttributeAsync("role", "textbox");
        await Assertions.Expect(contenido).ToHaveAttributeAsync("aria-label", "Texto de la nota");
        await Assertions.Expect(pagina.Locator("style[nonce]")).Not.ToHaveCountAsync(0);

        // Autocompletion of [[enlaces]] from C#.
        await contenido.ClickAsync();
        await pagina.Keyboard.PressAsync("Control+End");
        await pagina.Keyboard.PressAsync("Enter");
        await pagina.Keyboard.PressAsync("Enter");
        await pagina.Keyboard.TypeAsync("Ver [[Plan");
        var sugerencia = pagina.Locator(".cm-tooltip-autocomplete li", new() { HasText = "Plan de migración" });
        await Assertions.Expect(sugerencia).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator(".cm-tooltip-autocomplete li")).ToHaveCountAsync(1);
        // CodeMirror does not accept Enter until 75 ms after showing the list (interactionDelay).
        await pagina.WaitForTimeoutAsync(300);
        await pagina.Keyboard.PressAsync("Enter");
        await Assertions.Expect(contenido).ToContainTextAsync("Ver [[Plan de migración]]");
        // The editor closes "[[" by itself; the suggestion ("…]]") does not duplicate the closing.
        Assert.DoesNotContain("]]]", await contenido.InnerTextAsync(), StringComparison.Ordinal);

        // The preview receives the value (after a wait) and renders the internal link.
        await Assertions.Expect(pagina.Locator("[aria-label='Vista previa'] p", new() { HasText = "Ver" }))
            .ToContainTextAsync("Plan de migración");

        // Toolbar: wrap the selection.
        await pagina.Keyboard.TypeAsync(" importante");
        await pagina.Keyboard.PressAsync("Shift+Control+ArrowLeft");
        await pagina.GetByRole(AriaRole.Button, new() { Name = "Negrita", Exact = true }).ClickAsync();
        await Assertions.Expect(contenido).ToContainTextAsync("**importante**");

        // YAML header diagnostics: mark in the gutter and underline.
        var yaml = pagina.Locator(".p4b-code-editor").Nth(1);
        await Assertions.Expect(yaml.Locator(".cm-lintRange-error").First).ToBeVisibleAsync();
        await Assertions.Expect(yaml.Locator(".cm-lint-marker").First).ToBeVisibleAsync();

        await sesion.SinViolacionesAsync();
    }

    // Editor selection (anchor, head), selected text and full text, using the element's CodeMirror view.
    private const string LeerSeleccion = """
        async e => {
          const { EditorView } = await import(new URL('_content/Phydelta.Ph4Blazor.Integrations.CodeEditor/vendor/codemirror/codemirror.js', document.baseURI).href);
          const s = EditorView.findFromDOM(e).state;
          const r = s.selection.main;
          return [String(r.anchor), String(r.head), s.sliceDoc(r.from, r.to), s.doc.toString()];
        }
        """;

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto&prerender=false")]
    public async Task Editor_ValueFromOutside_AppliesOnlySpanAndKeepsSelectionAndHistory(string query)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?{query}");
        var pagina = sesion.Pagina;
        var contenido = pagina.Locator(".cm-content[aria-label='Nota con cabecera']");
        await Assertions.Expect(contenido).ToBeVisibleAsync();

        // It is typed at the end of the body and the typed word is selected.
        await contenido.ClickAsync();
        await pagina.Keyboard.PressAsync("Control+End");
        await pagina.Keyboard.TypeAsync(" uno");
        await pagina.Keyboard.PressAsync("Shift+Control+ArrowLeft");
        var antes = await contenido.EvaluateAsync<string[]>(LeerSeleccion);
        Assert.Equal("uno", antes[2]);

        // The form rewrites only the "titulo:" line and assigns the text to Value.
        var titulo = pagina.GetByLabel("Título", new() { Exact = true });
        await titulo.FillAsync("Nueva reunión");
        await titulo.PressAsync("Tab");
        await Assertions.Expect(contenido).ToContainTextAsync("titulo: Nueva reunión");

        // The selection stays on the same word, shifted by how much the title's length has changed.
        var despues = await contenido.EvaluateAsync<string[]>(LeerSeleccion);
        var delta = "Nueva reunión".Length - "Reunión de arquitectura".Length;
        Assert.Equal(int.Parse(antes[0], CultureInfo.InvariantCulture) + delta, int.Parse(despues[0], CultureInfo.InvariantCulture));
        Assert.Equal(int.Parse(antes[1], CultureInfo.InvariantCulture) + delta, int.Parse(despues[1], CultureInfo.InvariantCulture));
        Assert.Equal("uno", despues[2]);
        Assert.EndsWith("cambia el título. uno", despues[3], StringComparison.Ordinal);

        // Ctrl+Z undoes only the external change: the title comes back and what was typed stays.
        await contenido.FocusAsync();
        await pagina.Keyboard.PressAsync("Control+z");
        await Assertions.Expect(contenido).ToContainTextAsync("titulo: Reunión de arquitectura");
        await Assertions.Expect(contenido).ToContainTextAsync("cambia el título. uno");

        await sesion.SinViolacionesAsync();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Completion_WithCursorOffset_KeepsTypingInsideTheLink(bool cierreAutomatico)
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?modo=server");
        var pagina = sesion.Pagina;
        var contenido = pagina.Locator(".cm-content[aria-label='Texto con enlaces a secciones']");
        await Assertions.Expect(contenido).ToBeVisibleAsync();
        await contenido.ClickAsync();

        // Typed, the editor closes the brackets ("[[|]]"); inserted at once (like a paste), it does not.
        if (cierreAutomatico)
        {
            await pagina.Keyboard.TypeAsync("[[");
            await Assertions.Expect(contenido).ToHaveTextAsync("[[]]");
        }
        else
        {
            await pagina.Keyboard.InsertTextAsync("[[");
            await Assertions.Expect(contenido).ToHaveTextAsync("[[");
        }

        await pagina.Keyboard.TypeAsync("Plan");
        await AceptarSugerenciaAsync(pagina, "Plan de migración");
        await Assertions.Expect(contenido).ToHaveTextAsync("[[Plan de migración]]");
        var seleccion = await contenido.EvaluateAsync<string[]>(LeerSeleccion);
        Assert.Equal("[[Plan de migración".Length.ToString(CultureInfo.InvariantCulture), seleccion[1]);

        // "#" is typed inside the link: suggestions are requested again with the trigger "[[".
        await pagina.Keyboard.TypeAsync("#");
        await AceptarSugerenciaAsync(pagina, "Decisiones");
        await Assertions.Expect(contenido).ToHaveTextAsync("[[Plan de migración#Decisiones]]");
        // Without CursorOffset, the cursor stays at the end.
        seleccion = await contenido.EvaluateAsync<string[]>(LeerSeleccion);
        Assert.Equal("[[Plan de migración#Decisiones]]".Length.ToString(CultureInfo.InvariantCulture), seleccion[1]);

        await sesion.SinViolacionesAsync();
    }

    [Fact]
    public async Task CompletionCursor_OutOfRange_IsLimitedToTheText()
    {
        await using var sesion = await CspSesion.AbrirInteractivoAsync(fixture, $"{Ruta}?modo=server");

        var posiciones = await sesion.Pagina.EvaluateAsync<int[]>("""
            async () => {
              const { completionCursor } = await import(new URL('_content/Phydelta.Ph4Blazor.Integrations.CodeEditor/CodeEditor.razor.js', document.baseURI).href);
              return [null, undefined, 3, 0, -5, 99].map(o => completionCursor('nota]]', o));
            }
            """);

        Assert.Equal([6, 6, 3, 0, 0, 6], posiciones);
    }

    private static Task AceptarSugerenciaAsync(IPage pagina, string texto) =>
        pagina.Locator(".cm-tooltip-autocomplete li", new() { HasText = texto }).ClickAsync();

    [Fact]
    public async Task Editor_StaticSsr_TextareaSubmittedWithForm()
    {
        await using var sesion = await CspSesion.AbrirAsync(fixture, $"{Ruta}?modo=ssr");
        var pagina = sesion.Pagina;

        await Assertions.Expect(pagina.Locator(".cm-editor")).ToHaveCountAsync(0);
        var area = pagina.Locator("textarea.p4b-code-editor-fallback[name='Plantilla.Configuracion']");
        await Assertions.Expect(area).ToBeVisibleAsync();
        await Assertions.Expect(pagina.GetByRole(AriaRole.Button, new() { Name = "Negrita", Exact = true })).ToBeDisabledAsync();

        // It is submitted with the form: the response carries the server's validation error.
        await area.FillAsync("{}");
        await pagina.GetByRole(AriaRole.Button, new() { Name = "Guardar", Exact = true }).ClickAsync();
        await Assertions.Expect(pagina.GetByText("La configuración debe tener al menos 20 caracteres.").First).ToBeVisibleAsync();
        await Assertions.Expect(pagina.Locator("textarea[name='Plantilla.Configuracion']")).ToHaveClassAsync(InvalidClass());

        await sesion.SinViolacionesAsync();
    }

    [GeneratedRegex(@"\bis-invalid\b")]
    private static partial Regex InvalidClass();
}
