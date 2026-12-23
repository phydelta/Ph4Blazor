using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap modal window without <c>bootstrap.js</c>: <c>.modal</c> with its dialog, the darkened backdrop and
/// the parts <see cref="ModalHeader"/>, <see cref="ModalTitle"/>, <see cref="ModalBody"/> and <see cref="ModalFooter"/>.
/// To open a component as a modal from code and wait for its result, use <see cref="ModalService"/> with a
/// <see cref="ModalHost"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;Button OnClick="() =&gt; visible = true"&gt;Open&lt;/Button&gt;
/// &lt;Modal @bind-Visible="visible" Centered="true" Size="ModalSize.Large"&gt;
///   &lt;ModalHeader&gt;&lt;ModalTitle&gt;Title&lt;/ModalTitle&gt;&lt;/ModalHeader&gt;
///   &lt;ModalBody&gt;Content&lt;/ModalBody&gt;
///   &lt;ModalFooter&gt;&lt;Button OnClick="() =&gt; visible = false"&gt;OK&lt;/Button&gt;&lt;/ModalFooter&gt;
/// &lt;/Modal&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Behavior (that of Bootstrap 5.3's <c>modal.js</c>): <c>fade</c>/<c>show</c> animation that waits for the end
/// of the CSS transition, backdrop (<see cref="Backdrop"/>; with <see cref="OverlayBackdrop.Static"/> a click outside makes
/// the dialog "bounce" with <c>modal-static</c>), Escape (<see cref="Keyboard"/>), page scroll lock,
/// <em>focus trap</em> with the initial focus on the element with <c>autofocus</c> or on the modal itself, and returned on
/// close to the element that had it. Several open modals stack: each one, with its backdrop, above the
/// previous one; Escape closes only the top one.</para>
/// <para>When closed nothing is rendered (its content is created when opened). Accessibility: <c>role="dialog"</c>,
/// <c>aria-modal="true"</c>, <c>tabindex="-1"</c> and <c>aria-labelledby</c> with the id of the <see cref="ModalTitle"/>.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): opening and closing it requires interactivity. In
/// <b>Static SSR</b> a modal with <see cref="Visible"/> set to <see langword="true"/> is rendered open, static, with its
/// backdrop and without JavaScript (no Escape, no scroll lock); the close X of <see cref="ModalHeader"/> is not rendered, or
/// is a link if it has <see cref="ModalHeader.CloseHref"/>, and the buttons with <c>OnClick</c> come out disabled.
/// In the <b>prerendering</b> the markup is the same as the interactive one (without the entry animation) and JavaScript
/// loads when interactivity arrives. A modal visible from the first render appears without animation.</para>
/// <para>The backdrop and the modal are rendered where the component is with <c>position: fixed</c>: put it outside
/// containers with <c>transform</c>, <c>filter</c> or their own <c>z-index</c>, or use <see cref="ModalService"/> with
/// the <see cref="ModalHost"/> in the layout.</para>
/// </remarks>
public partial class Modal : IAsyncDisposable
{
    private readonly string _defaultTitleId = $"p4b-modal-{Guid.NewGuid():N}"[..18] + "-title";
    private readonly OverlayTransition _transition;

    private ElementReference _element;
    private ElementReference _dialog;
    private ModalTitle? _title;
    private bool _initialized;
    private bool _visibleParameter;
    private int _level;
    private bool _bouncing;
    private bool _bouncePending;
    private volatile bool _disposed;

    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _layer;
    private OverlayJsHandle? _scrollLock;
    private OverlayJsHandle? _focusTrap;

    /// <summary>Creates the modal.</summary>
    public Modal()
    {
        _transition = new OverlayTransition(GetModule, StateHasChanged)
        {
            TransitionElement = () => _dialog,
            ReflowElement = () => _element,
            Attaching = AttachAsync,
            Shown = OnTransitionShownAsync,
            Leaving = () => DisposeHandleAsync(ref _focusTrap).AsTask(),
            Hidden = OnTransitionHiddenAsync,
        };
    }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private ModalStack Stack { get; set; } = default!;

    /// <summary>Content of the box (<c>modal-content</c>): <see cref="ModalHeader"/>, <see cref="ModalBody"/>, <see cref="ModalFooter"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Whether the modal is open. Supports <c>@bind-Visible</c>.</summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>Raised when the user opens or closes the modal (close X, Escape, backdrop) or it is done from code.</summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    /// <summary>Raised when the entry animation ends.</summary>
    [Parameter] public EventCallback OnShown { get; set; }

    /// <summary>Raised when the exit animation ends, once the modal is no longer on the page.</summary>
    [Parameter] public EventCallback OnHidden { get; set; }

    /// <summary>Width of the dialog (<c>modal-sm</c>, <c>modal-lg</c>, <c>modal-xl</c>).</summary>
    [Parameter] public ModalSize Size { get; set; }

    /// <summary>Vertical centering (<c>modal-dialog-centered</c>).</summary>
    [Parameter] public bool Centered { get; set; }

    /// <summary>The body scrolls inside the dialog instead of the page (<c>modal-dialog-scrollable</c>).</summary>
    [Parameter] public bool Scrollable { get; set; }

    /// <summary>When it takes up the whole window (<c>modal-fullscreen</c>, <c>modal-fullscreen-md-down</c>…).</summary>
    [Parameter] public ModalFullscreen Fullscreen { get; set; }

    /// <summary>Backdrop: closes on click (default), static, or none.</summary>
    [Parameter] public OverlayBackdrop Backdrop { get; set; }

    /// <summary>Escape closes the modal (default); otherwise, with a static backdrop, it "bounces".</summary>
    [Parameter] public bool Keyboard { get; set; } = true;

