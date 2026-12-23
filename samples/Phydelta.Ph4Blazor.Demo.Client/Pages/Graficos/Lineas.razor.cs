using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Charts;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Graficos;

// Options of the line chart examples. The series colors of the tooltip, the axes and the grid are set by the
// component's theme: only what is specific to each example goes here. The texts come from T (page resources), so
// the options are built in OnInitialized, per language.
public partial class Lineas
{
    private string[] Meses => [.. Enumerable.Range(1, 12).Select(m => T[$"Mes{m}"])];

    private string[] Dias => [.. Enumerable.Range(1, 7).Select(d => T[$"Dia{d}"])];

    private EChartOptions _basica = default!;
    private EChartOptions _area = default!;
    private EChartOptions _apiladas = default!;
    private EChartOptions _areasApiladas = default!;
    private EChartOptions _marcas = default!;
    private EChartOptions _tramos = default!;
    private EChartOptions _escalonada = default!;
    private EChartOptions _degradado = default!;
    private EChartOptions _logaritmica = default!;
    private EChartOptions _dataset = default!;
    private EChartOptions _dinamica = default!;

    // Dynamic line: 1,000 daily points from 3-10-1997; every second 5 are removed and 5 added.
    private readonly Random _azar = new(1997);
    private readonly Queue<(DateOnly Fecha, double Valor)> _puntos = new();
    private DateOnly _fecha = new(1997, 10, 3);
    private double _valor;
    private EChart? _graficoDinamico;
    private PeriodicTimer? _temporizador;
    private Task? _bucle;

