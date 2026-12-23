using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor.Integrations.Diagrams;

/// <summary>
/// Mermaid diagram (<see href="https://mermaid.js.org"/>) from its text: flowchart, sequence, class, state,
/// entity-relationship, Gantt, pie, mindmap, timeline…, with the theme's look.
/// </summary>
/// <remarks>
/// <para><b>Text.</b> <see cref="Definition"/>. When it changes, the diagram is drawn again after
/// <see cref="RenderDelay"/> (so as not to redraw on every keystroke with a live editor). If the text has a syntax error,
/// the last valid diagram is kept, the error is shown below it (<see cref="ShowErrors"/>), and it is reported with
/// <see cref="OnError"/>.</para>
/// <para><b>Theme.</b> With <see cref="MermaidTheme.Auto"/> (by default) the colors and the font come from the active theme
/// (<c>--p4b-theme-*</c>, with <c>--bs-*</c> fallback) and are recalculated when switching between light and dark. Each
/// variable of Mermaid's <c>base</c> theme can be changed with a <c>--p4b-mermaid-*</c> custom property (for example,
/// <c>--p4b-mermaid-primary-color</c>) or with <see cref="ThemeVariables"/>.</para>
/// <para><b>Security and CSP.</b> Mermaid works with <c>securityLevel: 'strict'</c> (no HTML or scripts in the labels) and
/// SVG text labels. The configuration written in the diagram (<c>%%{init: …}%%</c> directives, <c>config</c> in the
/// frontmatter) cannot change the protected keys (<see cref="MermaidDiagramOptions.DefaultSecureKeys"/>: HTML labels,
/// DOMPurify configuration, injected CSS, fonts…), and with <see cref="AllowDiagramConfiguration"/> set to
/// <see langword="false"/> it is ignored completely. It works with the strict CSP of <c>docs/csp.md</c> without a nonce: the
/// module diverts the styles that Mermaid puts in the SVG to an adopted stylesheet (CSSOM).</para>
/// <para><b>JavaScript.</b> The collocated module <c>MermaidDiagram.razor.js</c> and Mermaid (bundled in the package,
/// <c>_content/Phydelta.Ph4Blazor.Integrations.Diagrams/vendor/mermaid/</c>; see <c>scripts/actualizar-mermaid.mjs</c>) are
/// loaded on the first interactive render; each diagram type loads its part on demand. It does not include the ELK layout
/// engine (Mermaid 12's default, EPL-2.0): diagrams are laid out with <c>dagre</c>, unless the application hosts ELK and
/// registers it in <see cref="MermaidDiagramOptions.LayoutLoaders"/> (<c>AddMermaidDiagrams</c>).</para>
/// <para><b>Render modes.</b> In <b>Static SSR</b> the diagram's text is shown in a <c>&lt;pre&gt;</c>. In prerendering, a
/// placeholder whose text is hidden from view (for screen readers and search engines) until interactivity arrives and the
/// diagram is drawn.</para>
/// <para><b>Accessibility.</b> The diagram is <c>role="img"</c> with <see cref="Title"/> (or the text's <c>accTitle</c>, or
/// "Diagram" (es: "Diagrama")) and <see cref="Description"/> (or the <c>accDescr</c>). With <see cref="OnNodeClick"/> it is a
/// <c>role="group"</c>, and each node is a focusable button that is activated with Enter or Space.</para>
/// </remarks>
public sealed partial class MermaidDiagram : Ph4ComponentBase, IAsyncDisposable
{
    /// <summary>Mermaid version bundled in the package.</summary>
    public const string MermaidVersion = "12.4.1";

    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Integrations.Diagrams/MermaidDiagram.razor.js";
    internal const string CreateFunction = "create";
    internal const string RenderFunction = "render";
    internal const string SetOptionsFunction = "setOptions";
    internal const string RefreshThemeFunction = "refreshTheme";
    internal const string SvgFunction = "svg";
    internal const string CopyTextFunction = "copyText";
    internal const string DownloadSvgFunction = "downloadSvg";
    internal const string DownloadPngFunction = "downloadPng";
    internal const string DisposeFunction = "dispose";

    private static readonly TimeSpan CopiedFeedback = TimeSpan.FromSeconds(2);

