using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Charts;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Graficos;

// Options of the bar-charts.pug examples. The series colors of the tooltip, the axes and the grid are set by the theme
// of the component: only what is specific to each example goes here. The texts come from T (page resources), so the
// options are built in OnInitialized, per language.
public partial class Barras
{
    private static readonly string[] LetrasDegradado = [.. Enumerable.Range('A', 20).Select(c => ((char)c).ToString())];

    private static readonly double[] Mensuales = [1020, 1160, 1300, 958, 1240, 1020, 1409, 1200, 1051, 1120, 1240, 1054];

    private string[] Meses => [.. Enumerable.Range(1, 12).Select(m => T[$"Mes{m}"])];

    private string[] Dias => [.. Enumerable.Range(1, 7).Select(d => T[$"Dia{d}"])];

    private EChartOptions _basica = default!;
    private EChartOptions _horizontal = default!;
    private EChartOptions _negativos = default!;
    private EChartOptions _series = default!;
    private EChartOptions _apiladas = default!;
    private EChartOptions _horizontalesApiladas = default!;
    private EChartOptions _degradado = default!;
    private EChartOptions _mixto = default!;
    private EChartOptions _cascada = default!;
    private EChartOptions _lineaDeTiempo = default!;
    private EChartOptions _carrera = default!;

    // Bar race: every 3 s the values grow and ECharts re-sorts the bars (realtimeSort).
    private readonly Random _azar = new(2024);
    private double[] _valoresCarrera = [];
    private EChart? _graficoCarrera;
    private EChart? _graficoDegradado;
    private PeriodicTimer? _temporizador;
    private Task? _bucle;

