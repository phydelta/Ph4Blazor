using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Common base of <see cref="Tooltip"/> and <see cref="Popover"/> (in Bootstrap, the popover extends the tooltip): a
/// wrapper (<c>&lt;span class="d-inline-block"&gt;</c>) around the element that opens it and, while it is
/// open, the floating element as a sibling of the wrapper, placed with Floating UI and with its arrow.
/// </summary>
/// <remarks>
/// <para><b>Requires interactivity</b> (Server, WebAssembly, or Auto), like all popups (ADR-002,
/// <c>docs/render-modes.md</c>). In <b>Static SSR</b> it never opens and leaves no dead triggers: the
/// wrapper does not listen to events and, if the content is text, it carries a native <c>title</c> with it (the browser shows it
/// when the pointer hovers). In <b>prerendering</b> the markup is the same as interactive (without
/// <c>title</c>), and JavaScript is not called.</para>
/// <para>The JavaScript (<c>js/overlay.js</c>) is not loaded until the first opening: it positions the floating element and the
/// arrow, reports Escape (and, in the popover, the click outside), and sets <c>aria-describedby</c> on the
/// focusable element inside the wrapper (or on the wrapper if it has <c>tabindex</c>).</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// wrapper; the floating element has a generated <c>id</c>, one per instance.</para>
/// </remarks>
public abstract class TooltipBase : Ph4ComponentBase, IAsyncDisposable
{
    private readonly string _floatingId;

    private string? _triggerClass;
    private string? _triggerStyle;
    private Dictionary<string, object>? _triggerAttributes;
    private bool _open;
    private bool _openParameter;
    private bool _positioned;

    // Active triggers, as _activeTrigger in Bootstrap: it closes when none is left.
    private bool _hovered;
    private bool _focused;
    private bool _clicked;
    private CancellationTokenSource? _timer;

    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _position;
    private OverlayJsHandle? _dismiss;
    private OverlayJsHandle? _annotation;
    private FloatingOptions? _positionOptions;
    private bool _attached;
    private bool _syncing;
    private bool _resync;
    private bool _disposed;

    /// <summary>Creates the base with the floating element's id prefix (<c>tooltip</c>, <c>popover</c>).</summary>
    private protected TooltipBase(string idPrefix)
    {
        _floatingId = $"p4b-{idPrefix}-{Guid.NewGuid():N}"[..(idPrefix.Length + 13)];
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Element that opens the tooltip or popover (a button, a link…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Side of the element where it opens; if it does not fit, it opens on the opposite side. <see cref="Placement.Start"/>/<see cref="Placement.End"/> respect RTL.</summary>
    [Parameter] public Placement Placement { get; set; }

    /// <summary>What opens and closes it; combined with <c>|</c>. <see cref="TooltipTrigger.Manual"/>: only <see cref="Open"/> or the methods.</summary>
    [Parameter] public TooltipTrigger Trigger { get; set; }

    /// <summary>Delay before opening (and before closing, unless <see cref="HideDelay"/> is given). Default zero.</summary>
    [Parameter] public TimeSpan Delay { get; set; }

    /// <summary>Delay before closing; <see langword="null"/> (default) uses <see cref="Delay"/>.</summary>
    [Parameter] public TimeSpan? HideDelay { get; set; }

    /// <summary>Distance in px between the element and the floating element (the space the arrow takes).</summary>
    [Parameter] public double Offset { get; set; }

    /// <summary>Whether it is open. Supports <c>@bind-Open</c>.</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Fires when it opens or closes, including by the user.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Does not open (and closes if it was open), like Bootstrap's <c>disable()</c>.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Whether it is open right now (whether the user or <see cref="Open"/> opened it).</summary>
    public bool IsOpen => _open;

    /// <summary>Opens the tooltip or popover.</summary>
    public Task OpenAsync() => SetOpenAsync(true);

    /// <summary>Closes the tooltip or popover.</summary>
    public Task CloseAsync() => SetOpenAsync(false);

    /// <summary>Opens it if it is closed and closes it if it is open.</summary>
    public Task ToggleAsync() => SetOpenAsync(!_open);

    /// <summary>Id of the floating element (generated, one per instance): target of <c>aria-describedby</c>.</summary>
    protected string FloatingId => _floatingId;

    /// <summary>Wrapper element (positioning reference).</summary>
    protected ElementReference TriggerElement { get; set; }

    /// <summary>Floating element.</summary>
    protected ElementReference FloatingElement { get; set; }

    /// <summary>Arrow of the floating element.</summary>
    protected ElementReference ArrowElement { get; set; }

    /// <summary>Classes of the wrapper.</summary>
    protected string? TriggerClass => _triggerClass;

    /// <summary>Style of the wrapper.</summary>
    protected string? TriggerStyle => _triggerStyle;

    /// <summary>Attributes of the wrapper: the consumer's, the trigger listeners, and the Static SSR <c>title</c>.</summary>
    protected IReadOnlyDictionary<string, object>? TriggerAttributes => _triggerAttributes;

    /// <summary>Whether the floating element is rendered: when open, with content, and with interactivity (or in its prerender).</summary>
    protected bool IsRendered => _open && HasContent && !Disabled && !IsStaticRendering;

    /// <summary>
    /// Classes of the floating element: the theme's, and the initial position outside the flow
    /// (<see cref="Styling.IStyleProvider.FloatingInitial"/>: until the JavaScript places it, which sets <c>position</c> and
    /// <c>inset</c> through CSSOM, it does not shift the content), <c>fade</c>, and <c>show</c> as soon as the
    /// JavaScript has placed it, so it does not appear in the corner while the browser's response arrives. No <c>style</c>
    /// attribute, so it works with a strict CSP (#75).
    /// </summary>
    protected CssBuilder FloatingStateClasses(string? themeClasses) =>
        new CssBuilder(themeClasses).AddClass(StyleProvider.FloatingInitial()).AddClass("fade").AddClass("show", _positioned);

    /// <summary>Whether there is something to show (text or content).</summary>
    protected abstract bool HasContent { get; }

    /// <summary>Text for the native <c>title</c> in Static SSR, or <see langword="null"/>.</summary>
    protected abstract string? StaticTitle { get; }

    /// <summary>Margin in px between the arrow and the corners of the floating element.</summary>
    private protected abstract double ArrowPadding { get; }

    /// <summary>Whether a click outside closes it (popover with <see cref="TooltipTrigger.Click"/>).</summary>
    private protected abstract bool CloseOnClickOutside { get; }

    /// <summary>
    /// Attributes of the element that opens it while open (<see langword="true"/>) or closed
    /// (<see langword="false"/>), or <see langword="null"/> to remove the annotations when closing.
    /// </summary>
    private protected abstract IReadOnlyDictionary<string, string?>? TriggerAnnotations(bool open);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Open != _openParameter)
        {
            _openParameter = Open;
            _open = Open;
            if (!_open)
            {
                ResetTriggers();
            }
        }

        _triggerClass = CombineClass(StyleProvider.TooltipTrigger());
        _triggerStyle = CombineStyle((string?)null);
        _triggerAttributes = BuildTriggerAttributes();
    }

