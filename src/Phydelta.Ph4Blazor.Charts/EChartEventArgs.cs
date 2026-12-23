using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// Mouse event of a chart (<c>click</c> and those of <see cref="EChart.Events"/>): the data of the element on
/// which it occurred (<see href="https://echarts.apache.org/en/api.html#events.Mouse%20events"/>).
/// </summary>
/// <remarks>
/// Events that are not mouse events (<c>datazoom</c>, <c>legendselected</c>…) carry their own fields: read them from
/// <see cref="Raw"/>.
/// </remarks>
public sealed class EChartEventArgs
{
    /// <summary>Name of the ECharts event (<c>click</c>, <c>dblclick</c>, <c>datazoom</c>…).</summary>
    [JsonIgnore]
    public string EventName { get; internal set; } = "";

    /// <summary>Component type: <c>series</c>, <c>markPoint</c>, <c>xAxis</c>…</summary>
    public string? ComponentType { get; init; }

    /// <summary>Subtype: the series type (<c>line</c>, <c>graph</c>…).</summary>
    public string? ComponentSubType { get; init; }

    /// <summary>Index of the component.</summary>
    public int? ComponentIndex { get; init; }

    /// <summary>Type of the series.</summary>
    public string? SeriesType { get; init; }

    /// <summary>Index of the series.</summary>
    public int? SeriesIndex { get; init; }

    /// <summary>Id of the series.</summary>
    public string? SeriesId { get; init; }

    /// <summary>Name of the series.</summary>
    public string? SeriesName { get; init; }

    /// <summary>Name of the data item (the category, the node name…).</summary>
    public string? Name { get; init; }

    /// <summary>Index of the data item.</summary>
    public int? DataIndex { get; init; }

    /// <summary>In a graph, <c>node</c> or <c>edge</c>.</summary>
    public string? DataType { get; init; }

    /// <summary>The data as it was passed in the options (in a graph, the node with its own data).</summary>
    public JsonElement? Data { get; init; }

    /// <summary>Value of the data item.</summary>
    public JsonElement? Value { get; init; }

    /// <summary>Color of the element (a text or a gradient).</summary>
    public JsonElement? Color { get; init; }

    /// <summary>Everything ECharts sent (without functions or the browser event).</summary>
    [JsonIgnore]
    public JsonElement Raw { get; internal set; }

    /// <summary>
    /// Property <c>id</c> of <see cref="Data"/> as text (the id of the node or edge in a graph), or
    /// <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    public string? DataId =>
        Data is { ValueKind: JsonValueKind.Object } data && data.TryGetProperty("id", out var id)
            ? id.ValueKind == JsonValueKind.String ? id.GetString() : id.GetRawText()
            : null;

    /// <summary>Deserializes <see cref="Data"/> to a custom type with its generated metadata (safe with trimming).</summary>
    public T? GetData<T>(JsonTypeInfo<T> typeInfo)
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        return Data is { } data ? data.Deserialize(typeInfo) : default;
    }

    internal static EChartEventArgs Parse(string eventName, string? json)
    {
        using var document = JsonDocument.Parse(string.IsNullOrEmpty(json) ? "{}" : json);
        var root = document.RootElement.Clone();
        EChartEventArgs? args = null;
        if (root.ValueKind == JsonValueKind.Object)
        {
            try
            {
                args = root.Deserialize(EChartsJsonContext.Default.EChartEventArgs);
            }
            catch (JsonException)
            {
                // An event with fields of another type (for example a numeric name): only Raw is left.
            }
        }

        args ??= new EChartEventArgs();
        args.EventName = eventName;
        args.Raw = root;
        return args;
    }
}

/// <summary>Legend selection change (<c>legendselectchanged</c>): the series or category clicked and the state of all of them.</summary>
public sealed class EChartLegendSelectChangedEventArgs
{
    /// <summary>Name of the legend item that was clicked.</summary>
    public string? Name { get; init; }

    /// <summary>State of each legend item (<see langword="true"/>: visible).</summary>
    public IReadOnlyDictionary<string, bool> Selected { get; init; } = new Dictionary<string, bool>();

    internal static EChartLegendSelectChangedEventArgs Parse(string? json) =>
        string.IsNullOrEmpty(json)
            ? new()
            : JsonSerializer.Deserialize(json, EChartsJsonContext.Default.EChartLegendSelectChangedEventArgs) ?? new();
}
