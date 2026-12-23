using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap dropdown menu without <c>bootstrap.js</c>: container of a <see cref="DropdownToggle"/> and
/// a <see cref="DropdownMenu"/> with <see cref="DropdownItem"/>, <see cref="DropdownHeader"/>,
/// <see cref="DropdownDivider"/> and <see cref="DropdownText"/>. The menu is positioned with Floating UI (it replaces
/// Popper).
/// </summary>
/// <example>
/// <code>
/// &lt;Dropdown&gt;
///   &lt;DropdownToggle Variant="ButtonVariant.Neutral" Color="Color.Secondary"&gt;Actions&lt;/DropdownToggle&gt;
///   &lt;DropdownMenu Alignment="Alignment.End"&gt;
///     &lt;DropdownItem OnClick="Edit"&gt;Edit&lt;/DropdownItem&gt;
///     &lt;DropdownDivider /&gt;
///     &lt;DropdownItem Href="/papelera"&gt;Trash&lt;/DropdownItem&gt;
///   &lt;/DropdownMenu&gt;
/// &lt;/Dropdown&gt;
///
/// &lt;Dropdown Group="true" Placement="Placement.Top" @bind-Open="isOpen"&gt;…&lt;/Dropdown&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Requires interactivity</b> (Server, WebAssembly or Auto), like all popups (ADR-002,
/// <c>docs/render-modes.md</c>). In <b>Static SSR</b> the button and the hidden menu are rendered, and the menu cannot
/// open, so the <see cref="DropdownToggle"/> comes out <b>disabled</b> unless it has
/// <see cref="DropdownToggle.Href"/>: then it is a normal link to an alternative page (the recommended fallback).
/// With <see cref="Open"/> set to <see langword="true"/> the menu is shown open with Bootstrap's static positioning;
/// its links navigate and its buttons come out disabled. No JavaScript is run.</para>
/// <para>In <b>prerendering</b> the markup is the same as the interactive one (no flicker) and no JavaScript is called:
/// it is only used from <c>OnAfterRenderAsync</c> or from events with interactivity, and is not loaded until the menu
/// is opened (or until the first interactive render with <see cref="OpenOnHover"/>).</para>
/// <para>Behavior (that of Bootstrap 5.3's <c>dropdown.js</c>): the button opens and closes; Escape closes and
/// returns focus to the button; clicks inside or outside close according to <see cref="AutoClose"/> (a click on a
/// form control inside the menu does not close it, and leaving with Tab counts as "outside"); arrow down/up
/// on the button opens the menu and focuses the first/last item; inside the menu, arrows, Home and End. When choosing
/// an item, focus returns to the button.</para>
/// <para>Until the JavaScript positions it, the menu is painted with Bootstrap's static positioning
/// (<c>data-bs-popper="static"</c>), so it does not appear in the wrong place while the circuit's response arrives.</para>
/// <para>Accessibility: the button has <c>aria-haspopup="true"</c> and <c>aria-expanded</c>; the menu,
/// <c>role="menu"</c> and <c>aria-labelledby</c> with the button's id; the items, <c>role="menuitem"</c>. If the
/// menu contains a form or other content that is not a menu, pass <c>role</c> to the <see cref="DropdownMenu"/>.</para>
/// </remarks>
public partial class Dropdown : IAsyncDisposable
{
    /// <summary>Selector of the items that can be navigated with the keyboard.</summary>
    internal const string ItemSelector = "[role=\"menuitem\"]";

    private readonly string _defaultToggleId = $"p4b-dropdown-{Guid.NewGuid():N}"[..21] + "-toggle";

    private ElementReference _element;
    private string? _class;
    private string? _style;
    private bool _open;
    private bool _openParameter;
    private DropdownToggle? _toggle;
    private DropdownMenu? _menu;

    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _position;
    private OverlayJsHandle? _dismiss;
    private OverlayJsHandle? _navigation;
    private OverlayJsHandle? _hover;
    private FloatingOptions? _positionOptions;
    private bool _attached;
    private bool _hoverAttached;
    private OverlayInitialFocus _initialFocus;
    private bool _focusTogglePending;
    private bool _syncing;
    private bool _resync;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Button (<see cref="DropdownToggle"/>), menu (<see cref="DropdownMenu"/>) and, in a group, other buttons.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Side of the button where the menu opens: below (default, <c>dropdown</c>), above (<c>dropup</c>), at the
    /// start (<c>dropstart</c>) or at the end (<c>dropend</c>). If it does not fit, it opens on the opposite side.
    /// </summary>
    [Parameter] public Placement Placement { get; set; } = Placement.Bottom;