    /// <inheritdoc />
    // Without interactivity (Static SSR, prerender) there is no JavaScript. The server does not call OnAfterRenderAsync in those
    // cases, but other hosts (bUnit) do.
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        RendererInfo.IsInteractive ? SyncJsAsync() : Task.CompletedTask;

    private Dictionary<string, object>? BuildTriggerAttributes()
    {
        var atributos = AdditionalAttributes is null
            ? new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, object>(AdditionalAttributes, StringComparer.OrdinalIgnoreCase);

        if (IsStaticRendering)
        {
            // Static SSR: it will never open; the browser shows the text with its native tooltip.
            if (StaticTitle is { Length: > 0 } titulo && !atributos.ContainsKey("title"))
            {
                atributos["title"] = titulo;
            }
            return atributos.Count == 0 ? null : atributos;
        }

        // Only the listeners of the chosen triggers: a click popover does not send every mouseenter to the server.
        if (Trigger.HasFlag(TooltipTrigger.Hover))
        {
            atributos["onmouseenter"] = EventCallback.Factory.Create<MouseEventArgs>(this, OnMouseEnterAsync);
            atributos["onmouseleave"] = EventCallback.Factory.Create<MouseEventArgs>(this, OnMouseLeaveAsync);
        }
        if (Trigger.HasFlag(TooltipTrigger.Focus))
        {
            atributos["onfocusin"] = EventCallback.Factory.Create<FocusEventArgs>(this, OnFocusInAsync);
            atributos["onfocusout"] = EventCallback.Factory.Create<FocusEventArgs>(this, OnFocusOutAsync);
        }
        if (Trigger.HasFlag(TooltipTrigger.Click))
        {
            atributos["onclick"] = EventCallback.Factory.Create<MouseEventArgs>(this, OnClickAsync);
        }
        return atributos.Count == 0 ? null : atributos;
    }

    private Task OnMouseEnterAsync()
    {
        _hovered = true;
        return EnterAsync();
    }

    private Task OnMouseLeaveAsync()
    {
        _hovered = false;
        return LeaveAsync();
    }

    private Task OnFocusInAsync()
    {
        _focused = true;
        return EnterAsync();
    }

    private Task OnFocusOutAsync()
    {
        _focused = false;
        return LeaveAsync();
    }

    // As Bootstrap's toggle(): the click toggles its trigger and opens or closes depending on the state.
    private Task OnClickAsync()
    {
        _clicked = !_clicked;
        return _open ? LeaveAsync() : EnterAsync();
    }

    private bool HasActiveTrigger => _hovered || _focused || _clicked;

