using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Demo.Client.Textos;
using Phydelta.Ph4Blazor.Charts;
using static Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards.GraficosDeLosDashboards;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards;

// Options of the charts and figures of the e-commerce dashboard. The texts come from T, so everything is computed in
// OnInitialized, per language.
public partial class Comercio
{
    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CulturaLocal { get; set; }

    private TextosLocales T => new(Localizador, CulturaLocal);

    private EChartOptions _ventas = default!;
    private EChartOptions _pedidos = default!;
    private EChartOptions _clientes = default!;
    private EChartOptions _cupones = default!;
    private EChartOptions _pago = default!;
    private EChartOptions _regiones = default!;
    private EChartOptions _prevision = default!;
    private EChartOptions _repiten = default!;

    private double _ventasDelMes;
    private double _variacionVentas;
    private double _pedidosDeLaSemana;
    private double _clientesDeLaSemana;

    private IEnumerable<(string Nombre, double Porcentaje, string Tono)> Cupones =>
        DatosDeLosDashboards.Cupones.Select(c => (T[c.Cupon], c.Porcentaje, c.Tono));

    protected override void OnInitialized()
    {
        var (esteMes, mesAnterior) = DatosDeLosDashboards.VentasDiarias;
        _ventasDelMes = esteMes.Sum();
        _variacionVentas = Math.Round(((_ventasDelMes / mesAnterior.Sum()) - 1) * 100, 1);
        _pedidosDeLaSemana = DatosDeLosDashboards.PedidosDeLaSemana.Sum();
        _clientesDeLaSemana = DatosDeLosDashboards.ClientesDeLaSemana.Sum();

        _ventas = new()
        {
            Tooltip = TooltipDeEje(),
            Legend = new() { Data = [T["EsteMes"], T["MesAnterior"]], Bottom = "0" },
            Grid = Rejilla(abajo: "12%"),
            XAxis = [EjeDeCategorias(Enumerable.Range(1, esteMes.Length).Select(d => d.ToString(T.CulturaDeLosFormatos)), boundaryGap: false)],
            YAxis = [EjeDeValores()],
            Series =
            [
                Linea(T["EsteMes"], esteMes, "primary", area: true),
                Linea(T["MesAnterior"], mesAnterior, "info", discontinua: true),
            ],
        };

        var dias = UltimosSieteDias(T.CulturaDeLosFormatos);
        _pedidos = Mini(new()
        {
            XAxis = [EjeDeCategorias(dias, mostrar: false)],
            YAxis = [EjeDeValores(mostrar: false)],
            Series = [Barras(T["Pedidos"], DatosDeLosDashboards.PedidosDeLaSemana, ChartColors.Primary, ancho: "50%")],
        });
        _clientes = Mini(new()
        {
            XAxis = [EjeDeCategorias(dias, boundaryGap: false, mostrar: false)],
            YAxis = [EjeDeValores(mostrar: false)],
            Series = [Linea(T["ClientesNuevos"], DatosDeLosDashboards.ClientesDeLaSemana, "success", area: true)],
        });

        _cupones = Anillo(T["Cupones"], Cupones.Select(c => (c.Nombre, c.Porcentaje, ChartColors.Theme(c.Tono))));
        _pago = Anillo(T["ClientesDePago"],
        [
            (T["DePago"], DatosDeLosDashboards.ClientesDePago, ChartColors.Primary),
            (T["SinPago"], 100 - DatosDeLosDashboards.ClientesDePago, ChartColors.SecondaryBg),
        ], radioInterior: "75%");

        var regiones = DatosDeLosDashboards.Regiones.Reverse().ToArray();
        _regiones = new()
        {
            Tooltip = TooltipDeEje("shadow"),
            Grid = Rejilla(arriba: "2%"),
            XAxis = [EjeDeValores()],
            YAxis = [EjeDeCategorias(regiones.Select(r => T[r.Pais]))],
            Series =
            [
                new()
                {
                    Name = T["ColumnaUsuarios"],
                    Type = EChartSeriesType.Bar,
                    Data = EChartData.From(regiones.Select(r => (double)r.Usuarios)),
                    ItemStyle = new() { ["color"] = ChartColors.Info, ["borderRadius"] = new JsonArray(0, 4, 4, 0) },
                    Extra = new() { ["barWidth"] = "55%" },
                },
            ],
        };

        var meses = UltimosDoceMeses(T.CulturaDeLosFormatos);
        var (prevision, real) = DatosDeLosDashboards.PrevisionFrenteAReal;
        _prevision = new()
        {
            Tooltip = TooltipDeEje("shadow"),
            Legend = new() { Data = [T["Real"], T["Prevision"]], Bottom = "0" },
            Grid = Rejilla(abajo: "12%"),
            XAxis = [EjeDeCategorias(meses)],
            YAxis = [EjeDeValores()],
            Series =
            [
                Barras(T["Real"], real, ChartColors.Primary, ancho: "25%"),
                Barras(T["Prevision"], prevision, ChartColors.WithAlpha("primary", 0.3), ancho: "25%"),
            ],
        };

        var (segunda, tercera, cuarta) = DatosDeLosDashboards.ClientesQueRepiten;
        _repiten = new()
        {
            Tooltip = TooltipDeEje(),
            Legend = new() { Data = [T["SegundaCompra"], T["TerceraCompra"], T["CuartaCompra"]], Bottom = "0" },
            Grid = Rejilla(abajo: "12%"),
            XAxis = [EjeDeCategorias(meses, boundaryGap: false)],
            YAxis = [EjeDeValores(formato: null)],
            Series =
            [
                Linea(T["SegundaCompra"], segunda, "primary"),
                Linea(T["TerceraCompra"], tercera, "info"),
                Linea(T["CuartaCompra"], cuarta, "success"),
            ],
        };
    }

    private string EstadoTexto(Resena resena) => T[$"Estado{resena.Estado}"];

    private static Color TonoDe(EstadoDeResena estado) => estado switch
    {
        EstadoDeResena.Aprobada => Color.Success,
        EstadoDeResena.Pendiente => Color.Warning,
        _ => Color.Danger,
    };

    // Small chart inside a StatCard: no margins, axes or legend.
    private static EChartOptions Mini(EChartOptions opciones)
    {
        opciones.Tooltip = TooltipDeEje("none");
        opciones.Grid = new() { Left = "0", Right = "0", Top = "4", Bottom = "0" };
        return opciones;
    }
}