    /// <summary>
    /// The container is a button group (<c>btn-group</c>): for the split button (a <see cref="Button"/> and a
    /// <see cref="DropdownToggle"/> with <see cref="DropdownToggle.Split"/>) or to align it with other buttons.
    /// </summary>
    [Parameter] public bool Group { get; set; }

    /// <summary>Whether the menu is open. Supports <c>@bind-Open</c>.</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Raised when the menu opens or closes, including by the user.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>When the menu closes by itself on a click (default <see cref="DropdownAutoClose.Any"/>).</summary>
    [Parameter] public DropdownAutoClose AutoClose { get; set; }

    /// <summary>
    /// Opens the menu when the pointer hovers over it and closes it when it leaves, from
    /// <see cref="HoverBreakpoint"/> up. Clicking still works. Loads the JavaScript on the first
    /// interactive render.
    /// </summary>
    [Parameter] public bool OpenOnHover { get; set; }

    /// <summary>Window width from which <see cref="OpenOnHover"/> works (default <see cref="Breakpoint.Large"/>).</summary>
    [Parameter] public Breakpoint HoverBreakpoint { get; set; } = Breakpoint.Large;

    /// <summary>Distance in px between the button and the menu (default 2, as in Bootstrap).</summary>
    [Parameter] public double Offset { get; set; } = 2;

    /// <summary>Whether the menu is open right now (whether the user opened it or <see cref="Open"/>).</summary>
    public bool IsOpen => _open;

    internal string ToggleId => _toggle?.Id ?? _defaultToggleId;

    internal bool HasToggle => _toggle is not null;

    /// <summary>Opens the menu.</summary>
    public Task OpenAsync() => SetOpenAsync(true);

    /// <summary>Closes the menu.</summary>
    public Task CloseAsync() => SetOpenAsync(false);

