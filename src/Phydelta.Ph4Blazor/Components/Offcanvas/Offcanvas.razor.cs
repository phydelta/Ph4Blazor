using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Side panel (<c>offcanvas</c>) of Bootstrap without <c>bootstrap.js</c>, which slides out of an edge of the window
/// (<see cref="Placement"/>), with optional backdrop and scroll lock, and the parts <see cref="OffcanvasHeader"/>,
/// <see cref="OffcanvasTitle"/> and <see cref="OffcanvasBody"/>. With <see cref="Variant"/> set to
/// <see cref="OffcanvasVariant.Contained"/> it is a panel inside its container.
/// </summary>
/// <example>
/// <code>
/// &lt;Button OnClick="() =&gt; open = true"&gt;Filters&lt;/Button&gt;
/// &lt;Offcanvas @bind-Visible="open" Placement="Placement.End"&gt;
///   &lt;OffcanvasHeader&gt;&lt;OffcanvasTitle&gt;Filters&lt;/OffcanvasTitle&gt;&lt;/OffcanvasHeader&gt;
///   &lt;OffcanvasBody&gt;…&lt;/OffcanvasBody&gt;
/// &lt;/Offcanvas&gt;
///
/// &lt;Offcanvas Responsive="Breakpoint.Large" @bind-Visible="menu"&gt;…&lt;/Offcanvas&gt;  @* offcanvas-lg *@
/// </code>
/// </example>
/// <remarks>
/// <para>Behavior (that of Bootstrap 5.3's <c>offcanvas.js</c>): <c>showing</c>/<c>show</c>/<c>hiding</c> transition
/// that waits for the end of the CSS transition; backdrop (<see cref="Backdrop"/>: a click closes it, except
/// <see cref="OverlayBackdrop.Static"/>); Escape (<see cref="Keyboard"/>); page scroll lock unless with
/// <see cref="BodyScroll"/>; <em>focus trap</em> (except with <see cref="BodyScroll"/> and no backdrop, as in Bootstrap) with the
/// initial focus on the element with <c>autofocus</c> or on the panel, and returned on close. With <see cref="Responsive"/>
/// (<c>offcanvas-lg</c>) it is a panel only below that breakpoint, and it closes when reaching it.</para>
/// <para>The panel is always rendered (hidden with CSS when closed), so its content exists even if it isn't
/// visible, and a responsive one shows as normal content from its breakpoint. Accessibility: <c>tabindex="-1"</c>,
/// <c>aria-labelledby</c> with the id of the <see cref="OffcanvasTitle"/> and, when open, <c>role="dialog"</c> and
/// <c>aria-modal="true"</c>.</para>
/// <para>Variant <see cref="OffcanvasVariant.Contained"/>: an absolute panel inside a container with
/// <see cref="IStyleProvider.ContainedOffcanvasContainer"/> (or fixed with <see cref="Fixed"/>) that slides with
/// <c>show</c>; its backdrop (<see cref="IStyleProvider.ContainedOffcanvasBackdrop"/>) is always rendered and only
/// visible with the panel open, and with <see cref="Responsive"/> it is hidden from that point (<c>d-lg-none</c>).
/// Escape, focus and scroll behave as in the Bootstrap variant.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): opening and closing it requires interactivity. In
/// <b>Static SSR</b> it is rendered closed (or open, static, with <see cref="Visible"/> set to <see langword="true"/>),
/// without JavaScript; the close (X) button of <see cref="OffcanvasHeader"/> is not rendered (or is a link with
/// <see cref="OffcanvasHeader.CloseHref"/>), and the buttons that would open it, if they use <c>OnClick</c>, are rendered
/// disabled. A responsive one shows as normal content on large screens. In <b>prerendering</b> the markup
/// is the same as interactive.</para>
/// </remarks>
public partial class Offcanvas : IAsyncDisposable
{
    private readonly string _defaultTitleId = $"p4b-offcanvas-{Guid.NewGuid():N}"[..22] + "-title";
    private readonly OverlayTransition _transition;

    private ElementReference _element;
    private ElementReference _backdrop;
    private OffcanvasTitle? _title;
    private bool _initialized;
    private bool _visibleParameter;
    private volatile bool _disposed;

    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _layer;
    private OverlayJsHandle? _scrollLock;
    private OverlayJsHandle? _focusTrap;