    protected override void OnInitialized()
    {
        _basica = Basica();
        _horizontal = Horizontal();
        _negativos = Negativos();
        _series = VariasSeries();
        _apiladas = Apiladas();
        _horizontalesApiladas = HorizontalesApiladas();
        _degradado = Degradado();
        _mixto = Mixto();
        _cascada = Cascada();
        _lineaDeTiempo = LineaDeTiempo();
        _valoresCarrera = [.. Enumerable.Range(0, 7).Select(_ => (double)_azar.Next(0, 201))];
        _carrera = Carrera(_valoresCarrera);
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            _temporizador = new PeriodicTimer(TimeSpan.FromSeconds(3));
            _bucle = AnimarAsync(_temporizador);
        }
    }

    private async Task AnimarAsync(PeriodicTimer temporizador)
    {
        try
        {
            // The first step, as soon as there is a chart (the original's setTimeout(run, 0)); after that, every 3 s.
            do
            {
                _valoresCarrera = [.. _valoresCarrera.Select(v => v + (_azar.NextDouble() > 0.9 ? _azar.Next(0, 2001) : _azar.Next(0, 201)))];
                var datos = EChartData.From(_valoresCarrera);
                await InvokeAsync(async () =>
                {
                    if (_graficoCarrera is not null)
                    {
                        await _graficoCarrera.SetOptionAsync(new EChartOptions { Series = [new() { Id = "carrera", Data = datos }] });
                    }
                });
            }
            while (await temporizador.WaitForNextTickAsync());
        }
        catch (JSDisconnectedException)
        {
            // The circuit was closed: there is no chart to update.
        }
        catch (ObjectDisposedException)
        {
            // The page is being disposed.
        }
    }

    public async ValueTask DisposeAsync()
    {
        _temporizador?.Dispose();
        if (_bucle is not null)
        {
            await _bucle;
        }
    }

    // Gradient bars: clicking a bar zooms to the 3 bars on each side (the original's chart.on('click')).
    private async Task AcercarAsync(EChartEventArgs e)
    {
        if (_graficoDegradado is null || e.DataIndex is not int indice)
        {
            return;
        }

        const int Ventana = 6;
        await _graficoDegradado.DispatchActionAsync(new JsonObject
        {
            ["type"] = "dataZoom",
            ["startValue"] = LetrasDegradado[Math.Max(indice - (Ventana / 2), 0)],
            ["endValue"] = LetrasDegradado[Math.Min(indice + (Ventana / 2), LetrasDegradado.Length - 1)],
        });
    }

    // --- Common pieces ---

    private static EChartTooltip TooltipDeEje(string puntero = "none", bool posicion = false) => new()
    {
        Trigger = "axis",
        Formatter = ChartFunctions.Tooltip,
        Position = posicion ? ChartFunctions.TooltipPosition : null,
        Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = puntero } },
    };

    private static JsonObject Etiquetas() => new() { ["formatter"] = ChartFunctions.Abbreviate3 };

    private static JsonObject LineasContinuas(bool mostrar = true) =>
        new() { ["show"] = mostrar, ["lineStyle"] = new JsonObject { ["type"] = "solid" } };

    private static JsonObject Barra(string color, bool horizontal = false) => new()
    {
        ["color"] = color,
        ["borderRadius"] = horizontal ? new JsonArray(0, 3, 3, 0) : new JsonArray(3, 3, 0, 0),
    };

    // Text of a JSON string (with quotes and escapes), to embed it in the JSON of the examples.
    private static string Json(string texto) => JsonSerializer.Serialize(texto);

    // --- Examples ---

    private EChartOptions Basica() => new()
    {
        Tooltip = TooltipDeEje(),
        XAxis = [new() { Type = "category", Data = Meses, Extra = new() { ["axisLabel"] = Etiquetas() } }],
        YAxis = [new() { Type = "value", Min = 600, BoundaryGap = true, Extra = new() { ["splitLine"] = LineasContinuas() } }],
        Series = [new() { Type = EChartSeriesType.Bar, Name = "Total", Data = EChartData.From(Mensuales), ItemStyle = Barra(ChartColors.Primary) }],
        Grid = new() { Right = "3%", Left = "10%", Bottom = "10%", Top = "5%" },
    };

    private EChartOptions Horizontal() => new()
    {
        Tooltip = TooltipDeEje(),
        XAxis =
        [
            new()
            {
                Type = "value",
                Min = 600,
                BoundaryGap = false,
                Extra = new()
                {
                    ["axisLine"] = new JsonObject { ["show"] = true },
                    ["axisTick"] = new JsonObject { ["show"] = true },
                    ["axisLabel"] = new JsonObject { ["margin"] = 8 },
                    ["splitLine"] = new JsonObject { ["show"] = false },
                },
            },
        ],
        YAxis = [new() { Type = "category", Data = Meses, BoundaryGap = true, Extra = new() { ["axisLabel"] = Etiquetas(), ["splitLine"] = LineasContinuas() } }],
        Series = [new() { Type = EChartSeriesType.Bar, Name = "Total", Data = EChartData.From(Mensuales), ItemStyle = Barra(ChartColors.Primary, horizontal: true) }],
        Grid = new() { Right = "3%", Left = "10%", Bottom = "10%", Top = "0%" },
    };

    private EChartOptions Negativos() => new()
    {
        Tooltip = TooltipDeEje(puntero: "shadow"),
        XAxis = [new() { Type = "value", Position = "top" }],
        YAxis =
        [
            new()
            {
                Type = "category",
                Data = [T["Numero10"], T["Numero9"], T["Numero8"], T["Numero7"], T["Numero6"], T["Numero5"], T["Numero4"], T["Numero3"], T["Numero2"], T["Numero1"]],
                Extra = new()
                {
                    ["axisLine"] = new JsonObject { ["show"] = false },
                    ["axisLabel"] = new JsonObject { ["show"] = false },
                },
            },
        ],
        Series =
        [
            new()
            {
                Name = T["Coste"],
                Type = EChartSeriesType.Bar,
                Stack = "total",
                Label = new() { ["show"] = true, ["formatter"] = "{b}", ["color"] = "#fff" },
                ItemStyle = new() { ["color"] = ChartColors.Primary },
                Data = EChartData.From([-0.15, -0.45, 0.3, 0.55, -0.23, 0.09, -0.56, 0.47, -0.36, 0.32]),
            },
        ],
        Grid = new() { Top = "5", Bottom = "5", Left = "5", Right = "5" },
    };

    private EChartOptions VariasSeries() => new()
    {
        Color = [ChartColors.Primary, ChartColors.Info],
        Tooltip = TooltipDeEje(puntero: "shadow"),
        // The original shows "131,7k" with a function; here, the number with thousands separators.
        XAxis = [new() { Type = "value", Extra = new() { ["axisLabel"] = new JsonObject { ["formatter"] = ChartFunctions.Thousands }, ["axisLine"] = new JsonObject { ["show"] = true } } }],
        YAxis = [new() { Type = "category", Data = [T["PaisBrasil"], T["PaisIndonesia"], T["PaisEEUU"], T["PaisIndia"], T["PaisChina"]] }],
        Series =
        [
            new() { Name = "2011", Type = EChartSeriesType.Bar, Data = EChartData.From([131744, 104970, 29034, 235481, 132541]), ItemStyle = new() { ["borderRadius"] = new JsonArray(0, 3, 3, 0) } },
            new() { Name = "2012", Type = EChartSeriesType.Bar, Data = EChartData.From([134141, 121594, 31000, 141201, 124115]), ItemStyle = new() { ["borderRadius"] = new JsonArray(0, 3, 3, 0) } },
        ],
        Grid = new() { Right = "15", Left = "12%", Bottom = "10%", Top = "5", ContainLabel = true },
    };

    private EChartOptions Apiladas()
    {
        // Random data from the original, with a fixed seed so that it is always the same.
        var azar = new Random(10);
        string[] clases = [.. Enumerable.Range(1, 10).Select(i => T["Clase", i])];
        var datos = new double[4][];
        for (var s = 0; s < 4; s++)
        {
            datos[s] = new double[10];
        }

        for (var i = 0; i < 10; i++)
        {
            datos[0][i] = Math.Round(azar.NextDouble() * 2, 2);
            datos[1][i] = Math.Round(azar.NextDouble() * 5, 2);
            datos[2][i] = Math.Round(azar.NextDouble() + 0.3, 2);
            datos[3][i] = -Math.Round(azar.NextDouble(), 2);
        }

        string[] nombres = [.. Enumerable.Range(1, 4).Select(i => T["Barra", i])];
        string[] pilas = ["una", "una", "dos", "dos"];
        var resalte = new JsonObject
        {
            ["itemStyle"] = new JsonObject { ["shadowBlur"] = 10, ["shadowColor"] = ChartColors.WithAlpha("emphasis-color", 0.3) },
        };

        return new()
        {
            Color = [ChartColors.Primary, ChartColors.Info, ChartColors.Warning, ChartColors.Danger],
            Legend = new() { Data = nombres, Left = "0", Top = "0" },
            Tooltip = new() { Trigger = "item", Formatter = ChartFunctions.TooltipItem },
            XAxis = [new() { Type = "category", Data = clases, Extra = new() { ["axisLine"] = new JsonObject { ["lineStyle"] = new JsonObject { ["color"] = ChartColors.QuaternaryColor } } } }],
            YAxis = [new() { Type = "value", Extra = new() { ["splitLine"] = LineasContinuas() } }],
            Series =
            [
                .. nombres.Select((n, s) => new EChartSeries
                {
                    Name = n,
                    Type = EChartSeriesType.Bar,
                    Stack = pilas[s],
                    Emphasis = (JsonObject)resalte.DeepClone(),
                    Data = EChartData.From(datos[s]),
                }),
            ],
            Grid = new() { Top = "10%", Bottom = "10", Left = "5", Right = "7", ContainLabel = true },
            Extra = new()
            {
                // Buttons to switch from stacked to grouped.
                ["toolbox"] = new JsonObject
                {
                    ["feature"] = new JsonObject { ["magicType"] = new JsonObject { ["type"] = new JsonArray("stack", "tiled") } },
                    ["iconStyle"] = new JsonObject { ["borderWidth"] = 1 },
                },
            },
        };
    }

    private EChartOptions HorizontalesApiladas()
    {
        (string Nombre, bool TextoBlanco, double[] Datos)[] canales =
        [
            (T["CanalDirecto"], true, [400, 241, 451, 150, 321, 330, 142]),
            (T["CanalCorreo"], false, [250, 200, 222, 240, 230, 230, 211]),
            (T["CanalAfiliados"], true, [190, 182, 170, 195, 260, 333, 124]),
            (T["CanalVideo"], true, [150, 212, 201, 154, 190, 330, 410]),
            (T["CanalBuscadores"], false, [1000, 900, 700, 1100, 1200, 1300, 1350]),
        ];

        return new()
        {
            Color = [ChartColors.Info, ChartColors.Danger, ChartColors.Warning, ChartColors.Success, ChartColors.Primary],
            Tooltip = TooltipDeEje(puntero: "shadow", posicion: true),
            Legend = new() { Data = [.. canales.Select(c => c.Nombre)], Left = "0", Top = "0" },
            XAxis = [new() { Type = "value", Extra = new() { ["axisLine"] = new JsonObject { ["show"] = true }, ["splitLine"] = LineasContinuas() } }],
            YAxis = [new() { Type = "category", Data = Dias, Extra = new() { ["axisLabel"] = Etiquetas() } }],
            Series =
            [
                .. canales.Select(c => new EChartSeries
                {
                    Name = c.Nombre,
                    Type = EChartSeriesType.Bar,
                    Stack = "total",
                    Label = c.TextoBlanco ? new() { ["show"] = true, ["color"] = "#fff" } : new() { ["show"] = true },
                    Emphasis = new() { ["focus"] = "series" },
                    Data = EChartData.From(c.Datos),
                }),
            ],
            Grid = new() { Right = "15", Left = "5", Bottom = "5", Top = "15%", ContainLabel = true },
            Extra = new()
            {
                ["toolbox"] = new JsonObject
                {
                    ["feature"] = new JsonObject { ["magicType"] = new JsonObject { ["type"] = new JsonArray("stack", "tiled") } },
                    ["right"] = 0,
                },
            },
        };
    }

    private static EChartOptions Carrera(double[] valores) => new()
    {
        XAxis = [new() { Type = "value", Max = "dataMax", Extra = new() { ["splitLine"] = LineasContinuas() } }],
        YAxis =
        [
            new()
            {
                Type = "category",
                Data = ["A", "B", "C", "D", "E", "F", "G"],
                Inverse = true,
                Max = 4, // only the 5 largest bars
                Extra = new() { ["axisLine"] = new JsonObject { ["show"] = true }, ["animationDuration"] = 300, ["animationDurationUpdate"] = 300 },
            },
        ],
        Series =
        [
            new()
            {
                Id = "carrera",
                Name = "X",
                Type = EChartSeriesType.Bar,
                Data = EChartData.From(valores),
                Label = new() { ["show"] = true, ["position"] = "right", ["color"] = ChartColors.TertiaryColor, ["fontWeight"] = 500, ["valueAnimation"] = true },
                ItemStyle = Barra(ChartColors.Primary, horizontal: true),
                Extra = new() { ["realtimeSort"] = true },
            },
        ],
        Grid = new() { Right = "10%", Left = "5", Bottom = "5", Top = "5", ContainLabel = true },
        Extra = new()
        {
            ["animationDuration"] = 0,
            ["animationDurationUpdate"] = 3000,
            ["animationEasing"] = "linear",
            ["animationEasingUpdate"] = "linear",
        },
    };

    // The gradient of the original (echarts.graphic.LinearGradient) as a linear color object; theme colors.
    private EChartOptions Degradado() => EChartOptions.FromJson($$"""
        {
          "tooltip": { "trigger": "axis", "formatter": "p4b:tooltip", "axisPointer": { "type": "none" } },
          "title": { "text": {{Json(T["TituloDegradado"])}}, "textStyle": { "color": "var(--p4b-theme-tertiary-color, var(--bs-tertiary-color))" }, "left": "center" },
          "xAxis": {
            "data": ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T"],
            "axisLabel": { "inside": true, "color": "#fff" },
            "axisTick": { "show": false },
            "axisLine": { "show": false },
            "z": 10
          },
          "yAxis": {
            "axisLine": { "show": false },
            "axisTick": { "show": false },
            "splitLine": { "show": true, "lineStyle": { "type": "solid", "color": "var(--p4b-theme-tertiary-bg, var(--bs-tertiary-bg))" } }
          },
          "dataZoom": [{ "type": "inside" }],
          "series": [
            {
              "type": "bar", "name": "Total", "showBackground": true,
              "itemStyle": {
                "borderRadius": [3, 3, 0, 0],
                "color": { "type": "linear", "x": 0, "y": 0, "x2": 0, "y2": 1, "colorStops": [
                  { "offset": 0, "color": "var(--p4b-theme-info, var(--bs-info))" },
                  { "offset": 0.5, "color": "var(--p4b-theme-primary, var(--bs-primary))" },
                  { "offset": 1, "color": "var(--p4b-theme-primary, var(--bs-primary))" }
                ] }
              },
              "emphasis": {
                "itemStyle": {
                  "color": { "type": "linear", "x": 0, "y": 0, "x2": 0, "y2": 1, "colorStops": [
                    { "offset": 0, "color": "var(--p4b-theme-primary, var(--bs-primary))" },
                    { "offset": 0.7, "color": "var(--p4b-theme-primary, var(--bs-primary))" },
                    { "offset": 1, "color": "var(--p4b-theme-info, var(--bs-info))" }
                  ] }
                }
              },
              "data": [320, 190, 200, 210, 256, 451, 111, 150, 442, 321, 100, 451, 201, 232, 140, 124, 444, 333, 222, 111]
            }
          ],
          "grid": { "right": 5, "left": 5, "bottom": 5, "top": "10%", "containLabel": true }
        }
        """);

    private EChartOptions Mixto() => EChartOptions.FromJson($$"""
        {
          "tooltip": {
            "trigger": "axis", "formatter": "p4b:tooltip", "position": "p4b:tooltip-position",
            "axisPointer": {
              "type": "cross",
              "crossStyle": { "color": "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))" },
              "label": { "show": true, "backgroundColor": "var(--p4b-theme-tertiary-color, var(--bs-tertiary-color))", "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))" }
            }
          },
          "toolbox": {
            "top": 0,
            "feature": {
              "dataView": { "show": false },
              "magicType": { "show": true, "type": ["line", "bar"] },
              "restore": { "show": true },
              "saveAsImage": { "show": true }
            },
            "iconStyle": { "borderWidth": 1 }
          },
          "legend": { "top": 40, "data": [{{Json(T["Evaporacion"])}}, {{Json(T["Precipitacion"])}}, {{Json(T["TemperaturaMedia"])}}] },
          "xAxis": [
            {
              "type": "category",
              "data": {{JsonSerializer.Serialize(Meses)}},
              "axisLabel": { "formatter": "p4b:abbr3" },
              "axisPointer": { "type": "shadow" }
            }
          ],
          "yAxis": [
            { "type": "value", "min": 0, "max": 250, "interval": 50, "axisLabel": { "formatter": "{value} ml" }, "splitLine": { "lineStyle": { "type": "solid" } } },
            { "type": "value", "min": 0, "max": 25, "interval": 5, "axisLabel": { "formatter": "{value} °C" }, "splitLine": { "lineStyle": { "type": "solid" } } }
          ],
          "series": [
            {
              "name": {{Json(T["Evaporacion"])}}, "type": "bar",
              "data": [2.0, 4.9, 7.0, 23.2, 25.6, 76.7, 135.6, 162.2, 32.6, 20.0, 6.4, 3.3],
              "itemStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))", "borderRadius": [3, 3, 0, 0] }
            },
            {
              "name": {{Json(T["Precipitacion"])}}, "type": "bar",
              "data": [2.6, 5.9, 9.0, 26.4, 28.7, 70.7, 175.6, 182.2, 48.7, 18.8, 6.0, 2.3],
              "itemStyle": { "color": "var(--p4b-theme-info, var(--bs-info))", "borderRadius": [3, 3, 0, 0] }
            },
            {
              "name": {{Json(T["TemperaturaMedia"])}}, "type": "line", "yAxisIndex": 1,
              "data": [2.0, 2.2, 3.3, 4.5, 6.3, 10.2, 20.3, 23.4, 23.0, 16.5, 12.0, 6.2],
              "lineStyle": { "color": "var(--p4b-theme-warning, var(--bs-warning))" },
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-warning, var(--bs-warning))", "borderWidth": 2 },
              "symbol": "circle", "symbolSize": 10
            }
          ],
          "grid": { "right": 5, "left": 5, "bottom": 5, "top": "23%", "containLabel": true }
        }
        """);

    // Waterfall: the transparent "Base" series holds the other two and does not appear in the tooltip. The dates (5 to 15 June
    // of 2021) are already formatted.
    private EChartOptions Cascada()
    {
        var fechas = Enumerable.Range(5, 11).Select(d => Json(T["FechaDeJunio", d]));
        var categorias = string.Join(", ", fechas);
        var gastos = Json(T["Gastos"]);
        var ingresos = Json(T["Ingresos"]);
        return EChartOptions.FromJson($$"""
        {
          "legend": { "top": 0, "data": [{{gastos}}, {{ingresos}}], "textStyle": { "color": "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))" } },
          "tooltip": { "trigger": "axis", "formatter": "p4b:tooltip", "axisPointer": { "type": "shadow" } },
          "xAxis": {
            "type": "category",
            "data": [{{categorias}}]
          },
          "yAxis": { "type": "value", "boundaryGap": true, "min": 600, "splitLine": { "show": true, "lineStyle": { "type": "solid" } } },
          "series": [
            {
              "name": "Base", "type": "bar", "stack": "Total",
              "tooltip": { "show": false },
              "itemStyle": { "borderColor": "transparent", "color": "transparent" },
              "emphasis": { "itemStyle": { "borderColor": "transparent", "color": "transparent" } },
              "data": [0, 900, 1245, 1530, 1376, 1376, 1511, 1689, 1856, 1495, 1292]
            },
            {
              "name": {{ingresos}}, "type": "bar", "stack": "Total",
              "label": { "show": true, "position": "top", "color": "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))" },
              "data": [1000, 400, 350, "-", "-", 320, 180, 190, "-", "-", "-"],
              "itemStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))", "borderRadius": [3, 3, 0, 0] }
            },
            {
              "name": {{gastos}}, "type": "bar", "stack": "Total",
              "label": { "show": true, "position": "bottom", "color": "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))" },
              "data": ["-", "-", "-", 100, 140, "-", "-", "-", 120, 345, 190],
              "itemStyle": { "color": "var(--p4b-theme-success, var(--bs-success))", "borderRadius": [3, 3, 0, 0] }
            }
          ],
          "grid": { "right": "3%", "left": "10%", "bottom": "10%", "top": "10%" }
        }
        """);
    }

    // Timeline: baseOption + options (one per year) are not in the typed model; the JSON is built in C#.
    private EChartOptions LineaDeTiempo()
    {
        var años = Enumerable.Range(2016, 7).ToArray();
        var primario = new double[][]
        {
            [4854.33, 1658.19, 3340.54, 1611.07, 1542.26, 3295.45, 1413.83, 1857.42, 4776.2, 6612.22, 5360.1, 2137.77],
            [5837.55, 1902.31, 3895.36, 1846.18, 1934.35, 3798.26, 1687.07, 2096.35, 5508.48, 7914.11, 6281.86, 2390.29],
            [7236.15, 2250.04, 4600.72, 2257.99, 2467.41, 4486.74, 2025.44, 2493.04, 6821.11, 9730.91, 7613.46, 2789.78],
            [8375.76, 2886.65, 5276.04, 2759.46, 3212.06, 5207.72, 2412.26, 2905.68, 7872.23, 11888.53, 8799.31, 3234.64],
            [9179.19, 3405.16, 6068.31, 2886.92, 3696.65, 5891.25, 2756.26, 3371.95, 8930.85, 13629.07, 9918.78, 3662.15],
            [10600.84, 4238.65, 7123.77, 3412.38, 4209.03, 6849.37, 3111.12, 4040.55, 9833.51, 17131.45, 12063.82, 4193.69],
            [12363.18, 5219.24, 8483.17, 3960.87, 5015.89, 8158.98, 3679.91, 4918.09, 11142.86, 20842.21, 14180.23, 4975.96],
        };
        var secundario = new double[][]
        {
            [2026.51, 2135.07, 5271.57, 2357.04, 1773.21, 3869.4, 1580.83, 2971.68, 4381.2, 10524.96, 7164.75, 2245.9],
            [2191.43, 2457.08, 6110.43, 2755.66, 2374.96, 4566.83, 1915.29, 3365.31, 4969.95, 12282.89, 8511.51, 2711.18],
            [2509.4, 2892.53, 7201.88, 3454.49, 3193.67, 5544.14, 2475.45, 3695.58, 5571.06, 14471.26, 10154.25, 3370.96],
            [2626.41, 3709.78, 8701.34, 4242.36, 4376.19, 7158.84, 3097.12, 4319.75, 6085.84, 16993.34, 11567.42, 4198.93],
            [2855.55, 3987.84, 8959.83, 3993.8, 5114, 7906.34, 3541.92, 4060.72, 6001.78, 18566.37, 11908.49, 4905.22],
            [3388.38, 4840.23, 10707.68, 5234, 6367.69, 9976.82, 4506.31, 5025.15, 7218.32, 21753.93, 14297.93, 6436.62],
            [3752.48, 5928.32, 13126.86, 6635.26, 8037.69, 12152.15, 5611.48, 5962.41, 7927.89, 25203.28, 16555.58, 8309.38],
        };
        var terciario = new double[][]
        {
            [88.68, 112.38, 1400, 262.42, 589.56, 882.41, 625.61, 684.6, 90.26, 1461.51, 892.83, 966.5],
            [88.8, 103.35, 1461.81, 276.77, 634.94, 939.43, 672.76, 750.14, 93.81, 1545.05, 925.1, 1011.03],
            [101.26, 110.19, 1804.72, 311.97, 762.1, 1133.42, 783.8, 915.38, 101.84, 1816.31, 986.02, 1200.18],
            [112.83, 122.58, 2034.59, 313.58, 907.95, 1302.02, 916.72, 1088.94, 111.8, 2100.11, 1095.96, 1418.09],
            [118.29, 128.85, 2207.34, 477.59, 929.6, 1414.9, 980.57, 1154.33, 113.82, 2261.86, 1163.08, 1495.45],
            [124.36, 145.58, 2562.81, 554.48, 1095.28, 1631.08, 1050.15, 1302.9, 114.15, 2540.1, 1360.56, 1729.02],
            [136.27, 159.72, 2905.73, 641.42, 1306.3, 1915.57, 1277.44, 1701.5, 124.94, 3064.78, 1583.04, 2015.31],
        };
        (string Nombre, string Color)[] sectores =
            [(T["SectorPrimario"], ChartColors.Primary), (T["SectorSecundario"], ChartColors.Info), (T["SectorTerciario"], ChartColors.Warning)];

        var meses = Meses;

        JsonArray Datos(double[] valores) =>
            [.. valores.Select((v, i) => (JsonNode)new JsonObject { ["name"] = meses[i], ["value"] = v })];

        var baseOption = new JsonObject
        {
            ["timeline"] = new JsonObject
            {
                ["axisType"] = "category",
                ["autoPlay"] = false,
                ["playInterval"] = 1000,
                ["data"] = new JsonArray([.. años.Select(a => (JsonNode)a.ToString(CultureInfo.InvariantCulture))]),
                ["lineStyle"] = new JsonObject { ["color"] = ChartColors.Info },
                ["itemStyle"] = new JsonObject { ["color"] = ChartColors.Secondary },
                ["checkpointStyle"] = new JsonObject { ["color"] = ChartColors.Primary, ["shadowBlur"] = 0, ["shadowOffsetX"] = 0, ["shadowOffsetY"] = 0 },
                ["controlStyle"] = new JsonObject { ["color"] = ChartColors.Info },
            },
            ["title"] = new JsonObject { ["textStyle"] = new JsonObject { ["color"] = ChartColors.TertiaryColor } },
            ["tooltip"] = new JsonObject
            {
                ["trigger"] = "axis",
                ["formatter"] = ChartFunctions.Tooltip,
                ["axisPointer"] = new JsonObject { ["type"] = "shadow" },
            },
            ["legend"] = new JsonObject { ["left"] = "right", ["top"] = 0, ["data"] = new JsonArray([.. sectores.Select(s => (JsonNode)s.Nombre)]) },
            ["xAxis"] = new JsonArray(new JsonObject
            {
                ["type"] = "category",
                ["data"] = new JsonArray([.. meses.Select(m => (JsonNode)m)]),
                ["axisLabel"] = new JsonObject { ["formatter"] = ChartFunctions.Abbreviate3 },
                ["axisLine"] = new JsonObject { ["lineStyle"] = new JsonObject { ["color"] = ChartColors.QuaternaryColor } },
            }),
            // The original shows "12k" with a function; here, the number with thousands separators.
            ["yAxis"] = new JsonArray(new JsonObject
            {
                ["type"] = "value",
                ["axisLabel"] = new JsonObject { ["formatter"] = ChartFunctions.Thousands },
                ["splitLine"] = new JsonObject { ["lineStyle"] = new JsonObject { ["type"] = "solid" } },
            }),
            ["series"] = new JsonArray([.. sectores.Select(s => (JsonNode)new JsonObject
            {
                ["name"] = s.Nombre,
                ["type"] = "bar",
                ["itemStyle"] = new JsonObject { ["color"] = s.Color, ["borderRadius"] = new JsonArray(3, 3, 0, 0) },
            })]),
            ["grid"] = new JsonObject { ["top"] = "10%", ["bottom"] = "15%", ["left"] = 5, ["right"] = 10, ["containLabel"] = true },
        };

        var opciones = new JsonArray([.. años.Select((a, i) => (JsonNode)new JsonObject
        {
            ["title"] = new JsonObject { ["text"] = a.ToString(CultureInfo.InvariantCulture) },
            ["series"] = new JsonArray(
                new JsonObject { ["data"] = Datos(primario[i]) },
                new JsonObject { ["data"] = Datos(secundario[i]) },
                new JsonObject { ["data"] = Datos(terciario[i]) }),
        })]);

        return EChartOptions.FromJson(new JsonObject { ["baseOption"] = baseOption, ["options"] = opciones });
    }

    private const string CodigoBasica = """
        <EChart Options="_basic" Height="300px" AriaLabel="Basic bars: values per month" />

        @code {
            private static readonly string[] Months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            private static readonly double[] Values = [1020, 1160, 1300, 958, 1240, 1020, 1409, 1200, 1051, 1120, 1240, 1054];

            private readonly EChartOptions _basic = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Months }],
                YAxis = [new() { Type = "value", Min = 600 }],
                Series = [new()
                {
                    Type = EChartSeriesType.Bar, Name = "Total", Data = EChartData.From(Values),
                    ItemStyle = new() { ["color"] = ChartColors.Primary, ["borderRadius"] = new JsonArray(3, 3, 0, 0) },
                }],
            };
        }
        """;

    private const string CodigoHorizontal = """
        <EChart Options="_horizontal" Height="300px" AriaLabel="Horizontal bars" />

        @code {
            private static readonly string[] Countries = ["Brazil", "Indonesia", "USA", "India", "China"];
            private static readonly double[] Values = [131744, 104970, 29034, 235481, 132541];

            private readonly EChartOptions _horizontal = new()
            {
                Tooltip = new() { Trigger = "axis", Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = "shadow" } } },
                XAxis = [new() { Type = "value" }],
                YAxis = [new() { Type = "category", Data = Countries }],
                Series = [new()
                {
                    Type = EChartSeriesType.Bar, Name = "2011", Data = EChartData.From(Values),
                    ItemStyle = new() { ["borderRadius"] = new JsonArray(0, 3, 3, 0) },
                }],
            };
        }
        """;

    private const string CodigoNegativos = """
        <EChart Options="_negatives" Height="300px" AriaLabel="Bars with negative values" />

        @code {
            private static readonly string[] Months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun"];
            private static readonly double[] Values = [2.0, -4.9, 7.0, 23.2, -25.6, 76.7];

            // A different color for the negative bars.
            private readonly EChartOptions _negatives = new()
            {
                XAxis = [new() { Type = "category", Data = Months }],
                YAxis = [new() { Type = "value" }],
                Series = [new()
                {
                    Type = EChartSeriesType.Bar, Name = "Change", Data = EChartData.From(Values),
                    ItemStyle = new() { ["color"] = ChartColors.Danger, ["borderRadius"] = new JsonArray(3, 3, 0, 0) },
                }],
            };
        }
        """;

    private const string CodigoVariasSeries = """
        <EChart Options="_series" Height="300px" AriaLabel="Several series" />

        @code {
            private readonly EChartOptions _series = new()
            {
                Color = [ChartColors.Primary, ChartColors.Info],
                Tooltip = new() { Trigger = "axis", Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = "shadow" } } },
                XAxis = [new() { Type = "value" }],
                YAxis = [new() { Type = "category", Data = ["Brazil", "Indonesia", "USA", "India", "China"] }],
                Series =
                [
                    new() { Name = "2011", Type = EChartSeriesType.Bar, Data = EChartData.From([131744, 104970, 29034, 235481, 132541]) },
                    new() { Name = "2012", Type = EChartSeriesType.Bar, Data = EChartData.From([134141, 121594, 31000, 141201, 124115]) },
                ],
            };
        }
        """;

    private const string CodigoApiladas = """
        <EChart Options="_stacked" Height="350px" AriaLabel="Stacked bars" />

        @code {
            private readonly EChartOptions _stacked = new()
            {
                Tooltip = new() { Trigger = "axis", Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = "shadow" } } },
                XAxis = [new() { Type = "category", Data = ["Mon", "Tue", "Wed", "Thu", "Fri"] }],
                YAxis = [new() { Type = "value" }],
                Series =
                [
                    new() { Name = "Matcha", Type = EChartSeriesType.Bar, Stack = "product", Data = EChartData.From([120, 132, 101, 134, 90]) },
                    new() { Name = "Tea", Type = EChartSeriesType.Bar, Stack = "product", Data = EChartData.From([220, 182, 191, 234, 290]) },
                ],
            };
        }
        """;

    private const string CodigoHorizontalesApiladas = """
        <EChart Options="_stackedHorizontal" Height="350px" AriaLabel="Stacked horizontal bars" />

        @code {
            private readonly EChartOptions _stackedHorizontal = new()
            {
                Tooltip = new() { Trigger = "axis", Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = "shadow" } } },
                XAxis = [new() { Type = "value" }],
                YAxis = [new() { Type = "category", Data = ["Mon", "Tue", "Wed", "Thu", "Fri"] }],
                Series =
                [
                    new() { Name = "Matcha", Type = EChartSeriesType.Bar, Stack = "product", Data = EChartData.From([120, 132, 101, 134, 90]) },
                    new() { Name = "Tea", Type = EChartSeriesType.Bar, Stack = "product", Data = EChartData.From([220, 182, 191, 234, 290]) },
                ],
            };
        }
        """;

    private const string CodigoMixto = """
        <EChart Options="_mixed" Height="350px" AriaLabel="Bars and line" />

        @code {
            private readonly EChartOptions _mixed = new()
            {
                Tooltip = new() { Trigger = "axis" },
                XAxis = [new() { Type = "category", Data = ["Jan", "Feb", "Mar", "Apr"] }],
                YAxis = [new() { Type = "value" }],
                Series =
                [
                    new() { Name = "Rainfall", Type = EChartSeriesType.Bar, Data = EChartData.From([2.0, 4.9, 7.0, 23.2]) },
                    new() { Name = "Temperature", Type = EChartSeriesType.Line, Data = EChartData.From([2.0, 2.2, 3.3, 4.5]) },
                ],
            };
        }
        """;

    private const string CodigoCascada = """
        <EChart Options="_waterfall" Height="350px" AriaLabel="Waterfall" />

        @code {
            // The invisible base series lifts each visible bar to the level where it starts.
            private readonly EChartOptions _waterfall = new()
            {
                XAxis = [new() { Type = "category", Data = ["Start", "Sales", "Costs", "Taxes", "End"] }],
                YAxis = [new() { Type = "value" }],
                Series =
                [
                    new() { Name = "Base", Type = EChartSeriesType.Bar, Stack = "total", Data = EChartData.From([0, 1000, 800, 450, 0]),
                            ItemStyle = new() { ["color"] = "transparent" } },
                    new() { Name = "Value", Type = EChartSeriesType.Bar, Stack = "total", Data = EChartData.From([1000, 200, 350, 90, 760]) },
                ],
            };
        }
        """;

    private const string CodigoLineaDeTiempo = """
        <EChart Options="_timeline" Height="450px" AriaLabel="Timeline" />

        @code {
            // The time axis is zoomed with a slider below the chart.
            private readonly EChartOptions _timeline = new()
            {
                Tooltip = new() { Trigger = "axis" },
                XAxis = [new() { Type = "time" }],
                YAxis = [new() { Type = "value" }],
                Extra = new() { ["dataZoom"] = new JsonArray(new JsonObject { ["type"] = "slider" }) },
                Series = [new() { Type = EChartSeriesType.Bar, Name = "Visits", Data = EChartData.From(Points) }],
            };
            private static readonly double[] Points = [100, 320, 210, 450, 380, 290, 150, 400];
        }
        """;

    private const string CodigoCarrera = """
        <EChart @ref="chart" Options="_race" Height="350px" AriaLabel="Bar race">
          <p>The top five are updated every three seconds.</p>
        </EChart>

        @code {
            private EChart? chart;
            private PeriodicTimer? timer;
            private readonly EChartOptions _race = new()
            {
                XAxis = [new() { Type = "value" }],
                YAxis = [new() { Type = "category", Data = ["A", "B", "C", "D", "E"], Inverse = true, Max = 4 }],
                Series = [new()
                {
                    Id = "race", Type = EChartSeriesType.Bar, Data = EChartData.From([120, 90, 80, 60, 40]),
                    Label = new() { ["show"] = true, ["position"] = "right", ["valueAnimation"] = true },
                    Extra = new() { ["realtimeSort"] = true },   // re-sorts while animating
                }],
            };

            private static double[] TopFive() => [120, 90, 80, 60, 40];   // replace with the current ranking

            protected override void OnAfterRender(bool firstRender)
            {
                if (firstRender && RendererInfo.IsInteractive)
                {
                    timer = new PeriodicTimer(TimeSpan.FromSeconds(3));
                    _ = RaceAsync(timer);
                }
            }

            private async Task RaceAsync(PeriodicTimer timer)
            {
                while (await timer.WaitForNextTickAsync())
                {
                    double[] values = TopFive();
                    await InvokeAsync(() => chart!.SetOptionAsync(
                        new EChartOptions { Series = [new() { Id = "race", Data = EChartData.From(values) }] }));
                }
            }
        }
        """;

    private const string CodigoDegradado = """
        <EChart @ref="chart" Options="_options" OnClick="ZoomAsync" />

        @code {
            private EChart? chart;
            private static readonly string[] Letters = [.. Enumerable.Range('A', 20).Select(c => ((char)c).ToString())];
            private static readonly double[] Values = [120, 80, 150, 90, 200, 70, 110, 180, 60, 95, 130, 160, 75, 140, 85, 190, 100, 120, 65, 210];

            private readonly EChartOptions _options = new()
            {
                XAxis = [new() { Type = "category", Data = Letters }],
                YAxis = [new() { Type = "value" }],
                Series = [new() { Type = EChartSeriesType.Bar, Data = EChartData.From(Values) }],
            };

            // Zooms to the bar that was clicked, with three bars on each side.
            private async Task ZoomAsync(EChartEventArgs e)
            {
                if (e.DataIndex is not int i) return;
                await chart!.DispatchActionAsync(new JsonObject
                {
                    ["type"] = "dataZoom",
                    ["startValue"] = Letters[Math.Max(i - 3, 0)],
                    ["endValue"] = Letters[Math.Min(i + 3, Letters.Length - 1)],
                });
            }
        }
        """;
}
