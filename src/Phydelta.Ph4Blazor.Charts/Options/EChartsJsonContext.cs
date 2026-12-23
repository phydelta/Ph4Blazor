using System.Text.Json;
using System.Text.Json.Serialization;

namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// <c>System.Text.Json</c> context generated at compile time for the chart options and events: without
/// reflection, safe with trimming and AOT. Names in <i>camelCase</i> and nulls omitted, as ECharts expects.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(EChartOptions))]
[JsonSerializable(typeof(List<EChartDataItem>))]
[JsonSerializable(typeof(List<EChartGraphNode>))]
[JsonSerializable(typeof(List<EChartGraphLink>))]
[JsonSerializable(typeof(EChartEventArgs))]
[JsonSerializable(typeof(EChartLegendSelectChangedEventArgs))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(System.Text.Json.Nodes.JsonNode))]
internal sealed partial class EChartsJsonContext : JsonSerializerContext;
