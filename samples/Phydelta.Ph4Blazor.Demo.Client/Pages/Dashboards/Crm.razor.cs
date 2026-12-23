using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Charts;
using Phydelta.Ph4Blazor.Demo.Client.Textos;
using static Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards.GraficosDeLosDashboards;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards;

// Options of the charts and figures of the CRM dashboard, computed per language in OnInitialized.
public partial class Crm
{
    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CulturaLocal { get; set; }

    private TextosLocales T => new(Localizador, CulturaLocal);

    private EChartOptions _contactos = default!;
    private EChartOptions _origenes = default!;
    private EChartOptions _clics = default!;
    private EChartOptions _embudo = default!;
    private EChartOptions _objetivo = default!;

    private double _contactosDeLaSemana;
    private double _clicsTotales;
    private decimal _totalAcuerdos;
    private decimal _ganados;

    private IEnumerable<(string Origen, double Contactos, string Tono)> Origenes =>
        DatosDeLosDashboards.ContactosPorOrigen.Select(o => (T[o.Origen], o.Contactos, o.Tono));

    protected override void OnInitialized()
    {
        _contactosDeLaSemana = DatosDeLosDashboards.ContactosDeLaSemana.Sum();
        _totalAcuerdos = DatosDeLosDashboards.Acuerdos.Sum(a => a.Importe);
        _ganados = DatosDeLosDashboards.Acuerdos.Single(a => a.Etapa == "EtapaGanado").Importe;
        var (busqueda, redes) = DatosDeLosDashboards.ClicsEnAnuncios;
        _clicsTotales = busqueda.Sum() + redes.Sum();

        _contactos = new()
        {
            Tooltip = TooltipDeEje("shadow"),
            Grid = Rejilla(),
            XAxis = [EjeDeCategorias(UltimosSieteDias(T.CulturaDeLosFormatos))],
            YAxis = [EjeDeValores()],
            Series = [Barras(T["Contactos"], DatosDeLosDashboards.ContactosDeLaSemana, ChartColors.Primary)],
        };

        _origenes = Anillo(T["ContactosPorOrigen"], Origenes.Select(o => (o.Origen, o.Contactos, ChartColors.Theme(o.Tono))), radioInterior: "55%");

        var meses = UltimosDoceMeses(T.CulturaDeLosFormatos);
        _clics = new()
        {
            Tooltip = TooltipDeEje(),
            Legend = new() { Data = [T["CampanaBusqueda"], T["CampanaRedes"]], Bottom = "0" },
            Grid = Rejilla(abajo: "14%"),
            XAxis = [EjeDeCategorias(meses, boundaryGap: false)],
            YAxis = [EjeDeValores()],
            Series =
            [
                Linea(T["CampanaBusqueda"], busqueda, "primary", area: true),
                Linea(T["CampanaRedes"], redes, "warning", area: true),
            ],
        };

        // Funnel as centered horizontal bars: more readable than ECharts' "funnel" with few stages.
        var embudo = DatosDeLosDashboards.Embudo;
        _embudo = new()
        {
            Tooltip = TooltipDeEje("shadow"),
            Grid = Rejilla(arriba: "2%"),
            XAxis = [EjeDeValores(mostrar: false)],
            YAxis = [EjeDeCategorias(embudo.Select(e => T[e.Etapa]).Reverse())],
            Series =
            [
                new()
                {
                    Name = T["Leads"],
                    Type = EChartSeriesType.Bar,
                    Data = EChartData.From(embudo.Select(e => e.Leads).Reverse()),
                    ItemStyle = new() { ["color"] = ChartColors.Info, ["borderRadius"] = new JsonArray(0, 4, 4, 0) },
                    Label = new() { ["show"] = true, ["position"] = "right", ["color"] = ChartColors.TertiaryColor },
                    Extra = new() { ["barWidth"] = "60%" },
                },
            ],
        };

        var objetivo = DatosDeLosDashboards.ObjetivoDeIngresos;
        _objetivo = new()
        {
            Tooltip = TooltipDeEje("shadow"),
            Legend = new() { Data = [T["Objetivo"], T["Real"]], Bottom = "0" },
            Grid = Rejilla(abajo: "12%"),
            XAxis = [EjeDeCategorias(objetivo.Select(o => T[o.Pais]))],
            YAxis = [EjeDeValores()],
            Series =
            [
                Barras(T["Objetivo"], objetivo.Select(o => o.Objetivo), ChartColors.WithAlpha("primary", 0.3), ancho: "25%"),
                Barras(T["Real"], objetivo.Select(o => o.Real), ChartColors.Primary, ancho: "25%"),
            ],
        };
    }

    private double Porcentaje(decimal importe) => (double)(importe / _totalAcuerdos * 100);

    private string Fecha(int haceDias) => haceDias switch
    {
        0 => T["Hoy"],
        1 => T["Ayer"],
        _ => DateTime.Today.AddDays(-haceDias).ToString("M", T.CulturaDeLosFormatos),
    };
}
