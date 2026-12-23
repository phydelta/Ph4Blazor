using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor.Interop;

/// <summary>
/// Target of the notifications from the support module (<see cref="OverlayJsModule"/>). The component wraps it
/// in a <see cref="DotNetObjectReference{TValue}"/> (one per component, released in its <c>DisposeAsync</c>) and
/// assigns only the delegates it needs.
/// </summary>
/// <remarks>
/// Calls come from JavaScript: the component must go through <c>InvokeAsync</c> before touching its state.
/// </remarks>
internal sealed class OverlayCallbacks
{
    /// <summary>Escape, click outside or inside, or focus leaving (<see cref="OverlayJsModule.DismissAsync"/>).</summary>
    public Func<OverlayDismissReason, Task>? Dismissed { get; init; }

    /// <summary>The pointer enters (<see langword="true"/>) or leaves (<see cref="OverlayJsModule.HoverAsync"/>).</summary>
    public Func<bool, Task>? Hovered { get; init; }

    /// <summary>New size in px, width and height (<see cref="OverlayJsModule.ObserveResizeAsync"/>).</summary>
    public Func<double, double, Task>? Resized { get; init; }

    /// <summary>Called by <c>overlay.js</c>: <c>'escape'</c>, <c>'outside'</c>, <c>'inside'</c>, or <c>'focusout'</c>.</summary>
    [JSInvokable]
    public Task OnOverlayDismiss(string reason)
    {
        OverlayDismissReason? motivo = reason switch
        {
            "escape" => OverlayDismissReason.Escape,
            "outside" => OverlayDismissReason.ClickOutside,
            "inside" => OverlayDismissReason.ClickInside,
            "focusout" => OverlayDismissReason.FocusOutside,
            "breakpoint" => OverlayDismissReason.Breakpoint,
            _ => null,
        };
        return motivo is { } m && Dismissed is { } callback ? callback(m) : Task.CompletedTask;
    }

    /// <summary>Called by <c>overlay.js</c> when the pointer enters or leaves.</summary>
    [JSInvokable]
    public Task OnOverlayHover(bool entered) => Hovered?.Invoke(entered) ?? Task.CompletedTask;

    /// <summary>Called by <c>overlay.js</c> when the size of the observed element changes.</summary>
    [JSInvokable]
    public Task OnOverlayResize(double width, double height) => Resized?.Invoke(width, height) ?? Task.CompletedTask;

    // Carousel, Scrollspy and Lightbox (#18).

    /// <summary>Arrow or gesture in a carousel: <see cref="CarouselDirection"/> (<see cref="OverlayJsModule.CarouselAsync"/>).</summary>
    public Func<CarouselDirection, Task>? CarouselNavigated { get; init; }

    /// <summary>Starts (<see langword="true"/>) or ends something that pauses an auto-advancing carousel (<see cref="OverlayJsModule.CarouselAsync"/>).</summary>
    public Func<CarouselPauseReason, bool, Task>? CarouselInteraction { get; init; }

    /// <summary>Section reached in a scrollspy, or none (<see cref="OverlayJsModule.ScrollSpyAsync"/>).</summary>
    public Func<string?, Task>? ScrollspyActivated { get; init; }

    /// <summary>Called by <c>overlay.js</c>: <c>'next'</c> or <c>'prev'</c>.</summary>
    [JSInvokable]
    public Task OnCarouselNavigate(string direction)
    {
        CarouselDirection? sentido = direction switch
        {
            "next" => CarouselDirection.Next,
            "prev" => CarouselDirection.Previous,
            _ => null,
        };
        return sentido is { } s && CarouselNavigated is { } callback ? callback(s) : Task.CompletedTask;
    }

    /// <summary>Called by <c>overlay.js</c>: <c>'hover'</c>, <c>'focus'</c>, or <c>'reducedMotion'</c>, and whether it starts or ends.</summary>
    [JSInvokable]
    public Task OnCarouselInteraction(string kind, bool active)
    {
        CarouselPauseReason? tipo = kind switch
        {
            "hover" => CarouselPauseReason.Hover,
            "focus" => CarouselPauseReason.Focus,
            "reducedMotion" => CarouselPauseReason.ReducedMotion,
            _ => null,
        };
        return tipo is { } t && CarouselInteraction is { } callback ? callback(t, active) : Task.CompletedTask;
    }

    /// <summary>Called by <c>overlay.js</c> with the id of the section reached, or <see langword="null"/>.</summary>
    [JSInvokable]
    public Task OnScrollspyActivate(string? id) => ScrollspyActivated?.Invoke(id) ?? Task.CompletedTask;
}

/// <summary>What pauses an auto-advancing carousel (#18).</summary>
internal enum CarouselPauseReason
{
    /// <summary>The pointer is over it.</summary>
    Hover,

    /// <summary>Focus is inside.</summary>
    Focus,

    /// <summary>The user prefers reduced motion (<c>prefers-reduced-motion: reduce</c>).</summary>
    ReducedMotion,
}

/// <summary>Reason why the browser proposes closing a popup.</summary>
internal enum OverlayDismissReason
{
    /// <summary>Escape key with focus on the reference or the popup.</summary>
    Escape,

    /// <summary>Click outside the reference and the popup.</summary>
    ClickOutside,

    /// <summary>Click inside the popup (except on form controls).</summary>
    ClickInside,

    /// <summary>Focus moves to an element outside the reference and the popup (Tab).</summary>
    FocusOutside,

    // Modal, Offcanvas and Toast (#17).

    /// <summary>The window reaches the breakpoint at which a responsive panel stops being one (<see cref="OverlayJsModule.LayerAsync"/>).</summary>
    Breakpoint,
}
