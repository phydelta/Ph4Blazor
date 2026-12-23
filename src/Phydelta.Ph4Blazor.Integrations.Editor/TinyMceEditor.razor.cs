using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.Editor;

/// <summary>
/// Rich text editor with <see href="https://www.tiny.cloud/docs/tinymce/latest/">TinyMCE</see> 8 and the theme's look:
/// <c>@bind-Value</c> with the HTML, <see cref="EditForm"/> validation (theme classes through <see cref="IStyleProvider"/>,
/// like the form controls), <see cref="FormField"/> (label, help and errors), read-only, configurable toolbar and plugins,
/// and light/dark mode that follows <see cref="ThemeState"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;EditForm Model="article" OnValidSubmit="Save"&gt;
///   &lt;DataAnnotationsValidator /&gt;
///   &lt;FormField Label="Body"&gt;
///     &lt;TinyMceEditor @bind-Value="article.Body" Height="300px" Placeholder="Write here…" /&gt;
///   &lt;/FormField&gt;
/// &lt;/EditForm&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>TinyMCE is provided by the application</b> (self-hosted, no CDN): register its path and license with
/// <c>AddPh4Blazor().AddTinyMceEditor(o =&gt; { o.ScriptPath = "lib/tinymce/tinymce.min.js"; o.LicenseKey = "gpl"; })</c>
/// (<see cref="TinyMceEditorOptions"/>). The package only brings this component, its JS module and the stylesheets for the
/// editor's look.</para>
/// <para><b>Markup.</b> A container (<see cref="IStyleProvider.RichTextEditor"/>, plus <c>is-invalid</c> with errors, and the
/// <c>class</c>, <c>style</c> and the rest of the attributes) with a <c>&lt;textarea&gt;</c>
/// (<see cref="IStyleProvider.FormInput"/>) that carries the label's <c>id</c>, the form's <c>name</c>,
/// <c>aria-describedby</c> and <c>aria-invalid</c>. With interactivity, TinyMCE visually replaces the <c>&lt;textarea&gt;</c>
/// with its box inside the container.</para>
/// <para><b>Render modes.</b> In Static SSR (and while there is no interactivity, or if TinyMCE cannot be loaded) the
/// <c>&lt;textarea&gt;</c> with the HTML remains: it is edited as text and sent with the form (<c>name</c>). Prerendering
/// gives the same markup; the editor is created on the first interactive render (module <c>TinyMceEditor.razor.js</c>).</para>
/// <para><b>Value.</b> The HTML returned by TinyMCE (<c>getContent()</c>, normalized: loose text becomes
/// <c>&lt;p&gt;…&lt;/p&gt;</c>). It is updated with TinyMCE's <c>change</c> event (on losing focus, on undo or redo, and at
/// each undo level) or, with <see cref="Immediate"/>, also while typing. The HTML is not sanitized: if you render it as a
/// <see cref="MarkupString"/>, sanitize it on the server.</para>
/// <para><b>CSP.</b> It loads TinyMCE and its stylesheets from the same origin and does not use <c>content_style</c>.
/// TinyMCE inserts a <c>&lt;style&gt;</c> in the iframe that a CSP without <c>'unsafe-inline'</c> blocks without
/// consequences (docs/csp.md).</para>
/// </remarks>
public partial class TinyMceEditor : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Integrations.Editor/TinyMceEditor.razor.js";
    internal const string StylesheetPath = "_content/Phydelta.Ph4Blazor.Integrations.Editor/css/tinymce-skin.css";
    internal const string ContentStylesheetPath = "_content/Phydelta.Ph4Blazor.Integrations.Editor/css/tinymce-content.css";
    internal const string CreateFunction = "create";
    internal const string SetContentFunction = "setContent";
    internal const string SetReadOnlyFunction = "setReadOnly";
    internal const string SetDisabledFunction = "setDisabled";
    internal const string SetInvalidFunction = "setInvalid";
    internal const string FocusFunction = "focus";
    internal const string DisposeFunction = "dispose";

    /// <summary>
    /// Default toolbar: undo and redo, formatting, alignment, lists and link.
    /// </summary>
    public const string DefaultToolbar =
        "undo redo | bold italic underline strikethrough | alignleft aligncenter alignright alignjustify | numlist bullist | link";

    /// <summary>Default plugins.</summary>
    public const string DefaultPlugins = "link image lists table media";

    private ElementReference _textarea;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<EditorCallbacks>? _callbacks;
    private volatile bool _disposed;
    private bool _busy;
    private string? _createdSignature;
    private string? _syncedValue;
    private bool _syncedReadOnly;
    private bool _syncedDisabled;
    private bool _syncedInvalid;
    private bool _themeSubscribed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? UICultureOverride { get; set; }

    /// <summary>
    /// Toolbar with TinyMCE's syntax (buttons separated by spaces and groups separated by <c>|</c>). By default
    /// <see cref="DefaultToolbar"/>; an empty string shows none.
    /// </summary>
    [Parameter] public string? Toolbar { get; set; } = DefaultToolbar;

    /// <summary>TinyMCE plugins separated by spaces. By default <see cref="DefaultPlugins"/>.</summary>
    [Parameter] public string? Plugins { get; set; } = DefaultPlugins;

    /// <summary>Whether the menu bar is shown. By default, no.</summary>
    [Parameter] public bool ShowMenuBar { get; set; }

    /// <summary>Menus of the menu bar (TinyMCE syntax, e.g. <c>"edit insert format table"</c>) with <see cref="ShowMenuBar"/>; without it, TinyMCE's.</summary>
    [Parameter] public string? MenuBar { get; set; }

    /// <summary>Whether the status bar is shown (element path, word counter, resize handle). By default, no.</summary>
    [Parameter] public bool ShowStatusBar { get; set; }

    /// <summary>
    /// Height of the TinyMCE box (with the toolbar), as a CSS value (<c>"300px"</c>, <c>"50vh"</c>). Without it, TinyMCE's
    /// default (200 px).
    /// </summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Rows of the <c>&lt;textarea&gt;</c> in Static SSR and prerendering. By default 8.</summary>
    [Parameter] public int Rows { get; set; } = 8;

    /// <summary>Example text when the editor is empty (<c>placeholder</c>, also on the <c>&lt;textarea&gt;</c>).</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>
    /// Accessible name of the editing area (TinyMCE's <c>iframe_aria_text</c> and the <c>aria-label</c> of the
    /// <c>&lt;textarea&gt;</c>). Without it, the label of the <see cref="FormField"/> (or TinyMCE's text).
    /// </summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>
    /// Whether the value is also updated while typing (with a wait of <see cref="Debounce"/>) and not only on
    /// TinyMCE's <c>change</c> event. By default, no.
    /// </summary>
    [Parameter] public bool Immediate { get; set; }

    /// <summary>Wait for <see cref="Immediate"/>. By default 300 ms.</summary>
    [Parameter] public TimeSpan Debounce { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>
    /// Language of TinyMCE's interface (code of its language package in <c>langs/</c>, e.g. <c>"es"</c>). Without it, the one
    /// from <see cref="TinyMceEditorOptions.Languages"/> that matches the culture (that of a <see cref="Ph4Culture"/> or
    /// <see cref="CultureInfo.CurrentUICulture"/>); if there is none, English.
    /// </summary>
    [Parameter] public string? Language { get; set; }

    /// <summary>
    /// Additional <c>tinymce.init</c> options (serializable to JSON; they take precedence over the component's), e.g.
    /// <c>{ ["block_formats"] = "Párrafo=p; Título=h2" }</c>. If the instance changes, the editor is created again.
    /// </summary>
    [Parameter] public IReadOnlyDictionary<string, object?>? Options { get; set; }

    /// <summary>Raised when TinyMCE has created the editor (on each creation).</summary>
    [Parameter] public EventCallback OnReady { get; set; }

    /// <summary>Whether the TinyMCE editor is created and connected.</summary>
    public bool IsReady => _handle is not null;

    private TinyMceEditorOptions EditorOptions =>
        Services.GetService<IOptions<TinyMceEditorOptions>>()?.Value ?? new TinyMceEditorOptions();

    private ThemeState? Theme => Services.GetService<ThemeState>();

    private CultureInfo UICulture => UICultureOverride ?? CultureInfo.CurrentUICulture;

    private string? WrapperClass => new CssBuilder(StyleProvider.RichTextEditor())
        .AddClass(StyleProvider.FieldValidation(valid: false), IsInvalid)
        .AddClass(CssClass)
        .Build();

    private string? TextAreaClass => new CssBuilder(StyleProvider.FormInput(CurrentSize))
        .AddClass(StyleProvider.FieldValidation(valid: false), IsInvalid)
        .Build();

    private string? EffectiveAriaLabel => AriaLabel ?? (string.IsNullOrEmpty(FormField?.Label) ? null : FormField.Label);

    // id, class and aria-describedby go to the <textarea> or are already combined; the rest (style, data-*, title…) go to the container.
    private IReadOnlyDictionary<string, object>? WrapperAttributes =>
        AdditionalAttributes?
            .Where(a => a.Key is not ("id" or "class" or "aria-describedby" or "name" or "placeholder"))
            .ToDictionary(a => a.Key, a => a.Value, StringComparer.OrdinalIgnoreCase);

    /// <summary>Sets the focus on the editor (or on the <c>&lt;textarea&gt;</c> if TinyMCE has not been created).</summary>
    [SuppressMessage("Usage", "BL0016", Justification = "Como ElementReference.FocusAsync: las excepciones de interop llegan a quien llama.")]
    public async ValueTask FocusAsync()
    {
        if (_handle is not null)
        {
            await _handle.InvokeVoidAsync(FocusFunction);
        }
        else
        {
            await _textarea.FocusAsync();
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (RendererInfo.IsInteractive && Theme is { } theme)
        {
            theme.Changed += OnThemeChanged;
            _themeSubscribed = true;
        }
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, out string? result, [NotNullWhen(false)] out string? validationErrorMessage)
    {
        result = value;
        validationErrorMessage = null;
        return true;
    }

    private void OnTextAreaChange(ChangeEventArgs e) => CurrentValueAsString = e.Value as string;

    private void OnThemeChanged() => _ = InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed || _busy)
        {
            return;
        }

        _busy = true;
        try
        {
            // First time, or a change in something TinyMCE only reads on creation (toolbar, language, dark theme, RTL…).
            var config = BuildConfig(out var signature);
            if (!string.Equals(signature, _createdSignature, StringComparison.Ordinal))
            {
                await CreateAsync(config, signature);
                return;
            }

            if (_handle is null)
            {
                return;
            }

            if (!string.Equals(CurrentValueAsString, _syncedValue, StringComparison.Ordinal))
            {
                _syncedValue = CurrentValueAsString;
                await _handle.InvokeVoidAsync(SetContentFunction, _syncedValue ?? string.Empty);
            }

            if (IsReadOnly != _syncedReadOnly)
            {
                _syncedReadOnly = IsReadOnly;
                await _handle.InvokeVoidAsync(SetReadOnlyFunction, IsReadOnly);
            }

            if (IsDisabled != _syncedDisabled)
            {
                _syncedDisabled = IsDisabled;
                await _handle.InvokeVoidAsync(SetDisabledFunction, IsDisabled);
            }

            if (IsInvalid != _syncedInvalid)
            {
                _syncedInvalid = IsInvalid;
                await _handle.InvokeVoidAsync(SetInvalidFunction, _syncedInvalid);
            }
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
            // Without TinyMCE (wrong path configured, file missing) the <textarea> stays and keeps working.
        }
        finally
        {
            _busy = false;
        }
    }

    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private async Task CreateAsync(Dictionary<string, object?> config, string signature)
    {
        _createdSignature = signature;
        if (_handle is not null)
        {
            var anterior = _handle;
            _handle = null;
            await anterior.InvokeVoidAsync(DisposeFunction);
            await anterior.DisposeAsync();
        }

        _module ??= await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
        if (_disposed)
        {
            return;
        }

        _callbacks ??= DotNetObjectReference.Create(new EditorCallbacks(this));
        _syncedValue = CurrentValueAsString;
        _syncedReadOnly = IsReadOnly;
        _syncedDisabled = IsDisabled;
        _syncedInvalid = IsInvalid;
        var handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _textarea, _callbacks, config);
        if (_disposed)
        {
            await handle.InvokeVoidAsync(DisposeFunction);
            await handle.DisposeAsync();
            return;
        }

        _handle = handle;
        await OnReady.InvokeAsync();

        // Whatever changed while it was being created (value, state or configuration) is applied on the next render.
        _ = BuildConfig(out var firma);
        if (!string.Equals(firma, signature, StringComparison.Ordinal)
            || !string.Equals(CurrentValueAsString, _syncedValue, StringComparison.Ordinal)
            || IsReadOnly != _syncedReadOnly || IsDisabled != _syncedDisabled || IsInvalid != _syncedInvalid)
        {
            StateHasChanged();
        }
    }

    /// <summary>Configuration for the module and its signature: if the signature changes, the editor is created again.</summary>
    internal Dictionary<string, object?> BuildConfig(out string signature)
    {
        var options = EditorOptions;
        var scriptPath = string.IsNullOrWhiteSpace(options.ScriptPath) ? TinyMceEditorOptions.DefaultScriptPath : options.ScriptPath;
        var language = Language ?? ResolveLanguage(UICulture, options.Languages);
        var theme = Theme;
        var dark = theme?.IsDark ?? false;
        var rtl = theme?.Settings.IsRtl ?? false;
        object menubar = ShowMenuBar ? (string.IsNullOrWhiteSpace(MenuBar) ? true : MenuBar) : false;

        var config = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["scriptUrl"] = scriptPath,
            ["stylesheetUrl"] = StylesheetPath,
            ["contentCssUrl"] = ContentStylesheetPath,
            ["licenseKey"] = options.LicenseKey,
            ["language"] = language,
            ["languageUrl"] = language is null ? null : LanguageUrl(scriptPath, language),
            ["toolbar"] = Toolbar ?? string.Empty,
            ["plugins"] = Plugins ?? string.Empty,
            ["menubar"] = menubar,
            ["statusbar"] = ShowStatusBar,
            ["height"] = Height,
            ["placeholder"] = Placeholder,
            ["ariaLabel"] = EffectiveAriaLabel,
            ["rtl"] = rtl,
            ["dark"] = dark,
            ["readOnly"] = IsReadOnly,
            ["disabled"] = IsDisabled,
            ["invalid"] = IsInvalid,
            ["immediate"] = Immediate,
            ["debounce"] = Math.Max(0, (int)Debounce.TotalMilliseconds),
            ["options"] = Options,
        };

        signature = string.Join('\u001f',
            scriptPath, options.LicenseKey, language, Toolbar, Plugins, menubar, ShowStatusBar, Height, Placeholder,
            EffectiveAriaLabel, rtl, dark, Immediate, Debounce,
            Options is null ? "" : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Options).ToString(CultureInfo.InvariantCulture));
        return config;
    }

    /// <summary>
    /// TinyMCE language code for <paramref name="culture"/> among the available ones: the full name (<c>pt-BR</c> or
    /// <c>pt_BR</c>), its parent cultures and the two-letter code; <see langword="null"/> if there is none.
    /// </summary>
    internal static string? ResolveLanguage(CultureInfo culture, IEnumerable<string> available)
    {
        var disponibles = available.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
        if (disponibles.Count == 0)
        {
            return null;
        }

        for (var c = culture; !string.IsNullOrEmpty(c.Name); c = c.Parent)
        {
            foreach (var candidato in new[] { c.Name, c.Name.Replace('-', '_') })
            {
                var encontrado = disponibles.FirstOrDefault(l => string.Equals(l, candidato, StringComparison.OrdinalIgnoreCase));
                if (encontrado is not null)
                {
                    return encontrado;
                }
            }
        }

        // For example es-ES without "es" but with "es_MX": any one of the same language.
        var idioma = culture.TwoLetterISOLanguageName;
        return disponibles.FirstOrDefault(l => l.StartsWith(idioma + "-", StringComparison.OrdinalIgnoreCase)
            || l.StartsWith(idioma + "_", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Path of the language package: <c>langs/{code}.js</c> in the folder of <c>tinymce.min.js</c>.</summary>
    internal static string LanguageUrl(string scriptPath, string language)
    {
        var fin = scriptPath.IndexOfAny(['?', '#']);
        var ruta = fin >= 0 ? scriptPath[..fin] : scriptPath;
        var barra = ruta.LastIndexOf('/');
        var carpeta = barra >= 0 ? ruta[..(barra + 1)] : string.Empty;
        return $"{carpeta}langs/{language}.js";
    }

    private Task OnEditorChangeAsync(string? html)
    {
        _syncedValue = html;
        CurrentValueAsString = html;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_themeSubscribed && Theme is { } theme)
        {
            theme.Changed -= OnThemeChanged;
        }

        Dispose(disposing: true);
        using var callbacks = _callbacks;
        try
        {
            if (_handle is not null)
            {
                await _handle.InvokeVoidAsync(DisposeFunction);
                await _handle.DisposeAsync();
            }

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
        finally
        {
            _handle = null;
            _module = null;
            _callbacks = null;
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class EditorCallbacks(TinyMceEditor owner)
    {
        /// <summary>The content has changed in the editor.</summary>
        [JSInvokable("OnChangeAsync")]
        public Task OnChangeAsync(string? html) => owner.InvokeAsync(() => owner.OnEditorChangeAsync(html));
    }
}
