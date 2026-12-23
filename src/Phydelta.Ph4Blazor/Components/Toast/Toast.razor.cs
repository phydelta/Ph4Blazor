using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap notification (<c>toast</c>) without <c>bootstrap.js</c>: header with title and time, body, close (X) button,
/// colors, and auto-hide. To launch them from code, use <see cref="ToastService"/> with a <see cref="ToastHost"/>;
/// to place them by hand, use a <see cref="ToastContainer"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;ToastContainer Position="ToastPosition.BottomEnd"&gt;
///   &lt;Toast @bind-Visible="visible" Title="Ph4Blazor" Subtitle="11 min ago"&gt;Hello!&lt;/Toast&gt;
/// &lt;/ToastContainer&gt;
/// &lt;Toast Visible="true" AutoHide="false" Color="Color.Primary"&gt;Saved.&lt;/Toast&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Behavior (that of Bootstrap 5.3's <c>toast.js</c>): when shown, <c>fade</c> animation that waits for the
/// end of the transition; with <see cref="AutoHide"/> it hides itself after <see cref="Delay"/>, and the timer
/// stops while the pointer or the focus is inside (and starts again on leaving). Hidden, it is not rendered.</para>
/// <para>Accessibility: <c>role="status"</c> and <c>aria-live="polite"</c> by default, or <c>role="alert"</c> and
/// <c>aria-live="assertive"</c> with <see cref="Assertive"/> (important notices); always <c>aria-atomic="true"</c>. If
/// you hide it with <see cref="AutoHide"/>, leave time to read it (<see cref="Delay"/>) and avoid putting controls in it
/// that the user needs.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): showing it, hiding it, and auto-hide require
/// interactivity. In <b>Static SSR</b> a notification with <see cref="Visible"/> set to <see langword="true"/> is
/// rendered visible, without a close button (<see cref="Dismissible"/> would do nothing) and without a timer. In <b>prerendering</b>
/// the markup is the same as interactive, and the timer starts when interactivity arrives. A notification that is
/// visible from the first render appears without animation.</para>
/// <para>The timer uses the registered <see cref="TimeProvider"/> (by default <see cref="TimeProvider.System"/>),
/// so time can be controlled in tests.</para>
/// </remarks>
public partial class Toast : IAsyncDisposable
{
    private readonly OverlayTransition _transition;
    private readonly Func<Task>[] _interactionHandlers;

    private ElementReference _element;
    // Without a handler (default) Blazor does not emit the event: without autoclose there are no calls to the circuit.
    private EventCallback _mouseEnter;
    private EventCallback _mouseLeave;
    private EventCallback _focusIn;
    private EventCallback _focusOut;
    private bool _hovered;
    private bool _focused;
    private bool _initialized;
    private bool _visibleParameter;
    private ITimer? _timer;
    private OverlayJsModule? _module;
    private volatile bool _disposed;