    protected override void OnInitialized()
    {
        _basica = Basica();
        _area = Area();
        _apiladas = Apiladas(conArea: false);
        _areasApiladas = Apiladas(conArea: true);
        _marcas = Marcas();
        _tramos = Tramos();
        _escalonada = Escalonada();
        _degradado = Degradado();
        _logaritmica = Logaritmica();
        _dataset = Dataset();

        _valor = _azar.NextDouble() * 1000;
        for (var i = 0; i < 1000; i++)
        {
            _puntos.Enqueue(SiguientePunto());
        }

        _dinamica = Dinamica(PuntosDinamicos());
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            _temporizador = new PeriodicTimer(TimeSpan.FromSeconds(1));
            _bucle = AnimarAsync(_temporizador);
        }
    }

    private async Task AnimarAsync(PeriodicTimer temporizador)
    {
        try
        {
            while (await temporizador.WaitForNextTickAsync())
            {
                for (var i = 0; i < 5; i++)
                {
                    _puntos.Dequeue();
                    _puntos.Enqueue(SiguientePunto());
                }

                var datos = PuntosDinamicos();
                await InvokeAsync(async () =>
                {
                    if (_graficoDinamico is not null)
                    {
                        await _graficoDinamico.SetOptionAsync(new EChartOptions { Series = [new() { Id = "total", Data = datos }] });
                    }
                });
            }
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

    private (DateOnly, double) SiguientePunto()
    {
        _fecha = _fecha.AddDays(1);
        _valor += (_azar.NextDouble() * 21) - 10;
        return (_fecha, Math.Round(_valor));
    }

    private JsonArray PuntosDinamicos() =>
        [.. _puntos.Select(p => (JsonNode)new JsonArray(p.Fecha.ToString("yyyy'/'M'/'d", CultureInfo.InvariantCulture), p.Valor))];

    // --- Common pieces ---

    private static EChartTooltip TooltipDeEje(string puntero = "none", bool posicion = false) => new()
    {
        Trigger = "axis",
        Formatter = ChartFunctions.Tooltip,
        Position = posicion ? ChartFunctions.TooltipPosition : null,
        Extra = new() { ["axisPointer"] = new JsonObject { ["type"] = puntero } },
    };

    private static EChartAxis EjeDeCategorias(string[] datos, bool abreviar = true, bool boundaryGap = false) => new()
    {
        Type = "category",
        Data = datos,
        BoundaryGap = boundaryGap,
        Extra = abreviar ? new() { ["axisLabel"] = new JsonObject { ["formatter"] = ChartFunctions.Abbreviate3 } } : null,
    };

    private static EChartAxis EjeDeValores(double? min = null, bool lineasContinuas = false) => new()
    {
        Type = "value",
        Min = min,
        BoundaryGap = false,
        Extra = lineasContinuas ? new() { ["splitLine"] = new JsonObject { ["lineStyle"] = new JsonObject { ["type"] = "solid" } } } : null,
    };

    // Hollow point with a border in the series color (the style of the lines of the original example).
    private static JsonObject Punto(string color) =>
        new() { ["color"] = ChartColors.BodyHighlightBg, ["borderColor"] = color, ["borderWidth"] = 2 };

    private static JsonObject Trazo(string color) => new() { ["color"] = color };

    // Text of a JSON string (with quotes and escapes), to embed it in the JSON of the examples.
    private static string Json(string texto) => JsonSerializer.Serialize(texto);

    private static EChartSeries Linea(string nombre, double[] datos, string color, double tamaño = 10) => new()
    {
        Name = nombre,
        Type = EChartSeriesType.Line,
        Data = EChartData.From(datos),
        Symbol = "circle",
        SymbolSize = tamaño,
        ItemStyle = Punto(color),
        LineStyle = Trazo(color),
    };

    // "5 jun" (the 'MMM DD' of the original example's dayjs), computed here: the options cannot carry functions.
    private string FechaCorta(DateOnly fecha) => T["FechaCorta", fecha.Day, T[$"MesCorto{fecha.Month}"]];

    // --- Examples ---

    private EChartOptions Basica()
    {
        var serie = Linea(T["Total"], [1000, 1500, 1250, 1010, 1045, 2000, 1200, 1330, 1000, 1200, 1410, 1200], ChartColors.Primary);
        serie.ShowSymbol = false;
        return new()
        {
            Tooltip = TooltipDeEje(),
            XAxis = [EjeDeCategorias(Meses)],
            YAxis = [EjeDeValores(min: 600)],
            Series = [serie],
            Grid = new() { Right = "3%", Left = "10%", Bottom = "10%", Top = "5%" },
        };
    }

    private EChartOptions Area()
    {
        var serie = Linea(T["Total"], [1020, 1160, 1300, 958, 1240, 1020, 1409, 1200, 1051, 1120, 1240, 1054], ChartColors.Primary);
        serie.ShowSymbol = false;
        serie.AreaStyle = new()
        {
            ["color"] = new JsonObject
            {
                ["type"] = "linear", ["x"] = 0, ["y"] = 0, ["x2"] = 0, ["y2"] = 1,
                ["colorStops"] = new JsonArray(
                    new JsonObject { ["offset"] = 0, ["color"] = ChartColors.WithAlpha("primary", 0.5) },
                    new JsonObject { ["offset"] = 1, ["color"] = ChartColors.WithAlpha("primary", 0) }),
            },
        };
        return new()
        {
            Tooltip = TooltipDeEje(),
            XAxis = [EjeDeCategorias(Meses)],
            YAxis = [EjeDeValores(min: 600, lineasContinuas: true)],
            Series = [serie],
            Grid = new() { Right = "3%", Left = "10%", Bottom = "10%", Top = "5%" },
        };
    }

    private EChartOptions Apiladas(bool conArea)
    {
        (string Nombre, string Tema, double[] Datos)[] productos =
        [
            (T["ProductoMatcha"], "info", [120, 132, 101, 134, 90, 230, 210]),
            (T["ProductoTe"], "success", [220, 182, 191, 234, 290, 330, 310]),
            (T["ProductoCacaoQueso"], "danger", [150, 232, 201, 154, 190, 330, 410]),
            (T["ProductoBrownieQueso"], "warning", [320, 332, 301, 334, 390, 330, 320]),
            (T["ProductoCacaoMatcha"], "primary", [820, 932, 901, 934, 1290, 1330, 1320]),
        ];

        return new()
        {
            Tooltip = TooltipDeEje(posicion: true),
            XAxis = [EjeDeCategorias(Dias)],
            YAxis = [EjeDeValores(lineasContinuas: conArea)],
            Series =
            [
                .. productos.Select((p, i) =>
                {
                    var serie = Linea(p.Nombre, p.Datos, ChartColors.Theme(p.Tema), !conArea && i == 0 ? 6 : 10);
                    serie.Stack = "producto";
                    if (conArea)
                    {
                        serie.AreaStyle = new() { ["color"] = ChartColors.WithAlpha(p.Tema, 0.3) };
                    }

                    return serie;
                }),
            ],
            Grid = new() { Right = "10", Left = "5", Bottom = "5", Top = "8", ContainLabel = true },
        };
    }

    private EChartOptions Marcas() => EChartOptions.FromJson($$"""
        {
          "color": ["var(--p4b-theme-primary, var(--bs-primary))", "var(--p4b-theme-warning, var(--bs-warning))"],
          "legend": { "top": 0, "data": [{{Json(T["Maxima"])}}, {{Json(T["Minima"])}}] },
          "tooltip": { "trigger": "axis", "formatter": "p4b:tooltip", "axisPointer": { "type": "none" } },
          "xAxis": {
            "type": "category", "boundaryGap": false,
            "data": {{JsonSerializer.Serialize(Dias)}},
            "axisLabel": { "formatter": "p4b:abbr3" }
          },
          "yAxis": { "type": "value", "boundaryGap": false, "splitLine": { "lineStyle": { "type": "solid" } } },
          "series": [
            {
              "name": {{Json(T["Maxima"])}}, "type": "line", "data": [10, 11, 13, 11, 12, 9, 12],
              "symbol": "circle", "symbolSize": 10,
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-primary, var(--bs-primary))", "borderWidth": 2 },
              "lineStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))" },
              "markPoint": {
                "itemStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))" },
                "data": [{ "type": "max", "name": {{Json(T["Maxima"])}} }, { "type": "min", "name": {{Json(T["Minima"])}} }]
              },
              "markLine": {
                "lineStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))" },
                "label": { "color": "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))" },
                "data": [{ "type": "average", "name": {{Json(T["Media"])}} }]
              }
            },
            {
              "name": {{Json(T["Minima"])}}, "type": "line", "data": [1, -2, 2, 5, 3, 2, 0],
              "symbol": "circle", "symbolSize": 10,
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-danger, var(--bs-danger))", "borderWidth": 2 },
              "lineStyle": { "color": "var(--p4b-theme-danger, var(--bs-danger))" },
              "markPoint": {
                "itemStyle": { "color": "var(--p4b-theme-danger, var(--bs-danger))" },
                "label": { "color": "#fff" },
                "data": [{ "name": {{Json(T["MinimaSemana"])}}, "value": -2, "xAxis": 1, "yAxis": -1.5 }]
              },
              "markLine": {
                "lineStyle": { "color": "var(--p4b-theme-danger, var(--bs-danger))" },
                "label": { "color": "var(--p4b-theme-quaternary-color, var(--bs-tertiary-color))" },
                "data": [
                  { "type": "average", "name": {{Json(T["Media"])}} },
                  [
                    { "symbol": "none", "x": "90%", "yAxis": "max" },
                    { "symbol": "circle", "label": { "position": "start", "formatter": {{Json(T["Max"])}} }, "type": "max", "name": {{Json(T["PuntoMasAlto"])}} }
                  ]
                ]
              }
            }
          ],
          "grid": { "right": "5%", "left": "5%", "bottom": "10%", "top": "15%" }
        }
        """);

    // The original's dates (from 10 to 18 October 2019) are already formatted as categories.
    private EChartOptions Tramos()
    {
        var fechas = string.Join(", ", Enumerable.Range(10, 9).Select(d => Json(T["FechaCorta", d, T["MesCorto10"]])));
        return EChartOptions.FromJson($$"""
        {
          "tooltip": { "trigger": "axis", "formatter": "p4b:tooltip", "axisPointer": { "type": "none" } },
          "xAxis": {
            "type": "category", "boundaryGap": false,
            "data": [{{fechas}}]
          },
          "yAxis": { "type": "value", "boundaryGap": false, "splitLine": { "lineStyle": { "type": "solid" } } },
          "visualMap": {
            "type": "piecewise", "show": false, "dimension": 0, "seriesIndex": 0,
            "pieces": [
              { "gt": 1, "lt": 3, "color": "rgba(var(--p4b-theme-primary-rgb, var(--bs-primary-rgb)), 0.4)" },
              { "gt": 5, "lt": 7, "color": "rgba(var(--p4b-theme-primary-rgb, var(--bs-primary-rgb)), 0.4)" }
            ]
          },
          "series": [
            {
              "type": "line", "name": {{Json(T["Total"])}}, "smooth": 0.6, "symbol": "none",
              "lineStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))", "width": 5 },
              "markLine": {
                "symbol": ["none", "none"], "label": { "show": false },
                "data": [{ "xAxis": 1 }, { "xAxis": 3 }, { "xAxis": 5 }, { "xAxis": 7 }]
              },
              "areaStyle": {},
              "data": [100, 300, 450, 300, 250, 750, 650, 550, 200]
            }
          ],
          "grid": { "right": 20, "left": 5, "bottom": 5, "top": 8, "containLabel": true }
        }
        """);
    }

    private EChartOptions Escalonada()
    {
        (string Nombre, string Paso, string Color, double[] Datos)[] series =
        [
            (T["AlInicio"], "start", ChartColors.Primary, [120, 132, 101, 134, 90, 230, 210]),
            (T["EnMedio"], "middle", ChartColors.Warning, [220, 282, 201, 234, 290, 430, 410]),
            (T["AlFinal"], "end", ChartColors.Danger, [450, 432, 401, 454, 590, 530, 510]),
        ];

        return new()
        {
            Color = [ChartColors.Danger, ChartColors.Warning, ChartColors.Primary],
            Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
            XAxis = [EjeDeCategorias(Dias)],
            YAxis = [EjeDeValores(lineasContinuas: true)],
            Series =
            [
                .. series.Select(s =>
                {
                    var serie = Linea(s.Nombre, s.Datos, s.Color);
                    serie.Extra = new() { ["step"] = s.Paso };
                    return serie;
                }),
            ],
            Grid = new() { Right = "3%", Left = "8%", Bottom = "10%", Top = "5%" },
        };
    }

    private EChartOptions Degradado()
    {
        double[] valores =
        [
            116, 129, 135, 86, 73, 85, 73, 68, 92, 130, 245, 139, 115, 111, 309, 206, 137, 128, 85, 94, 71, 106, 84, 93, 85,
            73, 83, 125, 107, 82, 44, 72, 106, 107, 66, 91, 92, 113, 107, 250, 111, 350, 150, 420, 77, 83, 111, 57, 55, 60,
        ];
        var inicio = new DateOnly(2021, 6, 5);
        string[] fechas = [.. valores.Select((_, i) => FechaCorta(inicio.AddDays(i)))];

        return new()
        {
            Tooltip = TooltipDeEje(),
            XAxis = [new() { Type = "category", Data = fechas }],
            YAxis = [new() { Type = "value" }],
            Series =
            [
                new()
                {
                    Name = T["Total"],
                    Type = EChartSeriesType.Line,
                    ShowSymbol = false,
                    Symbol = "circle",
                    SymbolSize = 10,
                    Data = EChartData.From(valores),
                    ItemStyle = new() { ["borderWidth"] = 2 },
                },
            ],
            Grid = new() { Right = "3%", Left = "8%", Bottom = "10%", Top = "5%" },
            Extra = new()
            {
                // The line color goes from red to yellow according to the position on the X axis.
                ["visualMap"] = new JsonObject
                {
                    ["show"] = false,
                    ["type"] = "continuous",
                    ["dimension"] = 0,
                    ["min"] = 0,
                    ["max"] = valores.Length - 1,
                    ["color"] = new JsonArray(ChartColors.Danger, ChartColors.Warning),
                },
            },
        };
    }

    private EChartOptions Dinamica(JsonArray datos) => new()
    {
        Tooltip = new()
        {
            Trigger = "axis",
            Formatter = ChartFunctions.Tooltip,
            Extra = new() { ["axisPointer"] = new JsonObject { ["animation"] = false } },
        },
        XAxis = [new() { Type = "time" }],
        YAxis = [new() { Type = "value", BoundaryGap = new JsonArray(0, "100%"), Extra = new() { ["splitLine"] = new JsonObject { ["show"] = false } } }],
        Series =
        [
            new()
            {
                Id = "total",
                Name = T["Total"],
                Type = EChartSeriesType.Line,
                ShowSymbol = false,
                Symbol = "circle",
                SymbolSize = 10,
                Data = datos,
                ItemStyle = Punto(ChartColors.Primary),
                LineStyle = Trazo(ChartColors.Primary),
            },
        ],
        Grid = new() { Right = "5", Left = "7%", Bottom = "10%", Top = "5%" },
    };

    private EChartOptions Logaritmica()
    {
        double[] Potencias(double baseNumerica) => [.. Enumerable.Range(0, 9).Select(i => Math.Pow(baseNumerica, i))];

        return new()
        {
            Tooltip = TooltipDeEje(),
            XAxis = [new() { Type = "category", Data = [.. Enumerable.Range(1, 10).Select(i => i.ToString(CultureInfo.InvariantCulture))] }],
            YAxis = [new() { Type = "log", Extra = new() { ["splitLine"] = new JsonObject { ["lineStyle"] = new JsonObject { ["type"] = "solid" } } } }],
            Series =
            [
                // The original uses 247, 741, 2223 and 6669 instead of the exact powers of 3.
                Linea(T["Potencias3"], [1, 3, 9, 27, 81, 247, 741, 2223, 6669], ChartColors.Danger, 7),
                Linea(T["Potencias2"], Potencias(2), ChartColors.Success, 7),
                Linea(T["PotenciasMedio"], Potencias(0.5), ChartColors.Info, 7),
            ],
            Grid = new() { Right = "10", Left = "5", Bottom = "5", Top = "10", ContainLabel = true },
        };
    }

    private EChartOptions Dataset() => EChartOptions.FromJson($$"""
        {
          "color": [
            "var(--p4b-theme-danger, var(--bs-danger))", "var(--p4b-theme-warning, var(--bs-warning))",
            "var(--p4b-theme-info, var(--bs-info))", "var(--p4b-theme-primary, var(--bs-primary))"
          ],
          "legend": { "top": 0 },
          "tooltip": { "trigger": "axis", "showContent": false },
          "dataset": {
            "source": [
              ["producto", "2012", "2013", "2014", "2015", "2016", "2017"],
              [{{Json(T["ProductoTe"])}}, 56.5, 82.1, 88.7, 70.1, 53.4, 85.1],
              [{{Json(T["ProductoMatcha"])}}, 51.1, 51.4, 55.1, 53.3, 73.8, 68.7],
              [{{Json(T["ProductoCacaoQueso"])}}, 40.1, 62.2, 69.5, 36.4, 45.2, 32.5],
              [{{Json(T["ProductoBrownieNueces"])}}, 25.2, 37.1, 41.2, 18, 33.9, 49.1]
            ]
          },
          "xAxis": { "type": "category" },
          "yAxis": { "gridIndex": 0, "splitLine": { "lineStyle": { "type": "solid" } } },
          "series": [
            { "type": "line", "smooth": true, "seriesLayoutBy": "row", "emphasis": { "focus": "series" }, "symbol": "circle", "symbolSize": 10,
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-danger, var(--bs-danger))", "borderWidth": 2 },
              "lineStyle": { "color": "var(--p4b-theme-danger, var(--bs-danger))" } },
            { "type": "line", "smooth": true, "seriesLayoutBy": "row", "emphasis": { "focus": "series" }, "symbol": "circle", "symbolSize": 10,
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-info, var(--bs-info))", "borderWidth": 2 },
              "lineStyle": { "color": "var(--p4b-theme-info, var(--bs-info))" } },
            { "type": "line", "smooth": true, "seriesLayoutBy": "row", "emphasis": { "focus": "series" }, "symbol": "circle", "symbolSize": 10,
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-warning, var(--bs-warning))", "borderWidth": 2 },
              "lineStyle": { "color": "var(--p4b-theme-warning, var(--bs-warning))" } },
            { "type": "line", "smooth": true, "seriesLayoutBy": "row", "emphasis": { "focus": "series" }, "symbol": "circle", "symbolSize": 10,
              "itemStyle": { "color": "var(--p4b-theme-body-highlight-bg, var(--bs-body-bg))", "borderColor": "var(--p4b-theme-primary, var(--bs-primary))", "borderWidth": 2 },
              "lineStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))" } },
            {
              "type": "pie", "id": "tarta", "radius": "30%", "center": ["50%", "28%"],
              "emphasis": { "focus": "data" },
              "label": { "formatter": "{b}: {@2012} ({d}%)", "color": "var(--p4b-theme-tertiary-color, var(--bs-tertiary-color))" },
              "encode": { "itemName": "producto", "value": "2012", "tooltip": "2012" }
            }
          ],
          "grid": { "right": 10, "left": 5, "bottom": 5, "top": "55%", "containLabel": true }
        }
        """);

    private const string CodigoBasica = """
        <EChart Options="_basic" Height="300px" AriaLabel="Basic line: values per month" />

        @code {
            private static readonly string[] Months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            private static readonly double[] Values = [1000, 1500, 1250, 1010, 1045, 2000, 1200, 1330, 1000, 1200, 1410, 1200];

            private readonly EChartOptions _basic = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Months, BoundaryGap = false,
                                 Extra = new() { ["axisLabel"] = new JsonObject { ["formatter"] = ChartFunctions.Abbreviate3 } } }],
                YAxis = [new() { Type = "value", Min = 600 }],
                Series = [new()
                {
                    Type = EChartSeriesType.Line, Name = "Total", Data = EChartData.From(Values),
                    Symbol = "circle", SymbolSize = 10, ShowSymbol = false,
                    ItemStyle = new() { ["color"] = ChartColors.BodyHighlightBg, ["borderColor"] = ChartColors.Primary, ["borderWidth"] = 2 },
                    LineStyle = new() { ["color"] = ChartColors.Primary },
                }],
            };
        }
        """;

    private const string CodigoLineaConArea = """
        <EChart Options="_area" Height="300px" AriaLabel="Line with area" />

        @code {
            private static readonly string[] Months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
            private static readonly double[] Values = [1020, 1160, 1300, 958, 1240, 1020, 1409, 1200, 1051, 1120, 1240, 1054];

            private readonly EChartOptions _area = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Months, BoundaryGap = false }],
                YAxis = [new() { Type = "value", Min = 600 }],
                Series = [new()
                {
                    Type = EChartSeriesType.Line, Name = "Total", Data = EChartData.From(Values),
                    ShowSymbol = false, LineStyle = new() { ["color"] = ChartColors.Primary },
                    AreaStyle = new() { ["color"] = ChartColors.WithAlpha("primary", 0.5) },
                }],
            };
        }
        """;

    private const string CodigoApiladas = """
        <EChart Options="_stacked" Height="300px" AriaLabel="Stacked lines" />

        @code {
            private static readonly string[] Days = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
            private static readonly double[] Matcha = [120, 132, 101, 134, 90, 230, 210];
            private static readonly double[] Tea = [220, 182, 191, 234, 290, 330, 310];

            private readonly EChartOptions _stacked = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Days }],
                YAxis = [new() { Type = "value" }],
                Series =
                [
                    new() { Type = EChartSeriesType.Line, Name = "Matcha", Stack = "product", Data = EChartData.From(Matcha) },
                    new() { Type = EChartSeriesType.Line, Name = "Tea", Stack = "product", Data = EChartData.From(Tea) },
                ],
            };
        }
        """;

    private const string CodigoAreasApiladas = """
        <EChart Options="_stackedAreas" Height="300px" AriaLabel="Stacked areas" />

        @code {
            private static readonly string[] Days = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
            private static readonly double[] Matcha = [120, 132, 101, 134, 90, 230, 210];
            private static readonly double[] Tea = [220, 182, 191, 234, 290, 330, 310];

            private readonly EChartOptions _stackedAreas = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Days }],
                YAxis = [new() { Type = "value" }],
                Series =
                [
                    new() { Type = EChartSeriesType.Line, Name = "Matcha", Stack = "product", Data = EChartData.From(Matcha),
                            AreaStyle = new() { ["color"] = ChartColors.WithAlpha("info", 0.3) } },
                    new() { Type = EChartSeriesType.Line, Name = "Tea", Stack = "product", Data = EChartData.From(Tea),
                            AreaStyle = new() { ["color"] = ChartColors.WithAlpha("success", 0.3) } },
                ],
            };
        }
        """;

    private const string CodigoMarcas = """"
        <EChart Options="_marks" Height="350px" AriaLabel="Line with marks" />

        @code {
            private readonly EChartOptions _marks = EChartOptions.FromJson("""
                {
                  "color": ["var(--p4b-theme-primary, var(--bs-primary))", "var(--p4b-theme-warning, var(--bs-warning))"],
                  "legend": { "top": 0, "data": ["Maximum", "Minimum"] },
                  "tooltip": { "trigger": "axis", "formatter": "p4b:tooltip", "axisPointer": { "type": "none" } },
                  "xAxis": { "type": "category", "boundaryGap": false, "data": ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"],
                             "axisLabel": { "formatter": "p4b:abbr3" } },
                  "yAxis": { "type": "value", "boundaryGap": false },
                  "series": [
                    {
                      "name": "Maximum", "type": "line", "data": [10, 11, 13, 11, 12, 9, 12], "symbol": "circle", "symbolSize": 10,
                      "markPoint": { "data": [{ "type": "max", "name": "Maximum" }, { "type": "min", "name": "Minimum" }] },
                      "markLine": { "data": [{ "type": "average", "name": "Average" }] }
                    },
                    {
                      "name": "Minimum", "type": "line", "data": [1, -2, 2, 5, 3, 2, 0], "symbol": "circle", "symbolSize": 10
                    }
                  ],
                  "grid": { "right": "5%", "left": "5%", "bottom": "10%", "top": "15%" }
                }
                """);
        }
        """";

    private const string CodigoTramos = """"
        <EChart Options="_segments" Height="350px" AriaLabel="Area by segments" />

        @code {
            // The line is highlighted between the x positions 1–3 and 5–7 with visualMap pieces.
            private readonly EChartOptions _segments = EChartOptions.FromJson("""
                {
                  "tooltip": { "trigger": "axis", "formatter": "p4b:tooltip", "axisPointer": { "type": "none" } },
                  "xAxis": { "type": "category", "boundaryGap": false, "data": ["10 Oct", "11 Oct", "12 Oct", "13 Oct", "14 Oct", "15 Oct", "16 Oct", "17 Oct", "18 Oct"] },
                  "yAxis": { "type": "value", "boundaryGap": false },
                  "visualMap": {
                    "type": "piecewise", "show": false, "dimension": 0, "seriesIndex": 0,
                    "pieces": [
                      { "gt": 1, "lt": 3, "color": "rgba(var(--p4b-theme-primary-rgb, var(--bs-primary-rgb)), 0.4)" },
                      { "gt": 5, "lt": 7, "color": "rgba(var(--p4b-theme-primary-rgb, var(--bs-primary-rgb)), 0.4)" }
                    ]
                  },
                  "series": [
                    { "type": "line", "name": "Total", "smooth": 0.6, "symbol": "none",
                      "lineStyle": { "color": "var(--p4b-theme-primary, var(--bs-primary))", "width": 5 },
                      "areaStyle": {}, "data": [100, 300, 450, 300, 250, 750, 650, 550, 200] }
                  ]
                }
                """);
        }
        """";

    private const string CodigoEscalonada = """
        <EChart Options="_stepped" Height="300px" AriaLabel="Step line" />

        @code {
            private static readonly string[] Days = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
            private static readonly double[] Start = [120, 132, 101, 134, 90, 230, 210];
            private static readonly double[] Middle = [220, 282, 201, 234, 290, 430, 410];

            private readonly EChartOptions _stepped = new()
            {
                Color = [ChartColors.Danger, ChartColors.Warning, ChartColors.Primary],
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Days }],
                YAxis = [new() { Type = "value" }],
                Series =
                [
                    new() { Type = EChartSeriesType.Line, Name = "At the start", Data = EChartData.From(Start),
                            Extra = new() { ["step"] = "start" } },
                    new() { Type = EChartSeriesType.Line, Name = "In the middle", Data = EChartData.From(Middle),
                            Extra = new() { ["step"] = "middle" } },
                ],
            };
        }
        """;

    private const string CodigoDegradado = """
        <EChart Options="_gradient" Height="300px" AriaLabel="Line with gradient" />

        @code {
            private static readonly string[] Dates = ["Jun 5", "Jun 6", "Jun 7", "Jun 8", "Jun 9", "Jun 10", "Jun 11", "Jun 12", "Jun 13"];
            private static readonly double[] Values = [116, 129, 135, 86, 73, 85, 73, 68, 92];

            private readonly EChartOptions _gradient = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = Dates }],
                YAxis = [new() { Type = "value" }],
                Series = [new()
                {
                    Name = "Total", Type = EChartSeriesType.Line, ShowSymbol = false, Data = EChartData.From(Values),
                }],
                // The line color goes from red to yellow along the X axis.
                Extra = new()
                {
                    ["visualMap"] = new JsonObject
                    {
                        ["show"] = false, ["type"] = "continuous", ["dimension"] = 0,
                        ["min"] = 0, ["max"] = Values.Length - 1,
                        ["color"] = new JsonArray(ChartColors.Danger, ChartColors.Warning),
                    },
                },
            };
        }
        """;

    private const string CodigoLogaritmica = """
        <EChart Options="_logarithmic" Height="300px" AriaLabel="Logarithmic scale" />

        @code {
            private readonly EChartOptions _logarithmic = new()
            {
                Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
                XAxis = [new() { Type = "category", Data = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10"] }],
                YAxis = [new() { Type = "log" }],
                Series =
                [
                    new() { Type = EChartSeriesType.Line, Name = "Powers of 3", Data = EChartData.From([1, 3, 9, 27, 81, 243, 729, 2187, 6561]) },
                    new() { Type = EChartSeriesType.Line, Name = "Powers of 2", Data = EChartData.From([1, 2, 4, 8, 16, 32, 64, 128, 256]) },
                ],
            };
        }
        """;

    private const string CodigoDinamica = """
        @implements IAsyncDisposable
        <EChart @ref="chart" Options="_dynamic" Height="300px" AriaLabel="Live line">
          <p>New points arrive every second.</p>
        </EChart>

        @code {
            private static readonly Random Noise = new(1997);
            private readonly Queue<(DateOnly Date, double Value)> _points = new();
            private DateOnly _date = new(1997, 10, 3);
            private double _value = 500;
            private EChart? chart;
            private EChartOptions _dynamic = default!;
            private PeriodicTimer? timer;
            private Task? loop;

            protected override void OnInitialized()
            {
                for (var i = 0; i < 1000; i++)
                {
                    _points.Enqueue(NextPoint());
                }

                _dynamic = new EChartOptions
                {
                    Tooltip = new() { Trigger = "axis" },
                    XAxis = [new() { Type = "time" }],
                    YAxis = [new() { Type = "value" }],
                    Series = [new() { Id = "total", Type = EChartSeriesType.Line, Name = "Total", ShowSymbol = false, Data = PointsData() }],
                };
            }

            // Starts only with interactivity, after the first render.
            protected override void OnAfterRender(bool firstRender)
            {
                if (firstRender && RendererInfo.IsInteractive)
                {
                    timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
                    loop = UpdateAsync(timer);
                }
            }

            private async Task UpdateAsync(PeriodicTimer timer)
            {
                while (await timer.WaitForNextTickAsync())
                {
                    for (var i = 0; i < 5; i++)
                    {
                        _points.Dequeue();              // removes 5 points and adds 5
                        _points.Enqueue(NextPoint());
                    }

                    var data = PointsData();
                    await InvokeAsync(() => chart!.SetOptionAsync(
                        new EChartOptions { Series = [new() { Id = "total", Data = data }] }));
                }
            }

            public async ValueTask DisposeAsync()
            {
                timer?.Dispose();              // WaitForNextTickAsync returns false and the loop ends
                if (loop is not null) await loop;
            }

            private (DateOnly, double) NextPoint()
            {
                _date = _date.AddDays(1);
                _value += (Noise.NextDouble() * 21) - 10;
                return (_date, Math.Round(_value));
            }

            private JsonArray PointsData() =>
                [.. _points.Select(p => (JsonNode)new JsonArray(p.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), p.Value))];
        }
        """;

    private const string CodigoDataset = """"
        <EChart Options="_dataset" Height="500px" AriaLabel="Shared dataset" />

        @code {
            private readonly EChartOptions _dataset = EChartOptions.FromJson("""
                {
                  "dataset": { "source": [
                    ["product", "2012", "2013", "2014"],
                    ["Milk tea", 56.5, 82.1, 88.7],
                    ["Matcha latte", 51.1, 51.4, 55.1],
                    ["Cheese cocoa", 40.1, 62.2, 69.5]
                  ] },
                  "series": [
                    { "type": "line", "seriesLayoutBy": "row" },
                    { "type": "line", "seriesLayoutBy": "row" },
                    { "type": "line", "seriesLayoutBy": "row" },
                    { "type": "pie", "radius": "30%", "center": ["50%", "28%"],
                      "label": { "formatter": "{b}: {@2012} ({d}%)" },
                      "encode": { "itemName": "product", "value": "2012" } }
                  ]
                }
                """);
        }
        """";
}
