using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// Parity of the demo with the module documentation pages of the Phoenix theme template (#38): the table of
/// <c>docs/theme.md</c> has the 80 pages of <c>src/pug/modules/</c>, each with a demo route that exists or
/// with the reason it does not have one.
/// </summary>
public partial class ParityWithModulesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    // The 80 pages of src/pug/modules/ of the v1.23.0 template (without the _*.pug partials).
    private static readonly string[] Modulos =
    [
        .. new[]
        {
            "accordion", "alerts", "avatar", "badge", "breadcrumb", "button", "calendar", "card", "carousel/bootstrap",
            "carousel/swiper", "chat-widget", "collapse", "dhtmlx-gantt", "dropdown", "list-group", "modal",
            "navs-and-tabs/navbar", "navs-and-tabs/navs", "navs-and-tabs/tabs", "offcanvas", "pagination", "placeholder",
            "popovers", "progress-bar", "scrollspy", "sortable", "spinners", "toast", "tooltips", "typed-text",
        }.Select(p => "components/" + p),
        .. new[]
        {
            "bar-charts", "candlestick-charts", "gauge-chart", "geo-map", "heatmap-charts", "how-to-use", "line-charts",
            "pie-charts", "radar-charts", "scatter-charts",
        }.Select(p => "echarts/" + p),
        .. new[]
        {
            "advance/advance-select", "advance/date-picker", "advance/editor", "advance/emoji-button",
            "advance/file-uploader", "advance/range", "advance/rating", "basic/checks", "basic/floating-labels",
            "basic/form-control", "basic/input-group", "basic/layout", "basic/range", "basic/select", "validation", "wizard",
        }.Select(p => "forms/" + p),
        "icons/feather", "icons/font-awesome", "icons/unicons",
        "tables/advance-tables", "tables/basic-tables", "tables/bulk-select",
        .. new[]
        {
            "background", "borders", "colors", "display", "flex", "float", "grid", "interactions", "opacity", "overflow",
            "position", "shadows", "sizing", "spacing", "stacks", "typography", "vertical-align", "visibility",
        }.Select(p => "utilities/" + p),
    ];

    [Fact]
    public void Table_HasAllModulesPages()
    {
        var filas = Filas().Select(f => f.Modulo).ToList();

        Assert.Equal(80, Modulos.Length);
        Assert.Equal(Modulos.Order(StringComparer.Ordinal), filas.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Table_EachPageHasExistingRouteOrReason()
    {
        var rutas = Http.PaginasDeLaDemo.Rutas.Select(r => "/" + r).ToHashSet(StringComparer.Ordinal);

        var mal = Filas()
            .Where(f => f.Ruta is null ? string.IsNullOrWhiteSpace(f.Notas) : !rutas.Contains(f.Ruta))
            .Select(f => $"{f.Modulo} → {f.Ruta ?? "— (sin motivo)"}")
            .Concat(Filas().SelectMany(f => RutaEnNotas().Matches(f.Notas).Select(m => (f.Modulo, Ruta: m.Groups[1].Value)))
                .Where(n => !rutas.Contains(n.Ruta))
                .Select(n => $"{n.Modulo}: la nota cita {n.Ruta}, que no existe"))
            .ToList();

        Assert.True(mal.Count == 0, string.Join('\n', mal));
    }

    private static IEnumerable<(string Modulo, string? Ruta, string Notas)> Filas() =>
        File.ReadAllLines(Path.Combine(Raiz, "docs", "theme.md"))
            .Select(l => Fila().Match(l))
            .Where(m => m.Success)
            .Select(m => (m.Groups["modulo"].Value, m.Groups["ruta"].Success ? m.Groups["ruta"].Value : null, m.Groups["notas"].Value.Trim()));

    [GeneratedRegex(@"^\| `(?<modulo>(?:components|echarts|forms|icons|tables|utilities)/[\w/-]+)` \| (?:`(?<ruta>/[\w/-]*)`|—) \|(?<notas>.*)\|$")]
    private static partial Regex Fila();

    [GeneratedRegex(@"`(/[\w/-]+)`")]
    private static partial Regex RutaEnNotas();

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }
        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
