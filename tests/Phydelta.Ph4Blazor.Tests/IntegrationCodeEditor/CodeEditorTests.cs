using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Integrations.CodeEditor;

namespace Phydelta.Ph4Blazor.Tests.IntegrationCodeEditor;

// CodeEditor (#68, Phydelta.Ph4Blazor.Integrations.CodeEditor). The JS module (CodeMirror) is simulated with bUnit's JSInterop:
// create returns the editor object (setValue, setOptions, setDiagnostics, setDark, insert, wrap…).
public class CodeEditorTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _editor = default!;

    private void ConfigurarJs()
    {
        _modulo = JSInterop.SetupModule(CodeEditor.ModulePath);
        _editor = _modulo.SetupModule(CodeEditor.CreateFunction, _ => true);
        foreach (var funcion in new[]
        {
            CodeEditor.SetValueFunction, CodeEditor.SetOptionsFunction, CodeEditor.SetDiagnosticsFunction,
            CodeEditor.SetDarkFunction, CodeEditor.InsertFunction, CodeEditor.WrapFunction, CodeEditor.GoToLineFunction,
            CodeEditor.FocusFunction, CodeEditor.StartCompletionFunction, CodeEditor.DisposeFunction,
        })
        {
            _editor.SetupVoid(funcion, _ => true).SetVoidResult();
        }
    }

    private IRenderedComponent<CodeEditor> Renderizar(Action<ComponentParameterCollectionBuilder<CodeEditor>>? parametros = null)
    {
        ConfigurarJs();
        return Render<CodeEditor>(p => parametros?.Invoke(p));
    }

    private CodeEditor.JsOptions OpcionesDeCreate()
    {
        var args = Assert.Single(_modulo.Invocations[CodeEditor.CreateFunction]).Arguments;
        Assert.IsType<DotNetObjectReference<CodeEditor.JsCallbacks>>(args[1]);
        return Assert.IsType<CodeEditor.JsOptions>(args[2]);
    }

    private CodeEditor.JsOptions UltimasOpciones() =>
        Assert.IsType<CodeEditor.JsOptions>(_editor.Invocations[CodeEditor.SetOptionsFunction][^1].Arguments[0]);

    // -----------------------------------------------------------------------------------------------------
    // Render
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Interactive_RendersEmptyContainerWithThemeClassesAndCreatesEditor()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Value, "# Hola")
            .Add(c => c.Id, "nota")
            .Add(c => c.Class, "mi-editor")
            .Add(c => c.Style, "--p4b-code-editor-min-height: 4rem")
            .AddUnmatched("data-prueba", "x"));

        var contenedor = cut.Find("div");
        Assert.Equal("nota", contenedor.Id);
        Assert.Equal("form-control p4b-code-editor mi-editor", contenedor.GetAttribute("class"));
        Assert.Equal("--p4b-code-editor-min-height: 4rem", contenedor.GetAttribute("style"));
        Assert.Equal("x", contenedor.GetAttribute("data-prueba"));
        Assert.Empty(contenedor.Children);

        var opciones = OpcionesDeCreate();
        Assert.Equal("# Hola", opciones.Value);
        Assert.Equal("text", opciones.Language);
        Assert.True(opciones.LineNumbers);
        Assert.False(opciones.LineWrapping);
        Assert.False(opciones.ReadOnly);
        Assert.Equal(300, opciones.Debounce);
        Assert.False(opciones.Completion);
        Assert.Empty(opciones.Triggers);
        Assert.False(opciones.Dark);
        Assert.Empty(opciones.Diagnostics!);
        Assert.True(cut.Instance.IsReady);
    }

    [Theory]
    [InlineData(CodeEditorLanguage.PlainText, "text")]
    [InlineData(CodeEditorLanguage.Markdown, "markdown")]
    [InlineData(CodeEditorLanguage.Yaml, "yaml")]
    [InlineData(CodeEditorLanguage.Json, "json")]
    public void Render_Language_PassedToModule(CodeEditorLanguage lenguaje, string esperado)
    {
        Renderizar(p => p.Add(c => c.Language, lenguaje));

        Assert.Equal(esperado, OpcionesDeCreate().Language);
    }

    [Fact]
    public void Render_Parameters_PassedToModule()
    {
        Renderizar(p => p
            .Add(c => c.ReadOnly, true)
            .Add(c => c.ShowLineNumbers, false)
            .Add(c => c.LineWrapping, true)
            .Add(c => c.Placeholder, "Escribe…")
            .Add(c => c.Debounce, TimeSpan.FromMilliseconds(50))
            .Add(c => c.TabIndents, true)
            .Add(c => c.Nonce, "abc123")
            .Add(c => c.CompletionTriggers, ["[[", "#"])
            .Add(c => c.CompletionProvider, (_, _) => Task.FromResult<IEnumerable<CodeCompletionItem>>([])));

        var opciones = OpcionesDeCreate();
        Assert.True(opciones.ReadOnly);
        Assert.False(opciones.LineNumbers);
        Assert.True(opciones.LineWrapping);
        Assert.Equal("Escribe…", opciones.Placeholder);
        Assert.Equal(50, opciones.Debounce);
        Assert.True(opciones.TabIndents);
        Assert.Equal("abc123", opciones.Nonce);
        Assert.True(opciones.Completion);
        Assert.Equal(["[[", "#"], opciones.Triggers);
    }

    [Fact]
    public void Render_ReadOnly_AddsProviderClass()
    {
        var cut = Renderizar(p => p.Add(c => c.ReadOnly, true));

        Assert.Equal("form-control p4b-code-editor p4b-code-editor-readonly", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Render_Phrases_TranslatedWithLibraryTexts()
    {
        using var _ = new CulturaDePrueba("es-ES");

        Renderizar();

        var frases = OpcionesDeCreate().Phrases!;
        Assert.Equal(CodeEditor.Phrases.Count, frases.Count);
        Assert.Equal("Buscar", frases["Find"]);
        Assert.Equal("Ir a la línea", frases["Go to line"]);
        Assert.Equal("$ coincidencias reemplazadas", frases["replaced $ matches"]);
    }

    [Fact]
    public void Render_EnglishPhrases_AreCodeMirrorPhrases()
    {
        using var _ = new CulturaDePrueba("en-US");

        Renderizar();

        Assert.All(OpcionesDeCreate().Phrases!, f => Assert.Equal(f.Key, f.Value));
    }

    // -----------------------------------------------------------------------------------------------------
    // Accessibility
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_AriaLabel_NamesEditableArea()
    {
        Renderizar(p => p.Add(c => c.AriaLabel, "Texto de la nota"));

        Assert.Equal("Texto de la nota", OpcionesDeCreate().AriaLabel);
    }

    [Fact]
    public void Render_InsideFormField_UsesItsLabelIdAndHelp()
    {
        ConfigurarJs();
        var modelo = new Modelo();

        var cut = Render(b =>
        {
            b.OpenComponent<FormField>(0);
            b.AddComponentParameter(1, nameof(FormField.Label), "Configuración");
            b.AddComponentParameter(2, nameof(FormField.Help), "En JSON.");
            b.AddComponentParameter(3, nameof(FormField.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<CodeEditor>(0);
                c.AddComponentParameter(1, nameof(CodeEditor.Value), modelo.Texto);
                c.AddComponentParameter(2, nameof(CodeEditor.ValueExpression), Expresion(() => modelo.Texto));
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        var etiqueta = cut.Find("label");
        var contenedor = cut.Find("div.p4b-code-editor");
        Assert.Equal(etiqueta.GetAttribute("for"), contenedor.Id);
        var opciones = OpcionesDeCreate();
        Assert.Equal("Configuración", opciones.AriaLabel);
        Assert.NotNull(opciones.AriaDescribedBy);
        Assert.NotNull(cut.Find($"#{opciones.AriaDescribedBy}"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Value
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OnEditorChanged_UserText_CallsValueChangedWithoutReturningToEditor()
    {
        string? recibido = null;
        var cut = Renderizar(p => p
            .Add(c => c.Value, "uno")
            .Add(c => c.ValueChanged, (string? v) => recibido = v));

        await cut.InvokeAsync(() => cut.Instance.OnEditorChanged("uno dos", 1));

        Assert.Equal("uno dos", recibido);
        cut.Render(p => p.Add(c => c.Value, "uno dos"));
        Assert.Empty(_editor.Invocations[CodeEditor.SetValueFunction]);
    }

    [Fact]
    public async Task OnEditorChanged_WithoutBinding_DoesNotRestoreOldText()
    {
        var cut = Renderizar(p => p.Add(c => c.Value, "uno"));

        await cut.InvokeAsync(() => cut.Instance.OnEditorChanged("otro", 1));
        cut.Render(p => p.Add(c => c.Value, "uno"));

        Assert.Empty(_editor.Invocations[CodeEditor.SetValueFunction]);
    }

    [Fact]
    public void Value_ChangedFromOutside_ReplacesEditorText()
    {
        var cut = Renderizar(p => p.Add(c => c.Value, "uno"));

        cut.Render(p => p.Add(c => c.Value, "nuevo"));

        var llamada = Assert.Single(_editor.Invocations[CodeEditor.SetValueFunction]);
        Assert.Equal("nuevo", llamada.Arguments[0]);
    }

    [Fact]
    public void Value_ChangedFromOutside_SendsBaseVersionAndNewVersion()
    {
        // #129: the editor needs to know which text the value was computed on, so as not to lose what was typed in the meantime.
        var cut = Renderizar(p => p.Add(c => c.Value, "uno"));

        cut.Render(p => p.Add(c => c.Value, "dos"));
        cut.Render(p => p.Add(c => c.Value, "tres"));

        var llamadas = _editor.Invocations[CodeEditor.SetValueFunction];
        Assert.Equal(2, llamadas.Count);
        Assert.Equal(new object?[] { "dos", 0L, -1L }, llamadas[0].Arguments);
        Assert.Equal(new object?[] { "tres", -1L, -2L }, llamadas[1].Arguments);
    }

    [Fact]
    public async Task Value_ChangedAfterUserText_UsesEditorVersionAsBase()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Value, "uno")
            .Add(c => c.ValueChanged, (string? _) => { }));

        await cut.InvokeAsync(() => cut.Instance.OnEditorChanged("uno dos", 7));
        cut.Render(p => p.Add(c => c.Value, "UNO dos"));

        var llamada = Assert.Single(_editor.Invocations[CodeEditor.SetValueFunction]);
        Assert.Equal(new object?[] { "UNO dos", 7L, -1L }, llamada.Arguments);
    }

    [Fact]
    public void Value_Null_SentAsEmptyText()
    {
        var cut = Renderizar(p => p.Add(c => c.Value, "uno"));

        cut.Render(p => p.Add(c => c.Value, (string?)null));

        Assert.Equal("", Assert.Single(_editor.Invocations[CodeEditor.SetValueFunction]).Arguments[0]);
    }

    [Fact]
    public async Task OnEditorChanged_InEditForm_NotifiesEditContextAndRendersValidation()
    {
        ConfigurarJs();
        var modelo = new Modelo { Texto = "abc" };
        var contexto = new EditContext(modelo);
        contexto.EnableDataAnnotationsValidation(Services);
        IRenderedComponent<CodeEditor>? editor = null;

        var cut = Render(b =>
        {
            b.OpenComponent<CascadingValue<EditContext>>(0);
            b.AddComponentParameter(1, "Value", contexto);
            b.AddComponentParameter(2, "IsFixed", true);
            b.AddComponentParameter(3, "ChildContent", (RenderFragment)(c =>
            {
                c.OpenComponent<CodeEditor>(0);
                c.AddComponentParameter(1, nameof(CodeEditor.Value), modelo.Texto);
                c.AddComponentParameter(2, nameof(CodeEditor.ValueChanged),
                    EventCallback.Factory.Create<string?>(this, v => modelo.Texto = v));
                c.AddComponentParameter(3, nameof(CodeEditor.ValueExpression),
                    Expresion(() => modelo.Texto));
                c.CloseComponent();
            }));
            b.CloseComponent();
        });
        editor = cut.FindComponent<CodeEditor>();

        await editor.InvokeAsync(() => editor.Instance.OnEditorChanged("", 1));

        Assert.Equal("", modelo.Texto);
        Assert.True(contexto.IsModified(() => modelo.Texto));
        Assert.Contains("is-invalid", cut.Find("div.p4b-code-editor").ClassList);
        cut.WaitForAssertion(() => Assert.True(UltimasOpciones().Invalid));
    }

    // -----------------------------------------------------------------------------------------------------
    // Options and diagnostics
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Parameters_Changed_SentWithSetOptionsWithoutPhrases()
    {
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.Language, CodeEditorLanguage.Yaml).Add(c => c.ReadOnly, true));

        var opciones = UltimasOpciones();
        Assert.Equal("yaml", opciones.Language);
        Assert.True(opciones.ReadOnly);
        Assert.Null(opciones.Phrases);
        Assert.Null(opciones.Value);
    }

    [Fact]
    public void Parameters_Equal_DoNotCallSetOptions()
    {
        var cut = Renderizar(p => p.Add(c => c.Language, CodeEditorLanguage.Markdown));

        cut.Render(p => p.Add(c => c.Language, CodeEditorLanguage.Markdown));

        Assert.Empty(_editor.Invocations[CodeEditor.SetOptionsFunction]);
    }

    [Fact]
    public void Diagnostics_New_SentWithTheirSeverity()
    {
        var cut = Renderizar(p => p.Add(c => c.Diagnostics, []));

        cut.Render(p => p.Add(c => c.Diagnostics,
        [
            new CodeDiagnostic(2, 3, "Falta «:».") { EndLine = 2, Source = "yaml" },
            new CodeDiagnostic(4, 1, "Fecha rara.", CodeDiagnosticSeverity.Warning),
            new CodeDiagnostic(5, 1, "Nota.", CodeDiagnosticSeverity.Info),
            new CodeDiagnostic(6, 1, "Pista.", CodeDiagnosticSeverity.Hint),
        ]));

        var enviados = Assert.IsType<CodeEditor.DiagnosticJs[]>(Assert.Single(_editor.Invocations[CodeEditor.SetDiagnosticsFunction]).Arguments[0]);
        Assert.Equal(["error", "warning", "info", "hint"], enviados.Select(d => d.Severity));
        Assert.Equal(new CodeEditor.DiagnosticJs(2, 3, 2, null, "Falta «:».", "error", "yaml"), enviados[0]);
    }

    [Fact]
    public void Diagnostics_NewListWithSameContent_AreNotSentAgain()
    {
        var cut = Renderizar(p => p.Add(c => c.Diagnostics, [new CodeDiagnostic(1, 1, "Error.")]));

        cut.Render(p => p.Add(c => c.Diagnostics, [new CodeDiagnostic(1, 1, "Error.")]));
        cut.Render(p => p.Add(c => c.Diagnostics, null));
        cut.Render(p => p.Add(c => c.Diagnostics, []));

        // Only the step from a mark to none.
        var llamada = Assert.Single(_editor.Invocations[CodeEditor.SetDiagnosticsFunction]);
        Assert.Empty(Assert.IsType<CodeEditor.DiagnosticJs[]>(llamada.Arguments[0]));
    }

    [Fact]
    public void Value_ChangedFromOutside_RepositionsDiagnostics()
    {
        IReadOnlyList<CodeDiagnostic> marcas = [new CodeDiagnostic(1, 1, "Error.")];
        var cut = Renderizar(p => p.Add(c => c.Value, "a").Add(c => c.Diagnostics, marcas));

        cut.Render(p => p.Add(c => c.Value, "b").Add(c => c.Diagnostics, marcas));

        Assert.Single(_editor.Invocations[CodeEditor.SetDiagnosticsFunction]);
    }

    [Fact]
    public void ThemeState_SwitchesToDark_CallsSetDark()
    {
        var cut = Renderizar();
        var tema = Services.GetRequiredService<ThemeState>();

        cut.InvokeAsync(() => tema.ApplyClientState(
            ThemeSettingsSerializer.Serialize(tema.Settings with { ColorScheme = ColorScheme.Dark }), prefersDark: false));

        cut.WaitForAssertion(() => Assert.Equal(true, Assert.Single(_editor.Invocations[CodeEditor.SetDarkFunction]).Arguments[0]));
    }

    // -----------------------------------------------------------------------------------------------------
    // Autocompletion
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OnCompletionRequested_CallsProviderWithContextAndReturnsItems()
    {
        CodeCompletionContext? recibido = null;
        var cut = Renderizar(p => p.Add(c => c.CompletionProvider, (contexto, _) =>
        {
            recibido = contexto;
            return Task.FromResult<IEnumerable<CodeCompletionItem>>(
                [new CodeCompletionItem("Mi nota") { Detail = "Notas", InsertText = "Mi nota]]" }]);
        }));

        var elementos = await cut.Instance.OnCompletionRequested("Ver [[Mi", "[[", "Mi", 3, 9, @explicit: false);

        Assert.Equal(new CodeCompletionContext("Ver [[Mi", "[[", "Mi", 3, 9, false), recibido);
        var elemento = Assert.Single(elementos);
        Assert.Equal("Mi nota]]", elemento.InsertText);
        Assert.Null(elemento.CursorOffset);
    }

    [Fact]
    public async Task OnCompletionRequested_WithCursorOffset_SendsItToModule()
    {
        var cut = Renderizar(p => p.Add(c => c.CompletionProvider, (_, _) => Task.FromResult<IEnumerable<CodeCompletionItem>>(
            [new CodeCompletionItem("Mi nota") { InsertText = "Mi nota]]", CursorOffset = 7 }])));

        var elementos = await cut.Instance.OnCompletionRequested("[[Mi", "[[", "Mi", 1, 5, @explicit: false);

        // The module reads the property with this name (JavaScript interop uses camelCase).
        var json = System.Text.Json.JsonSerializer.SerializeToElement(elementos, System.Text.Json.JsonSerializerOptions.Web);
        Assert.Equal(7, Assert.Single(json.EnumerateArray()).GetProperty("cursorOffset").GetInt32());
    }

    [Fact]
    public async Task OnCompletionRequested_NewRequest_CancelsPrevious()
    {
        var tokens = new List<CancellationToken>();
        var pendiente = new TaskCompletionSource<IEnumerable<CodeCompletionItem>>();
        var cut = Renderizar(p => p.Add(c => c.CompletionProvider, (_, token) =>
        {
            tokens.Add(token);
            return tokens.Count == 1 ? pendiente.Task : Task.FromResult<IEnumerable<CodeCompletionItem>>([new("b")]);
        }));

        var primera = cut.Instance.OnCompletionRequested("a", null, "a", 1, 2, @explicit: true);
        var segunda = await cut.Instance.OnCompletionRequested("ab", null, "ab", 1, 3, @explicit: true);
        pendiente.SetResult([new("a")]);

        Assert.True(tokens[0].IsCancellationRequested);
        Assert.Empty(await primera);
        Assert.Single(segunda);
    }

    [Fact]
    public async Task OnCompletionRequested_WithoutProvider_ReturnsEmpty()
    {
        var cut = Renderizar();

        Assert.Empty(await cut.Instance.OnCompletionRequested("x", null, "x", 1, 2, @explicit: true));
    }

    // -----------------------------------------------------------------------------------------------------
    // Commands
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Commands_WithEditorMounted_CallModule()
    {
        var cut = Renderizar();

        await cut.InvokeAsync(async () =>
        {
            await cut.Instance.InsertAsync("hoy");
            await cut.Instance.WrapSelectionAsync("**", "**");
            await cut.Instance.GoToLineAsync(4, 2);
            await cut.Instance.FocusAsync();
            await cut.Instance.StartCompletionAsync();
        });

        Assert.Equal("hoy", Assert.Single(_editor.Invocations[CodeEditor.InsertFunction]).Arguments[0]);
        Assert.Equal(["**", "**"], Assert.Single(_editor.Invocations[CodeEditor.WrapFunction]).Arguments);
        Assert.Equal([4, 2], Assert.Single(_editor.Invocations[CodeEditor.GoToLineFunction]).Arguments);
        Assert.Single(_editor.Invocations[CodeEditor.FocusFunction]);
        Assert.Single(_editor.Invocations[CodeEditor.StartCompletionFunction]);
    }

    [Fact]
    public async Task Commands_WithoutEditor_DoNothing()
    {
        UsarStaticSsr();
        var cut = Render<CodeEditor>(p => p.Add(c => c.Value, "x"));

        await cut.Instance.InsertAsync("hoy");
        await cut.Instance.FocusAsync();

        Assert.False(cut.Instance.IsReady);
        Assert.Empty(JSInterop.Invocations);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_InForm_DegradesToTextareaWithNameAndNoJs()
    {
        UsarStaticSsr();
        var modelo = new Modelo { Texto = "# Hola" };

        var cut = Render(b =>
        {
            b.OpenComponent<EditForm>(0);
            b.AddComponentParameter(1, nameof(EditForm.Model), modelo);
            b.AddComponentParameter(2, nameof(EditForm.FormName), "nota");
            b.AddComponentParameter(3, nameof(EditForm.ChildContent), (RenderFragment<EditContext>)(_ => c =>
            {
                c.OpenComponent<CodeEditor>(0);
                c.AddComponentParameter(1, nameof(CodeEditor.Value), modelo.Texto);
                c.AddComponentParameter(2, nameof(CodeEditor.ValueExpression),
                    Expresion(() => modelo.Texto));
                c.AddComponentParameter(3, nameof(CodeEditor.ReadOnly), true);
                c.AddComponentParameter(4, nameof(CodeEditor.Rows), 4);
                c.AddComponentParameter(5, nameof(CodeEditor.Class), "mi-editor");
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        var area = cut.Find("textarea");
        Assert.Equal("# Hola", area.GetAttribute("value") ?? area.TextContent);
        Assert.Equal("modelo.Texto", area.GetAttribute("name"));
        Assert.Equal("4", area.GetAttribute("rows"));
        Assert.True(area.HasAttribute("readonly"));
        Assert.Equal("false", area.GetAttribute("spellcheck"));
        Assert.Contains("p4b-code-editor-fallback", area.ClassList);
        Assert.Contains("font-monospace", area.ClassList);
        Assert.Contains("mi-editor", area.ClassList);
        Assert.Empty(cut.FindAll("div.p4b-code-editor"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithoutBind_RendersTextareaAnyway()
    {
        UsarStaticSsr();

        var cut = Render<CodeEditor>(p => p.Add(c => c.Value, "texto"));

        Assert.NotNull(cut.Find("textarea"));
    }

    [Fact]
    public void Prerender_RendersSameContainerAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Render<CodeEditor>(p => p
            .Add(c => c.Value, "texto")
            .Add(c => c.Id, "nota")
            .SetAssignedRenderMode(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer));

        var contenedor = cut.Find("div");
        Assert.Equal("nota", contenedor.Id);
        Assert.Equal("form-control p4b-code-editor", contenedor.GetAttribute("class"));
        Assert.Empty(contenedor.Children);
        Assert.Empty(JSInterop.Invocations);
    }

    // -----------------------------------------------------------------------------------------------------
    // Disposal
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task DisposeAsync_ReleasesEditorAndIsIdempotent()
    {
        var cut = Renderizar();

        await cut.Instance.DisposeAsync();
        await cut.Instance.DisposeAsync();

        Assert.Single(_editor.Invocations[CodeEditor.DisposeFunction]);
        Assert.False(cut.Instance.IsReady);
        Assert.Empty(await cut.Instance.OnCompletionRequested("x", null, "x", 1, 2, @explicit: true));
    }

    [Fact]
    public async Task DisposeAsync_DisconnectedCircuit_DoesNotThrow()
    {
        _modulo = JSInterop.SetupModule(CodeEditor.ModulePath);
        _editor = _modulo.SetupModule(CodeEditor.CreateFunction, _ => true);
        _editor.SetupVoid(CodeEditor.DisposeFunction).SetException(new JSDisconnectedException("Circuito cerrado"));
        var cut = Render<CodeEditor>();

        var excepcion = await Record.ExceptionAsync(() => cut.Instance.DisposeAsync().AsTask());

        Assert.Null(excepcion);
    }

    private sealed class Modelo
    {
        [Required]
        public string? Texto { get; set; }
    }

    // Types the lambda: AddComponentParameter receives an object.
    private static System.Linq.Expressions.Expression<Func<string?>> Expresion(System.Linq.Expressions.Expression<Func<string?>> expresion) => expresion;
}
