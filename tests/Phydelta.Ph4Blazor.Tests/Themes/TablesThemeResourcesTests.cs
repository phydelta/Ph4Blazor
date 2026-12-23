using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// The Table and DataTable classes (#31) exist in both themes: in Bootstrap, in <c>bootstrap.css</c> or in the layer
/// <c>ph4blazor-compat.css</c>; in the Phoenix theme, in the compiled sheet (<c>phoenix.css</c>), which includes the shared compat layer with the <c>p4b-*</c> ones.
/// </summary>
public partial class TablesThemeResourcesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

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

    private static string Leer(params string[] ruta) => Comentario().Replace(File.ReadAllText(Path.Combine([Raiz, .. ruta])), "");

    private static HashSet<string> Definidas(string css) =>
        SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    /// <summary>All the table classes a provider can return.</summary>
    private static IEnumerable<string> ClasesDeTablas(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.Table(Color.Dark, true, true, true, true, true, true), p.TableActive(), p.TableCaptionTop(),
            p.DataTable(loading: true), p.DataTableTable(), p.DataTableToolbar(), p.DataTableBulkActions(),
            p.DataTableSortButton(DataTableSortDirection.Ascending), p.DataTableSortButton(DataTableSortDirection.Descending),
            p.DataTableSortOrder(), p.DataTableCheckCell(), p.DataTableCheck(), p.DataTableStatus(), p.DataTableFooter(),
            p.DataTableInfo(), p.DataTableViewAll(), p.DataTablePagination(),
        };
        cadenas.AddRange(Enum.GetValues<Breakpoint>().Select(p.TableResponsive));
        cadenas.AddRange(Enum.GetValues<Color>().Where(c => c.IsThemeColor()).Select(p.TableVariant));
        cadenas.AddRange(Enum.GetValues<Alignment>().SelectMany(a => new[] { p.DataTableCell(a), p.DataTableHeaderCell(a) }));

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }

    [Fact]
    public void BootstrapTheme_TableClasses_AreInBootstrapOrCompatLayer()
    {
        var definidas = Definidas(Leer("src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "bootstrap.css")
            + Leer("src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css"));

        var faltan = ClasesDeTablas(new Bootstrap5StyleProvider()).Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void PhoenixTheme_TableClasses_AreInCompiledSheet()
    {
        var definidas = Definidas(Leer("src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css"));

        var faltan = ClasesDeTablas(new PhoenixStyleProvider()).Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void PhoenixTheme_OwnTableClasses_AreInCompiledSheet()
    {
        var hoja = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css");
        Assert.SkipUnless(File.Exists(hoja), "phoenix.css no está compilado.");
        var propias = ClasesDeTablas(new PhoenixStyleProvider()).Where(c => c.StartsWith("p4b-", StringComparison.Ordinal)).ToArray();
        var definidas = Definidas(Leer("src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css"));

        Assert.Equal(7, propias.Length);
        Assert.All(propias, c => Assert.Contains(c, definidas));
    }

    [Fact]
    public void CompatLayer_Tables_OwnSectionWithArrowsAndWithoutPhysicalProperties()
    {
        var compat = File.ReadAllText(Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css"));
        var seccion = compat[compat.IndexOf("Table and DataTable (#31)", StringComparison.Ordinal)..];

        Assert.Contains(".p4b-data-table-sort-asc::after", seccion, StringComparison.Ordinal);
        Assert.Contains("data:image/svg+xml;base64,", seccion, StringComparison.Ordinal);
        Assert.Contains("prefers-reduced-motion", seccion, StringComparison.Ordinal);
        Assert.DoesNotMatch(PropiedadFisica(), seccion);
    }

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right)\s*:")]
    private static partial Regex PropiedadFisica();
}
