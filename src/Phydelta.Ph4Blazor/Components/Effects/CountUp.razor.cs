using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Number that counts from <see cref="Start"/> to <see cref="End"/> (replaces countUp.js and
/// <c>data-countup</c>). No JavaScript is needed to animate: the timer and the rendering are done by .NET; the
/// browser is only queried for <c>prefers-reduced-motion</c>.
/// </summary>
/// <example>
/// <code>
/// &lt;CountUp End="125" Suffix="+" Duration="TimeSpan.FromSeconds(10)" /&gt;
/// &lt;CountUp End="@sales" Decimals="2" Prefix="$" /&gt;  @* when End changes, it counts from the current value *@
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: in <b>Static SSR</b> and in <b>prerendering</b> it directly paints the final value
/// (<see cref="End"/>), without JavaScript: the HTML already has the correct number. With interactivity, on the first
/// render it still shows the final value (the same markup as the prerender, without flicker) and, if the user does not
/// ask for reduced motion, it starts counting from <see cref="Start"/>. With <c>prefers-reduced-motion: reduce</c>,
/// <see cref="Animated"/> set to <see langword="false"/>, or a <see cref="Duration"/> of zero, it does not count: it
/// shows the final value.</para>
/// <para>Formatted with the component's culture (<see cref="Ph4ComponentBase.Culture"/>: that of a
/// <see cref="Ph4Culture"/> or the current one): thousands and decimal separators with <c>N</c>/<c>F</c> and
/// <see cref="Decimals"/>, or the numeric format of <see cref="Format"/>.</para>
/// <para>Accessibility: while it counts, the changing number is hidden from screen readers (<c>aria-hidden</c>) and
/// the final value is announced in hidden text; when finished, only the value remains.</para>
/// <para>The timer uses the registered <see cref="TimeProvider"/> (about 30 frames per second) and is released when it
/// ends and in <see cref="DisposeAsync"/>.</para>
/// </remarks>
public partial class CountUp : IAsyncDisposable
{
    /// <summary>Time between animation frames (about 30 per second).</summary>
    internal static readonly TimeSpan FrameInterval = TimeSpan.FromMilliseconds(33);

    private ITimer? _timer;
    private double _current;
    private double _from;
    private double _to;
    private DateTimeOffset _startedAt;
    private double _lastEnd;
    private bool _initialized;
    private bool _ready;
    private bool _reducedMotion;
    private volatile bool _disposed;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Final value.</summary>
    [Parameter, EditorRequired] public double End { get; set; }

    /// <summary>Value it counts from the first time; default 0.</summary>
    [Parameter] public double Start { get; set; }

    /// <summary>Counting duration; default 2 seconds (the same as countUp.js).</summary>
    [Parameter] public TimeSpan Duration { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>Decimal places (0–15); default 0. Ignored if <see cref="Format"/> is set.</summary>
    [Parameter] public int Decimals { get; set; }

    /// <summary>Thousands separator of the culture (format <c>N</c>); default yes. Ignored if <see cref="Format"/> is set.</summary>
    [Parameter] public bool UseGrouping { get; set; } = true;

    /// <summary>.NET numeric format (<c>"C0"</c>, <c>"P1"</c>, <c>"#,##0.0"</c>…); replaces <see cref="Decimals"/> and <see cref="UseGrouping"/>.</summary>
    [Parameter] public string? Format { get; set; }

    /// <summary>Text before the number (<c>$</c>).</summary>
    [Parameter] public string? Prefix { get; set; }

    /// <summary>Text after the number (<c>+</c>, <c>k</c>).</summary>
    [Parameter] public string? Suffix { get; set; }

    /// <summary>Whether it counts (default) or shows the final value directly.</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Deceleration at the end (<c>easeOutExpo</c>, the same as countUp.js); without it, it counts at a constant speed.</summary>
    [Parameter] public bool Easing { get; set; } = true;

    /// <summary>Raised when each count finishes (requires interactivity).</summary>
    [Parameter] public EventCallback OnComplete { get; set; }

    /// <summary>Whether it is counting.</summary>
    public bool IsAnimating => _timer is not null;

    private bool CanAnimate => Animated && !_reducedMotion && Duration > TimeSpan.Zero && !_disposed;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Decimals is < 0 or > 15)
        {
            throw new InvalidOperationException($"{nameof(CountUp)}.{nameof(Decimals)} must be between 0 and 15.");
        }

        if (Duration < TimeSpan.Zero)
        {
            throw new InvalidOperationException($"{nameof(CountUp)}.{nameof(Duration)} cannot be negative.");
        }

        if (!_initialized)
        {
            _initialized = true;
            _lastEnd = End;
            _current = End;
            return;
        }

        if (End.Equals(_lastEnd))
        {
            return;
        }

        _lastEnd = End;
        if (_ready && CanAnimate)
        {
            Begin(_current, End);
        }
        else
        {
            StopTimer();
            _current = End;
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || !RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        if (!CanAnimate)
        {
            _ready = true;
            return;
        }

        await using (var motion = new MotionJsModule(JS))
        {
            _reducedMotion = await motion.PrefersReducedMotionAsync();
        }

        _ready = true;
        if (CanAnimate && !Start.Equals(End))
        {
            Begin(Start, End);
            StateHasChanged();
        }
    }

    /// <summary>Counts again from <see cref="Start"/> (requires interactivity; without animation, it does nothing).</summary>
    public void Restart()
    {
        if (_ready && CanAnimate)
        {
            Begin(Start, End);
            StateHasChanged();
        }
    }

    private void Begin(double from, double to)
    {
        StopTimer();
        _from = from;
        _to = to;
        _current = from;
        _startedAt = TimeProvider.GetUtcNow();
        _timer = TimeProvider.CreateTimer(_ => _ = InvokeAsync(TickAsync), null, FrameInterval, Timeout.InfiniteTimeSpan);
    }

    private async Task TickAsync()
    {
        if (_disposed || _timer is null)
        {
            return;
        }

        var progress = Math.Clamp((TimeProvider.GetUtcNow() - _startedAt) / Duration, 0, 1);
        if (progress >= 1)
        {
            _current = _to;
            StopTimer();
            StateHasChanged();
            await OnComplete.InvokeAsync();
            return;
        }

        var eased = Easing ? (1 - Math.Pow(2, -10 * progress)) * 1024 / 1023 : progress;
        _current = _from + ((_to - _from) * eased);
        _timer.Change(FrameInterval, Timeout.InfiniteTimeSpan);
        StateHasChanged();
    }

    private string FormatValue(double value) =>
        $"{Prefix}{value.ToString(Format ?? $"{(UseGrouping ? 'N' : 'F')}{Decimals}", Culture)}{Suffix}";

    private void StopTimer()
    {
        _timer?.Dispose();
        _timer = null;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        _disposed = true;
        StopTimer();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
