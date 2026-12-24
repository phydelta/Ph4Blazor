using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// Classes of the visualization components (#32) in the Bootstrap theme: all those emitted by
/// <see cref="Bootstrap5StyleProvider"/> are in <c>bootstrap.css</c> or in <c>ph4blazor-compat.css</c>.
/// </summary>
public partial class VisualizationThemeResourcesTests
{
    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }

    private static string Leer(string proyecto, string basePath, string ruta) =>
        Comentario().Replace(File.ReadAllText(Path.Join(RaizDelRepositorio(), "src", proyecto, "wwwroot",
            ruta[basePath.Length..].Replace('/', Path.DirectorySeparatorChar))), "");

    private static string CssBootstrap() =>
        Leer("Phydelta.Ph4Blazor.Themes.Bootstrap", BootstrapThemeAssets.BasePath, BootstrapThemeAssets.Stylesheet)
        + Leer("Phydelta.Ph4Blazor.Themes.Bootstrap", BootstrapThemeAssets.BasePath, BootstrapThemeAssets.CompatStylesheet);

    private static string CssCompat() =>
        Leer("Phydelta.Ph4Blazor.Themes.Bootstrap", BootstrapThemeAssets.BasePath, BootstrapThemeAssets.CompatStylesheet);

    private static IEnumerable<string> Clases(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.Timeline(), p.TimelineItem(), p.TimelineItemRow(), p.TimelineMarkerColumn(), p.TimelineMarker(), p.TimelineIcon(),
            p.TimelineIconContent(), p.TimelineBar(), p.TimelineBodyColumn(), p.TimelineHeader(), p.TimelineTitleGroup(),
            p.TimelineTitle(), p.TimelineTime(), p.TimelineTimeIcon(), p.TimelineByline(), p.TimelineContent(),
            p.TreeView(), p.TreeViewGroup(), p.TreeViewItem(), p.TreeViewRow(true, true, true), p.TreeViewRow(false),
            p.TreeViewSummary(), p.TreeViewText(), p.TreeViewIcon(), p.TreeViewCheckbox(), p.TreeViewBadge(),
            p.StatCardBody(), p.StatCardHeader(),
            p.EmptyState(), p.EmptyStateIcon(), p.EmptyStateImage(true), p.EmptyStateImage(false), p.EmptyStateTitle(),
            p.EmptyStateDescription(), p.EmptyStateActions(),
            p.SectionTitle(), p.SectionTitleIcon(), p.SectionTitleBody(), p.SectionTitleText(), p.SectionTitleSubtitle(),
            p.CountUp(), p.TypedText(), p.TypedTextCursor(),
        };

        foreach (var color in Enum.GetValues<Color>().Where(c => c.IsThemeColor()))
        {
            cadenas.AddRange([p.TimelineIconContent(color), p.TreeViewDot(color), p.StatCardTrend(color),
                p.SectionTitleHeading(color), p.SectionTitleLine(color)]);
        }

        foreach (var disposicion in Enum.GetValues<StatCardLayout>())
        {
            cadenas.AddRange([p.StatCard(disposicion), p.StatCardIcon(disposicion, Color.Primary), p.StatCardTitle(disposicion),
                p.StatCardValue(disposicion), p.StatCardSubtitle(disposicion)]);
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }

    private static HashSet<string> Definidas(string css) =>
        SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    [Fact]
    public void Bootstrap5StyleProvider_VisualizationClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var definidas = Definidas(CssBootstrap());

        var faltan = Clases(new Bootstrap5StyleProvider()).Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
    }

    [Theory]
    [InlineData(".p4b-timeline > :last-child")]
    [InlineData("details[open] > .p4b-treeview-summary::after")]
    [InlineData(".p4b-treeview-toggle.p4b-treeview-expanded::after")]
    [InlineData("[dir=\"rtl\"] .p4b-treeview-toggle::after")]
    [InlineData("@keyframes p4b-typed-blink")]
    [InlineData("@media (prefers-reduced-motion: reduce)")]
    public void Stylesheets_Visualization_CoverLastItemRtlArrowAndReducedMotion(string regla)
    {
        Assert.Contains(regla, CssCompat(), StringComparison.Ordinal);
    }

    [Fact]
    public void Sheets_Visualization_UseBootstrapVariables()
    {
        Assert.Contains("var(--bs-border-color)", CssCompat(), StringComparison.Ordinal);
    }

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();
}
