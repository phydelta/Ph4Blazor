using System.Globalization;
using System.Text.Json.Nodes;
using Phydelta.Ph4Blazor.Charts;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards;

/// <summary>
/// Common pieces of the dashboard charts (#39). The colors of axes, grid and tooltip are set by the theme in
/// <c>EChart</c>; only what is specific to each chart goes here.
/// </summary>
internal static class GraficosDeLosDashboards
{
    /// <summary>Axis tooltip (lines and bars).</summary>
    public static EChartTooltip TooltipDeEje(string puntero = "line") => new()
    {
        Trigger = "axis",
        Formatter = ChartFunctions.Tooltip,
        Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = puntero } },
    };

    /// <summary>Item tooltip (pies and rings).</summary>
    public static EChartTooltip TooltipDeElemento() => new() { Trigger = "item", Formatter = ChartFunctions.TooltipItem };

    /// <summary>Category axis.</summary>
    public static EChartAxis EjeDeCategorias(IEnumerable<string> datos, bool boundaryGap = true, bool mostrar = true) => new()
    {
        Type = "category",
        Data = [.. datos],
        BoundaryGap = boundaryGap,
        Show = mostrar,
        Extra = new()
        {
            ["axisTick"] = new JsonObject { ["show"] = false },
            ["axisLine"] = new JsonObject { ["show"] = false },
        },
    };

    /// <summary>Value axis; <paramref name="formato"/> is a function of <see cref="ChartFunctions"/>.</summary>
    public static EChartAxis EjeDeValores(bool mostrar = true, string? formato = ChartFunctions.Thousands) => new()
    {
        Type = "value",
        Show = mostrar,
        Extra = formato is null ? null : new() { ["axisLabel"] = new JsonObject { ["formatter"] = formato } },
    };

    /// <summary>Grid with small margins and the labels inside.</summary>
    public static EChartGrid Rejilla(string arriba = "8%", string abajo = "3%") =>
        new() { Left = "2%", Right = "2%", Top = arriba, Bottom = abajo, ContainLabel = true };

    /// <summary>Smooth line of the theme color <paramref name="tono"/> (<c>primary</c>, <c>info</c>…), with an optional area.</summary>
    public static EChartSeries Linea(string nombre, IEnumerable<double> datos, string tono, bool area = false, bool discontinua = false)
    {
        var color = ChartColors.Theme(tono);
        return new()
        {
            Name = nombre,
            Type = EChartSeriesType.Line,
            Data = EChartData.From(datos),
            Smooth = true,
            ShowSymbol = false,
            LineStyle = new() { ["color"] = color, ["width"] = 3, ["type"] = discontinua ? "dashed" : "solid" },
            ItemStyle = new() { ["color"] = color },
            AreaStyle = area ? new() { ["color"] = ChartColors.WithAlpha(tono, 0.15) } : null,
        };
    }

    /// <summary>Bars of the given color with rounded top corners.</summary>
    public static EChartSeries Barras(string nombre, IEnumerable<double> datos, string color, string? pila = null, string? ancho = "40%") => new()
    {
        Name = nombre,
        Type = EChartSeriesType.Bar,
        Data = EChartData.From(datos),
        Stack = pila,
        ItemStyle = new() { ["color"] = color, ["borderRadius"] = new JsonArray(4, 4, 0, 0) },
        Extra = ancho is null ? null : new() { ["barWidth"] = ancho },
    };

    /// <summary>Ring with a central hole and the given items (name already translated, value and color).</summary>
    public static EChartOptions Anillo(string nombre, IEnumerable<(string Nombre, double Valor, string Color)> elementos, string radioInterior = "65%") => new()
    {
        Tooltip = TooltipDeElemento(),
        Series =
        [
            new()
            {
                Name = nombre,
                Type = EChartSeriesType.Pie,
                Radius = new JsonArray(radioInterior, "90%"),
                Label = new() { ["show"] = false },
                ItemStyle = new() { ["borderColor"] = ChartColors.BodyHighlightBg, ["borderWidth"] = 2 },
                Data = EChartData.From(elementos.Select(e => new EChartDataItem(e.Nombre, e.Valor)
                {
                    ItemStyle = new() { ["color"] = e.Color },
                })),
            },
        ],
    };

    /// <summary>Abbreviated names of the last 7 days (today the last) in <paramref name="cultura"/>.</summary>
    public static string[] UltimosSieteDias(CultureInfo cultura)
    {
        var hoy = DateTime.Today;
        return [.. Enumerable.Range(0, 7).Select(i => cultura.DateTimeFormat.GetAbbreviatedDayName(hoy.AddDays(i - 6).DayOfWeek))];
    }

    /// <summary>Abbreviated names of the last 12 months (this one the last) in <paramref name="cultura"/>.</summary>
    public static string[] UltimosDoceMeses(CultureInfo cultura)
    {
        var hoy = DateTime.Today;
        return [.. Enumerable.Range(0, 12).Select(i => cultura.DateTimeFormat.GetAbbreviatedMonthName(hoy.AddMonths(i - 11).Month))];
    }
}
