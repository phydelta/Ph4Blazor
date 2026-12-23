using System.Globalization;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Charts;
using Phydelta.Ph4Blazor.Demo.Client.Textos;
using static Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards.GraficosDeLosDashboards;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Dashboards;

// Options of the charts and figures of the projects dashboard, computed per language in OnInitialized.
public partial class Proyectos
{
    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CulturaLocal { get; set; }

    private TextosLocales T => new(Localizador, CulturaLocal);

    private EChartOptions _incidencias = default!;
    private EChartOptions _burndown = default!;

    // The list is checked: each instance of the page has its own.
    private readonly List<TareaPendiente> _pendientes = DatosDeLosDashboards.CrearPendientes();

    private static readonly string[] Asistentes = ["Nora Valle", "Alba Prieto", "Dario Caballero"];

    private bool _apuntado;
    private int _tareasTotales;
    private int _retrasados;
    private int _personas;
    private double _incidenciasTotales;

    protected override void OnInitialized()
    {
        var proyectos = DatosDeLosDashboards.Proyectos;
        _tareasTotales = proyectos.Sum(p => p.Tareas);
        _retrasados = proyectos.Count(p => p.Estado == EstadoDeProyecto.Retrasado);
        _personas = proyectos.SelectMany(p => p.Equipo).Distinct(StringComparer.Ordinal).Count();
        _incidenciasTotales = DatosDeLosDashboards.IncidenciasPorTipo.Sum(i => i.Incidencias);

        var incidencias = Anillo(T["Incidencias"],
            DatosDeLosDashboards.IncidenciasPorTipo.Select(i => (T[i.Tipo], i.Incidencias, i.Color)), radioInterior: "50%");
        incidencias.Legend = new() { Orient = "vertical", Right = "0", Top = "middle" };
        incidencias.Series![0].Center = new System.Text.Json.Nodes.JsonArray("35%", "50%");
        _incidencias = incidencias;

        // Burndown: what remains at the end of each day against the ideal line (from the pending work on day 0 down to 0).
        var real = DatosDeLosDashboards.Burndown;
        var dias = real.Length - 1;
        var ideal = Enumerable.Range(0, real.Length).Select(d => Math.Round(real[0] * (dias - d) / dias, 1));
        _burndown = new()
        {
            Tooltip = TooltipDeEje(),
            Legend = new() { Data = [T["Real"], T["Ideal"]], Bottom = "0" },
            Grid = Rejilla(abajo: "12%"),
            XAxis = [EjeDeCategorias(Enumerable.Range(0, real.Length).Select(d => T["Dia", d]), boundaryGap: false)],
            YAxis = [EjeDeValores(formato: null)],
            Series =
            [
                Linea(T["Real"], real, "primary", area: true),
                Linea(T["Ideal"], ideal, "secondary", discontinua: true),
            ],
        };
    }

    private string EstadoTexto(Proyecto proyecto) => T[$"Estado{proyecto.Estado}"];

    private static Color TonoDe(EstadoDeProyecto estado) => estado switch
    {
        EstadoDeProyecto.EnCurso => Color.Primary,
        EstadoDeProyecto.Retrasado => Color.Danger,
        EstadoDeProyecto.Terminado => Color.Success,
        _ => Color.Warning,
    };

    // Short date relative to today ("12 de enero" / "January 12").
    private string Fecha(int enDias) => DateTime.Today.AddDays(enDias).ToString("M", T.CulturaDeLosFormatos);

    private string Vence(int enDias) => enDias switch
    {
        < 0 => T.Plural("VencidaHace", -enDias),
        0 => T["VenceHoy"],
        1 => T["VenceManana"],
        _ => T.Plural("VenceEn", enDias),
    };

    private string Hace(int minutos) => minutos switch
    {
        < 60 => T.Plural("HaceMinutos", minutos),
        < 1_440 => T.Plural("HaceHoras", minutos / 60),
        _ => T.Plural("HaceDias", minutos / 1_440),
    };
}
