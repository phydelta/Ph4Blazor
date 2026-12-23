using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor.Interop;

/// <summary>
/// Access from .NET to the popup support module (<c>wwwroot/js/overlay.js</c>, ADR-003): positioning
/// with Floating UI, closing with Escape/click outside, keyboard navigation, opening on pointer hover,
/// <em>focus trap</em>, scroll locking, and <c>ResizeObserver</c>.
/// </summary>
/// <remarks>
/// <para>One instance per component (it is not a DI service): the module is imported the first time it is
/// needed, never in the constructor, so a component that never opens does not load JavaScript.</para>
/// <para>Render modes (ADR-002, <c>docs/render-modes.md</c>): call it <b>only</b> from
/// <c>OnAfterRenderAsync</c> or from event handlers with interactivity (Server, WebAssembly, or Auto), never
/// during prerendering or in Static SSR. It is still safe: if JavaScript is not yet available or the circuit
/// has closed, the methods return <see langword="null"/> instead of throwing, and <see cref="DisposeAsync"/> tolerates
/// <see cref="JSDisconnectedException"/> and <see cref="TaskCanceledException"/>.</para>
/// <para>The <see cref="ModulePath"/> path is relative to the base URL of the document (<c>&lt;base href&gt;</c>), and the
/// package serves it as a static resource (<c>_content/Phydelta.Ph4Blazor/js/overlay.js</c>): it resolves the same way
/// in Server and in WebAssembly, with and without prerendering.</para>
/// <para>Each method returns an <see cref="OverlayJsHandle"/> that the component releases when it closes the popup; when
/// the component is released, <see cref="DisposeAsync"/> releases the module. See <c>docs/components.md</c>.</para>
/// </remarks>
internal sealed class OverlayJsModule(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/js/overlay.js";
    internal const string PositionFunction = "position";
    internal const string DismissFunction = "dismiss";
    internal const string NavigateFunction = "navigate";
    internal const string HoverFunction = "hover";
    internal const string TrapFocusFunction = "trapFocus";
    internal const string LockScrollFunction = "lockScroll";
    internal const string ObserveResizeFunction = "observeResize";
    internal const string AnnotateFunction = "annotate";

    private Task<IJSObjectReference>? _module;
    private volatile bool _disposed;

    /// <summary>
    /// Positions <paramref name="floating"/> relative to <paramref name="reference"/> and keeps it positioned
    /// (scroll, resize) until the handle is released. The handle supports
    /// <see cref="OverlayJsHandle.UpdateAsync(FloatingOptions)"/>.
    /// </summary>
    /// <param name="reference">Reference element.</param>
    /// <param name="floating">Floating element.</param>
    /// <param name="options">Side, alignment, distance…</param>
    /// <param name="arrow">Arrow of the floating element (Tooltip and Popover, #16), which is placed facing the reference; or none.</param>
    public ValueTask<OverlayJsHandle?> PositionAsync(
        ElementReference reference,
        ElementReference floating,
        FloatingOptions options,
        ElementReference? arrow = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        return arrow is { } flecha
            ? CreateAsync(PositionFunction, reference, floating, options.ToJs(), flecha)
            : CreateAsync(PositionFunction, reference, floating, options.ToJs());
    }

    /// <summary>
    /// Notifies <see cref="OverlayCallbacks.Dismissed"/> of Escape, clicks outside or inside
    /// <paramref name="floating"/>, and focus leaving both elements. Clicks on
    /// <paramref name="reference"/> are not notified.
    /// </summary>
    public ValueTask<OverlayJsHandle?> DismissAsync(
        ElementReference reference,
        ElementReference floating,
        DotNetObjectReference<OverlayCallbacks> callbacks,
        bool escape = true,
        bool click = true,
        bool focusOut = true) =>
        CreateAsync(DismissFunction, reference, floating, callbacks,
            new Dictionary<string, object?> { ["escape"] = escape, ["click"] = click, ["focusOut"] = focusOut });

    /// <summary>
    /// Up/down arrows, Home and End among the elements of <paramref name="floating"/> that match
    /// <paramref name="itemSelector"/> (also from <paramref name="reference"/>).
    /// </summary>
    /// <param name="reference">Element that opens the menu.</param>
    /// <param name="floating">Menu.</param>
    /// <param name="itemSelector">CSS selector of the navigable elements.</param>
    /// <param name="initialFocus">Element that receives focus right away (opening with the keyboard), or none.</param>
    public ValueTask<OverlayJsHandle?> NavigateAsync(
        ElementReference reference,
        ElementReference floating,
        string itemSelector,
        OverlayInitialFocus initialFocus = OverlayInitialFocus.None) =>
        CreateAsync(NavigateFunction, reference, floating, new Dictionary<string, object?>
        {
            ["itemSelector"] = itemSelector,
            ["initialFocus"] = initialFocus switch
            {
                OverlayInitialFocus.First => "first",
                OverlayInitialFocus.Last => "last",
                _ => null,
            },
        });

    /// <summary>
    /// Notifies <see cref="OverlayCallbacks.Hovered"/> when the pointer enters or leaves
    /// <paramref name="element"/>, only if the window is at least <paramref name="minWidth"/> px wide.
    /// </summary>
    public ValueTask<OverlayJsHandle?> HoverAsync(
        ElementReference element,
        DotNetObjectReference<OverlayCallbacks> callbacks,
        int minWidth = 0) =>
        CreateAsync(HoverFunction, element, callbacks, new Dictionary<string, object?> { ["minWidth"] = minWidth });

    /// <summary>
    /// Keeps focus inside <paramref name="container"/> until the handle is released, which returns focus to the
    /// element that had it.
    /// </summary>
    public ValueTask<OverlayJsHandle?> TrapFocusAsync(ElementReference container, bool initialFocus = true, bool restoreFocus = true) =>
        CreateAsync(TrapFocusFunction, container,
            new Dictionary<string, object?> { ["initialFocus"] = initialFocus, ["restoreFocus"] = restoreFocus });

    /// <summary>Locks page scrolling until the handle is released (with a count across popups).</summary>
    public ValueTask<OverlayJsHandle?> LockScrollAsync() => CreateAsync(LockScrollFunction);

    /// <summary>Notifies <see cref="OverlayCallbacks.Resized"/> of size changes of <paramref name="element"/>.</summary>
    public ValueTask<OverlayJsHandle?> ObserveResizeAsync(ElementReference element, DotNetObjectReference<OverlayCallbacks> callbacks) =>
        CreateAsync(ObserveResizeFunction, element, callbacks);

    // Tooltip and Popover (#16).

    /// <summary>
    /// Sets attributes (<c>aria-describedby</c>, <c>aria-expanded</c>…) on the element that triggers a floating element:
    /// <paramref name="container"/> if it is focusable, or its first focusable descendant. The <c>aria-describedby</c>
    /// ids are added to any that already exist. The handle supports
    /// <see cref="OverlayJsHandle.SetAttributesAsync"/> and, when released, restores the attributes to their original state.
    /// </summary>
    public ValueTask<OverlayJsHandle?> AnnotateAsync(ElementReference container, IReadOnlyDictionary<string, string?> attributes)
    {
        ArgumentNullException.ThrowIfNull(attributes);
        return CreateAsync(AnnotateFunction, container, attributes);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        var module = _module;
        _module = null;
        if (module is null)
        {
            return;
        }

        try
        {
            await (await module).DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit has already closed: the browser has released the module.
        }
        catch (JSException)
        {
            // The import failed: there is nothing to release.
        }
        catch (InvalidOperationException)
        {
            // JavaScript is not available yet (prerendering).
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }

    private async ValueTask<OverlayJsHandle?> CreateAsync(string identifier, params object?[] args)
    {
        if (_disposed)
        {
            return null;
        }

        try
        {
            var module = await GetModuleAsync();
            var reference = await module.InvokeAsync<IJSObjectReference>(identifier, args);
            if (_disposed)
            {
                // Disposed while waiting: nothing is left hanging in the browser.
                await new OverlayJsHandle(reference).DisposeAsync();
                return null;
            }

            return new OverlayJsHandle(reference);
        }
        catch (JSDisconnectedException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            // No JavaScript yet (prerender): it can be retried.
            _module = null;
            return null;
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }

    // BL0016 (.NET 11): the caller wraps the call in try/catch (JSDisconnectedException, InvalidOperationException, ...).
    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private Task<IJSObjectReference> GetModuleAsync() =>
        _module ??= js.InvokeAsync<IJSObjectReference>("import", ModulePath).AsTask();

    // ---------------------------------------------------------------------------------------------------
    // Modal, Offcanvas and Toast (#17): modal layers and transitions.
    // ---------------------------------------------------------------------------------------------------

    internal const string LayerFunction = "layer";
    internal const string ReflowFunction = "reflow";
    internal const string WaitForTransitionFunction = "waitForTransition";

    /// <summary>
    /// Modal layer (open modal or offcanvas) until the handle is released. Notifies <see cref="OverlayCallbacks.Dismissed"/> of
    /// Escape (<see cref="OverlayDismissReason.Escape"/>) only if it is the top layer, of clicks that start and
    /// end on the backdrop (<see cref="OverlayDismissReason.ClickOutside"/>) and, with <paramref name="hideFrom"/>, when the
    /// window reaches that width (<see cref="OverlayDismissReason.Breakpoint"/>).
    /// </summary>
    /// <param name="element">Layer element (<c>.modal</c>, <c>.offcanvas</c>).</param>
    /// <param name="backdrop">Element whose click counts as the "backdrop", or none for <paramref name="element"/> itself (a <c>.modal</c> covers the window).</param>
    /// <param name="callbacks">Target of the notifications.</param>
    /// <param name="backdropClick">Whether clicks on the backdrop are notified.</param>
    /// <param name="hideFrom">Window width in px from which <see cref="OverlayDismissReason.Breakpoint"/> is notified, or 0.</param>
    public ValueTask<OverlayJsHandle?> LayerAsync(
        ElementReference element,
        ElementReference? backdrop,
        DotNetObjectReference<OverlayCallbacks> callbacks,
        bool backdropClick = true,
        int hideFrom = 0) =>
        CreateAsync(LayerFunction, element, backdrop, callbacks,
            new Dictionary<string, object?> { ["backdrop"] = backdropClick, ["hideFrom"] = hideFrom });

    /// <summary>
    /// <em>Focus trap</em> of a dialog (like <see cref="TrapFocusAsync"/>): focus goes right away to the element with
    /// <c>autofocus</c> or, if there is none, to <paramref name="container"/> itself (as in Bootstrap), and returns to the
    /// element that had it when the handle is released. With several traps at once, only the last one acts.
    /// </summary>
    public ValueTask<OverlayJsHandle?> TrapDialogFocusAsync(ElementReference container) =>
        CreateAsync(TrapFocusFunction, container,
            new Dictionary<string, object?> { ["initialFocus"] = "autofocus", ["restoreFocus"] = true });

    /// <summary>
    /// Forces the style calculation of <paramref name="element"/> so that the next class change (<c>show</c>)
    /// animates. Returns <see langword="false"/> if there is no JavaScript.
    /// </summary>
    public ValueTask<bool> ReflowAsync(ElementReference element) => InvokeVoidAsync(ReflowFunction, element);

    /// <summary>
    /// Waits for the end of the CSS transition of <paramref name="element"/> (<c>transitionend</c> or its duration, as in
    /// Bootstrap). Returns <see langword="false"/> if there is no JavaScript (nothing is awaited).
    /// </summary>
    public ValueTask<bool> WaitForTransitionAsync(ElementReference element) => InvokeVoidAsync(WaitForTransitionFunction, element);

    private async ValueTask<bool> InvokeVoidAsync(string identifier, params object?[] args)
    {
        if (_disposed)
        {
            return false;
        }

        try
        {
            var module = await GetModuleAsync();
            await module.InvokeVoidAsync(identifier, args);
            return true;
        }
        catch (JSDisconnectedException)
        {
            return false;
        }
        catch (JSException)
        {
            // The element is no longer in the DOM: there is no transition to wait for.
            return false;
        }
        catch (InvalidOperationException)
        {
            _module = null;
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    // ---------------------------------------------------------------------------------------------------
    // Carousel, Scrollspy and Lightbox (#18): keyboard, gesture and carousel pause; scrollspy sections.
    // ---------------------------------------------------------------------------------------------------

    internal const string CarouselFunction = "carousel";
    internal const string ScrollSpyFunction = "scrollSpy";

    /// <summary>
    /// Carousel behavior until the handle is released: notifies <see cref="OverlayCallbacks.CarouselNavigated"/> of
    /// the left/right arrows and the touch gesture (already translated to previous/next according to the text direction),
    /// and, if it auto-advances, <see cref="OverlayCallbacks.CarouselInteraction"/> of the pointer over it, focus inside, and
    /// <c>prefers-reduced-motion</c>.
    /// </summary>
    /// <param name="element">Root element of the carousel (<c>.carousel</c>).</param>
    /// <param name="callbacks">Target of the notifications.</param>
    /// <param name="keyboard">Left and right arrows.</param>
    /// <param name="touch">Touch gesture (touch and pen pointer events, 40 px threshold).</param>
    /// <param name="autoplay">Whether it auto-advances: reports focus and reduced motion so it can be paused.</param>
    /// <param name="pauseOnHover">With <paramref name="autoplay"/>, also reports the pointer over it.</param>
    public ValueTask<OverlayJsHandle?> CarouselAsync(
        ElementReference element,
        DotNetObjectReference<OverlayCallbacks> callbacks,
        bool keyboard = true,
        bool touch = true,
        bool autoplay = false,
        bool pauseOnHover = true) =>
        CreateAsync(CarouselFunction, element, callbacks, new Dictionary<string, object?>
        {
            ["keyboard"] = keyboard,
            ["touch"] = touch,
            ["autoplay"] = autoplay,
            ["pauseOnHover"] = pauseOnHover,
        });

    /// <summary>
    /// Scrollspy until the handle is released: observes the sections with <c>IntersectionObserver</c> and notifies
    /// <see cref="OverlayCallbacks.ScrollspyActivated"/> of the one reached. The handle supports
    /// <see cref="OverlayJsHandle.UpdateAsync(IReadOnlyDictionary{string, object?})"/> with
    /// <see cref="ScrollSpyOptions"/>.
    /// </summary>
    /// <param name="element">Scrollspy element (contains the links: with <paramref name="smooth"/> it listens to their clicks).</param>
    /// <param name="containerId">Id of the scrolling element, or <see langword="null"/> for the window.</param>
    /// <param name="sectionIds">Ids of the sections (in any order: they are sorted by their position in the document).</param>
    /// <param name="callbacks">Target of the notifications.</param>
    /// <param name="offset">Distance in px from the top edge at which a section counts as reached.</param>
    /// <param name="smooth">Smooth scrolling when the links are clicked (without it, the native anchor jump).</param>
    public ValueTask<OverlayJsHandle?> ScrollSpyAsync(
        ElementReference element,
        string? containerId,
        IReadOnlyList<string> sectionIds,
        DotNetObjectReference<OverlayCallbacks> callbacks,
        int offset = 0,
        bool smooth = false) =>
        CreateAsync(ScrollSpyFunction, element, containerId, callbacks, ScrollSpyOptions(sectionIds, offset, smooth));

    /// <summary>Options of <see cref="ScrollSpyAsync"/> (also for <see cref="OverlayJsHandle.UpdateAsync(IReadOnlyDictionary{string, object?})"/>).</summary>
    public static Dictionary<string, object?> ScrollSpyOptions(IReadOnlyList<string> sectionIds, int offset, bool smooth)
    {
        ArgumentNullException.ThrowIfNull(sectionIds);
        return new Dictionary<string, object?>
        {
            ["ids"] = sectionIds.ToArray(),
            ["offset"] = offset,
            ["smooth"] = smooth,
        };
    }
}

/// <summary>Element that receives focus from keyboard navigation when it starts.</summary>
internal enum OverlayInitialFocus
{
    /// <summary>None: focus does not move.</summary>
    None,

    /// <summary>The first element.</summary>
    First,

    /// <summary>The last element.</summary>
    Last,
}
