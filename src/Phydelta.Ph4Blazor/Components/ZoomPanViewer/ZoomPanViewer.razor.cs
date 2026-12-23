using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Viewer that zooms and pans its content (an inline SVG, such as a Mermaid diagram, an org chart or a plan, or an
/// <c>&lt;img&gt;</c>): Ctrl + wheel or the buttons zoom, dragging pans, and it has "fit", "actual size" and full screen.
/// </summary>
/// <example>
/// <code>
/// &lt;ZoomPanViewer Label="Org chart" Height="28rem" MaxScale="6"&gt;
///   &lt;svg viewBox="0 0 1600 900" width="1600" height="900"&gt;…&lt;/svg&gt;
/// &lt;/ZoomPanViewer&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Use: <b>Ctrl + wheel</b> (or Cmd + wheel, or the pinch gesture on a touch pad) zooms around the pointer; the wheel
/// alone still scrolls the page, except in full screen. Dragging with the mouse, a finger or a pen (<i>pointer
/// events</i>) pans; two fingers zoom; double click zooms in at that point (with Shift, it zooms out). The zoom goes from
/// <see cref="MinScale"/> to <see cref="MaxScale"/>, and the content cannot be dragged out of the viewer (if it fits, it
/// stays centered).</para>
/// <para>Keyboard, with focus on the viewer or its buttons: <c>+</c> and <c>-</c> zoom in and out, <c>0</c> fits,
/// <c>1</c> shows the actual size, the arrows pan <see cref="PanStep"/> pixels, and Escape leaves full screen.
/// The viewer is focusable (<c>role="group"</c> with <see cref="AriaLabel"/> and a hidden help with the keys in
/// <c>aria-describedby</c>); the bar is a <c>role="toolbar"</c> with icon buttons with a localizable accessible name,
/// the full-screen one with <c>aria-pressed</c>, and the zoom level is announced (<c>aria-live</c>).</para>
/// <para>Strict CSP: the transform (<c>style.transform</c>) and the height (<see cref="Height"/>) are applied via CSSOM
/// from the placed module <c>ZoomPanViewer.razor.js</c>, never with generated <c>style</c> attributes. The transitions of
/// the buttons and the keyboard are removed with <c>prefers-reduced-motion</c>.</para>
/// <para>Natural size of the content: that of its box without transform. For an SVG with a <c>viewBox</c> and no
/// <c>width</c> (or with a percentage <c>width</c>, like Mermaid's), the <c>viewBox</c> size is used. Images are
/// readjusted when loaded.</para>
/// <para>Full screen: the browser's own (<c>requestFullscreen</c>) if it allows it; if not (iPhone, an <c>iframe</c>
/// without permission), the viewer fills the window with a fixed layer. In both cases <see cref="FullscreenChanged"/>
/// also notifies when it is exited with Escape.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): in <b>Static SSR</b> the content is painted at its natural size
/// in a frame with native scroll bars, with no button bar, no focus and no JavaScript. In the <b>prerender</b> the
/// markup is the interactive one (bar included); the content is seen at actual size until interactivity arrives, which
/// applies <see cref="InitialView"/>. Zooming, panning, the keyboard and full screen require interactivity; the module
/// loads on the first interactive render.</para>
/// </remarks>
public partial class ZoomPanViewer : Ph4ComponentBase, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/ZoomPanViewer/ZoomPanViewer.razor.js";
    internal const string CreateFunction = "create";
    internal const string ZoomFunction = "zoom";
    internal const string FitFunction = "fit";
    internal const string ActualSizeFunction = "actualSize";
    internal const string PanFunction = "pan";
    internal const string FullscreenFunction = "fullscreen";
    internal const string UpdateFunction = "update";
    internal const string DisposeFunction = "dispose";

    private const double Tolerance = 1e-6;

    private readonly string _viewportId = ElementIds.Next("zoom-pan");
    private readonly string _hintId = ElementIds.Next("zoom-pan-hint");
    private ElementReference _element;
    private ElementReference _viewport;
    private ElementReference _content;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private Options? _sent;
    private double _scale = 1;
    private bool _fullscreen;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>What is zoomed: an inline <c>&lt;svg&gt;</c>, an <c>&lt;img&gt;</c>, or any other fixed-size element.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Minimum scale (default 0.1: 10%). Greater than 0.</summary>
    [Parameter] public double MinScale { get; set; } = 0.1;

    /// <summary>Maximum scale (default 8: 800%). Not less than <see cref="MinScale"/>.</summary>
    [Parameter] public double MaxScale { get; set; } = 8;

    /// <summary>Factor of each zoom step of the buttons and the keyboard (default 1.25). Greater than 1.</summary>
    [Parameter] public double ZoomStep { get; set; } = 1.25;

    /// <summary>Pixels each keyboard arrow pans (default 50). Greater than 0.</summary>
    [Parameter] public double PanStep { get; set; } = 50;

    /// <summary>Initial view: fitted (default) or actual size.</summary>
    [Parameter] public ZoomPanInitialView InitialView { get; set; }

    /// <summary>
    /// Height of the viewer, as a CSS length (<c>"28rem"</c>, <c>"60vh"</c>). If not set, the theme's (24rem, variable
    /// <c>--p4b-zoom-pan-height</c>) or the one set with <see cref="Ph4ComponentBase.Class"/>. It is applied via CSSOM; in
    /// Static SSR it does not count (use a class).
    /// </summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Shows the button bar (default). Without it, the wheel, dragging and the keyboard still work.</summary>
    [Parameter] public bool Toolbar { get; set; } = true;

    /// <summary>Shows the full-screen button (default).</summary>
    [Parameter] public bool AllowFullscreen { get; set; } = true;

    /// <summary>Accessible name of the viewer. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Accessible name of the button bar. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerToolbar"/>).</summary>
    [Parameter] public string? ToolbarLabel { get; set; }

    /// <summary>Accessible name of the zoom-in button. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerZoomIn"/>).</summary>
    [Parameter] public string? ZoomInLabel { get; set; }

    /// <summary>Accessible name of the zoom-out button. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerZoomOut"/>).</summary>
    [Parameter] public string? ZoomOutLabel { get; set; }

    /// <summary>Accessible name of the fit button. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerFit"/>).</summary>
    [Parameter] public string? FitLabel { get; set; }

    /// <summary>Accessible name of the actual-size button. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerActualSize"/>).</summary>
    [Parameter] public string? ActualSizeLabel { get; set; }

    /// <summary>Accessible name of the full-screen button. If not set, the localized text (<see cref="Ph4TextKeys.ZoomPanViewerFullscreen"/>).</summary>
    [Parameter] public string? FullscreenLabel { get; set; }

    /// <summary>Raised when the scale changes (with the buttons, the keyboard, the wheel, the gesture, or on refit).</summary>
    [Parameter] public EventCallback<double> ScaleChanged { get; set; }

    /// <summary>Raised when entering full screen (<see langword="true"/>) or leaving it (also with Escape).</summary>
    [Parameter] public EventCallback<bool> FullscreenChanged { get; set; }

    /// <summary>Current scale (1 = actual size). Before interactivity, 1.</summary>
    public double Scale => _scale;

    /// <summary>Whether the viewer is in full screen.</summary>
    public bool IsFullscreen => _fullscreen;

    internal bool Interactive => !IsStaticRendering;

    private bool Attached => _handle is not null && !_disposed;

    private bool AtMinimum => Attached && _scale <= MinScale + Tolerance;

    private bool AtMaximum => Attached && _scale >= MaxScale - Tolerance;

    private string Level => _scale.ToString("P0", Culture);

    private string? ClassValue => CombineClass(StyleProvider.ZoomPanViewer(Interactive, _fullscreen));

    private string LabelText => AriaLabel ?? GetText(Ph4TextKeys.ZoomPanViewerLabel);

    private string ToolbarText => ToolbarLabel ?? GetText(Ph4TextKeys.ZoomPanViewerToolbar);

    private string ZoomInText => ZoomInLabel ?? GetText(Ph4TextKeys.ZoomPanViewerZoomIn);

    private string ZoomOutText => ZoomOutLabel ?? GetText(Ph4TextKeys.ZoomPanViewerZoomOut);

    private string FitText => FitLabel ?? GetText(Ph4TextKeys.ZoomPanViewerFit);

    private string ActualSizeText => ActualSizeLabel ?? GetText(Ph4TextKeys.ZoomPanViewerActualSize);

    private string FullscreenText => FullscreenLabel ?? GetText(Ph4TextKeys.ZoomPanViewerFullscreen);

    private string HintText => GetText(Ph4TextKeys.ZoomPanViewerHint);

    /// <summary>Zooms in one step (<see cref="ZoomStep"/>) around the center of the viewer.</summary>
    public Task ZoomInAsync() => RunAsync(ZoomFunction, ZoomStep);

    /// <summary>Zooms out one step (<see cref="ZoomStep"/>) around the center of the viewer.</summary>
    public Task ZoomOutAsync() => RunAsync(ZoomFunction, 1 / ZoomStep);

    /// <summary>Fits the whole content to the viewer, centered.</summary>
    public Task FitAsync() => RunAsync(FitFunction);

    /// <summary>Shows the content at actual size (scale 1) around the center of the viewer.</summary>
    public Task ActualSizeAsync() => RunAsync(ActualSizeFunction);

    /// <summary>Enters or leaves full screen (no effect when entering if <see cref="AllowFullscreen"/> is <see langword="false"/>).</summary>
    /// <param name="fullscreen">Whether to enter (<see langword="true"/>) or leave it.</param>
    public async Task SetFullscreenAsync(bool fullscreen)
    {
        if (fullscreen == _fullscreen || (fullscreen && !AllowFullscreen) || _disposed)
        {
            return;
        }

        _fullscreen = fullscreen;
        StateHasChanged();
        if (Attached)
        {
            try
            {
                await _handle!.InvokeVoidAsync(FullscreenFunction, fullscreen);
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
                // Without the browser's full screen, the fixed layer (CSS only) remains.
            }
        }

        await FullscreenChanged.InvokeAsync(fullscreen);
    }

    /// <summary>Toggles full screen.</summary>
    public Task ToggleFullscreenAsync() => SetFullscreenAsync(!_fullscreen);

    /// <summary>The scale has changed in the browser (wheel, gesture, double click, refit): from JavaScript.</summary>
    internal Task OnScaleChanged(double scale) => InvokeAsync(async () =>
    {
        if (_disposed)
        {
            return;
        }

        await SetScaleAsync(scale);
        StateHasChanged();
    });

    /// <summary>The browser has left full screen (Escape): from JavaScript.</summary>
    internal Task OnFullscreenExited() => InvokeAsync(async () =>
    {
        if (_disposed || !_fullscreen)
        {
            return;
        }

        _fullscreen = false;
        StateHasChanged();
        await FullscreenChanged.InvokeAsync(false);
    });

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (!double.IsFinite(MinScale) || MinScale <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MinScale), MinScale, "MinScale must be greater than 0.");
        }

        if (!double.IsFinite(MaxScale) || MaxScale < MinScale)
        {
            throw new ArgumentOutOfRangeException(nameof(MaxScale), MaxScale, "MaxScale cannot be less than MinScale.");
        }

        if (!double.IsFinite(ZoomStep) || ZoomStep <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(ZoomStep), ZoomStep, "ZoomStep must be greater than 1.");
        }

        if (!double.IsFinite(PanStep) || PanStep <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PanStep), PanStep, "PanStep must be greater than 0.");
        }

        if (!AllowFullscreen && _fullscreen)
        {
            // Removing the button does not leave the viewer in full screen without a way to exit with the mouse.
            await SetFullscreenAsync(false);
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await AttachAsync();
        }
        else if (Attached && CurrentOptions() != _sent)
        {
            await UpdateAsync();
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
            _sent = CurrentOptions();
            _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _viewport, _content, _callbacks,
                _sent.ToDictionary());
            if (_disposed)
            {
                return;
            }

            var scale = await _handle.InvokeAsync<double>(InitialView == ZoomPanInitialView.ActualSize ? ActualSizeFunction : FitFunction);
            if (_fullscreen)
            {
                await _handle.InvokeVoidAsync(FullscreenFunction, true);
            }

            await SetScaleAsync(scale);
            StateHasChanged();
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
            // Without the module the content stays at its actual size.
        }
    }

    private async Task UpdateAsync()
    {
        _sent = CurrentOptions();
        try
        {
            var scale = await _handle!.InvokeAsync<double>(UpdateFunction, _sent.ToDictionary());
            await SetScaleAsync(scale);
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
            // The browser rejected the call: the component keeps its state.
        }
    }

    private async Task RunAsync(string function, params object?[] args)
    {
        if (!Attached)
        {
            return;
        }

        try
        {
            var scale = await _handle!.InvokeAsync<double>(function, args);
            await SetScaleAsync(scale);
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
            // The browser rejected the call: the component keeps its state.
        }
    }

    private async Task PanAsync(double dx, double dy)
    {
        if (!Attached)
        {
            return;
        }

        try
        {
            await _handle!.InvokeVoidAsync(PanFunction, dx, dy);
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
            // The browser rejected the call: the component keeps its state.
        }
    }

    private async Task SetScaleAsync(double scale)
    {
        if (double.IsNaN(scale) || scale <= 0 || Math.Abs(scale - _scale) < Tolerance)
        {
            return;
        }

        _scale = scale;
        await ScaleChanged.InvokeAsync(scale);
    }

    private Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.AltKey || e.CtrlKey || e.MetaKey)
        {
            return Task.CompletedTask;
        }

        return e.Key switch
        {
            "+" or "=" => ZoomInAsync(),
            "-" or "_" => ZoomOutAsync(),
            "0" => FitAsync(),
            "1" => ActualSizeAsync(),
            // Left arrow: shows what is to the left (the content moves to the right).
            "ArrowLeft" => PanAsync(PanStep, 0),
            "ArrowRight" => PanAsync(-PanStep, 0),
            "ArrowUp" => PanAsync(0, PanStep),
            "ArrowDown" => PanAsync(0, -PanStep),
            "Escape" when _fullscreen => SetFullscreenAsync(false),
            _ => Task.CompletedTask,
        };
    }

    private Options CurrentOptions() => new(MinScale, MaxScale, string.IsNullOrWhiteSpace(Height) ? null : Height.Trim());

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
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
            // The circuit has already closed: the browser has released the objects.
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

    /// <summary>Options sent to the module (when creating it and when they change).</summary>
    private sealed record Options(double MinScale, double MaxScale, string? Height)
    {
        public Dictionary<string, object?> ToDictionary() => new()
        {
            ["minScale"] = MinScale,
            ["maxScale"] = MaxScale,
            ["height"] = Height,
        };
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(ZoomPanViewer owner)
    {
        /// <summary>The scale has changed in the browser (wheel, gesture, double click, refit): from JavaScript.</summary>
        [JSInvokable]
        public Task OnScaleChanged(double scale) => owner.OnScaleChanged(scale);

        /// <summary>The browser has left full screen (Escape): from JavaScript.</summary>
        [JSInvokable]
        public Task OnFullscreenExited() => owner.OnFullscreenExited();
    }
}
