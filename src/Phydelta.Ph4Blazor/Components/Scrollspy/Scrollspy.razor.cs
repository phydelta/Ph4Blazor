using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap's scrollspy without <c>bootstrap.js</c>: it marks as active the link of a <see cref="Nav"/> or a
/// <see cref="ListGroup"/> whose section is being viewed. It wraps the links (<see cref="NavItem"/> and
/// <see cref="ListGroupItem"/> with <c>Href="#id"</c>); the sections are the elements with those ids.
/// </summary>
/// <example>
/// <code>
/// &lt;Scrollspy @bind-ActiveSection="section" Offset="100" Smooth="true"&gt;
///   &lt;Nav Variant="NavVariant.Pills" Vertical="true"&gt;
///     &lt;NavItem Href="#home"&gt;Home&lt;/NavItem&gt;
///     &lt;NavItem Href="#profile"&gt;Profile&lt;/NavItem&gt;
///   &lt;/Nav&gt;
///   &lt;h3 id="home"&gt;Home&lt;/h3&gt;…
///   &lt;h3 id="profile"&gt;Profile&lt;/h3&gt;…
/// &lt;/Scrollspy&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Behavior: with <c>IntersectionObserver</c> (support module <c>overlay.js</c>) the scroll of the window, or of the
/// container <see cref="ContainerId"/>, is followed. The active section is the last one whose start has passed the top
/// edge plus <see cref="Offset"/> (or its <c>scroll-margin-top</c>, if larger); before reaching any, the first one if it
/// is already visible; at the end of the scroll, the last visible one. The link of the active section has <c>active</c>
/// and <c>aria-current="true"</c>. With <see cref="Smooth"/>, the links scroll smoothly (except with
/// <c>prefers-reduced-motion</c>).</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): following the scroll requires interactivity. In <b>Static
/// SSR</b> and in <b>prerendering</b> there is no JavaScript: the links are normal anchors that go to their section, and
/// only the one of <see cref="ActiveSection"/> is marked (if set). The wrapper element is a <c>&lt;div&gt;</c> without
/// classes; the links can go anywhere inside it.</para>
/// </remarks>
public partial class Scrollspy : IAsyncDisposable
{
    private readonly List<ScrollspyLink> _links = [];

    private ElementReference _element;
    private bool _initialized;
    private string? _activeSectionParameter;
    private string? _active;
    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _spy;
    private string? _spySignature;
    private string? _spyContainer;
    private bool _attaching;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>Content: the links (in a <see cref="Nav"/> or a <see cref="ListGroup"/>) and, if wanted, the sections.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Id of the active section (without <c>#</c>), or none. Supports <c>@bind-ActiveSection</c>.</summary>
    [Parameter] public string? ActiveSection { get; set; }

    /// <summary>Raised when the active section changes through scrolling (with <see langword="null"/> if there is none).</summary>
    [Parameter] public EventCallback<string?> ActiveSectionChanged { get; set; }

    /// <summary>
    /// Distance in px from the top edge (of the window or of the container) at which a section counts as reached, like
    /// <c>data-bs-offset</c>: the height of a fixed header. Default 0.
    /// </summary>
    [Parameter] public int Offset { get; set; }

    /// <summary>Smooth scrolling when the links are clicked (<c>data-bs-smooth-scroll</c>); without it, the anchor jumps.</summary>
    [Parameter] public bool Smooth { get; set; }

    /// <summary>
    /// Id of the element that scrolls (with <c>overflow-y: auto</c> and a height), like <c>data-bs-spy</c> on a
    /// container; or <see langword="null"/> for the window (default).
    /// </summary>
    [Parameter] public string? ContainerId { get; set; }

    /// <summary>Ids of the sections being followed (those of the links), in the order they were registered.</summary>
    public IReadOnlyList<string> Sections => _links.Select(l => l.Section!).Distinct(StringComparer.Ordinal).ToArray();

    internal bool IsActive(string section) => string.Equals(_active, section, StringComparison.Ordinal);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Offset < 0)
        {
            throw new InvalidOperationException($"{nameof(Scrollspy)}.{nameof(Offset)} cannot be negative.");
        }

        if (!_initialized || !string.Equals(ActiveSection, _activeSectionParameter, StringComparison.Ordinal))
        {
            _initialized = true;
            _activeSectionParameter = ActiveSection;
            SetActive(ActiveSection);
        }
    }

    /// <inheritdoc />
    // Without interactivity (Static SSR, prerender) links are normal anchors: the server does not call
    // OnAfterRenderAsync, but other hosts (bUnit) do.
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed)
        {
            return;
        }

        await SyncAsync();
    }

    internal void Register(ScrollspyLink link)
    {
        _links.Add(link);
        // A link that arrives after the JavaScript is connected: the next render updates the sections.
        if (_spy is not null && !_disposed)
        {
            StateHasChanged();
        }
    }

    internal void Unregister(ScrollspyLink link)
    {
        if (_links.Remove(link) && _spy is not null && !_disposed)
        {
            StateHasChanged();
        }
    }

    private async Task SyncAsync()
    {
        if (_attaching)
        {
            return;
        }

        var secciones = Sections;
        var firma = $"{string.Join('\n', secciones)}|{Offset}|{Smooth}";
        var mismoContenedor = string.Equals(_spyContainer, ContainerId, StringComparison.Ordinal);
        if (_spy is null ? secciones.Count == 0 : mismoContenedor && firma == _spySignature)
        {
            return;
        }

        _attaching = true;
        try
        {
            if (_spy is not null && mismoContenedor)
            {
                _spySignature = firma;
                await _spy.UpdateAsync(OverlayJsModule.ScrollSpyOptions(secciones, Offset, Smooth));
                return;
            }

            // Another container (or nothing to follow): start from scratch.
            await DisposeHandleAsync();
            if (secciones.Count == 0)
            {
                return;
            }

            var handle = await GetModule().ScrollSpyAsync(_element, ContainerId, secciones, GetCallbacks(), Offset, Smooth);
            if (handle is not null && _disposed)
            {
                await handle.DisposeAsync();
                return;
            }

            // No JavaScript yet (null handle): it is retried on the next render.
            _spy = handle;
            _spyContainer = ContainerId;
            _spySignature = firma;
        }
        finally
        {
            _attaching = false;
        }
    }

    private Task OnActivatedAsync(string? section) => InvokeAsync(async () =>
    {
        if (_disposed || string.Equals(section, _active, StringComparison.Ordinal))
        {
            return;
        }

        SetActive(section);
        await ActiveSectionChanged.InvokeAsync(section);
    });

    // Only the links that change are re-rendered, not all the content.
    private void SetActive(string? section)
    {
        var anterior = _active;
        _active = section;
        if (string.Equals(anterior, section, StringComparison.Ordinal))
        {
            return;
        }

        foreach (var link in _links)
        {
            if (link.Section is { } s && (s == anterior || s == section))
            {
                link.Refresh();
            }
        }
    }

    private OverlayJsModule GetModule() => _module ??= new OverlayJsModule(JS);

    private DotNetObjectReference<OverlayCallbacks> GetCallbacks() =>
        _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { ScrollspyActivated = OnActivatedAsync });

    private async Task DisposeHandleAsync()
    {
        var handle = _spy;
        _spy = null;
        _spySignature = null;
        _spyContainer = null;
        if (handle is not null)
        {
            await handle.DisposeAsync();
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
        await DisposeHandleAsync();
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
