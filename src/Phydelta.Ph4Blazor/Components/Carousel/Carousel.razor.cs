using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap carousel without <c>bootstrap.js</c>: slides (<see cref="CarouselItem"/>) that are moved with the
/// previous/next controls, the indicators, the keyboard arrows, the touch gesture, or alone (<see cref="Ride"/>),
/// with sliding or fading (<see cref="Fade"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;Carousel @bind-ActiveIndex="index" Ride="CarouselRide.OnLoad" Fade="true" AriaLabel="What's new"&gt;
///   &lt;CarouselItem&gt;&lt;img class="d-block w-100" src="1.jpg" alt="First" /&gt;&lt;/CarouselItem&gt;
///   &lt;CarouselItem Interval="TimeSpan.FromSeconds(2)"&gt;
///     &lt;img class="d-block w-100" src="2.jpg" alt="Second" /&gt;
///     &lt;Caption&gt;&lt;h5&gt;Title&lt;/h5&gt;&lt;p&gt;Text&lt;/p&gt;&lt;/Caption&gt;
///   &lt;/CarouselItem&gt;
/// &lt;/Carousel&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Behavior (that of Bootstrap 5.3's <c>carousel.js</c>): the move places the arriving slide
/// (<c>carousel-item-next</c>/<c>prev</c>), forces a <c>reflow</c>, applies <c>carousel-item-start</c>/<c>end</c> to the
/// two and waits for the end of the CSS transition. While it runs, other requests are ignored (a new
/// <see cref="ActiveIndex"/> is applied when it ends). With <see cref="Wrap"/> it wraps around at the ends. With
/// <see cref="Ride"/> it moves on its own every <see cref="Interval"/> (or the <see cref="CarouselItem.Interval"/> of
/// the slide) and stops while the pointer (<see cref="PauseOnHover"/>) or the focus is inside, if the user prefers
/// reduced motion (<c>prefers-reduced-motion</c>) or if they press the pause button.</para>
/// <para>Accessibility (the "Carousel" pattern of the WAI-ARIA APG): region with <c>aria-roledescription="carousel"</c> and
/// <see cref="AriaLabel"/>; each slide is a group with <c>aria-roledescription="slide"</c> and
/// <c>aria-label="N of M"</c>; the slides are in an <c>aria-live</c> region (<c>off</c> while it moves on its own,
/// <c>polite</c> otherwise); the controls have hidden text and <c>aria-controls</c>, and the current indicator has
/// <c>aria-current</c>. If it moves on its own there is one button to pause and resume it (WCAG 2.2.2, <see cref="PauseButton"/>).
/// The left/right arrows move between slides with focus inside (respecting RTL).</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): moving between slides requires interactivity. In
/// <b>Static SSR</b> the slide at <see cref="ActiveIndex"/> is shown, without controls or pause button, with the
/// indicators disabled (they only say which one is shown) and without a timer or JavaScript. In <b>prerendering</b> the
/// markup is the interactive one; the JavaScript (keyboard, gesture, pause) and the timer start when interactivity arrives.</para>
/// <para>JavaScript: with interactivity the support module (<c>overlay.js</c>) is loaded for the keyboard, the gesture and
/// the pause (except with <see cref="Keyboard"/>, <see cref="Touch"/> and <see cref="Ride"/> disabled) and to wait for the
/// end of each animation. The timer uses the registered <see cref="TimeProvider"/>.</para>
/// <para>The slides are numbered in the order they are created; to change their number or order on the fly, use
/// <c>@key</c>.</para>
/// </remarks>
public partial class Carousel : IAsyncDisposable
{
    private readonly List<CarouselItem> _items = [];
    private readonly string _generatedId = ElementIds.Next("carousel");

    private ElementReference _element;
    private bool _initialized;
    private int _activeIndexParameter;
    private CarouselRide _rideParameter;
    private int _active;
    private int _target = -1;
    private CarouselDirection _direction;
    private SlidePhase _phase;
    private int? _pending;
    private int _generation;
    private bool _stepping;
    private bool _restep;

    private bool _interactive;
    private bool _cycling;
    private bool _userPaused;
    private bool _hovered;
    private bool _focused;
    private bool _reducedMotion;
    private ITimer? _timer;

    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _behavior;
    private (bool Keyboard, bool Touch, bool Autoplay, bool PauseOnHover)? _behaviorOptions;
    private bool _disposed;

    private enum SlidePhase
    {
        None,
        Preparing,
        Sliding,
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    /// <summary>Slides (<see cref="CarouselItem"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Index (from 0) of the slide being shown. Supports <c>@bind-ActiveIndex</c>; default is the first.</summary>
    [Parameter] public int ActiveIndex { get; set; }

