using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Preview of the links in content that cannot be wrapped link by link (generated HTML: markdown in a
/// <see cref="Prose"/>, wikilinks…): when the pointer hovers or focus lands on a link that matches <see cref="Selector"/>,
/// the content is requested from <see cref="ContentProvider"/> and shown in a floating panel next to the link.
/// </summary>
/// <example>
/// <code>
/// &lt;LinkPreview ContentProvider="PreviewAsync" CacheContent="true"&gt;
///   &lt;Prose Html="@html" /&gt;   @* &lt;a href="pages/tasks" data-p4b-preview="tasks"&gt;Tasks&lt;/a&gt; *@
/// &lt;/LinkPreview&gt;
///
/// @code {
///   private async Task&lt;RenderFragment?&gt; PreviewAsync(string page, CancellationToken ct)
///   {
///     var summary = await Pages.SummaryAsync(page, ct);
///     return summary is null ? null : @&lt;div&gt;&lt;strong&gt;@summary.Title&lt;/strong&gt;&lt;p&gt;@summary.Text&lt;/p&gt;&lt;/div&gt;;
///   }
/// }
/// </code>
/// </example>
/// <remarks>
/// <para>Event delegation: a JavaScript module (<c>LinkPreview.razor.js</c>) listens for <c>pointerenter</c>/
/// <c>pointerleave</c> and <c>focusin</c>/<c>focusout</c> on the container (<see cref="ChildContent"/>), so it works
/// for links that arrive as <see cref="MarkupString"/> and for those that appear later. After
/// <see cref="OpenDelay"/>, <see cref="ContentProvider"/> is called with the value of the link's
/// <see cref="ValueAttribute"/> attribute (or its <c>href</c> if it has none), and with a <see cref="CancellationToken"/>
/// that is cancelled if the user leaves before the response arrives; <see langword="null"/> means nothing is shown. With
/// <see cref="CacheContent"/> each value is requested only once (<see cref="ClearCache"/> empties the cache).</para>
/// <para>The panel is placed with Floating UI (popups module, <c>js/overlay.js</c>) via CSSOM, without generated
/// <c>style</c> attributes: it works with a strict CSP. It closes <see cref="CloseDelay"/> after the pointer and the
/// focus leave both the link <b>and</b> the panel: the pointer can move to the panel (and use its links) without it closing.</para>
/// <para>Accessibility: it also opens with keyboard focus and closes with Escape (it does not reopen until focus
/// leaves the link). The panel has <c>role="tooltip"</c>, a generated <c>id</c> and <c>aria-busy</c> while loading; the
/// active link has <c>aria-describedby</c> with that id. The transition (<c>fade</c>) respects
/// <c>prefers-reduced-motion</c>. On touch screens a tap follows the link; the preview only opens with focus, except on the
/// links of <see cref="TapSelector"/>.</para>
/// <para>With <see cref="Interactive"/> the panel can contain buttons and links: it is a non-modal <c>role="dialog"</c>
/// with a name (<see cref="PanelLabel"/>), and the active link has <c>aria-haspopup</c>, <c>aria-expanded</c> and
/// <c>aria-controls</c> instead of <c>aria-describedby</c>. With the preview open, Tab moves the focus from the link to the
/// first control of the panel; Tab on the last one goes on to what follows the link, Shift+Tab on the first one goes back to
/// the link, and Escape closes the panel and returns the focus to the link (also <see cref="CloseAsync"/>, if the focus was
/// in the panel).</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): in <b>Static SSR</b> only the container is painted, with its
/// content; the links work without preview (there is no JavaScript). In <b>prerendering</b> the markup is the same.
/// <b>Requires interactivity</b> for the preview: the module loads on the first interactive render.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container; <see cref="PanelClass"/> goes to the panel.</para>
/// </remarks>
public partial class LinkPreview : Ph4ComponentBase, IAsyncDisposable
{
    /// <summary>Default selector of the links with preview: <c>a[data-p4b-preview]</c>.</summary>
    public const string DefaultSelector = "a[data-p4b-preview]";

    /// <summary>Default attribute with the value that <see cref="ContentProvider"/> receives: <c>data-p4b-preview</c>.</summary>
    public const string DefaultValueAttribute = "data-p4b-preview";

    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/LinkPreview/LinkPreview.razor.js";
    internal const string CreateFunction = "create";
    internal const string ShowFunction = "show";
    internal const string HideFunction = "hide";
    internal const string UpdateFunction = "update";
    internal const string DisposeFunction = "dispose";

    private readonly string _panelId = $"p4b-link-preview-{Guid.NewGuid():N}"[..26];
    private readonly Dictionary<string, RenderFragment?> _cache = new(StringComparer.Ordinal);

    private ElementReference _element;
    private ElementReference _panel;
    private PanelState _state;
    private RenderFragment? _content;
    private int _sequence;
    private int _shownSequence;
    private bool _positioned;
    private CancellationTokenSource? _pending;
    private Options? _options;

    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Content with the links (for example, a <see cref="Prose"/> with generated HTML).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Requests the preview of a link: it receives the value of <see cref="ValueAttribute"/> (or the <c>href</c>) and a token
    /// that is cancelled if the user leaves first; it returns the panel content, or <see langword="null"/> to show
    /// nothing. It is called on the renderer's thread.
    /// </summary>
    [Parameter, EditorRequired] public Func<string, CancellationToken, Task<RenderFragment?>> ContentProvider { get; set; } = default!;

    /// <summary>CSS selector of the links with preview inside the container. Default: <see cref="DefaultSelector"/>.</summary>
    [Parameter] public string Selector { get; set; } = DefaultSelector;

    /// <summary>
    /// Attribute of the link whose value <see cref="ContentProvider"/> receives; if the link does not have it, its
    /// <c>href</c> is used. Default: <see cref="DefaultValueAttribute"/>.
    /// </summary>
    [Parameter] public string ValueAttribute { get; set; } = DefaultValueAttribute;

    /// <summary>Delay from when the pointer or focus reaches the link until the preview is requested. Default 400 ms.</summary>
    [Parameter] public TimeSpan OpenDelay { get; set; } = TimeSpan.FromMilliseconds(400);

    /// <summary>Delay from when the pointer and focus leave the link and the panel until it closes. Default 200 ms.</summary>
    [Parameter] public TimeSpan CloseDelay { get; set; } = TimeSpan.FromMilliseconds(200);

    /// <summary>Side of the link on which the panel opens (if it does not fit, the opposite side). Default: below.</summary>
    [Parameter] public Placement Placement { get; set; } = Placement.Bottom;

    /// <summary>Distance in px between the link and the panel. Default 8.</summary>
    [Parameter] public double Offset { get; set; } = 8;

    /// <summary>Stores the result of each value (also <see langword="null"/>) and does not request it again.</summary>
    [Parameter] public bool CacheContent { get; set; }

    /// <summary>Opens the panel while waiting for <see cref="ContentProvider"/>, with <see cref="LoadingContent"/> or an indicator.</summary>
    [Parameter] public bool ShowLoading { get; set; }

    /// <summary>Panel content while loading (with <see cref="ShowLoading"/>); without it, an indicator with <see cref="LoadingText"/>.</summary>
    [Parameter] public RenderFragment? LoadingContent { get; set; }

    /// <summary>Text of the loading indicator. If not set, the localized text (<see cref="Ph4TextKeys.LinkPreviewLoading"/>).</summary>
    [Parameter] public string? LoadingText { get; set; }

    /// <summary>Additional classes of the panel.</summary>
    [Parameter] public string? PanelClass { get; set; }

    /// <summary>
    /// CSS selector of the links, among those of <see cref="Selector"/>, whose preview opens with a tap on touch screens
    /// instead of following the link (for example, <c>.citation</c> or <c>[data-p4b-preview-tap]</c>; <c>a</c> for all).
    /// Tapping outside closes it, and tapping the link again (also while it loads) follows it. If there is nothing to show
    /// (<see cref="ContentProvider"/> returns <see langword="null"/> or fails), the link is followed; with
    /// <c>target="_blank"</c> and a slow provider, the browser may block that new tab. Without it, a tap always follows the link.
    /// </summary>
    [Parameter] public string? TapSelector { get; set; }

    /// <summary>
    /// The panel has controls (buttons, links): it is a non-modal dialog that can be reached with the keyboard, instead of a
    /// <c>tooltip</c>. See the accessibility remarks.
    /// </summary>
    [Parameter] public bool Interactive { get; set; }

    /// <summary>
    /// Accessible name of the panel with <see cref="Interactive"/>. If not set, the localized text
    /// (<see cref="Ph4TextKeys.LinkPreviewLabel"/>).
    /// </summary>
    [Parameter] public string? PanelLabel { get; set; }

    /// <summary>Does not open previews (and closes the open one).</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Whether a preview is open (or loading, with <see cref="ShowLoading"/>).</summary>
    public bool IsOpen => IsPanelRendered;

    /// <summary>Closes the open preview and cancels the request in progress.</summary>
    public async Task CloseAsync()
    {
        var secuencia = _sequence;
        if (_state == PanelState.Closed && _pending is null)
        {
            return;
        }

        Close();
        await HideJsAsync(secuencia);
    }

    /// <summary>Empties the cache of <see cref="CacheContent"/>.</summary>
    public void ClearCache() => _cache.Clear();

    private bool IsPanelRendered => _state != PanelState.Closed && !IsStaticRendering;

    private bool IsLoading => _state == PanelState.Loading;

    private string? PanelClassValue =>
        new CssBuilder(StyleProvider.LinkPreviewPanel())
            .AddClass(StyleProvider.FloatingInitial())
            .AddClass("fade")
            .AddClass("show", _positioned)
            .AddClass(PanelClass)
            .Build();

    /// <summary>The pointer or focus has been on a link for <see cref="OpenDelay"/> (from JavaScript): its preview is requested.</summary>
    internal Task OnLinkPreviewRequested(string value, int sequence) => InvokeAsync(() => RequestAsync(value, sequence));

    /// <summary>The pointer and focus have left the link and the panel, or Escape was pressed (from JavaScript).</summary>
    internal Task OnLinkPreviewClosed(int sequence) => InvokeAsync(() =>
    {
        if (sequence == _sequence)
        {
            Close();
        }
    });

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Disabled && (_state != PanelState.Closed || _pending is not null))
        {
            Close();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        if (firstRender)
        {
            await AttachAsync();
            return;
        }

        if (_handle is not null && CurrentOptions() is var opciones && opciones != _options)
        {
            _options = opciones;
            await InvokeHandleAsync(UpdateFunction, opciones.ToJs());
        }

        if (IsPanelRendered && _handle is not null && _shownSequence != _sequence)
        {
            var secuencia = _shownSequence = _sequence;
            bool vigente;
            try
            {
                vigente = await _handle.InvokeAsync<bool>(ShowFunction, secuencia, _panel);
            }
            catch (Exception e) when (e is JSDisconnectedException or OperationCanceledException or JSException)
            {
                return;
            }

            if (vigente && secuencia == _sequence && IsPanelRendered && !_disposed)
            {
                _positioned = true;
                StateHasChanged();
            }
        }
    }

    private async Task AttachAsync()
    {
        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            _options = CurrentOptions();
            _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _callbacks, _options.ToJs());
            if (_disposed)
            {
                await _handle.InvokeVoidAsync(DisposeFunction);
                await _handle.DisposeAsync();
                _handle = null;
            }
        }
        catch (Exception e) when (e is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // Without the module the links work the same, without a preview.
        }
    }

    private async Task RequestAsync(string value, int sequence)
    {
        if (_disposed)
        {
            return;
        }

        CancelPending();
        _sequence = sequence;
        _shownSequence = 0;
        _positioned = false;
        _content = null;

        var proveedor = ContentProvider;
        if (Disabled || proveedor is null || string.IsNullOrEmpty(value))
        {
            await ShowAsync(sequence, null);
            return;
        }

        if (CacheContent && _cache.TryGetValue(value, out var guardado))
        {
            await ShowAsync(sequence, guardado);
            return;
        }

        _state = ShowLoading ? PanelState.Loading : PanelState.Closed;
        StateHasChanged();

        using var cts = new CancellationTokenSource();
        _pending = cts;
        RenderFragment? contenido;
        try
        {
            contenido = await proveedor(value, cts.Token);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            return;
        }
        catch
        {
            // The error reaches the caller from JavaScript (and the log); the panel does not stay loading.
            if (ReferenceEquals(_pending, cts))
            {
                _pending = null;
                Close();
                await HideJsAsync(sequence, nothingToShow: true);
            }

            throw;
        }
        finally
        {
            if (ReferenceEquals(_pending, cts))
            {
                _pending = null;
            }
        }

        if (cts.IsCancellationRequested || sequence != _sequence || _disposed)
        {
            return;
        }

        if (CacheContent)
        {
            _cache[value] = contenido;
        }

        await ShowAsync(sequence, contenido);
    }

    private async Task ShowAsync(int sequence, RenderFragment? content)
    {
        if (content is null)
        {
            Close();
            await HideJsAsync(sequence, nothingToShow: true);
            return;
        }

        _content = content;
        _state = PanelState.Ready;
        StateHasChanged();
    }

    private void Close()
    {
        CancelPending();
        var cambia = _state != PanelState.Closed;
        _state = PanelState.Closed;
        _content = null;
        _positioned = false;
        _shownSequence = 0;
        if (cambia)
        {
            StateHasChanged();
        }
    }

    private void CancelPending()
    {
        // No Dispose: the provider may still use the token; RequestAsync releases it when it finishes.
        var pendiente = _pending;
        _pending = null;
        pendiente?.Cancel();
    }

    // nothingToShow: the request had no content (the module then follows a link that was tapped).
    private Task HideJsAsync(int sequence, bool nothingToShow = false) => InvokeHandleAsync(HideFunction, sequence, nothingToShow);

    private async Task InvokeHandleAsync(string function, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        try
        {
            await _handle.InvokeVoidAsync(function, args);
        }
        catch (Exception e) when (e is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // There is no page left to talk to, or the browser rejected the call: nothing else to do.
        }
    }

    private Options CurrentOptions() => new(Selector, ValueAttribute, OpenDelay, CloseDelay, Disabled, Placement, Offset,
        TapSelector, Interactive);

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        CancelPending();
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
        catch (Exception e) when (e is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // The circuit is already closed: the browser has released the objects.
        }

        _handle = null;
        _module = null;
        _callbacks?.Dispose();
        _callbacks = null;
        GC.SuppressFinalize(this);
    }

    private enum PanelState
    {
        Closed,
        Loading,
        Ready,
    }

    /// <summary>Module options; they are sent again only if they change.</summary>
    private sealed record Options(
        string Selector, string Attribute, TimeSpan OpenDelay, TimeSpan CloseDelay, bool Disabled, Placement Placement, double Offset,
        string? TapSelector, bool Interactive)
    {
        public Dictionary<string, object?> ToJs() => new()
        {
            ["selector"] = string.IsNullOrWhiteSpace(Selector) ? DefaultSelector : Selector,
            ["attribute"] = string.IsNullOrWhiteSpace(Attribute) ? DefaultValueAttribute : Attribute,
            ["openDelay"] = Math.Max(0, (int)OpenDelay.TotalMilliseconds),
            ["closeDelay"] = Math.Max(0, (int)CloseDelay.TotalMilliseconds),
            ["disabled"] = Disabled,
            ["tapSelector"] = string.IsNullOrWhiteSpace(TapSelector) ? null : TapSelector,
            ["interactive"] = Interactive,
            ["position"] = new FloatingOptions
            {
                Side = Placement,
                Alignment = null,
                Offset = Offset,
                Padding = 8,
                // Fixed: escapes overflow containers (tables, cards), like Tooltip and Popover.
                Fixed = true,
                WaitForFirstPosition = true,
            }.ToJs(),
        };
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(LinkPreview owner)
    {
        /// <summary>The pointer or focus has been on a link for <see cref="OpenDelay"/> (from JavaScript): its preview is requested.</summary>
        [JSInvokable]
        public Task OnLinkPreviewRequested(string value, int sequence) => owner.OnLinkPreviewRequested(value, sequence);

        /// <summary>The pointer and focus have left the link and the panel, or Escape was pressed (from JavaScript).</summary>
        [JSInvokable]
        public Task OnLinkPreviewClosed(int sequence) => owner.OnLinkPreviewClosed(sequence);
    }
}
