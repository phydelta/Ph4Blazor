using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// Options of an Apache ECharts chart (<see href="https://echarts.apache.org/en/option.html"/>): a typed model with
/// the <b>minimum</b> and the most common settings and, for everything else, untyped JSON (<see cref="Extra"/> on each object).
/// </summary>
/// <remarks>
/// <para>It is serialized with <c>System.Text.Json</c> and a generated context (<see cref="EChartsJsonContext"/>): it is safe with
/// trimming and AOT. Names are in <i>camelCase</i> (those of ECharts) and nulls are omitted.</para>
/// <para>Three ways to write the options, which can be combined:</para>
/// <list type="bullet">
/// <item>Typed: <c>new EChartOptions { XAxis = [new() { Type = "category", Data = months }], Series = [...] }</c>.</item>
/// <item>JSON for what is not typed, on any object: <c>Extra = new JsonObject { ["dataZoom"] = ... }</c>, or the whole
/// object with <see cref="FromJson(JsonObject)"/> / <see cref="FromJson(string)"/> (for example a <c>"""{ … }"""</c> literal
/// copied from the ECharts documentation).</item>
/// <item>An anonymous object with <see cref="FromObject(object)"/> (uses reflection: not safe with trimming).</item>
/// </list>
/// <para>Theme colors: <see cref="ChartColors"/> (<c>var(--…)</c> strings that the browser resolves with the active scheme).
/// Functions (formatters, positions): <see cref="ChartFunctions"/> (<c>p4b:…</c> strings).</para>
/// </remarks>
public sealed class EChartOptions
{
    /// <summary>Title (<c>title</c>).</summary>
    public EChartTitle? Title { get; set; }

    /// <summary>Tooltip (<c>tooltip</c>).</summary>
    public EChartTooltip? Tooltip { get; set; }

    /// <summary>Legend (<c>legend</c>).</summary>
    public EChartLegend? Legend { get; set; }

    /// <summary>Grid of the Cartesian axes (<c>grid</c>).</summary>
    public EChartGrid? Grid { get; set; }

    /// <summary>X axes (<c>xAxis</c>).</summary>
    public IList<EChartAxis>? XAxis { get; set; }

    /// <summary>Y axes (<c>yAxis</c>).</summary>
    public IList<EChartAxis>? YAxis { get; set; }

    /// <summary>Series (<c>series</c>).</summary>
    public IList<EChartSeries>? Series { get; set; }

    /// <summary>Color palette of the series (<c>color</c>). If no value, the theme's (<see cref="ChartColors.Palette"/>).</summary>
    public IList<string>? Color { get; set; }

    /// <summary>Animations (<c>animation</c>).</summary>
    public bool? Animation { get; set; }

    /// <summary>
    /// Remaining top-level options, untyped (<c>dataZoom</c>, <c>visualMap</c>, <c>radar</c>, <c>geo</c>,
    /// <c>dataset</c>…). Do not repeat a typed property here: it would appear twice.
    /// </summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }

    /// <summary>Options from a JSON object (all untyped, in <see cref="Extra"/>).</summary>
    public static EChartOptions FromJson(JsonObject json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return new EChartOptions { Extra = json };
    }