    /// <summary>
    /// Fires when a move to another slide starts (Bootstrap's <c>slide</c> event), triggered by the user,
    /// the timer, or code, with its index.
    /// </summary>
    [Parameter] public EventCallback<int> ActiveIndexChanged { get; set; }

    /// <summary>Fires when the move to another slide ends (Bootstrap's <c>slid</c> event), with its index.</summary>
    [Parameter] public EventCallback<int> OnSlid { get; set; }

    /// <summary>When it starts moving on its own (by default, never). Requires interactivity.</summary>
    [Parameter] public CarouselRide Ride { get; set; }

    /// <summary>Time each slide is shown when it moves on its own (default 5 s, as in Bootstrap).</summary>
    [Parameter] public TimeSpan Interval { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>Wraps around when reaching the beginning or the end (default).</summary>
    [Parameter] public bool Wrap { get; set; } = true;

    /// <summary>The left/right arrows move between slides with focus inside (default).</summary>
    [Parameter] public bool Keyboard { get; set; } = true;

    /// <summary>A left or right touch gesture moves between slides (default).</summary>
    [Parameter] public bool Touch { get; set; } = true;

    /// <summary>If it moves on its own, it stops when the pointer is over it (default). With focus inside it always stops.</summary>
    [Parameter] public bool PauseOnHover { get; set; } = true;

    /// <summary>Animation between slides (<c>slide</c>, default).</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Fade instead of sliding (<c>carousel-fade</c>).</summary>
    [Parameter] public bool Fade { get; set; }

    /// <summary>Dark controls, indicators and text (<c>carousel-dark</c>), for light images.</summary>
    [Parameter] public bool Dark { get; set; }

    /// <summary>Look of the controls: Bootstrap's or the styled one (<c>theme-slider</c>).</summary>
    [Parameter] public CarouselVariant Variant { get; set; }

    /// <summary>Shows the previous and next controls (default).</summary>
    [Parameter] public bool Controls { get; set; } = true;

    /// <summary>Shows the indicators (default).</summary>
    [Parameter] public bool Indicators { get; set; } = true;

    /// <summary>Shows the pause button if it moves on its own (default; remove it only if you add another control to stop it).</summary>
    [Parameter] public bool PauseButton { get; set; } = true;

    /// <summary>Content of the previous control instead of the Bootstrap icon (e.g. a custom icon).</summary>
    [Parameter] public RenderFragment? PreviousIcon { get; set; }

    /// <summary>Content of the next control instead of the Bootstrap icon.</summary>
    [Parameter] public RenderFragment? NextIcon { get; set; }

    /// <summary>Additional classes of the slides container (<c>carousel-inner</c>), such as <c>rounded</c>.</summary>
    [Parameter] public string? InnerClass { get; set; }

    /// <summary>Accessible name of the region. Without a value, the localized text (<see cref="Ph4TextKeys.CarouselAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Hidden text of the previous control. Without a value, the localized text (<see cref="Ph4TextKeys.Previous"/>).</summary>
    [Parameter] public string? PreviousLabel { get; set; }

    /// <summary>Hidden text of the next control. Without a value, the localized text (<see cref="Ph4TextKeys.Next"/>).</summary>
    [Parameter] public string? NextLabel { get; set; }

    /// <summary>Accessible name of the pause button while it moves on its own. Without a value, the localized text (<see cref="Ph4TextKeys.CarouselPause"/>).</summary>
    [Parameter] public string? PauseLabel { get; set; }

    /// <summary>Accessible name of the pause button with the carousel paused. Without a value, the localized text (<see cref="Ph4TextKeys.CarouselPlay"/>).</summary>
    [Parameter] public string? PlayLabel { get; set; }

    /// <summary>Format of the name of each indicator, with <c>{0}</c> the slide number. Without a value, the localized text (<see cref="Ph4TextKeys.CarouselIndicatorLabel"/>).</summary>
    [Parameter] public string? IndicatorLabelFormat { get; set; }

    /// <summary>Format of the name of each slide, with <c>{0}</c> its number and <c>{1}</c> the total. Without a value, the localized text (<see cref="Ph4TextKeys.SlideLabel"/>).</summary>
    [Parameter] public string? SlideLabelFormat { get; set; }

    /// <summary>Number of slides.</summary>
    public int Count => _items.Count;

    /// <summary>Index of the slide being shown or, during a move, of the arriving one.</summary>
    public int CurrentIndex => _phase != SlidePhase.None ? _target : ActiveItemIndex;

    /// <summary>Whether it is moving from one slide to another (animation in progress).</summary>
    public bool IsSliding => _phase != SlidePhase.None;

    /// <summary>
    /// Whether it is moving on its own right now: with <see cref="Ride"/>, and not paused by the user, the pointer, the focus,
    /// or reduced motion.
    /// </summary>
    public bool IsPlaying => _timer is not null;

    private string RootId => Id ?? _generatedId;

    private string InnerId => $"{RootId}-inner";

    private int ActiveItemIndex => _items.Count == 0 ? 0 : Math.Clamp(_active, 0, _items.Count - 1);

    private int IndicatorIndex => CurrentIndex;

    // What the user sees as "auto-advancing" (the pause button text and aria-live) does not change with the pointer or focus.
    private bool IsRotating => !IsStaticRendering && _cycling && !_userPaused && _items.Count > 1;

    private bool ShowPauseButton => PauseButton && Ride != CarouselRide.None && !IsStaticRendering && _items.Count > 1;

    private string? CarouselClasses => CombineClass(new CssBuilder(StyleProvider.Carousel(Animated, Fade, Dark, Variant))
        // As carousel.js with pointer events: touch-action: pan-y so that a horizontal gesture does not move the page.
        .AddClass("pointer-event", Touch && !IsStaticRendering));

    private string InnerClasses => new CssBuilder(StyleProvider.CarouselInner()).AddClass(InnerClass).Build()!;

    private bool ShouldRun => _interactive && !_disposed && _cycling && !_userPaused && !_hovered && !_focused && !_reducedMotion
        && _phase == SlidePhase.None && _items.Count > 1 && (Wrap || ActiveItemIndex < _items.Count - 1);

    /// <summary>Moves to the next slide (or to the first, with <see cref="Wrap"/>).</summary>
    public Task NextAsync() => StepCoreAsync(CarouselDirection.Next, fromUser: false);

    /// <summary>Moves to the previous slide (or to the last, with <see cref="Wrap"/>).</summary>
    public Task PreviousAsync() => StepCoreAsync(CarouselDirection.Previous, fromUser: false);

    /// <summary>Moves to slide <paramref name="index"/> (from 0).</summary>
    public Task SlideToAsync(int index) =>
        SlideCoreAsync(index, index > ActiveItemIndex ? CarouselDirection.Next : CarouselDirection.Previous, fromUser: false);

    /// <summary>Stops moving on its own until <see cref="PlayAsync"/> (like the pause button).</summary>
    public Task PauseAsync() => SetUserPausedAsync(true);

    /// <summary>Starts or resumes moving on its own (Bootstrap's <c>cycle()</c>), even if <see cref="Ride"/> was <see cref="CarouselRide.AfterInteraction"/>.</summary>
    public Task PlayAsync() => SetUserPausedAsync(false);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Interval < TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{nameof(Carousel)}.{nameof(Interval)} cannot be negative.");
        }

