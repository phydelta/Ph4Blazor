using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Text that is typed and erased letter by letter, rotating through several strings (replaces typed.js and
/// <c>.typed-text</c> with <c>data-typed-text</c>). No JavaScript is needed to animate: the timer and the rendering
/// are done by .NET; the browser is only queried for <c>prefers-reduced-motion</c>.
/// </summary>
/// <example>
/// <code>
/// A smarter way to tell about
/// &lt;TypedText Class="fw-bold" Strings='["new features.", "product updates.", "a new idea.", "an announcment."]' /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: in <b>Static SSR</b> and in <b>prerendering</b> it shows the <b>first complete string</b> (with
/// the cursor, which blinks by CSS), without JavaScript. With interactivity the first render is the same and, if the
/// user does not ask for reduced motion, the animation continues from there: it waits <see cref="BackDelay"/>, erases
/// the string, types the next one, and so on (without <see cref="Loop"/>, it stops when the last one is typed). With
/// <c>prefers-reduced-motion: reduce</c> or <see cref="Animated"/> set to <see langword="false"/> it stays on the first
/// string.</para>
/// <para>Accessibility: while animating, the changing text and the cursor are hidden from screen readers
/// (<c>aria-hidden</c>), and the first string is read in hidden text.</para>
/// <para>The strings are walked by text elements (<see cref="StringInfo"/>): emojis and letters with combining
/// diacritics are not split. The timer uses the registered <see cref="TimeProvider"/> and is released when it ends and
/// in <see cref="DisposeAsync"/>.</para>
/// </remarks>
public partial class TypedText : IAsyncDisposable
{
    private ITimer? _timer;
    private IReadOnlyList<string>? _strings;
    private int _index;
    private int _length;
    private TypedTextPhase _phase;
    private bool _ready;
    private bool _reducedMotion;
    private volatile bool _disposed;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Strings typed in order (at least one).</summary>
    [Parameter, EditorRequired] public IReadOnlyList<string> Strings { get; set; } = [];

    /// <summary>Time to type each character; default 70 ms.</summary>
    [Parameter] public TimeSpan TypeSpeed { get; set; } = TimeSpan.FromMilliseconds(70);

    /// <summary>Time to erase each character; default 70 ms.</summary>
    [Parameter] public TimeSpan BackSpeed { get; set; } = TimeSpan.FromMilliseconds(70);

    /// <summary>Wait with the full string before erasing it; default 1 second.</summary>
    [Parameter] public TimeSpan BackDelay { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Returns to the first string after the last one (default); without it, it stays on the last one.</summary>
    [Parameter] public bool Loop { get; set; } = true;

    /// <summary>Shows the cursor after the text (default).</summary>
    [Parameter] public bool ShowCursor { get; set; } = true;

    /// <summary>Cursor character; default <c>|</c>.</summary>
    [Parameter] public string CursorChar { get; set; } = "|";

    /// <summary>Whether it animates (default) or shows only the first string.</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Raised when the last string is typed without <see cref="Loop"/> (requires interactivity).</summary>
    [Parameter] public EventCallback OnComplete { get; set; }

    /// <summary>Whether it is animating.</summary>
    public bool IsAnimating => _timer is not null;

    /// <summary>Index of the string being typed, erased or shown.</summary>
    public int ActiveIndex => _index;

    private string StaticText => Strings.Count > 0 ? Strings[0] : "";

    private string Current => _index < Strings.Count ? Strings[_index] : "";

    private string VisibleText
    {
        get
        {
            var actual = new StringInfo(Current);
            return _length >= actual.LengthInTextElements ? Current : actual.SubstringByTextElements(0, _length);
        }
    }

    private bool CanAnimate => Animated && !_reducedMotion && !_disposed && (Strings.Count > 1 || Loop);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Strings is null || Strings.Count == 0)
        {
            throw new InvalidOperationException($"{nameof(TypedText)} requires at least one string in {nameof(Strings)}.");
        }

        if (TypeSpeed <= TimeSpan.Zero || BackSpeed <= TimeSpan.Zero || BackDelay < TimeSpan.Zero)
        {
            throw new InvalidOperationException(
                $"{nameof(TypedText)}: {nameof(TypeSpeed)} and {nameof(BackSpeed)} must be positive and {nameof(BackDelay)} not negative.");
        }

        if (ReferenceEquals(_strings, Strings))
        {
            return;
        }

        // New strings: it goes back to the first one in full and, if it was already animating, continues from there.
        _strings = Strings;
        var animando = IsAnimating;
        StopTimer();
        _index = 0;
        _length = new StringInfo(Strings[0]).LengthInTextElements;
        if (animando || (_ready && CanAnimate))
        {
            Schedule(TypedTextPhase.Waiting, BackDelay);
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
        if (CanAnimate && !IsAnimating)
        {
            Schedule(TypedTextPhase.Waiting, BackDelay);
            StateHasChanged();
        }
    }

    private void Schedule(TypedTextPhase phase, TimeSpan delay)
    {
        _phase = phase;
        if (_timer is null)
        {
            _timer = TimeProvider.CreateTimer(_ => _ = InvokeAsync(TickAsync), null, delay, Timeout.InfiniteTimeSpan);
        }
        else
        {
            _timer.Change(delay, Timeout.InfiniteTimeSpan);
        }
    }

    private async Task TickAsync()
    {
        if (_disposed || _timer is null)
        {
            return;
        }

        switch (_phase)
        {
            case TypedTextPhase.Waiting:
                if (!Loop && _index == Strings.Count - 1)
                {
                    StopTimer();
                    StateHasChanged();
                    await OnComplete.InvokeAsync();
                    return;
                }

                Schedule(TypedTextPhase.Deleting, BackSpeed);
                break;

            case TypedTextPhase.Deleting:
                _length = Math.Max(0, _length - 1);
                if (_length == 0)
                {
                    _index = (_index + 1) % Strings.Count;
                    Schedule(TypedTextPhase.Typing, TypeSpeed);
                }
                else
                {
                    Schedule(TypedTextPhase.Deleting, BackSpeed);
                }
                break;

            default:
                _length++;
                if (_length >= new StringInfo(Current).LengthInTextElements)
                {
                    if (!Loop && _index == Strings.Count - 1)
                    {
                        StopTimer();
                        StateHasChanged();
                        await OnComplete.InvokeAsync();
                        return;
                    }

                    Schedule(TypedTextPhase.Waiting, BackDelay);
                }
                else
                {
                    Schedule(TypedTextPhase.Typing, TypeSpeed);
                }
                break;
        }

        StateHasChanged();
    }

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

    private enum TypedTextPhase
    {
        Waiting,
        Deleting,
        Typing,
    }
}