    /// <summary>Options from a JSON text (an object). Useful with <c>"""{ … }"""</c> literals.</summary>
    /// <exception cref="ArgumentException">If the text is not a JSON object.</exception>
    public static EChartOptions FromJson(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        return JsonNode.Parse(json, documentOptions: new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip }) is JsonObject objeto
            ? FromJson(objeto)
            : throw new ArgumentException("The options JSON must be an object.", nameof(json));
    }

    /// <summary>
    /// Options from any object (for example anonymous: <c>new { xAxis = new { type = "category" } }</c>),
    /// serialized with reflection in <i>camelCase</i>.
    /// </summary>
    /// <remarks>Uses reflection: with trimming/AOT the properties may disappear. In that case use the typed model,
    /// <see cref="FromJson(JsonObject)"/>, or <see cref="FromObject{T}(T, System.Text.Json.Serialization.Metadata.JsonTypeInfo{T})"/>.</remarks>
    [RequiresUnreferencedCode("Serializes with reflection. Use the typed model, FromJson or FromObject<T>(value, JsonTypeInfo<T>).")]
    [RequiresDynamicCode("Serializes with reflection. Use the typed model, FromJson or FromObject<T>(value, JsonTypeInfo<T>).")]
    public static EChartOptions FromObject(object value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var node = JsonSerializer.SerializeToNode(value, value.GetType(), ReflectionOptions);
        return node is JsonObject objeto
            ? FromJson(objeto)
            : throw new ArgumentException("The options must be an object.", nameof(value));
    }

    /// <summary>Options from an object with its metadata from a generated context (safe with trimming).</summary>
    public static EChartOptions FromObject<T>(T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        return JsonSerializer.SerializeToNode(value, typeInfo) is JsonObject objeto
            ? FromJson(objeto)
            : throw new ArgumentException("The options must be an object.", nameof(value));
    }

    /// <summary>JSON that ECharts receives (<c>setOption</c>).</summary>
    public string ToJson() => JsonSerializer.Serialize(this, EChartsJsonContext.Default.EChartOptions);

    private static readonly JsonSerializerOptions ReflectionOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}

/// <summary>Title (<c>title</c>).</summary>
public sealed class EChartTitle
{
    /// <summary>Main text.</summary>
    public string? Text { get; set; }

    /// <summary>Subtitle.</summary>
    public string? Subtext { get; set; }

    /// <summary>Horizontal position (<c>left</c>: <c>"center"</c>, <c>"10%"</c>, <c>"20"</c>…).</summary>
    public string? Left { get; set; }

    /// <summary>Vertical position (<c>top</c>).</summary>
    public string? Top { get; set; }

    /// <summary>Whether it is shown.</summary>
    public bool? Show { get; set; }

    /// <summary>Remaining untyped properties (<c>textStyle</c>…).</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Tooltip (<c>tooltip</c>).</summary>
public sealed class EChartTooltip
{
    /// <summary>Whether it is shown.</summary>
    public bool? Show { get; set; }

    /// <summary>What triggers it: <c>"item"</c>, <c>"axis"</c>, or <c>"none"</c>.</summary>
    public string? Trigger { get; set; }

    /// <summary>
    /// Format: an ECharts template (<c>"{b}: {c}"</c>) or a named function from <see cref="ChartFunctions"/>
    /// (<see cref="ChartFunctions.Tooltip"/>, the library's axis tooltip).
    /// </summary>
    public string? Formatter { get; set; }

    /// <summary>Position: <c>"top"</c>, <c>"inside"</c>… or <see cref="ChartFunctions.TooltipPosition"/>.</summary>
    public string? Position { get; set; }

    /// <summary>Remaining untyped properties (<c>axisPointer</c>, <c>valueFormatter</c>…).</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Legend (<c>legend</c>).</summary>
public sealed class EChartLegend
{
    /// <summary>Whether it is shown.</summary>
    public bool? Show { get; set; }

    /// <summary><c>"plain"</c> or <c>"scroll"</c>.</summary>
    public string? Type { get; set; }

    /// <summary>Names shown (if no value, those of the series or categories).</summary>
    public IList<string>? Data { get; set; }

    /// <summary><c>"horizontal"</c> or <c>"vertical"</c>.</summary>
    public string? Orient { get; set; }

    /// <summary>Position (<c>left</c>).</summary>
    public string? Left { get; set; }

    /// <summary>Position (<c>right</c>).</summary>
    public string? Right { get; set; }

    /// <summary>Position (<c>top</c>).</summary>
    public string? Top { get; set; }

    /// <summary>Position (<c>bottom</c>).</summary>
    public string? Bottom { get; set; }

    /// <summary>Remaining untyped properties (<c>selected</c>, <c>icon</c>, <c>textStyle</c>…).</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Grid (<c>grid</c>).</summary>
public sealed class EChartGrid
{
    /// <summary>Left margin (<c>"10%"</c>, <c>"40"</c>…).</summary>
    public string? Left { get; set; }

    /// <summary>Right margin.</summary>
    public string? Right { get; set; }

