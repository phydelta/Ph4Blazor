using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.Maps;

/// <summary>
/// <a href="https://leafletjs.com">Leaflet</a> map: tile layers (OpenStreetMap by default), markers with a text popup or
/// with a Blazor template, clustering (<c>leaflet.markercluster</c>), tile color filter tied to the light/dark mode of
/// <see cref="ThemeState"/> (<c>leaflet.tilelayer.colorfilter</c>), and click and movement events.
/// </summary>
/// <remarks>
/// <para><b>Render modes.</b> Leaflet is JavaScript: the map <b>requires interactivity</b>. In Static SSR only the container
/// is painted (with its height, without controls) and <see cref="StaticContent"/>, for example an address or a link to an
/// external map. In prerendering the empty container is painted, as in the first interactive render, and the map appears
/// when interactivity starts.</para>
/// <para><b>JS.</b> After the first interactive render, <c>LeafletMap.razor.js</c> is imported. It loads Leaflet 1.9 and its
/// two plugins once per page (UMD builds bundled in the package, <c>_content/Phydelta.Ph4Blazor.Integrations.Maps/vendor/</c>)
/// by injecting their <c>&lt;script&gt;</c> and <c>&lt;link&gt;</c> elements from the same origin. <see cref="DisposeAsync"/>
/// removes the map and its listeners and releases the references (it tolerates the circuit disconnecting).</para>
/// <para><b>Popups.</b> With <see cref="PopupTemplate"/> each popup is a <see cref="RenderFragment{TValue}"/> that Blazor
/// renders (with its events and its state), not HTML: Blazor paints it in a hidden store, in a slot of its own for each
/// marker (<c>@key</c> = <see cref="MapMarker.Id"/>) with a single child element, and the JS module moves that child into
/// Leaflet's popup while it is open and returns it to its slot when it closes. Blazor updates the content by reference (it
/// keeps working inside the popup) and never inserts siblings next to the moved element, so the <i>diffing</i> does not
/// break. Clicks reach Blazor; <c>mousedown</c>, <c>touchstart</c>, <c>dblclick</c>, <c>contextmenu</c> and the wheel do not
/// (Leaflet stops them in the popup so that they do not move the map). Without a template, <see cref="MapMarker.Popup"/> is
/// shown as text (it is never interpreted as HTML).</para>
/// <para><b>Tiles and CSP.</b> The tiles come from the server of <see cref="TileLayer"/> (OpenStreetMap by default): the
/// Content Security Policy's <c>img-src</c> must allow it, and its attribution (mandatory on OpenStreetMap) is always shown.
/// Leaflet places everything via CSSOM, without <c>style</c> attributes or <c>eval</c>. See <c>docs/csp.md</c>.</para>
/// <para><b>Size.</b> The container (<see cref="IStyleProvider.LeafletMap"/>) is at least 300 px tall
/// (<c>--p4b-leaflet-map-min-height</c>); give it another height with <see cref="Ph4ComponentBase.Class"/> (<c>h-100</c>
/// inside a parent with a height) or with the variable. The map resizes itself if the container's size changes (tabs,
/// collapsible panels).</para>
/// <para><b>Keyboard.</b> The map is focused with Tab; the arrow keys move it and <c>+</c>/<c>-</c> change the zoom
/// (<see cref="Keyboard"/>). Each marker is focused with Tab (its name is <see cref="MapMarker.Title"/>), and Enter opens
/// its popup; Escape closes it.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, <see cref="Ph4ComponentBase.Id"/> and
/// the additional attributes go to the outer container (<c>role="region"</c>). The element Leaflet manages is an inner
/// <c>&lt;div&gt;</c> that Blazor does not touch again.</para>
/// </remarks>
public partial class LeafletMap
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Integrations.Maps/LeafletMap.razor.js";
    internal const string CreateFunction = "create";
    internal const string SetMarkersFunction = "setMarkers";
    internal const string SetTileLayersFunction = "setTileLayers";
    internal const string SetColorFilterFunction = "setColorFilter";
    internal const string SetViewFunction = "setView";
    internal const string FitBoundsFunction = "fitBounds";
    internal const string InvalidateSizeFunction = "invalidateSize";
    internal const string DisposeFunction = "dispose";

    private ElementReference _element;
    private ElementReference _store;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private ThemeState? _theme;
    private volatile bool _disposed;

    private IReadOnlyList<MapMarker> _markers = [];
    private IReadOnlyList<MapTileLayer> _tileLayers = [];
    private Dictionary<string, MapMarker> _markersById = new(StringComparer.Ordinal);

    // Last state sent to the browser, to send only what changes after each render.
    private object? _lastMarkersSource;
    private bool _lastCluster;
    private MapClusterOptions? _lastClusterOptions;
    private MapMarkerIcon? _lastMarkerIcon;
    private bool _lastHasTemplate;
    private int? _lastPopupMinWidth;
    private LatLng _lastCenter;
    private double _lastZoom;
    private string[] _lastFilter = [];
    private bool _markersDirty = true;
    private bool _tilesDirty = true;
    private bool _viewDirty;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>Initial center (by default <c>20, 0</c>). Changing it moves the map.</summary>
    [Parameter] public LatLng Center { get; set; } = new(20, 0);

    /// <summary>Initial zoom (by default 2). Changing it changes the map's zoom.</summary>
    [Parameter] public double Zoom { get; set; } = 2;

    /// <summary>Minimum zoom, or <see langword="null"/> for the layers' zoom.</summary>
    [Parameter] public double? MinZoom { get; set; }

    /// <summary>Maximum zoom, or <see langword="null"/> for the layers' zoom.</summary>
    [Parameter] public double? MaxZoom { get; set; }

    /// <summary>Multiple to which the zoom is rounded (by default 1; <c>0.1</c> or <c>0</c> for fractional zoom).</summary>
    [Parameter] public double ZoomSnap { get; set; } = 1;

    /// <summary>Tile layer (by default <see cref="MapTileLayer.OpenStreetMap"/>). Ignored if there are <see cref="TileLayers"/>.</summary>
    [Parameter] public MapTileLayer? TileLayer { get; set; }

    /// <summary>
    /// Several base layers: the first one is the initial layer, and a layer control (with <see cref="MapTileLayer.Name"/>)
    /// lets you switch from one to another.
    /// </summary>
    [Parameter] public IReadOnlyList<MapTileLayer>? TileLayers { get; set; }

    /// <summary>
    /// Markers. To change them, pass a new collection (the reference is compared): only the markers that change are updated on
    /// the map. The <see cref="MapMarker.Id"/> values must be unique.
    /// </summary>
    [Parameter] public IEnumerable<MapMarker>? Markers { get; set; }

    /// <summary>Default icon of the markers; without a value, Leaflet's.</summary>
    [Parameter] public MapMarkerIcon? MarkerIcon { get; set; }

    /// <summary>Popup template of each marker, rendered by Blazor (see "Popups" in the remarks).</summary>
    [Parameter] public RenderFragment<MapMarker>? PopupTemplate { get; set; }

    /// <summary>Minimum width of the popups in pixels (Leaflet: 50; e.g. 180).</summary>
    [Parameter] public int? PopupMinWidth { get; set; }

    /// <summary>Groups nearby markers (<c>leaflet.markercluster</c>).</summary>
    [Parameter] public bool Cluster { get; set; }

    /// <summary>Clustering options, with <see cref="Cluster"/>.</summary>
    [Parameter] public MapClusterOptions? ClusterOptions { get; set; }

    /// <summary>Shows the zoom buttons (by default, yes).</summary>
    [Parameter] public bool ZoomControl { get; set; } = true;

    /// <summary>Zoom with the mouse wheel (by default, yes).</summary>
    [Parameter] public bool ScrollWheelZoom { get; set; } = true;

    /// <summary>Moves and zooms with the keyboard when the map has focus (by default, yes).</summary>
    [Parameter] public bool Keyboard { get; set; } = true;

    /// <summary>
    /// Applies <see cref="DarkColorFilter"/> to the tiles in dark mode and <see cref="LightColorFilter"/> in light mode, according
    /// to <see cref="ThemeState"/> (by default, yes). With <see langword="false"/>, it is always <see cref="LightColorFilter"/>.
    /// </summary>
    [Parameter] public bool FollowTheme { get; set; } = true;

    /// <summary>Tile filter in dark mode (by default <see cref="MapColorFilters.Dark"/>; empty for none).</summary>
    [Parameter] public IReadOnlyList<string>? DarkColorFilter { get; set; } = MapColorFilters.Dark;

    /// <summary>Tile filter in light mode (by default none; see <see cref="MapColorFilters.Light"/>).</summary>
    [Parameter] public IReadOnlyList<string>? LightColorFilter { get; set; }

    /// <summary>Accessible name of the map. Without a value, the localized text (<see cref="Ph4TextKeys.MapLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Title of the "+" button. Without a value, the localized text (<see cref="Ph4TextKeys.MapZoomIn"/>).</summary>
    [Parameter] public string? ZoomInLabel { get; set; }

    /// <summary>Title of the "−" button. Without a value, the localized text (<see cref="Ph4TextKeys.MapZoomOut"/>).</summary>
    [Parameter] public string? ZoomOutLabel { get; set; }

    /// <summary>Accessible name of the popups' close (×) button. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>Content in Static SSR, where there is no map (for example, the address or a link).</summary>
    [Parameter] public RenderFragment? StaticContent { get; set; }

    /// <summary>Click on the map (not on a marker or a control), with the point.</summary>
    [Parameter] public EventCallback<MapClickEventArgs> OnClick { get; set; }

    /// <summary>Click (or Enter) on a marker.</summary>
    [Parameter] public EventCallback<MapMarker> OnMarkerClick { get; set; }

    /// <summary>End of a map movement (<c>moveend</c>, also after a zoom), with the center, the zoom and the bounds.</summary>
    [Parameter] public EventCallback<MapViewEventArgs> OnMoveEnd { get; set; }

    /// <summary>End of a zoom change (<c>zoomend</c>), with the center, the zoom and the bounds.</summary>
    [Parameter] public EventCallback<MapViewEventArgs> OnZoomEnd { get; set; }

    /// <summary>The map has been created in the browser (after the first interactive render).</summary>
    [Parameter] public EventCallback OnReady { get; set; }

    /// <summary>Last view reported by the map (after moving it or zooming), or <see langword="null"/> if there is none yet.</summary>
    public MapViewEventArgs? View { get; private set; }

    /// <summary>Whether the map has already been created in the browser.</summary>
    public bool IsReady => _handle is not null;

    private string Label => AriaLabel ?? GetAdditionalAttribute("aria-label") as string ?? GetText(Ph4TextKeys.MapLabel);

    private string? MapClass => CombineClass(StyleProvider.LeafletMap());

    private string? StaticClass => CombineClass(new CssBuilder(StyleProvider.LeafletMap()).AddClass(StyleProvider.LeafletMapStatic()));

    private IReadOnlyList<MapTileLayer> EffectiveTileLayers =>
        TileLayers is { Count: > 0 } capas ? capas : [TileLayer ?? MapTileLayer.OpenStreetMap];

    private string[] CurrentFilter =>
        [.. (FollowTheme && _theme?.IsDark == true ? DarkColorFilter : LightColorFilter) ?? []];

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _theme = Services.GetService<ThemeState>();
        if (_theme is not null)
        {
            _theme.Changed += OnThemeChanged;
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!ReferenceEquals(Markers, _lastMarkersSource))
        {
            var lista = Markers?.ToArray() ?? [];
            var porId = new Dictionary<string, MapMarker>(StringComparer.Ordinal);
            foreach (var marcador in lista)
            {
                ArgumentNullException.ThrowIfNull(marcador.Id, nameof(MapMarker.Id));
                if (!porId.TryAdd(marcador.Id, marcador))
                {
                    throw new InvalidOperationException(
                        $"{nameof(LeafletMap)}: there are two markers with the same {nameof(MapMarker.Id)} ('{marcador.Id}').");
                }
            }

            _markers = lista;
            _markersById = porId;
            _lastMarkersSource = Markers;
            _markersDirty = true;
        }

        if (Cluster != _lastCluster || ClusterOptions != _lastClusterOptions || MarkerIcon != _lastMarkerIcon ||
            (PopupTemplate is not null) != _lastHasTemplate || PopupMinWidth != _lastPopupMinWidth)
        {
            _lastCluster = Cluster;
            _lastClusterOptions = ClusterOptions;
            _lastMarkerIcon = MarkerIcon;
            _lastHasTemplate = PopupTemplate is not null;
            _lastPopupMinWidth = PopupMinWidth;
            _markersDirty = true;
        }

        var capas = EffectiveTileLayers;
        if (!capas.SequenceEqual(_tileLayers))
        {
            _tileLayers = capas;
            _tilesDirty = true;
        }

        // It only moves the map if the parameter changes (a constant Center does not undo what the user moves) and it is not
        // the view the map has just reported (two-way binding with OnMoveEnd).
        if (Center != _lastCenter || !Zoom.Equals(_lastZoom))
        {
            _lastCenter = Center;
            _lastZoom = Zoom;
            _viewDirty = _handle is not null && (View is null || View.Center != Center || !View.Zoom.Equals(Zoom));
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await CreateAsync();
            return;
        }

        if (_handle is null)
        {
            return;
        }

        if (_tilesDirty)
        {
            _tilesDirty = false;
            await InvokeHandleAsync(SetTileLayersFunction, TileLayersData(), CurrentFilter);
        }

        if (_markersDirty)
        {
            _markersDirty = false;
            await InvokeHandleAsync(SetMarkersFunction, MarkersData(), MarkerOptionsData());
        }

        if (_viewDirty)
        {
            _viewDirty = false;
            await InvokeHandleAsync(SetViewFunction, Center.Latitude, Center.Longitude, Zoom);
        }

        await UpdateFilterAsync();
    }

    /// <summary>Moves the map to <paramref name="center"/> with the zoom <paramref name="zoom"/> (or the current one).</summary>
    public Task SetViewAsync(LatLng center, double? zoom = null) =>
        InvokeHandleAsync(SetViewFunction, center.Latitude, center.Longitude, zoom);

    /// <summary>Adjusts the view so that all of <paramref name="bounds"/> is visible.</summary>
    /// <param name="bounds">Rectangle to show.</param>
    /// <param name="padding">Margin in pixels around the rectangle.</param>
    public Task FitBoundsAsync(LatLngBounds bounds, int padding = 0) =>
        InvokeHandleAsync(FitBoundsFunction, bounds.South, bounds.West, bounds.North, bounds.East, padding);

    /// <summary>
    /// Measures the container again. It is usually not needed (the map watches its size), except if it changes without the
    /// container's size changing.
    /// </summary>
    public Task InvalidateSizeAsync() => InvokeHandleAsync(InvalidateSizeFunction);

    // -------------------------------------------------------------------------------------------------------------
    // Calls from the JS module
    // -------------------------------------------------------------------------------------------------------------

    /// <summary>Internal use (JS module): click on the map.</summary>
    internal Task OnMapClickFromJs(double latitude, double longitude) =>
        _disposed ? Task.CompletedTask : OnClick.InvokeAsync(new MapClickEventArgs(new LatLng(latitude, longitude)));

    /// <summary>Internal use (JS module): click on a marker.</summary>
    internal Task OnMarkerClickFromJs(string id) =>
        !_disposed && _markersById.TryGetValue(id, out var marcador) ? OnMarkerClick.InvokeAsync(marcador) : Task.CompletedTask;

    /// <summary>Internal use (JS module): end of a movement (<c>moveend</c>) or of a zoom (<c>zoomend</c>).</summary>
    internal Task OnViewChangedFromJs(string kind, double latitude, double longitude, double zoom,
        double south, double west, double north, double east)
    {
        if (_disposed)
        {
            return Task.CompletedTask;
        }

        var vista = new MapViewEventArgs(new LatLng(latitude, longitude), zoom,
            new LatLngBounds(new LatLng(south, west), new LatLng(north, east)));
        View = vista;

        return kind == "zoomend" ? OnZoomEnd.InvokeAsync(vista) : OnMoveEnd.InvokeAsync(vista);
    }

    // -------------------------------------------------------------------------------------------------------------
    // JavaScript
    // -------------------------------------------------------------------------------------------------------------

    private async Task CreateAsync()
    {
        try
        {
            if (_theme is not null)
            {
                await _theme.InitializeAsync();
            }

            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            _lastFilter = CurrentFilter;
            var handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _store, _callbacks,
                new Dictionary<string, object?>
                {
                    ["latitude"] = Center.Latitude,
                    ["longitude"] = Center.Longitude,
                    ["zoom"] = Zoom,
                    ["minZoom"] = MinZoom,
                    ["maxZoom"] = MaxZoom,
                    ["zoomSnap"] = ZoomSnap,
                    ["zoomControl"] = ZoomControl,
                    ["scrollWheelZoom"] = ScrollWheelZoom,
                    ["keyboard"] = Keyboard,
                    ["zoomInTitle"] = ZoomInLabel ?? GetText(Ph4TextKeys.MapZoomIn),
                    ["zoomOutTitle"] = ZoomOutLabel ?? GetText(Ph4TextKeys.MapZoomOut),
                    ["closeLabel"] = CloseLabel ?? GetText(Ph4TextKeys.Close),
                    ["tileLayers"] = TileLayersData(),
                    ["colorFilter"] = _lastFilter,
                    ["markers"] = MarkersData(),
                    ["markerOptions"] = MarkerOptionsData(),
                    ["notifyClick"] = OnClick.HasDelegate,
                    ["notifyMarkerClick"] = OnMarkerClick.HasDelegate,
                });

            if (_disposed)
            {
                await DisposeHandleAsync(handle);
                return;
            }

            _handle = handle;
            _tilesDirty = false;
            _markersDirty = false;
            _viewDirty = false;
            await OnReady.InvokeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // Without Leaflet (it could not be loaded) the container stays empty.
        }
    }

    private Dictionary<string, object?>[] TileLayersData() =>
    [
        .. _tileLayers.Select(c => new Dictionary<string, object?>
        {
            ["name"] = c.Name,
            ["url"] = c.UrlTemplate,
            ["attribution"] = c.Attribution,
            ["subdomains"] = c.Subdomains,
            ["minZoom"] = c.MinZoom,
            ["maxZoom"] = c.MaxZoom,
        }),
    ];

    private Dictionary<string, object?>[] MarkersData() =>
    [
        .. _markers.Select(m => new Dictionary<string, object?>
        {
            ["id"] = m.Id,
            ["latitude"] = m.Position.Latitude,
            ["longitude"] = m.Position.Longitude,
            ["title"] = m.Title,
            ["popup"] = PopupTemplate is null ? m.Popup : null,
            ["template"] = PopupTemplate is not null,
            ["icon"] = IconData(m.Icon),
        }),
    ];

    private Dictionary<string, object?> MarkerOptionsData() => new()
    {
        ["cluster"] = Cluster,
        ["clusterOptions"] = Cluster ? ClusterData(ClusterOptions ?? new MapClusterOptions()) : null,
        ["icon"] = IconData(MarkerIcon),
        ["popupMinWidth"] = PopupMinWidth,
    };

    private static Dictionary<string, object?>? IconData(MapMarkerIcon? icono) => icono is null ? null : new()
    {
        ["url"] = icono.Url,
        ["width"] = icono.Width,
        ["height"] = icono.Height,
    };

    private static Dictionary<string, object?> ClusterData(MapClusterOptions o) => new()
    {
        ["maxClusterRadius"] = o.MaxClusterRadius,
        ["spiderfyOnMaxZoom"] = o.SpiderfyOnMaxZoom,
        ["showCoverageOnHover"] = o.ShowCoverageOnHover,
        ["zoomToBoundsOnClick"] = o.ZoomToBoundsOnClick,
        ["disableClusteringAtZoom"] = o.DisableClusteringAtZoom,
    };

    private void OnThemeChanged() => _ = InvokeAsync(UpdateFilterAsync);

    private async Task UpdateFilterAsync()
    {
        var filtro = CurrentFilter;
        if (_handle is null || filtro.SequenceEqual(_lastFilter, StringComparer.Ordinal))
        {
            return;
        }

        _lastFilter = filtro;
        // Wrapped: a bare string[] would be taken as the argument list (params object?[]).
        await InvokeHandleAsync(SetColorFilterFunction, [filtro]);
    }

    private async Task InvokeHandleAsync(string function, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        try
        {
            await _handle.InvokeVoidAsync(function, args);
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser rejected the call: the component keeps its state.
        }
    }

    [SuppressMessage("Usage", "BL0016", Justification = "Quien llama captura las excepciones de interop.")]
    private static async Task DisposeHandleAsync(IJSObjectReference handle)
    {
        await handle.InvokeVoidAsync(DisposeFunction);
        await handle.DisposeAsync();
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_theme is not null)
        {
            _theme.Changed -= OnThemeChanged;
        }

        try
        {
            if (_handle is not null)
            {
                await DisposeHandleAsync(_handle);
                _handle = null;
            }

            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already closed: the browser has released the objects.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }

        _callbacks?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(LeafletMap owner)
    {
        /// <summary>Internal use (JS module): click on the map.</summary>
        [JSInvokable]
        public Task OnMapClickFromJs(double latitude, double longitude) => owner.OnMapClickFromJs(latitude, longitude);

        /// <summary>Internal use (JS module): click on a marker.</summary>
        [JSInvokable]
        public Task OnMarkerClickFromJs(string id) => owner.OnMarkerClickFromJs(id);

        /// <summary>Internal use (JS module): end of a movement (<c>moveend</c>) or of a zoom (<c>zoomend</c>).</summary>
        [JSInvokable]
        public Task OnViewChangedFromJs(string kind, double latitude, double longitude, double zoom,
            double south, double west, double north, double east) =>
            owner.OnViewChangedFromJs(kind, latitude, longitude, zoom, south, west, north, east);
    }
}
