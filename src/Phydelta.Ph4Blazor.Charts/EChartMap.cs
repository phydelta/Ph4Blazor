namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// GeoJSON map for the <c>map</c> series and the <c>geo</c> component of ECharts (<c>echarts.registerMap</c>). Since
/// ECharts 5 maps do not come with the library: the application provides the GeoJSON.
/// </summary>
/// <remarks>
/// <para>Registration is global to the page and is done once per name, before applying the chart's options. With
/// <see cref="Url"/>, the JS module downloads it with <c>fetch</c> (same origin: <c>connect-src 'self'</c>); with
/// <see cref="GeoJson"/>, the text goes through interop.</para>
/// <para>Use data with a license that allows distribution (for example Natural Earth, which is public domain).</para>
/// </remarks>
/// <param name="Name">Name by which it is used in the options (<c>series.map</c> or <c>geo.map</c>).</param>
/// <param name="Url">URL of the GeoJSON (relative to the <c>&lt;base href&gt;</c>), or <see langword="null"/>.</param>
/// <param name="GeoJson">GeoJSON text, or <see langword="null"/>.</param>
public sealed record EChartMap(string Name, string? Url = null, string? GeoJson = null)
{
    /// <summary>Map downloaded from <paramref name="url"/>.</summary>
    /// <param name="name">Name of the map in the options.</param>
    /// <param name="url">URL of the GeoJSON.</param>
    public static EChartMap FromUrl(string name, string url) => new(name, Url: url);

    /// <summary>Map with the GeoJSON inline.</summary>
    /// <param name="name">Name of the map in the options.</param>
    /// <param name="geoJson">GeoJSON text.</param>
    public static EChartMap FromGeoJson(string name, string geoJson) => new(name, GeoJson: geoJson);
}

/// <summary>ECharts drawing engine.</summary>
public enum EChartRenderer
{
    /// <summary>Canvas (default): the fastest with a lot of data.</summary>
    Canvas,

    /// <summary>SVG: less memory, sharp when zoomed, and with nodes in the DOM.</summary>
    Svg,
}