    /// <summary>Top margin.</summary>
    public string? Top { get; set; }

    /// <summary>Bottom margin.</summary>
    public string? Bottom { get; set; }

    /// <summary>Whether the margins include the axis labels.</summary>
    public bool? ContainLabel { get; set; }

    /// <summary>Remaining untyped properties.</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Cartesian axis (<c>xAxis</c>/<c>yAxis</c>).</summary>
public sealed class EChartAxis
{
    /// <summary><c>"category"</c>, <c>"value"</c>, <c>"time"</c>, or <c>"log"</c>.</summary>
    public string? Type { get; set; }

    /// <summary>Axis name.</summary>
    public string? Name { get; set; }

    /// <summary>Categories (<c>category</c> axes).</summary>
    public IList<string>? Data { get; set; }

    /// <summary>Minimum: a number or <c>"dataMin"</c>.</summary>
    public JsonNode? Min { get; set; }

    /// <summary>Maximum: a number or <c>"dataMax"</c>.</summary>
    public JsonNode? Max { get; set; }

    /// <summary>Gap on the sides: <see langword="true"/>/<see langword="false"/> or <c>["0%", "10%"]</c>.</summary>
    public JsonNode? BoundaryGap { get; set; }

    /// <summary>Whether it is shown.</summary>
    public bool? Show { get; set; }

    /// <summary><c>"top"</c>/<c>"bottom"</c> or <c>"left"</c>/<c>"right"</c>.</summary>
    public string? Position { get; set; }

    /// <summary>Inverts the axis.</summary>
    public bool? Inverse { get; set; }

    /// <summary>On value axes, does not force the zero to be included.</summary>
    public bool? Scale { get; set; }

    /// <summary>Grid it belongs to.</summary>
    public int? GridIndex { get; set; }

    /// <summary>Remaining untyped properties (<c>axisLabel</c>, <c>splitLine</c>, <c>axisPointer</c>…).</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Series (<c>series[i]</c>). Types in <see cref="EChartSeriesType"/>.</summary>
public sealed class EChartSeries
{
    /// <summary>Identifier: with it, an incremental update replaces this series even if the order changes.</summary>
    public string? Id { get; set; }

    /// <summary>Type (<see cref="EChartSeriesType"/>): <c>"line"</c>, <c>"bar"</c>, <c>"pie"</c>, <c>"graph"</c>…</summary>
    public string? Type { get; set; }

    /// <summary>Name (legend and tooltip).</summary>
    public string? Name { get; set; }

    /// <summary>
    /// Data: a JSON array (<c>new JsonArray(120, 200, 150)</c>) or what <see cref="EChartData"/> returns
    /// (<c>EChartData.From(values)</c>, graph nodes…).
    /// </summary>
    public JsonNode? Data { get; set; }

    /// <summary>Stacks the series with the same value.</summary>
    public string? Stack { get; set; }

    /// <summary>Smoothed line.</summary>
    public bool? Smooth { get; set; }

    /// <summary>Symbol of the points (<c>"circle"</c>, <c>"none"</c>…).</summary>
    public string? Symbol { get; set; }

    /// <summary>Size of the symbol.</summary>
    public JsonNode? SymbolSize { get; set; }

    /// <summary>Whether the symbols are shown.</summary>
    public bool? ShowSymbol { get; set; }

    /// <summary>Index of the X axis.</summary>
    public int? XAxisIndex { get; set; }

    /// <summary>Index of the Y axis.</summary>
    public int? YAxisIndex { get; set; }

    /// <summary>Radius (pie, gauge): <c>"50%"</c> or <c>["40%", "70%"]</c>.</summary>
    public JsonNode? Radius { get; set; }

    /// <summary>Center (pie, gauge, graph): <c>["50%", "50%"]</c>.</summary>
    public JsonNode? Center { get; set; }

    /// <summary>Style of the items (<c>itemStyle</c>).</summary>
    public JsonObject? ItemStyle { get; set; }

    /// <summary>Style of the line (<c>lineStyle</c>).</summary>
    public JsonObject? LineStyle { get; set; }

    /// <summary>Area under the line (<c>areaStyle</c>).</summary>
    public JsonObject? AreaStyle { get; set; }

