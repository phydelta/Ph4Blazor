using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// The <c>p4b-sortable-*</c> classes of SortableList (#33) are defined in both themes: in the Phoenix theme SCSS
/// (compiled sheet <c>phoenix.css</c>, which includes the compat layer) and in <c>ph4blazor-compat.css</c> of the Bootstrap theme,
/// with logical properties.
/// </summary>
public partial class SortableThemeResourcesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    private static readonly string HojaCompilada = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css");

    private static readonly string Compat = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css");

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

    private static string[] Clases(IStyleProvider p) =>
    [
        .. new[]
        {
            p.SortableList(Orientation.Vertical, empty: true),
            p.SortableList(Orientation.Horizontal),
            p.SortableItem(SortableItemState.Ghost, draggable: true),
            p.SortableItem(SortableItemState.Grabbed),
            p.SortableItem(SortableItemState.Hidden),
            p.SortableHandle(interactive: false),
            p.SortableMirror(),
            p.SortableDragging(),
        }
        .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
        .Distinct(StringComparer.Ordinal),
    ];

    private static HashSet<string> Definidas(string css) =>
        SelectorDeClase().Matches(Comentario().Replace(css, "")).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    [Fact]
    public void CompiledSheet_SortableClasses_AreAll()
    {
        // The CSS is generated at build time (not versioned); without Node (PhoenixSkipScss) it may not exist.
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");

        var definidas = Definidas(File.ReadAllText(HojaCompilada));

        var propias = Clases(new PhoenixStyleProvider());
        var faltan = propias.Where(c => !definidas.Contains(c)).ToArray();
        Assert.Equal(13, propias.Length);
        Assert.Empty(faltan);
    }

    [Fact]
    public void Compat_SortableClasses_AreDefinedWithBootstrapVariables()
    {
        var css = File.ReadAllText(Compat);
        var bloque = css[css.IndexOf("Sortable (#33)", StringComparison.Ordinal)..];

        var faltan = Clases(new Bootstrap5StyleProvider()).Where(c => !Definidas(css).Contains(c)).ToArray();
        Assert.Empty(faltan);
        Assert.Contains("var(--bs-tertiary-bg)", bloque, StringComparison.Ordinal);
        Assert.DoesNotContain("--phoenix-", bloque, StringComparison.Ordinal);
        Assert.DoesNotMatch(PropiedadFisica(), Comentario().Replace(bloque, ""));
    }

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right|top|bottom)\s*:")]
    private static partial Regex PropiedadFisica();
}