    /// <summary>Opens the menu if it is closed, and closes it if it is open.</summary>
    public Task ToggleAsync() => SetOpenAsync(!_open);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Open != _openParameter)
        {
            _openParameter = Open;
            _open = Open;
        }

        _class = CombineClass(StyleProvider.Dropdown(Placement, Group));
        _style = CombineStyle((string?)null);
    }

    /// <inheritdoc />
    // Without interactivity (Static SSR, prerender) there is no JavaScript. The server does not call OnAfterRenderAsync in those
    // cases, but other hosts (bUnit) do.
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        RendererInfo.IsInteractive ? SyncJsAsync() : Task.CompletedTask;

    internal void Register(DropdownToggle toggle)
    {
        if (_toggle is not null && !ReferenceEquals(_toggle, toggle))
        {
            throw new InvalidOperationException($"A {nameof(Dropdown)} only accepts one {nameof(DropdownToggle)}.");
        }
        _toggle = toggle;
    }

    internal void Register(DropdownMenu menu)
    {
        if (_menu is not null && !ReferenceEquals(_menu, menu))
        {
            throw new InvalidOperationException($"A {nameof(Dropdown)} only accepts one {nameof(DropdownMenu)}.");
        }
        _menu = menu;
    }

    internal void Unregister(DropdownToggle toggle)
    {
        if (ReferenceEquals(_toggle, toggle))
        {
            _toggle = null;
        }
    }

    internal void Unregister(DropdownMenu menu)
    {
        if (ReferenceEquals(_menu, menu))
        {
            _menu = null;
        }
    }

    /// <summary>Keyboard on the button with the menu closed: arrow down/up opens it and focuses the first/last item.</summary>
    internal Task OpenWithKeyboardAsync(bool last) =>
        _open ? Task.CompletedTask : SetOpenAsync(true, last ? OverlayInitialFocus.Last : OverlayInitialFocus.First);

    /// <summary>An item of the menu was chosen: closes if <see cref="AutoClose"/> allows it.</summary>
    internal Task OnItemSelectedAsync() =>
        AutoClose is DropdownAutoClose.Any or DropdownAutoClose.Inside
            ? SetOpenAsync(false, returnFocus: true)
            : Task.CompletedTask;

    /// <summary>Closes the menu and returns the focus to the button (a choice inside a panel that is not a menu, #42).</summary>
    internal Task CloseAndFocusToggleAsync() => SetOpenAsync(false, returnFocus: true);

    private async Task SetOpenAsync(bool open, OverlayInitialFocus initialFocus = OverlayInitialFocus.None, bool returnFocus = false)
    {
        if (_open == open || _disposed)
        {
            return;
        }

        _open = open;
        _initialFocus = open ? initialFocus : OverlayInitialFocus.None;
        _focusTogglePending = !open && returnFocus;
        StateHasChanged();
        await OpenChanged.InvokeAsync(open);
    }

    private Task OnDismissedAsync(OverlayDismissReason reason) => InvokeAsync(() => reason switch
    {
        OverlayDismissReason.Escape => SetOpenAsync(false, returnFocus: true),
        OverlayDismissReason.ClickInside when AutoClose is DropdownAutoClose.Any or DropdownAutoClose.Inside =>
            SetOpenAsync(false, returnFocus: true),
        OverlayDismissReason.ClickOutside or OverlayDismissReason.FocusOutside
            when AutoClose is DropdownAutoClose.Any or DropdownAutoClose.Outside => SetOpenAsync(false),
        _ => Task.CompletedTask,
    });

    private Task OnHoveredAsync(bool entered) => InvokeAsync(() => SetOpenAsync(entered));

    // Brings the JavaScript in line with the state: open-menu behaviors (position, closing, keyboard) and
    // opening on pointer hover. Renders that arrive while waiting for the browser accumulate in
    // _resync and are handled in the same pass.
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

                if (_open && !_attached)
                {
                    await AttachAsync();
                }
                else if (!_open && _attached)
                {
                    await DetachAsync();
                }
                else if (_open && _position is not null && PositionOptions() is var opciones && opciones != _positionOptions)
                {
                    _positionOptions = opciones;
                    await _position.UpdateAsync(opciones);
                }

                if (OpenOnHover != _hoverAttached)
                {
                    await SyncHoverAsync();
                }

                if (_focusTogglePending && !_open)
                {
                    _focusTogglePending = false;
                    await FocusToggleAsync();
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
        if (_toggle is null || _menu is null)
        {
            return;
        }

        var module = GetModule();
        var reference = _toggle.Element;
        var floating = _menu.Element;
        _positionOptions = PositionOptions();
        _position = await KeepAsync(module.PositionAsync(reference, floating, _positionOptions));
        _dismiss = await KeepAsync(module.DismissAsync(reference, floating, GetCallbacks()));
        _navigation = await KeepAsync(module.NavigateAsync(reference, floating, ItemSelector, _initialFocus));
        _initialFocus = OverlayInitialFocus.None;
    }

    private async Task DetachAsync()
    {
        _attached = false;
        await DisposeHandleAsync(ref _navigation);
        await DisposeHandleAsync(ref _dismiss);
        await DisposeHandleAsync(ref _position);
        _positionOptions = null;
    }

    private async Task SyncHoverAsync()
    {
        if (OpenOnHover)
        {
            _hoverAttached = true;
            _hover = await KeepAsync(GetModule().HoverAsync(_element, GetCallbacks(), StyleProvider.BreakpointMinWidth(HoverBreakpoint)));
        }
        else
        {
            _hoverAttached = false;
            await DisposeHandleAsync(ref _hover);
        }
    }

    private async Task FocusToggleAsync()
    {
        if (_toggle is null)
        {
            return;
        }

        try
        {
            await _toggle.Element.FocusAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (InvalidOperationException)
        {
            // The button is no longer in the DOM.
        }
    }

    private FloatingOptions PositionOptions()
    {
        var vertical = Placement is Placement.Top or Placement.Bottom;
        return new FloatingOptions
        {
            Side = Placement,
            // As Bootstrap: dropstart/dropend are always aligned with the top edge of the button.
            Alignment = vertical && _menu?.Alignment == Alignment.End ? FloatingAlignment.End : FloatingAlignment.Start,
            AlignmentProperty = vertical ? StyleProvider.DropdownPositionProperty() : null,
            Offset = Offset,
        };
    }

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    private DotNetObjectReference<OverlayCallbacks> GetCallbacks() =>
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks
        {
            Dismissed = OnDismissedAsync,
            Hovered = OnHoveredAsync,
        });

    // If the component was released while waiting for the browser, DisposeAsync has not seen the new handle: it is
    // released here so as not to leave listeners dangling.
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

        await DisposeHandleAsync(ref _navigation);
        await DisposeHandleAsync(ref _dismiss);
        await DisposeHandleAsync(ref _position);
        await DisposeHandleAsync(ref _hover);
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