    /// <summary>Labels (<c>label</c>).</summary>
    public JsonObject? Label { get; set; }

    /// <summary>
    /// Highlight (<c>emphasis</c>). In a graph, <c>{ "focus": "adjacency" }</c> highlights the neighbors when the pointer hovers.
    /// </summary>
    public JsonObject? Emphasis { get; set; }

    /// <summary>Graph: layout (<c>"force"</c>, <c>"circular"</c>, or <c>"none"</c>).</summary>
    public string? Layout { get; set; }

    /// <summary>Graph, map, tree: zoom and pan (<see langword="true"/>, <c>"scale"</c>, or <c>"move"</c>).</summary>
    public JsonNode? Roam { get; set; }

    /// <summary>Graph: whether the nodes can be dragged.</summary>
    public bool? Draggable { get; set; }

    /// <summary>Graph: options of the force layout (<c>repulsion</c>, <c>edgeLength</c>, <c>gravity</c>…).</summary>
    public JsonObject? Force { get; set; }

    /// <summary>Graph: categories of the nodes (with a legend, they filter).</summary>
    public IList<EChartGraphCategory>? Categories { get; set; }

    /// <summary>Graph: edges (<see cref="EChartData.From(IEnumerable{EChartGraphLink})"/>).</summary>
    public JsonNode? Links { get; set; }

    /// <summary>Graph: symbols at the edge ends (<c>["none", "arrow"]</c> for directed edges).</summary>
    public IList<string>? EdgeSymbol { get; set; }

    /// <summary>Remaining untyped properties (<c>markLine</c>, <c>encode</c>, <c>progress</c>, <c>detail</c>…).</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>ECharts series types (values of <see cref="EChartSeries.Type"/>).</summary>
public static class EChartSeriesType
{
    /// <summary>Lines.</summary>
    public const string Line = "line";

    /// <summary>Bars.</summary>
    public const string Bar = "bar";

    /// <summary>Pie or ring.</summary>
    public const string Pie = "pie";

    /// <summary>Scatter.</summary>
    public const string Scatter = "scatter";

    /// <summary>Radar.</summary>
    public const string Radar = "radar";

    /// <summary>Gauge (speedometer).</summary>
    public const string Gauge = "gauge";

    /// <summary>Heatmap.</summary>
    public const string Heatmap = "heatmap";

    /// <summary>Candlesticks (stock).</summary>
    public const string Candlestick = "candlestick";

    /// <summary>Map (registered GeoJSON, see <see cref="EChartMap"/>).</summary>
    public const string Map = "map";

    /// <summary>Graph of nodes and edges.</summary>
    public const string Graph = "graph";
}

/// <summary>Category of the nodes of a graph.</summary>
public sealed class EChartGraphCategory
{
    /// <summary>Name (the legend's).</summary>
    public string? Name { get; set; }

    /// <summary>Symbol of the nodes of the category.</summary>
    public string? Symbol { get; set; }

    /// <summary>Style of the nodes of the category (<c>{ "color": … }</c>).</summary>
    public JsonObject? ItemStyle { get; set; }

    /// <summary>Remaining untyped properties.</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Node of a graph (<c>series-graph.data[i]</c>).</summary>
public sealed class EChartGraphNode
{
    /// <summary>Identifier (the edges use it as <c>source</c>/<c>target</c>).</summary>
    public string? Id { get; set; }

    /// <summary>Name (label and tooltip).</summary>
    public string? Name { get; set; }

    /// <summary>Value.</summary>
    public double? Value { get; set; }

    /// <summary>Index of the category in <see cref="EChartSeries.Categories"/>.</summary>
    public int? Category { get; set; }

    /// <summary>Size of the symbol.</summary>
    public double? SymbolSize { get; set; }

    /// <summary>Initial X position.</summary>
    public double? X { get; set; }

    /// <summary>Initial Y position.</summary>
    public double? Y { get; set; }

    /// <summary>Fixes the node at its position (force layout).</summary>
    public bool? Fixed { get; set; }