    /// <summary>Entry and exit animation (<c>fade</c>, default).</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Additional classes of the dialog (<c>modal-dialog</c>), for example a custom width (<c>modal-md</c>).</summary>
    [Parameter] public string? DialogClass { get; set; }

    /// <summary>Additional classes of the box (<c>modal-content</c>).</summary>
    [Parameter] public string? ContentClass { get; set; }

    /// <summary>Whether the modal is open or opening right now (whether the user opened it or <see cref="Visible"/>).</summary>
    public bool IsVisible => _transition.IsOpen;

    internal string TitleId => _title?.Id ?? _defaultTitleId;

    internal bool IsStatic => IsStaticRendering;

    private string? LabelledBy => _title is not null ? TitleId : GetAdditionalAttribute("aria-labelledby") as string;

    // No own style attributes (strict CSP, #75): display and stacking go in provider classes. Only above
    // IStyleProvider.ModalLevels stacked modals, the z-index goes back into style.
    private string? LevelClass => _level > 0 ? StyleProvider.ModalLevel(_level) : null;

    private bool LevelNeedsStyle => _level > 0 && LevelClass is null;

    private string? ModalClass => CombineClass(new CssBuilder(StyleProvider.Modal())
        .AddClass(StyleProvider.ModalOpen())
        .AddClass(LevelClass)
        .AddClass("fade", Animated)
        .AddClass("show", _transition.HasShowClass)
        .AddClass("modal-static", _bouncing));

    private string? ModalStyle => CombineStyle(new StyleBuilder()
        .AddStyle("z-index", () => ZIndex(ModalStack.ModalZIndex), LevelNeedsStyle));

    private string? DialogClasses => new CssBuilder(StyleProvider.ModalDialog(Size, Centered, Scrollable, Fullscreen))
        .AddClass(DialogClass)
        .Build();

    private string? ContentClasses => new CssBuilder(StyleProvider.ModalContent()).AddClass(ContentClass).Build();

    private string? BackdropClass => new CssBuilder(StyleProvider.ModalBackdrop())
        .AddClass(LevelClass)
        .AddClass("fade", Animated)
        .AddClass("show", _transition.HasShowClass)
        .Build();

    private string? BackdropStyle => LevelNeedsStyle ? $"z-index: {ZIndex(ModalStack.BackdropZIndex)}" : null;

    /// <summary>Opens the modal.</summary>
    public Task ShowAsync() => SetVisibleAsync(true);

    /// <summary>Closes the modal.</summary>
    public Task HideAsync() => SetVisibleAsync(false);

    /// <summary>Opens the modal if it is closed, and closes it if it is open.</summary>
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
                _level = Stack.Push(this);
            }
        }
        else if (Visible != _visibleParameter)
        {
            _visibleParameter = Visible;
            ApplyVisible(Visible);
        }
    }

    /// <inheritdoc />
    // Without interactivity (Static SSR, prerender) there is no JavaScript: the server does not call OnAfterRenderAsync, but
    // other hosts (bUnit) do.
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        await _transition.SyncAsync();
        if (_bouncePending)
        {
            _bouncePending = false;
            await GetModule().WaitForTransitionAsync(_dialog);
            _bouncing = false;
            StateHasChanged();
        }
    }

    internal void Register(ModalTitle title)
    {
        if (_title is null)
        {
            _title = title;
            StateHasChanged();
        }
    }

    internal void Unregister(ModalTitle title)
    {
        if (ReferenceEquals(_title, title))
        {
            _title = null;
        }
    }

    private bool ApplyVisible(bool visible)
    {
        if (visible)
        {
            if (!_transition.Show())
            {
                return false;
            }
            _level = Stack.Push(this);
            return true;
        }

        return _transition.Hide();
    }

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
        OverlayDismissReason.Escape => BounceAsync(),
        OverlayDismissReason.ClickOutside when Backdrop == OverlayBackdrop.Static => BounceAsync(),
        OverlayDismissReason.ClickOutside when Backdrop == OverlayBackdrop.Dismissible => SetVisibleAsync(false),
        _ => Task.CompletedTask,
    });

    // Static backdrop: the dialog briefly enlarges (modal-static) to show that it does not close.
    private Task BounceAsync()
    {
        if (_transition.IsOpen && !_bouncing && !_disposed)
        {
            _bouncing = true;
            _bouncePending = true;
            StateHasChanged();
        }
        return Task.CompletedTask;
    }

    private async Task AttachAsync()
    {
        var module = GetModule();
        _scrollLock ??= await KeepAsync(module.LockScrollAsync());
        _layer ??= await KeepAsync(module.LayerAsync(_element, null, GetCallbacks(), backdropClick: Backdrop != OverlayBackdrop.None));
    }

    private async Task OnTransitionShownAsync()
    {
        _focusTrap ??= await KeepAsync(GetModule().TrapDialogFocusAsync(_element));
        await OnShown.InvokeAsync();
    }

    private async Task OnTransitionHiddenAsync()
    {
        await ReleaseAsync();
        await OnHidden.InvokeAsync();
    }

    private async Task ReleaseAsync()
    {
        Stack.Remove(this);
        _level = 0;
        _bouncing = false;
        await DisposeHandleAsync(ref _focusTrap);
        await DisposeHandleAsync(ref _layer);
        await DisposeHandleAsync(ref _scrollLock);
    }

    private static string ZIndex(int baseValue, int level) =>
        (baseValue + (level * ModalStack.LevelStep)).ToString(CultureInfo.InvariantCulture);

    private string ZIndex(int baseValue) => ZIndex(baseValue, _level);

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    private DotNetObjectReference<OverlayCallbacks> GetCallbacks() =>
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { Dismissed = OnDismissedAsync });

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
