using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// Styles of DiffView and MergeView (#69) in both themes: the Phoenix theme has no diff, so the p4b-diff-* and
/// p4b-merge-* classes go in their own layer (ph4blazor-compat.css, which the Phoenix theme includes in the compiled sheet) with the
/// variables of each theme. Own class so as not to touch the partials of each theme's resources.
/// </summary>
public partial class DiffsResourcesTests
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

    private static string RecursoBootstrap(string ruta) => File.ReadAllText(Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap",
        "wwwroot", ruta[BootstrapThemeAssets.BasePath.Length..].Replace('/', Path.DirectorySeparatorChar)));

    private static string SinComentarios(string css) => Comentario().Replace(css, "");

    private static HashSet<string> Definidas(string css) =>
        SelectorDeClase().Matches(SinComentarios(css)).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    internal static IEnumerable<string> ClasesDeDiferencias(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.MergeView(), p.MergeView(lineNumbers: false), p.DiffToolbar(), p.DiffStats(), p.DiffStat(true), p.DiffStat(false),
            p.DiffHeader(), p.DiffHeaderCell(), p.DiffHeaderTitle(), p.DiffHeaderMeta(), p.DiffBody(), p.DiffBody(true),
            p.DiffRow(), p.DiffWord(true), p.DiffWord(false), p.DiffGap(), p.DiffGapToggle(), p.DiffEmpty(),
            p.MergeToolbar(false), p.MergeToolbar(true), p.MergeToolbarLabel(), p.MergeStatus(false), p.MergeStatus(true),
            p.MergeResult(), p.MergeResultTitle(), p.MergeResultCode(),
        };

        foreach (var vista in Enum.GetValues<DiffViewMode>())
        {
            cadenas.Add(p.DiffView(vista, true));
            cadenas.Add(p.DiffView(vista, false));
        }

        foreach (var estado in Enum.GetValues<DiffCellKind>())
        {
            cadenas.Add(p.DiffLineNumber(estado));
            cadenas.Add(p.DiffMarker(estado));
            cadenas.Add(p.DiffCode(estado));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }

    [Fact]
    public void Bootstrap_DifferencesClasses_AreInBootstrapOrCompatLayer()
    {
        var definidas = Definidas(RecursoBootstrap(BootstrapThemeAssets.Stylesheet) + RecursoBootstrap(BootstrapThemeAssets.CompatStylesheet));

        var faltan = ClasesDeDiferencias(new Bootstrap5StyleProvider()).Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void Bootstrap_CompatLayer_WithHeaderThemeVariablesAndLogicalProperties()
    {
        var compat = RecursoBootstrap(BootstrapThemeAssets.CompatStylesheet);
        var inicio = compat.IndexOf("Diff (#69): DiffView and MergeView", StringComparison.Ordinal);
        Assert.True(inicio > 0);
        var seccion = SinComentarios(compat[inicio..]);

        foreach (var variable in new[] { "var(--bs-success-bg-subtle)", "var(--bs-danger-bg-subtle)", "var(--bs-warning-bg-subtle)", "var(--bs-font-monospace)" })
        {
            Assert.Contains(variable, seccion, StringComparison.Ordinal);
        }

        Assert.Contains("details[open] > .p4b-diff-gap-toggle::before", seccion, StringComparison.Ordinal);
        Assert.Contains("@media (forced-colors: active)", seccion, StringComparison.Ordinal);
        Assert.DoesNotMatch(PropiedadFisica(), seccion);
        Assert.DoesNotContain("--phoenix-", seccion, StringComparison.Ordinal);
    }

    [Fact]
    public void Phoenix_OwnClasses_AreInCompiledSheet()
    {
        var css = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css");
        Assert.SkipUnless(File.Exists(css), "phoenix.css no está compilado.");
        var definidas = Definidas(File.ReadAllText(css));

        var faltan = ClasesDeDiferencias(new PhoenixStyleProvider())
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal) && !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right)\s*:")]
    private static partial Regex PropiedadFisica();
}
