using System.Text.Json;
using System.Text.Json.Nodes;
using Phydelta.Ph4Blazor.Charts;

namespace Phydelta.Ph4Blazor.Tests.Charts;

// EChart options (#34): serialization with the generated context (camelCase, no nulls, untyped JSON in Extra).
public class EChartOptionsTests
{
    private static JsonObject Parse(string json) => JsonNode.Parse(json)!.AsObject();

    [Fact]
    public void Typed_In_CamelCase_And_Without_Nulls()
    {
        var json = new EChartOptions
        {
            Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
            XAxis = [new() { Type = "category", Data = ["Ene", "Feb"], BoundaryGap = false }],
            YAxis = [new() { Type = "value", Min = 600 }],
            Series = [new() { Type = EChartSeriesType.Line, Name = "Ventas", Data = EChartData.From([1.5, 2]) }],
        }.ToJson();

        var o = Parse(json);
        Assert.Equal("axis", (string?)o["tooltip"]!["trigger"]);
        Assert.Equal("p4b:tooltip", (string?)o["tooltip"]!["formatter"]);
        Assert.Equal("category", (string?)o["xAxis"]![0]!["type"]);
        Assert.False((bool)o["xAxis"]![0]!["boundaryGap"]!);
        Assert.Equal(600, (int)o["yAxis"]![0]!["min"]!);
        Assert.Equal(1.5, (double)o["series"]![0]!["data"]![0]!);
        Assert.False(o.ContainsKey("legend"));
        Assert.False(o["series"]![0]!.AsObject().ContainsKey("stack"));
    }

    [Fact]
    public void Extra_Is_Written_In_The_Same_Object()
    {
        var json = new EChartOptions
        {
            XAxis = [new() { Type = "category", Extra = new() { ["axisLabel"] = new JsonObject { ["rotate"] = 45 } } }],
            Extra = new() { ["dataZoom"] = new JsonArray(new JsonObject { ["type"] = "inside" }) },
        }.ToJson();

        var o = Parse(json);
        Assert.Equal(45, (int)o["xAxis"]![0]!["axisLabel"]!["rotate"]!);
        Assert.Equal("inside", (string?)o["dataZoom"]![0]!["type"]);
        Assert.False(o.ContainsKey("extra"));
    }

    [Fact]
    public void FromJson_Keeps_The_Object()
    {
        var json = EChartOptions.FromJson("""
            {
              // comentario
              "series": [{ "type": "bar", "data": [1, 2], "itemStyle": { "color": "var(--p4b-theme-info, var(--bs-info))" } }],
            }
            """).ToJson();

        var o = Parse(json);
        Assert.Equal("bar", (string?)o["series"]![0]!["type"]);
        Assert.Equal("var(--p4b-theme-info, var(--bs-info))", (string?)o["series"]![0]!["itemStyle"]!["color"]);
    }

    [Fact]
    public void FromJson_Rejects_Anything_That_Is_Not_An_Object() =>
        Assert.Throws<ArgumentException>(() => EChartOptions.FromJson("[1, 2]"));

    [Fact]
    public void Nodes_And_Edges_Of_A_Graph()
    {
        var nodos = EChartData.From(new[]
        {
            new EChartGraphNode { Id = "a", Name = "A", Category = 1, Extra = new() { ["ruta"] = "/a.md" } },
        });
        var aristas = EChartData.From(new[] { new EChartGraphLink { Source = "a", Target = "b" } });

        Assert.Equal("""[{"id":"a","name":"A","category":1,"ruta":"/a.md"}]""", nodos.ToJsonString());
        Assert.Equal("""[{"source":"a","target":"b"}]""", aristas.ToJsonString());
    }

    [Fact]
    public void Elements_With_Name_And_Tuples()
    {
        Assert.Equal("""[{"name":"A","value":3}]""", EChartData.From(new[] { new EChartDataItem("A", 3) }).ToJsonString());
        Assert.Equal("[[1,2],[3,4]]", EChartData.From(new[] { new double[] { 1, 2 }, [3, 4] }).ToJsonString());
        Assert.Equal("[1,null]", EChartData.From(new double?[] { 1, null }).ToJsonString());
    }

    [Fact]
    public void Colors_And_Functions()
    {
        Assert.Equal("var(--p4b-theme-primary, var(--bs-primary))", ChartColors.Primary);
        Assert.Equal("rgba(var(--p4b-theme-info-rgb, var(--bs-info-rgb)), 0.5)", ChartColors.WithAlpha("info", 0.5));
        Assert.Equal("p4b:euros", ChartFunctions.Named("euros"));
        Assert.Equal(6, ChartColors.Palette.Count);
    }

    [Fact]
    public void FromObject_With_Generated_Metadata()
    {
        var o = EChartOptions.FromObject(JsonDocument.Parse("""{"a":1}""").RootElement, EChartsJsonContext.Default.JsonElement);
        Assert.Equal("""{"a":1}""", o.ToJson());
    }
}