    /// <summary>Creates the panel.</summary>
    public Offcanvas()
    {
        _transition = new OverlayTransition(GetModule, StateHasChanged)
        {
            TransitionElement = () => _element,
            ReflowElement = () => RendersBackdrop ? _backdrop : _element,
            Attaching = AttachAsync,
            Shown = OnTransitionShownAsync,
            Leaving = () => DisposeHandleAsync(ref _focusTrap).AsTask(),
            Hidden = OnTransitionHiddenAsync,
        };
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Panel content: <see cref="OffcanvasHeader"/> and <see cref="OffcanvasBody"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Whether the panel is open. Supports <c>@bind-Visible</c>.</summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>Fires when the user opens or closes the panel (close button, Escape, backdrop, breakpoint), or when it is done from code.</summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    /// <summary>Fires when the entry animation ends.</summary>
    [Parameter] public EventCallback OnShown { get; set; }

    /// <summary>Fires when the exit animation ends.</summary>
    [Parameter] public EventCallback OnHidden { get; set; }

    /// <summary>Edge it slides out from (default <see cref="Placement.Start"/>; respects RTL).</summary>
    [Parameter] public Placement Placement { get; set; } = Placement.Start;

    /// <summary>
    /// Breakpoint from which it stops being a panel (<c>offcanvas-lg</c>): below it, a panel; from there on, normal
    /// content, and if it was open it closes. By default, <see langword="null"/>: a panel at all widths (the same as
    /// <see cref="Breakpoint.ExtraSmall"/>, the <c>offcanvas</c> class without infix).
    /// </summary>
    [Parameter] public Breakpoint? Responsive { get; set; }

    /// <summary>Backdrop: with close on click (default), static, or none.</summary>
    [Parameter] public OverlayBackdrop Backdrop { get; set; }

    /// <summary>Allows scrolling the page with the panel open (<c>data-bs-scroll</c>).</summary>
    [Parameter] public bool BodyScroll { get; set; }

    /// <summary>Escape closes the panel (default).</summary>
    [Parameter] public bool Keyboard { get; set; } = true;

    /// <summary>Bootstrap markup (default) or the panel inside its container.</summary>
    [Parameter] public OffcanvasVariant Variant { get; set; }

    /// <summary>Only with <see cref="OffcanvasVariant.Contained"/>: fixed to the window instead of absolute in its container.</summary>
    [Parameter] public bool Fixed { get; set; }

    /// <summary>Whether the panel is open or opening right now.</summary>
    public bool IsVisible => _transition.IsOpen;

    internal string TitleId => _title?.Id ?? _defaultTitleId;

    private bool IsContained => Variant == OffcanvasVariant.Contained;

    private string? LabelledBy => _title is not null ? TitleId : GetAdditionalAttribute("aria-labelledby") as string;

    // Bootstrap: the backdrop only exists while the panel is open or animating. Contained: always (the CSS shows it
    // when the panel has "show", e.g. ".p4b-offcanvas.show ~ .p4b-offcanvas-backdrop").
    private bool RendersBackdrop => Backdrop != OverlayBackdrop.None && (IsContained || _transition.IsRendered);

    private string? ElementClass
    {
        get
        {
            if (IsContained)
            {
                return CombineClass(new CssBuilder(StyleProvider.ContainedOffcanvas(Placement, Fixed))
                    .AddClass("show", _transition.HasShowClass));
            }

            var fase = _transition.Phase;
            return CombineClass(new CssBuilder(StyleProvider.Offcanvas(Placement, Responsive ?? Breakpoint.ExtraSmall))
                .AddClass("showing", fase == OverlayPhase.Entering)
                .AddClass("show", fase is OverlayPhase.Shown or OverlayPhase.Leaving)
                .AddClass("hiding", fase == OverlayPhase.Leaving));
        }
    }

    private string? BackdropClass => IsContained
        ? StyleProvider.ContainedOffcanvasBackdrop(Responsive ?? Breakpoint.ExtraSmall)
        : new CssBuilder(StyleProvider.OffcanvasBackdrop()).AddClass("fade").AddClass("show", _transition.HasShowClass).Build();

    /// <summary>Opens the panel.</summary>
    public Task ShowAsync() => SetVisibleAsync(true);

    /// <summary>Closes the panel.</summary>
    public Task HideAsync() => SetVisibleAsync(false);

    /// <summary>Opens the panel if it is closed and closes it if it is open.</summary>
    public Task ToggleAsync() => SetVisibleAsync(!_transition.IsOpen);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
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
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        RendererInfo.IsInteractive && !_disposed ? _transition.SyncAsync() : Task.CompletedTask;

    internal void Register(OffcanvasTitle title)
    {
        if (_title is null)
        {
            _title = title;
            StateHasChanged();
        }
    }

    internal void Unregister(OffcanvasTitle title)
    {
        if (ReferenceEquals(_title, title))
        {
            _title = null;
        }
    }

    private bool ApplyVisible(bool visible) => visible ? _transition.Show() : _transition.Hide();

    private async Task SetVisibleAsync(bool visible)
    {
        if (_disposed || !ApplyVisible(visible))
        {
            return;
        }

        StateHasChanged();
        await VisibleChanged.InvokeAsync(visible);
    }

    private Task OnDismissedAsync(OverlayDismissReason reason) => InvokeAsync(() => reason switch
    {
        OverlayDismissReason.Escape when Keyboard => SetVisibleAsync(false),
        OverlayDismissReason.ClickOutside when Backdrop == OverlayBackdrop.Dismissible => SetVisibleAsync(false),
        OverlayDismissReason.Breakpoint => SetVisibleAsync(false),
        _ => Task.CompletedTask,
    });

    private async Task AttachAsync()
    {
        var module = GetModule();
        if (!BodyScroll)
        {
            _scrollLock ??= await KeepAsync(module.LockScrollAsync());
        }

        var hideFrom = StyleProvider.BreakpointMinWidth(Responsive ?? Breakpoint.ExtraSmall);
        _layer ??= await KeepAsync(module.LayerAsync(
            _element, RendersBackdrop ? _backdrop : null, GetCallbacks(),
            backdropClick: RendersBackdrop, hideFrom: hideFrom));
    }

    private async Task OnTransitionShownAsync()
    {
        // As in Bootstrap: with no backdrop and scrolling on the page, the rest of the page remains usable.
        if (!BodyScroll || Backdrop != OverlayBackdrop.None)
        {
            _focusTrap ??= await KeepAsync(GetModule().TrapDialogFocusAsync(_element));
        }
        await OnShown.InvokeAsync();
    }

    private async Task OnTransitionHiddenAsync()
    {
        await ReleaseAsync();
        await OnHidden.InvokeAsync();
    }

    private async Task ReleaseAsync()
    {
        await DisposeHandleAsync(ref _focusTrap);
        await DisposeHandleAsync(ref _layer);
        await DisposeHandleAsync(ref _scrollLock);
    }

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    private DotNetObjectReference<OverlayCallbacks> GetCallbacks() =>
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { Dismissed = OnDismissedAsync });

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
        _transition.Dispose();

        await ReleaseAsync();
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