    private readonly string _descriptionId = "p4b-mermaid-desc-" + Guid.NewGuid().ToString("N")[..8];
    private ElementReference _host;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private CancellationTokenSource? _debounce;
    private bool _attaching;
    private volatile bool _disposed;
    private bool _themeSubscribed;
    private bool _rendered;
    private bool _copied;
    private int _renderVersion;
    private string? _sentDefinition;
    private string? _sentOptions;
    private string? _accTitle;
    private string? _accDescription;
    private MermaidErrorEventArgs? _error;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private ThemeState ThemeState { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>Text of the diagram in Mermaid syntax. If it is empty or <see langword="null"/>, nothing is drawn.</summary>
    [Parameter] public string? Definition { get; set; }

    /// <summary>
    /// Accessible name of the diagram. Without a value, the text's <c>accTitle</c> or "Diagram" (es: "Diagrama")
    /// (<see cref="Ph4TextKeys.MermaidDiagramLabel"/>).
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Accessible description (<c>aria-describedby</c>). Without a value, the text's <c>accDescr</c>.</summary>
    [Parameter] public string? Description { get; set; }

    /// <summary>Theme. By default, <see cref="MermaidTheme.Auto"/> (the library's, light or dark).</summary>
    [Parameter] public MermaidTheme Theme { get; set; }

    /// <summary>
    /// Mermaid theme variables (<c>primaryColor</c>, <c>lineColor</c>, <c>fontFamily</c>…) applied on top of the theme's
    /// ones. Values can use <c>var(--…)</c> (they are resolved with the active scheme). They are compared by reference: assign
    /// a new dictionary to apply changes.
    /// </summary>
    [Parameter] public IReadOnlyDictionary<string, string>? ThemeVariables { get; set; }

    /// <summary>
    /// Wait from the last change of <see cref="Definition"/> until it is drawn again. By default, 300 ms;
    /// <see cref="TimeSpan.Zero"/>, immediately. The first drawing does not wait.
    /// </summary>
    [Parameter] public TimeSpan RenderDelay { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>Whether syntax errors are shown below the diagram. By default, yes.</summary>
    [Parameter] public bool ShowErrors { get; set; } = true;

    /// <summary>Whether the bar with "Copy code" (es: "Copiar código"), "Download SVG" (es: "Descargar SVG") and "Download PNG" (es: "Descargar PNG") is shown.</summary>
    [Parameter] public bool ShowToolbar { get; set; }

    /// <summary>Name of the downloaded files, without extension. By default, <c>diagram</c>.</summary>
    [Parameter] public string FileName { get; set; } = "diagram";

    /// <summary>Scale of the exported PNG relative to the diagram's size. By default, 2.</summary>
    [Parameter] public double PngScale { get; set; } = 2;

    /// <summary>
    /// Whether the diagram goes inside a <see cref="ZoomPanViewer"/> (zoom, pan, full screen): for large diagrams.
    /// </summary>
    [Parameter] public bool Zoomable { get; set; }

    /// <summary>Height of the viewer with <see cref="Zoomable"/> (<c>"24rem"</c>, <c>"60vh"</c>). Without a value, the viewer's.</summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Click (or Enter/Space) on a node. With a handler, the nodes are focusable buttons.</summary>
    [Parameter] public EventCallback<MermaidNodeClickEventArgs> OnNodeClick { get; set; }

    /// <summary>Syntax error or drawing error.</summary>
    [Parameter] public EventCallback<MermaidErrorEventArgs> OnError { get; set; }

    /// <summary>Raised each time a valid diagram is drawn.</summary>
    [Parameter] public EventCallback OnRendered { get; set; }

    /// <summary>
    /// Layout engine of this diagram if its text does not choose one: <c>dagre</c>, <c>layered</c>, or one registered in
    /// <see cref="MermaidDiagramOptions.LayoutLoaders"/> such as <c>elk</c>. Without a value,
    /// <see cref="MermaidDiagramOptions.Layout"/> (<c>dagre</c> by default).
    /// </summary>
    [Parameter] public string? Layout { get; set; }

    /// <summary>
    /// Whether the text can change Mermaid's configuration with <c>%%{init: …}%%</c> directives and the <c>config</c> key of
    /// its frontmatter (except the protected keys). With <see langword="false"/> both are ignored and the frontmatter
    /// <c>title</c> is kept: for text that is not trusted. Without a value,
    /// <see cref="MermaidDiagramOptions.AllowDiagramConfiguration"/> (<see langword="true"/> by default).
    /// </summary>
    [Parameter] public bool? AllowDiagramConfiguration { get; set; }

    /// <summary>Whether the diagram is created in the browser.</summary>
    public bool IsReady => _handle is not null;

    /// <summary>The last error (or <see langword="null"/> if the last text was valid).</summary>
    public MermaidErrorEventArgs? Error => _error;

    private bool Clickable => OnNodeClick.HasDelegate;

    private string Label => Title ?? _accTitle ?? GetText(Ph4TextKeys.MermaidDiagramLabel);

    private string? DescriptionText => Description ?? _accDescription;

    private string ErrorTitle => _error?.Line is { } line
        ? FormatText(Ph4TextKeys.MermaidDiagramErrorLine, line)
        : GetText(Ph4TextKeys.MermaidDiagramError);

    /// <summary>Draws again now, without waiting for <see cref="RenderDelay"/>.</summary>
    public Task RenderAsync()
    {
        _debounce?.Cancel();
        return RenderNowAsync(force: true);
    }

    /// <summary>
    /// The diagram's SVG, with its styles inside (to save it or embed it), or <see langword="null"/> if there is no diagram.
    /// </summary>
    public async Task<string?> GetSvgAsync()
    {
        if (_handle is null || _disposed)
        {
            return null;
        }

        try
        {
            return await _handle.InvokeAsync<string?>(SvgFunction);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            return null;
        }
    }

    /// <summary>Downloads the diagram as SVG. Returns <see langword="false"/> if there is no diagram.</summary>
    /// <param name="fileName">File name; without a value, <see cref="FileName"/><c>.svg</c>.</param>
    public Task<bool> DownloadSvgAsync(string? fileName = null) =>
        InvokeHandleAsync(DownloadSvgFunction, fileName ?? $"{FileName}.svg");

    /// <summary>Downloads the diagram as PNG. Returns <see langword="false"/> if there is no diagram or it could not be generated.</summary>
    /// <param name="fileName">File name; without a value, <see cref="FileName"/><c>.png</c>.</param>
    /// <param name="scale">Scale; without a value, <see cref="PngScale"/>.</param>
    public Task<bool> DownloadPngAsync(string? fileName = null, double? scale = null) =>
        InvokeHandleAsync(DownloadPngFunction, fileName ?? $"{FileName}.png", scale ?? PngScale);

    /// <summary>Copies the diagram's text to the clipboard. Returns <see langword="false"/> if the browser does not allow it.</summary>
    public Task<bool> CopyDefinitionAsync() => InvokeHandleAsync(CopyTextFunction, Definition ?? "");

    /// <summary>Click on a node (called by the JS module).</summary>
    internal Task OnNodeClicked(MermaidNodeClickEventArgs args) =>
        _disposed ? Task.CompletedTask : InvokeAsync(() => OnNodeClick.InvokeAsync(args));

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (_handle is null || _attaching)
        {
            return;
        }

        if (OptionsSignature() != _sentOptions)
        {
            await SendOptionsAsync();
            _debounce?.Cancel();
            await RenderNowAsync(force: true);
            return;
        }

        if (!string.Equals(Definition, _sentDefinition, StringComparison.Ordinal))
        {
            _ = DebounceRenderAsync();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await AttachAsync();
        }
    }

    private async Task AttachAsync()
    {
        _attaching = true;
        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            var handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _host, _callbacks, Options());
            if (_disposed)
            {
                await ReleaseAsync(handle);
                return;
            }

            _handle = handle;
            _sentOptions = OptionsSignature();
            ThemeState.Changed += OnThemeChanged;
            _themeSubscribed = true;
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // No JS (circuit closed) or no module: the placeholder with the hidden text remains.
            return;
        }
        finally
        {
            _attaching = false;
        }

