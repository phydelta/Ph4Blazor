using System.Globalization;

namespace Phydelta.Ph4Blazor.Integrations.Maps;

/// <summary>A geographic point (decimal degrees, WGS 84).</summary>
/// <param name="Latitude">Latitude, from -90 to 90.</param>
/// <param name="Longitude">Longitude, from -180 to 180 (Leaflet accepts values outside that range when wrapping around the world).</param>
public readonly record struct LatLng(double Latitude, double Longitude)
{
    /// <inheritdoc />
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{Latitude:0.######}, {Longitude:0.######}");
}

/// <summary>A geographic rectangle: its southwest and northeast corners.</summary>
/// <param name="SouthWest">Southwest corner (minimum latitude and longitude).</param>
/// <param name="NorthEast">Northeast corner (maximum latitude and longitude).</param>
public readonly record struct LatLngBounds(LatLng SouthWest, LatLng NorthEast)
{
    /// <summary>Latitude of the south edge.</summary>
    public double South => SouthWest.Latitude;

    /// <summary>Longitude of the west edge.</summary>
    public double West => SouthWest.Longitude;

    /// <summary>Latitude of the north edge.</summary>
    public double North => NorthEast.Latitude;

    /// <summary>Longitude of the east edge.</summary>
    public double East => NorthEast.Longitude;

    /// <summary>Whether <paramref name="point"/> is inside the rectangle (edges included).</summary>
    public bool Contains(LatLng point) =>
        point.Latitude >= South && point.Latitude <= North && point.Longitude >= West && point.Longitude <= East;

    /// <summary>The smallest rectangle that contains all the <paramref name="points"/>.</summary>
    /// <exception cref="ArgumentException">If there is no point.</exception>
    public static LatLngBounds FromPoints(IEnumerable<LatLng> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        double? sur = null, oeste = null, norte = null, este = null;
        foreach (var p in points)
        {
            sur = Math.Min(sur ?? p.Latitude, p.Latitude);
            norte = Math.Max(norte ?? p.Latitude, p.Latitude);
            oeste = Math.Min(oeste ?? p.Longitude, p.Longitude);
            este = Math.Max(este ?? p.Longitude, p.Longitude);
        }

        return sur is null
            ? throw new ArgumentException("At least one point is required.", nameof(points))
            : new LatLngBounds(new LatLng(sur.Value, oeste!.Value), new LatLng(norte!.Value, este!.Value));
    }
}

/// <summary>
/// A tile layer (<c>L.tileLayer</c>): the server's URL template and its attribution. The attribution is <b>mandatory</b>
/// for almost all servers (OpenStreetMap requires it), and it is shown in the corner of the map.
/// </summary>
/// <remarks>
/// <para><b>CSP.</b> The tiles are images from another origin: the Content Security Policy's <c>img-src</c> must allow the
/// server (for example, <c>https://tile.openstreetmap.org</c>). See <c>docs/csp.md</c>.</para>
/// <para><see cref="Attribution"/> is HTML (Leaflet inserts it as is): give only your own text, never user data.</para>
/// </remarks>
/// <param name="UrlTemplate">
/// URL template with <c>{z}</c>, <c>{x}</c>, <c>{y}</c> and, optionally, <c>{s}</c> (subdomain) and <c>{r}</c>
/// (<c>@2x</c> on high-density screens).
/// </param>
/// <param name="Attribution">Attribution (HTML) required by the tile server.</param>
public sealed record MapTileLayer(string UrlTemplate, string Attribution)
{
    /// <summary>OpenStreetMap attribution (mandatory under its ODbL license and its tile usage policy).</summary>
    public const string OpenStreetMapAttribution =
        "&copy; <a href=\"https://www.openstreetmap.org/copyright\">OpenStreetMap</a> contributors";

    /// <summary>
    /// Standard OpenStreetMap tiles (<c>https://tile.openstreetmap.org/{z}/{x}/{y}.png</c>), the default layer. Its
    /// <a href="https://operations.osmfoundation.org/policies/tiles/">usage policy</a> requires visible attribution and does not
    /// allow heavy use: for production, use your own tile provider or a commercial one.
    /// </summary>
    public static MapTileLayer OpenStreetMap { get; } =
        new("https://tile.openstreetmap.org/{z}/{x}/{y}.png", OpenStreetMapAttribution) { Name = "OpenStreetMap" };

    /// <summary>Name of the layer in the layer control (when there are several in <c>TileLayers</c>).</summary>
    public string? Name { get; init; }

    /// <summary>Subdomains for <c>{s}</c> (by default Leaflet's, <c>abc</c>).</summary>
    public string? Subdomains { get; init; }

    /// <summary>Minimum zoom with tiles of this layer.</summary>
    public int? MinZoom { get; init; }

    /// <summary>Maximum zoom with tiles of this layer (by default 19, OpenStreetMap's).</summary>
    public int MaxZoom { get; init; } = 19;
}

/// <summary>Marker icon (<c>L.icon</c>): an image with its size.</summary>
/// <param name="Url">Image URL (same origin or <c>data:</c>, allowed by the recommended CSP).</param>
/// <param name="Width">Width in pixels, or <see langword="null"/> for the image's width.</param>
/// <param name="Height">Height in pixels, or <see langword="null"/> for the image's height.</param>
/// <remarks>
/// With <paramref name="Width"/> and <paramref name="Height"/>, the tip of the icon is the center of its bottom edge (like a
/// pin) and the popup opens above it; without them, the top-left corner of the image sits on the point.
/// </remarks>
public sealed record MapMarkerIcon(string Url, int? Width = null, int? Height = null);

/// <summary>A marker on the map.</summary>
/// <param name="Id">
/// Stable identifier, unique in the map: it is used to update only the markers that change, and as the key (<c>@key</c>)
/// of its popup.
/// </param>
/// <param name="Position">Position.</param>
public sealed record MapMarker(string Id, LatLng Position)
{
    /// <summary>
    /// Title: the <c>title</c> (tooltip) and the image's alternative text, which is the marker's accessible name (it is focused
    /// with Tab and opened with Enter).
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Popup text (as text, not HTML). If the map has a <c>PopupTemplate</c>, the template is used and this text is left
    /// available to it.
    /// </summary>
    public string? Popup { get; init; }

    /// <summary>Own icon; without a value, the map's <c>MarkerIcon</c> or Leaflet's default marker.</summary>
    public MapMarkerIcon? Icon { get; init; }

    /// <summary>Consumer data for the popup template or the events (not sent to the browser).</summary>
    public object? Data { get; init; }
}

/// <summary>Marker clustering options (<c>L.markerClusterGroup</c> from Leaflet.markercluster).</summary>
public sealed record MapClusterOptions
{
    /// <summary>Maximum radius of a group, in pixels (by default 80).</summary>
    public int MaxClusterRadius { get; init; } = 80;

    /// <summary>Clicking a group at maximum zoom spreads its markers in a spiral (by default, yes).</summary>
    public bool SpiderfyOnMaxZoom { get; init; } = true;

    /// <summary>Shows the area that a group covers when the pointer hovers over it (by default, yes).</summary>
    public bool ShowCoverageOnHover { get; init; } = true;

    /// <summary>Clicking a group zooms the map until it separates it (by default, yes).</summary>
    public bool ZoomToBoundsOnClick { get; init; } = true;

    /// <summary>From this zoom on, no clustering is done (by default, clustering is always done).</summary>
    public int? DisableClusteringAtZoom { get; init; }
}

/// <summary>Color filters of the tiles (Leaflet.TileLayer.ColorFilter syntax: <c>"invert:98%"</c>, <c>"hue:205deg"</c>…).</summary>
/// <remarks>
/// These are the package's values. A theme can replace them without touching the code by defining the CSS custom properties
/// <c>--p4b-leaflet-filter-dark</c> and <c>--p4b-leaflet-filter-light</c> (filters separated by spaces, e.g.
/// <c>invert:90% hue:200deg</c>) on the map element or on an ancestor. They only apply when the filter in use is exactly
/// <see cref="Dark"/> or <see cref="Light"/>.
/// </remarks>
public static class MapColorFilters
{
    /// <summary>
    /// Dark filter: inverts and desaturates the light tiles for dark mode.
    /// It is the default <c>DarkColorFilter</c> of <see cref="LeafletMap"/>.
    /// </summary>
    public static IReadOnlyList<string> Dark { get; } =
        ["invert:100%", "grayscale:60%", "bright:85%", "contrast:105%"];

    /// <summary>
    /// Light filter: slightly reduces the saturation of the tiles so that the map does not compete with the interface.
    /// It is not applied by default (see <see cref="LeafletMap.LightColorFilter"/>).
    /// </summary>
    public static IReadOnlyList<string> Light { get; } = ["saturate:80%", "bright:102%"];
}

/// <summary>Data of a click on the map (<c>OnClick</c>).</summary>
/// <param name="LatLng">Map point where the click happened.</param>
public sealed record MapClickEventArgs(LatLng LatLng);

/// <summary>Map view after moving it or zooming (<c>OnMoveEnd</c>, <c>OnZoomEnd</c>).</summary>
/// <param name="Center">Center.</param>
/// <param name="Zoom">Zoom level.</param>
/// <param name="Bounds">Visible rectangle.</param>
public sealed record MapViewEventArgs(LatLng Center, double Zoom, LatLngBounds Bounds);