    private void ResetTriggers()
    {
        _hovered = _focused = _clicked = false;
        CancelTimer();
    }

    private Task EnterAsync()
    {
        CancelTimer();
        return _open ? Task.CompletedTask : AfterDelayAsync(Delay, () => SetOpenAsync(true));
    }

    private Task LeaveAsync()
    {
        CancelTimer();
        return HasActiveTrigger || !_open ? Task.CompletedTask : AfterDelayAsync(HideDelay ?? Delay, () => SetOpenAsync(false));
    }

    private async Task AfterDelayAsync(TimeSpan delay, Func<Task> action)
    {
        if (delay <= TimeSpan.Zero)
        {
            await action();
            return;
        }

        var timer = _timer = new CancellationTokenSource();
        try
        {
            await Task.Delay(delay, timer.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (ReferenceEquals(_timer, timer))
        {
            _timer = null;
            timer.Dispose();
        }
        if (!timer.IsCancellationRequested && !_disposed)
        {
            await InvokeAsync(action);
        }
    }

    private void CancelTimer()
    {
        var timer = _timer;
        _timer = null;
        if (timer is not null)
        {
            timer.Cancel();
            timer.Dispose();
        }
    }

    private async Task SetOpenAsync(bool open)
    {
        if (open && (Disabled || !HasContent))
        {
            return;
        }
        if (!open)
        {
            ResetTriggers();
        }
        if (_open == open || _disposed)
        {
            return;
        }

        _open = open;
        StateHasChanged();
        await OpenChanged.InvokeAsync(open);
    }

    private Task OnDismissedAsync(OverlayDismissReason reason) => InvokeAsync(() => reason switch
    {
        OverlayDismissReason.Escape => SetOpenAsync(false),
        OverlayDismissReason.ClickOutside when CloseOnClickOutside => SetOpenAsync(false),
        _ => Task.CompletedTask,
    });

    // Brings the JavaScript in line with the state (as Dropdown does): renders that arrive while waiting for the
    // browser accumulate in _resync and are handled in the same pass.
    private async Task SyncJsAsync()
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

                if (IsRendered && !_attached)
                {
                    await AttachAsync();
                }
                else if (!IsRendered && _attached)
                {
                    await DetachAsync();
                }
                else if (_attached && _position is not null && PositionOptions() is var opciones && opciones != _positionOptions)
                {
                    _positionOptions = opciones;
                    await _position.UpdateAsync(opciones);
                }
            }
            while (_resync);
        }
        finally
        {
            _syncing = false;
        }
    }

    private async Task AttachAsync()
    {
        _attached = true;
        var module = GetModule();
        _positionOptions = PositionOptions();
        _position = await KeepAsync(module.PositionAsync(TriggerElement, FloatingElement, _positionOptions, ArrowElement));
        _dismiss = await KeepAsync(module.DismissAsync(TriggerElement, FloatingElement, GetCallbacks(),
            escape: true, click: CloseOnClickOutside, focusOut: false));

        var anotaciones = TriggerAnnotations(open: true);
        if (anotaciones is not null)
        {
            if (_annotation is null)
            {
                _annotation = await KeepAsync(module.AnnotateAsync(TriggerElement, anotaciones));
            }
            else
            {
                await _annotation.SetAttributesAsync(anotaciones);
            }
        }

        // Already in place (WaitForFirstPosition): it is shown with the fade transition.
        if (_position is not null && !_disposed && IsRendered)
        {
            _positioned = true;
            StateHasChanged();
        }
    }

    private async Task DetachAsync()
    {
        _attached = false;
        _positioned = false;
        await DisposeHandleAsync(ref _dismiss);
        await DisposeHandleAsync(ref _position);
        _positionOptions = null;

        if (_annotation is not null)
        {
            if (TriggerAnnotations(open: false) is { } cerrado)
            {
                await _annotation.SetAttributesAsync(cerrado);
            }
            else
            {
                await DisposeHandleAsync(ref _annotation);
            }
        }
    }

    private FloatingOptions PositionOptions() => new()
    {
        Side = Placement,
        Alignment = null,
        Offset = Offset,
        // Fixed: escapes containers with overflow (tables, cards), like Bootstrap's container: 'body'.
        Fixed = true,
        ArrowPadding = ArrowPadding,
        PlacementAttribute = StyleProvider.TooltipPlacementAttribute(),
        WaitForFirstPosition = true,
    };

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    private DotNetObjectReference<OverlayCallbacks> GetCallbacks() =>
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { Dismissed = OnDismissedAsync });

    // If the component was disposed while waiting for the browser, DisposeAsync did not see the new handle: it is
    // released here so as not to leave listeners hanging.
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

        CancelTimer();
        await DisposeHandleAsync(ref _dismiss);
        await DisposeHandleAsync(ref _position);
        await DisposeHandleAsync(ref _annotation);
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