    /// <summary>Creates the notification.</summary>
    public Toast()
    {
        _transition = new OverlayTransition(GetModule, StateHasChanged)
        {
            TransitionElement = () => _element,
            Shown = OnTransitionShownAsync,
            Leaving = () =>
            {
                StopTimer();
                return Task.CompletedTask;
            },
            Hidden = () =>
            {
                // Outside the DOM, mouseleave and focusout no longer arrive: next time it starts without interaction.
                _hovered = _focused = false;
                return OnHidden.InvokeAsync();
            },
        };
        _interactionHandlers =
        [
            () => SetInteractionAsync(hovered: true, _focused),
            () => SetInteractionAsync(hovered: false, _focused),
            () => SetInteractionAsync(_hovered, focused: true),
            () => SetInteractionAsync(_hovered, focused: false),
        ];
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    /// <summary>Body of the notification (<c>toast-body</c>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Header title (<c>&lt;strong class="me-auto"&gt;</c>). With it (or with <see cref="HeaderContent"/>) there is a header.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Secondary header text, such as the time (<c>&lt;small&gt;</c>).</summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Custom header (replaces <see cref="Title"/> and <see cref="Subtitle"/>; the close button is added at the end).</summary>
    [Parameter] public RenderFragment? HeaderContent { get; set; }

    /// <summary>Whether the notification is visible. Supports <c>@bind-Visible</c>. By default, hidden.</summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>Fires when it is shown or hidden from inside (close button, auto-hide) or from code.</summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    /// <summary>Fires when the entry animation ends.</summary>
    [Parameter] public EventCallback OnShown { get; set; }

    /// <summary>Fires when the exit animation ends, once it is no longer on the page.</summary>
    [Parameter] public EventCallback OnHidden { get; set; }

    /// <summary>Background color (<c>text-bg-primary border-0</c>; a theme can change the classes), or none.</summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>Hides itself after <see cref="Delay"/> (by default, as in Bootstrap).</summary>
    [Parameter] public bool AutoHide { get; set; } = true;

    /// <summary>Time until auto-hide (default 5 s).</summary>
    [Parameter] public TimeSpan Delay { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>Entry and exit animation (<c>fade</c>, default).</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Important notice: <c>role="alert"</c> and <c>aria-live="assertive"</c> instead of <c>status</c>/<c>polite</c>.</summary>
    [Parameter] public bool Assertive { get; set; }

    /// <summary>Shows the close (X) button (default; requires interactivity, omitted in Static SSR).</summary>
    [Parameter] public bool Dismissible { get; set; } = true;

    /// <summary>Accessible name of the close (X) button. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>Whether the notification is visible or appearing right now.</summary>
    public bool IsVisible => _transition.IsOpen;

    private bool HasHeader => HeaderContent is not null || Title is not null;

    private bool IsClosable => Dismissible && !IsStaticRendering;

    private string? ToastClass => CombineClass(new CssBuilder(StyleProvider.Toast(Color))
        .AddClass("fade", Animated)
        .AddClass("show")
        // As in toast.js: "showing" (opacity 0) while the entrance is being prepared and during the exit.
        .AddClass("showing", !_transition.HasShowClass));

    /// <summary>Shows the notification.</summary>
    public Task ShowAsync() => SetVisibleAsync(true);

    /// <summary>Hides the notification.</summary>
    public Task HideAsync() => SetVisibleAsync(false);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Delay < TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{nameof(Toast)}.{nameof(Delay)} cannot be negative.");
        }

        if (!_initialized)
        {
            _initialized = true;
            _visibleParameter = Visible;
            if (Visible)
            {
                _transition.ShowImmediately();
            }
        }
        else if (Visible != _visibleParameter)
        {
            _visibleParameter = Visible;
            ApplyVisible(Visible);
        }

        // Paused while the pointer or focus is inside, only if there is a timer (each event is a call to the circuit).
        var conPausa = AutoHide && !IsStaticRendering;
        _mouseEnter = conPausa ? EventCallback.Factory.Create(this, _interactionHandlers[0]) : default;
        _mouseLeave = conPausa ? EventCallback.Factory.Create(this, _interactionHandlers[1]) : default;
        _focusIn = conPausa ? EventCallback.Factory.Create(this, _interactionHandlers[2]) : default;
        _focusOut = conPausa ? EventCallback.Factory.Create(this, _interactionHandlers[3]) : default;
        if (!AutoHide)
        {
            StopTimer();
        }
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        RendererInfo.IsInteractive && !_disposed ? _transition.SyncAsync() : Task.CompletedTask;

    private bool ApplyVisible(bool visible) => visible ? _transition.Show() : _transition.Hide();

    private async Task SetVisibleAsync(bool visible)
    {
        if (_disposed || !ApplyVisible(visible))
        {
            return;
        }

        if (!visible)
        {
            StopTimer();
        }
        StateHasChanged();
        await VisibleChanged.InvokeAsync(visible);
    }

    private async Task OnTransitionShownAsync()
    {
        ScheduleHide();
        await OnShown.InvokeAsync();
    }

    private void ScheduleHide()
    {
        StopTimer();
        if (AutoHide && !_hovered && !_focused && !_disposed && _transition.Phase == OverlayPhase.Shown)
        {
            _timer = TimeProvider.CreateTimer(
                _ => _ = InvokeAsync(HideAsync), null, Delay, Timeout.InfiniteTimeSpan);
        }
    }

    private void StopTimer()
    {
        _timer?.Dispose();
        _timer = null;
    }

    // As in toast.js: while the pointer or focus is inside it is not hidden; when both leave, the timer starts again.
    private Task SetInteractionAsync(bool hovered, bool focused)
    {
        var antes = _hovered || _focused;
        _hovered = hovered;
        _focused = focused;
        if (_hovered || _focused)
        {
            StopTimer();
        }
        else if (antes)
        {
            ScheduleHide();
        }
        return Task.CompletedTask;
    }

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _transition.Dispose();
        StopTimer();
        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }
        GC.SuppressFinalize(this);
    }
}