        if (!_initialized)
        {
            _initialized = true;
            _activeIndexParameter = ActiveIndex;
            _active = ActiveIndex;
            _rideParameter = Ride;
            _cycling = Ride == CarouselRide.OnLoad;
        }
        else
        {
            if (ActiveIndex != _activeIndexParameter)
            {
                _activeIndexParameter = ActiveIndex;
                RequestIndex(ActiveIndex);
            }

            if (Ride != _rideParameter)
            {
                _rideParameter = Ride;
                _cycling = Ride == CarouselRide.OnLoad || (Ride == CarouselRide.AfterInteraction && _cycling);
            }
        }

        UpdateTimer();
    }

    /// <inheritdoc />
    // Without interactivity (Static SSR, prerender) there is no JavaScript or timer: the server does not call
    // OnAfterRenderAsync, but other hosts (bUnit) do.
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        if (firstRender)
        {
            _interactive = true;
        }

        await SyncBehaviorAsync();
        if (firstRender)
        {
            UpdateTimer();
        }
        await AdvanceAsync();
    }

    internal void Register(CarouselItem item)
    {
        _items.Add(item);
        Render();
    }

    internal void Unregister(CarouselItem item)
    {
        var indice = _items.IndexOf(item);
        if (indice < 0)
        {
            return;
        }

        _items.RemoveAt(indice);
        if (_phase != SlidePhase.None)
        {
            // A slide that disappears midway through a step is finished in place, without animation.
            _generation++;
            _active = _target > indice ? _target - 1 : _target;
            _phase = SlidePhase.None;
            _target = -1;
        }
        else if (indice < _active)
        {
            _active--;
        }

        if (!_disposed)
        {
            Render();
            UpdateTimer(restart: true);
        }
    }

    internal string? ItemClasses(CarouselItem item)
    {
        var indice = _items.IndexOf(item);
        var clases = new CssBuilder(StyleProvider.CarouselItem());
        if (_phase == SlidePhase.None)
        {
            return clases.AddClass("active", indice == ActiveItemIndex).Build();
        }

        // carousel.js state classes: the arriving one is placed (next/prev) and then both move (start/end).
        var siguiente = _direction == CarouselDirection.Next;
        var desplazando = _phase == SlidePhase.Sliding;
        if (indice == _active)
        {
            clases.AddClass("active").AddClass(siguiente ? "carousel-item-start" : "carousel-item-end", desplazando);
        }
        else if (indice == _target)
        {
            clases.AddClass(siguiente ? "carousel-item-next" : "carousel-item-prev")
                .AddClass(siguiente ? "carousel-item-start" : "carousel-item-end", desplazando);
        }

        return clases.Build();
    }

    internal string SlideLabel(CarouselItem item) =>
        string.Format(Culture, SlideLabelFormat ?? GetText(Ph4TextKeys.SlideLabel), _items.IndexOf(item) + 1, _items.Count);

    internal string SlideRoleDescription => GetText(Ph4TextKeys.CarouselSlideRoleDescription);

    private string IndicatorLabel(int index) =>
        string.Format(Culture, IndicatorLabelFormat ?? GetText(Ph4TextKeys.CarouselIndicatorLabel), index + 1);

    private Task StepAsync(CarouselDirection direction) => StepCoreAsync(direction, fromUser: true);

    private Task GoToAsync(int index) =>
        SlideCoreAsync(index, index > ActiveItemIndex ? CarouselDirection.Next : CarouselDirection.Previous, fromUser: true);

    private Task StepCoreAsync(CarouselDirection direction, bool fromUser)
    {
        var total = _items.Count;
        if (total < 2 || _phase != SlidePhase.None)
        {
            return Task.CompletedTask;
        }

        var destino = ActiveItemIndex + (direction == CarouselDirection.Next ? 1 : -1);
        if (destino < 0 || destino >= total)
        {
            if (!Wrap)
            {
                return Task.CompletedTask;
            }
            destino = (destino + total) % total;
        }

        return SlideCoreAsync(destino, direction, fromUser);
    }

    private async Task SlideCoreAsync(int index, CarouselDirection direction, bool fromUser)
    {
        if (fromUser && Ride == CarouselRide.AfterInteraction)
        {
            // data-bs-ride="true": starts advancing on its own after the first interaction.
            _cycling = true;
        }

        var animado = BeginSlide(index, direction);
        if (animado is null)
        {
            UpdateTimer();
            return;
        }

        await ActiveIndexChanged.InvokeAsync(CurrentIndex);
        if (animado == false)
        {
            await OnSlid.InvokeAsync(ActiveItemIndex);
            UpdateTimer(restart: true);
        }
    }

    // null: no step; false: change right away (without animation or without interactivity); true: animation running.
    private bool? BeginSlide(int index, CarouselDirection direction)
    {
        if (_disposed || _items.Count < 2 || _phase != SlidePhase.None)
        {
            return null;
        }

        var destino = Math.Clamp(index, 0, _items.Count - 1);
        if (destino == ActiveItemIndex)
        {
            return null;
        }

        StopTimer();
        if (!Animated || !_interactive)
        {
            _active = destino;
            Render();
            return false;
        }

        _generation++;
        _target = destino;
        _direction = direction;
        _phase = SlidePhase.Preparing;
        Render();
        return true;
    }

    // New ActiveIndex from the parent component: it is not notified back.
    private void RequestIndex(int index)
    {
        if (index == CurrentIndex)
        {
            return;
        }

        if (_phase != SlidePhase.None)
        {
            _pending = index;
            return;
        }

        BeginSlide(index, index > ActiveItemIndex ? CarouselDirection.Next : CarouselDirection.Previous);
    }

    // Advances the animation after each render. Renders that arrive while waiting for the browser accumulate.
    private async Task AdvanceAsync()
    {
        if (_stepping)
        {
            _restep = true;
            return;
        }

        _stepping = true;
        try
        {
            do
            {
                _restep = false;
                var generacion = _generation;
                if (_phase == SlidePhase.Preparing && _target >= 0 && _target < _items.Count)
                {
                    await GetModule().ReflowAsync(_items[_target].Element);
                    if (generacion == _generation && !_disposed)
                    {
                        _phase = SlidePhase.Sliding;
                        Render();
                    }
                }
                else if (_phase == SlidePhase.Sliding && _active < _items.Count)
                {
                    await GetModule().WaitForTransitionAsync(_items[_active].Element);
                    if (generacion == _generation && !_disposed)
                    {
                        await CompleteSlideAsync();
                    }
                }
            }
            while (_restep && !_disposed);
        }
        finally
        {
            _stepping = false;
        }
    }

    private async Task CompleteSlideAsync()
    {
        _active = _target;
        _target = -1;
        _phase = SlidePhase.None;
        Render();
        await OnSlid.InvokeAsync(_active);
        UpdateTimer(restart: true);

        if (_pending is { } pendiente)
        {
            _pending = null;
            RequestIndex(pendiente);
        }
    }

    private void UpdateTimer(bool restart = false)
    {
        if (!ShouldRun)
        {
            StopTimer();
            return;
        }

        if (_timer is not null && !restart)
        {
            return;
        }

        StopTimer();
        var intervalo = _items[ActiveItemIndex].Interval ?? Interval;
        _timer = TimeProvider.CreateTimer(
            _ => _ = InvokeAsync(OnTimerAsync), null, intervalo < TimeSpan.Zero ? TimeSpan.Zero : intervalo, Timeout.InfiniteTimeSpan);
    }

    private Task OnTimerAsync()
    {
        StopTimer();
        return _disposed ? Task.CompletedTask : StepCoreAsync(CarouselDirection.Next, fromUser: false);
    }

    private void StopTimer()
    {
        _timer?.Dispose();
        _timer = null;
    }

    private Task SetUserPausedAsync(bool paused)
    {
        _userPaused = paused;
        if (!paused)
        {
            _cycling = true;
        }

        UpdateTimer(restart: true);
        if (!_disposed)
        {
            Render();
        }
        return Task.CompletedTask;
    }

    private Task TogglePauseAsync() => SetUserPausedAsync(IsRotating);

    private async Task SyncBehaviorAsync()
    {
        var opciones = (Keyboard, Touch, Autoplay: Ride != CarouselRide.None, PauseOnHover);
        if (_behaviorOptions == opciones)
        {
            return;
        }

        _behaviorOptions = opciones;
        await DisposeHandleAsync(ref _behavior);
        _hovered = _focused = _reducedMotion = false;
        if (opciones.Keyboard || opciones.Touch || opciones.Autoplay)
        {
            _behavior = await KeepAsync(GetModule().CarouselAsync(
                _element, GetCallbacks(), opciones.Keyboard, opciones.Touch, opciones.Autoplay, opciones.PauseOnHover));
        }
    }

    private Task OnNavigatedAsync(CarouselDirection direction) => InvokeAsync(() => StepCoreAsync(direction, fromUser: true));

    private Task OnInteractionAsync(CarouselPauseReason reason, bool active) => InvokeAsync(() =>
    {
        var antes = _hovered || _focused || _reducedMotion;
        switch (reason)
        {
            case CarouselPauseReason.Hover:
                _hovered = active;
                break;
            case CarouselPauseReason.Focus:
                _focused = active;
                break;
            case CarouselPauseReason.ReducedMotion:
                _reducedMotion = active;
                break;
        }

        // As carousel.js: when the pointer (or focus) leaves, the interval starts again.
        var ahora = _hovered || _focused || _reducedMotion;
        UpdateTimer(restart: antes && !ahora);
    });

    // Slides request their classes from the carousel when rendering: they are re-rendered with it (only once per
    // batch, even if their content does too).
    private void Render()
    {
        StateHasChanged();
        foreach (var item in _items)
        {
            item.Refresh();
        }
    }

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    private DotNetObjectReference<OverlayCallbacks> GetCallbacks() =>
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks
        {
            CarouselNavigated = OnNavigatedAsync,
            CarouselInteraction = OnInteractionAsync,
        });

    // If the component was released while waiting for the browser, DisposeAsync has not seen the new handle.
    private async Task<OverlayJsHandle?> KeepAsync(ValueTask<OverlayJsHandle?> pending)
    {
        var handle = await pending;
        if (handle is not null && _disposed)
        {
            await handle.DisposeAsync();
            return null;
        }
        return handle;
    }

    private static ValueTask DisposeHandleAsync(ref OverlayJsHandle? handle)
    {
        var actual = handle;
        handle = null;
        return actual?.DisposeAsync() ?? ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        StopTimer();
        await DisposeHandleAsync(ref _behavior);
        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }
        _callbacks?.Dispose();
        _callbacks = null;
        GC.SuppressFinalize(this);
    }
}
