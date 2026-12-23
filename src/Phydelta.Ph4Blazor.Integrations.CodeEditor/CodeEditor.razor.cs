using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.CodeEditor;

/// <summary>
/// Plain text editor with syntax highlighting on <b>CodeMirror 6</b> (bundled in this package, no CDN): Markdown, YAML,
/// JSON or text, with <c>@bind-Value</c> (with a configurable wait), <see cref="EditForm"/> validation, autocompletion
/// served from C# (<see cref="CompletionProvider"/>), per-line diagnostics (<see cref="Diagnostics"/>), and commands from C#
/// (<see cref="InsertAsync"/>, <see cref="WrapSelectionAsync"/>, <see cref="GoToLineAsync"/>, <see cref="FocusAsync"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;FormField Label="Note"&gt;
///   &lt;CodeEditor @bind-Value="note.Text" Language="CodeEditorLanguage.Markdown" LineWrapping="true"
///               CompletionTriggers="@(["[[", "#"])" CompletionProvider="SuggestAsync" Diagnostics="errors" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Value.</b> The text reaches <see cref="FormControlBase{TValue}.ValueChanged"/> when the user stops typing for
/// <see cref="Debounce"/> (300 ms by default) and always when leaving the editor, so the value is up to date
/// when the form is submitted. A new <see cref="FormControlBase{TValue}.Value"/> from outside is applied as a minimal change
/// (only the part that differs from the current text): the cursor, selection and scroll outside that part are kept, the
/// diagnostics are repositioned, and the change is a step of its own in the history (Ctrl+Z undoes it). If the user has
/// typed something that had not yet reached <see cref="FormControlBase{TValue}.ValueChanged"/> when the value was
/// calculated, it is not lost: the external change is combined with it, and the resulting text reaches
/// <see cref="FormControlBase{TValue}.ValueChanged"/>. The external value itself is not sent back.</para>
/// <para><b>Forms.</b> Inside an <see cref="EditForm"/> it notifies the <see cref="EditContext"/> on each change, and the
/// container carries the theme's validation classes (<see cref="IStyleProvider.FieldValidation"/>). Inside a
/// <see cref="FormField"/>, its label names the editor (and a click on it focuses the editor), and the help and errors are
/// linked with <c>aria-describedby</c>.</para>
/// <para><b>Accessibility and keyboard.</b> The editable area is a <c>contenteditable</c> with <c>role="textbox"</c>,
/// <c>aria-multiline</c>, a name (<see cref="AriaLabel"/> or the label of the <see cref="FormField"/>), and
/// <c>aria-invalid</c>/<c>aria-readonly</c> when applicable. Tab leaves the editor (it does not indent) unless
/// <see cref="TabIndents"/> is set; even then, Esc followed by Tab, or Ctrl+M (Shift+Alt+M on macOS), give Tab back its
/// focus-moving function. Shortcuts: Ctrl+Space (suggestions), Ctrl+F (find), Ctrl+Alt+G (go to line), F8 (next diagnostic),
/// Ctrl+Shift+M (diagnostics panel), Ctrl+Z/Ctrl+Y (undo and redo), Ctrl+/ (comment), and Ctrl+[ / Ctrl+] (indent). Full
/// table in the package's README.</para>
/// <para><b>Theme.</b> Follows the <see cref="ThemeState"/> (light, dark or the system's) and takes its colors from the CSS
/// variables of the active theme, with the classes of <see cref="IStyleProvider.CodeEditor"/>.</para>
/// <para><b>Render modes.</b> In Static SSR it degrades to a <c>&lt;textarea&gt;</c>
/// (<see cref="IStyleProvider.CodeEditorFallback"/>) with the <c>name</c> of <c>@bind-Value</c>, which is sent with the
/// form: no highlighting, autocompletion or diagnostics. In prerendering the empty container is painted (the same markup as
/// in interactive mode) and the editor appears when the module loads, after the first interactive render.</para>
/// <para><b>CSP.</b> The module (<c>CodeEditor.razor.js</c>) and CodeMirror (<c>vendor/codemirror/codemirror.js</c>) are
/// same-origin files. CodeMirror injects its base styles with a <c>&lt;style&gt;</c>: with <c>style-src 'self'</c> it must
/// be allowed with a nonce (<c>style-src 'self' 'nonce-…'</c>) that the editor takes from <see cref="Nonce"/> or from
/// <c>&lt;meta property="csp-nonce" nonce="…"&gt;</c>. See <c>docs/csp.md</c>.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and the additional attributes go to the
/// container (in Static SSR, to the <c>&lt;textarea&gt;</c>). Height: the CSS variables <c>--p4b-code-editor-min-height</c>
/// and <c>--p4b-code-editor-max-height</c> (for example, in <c>Style</c> or in a class of your own). Do not apply
/// <c>@rendermode</c> to this component (it receives delegates): put it on the page or in a component of your own.</para>
/// </remarks>
public partial class CodeEditor : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Integrations.CodeEditor/CodeEditor.razor.js";
    internal const string CreateFunction = "create";
    internal const string SetValueFunction = "setValue";
    internal const string SetOptionsFunction = "setOptions";
    internal const string SetDiagnosticsFunction = "setDiagnostics";
    internal const string SetDarkFunction = "setDark";
    internal const string InsertFunction = "insert";
    internal const string WrapFunction = "wrap";
    internal const string GoToLineFunction = "goToLine";
    internal const string FocusFunction = "focus";
    internal const string StartCompletionFunction = "startCompletion";
    internal const string DisposeFunction = "dispose";

    // CodeMirror phrases (EditorState.phrases) and their translation key (ADR-007).
    internal static readonly IReadOnlyList<(string Phrase, string Key)> Phrases =
    [
        ("Control character", Ph4TextKeys.CodeEditorControlCharacter),
        ("Selection deleted", Ph4TextKeys.CodeEditorSelectionDeleted),
        ("Folded lines", Ph4TextKeys.CodeEditorFoldedLines),
        ("Unfolded lines", Ph4TextKeys.CodeEditorUnfoldedLines),
        ("to", Ph4TextKeys.CodeEditorTo),
        ("folded code", Ph4TextKeys.CodeEditorFoldedCode),
        ("unfold", Ph4TextKeys.CodeEditorUnfold),
        ("Fold line", Ph4TextKeys.CodeEditorFoldLine),
        ("Unfold line", Ph4TextKeys.CodeEditorUnfoldLine),
        ("Find", Ph4TextKeys.CodeEditorFind),
        ("Replace", Ph4TextKeys.CodeEditorReplace),
        ("next", Ph4TextKeys.CodeEditorNext),
        ("previous", Ph4TextKeys.CodeEditorPrevious),
        ("all", Ph4TextKeys.CodeEditorAll),
        ("match case", Ph4TextKeys.CodeEditorMatchCase),
        ("regexp", Ph4TextKeys.CodeEditorRegexp),
        ("by word", Ph4TextKeys.CodeEditorByWord),
        ("replace", Ph4TextKeys.CodeEditorReplaceOne),
        ("replace all", Ph4TextKeys.CodeEditorReplaceAll),
        ("close", Ph4TextKeys.CodeEditorClose),
        ("current match", Ph4TextKeys.CodeEditorCurrentMatch),
        ("on line", Ph4TextKeys.CodeEditorOnLine),
        ("replaced match on line $", Ph4TextKeys.CodeEditorReplacedMatchOnLine),
        ("replaced $ matches", Ph4TextKeys.CodeEditorReplacedMatches),
        ("Go to line", Ph4TextKeys.CodeEditorGoToLine),
        ("go", Ph4TextKeys.CodeEditorGo),
        ("Diagnostics", Ph4TextKeys.CodeEditorDiagnostics),
        ("No diagnostics", Ph4TextKeys.CodeEditorNoDiagnostics),
        ("Completions", Ph4TextKeys.CodeEditorCompletions),
    ];

    private readonly Expression<Func<string?>> _ownExpression;
    private ElementReference _host;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private ThemeState? _themeState;
    private CancellationTokenSource? _completionCts;
    private bool _initStarted;
    private volatile bool _disposed;

    // Value: the last Value received and the text the editor has (the one sent to ValueChanged or the last one set in it).
    // The editor text is only replaced when Value changes from outside.
    private string? _lastValue;
    private string? _editorValue;
    private bool _valuePending;

    // Version of _editorValue (#129): those sent by the editor are positive and those set by .NET are negative (the initial
    // one, 0). Each external Value carries the version it was computed on, so the editor does not lose what the user
    // has typed in the meantime.
    private long _editorVersion;
    private long _pendingBase;
    private long _lastSetVersion;

    private EditorOptions? _sentOptions;
    private string? _sentPhrasesCulture;
    private IReadOnlyList<CodeDiagnostic>? _sentDiagnostics;
    private bool _diagnosticsDirty;
    private bool? _sentDark;

    /// <summary>Creates the component.</summary>
    public CodeEditor()
    {
        _ownExpression = () => Value;
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>Language: syntax highlighting, indentation and its own keys. By default <see cref="CodeEditorLanguage.PlainText"/>.</summary>
    [Parameter] public CodeEditorLanguage Language { get; set; }

    /// <summary>Line numbers in the margin (and the diagnostics margin). By default, yes.</summary>
    [Parameter] public bool ShowLineNumbers { get; set; } = true;

    /// <summary>Wraps long lines instead of scrolling horizontally (recommended in Markdown).</summary>
    [Parameter] public bool LineWrapping { get; set; }

    /// <summary>Text shown when the editor is empty.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>
    /// Wait from the last keystroke until the text is sent to <c>ValueChanged</c>. By default 300 ms;
    /// <see cref="TimeSpan.Zero"/> sends each change. When leaving the editor, anything pending is always sent.
    /// </summary>
    [Parameter] public TimeSpan Debounce { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>
    /// Suggestion provider, asynchronous: receives a <see cref="CodeCompletionContext"/> (text before the cursor, trigger and
    /// query) and returns the suggestions already filtered (empty to show no list). The <see cref="CancellationToken"/> is
    /// canceled if another request arrives before it finishes. Without a provider there is no autocompletion.
    /// </summary>
    [Parameter] public Func<CodeCompletionContext, CancellationToken, Task<IEnumerable<CodeCompletionItem>>>? CompletionProvider { get; set; }

    /// <summary>
    /// Texts that open autocompletion when typed (for example <c>"[["</c>, <c>"[@"</c>, <c>"#"</c>). The query is what is typed
    /// after them, on the same line: it ends at the closing bracket if the trigger starts with a bracket (<c>"[["</c> →
    /// <c>"]"</c>) and at a space if not. Without triggers, suggestions are made on the word being typed; with them, only after
    /// a trigger. Ctrl+Space requests suggestions in any case.
    /// </summary>
    [Parameter] public IReadOnlyList<string>? CompletionTriggers { get; set; }

    /// <summary>
    /// Validation marks (line, column, severity, message) painted in the margin and underlining the text. A new list replaces
    /// the previous one (compared by content). They are repositioned while editing, until the next one.
    /// </summary>
    [Parameter] public IReadOnlyList<CodeDiagnostic>? Diagnostics { get; set; }

    /// <summary>
    /// Tab indents instead of moving focus. To leave the editor with the keyboard: Esc and then Tab, or Ctrl+M (Shift+Alt+M
    /// on macOS) to toggle. Off by default, so as not to trap focus.
    /// </summary>
    [Parameter] public bool TabIndents { get; set; }

    /// <summary>Accessible name of the editor. Without it, the label of the containing <see cref="FormField"/>.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Visible lines of the <c>&lt;textarea&gt;</c> that replaces the editor in Static SSR. By default 10.</summary>
    [Parameter] public int Rows { get; set; } = 10;

    /// <summary>
    /// CSP nonce for the <c>&lt;style&gt;</c> that CodeMirror injects (the one from the request that loaded the page). Without
    /// it, the one from <c>&lt;meta property="csp-nonce" nonce="…"&gt;</c>, if present. It is only needed with
    /// <c>style-src</c> without <c>'unsafe-inline'</c>; see <c>docs/csp.md</c>.
    /// </summary>
    [Parameter] public string? Nonce { get; set; }

    /// <summary>Whether the editor is already mounted (interactive, after the module loads).</summary>
    public bool IsReady => _handle is not null;

    /// <summary>Classes of the interactive editor's container.</summary>
    protected string? ContainerClass => ControlClass(new CssBuilder(StyleProvider.CodeEditor(IsReadOnly || IsDisabled))
        .AddClass(FieldCssClass)
        .Build());

    // Classes of the form's FieldCssClassProvider (with the theme's, is-valid/is-invalid). InputBase sets them on the
    // Blazor controls; there is none here, so the component sets them.
    private string? FieldCssClass =>
        EditContext is not null && FieldIdentifier is { } campo ? EditContext.FieldCssClass(campo) : null;

    private string? PlaceholderOrDefault => Placeholder ?? EffectivePlaceholder;

    // In Static SSR the FormField label already names the <textarea> (for/id): aria-label only if given.
    private string? AccessibleLabel => AriaLabel;

    private string? EditorLabel => AriaLabel ?? FormField?.Label;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _lastValue = Value;
        _editorValue = Value;
        _themeState = Services.GetService<ThemeState>();
        if (_themeState is not null)
        {
            _themeState.Changed += OnThemeChanged;
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (!string.Equals(Value, _lastValue, StringComparison.Ordinal))
        {
            _lastValue = Value;
            if (!string.Equals(Value, _editorValue, StringComparison.Ordinal))
            {
                if (!_valuePending)
                {
                    _pendingBase = _editorVersion;
                }

                _editorValue = Value;
                _valuePending = true;
            }
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed || !RendererInfo.IsInteractive)
        {
            return;
        }

        try
        {
            if (!_initStarted)
            {
                _initStarted = true;
                _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
                if (_disposed)
                {
                    return;
                }

                _callbacks ??= DotNetObjectReference.Create(new JsCallbacks(this));
                var options = BuildOptions();
                var dark = _themeState?.IsDark ?? false;
                var diagnostics = Diagnostics;
                var js = options.ToJs();
                var valueSent = _editorValue;
                js.Value = valueSent ?? "";
                js.Nonce = Nonce;
                js.Phrases = BuildPhrases();
                js.Dark = dark;
                js.Diagnostics = ToJs(diagnostics);
                _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _host, _callbacks, js);
                _sentOptions = options;
                _sentPhrasesCulture = UICulture.Name;
                _sentDark = dark;
                _sentDiagnostics = diagnostics;
                // If Value changed while it was being created, SyncAsync sets it.
                _valuePending = !string.Equals(_editorValue, valueSent, StringComparison.Ordinal);
                if (_disposed)
                {
                    await DisposeHandleAsync();
                    return;
                }
            }
            else if (_handle is null)
            {
                // Module still loading: whatever changes meanwhile is applied when it finishes.
                return;
            }

            await SyncAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // Without the module there is no editor: the container stays empty.
        }
    }

    // Brings the editor what has changed since the last render: value, options, diagnostics and theme.
    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private async Task SyncAsync()
    {
        if (_handle is null)
        {
            return;
        }

        if (_valuePending)
        {
            _valuePending = false;
            var version = --_lastSetVersion;
            var @base = _pendingBase;
            _editorVersion = version;
            await _handle.InvokeVoidAsync(SetValueFunction, _editorValue ?? "", @base, version);
            // The diagnostics refer to the new text: they are placed again.
            _diagnosticsDirty = true;
        }

        var options = BuildOptions();
        var phrasesChanged = !string.Equals(_sentPhrasesCulture, UICulture.Name, StringComparison.Ordinal);
        if (!options.Equals(_sentOptions) || phrasesChanged)
        {
            var js = options.ToJs();
            js.Phrases = phrasesChanged ? BuildPhrases() : null;
            await _handle.InvokeVoidAsync(SetOptionsFunction, js);
            _sentOptions = options;
            _sentPhrasesCulture = UICulture.Name;
        }

        if (_diagnosticsDirty || !SameDiagnostics(Diagnostics, _sentDiagnostics))
        {
            _diagnosticsDirty = false;
            var diagnostics = Diagnostics;
            // A single argument (the array), not one per diagnostic.
            await _handle.InvokeVoidAsync(SetDiagnosticsFunction, [ToJs(diagnostics)]);
            _sentDiagnostics = diagnostics;
        }

        var dark = _themeState?.IsDark ?? false;
        if (dark != _sentDark)
        {
            await _handle.InvokeVoidAsync(SetDarkFunction, dark);
            _sentDark = dark;
        }
    }

    private EditorOptions BuildOptions() => new(
        Language switch
        {
            CodeEditorLanguage.Markdown => "markdown",
            CodeEditorLanguage.Yaml => "yaml",
            CodeEditorLanguage.Json => "json",
            _ => "text",
        },
        IsReadOnly || IsDisabled,
        ShowLineNumbers,
        LineWrapping,
        PlaceholderOrDefault,
        Math.Max(0, (int)Debounce.TotalMilliseconds),
        CompletionProvider is not null,
        CompletionTriggers is { Count: > 0 } disparadores ? string.Join('\n', disparadores) : "",
        TabIndents,
        EditorLabel,
        DescribedBy,
        IsInvalid);

    private Dictionary<string, string> BuildPhrases()
    {
        var frases = new Dictionary<string, string>(Phrases.Count, StringComparer.Ordinal);
        foreach (var (frase, clave) in Phrases)
        {
            frases[frase] = GetText(clave);
        }

        return frases;
    }

    private static DiagnosticJs[] ToJs(IReadOnlyList<CodeDiagnostic>? diagnostics) =>
        diagnostics is null ? [] : [.. diagnostics.Select(d => new DiagnosticJs(d.Line, d.Column, d.EndLine, d.EndColumn,
            d.Message, d.Severity switch
            {
                CodeDiagnosticSeverity.Warning => "warning",
                CodeDiagnosticSeverity.Info => "info",
                CodeDiagnosticSeverity.Hint => "hint",
                _ => "error",
            }, d.Source))];

    // A null and an empty list are the same; otherwise they are compared by content (records compare by value).
    private static bool SameDiagnostics(IReadOnlyList<CodeDiagnostic>? a, IReadOnlyList<CodeDiagnostic>? b) =>
        ReferenceEquals(a, b) || (a ?? []).SequenceEqual(b ?? []);

    private void OnThemeChanged()
    {
        if (_handle is not null && (_themeState?.IsDark ?? false) != _sentDark)
        {
            _ = InvokeAsync(StateHasChanged);
        }
    }

    /// <summary>Internal use (JavaScript module): the user has changed the text.</summary>
    /// <param name="text">Full text of the editor.</param>
    /// <param name="version">Version of that text in the editor (positive).</param>
    internal Task OnEditorChanged(string text, long version) => InvokeAsync(async () =>
    {
        if (_disposed)
        {
            return;
        }

        text ??= "";
        // _lastValue does not change: if the parent does not bind the value, it keeps passing the same Value and the old
        // text must not be put back into the editor.
        _editorValue = text;
        _editorVersion = version;
        await ValueChanged.InvokeAsync(text);
        if (EditContext is not null && FieldIdentifier is { } campo)
        {
            EditContext.NotifyFieldChanged(campo);
        }
    });

    /// <summary>Internal use (JavaScript module): requests suggestions from the <see cref="CompletionProvider"/>.</summary>
    internal async Task<CodeCompletionItem[]> OnCompletionRequested(string textBeforeCursor, string? trigger, string query,
        int line, int column, bool @explicit)
    {
        var proveedor = CompletionProvider;
        if (proveedor is null || _disposed)
        {
            return [];
        }

        var anterior = _completionCts;
        _completionCts = new CancellationTokenSource();
        var token = _completionCts.Token;
        if (anterior is not null)
        {
            await anterior.CancelAsync();
            anterior.Dispose();
        }

        try
        {
            var contexto = new CodeCompletionContext(textBeforeCursor ?? "", trigger, query ?? "", line, column, @explicit);
            var elementos = await proveedor(contexto, token);
            return token.IsCancellationRequested || elementos is null ? [] : [.. elementos];
        }
        catch (OperationCanceledException)
        {
            return [];
        }
    }

    /// <summary>
    /// Inserts <paramref name="text"/> at the cursor (replacing the selection, if any) and focuses the editor. Does nothing if
    /// the editor is not mounted (<see cref="IsReady"/>).
    /// </summary>
    public ValueTask InsertAsync(string text) => InvokeHandleAsync(InsertFunction, text);

    /// <summary>
    /// Wraps the selection (or the cursor) between <paramref name="before"/> and <paramref name="after"/>, for example
    /// <c>WrapSelectionAsync("**", "**")</c> for bold in Markdown, and focuses the editor.
    /// </summary>
    public ValueTask WrapSelectionAsync(string before, string after) => InvokeHandleAsync(WrapFunction, before, after);

    /// <summary>Moves the cursor to line <paramref name="line"/> (from 1) and column <paramref name="column"/>, centers it in the view, and focuses the editor.</summary>
    public ValueTask GoToLineAsync(int line, int column = 1) => InvokeHandleAsync(GoToLineFunction, line, column);

    /// <summary>Focuses the editor.</summary>
    public ValueTask FocusAsync() => InvokeHandleAsync(FocusFunction);

    /// <summary>Opens autocompletion at the cursor (like Ctrl+Space).</summary>
    public ValueTask StartCompletionAsync() => InvokeHandleAsync(StartCompletionFunction);

    private async ValueTask InvokeHandleAsync(string function, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        try
        {
            await _handle.InvokeVoidAsync(function, args);
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }

    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private async Task DisposeHandleAsync()
    {
        var handle = _handle;
        _handle = null;
        if (handle is not null)
        {
            await handle.InvokeVoidAsync(DisposeFunction);
            await handle.DisposeAsync();
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && _themeState is not null)
        {
            _themeState.Changed -= OnThemeChanged;
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Dispose();
        _completionCts?.Cancel();
        _completionCts?.Dispose();
        try
        {
            await DisposeHandleAsync();
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already closed: the browser has released the objects.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }

        _callbacks?.Dispose();
        GC.SuppressFinalize(this);
    }

    // ----- Objects sent to the module (System.Text.Json, camelCase names) -----

    // Options compared between renders (the triggers, joined, so that the record equality works).
    internal sealed record EditorOptions(string Language, bool ReadOnly, bool LineNumbers, bool LineWrapping,
        string? Placeholder, int Debounce, bool Completion, string TriggersText, bool TabIndents, string? AriaLabel,
        string? AriaDescribedBy, bool Invalid)
    {
        public JsOptions ToJs() => new()
        {
            Language = Language,
            ReadOnly = ReadOnly,
            LineNumbers = LineNumbers,
            LineWrapping = LineWrapping,
            Placeholder = Placeholder,
            Debounce = Debounce,
            Completion = Completion,
            Triggers = TriggersText.Length == 0 ? [] : TriggersText.Split('\n'),
            TabIndents = TabIndents,
            AriaLabel = AriaLabel,
            AriaDescribedBy = AriaDescribedBy,
            Invalid = Invalid,
        };
    }

    // What create receives (everything) and setOptions (without Value, Nonce, Dark or Diagnostics; Phrases only if the culture changes).
    internal sealed class JsOptions
    {
        public string Language { get; init; } = "text";
        public bool ReadOnly { get; init; }
        public bool LineNumbers { get; init; }
        public bool LineWrapping { get; init; }
        public string? Placeholder { get; init; }
        public int Debounce { get; init; }
        public bool Completion { get; init; }
        public string[] Triggers { get; init; } = [];
        public bool TabIndents { get; init; }
        public string? AriaLabel { get; init; }
        public string? AriaDescribedBy { get; init; }
        public bool Invalid { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Value { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Nonce { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string>? Phrases { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Dark { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DiagnosticJs[]? Diagnostics { get; set; }
    }

    internal sealed record DiagnosticJs(int Line, int Column, int? EndLine, int? EndColumn, string Message, string Severity,
        string? Source);

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(CodeEditor owner)
    {
        /// <summary>Internal use (JavaScript module): the user has changed the text.</summary>
        /// <param name="text">Full text of the editor.</param>
        /// <param name="version">Version of that text in the editor.</param>
        [JSInvokable]
        public Task OnEditorChanged(string text, long version) => owner.OnEditorChanged(text, version);

        /// <summary>Internal use (JavaScript module): requests suggestions from the <see cref="CompletionProvider"/>.</summary>
        [JSInvokable]
        public Task<CodeCompletionItem[]> OnCompletionRequested(string textBeforeCursor, string? trigger, string query,
            int line, int column, bool @explicit) =>
            owner.OnCompletionRequested(textBeforeCursor, trigger, query, line, column, @explicit);
    }
}