    /// <summary>Own data: returned in <see cref="EChartEventArgs.Data"/> when the node is clicked.</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Edge of a graph (<c>series-graph.links[i]</c>).</summary>
public sealed class EChartGraphLink
{
    /// <summary>Id (or index, as text) of the source node.</summary>
    public string? Source { get; set; }

    /// <summary>Id (or index, as text) of the target node.</summary>
    public string? Target { get; set; }

    /// <summary>Value (length or weight).</summary>
    public double? Value { get; set; }

    /// <summary>Remaining untyped properties (<c>lineStyle</c>, <c>label</c>…).</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Named data item (pie, funnel, map: <c>{ name, value }</c>).</summary>
public sealed class EChartDataItem
{
    /// <summary>Creates an empty item.</summary>
    public EChartDataItem()
    {
    }

    /// <summary>Creates an item with a name and a value.</summary>
    public EChartDataItem(string name, double? value)
    {
        Name = name;
        Value = value;
    }

    /// <summary>Name.</summary>
    public string? Name { get; set; }

    /// <summary>Value.</summary>
    public double? Value { get; set; }

    /// <summary>Own style of the item (<c>itemStyle</c>).</summary>
    public JsonObject? ItemStyle { get; set; }

    /// <summary>Remaining untyped properties.</summary>
    [JsonIgnore]
    public JsonObject? Extra { get; set; }

    // The System.Text.Json generator writes a JsonObject of [JsonExtensionData] as a nested object: it is exposed as
    // a dictionary of JsonElement, which is flattened.
    [JsonExtensionData, JsonInclude]
    internal Dictionary<string, JsonElement>? ExtensionData
    {
        get => JsonExtra.ToElements(Extra);
        set => Extra = JsonExtra.FromElements(value);
    }
}

/// <summary>Helpers to build <see cref="EChartSeries.Data"/> and <see cref="EChartSeries.Links"/> without reflection.</summary>
public static class EChartData
{
    /// <summary>Array of numbers.</summary>
    public static JsonArray From(IEnumerable<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return [.. values.Select(v => (JsonNode)v)];
    }

    /// <summary>Array of numbers with gaps (<see langword="null"/>: no data).</summary>
    public static JsonArray From(IEnumerable<double?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return [.. values.Select(v => v is { } d ? (JsonNode)d : null)];
    }

    /// <summary>Array of pairs or tuples of numbers (<c>[[x, y], …]</c>: scatter, candlesticks, heatmap).</summary>
    public static JsonArray From(IEnumerable<IEnumerable<double>> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return [.. rows.Select(r => (JsonNode)From(r))];
    }

    /// <summary>Named items (<c>{ name, value }</c>).</summary>
    public static JsonNode From(IEnumerable<EChartDataItem> items) =>
        JsonSerializer.SerializeToNode([.. items], EChartsJsonContext.Default.ListEChartDataItem)!;

    /// <summary>Nodes of a graph.</summary>
    public static JsonNode From(IEnumerable<EChartGraphNode> nodes) =>
        JsonSerializer.SerializeToNode([.. nodes], EChartsJsonContext.Default.ListEChartGraphNode)!;

    /// <summary>Edges of a graph.</summary>
    public static JsonNode From(IEnumerable<EChartGraphLink> links) =>
        JsonSerializer.SerializeToNode([.. links], EChartsJsonContext.Default.ListEChartGraphLink)!;
}

/// <summary>Conversion between <c>Extra</c> (<see cref="JsonObject"/>) and the extension data that the context serializes.</summary>
internal static class JsonExtra
{
    public static Dictionary<string, JsonElement>? ToElements(JsonObject? extra) =>
        extra is null || extra.Count == 0
            ? null
            : extra.ToDictionary(p => p.Key, p => JsonSerializer.SerializeToElement(p.Value, EChartsJsonContext.Default.JsonNode));

    public static JsonObject? FromElements(Dictionary<string, JsonElement>? elements)
    {
        if (elements is null)
        {
            return null;
        }

        var extra = new JsonObject();
        foreach (var (key, value) in elements)
        {
            extra[key] = JsonSerializer.SerializeToNode(value, EChartsJsonContext.Default.JsonElement);
        }

        return extra;
    }
}
