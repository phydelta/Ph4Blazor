using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>Phase of the enter and exit transition of a <see cref="Modal"/>, <see cref="Offcanvas"/> or <see cref="Toast"/>.</summary>
internal enum OverlayPhase
{
    /// <summary>Hidden: the modal and the toast are not rendered; the side panel, without <c>show</c>.</summary>
    Hidden,

    /// <summary>
    /// Entering: rendered in the initial state of the transition and, after a <c>reflow</c>
    /// (<see cref="OverlayTransition.Revealed"/>), in the final state, while the CSS transition lasts.
    /// </summary>
    Entering,

    /// <summary>Visible, with the enter transition finished.</summary>
    Shown,

    /// <summary>Leaving: rendered without <c>show</c> while the CSS transition lasts.</summary>
    Leaving,
}

/// <summary>
/// Common state machine of the overlays (#17): Bootstrap's <c>fade</c>/<c>show</c> animations without
/// <c>bootstrap.js</c>. The component requests <see cref="Show"/> or <see cref="Hide"/>, renders according to
/// <see cref="Phase"/> and <see cref="Revealed"/>, and calls <see cref="SyncAsync"/> from <c>OnAfterRenderAsync</c>
/// (only with interactivity): there the <c>reflow</c> is forced, the end of the transition is awaited
/// (<see cref="OverlayJsModule.WaitForTransitionAsync"/>) and the hooks are called.
/// </summary>
/// <remarks>
/// Without interactivity (Static SSR, prerendering) <see cref="SyncAsync"/> is never called: a component that is visible
/// from the start (<see cref="ShowImmediately"/>) stays at <see cref="OverlayPhase.Shown"/>, with the same markup it
/// will have in interactive mode. If there is no JavaScript, the waits end immediately.
/// </remarks>
internal sealed class OverlayTransition(Func<OverlayJsModule> module, Action render)
{
    private int _generation;
    private bool _attached;
    private bool _leavingHandled;
    private bool _syncing;
    private bool _resync;
    private volatile bool _disposed;

    /// <summary>Current phase.</summary>
    public OverlayPhase Phase { get; private set; }

    /// <summary>In <see cref="OverlayPhase.Entering"/>, whether the final state (<c>show</c>) has already been applied.</summary>
    public bool Revealed { get; private set; }

    /// <summary>Open or opening (what the user sees as "visible").</summary>
    public bool IsOpen => Phase is OverlayPhase.Entering or OverlayPhase.Shown;

    /// <summary>Whether the component must render the overlay (any phase except <see cref="OverlayPhase.Hidden"/>).</summary>
    public bool IsRendered => Phase != OverlayPhase.Hidden;

    /// <summary>Whether it has <c>show</c>: entering already revealed, or visible.</summary>
    public bool HasShowClass => Phase == OverlayPhase.Shown || (Phase == OverlayPhase.Entering && Revealed);

    /// <summary>Element whose CSS transition is awaited.</summary>
    public required Func<ElementReference> TransitionElement { get; init; }

    /// <summary>Element on which the <c>reflow</c> is forced before revealing (default: <see cref="TransitionElement"/>).</summary>
    public Func<ElementReference>? ReflowElement { get; init; }

    /// <summary>When it starts opening, already rendered (modal layer, scroll lock).</summary>
    public Func<Task>? Attaching { get; init; }

    /// <summary>When the enter transition ends (focus, timer, <c>OnShown</c>).</summary>
    public Func<Task>? Shown { get; init; }

    /// <summary>When it starts closing, already rendered without <c>show</c> (return focus, stop the timer).</summary>
    public Func<Task>? Leaving { get; init; }

    /// <summary>When the exit transition ends (release the layer and the scroll, <c>OnHidden</c>).</summary>
    public Func<Task>? Hidden { get; init; }

    /// <summary>
    /// Visible from the first render, without animation: the markup of the prerender and of Static SSR is the final one and
    /// does not change when interactivity arrives. The <see cref="Attaching"/> and <see cref="Shown"/> hooks are called in the
    /// first <see cref="SyncAsync"/>.
    /// </summary>
    public void ShowImmediately()
    {
        _generation++;
        Phase = OverlayPhase.Shown;
        Revealed = true;
        _leavingHandled = false;
    }

    /// <summary>Starts opening. Returns <see langword="false"/> if it was already open or opening.</summary>
    public bool Show()
    {
        if (IsOpen || _disposed)
        {
            return false;
        }

        _generation++;
        // From Leaving the element is already in the DOM: it goes straight back to the final state and the transition is reversed.
        Revealed = Phase == OverlayPhase.Leaving;
        Phase = OverlayPhase.Entering;
        _leavingHandled = false;
        return true;
    }

    /// <summary>Starts closing. Returns <see langword="false"/> if it was already closed or closing.</summary>
    public bool Hide()
    {
        if (!IsOpen || _disposed)
        {
            return false;
        }

        _generation++;
        Phase = OverlayPhase.Leaving;
        Revealed = false;
        _leavingHandled = false;
        return true;
    }

    /// <summary>
    /// Advances the transition after a render. Renders that arrive while waiting for the browser are accumulated and
    /// handled in the same round.
    /// </summary>
    public async Task SyncAsync()
    {
        if (_syncing)
        {
            _resync = true;
            return;
        }

        _syncing = true;
        try
        {
            do
            {
                _resync = false;
                if (_disposed)
                {
                    return;
                }
                await StepAsync();
            }
            while (_resync && !_disposed);
        }
        finally
        {
            _syncing = false;
        }
    }

    /// <summary>From here on, JavaScript and the hooks are not called.</summary>
    public void Dispose() => _disposed = true;

    private async Task StepAsync()
    {
        var generation = _generation;
        switch (Phase)
        {
            case OverlayPhase.Entering:
                await AttachAsync();
                if (!Revealed)
                {
                    await module().ReflowAsync((ReflowElement ?? TransitionElement)());
                    if (generation == _generation && !_disposed)
                    {
                        Revealed = true;
                        render();
                    }
                    return;
                }

                await module().WaitForTransitionAsync(TransitionElement());
                if (generation != _generation || _disposed)
                {
                    return;
                }
                Phase = OverlayPhase.Shown;
                render();
                await InvokeAsync(Shown);
                return;

            case OverlayPhase.Shown when !_attached:
                // Visible from the first render (ShowImmediately): there is no transition to wait for.
                await AttachAsync();
                if (generation == _generation && !_disposed)
                {
                    await InvokeAsync(Shown);
                }
                return;

            case OverlayPhase.Leaving:
                if (!_leavingHandled)
                {
                    _leavingHandled = true;
                    await InvokeAsync(Leaving);
                }

                await module().WaitForTransitionAsync(TransitionElement());
                if (generation != _generation || _disposed)
                {
                    return;
                }
                Phase = OverlayPhase.Hidden;
                Revealed = false;
                _attached = false;
                render();
                await InvokeAsync(Hidden);
                return;
        }
    }

    private async Task AttachAsync()
    {
        if (!_attached)
        {
            _attached = true;
            await InvokeAsync(Attaching);
        }
    }

    private static Task InvokeAsync(Func<Task>? hook) => hook?.Invoke() ?? Task.CompletedTask;
}
