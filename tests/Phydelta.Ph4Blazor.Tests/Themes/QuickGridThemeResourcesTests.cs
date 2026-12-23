using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Integrations.QuickGrid;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// Styles of QuickGrid (#88) in both themes: the classes emitted by <see cref="IStyleProvider"/> exist (in
/// <c>bootstrap.css</c> + <c>ph4blazor-compat.css</c> and in <c>phoenix.css</c>, which includes the same compat layer), QuickGrid's own classes that are styled are in both sheets, and each
/// rule of the compat layer wins over QuickGrid's isolated CSS by specificity (it starts with <c>table.p4b-quickgrid.quickgrid</c> or with the
/// pager container) without <c>!important</c> or physical properties.
/// </summary>
public partial class QuickGridThemeResourcesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    /// <summary>QuickGrid markup classes (and those of the Themed* columns) that the themes style.</summary>
    private static readonly string[] ClasesDeQuickGrid =
    [
        "quickgrid", "col-header-content", "col-title", "sort-indicator", "col-sort-asc", "col-sort-desc",
        "col-options-button", "col-options", "col-width-draghandle", "col-justify-start", "col-justify-center",
        "col-justify-end", "loading", "grid-cell-placeholder", "paginator", "go-first", "go-previous", "go-next", "go-last",
    ];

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

    private static string Compat() => Leer("src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css");

    private static string SeccionCompat()
    {
        var compat = File.ReadAllText(Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css"));
        var titulo = compat.IndexOf("QuickGrid (#88)", StringComparison.Ordinal);
        // The section ends at the header of the next one (those of later components come after).
        var finDeLaCabecera = compat.IndexOf('\n', compat.IndexOf('\n', titulo) + 1);
        var siguiente = Cabecera().Match(compat, finDeLaCabecera);
        var inicio = compat.LastIndexOf("/*", titulo, StringComparison.Ordinal);
        return Comentario().Replace(compat[inicio..(siguiente.Success ? siguiente.Index : compat.Length)], "");
    }

    /// <summary>All the QuickGrid classes a provider can return.</summary>
    private static IEnumerable<string> ClasesDelProveedor(IStyleProvider p) =>
        new[]
        {
            p.QuickGrid(Color.Dark, true, true, true, true, true, true, true, true), p.QuickGrid(), p.QuickGridEmpty(),
            p.QuickGridPaginator(), p.QuickGridPaginatorSummary(), p.QuickGridPaginatorPagination(), p.QuickGridNativePaginator(),
        }.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();

    [Fact]
    public void BootstrapTheme_ProviderClasses_AreInBootstrapOrCompatLayer()
    {
        var definidas = Definidas(Leer("src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "bootstrap.css") + Compat());

        var faltan = ClasesDelProveedor(new Bootstrap5StyleProvider()).Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void PhoenixTheme_ProviderClasses_AreInCompiledSheet()
    {
        var definidas = DefinidasEnPhoenix();

        var faltan = ClasesDelProveedor(new PhoenixStyleProvider()).Where(c => !definidas.Contains(c)).Order(StringComparer.Ordinal).ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void TwoThemes_OwnAndQuickGridClasses_DefinedInSectionAndCompiledSheet()
    {
        var propias = ClasesDelProveedor(new PhoenixStyleProvider()).Where(c => c.StartsWith("p4b-", StringComparison.Ordinal)).ToArray();
        var esperadas = propias.Concat(ClasesDeQuickGrid).ToArray();

        Assert.Equal(["p4b-quickgrid", "p4b-quickgrid-resizable", "p4b-quickgrid-empty", "p4b-quickgrid-paginator"], propias);
        var compat = Definidas(SeccionCompat());
        var phoenix = DefinidasEnPhoenix();
        Assert.All(esperadas, c => Assert.Contains(c, compat));
        Assert.All(esperadas, c => Assert.Contains(c, phoenix));
    }

    [Fact]
    public void Compat_Rules_WinOverIsolatedCssWithoutImportantOrPhysicalProperties()
    {
        var css = SeccionCompat();
        var selectores = Selectores(css);

        Assert.NotEmpty(selectores);
        Assert.All(selectores, s => Assert.Matches(InicioValido(), s));
        Assert.DoesNotContain("!important", css, StringComparison.Ordinal);
        Assert.DoesNotMatch(PropiedadFisica(), css);
        Assert.Contains("prefers-reduced-motion", css, StringComparison.Ordinal);
        Assert.Contains("mask", css, StringComparison.Ordinal);
    }

    [Fact]
    public void Compat_OnlyBootstrapVariables()
    {
        var seccion = SeccionCompat();

        Assert.Contains("var(--bs-", seccion, StringComparison.Ordinal);
        Assert.DoesNotContain("--phoenix-", seccion, StringComparison.Ordinal);
    }

    // The Phoenix theme CSS is generated at build time (not versioned); without Node (PhoenixSkipScss) it may not exist.
    private static HashSet<string> DefinidasEnPhoenix()
    {
        var hoja = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css");
        Assert.SkipUnless(File.Exists(hoja), "phoenix.css no está compilado.");
        return Definidas(Leer("src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css"));
    }

    // Selectors of each rule (what comes before each "{", separated by commas), without @media or @-rules.
    private static string[] Selectores(string css) =>
        [.. Regla().Matches(css.Replace("#{$prefix}", "phoenix-", StringComparison.Ordinal))
            .Select(m => m.Groups[1].Value.Trim())
            .Where(s => !s.StartsWith('@'))
            .SelectMany(s => s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))];

    [GeneratedRegex(@"(?:^|[;}])\s*([^;{}]+)\{", RegexOptions.Multiline)]
    private static partial Regex Regla();

    [GeneratedRegex(@"^(?:table\.p4b-quickgrid(?:-resizable|-empty)?\.quickgrid|\.p4b-quickgrid-paginator div\.paginator|\[dir=""?rtl""?\] \.p4b-quickgrid-paginator div\.paginator)\b")]
    private static partial Regex InicioValido();

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    // Header line of a section of the sheet: "/* ----…" or "/* ====…".
    [GeneratedRegex(@"^/\* [-=]{10,}", RegexOptions.Multiline)]
    private static partial Regex Cabecera();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right)\s*:")]
    private static partial Regex PropiedadFisica();
}