        if (OptionsSignature() != _sentOptions)
        {
            await SendOptionsAsync();
        }

        await RenderNowAsync(force: true);
    }

    private MermaidDiagramOptions GlobalOptions =>
        Services.GetService<IOptions<MermaidDiagramOptions>>()?.Value ?? new MermaidDiagramOptions();

    private Dictionary<string, object?> Options() => new()
    {
        ["theme"] = ThemeName(Theme),
        ["themeVariables"] = ThemeVariables,
        ["clickable"] = Clickable,
        ["config"] = DiagramConfig(GlobalOptions, Layout, AllowDiagramConfiguration),
    };

    private string OptionsSignature() =>
        $"{Theme}|{Clickable}|{(ThemeVariables is null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(ThemeVariables))}" +
        $"|{Layout}|{AllowDiagramConfiguration}";

    /// <summary>Mermaid configuration that does not depend on the theme, for the JS module.</summary>
    internal static MermaidJsConfig DiagramConfig(MermaidDiagramOptions options, string? layout, bool? allowDiagramConfiguration)
    {
        var secure = MermaidDiagramOptions.MermaidBuiltInSecureKeys
            .Concat(MermaidDiagramOptions.DefaultSecureKeys)
            .Concat(options.SecureKeys.Where(k => !string.IsNullOrWhiteSpace(k)).Select(k => k.Trim()))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        return new MermaidJsConfig
        {
            Layout = string.IsNullOrWhiteSpace(layout)
                ? string.IsNullOrWhiteSpace(options.Layout) ? MermaidDiagramOptions.DefaultLayout : options.Layout.Trim()
                : layout.Trim(),
            HtmlLabels = options.HtmlLabels,
            MaxTextSize = options.MaxTextSize,
            MaxEdges = options.MaxEdges,
            Secure = secure,
            AllowDiagramConfiguration = allowDiagramConfiguration ?? options.AllowDiagramConfiguration,
            LayoutLoaders = options.LayoutLoaders.Where(l => !string.IsNullOrWhiteSpace(l)).Select(l => l.Trim()).ToArray(),
        };
    }

    internal static string ThemeName(MermaidTheme theme) => theme switch
    {
        MermaidTheme.Default => "default",
        MermaidTheme.Neutral => "neutral",
        MermaidTheme.Dark => "dark",
        MermaidTheme.Forest => "forest",
        MermaidTheme.Base => "base",
        _ => "auto",
    };

    private async Task SendOptionsAsync()
    {
        _sentOptions = OptionsSignature();
        await InvokeHandleVoidAsync(SetOptionsFunction, Options());
    }

    private async Task DebounceRenderAsync()
    {
        _debounce?.Cancel();
        _debounce?.Dispose();
        var cts = _debounce = new CancellationTokenSource();
        if (RenderDelay > TimeSpan.Zero)
        {
            try
            {
                await Task.Delay(RenderDelay, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }

        if (!cts.IsCancellationRequested)
        {
            await InvokeAsync(() => RenderNowAsync(force: false));
        }
    }

    private async Task RenderNowAsync(bool force)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        var definition = Definition ?? "";
        if (!force && string.Equals(definition, _sentDefinition ?? "", StringComparison.Ordinal))
        {
            return;
        }

        _sentDefinition = Definition;
        var version = ++_renderVersion;
        MermaidRenderResult? result;
        try
        {
            result = await _handle.InvokeAsync<MermaidRenderResult>(RenderFunction, definition);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException)
        {
            return;
        }
        catch (JSException ex)
        {
            result = new MermaidRenderResult { Ok = false, Message = ex.Message };
        }

        // A later render has already started: this result is superseded.
        if (version != _renderVersion || _disposed || result is null)
        {
            return;
        }

        await ApplyResultAsync(result, definition);
    }

    private async Task ApplyResultAsync(MermaidRenderResult result, string definition)
    {
        if (result.Ok)
        {
            _error = null;
            _rendered = definition.Trim().Length > 0;
            _accTitle = result.Title;
            _accDescription = result.Description;
            StateHasChanged();
            if (_rendered)
            {
                await OnRendered.InvokeAsync();
            }

            return;
        }

        _error = new MermaidErrorEventArgs(result.Message ?? "", result.Line);
        StateHasChanged();
        await OnError.InvokeAsync(_error);
    }

    private void OnThemeChanged() => _ = InvokeAsync(RefreshThemeAsync);

    private async Task RefreshThemeAsync()
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        var version = ++_renderVersion;
        try
        {
            var result = await _handle.InvokeAsync<MermaidRenderResult>(RefreshThemeFunction);
            if (version == _renderVersion && !_disposed && result is not null)
            {
                await ApplyResultAsync(result, Definition ?? "");
            }
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // There is no page left to talk to, or the browser rejected the call: nothing else to do.
        }
    }

    private async Task CopyAsync()
    {
        if (!await CopyDefinitionAsync())
        {
            return;
        }

        _copied = true;
        StateHasChanged();
        await Task.Delay(CopiedFeedback);

        // When the handler finishes, Blazor repaints the button.
        _copied = false;
    }

    private async Task<bool> InvokeHandleAsync(string function, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return false;
        }

        try
        {
            return await _handle.InvokeAsync<bool>(function, args);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            return false;
        }
    }

    private async Task InvokeHandleVoidAsync(string function, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        try
        {
            await _handle.InvokeVoidAsync(function, args);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // There is no page left to talk to, or the browser rejected the call: nothing else to do.
        }
    }

    private static async Task ReleaseAsync(IJSObjectReference handle)
    {
        try
        {
            await handle.InvokeVoidAsync(DisposeFunction);
            await handle.DisposeAsync();
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // There is no page left to talk to, or the browser rejected the call: nothing else to do.
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _debounce?.Cancel();
        _debounce?.Dispose();
        _debounce = null;
        if (_themeSubscribed)
        {
            ThemeState.Changed -= OnThemeChanged;
        }

        if (_handle is not null)
        {
            await ReleaseAsync(_handle);
            _handle = null;
        }

        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
            {
                // The circuit is already closed: the browser has released the objects.
            }
        }

        _callbacks?.Dispose();
        _callbacks = null;
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(MermaidDiagram owner)
    {
        /// <summary>Click or Enter/Space on a node.</summary>
        [JSInvokable]
        public Task OnNodeClick(MermaidNodeClickEventArgs args) => owner.OnNodeClicked(args);
    }
}
