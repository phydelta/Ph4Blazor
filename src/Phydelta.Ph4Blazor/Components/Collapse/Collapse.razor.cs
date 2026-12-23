using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Collapsible content (Bootstrap's <c>collapse</c>) with the state in C#: it opens and closes with
/// <c>@bind-Expanded</c> or with <see cref="ShowAsync"/>, <see cref="HideAsync"/> and <see cref="ToggleAsync"/>, and animates
/// the height (or the width with <see cref="Horizontal"/>) with Bootstrap's <c>collapsing</c> class, without
/// <c>bootstrap.js</c>.
/// </summary>
/// <example>
/// <code>
/// &lt;Button aria-expanded="@(open ? "true" : "false")" aria-controls="details"
///         OnClick="() =&gt; open = !open"&gt;Details&lt;/Button&gt;
/// &lt;Collapse Id="details" @bind-Expanded="open"&gt;…&lt;/Collapse&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: in Static SSR and during prerendering the initial state is rendered (<c>collapse</c> or
/// <c>collapse show</c>) and no JavaScript is loaded; opening and closing it requires interactivity. The component has
/// no controls of its own: the trigger belongs to the consumer (a <see cref="Button"/> with <c>OnClick</c> is already
/// disabled in Static SSR). If the content must be visible without interactivity, open it from the start
/// (<see cref="Expanded"/>) or use an <see cref="Accordion"/>, which degrades to <c>&lt;details&gt;</c> in Static SSR.
/// Without interactivity (also during prerendering) a change of state is not animated.</para>
/// <para>Animation: to know the height of the content, it loads on demand, the first time it animates, a minimal
/// JavaScript module (<c>Collapse.razor.js</c>) that reads measurements from the DOM and sets the height (or width) of
/// the animation via CSSOM (<c>element.style</c>), with no generated <c>style</c> attribute: it works with a
/// <i>Content Security Policy</i> without <c>'unsafe-inline'</c> in <c>style-src</c> (#75). Blazor sets the classes.
/// The end of the transition comes with the <c>transitionend</c> event (and, in case it does not arrive, with a timer
/// for the duration of the transition). With <c>prefers-reduced-motion</c> or <see cref="Animated"/> set to
/// <see langword="false"/>, it changes state without animation and without JavaScript.</para>
/// <para>If another state is requested during an animation, it is applied when this one ends (as in Bootstrap, which
/// ignores the request; here it is not lost).</para>
/// <para>Accessibility: the element that opens it must have <c>aria-expanded</c> and <c>aria-controls</c> with the
/// <see cref="Ph4ComponentBase.Id"/> of this component (the component does not know its trigger).
/// <see cref="Accordion"/> does it for you.</para>
/// <para>As in Bootstrap, do not put padding on the element itself: it goes in a child.</para>
/// </remarks>
public partial class Collapse : Ph4ComponentBase, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Collapse/Collapse.razor.js";
    internal const string MeasureFunction = "measure";

    // Third argument of measure: which size is set inline after measuring.
    internal const string SizeContent = "content";
    internal const string SizeCurrent = "current";
    internal const string SizeClear = "clear";

    // Margin over the transition duration before it is considered finished without transitionend.
    private const double FallbackMarginMs = 50;

    private ElementReference _element;
    private IJSObjectReference? _module;
    private Phase _phase;
    private Step _step;
    private bool _sizeApplied; // The module has left an inline height (or width) that must be removed when finished.
    private bool _target;
    private bool _initialized;
    private bool _lastExpanded;
    private int _version;
    private bool? _pendingNotification; // true: OnShown; false: OnHidden
    private volatile bool _disposed;

    private enum Phase { Hidden, Showing, Shown, Hiding }

    private enum Step { None, Busy, MeasureToShow, MeasureToHide, Reflow, AwaitTransitionEnd }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Collapsible content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Whether it is open. Bind it with <c>@bind-Expanded</c>: the component notifies with <see cref="ExpandedChanged"/>
    /// when it changes through <see cref="ShowAsync"/>, <see cref="HideAsync"/> or <see cref="ToggleAsync"/>.
    /// </summary>
    [Parameter] public bool Expanded { get; set; }

    /// <summary>Raised when the requested state changes (when the animation starts, not when it ends).</summary>
    [Parameter] public EventCallback<bool> ExpandedChanged { get; set; }

    /// <summary>Collapses horizontally (<c>collapse-horizontal</c>): the content needs a fixed width.</summary>
    [Parameter] public bool Horizontal { get; set; }

    /// <summary>Animates opening and closing (default). Without animation, no JavaScript is loaded.</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Raised when it has finished opening (after the animation).</summary>
    [Parameter] public EventCallback OnShown { get; set; }

    /// <summary>Raised when it has finished closing (after the animation).</summary>
    [Parameter] public EventCallback OnHidden { get; set; }

    /// <summary>Requested state: open or opening.</summary>
    public bool IsExpanded => _target;

    /// <summary>Whether it is animating.</summary>
    public bool IsTransitioning => _phase is Phase.Showing or Phase.Hiding || _step != Step.None;

    /// <summary>Opens it and notifies with <see cref="ExpandedChanged"/> (requires interactivity).</summary>
    public Task ShowAsync() => SetExpandedAsync(true);

    /// <summary>Closes it and notifies with <see cref="ExpandedChanged"/> (requires interactivity).</summary>
    public Task HideAsync() => SetExpandedAsync(false);

    /// <summary>Opens it if closed, and closes it if open, and notifies with <see cref="ExpandedChanged"/>.</summary>
    public Task ToggleAsync() => SetExpandedAsync(!_target);

    private string? ClassValue => CombineClass(_phase switch
    {
        Phase.Hidden => StyleProvider.Collapse(Horizontal),
        Phase.Shown => new CssBuilder(StyleProvider.Collapse(Horizontal)).AddClass("show").Build(),
        _ => StyleProvider.Collapsing(Horizontal),
    });

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!_initialized)
        {
            _initialized = true;
            _lastExpanded = _target = Expanded;
            _phase = Expanded ? Phase.Shown : Phase.Hidden;
        }
        else if (Expanded != _lastExpanded)
        {
            _lastExpanded = Expanded;
            Request(Expanded);
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // Once opening finishes, the inline height is removed (it depends on the content again).
        if (_sizeApplied && _step == Step.None)
        {
            await MeasureAsync(SizeClear);
            if (_disposed)
            {
                return;
            }
        }

        switch (_step)
        {
            case Step.MeasureToShow:
            {
                // collapsing (height 0) is already painted: it moves to the content height.
                _step = Step.Busy;
                var medida = await MeasureAsync(SizeContent);
                if (_disposed)
                {
                    return;
                }
                AwaitTransitionEnd(medida);
                StateHasChanged();
                break;
            }
            case Step.MeasureToHide when _target:
                // Open was requested again before closing started: there is nothing to do.
                _step = Step.None;
                break;
            case Step.MeasureToHide:
            {
                // The current height is set (before adding collapsing) so that the transition has a starting point.
                _step = Step.Busy;
                var medida = await MeasureAsync(SizeCurrent);
                if (_disposed)
                {
                    return;
                }
                _phase = Phase.Hiding;
                if (medida is null)
                {
                    Finish();
                }
                else
                {
                    _step = Step.Reflow;
                }
                StateHasChanged();
                break;
            }
            case Step.Reflow:
            {
                // collapsing with the current height is already painted: read the layout and remove the height (→ 0).
                _step = Step.Busy;
                var medida = await MeasureAsync(SizeClear);
                if (_disposed)
                {
                    return;
                }
                AwaitTransitionEnd(medida);
                StateHasChanged();
                break;
            }
        }

        if (_pendingNotification is not { } abierto)
        {
            return;
        }

        _pendingNotification = null;
        await (abierto ? OnShown : OnHidden).InvokeAsync();
    }

    private async Task SetExpandedAsync(bool expanded)
    {
        if (expanded == _target)
        {
            return;
        }

        Request(expanded);
        StateHasChanged();
        await ExpandedChanged.InvokeAsync(expanded);
    }

    private void Request(bool expanded)
    {
        _target = expanded;
        if (!IsTransitioning)
        {
            Begin();
        }
    }

    // Starts moving towards _target (or jumps to it if it cannot be animated).
    private void Begin()
    {
        if (_target == (_phase == Phase.Shown))
        {
            return;
        }

        // Without interactivity there is no JS (Static SSR or prerender): it jumps to the final state.
        if (!Animated || !RendererInfo.IsInteractive)
        {
            _phase = _target ? Phase.Showing : Phase.Hiding;
            Finish();
            return;
        }

        if (_target)
        {
            _phase = Phase.Showing;
            _step = Step.MeasureToShow;
        }
        else
        {
            _step = Step.MeasureToHide;
        }
    }

    private void AwaitTransitionEnd(Measurement? medida)
    {
        if (medida is not { Duration: > 0 } m)
        {
            Finish();
            return;
        }

        _step = Step.AwaitTransitionEnd;
        _ = FallbackAsync(_version, m.Duration);
    }

    private async Task FallbackAsync(int version, double duration)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(duration + FallbackMarginMs));
        if (_disposed)
        {
            return;
        }

        await InvokeAsync(() =>
        {
            if (!_disposed && version == _version && _step == Step.AwaitTransitionEnd)
            {
                Finish();
                StateHasChanged();
            }
        });
    }

    private void OnTransitionEnd()
    {
        if (_step == Step.AwaitTransitionEnd)
        {
            Finish();
        }
    }

    private void Finish()
    {
        _phase = _phase is Phase.Showing or Phase.Shown ? Phase.Shown : Phase.Hidden;
        _step = Step.None;
        _version++;
        _pendingNotification = _phase == Phase.Shown;
        // If the opposite state was requested during the animation, it moves towards it.
        Begin();
    }

    private async Task<Measurement?> MeasureAsync(string size)
    {
        try
        {
            // Before calling: if the call fails, it is not retried on every render.
            _sizeApplied = size != SizeClear;
            _module ??= await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            var valores = await _module.InvokeAsync<double[]>(MeasureFunction, _element, Horizontal, size);
            return valores is [var scroll, var actual, var duracion] ? new Measurement(scroll, actual, duracion) : null;
        }
        catch (JSDisconnectedException)
        {
            return null;
        }
        catch (JSException)
        {
            // Without measurements there is no animation: the state changes directly.
            return null;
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
        try
        {
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already closed: the browser has released the module.
        }

        GC.SuppressFinalize(this);
    }

    private readonly record struct Measurement(double Scroll, double Current, double Duration);
}
