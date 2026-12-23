using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// The LinkPreview rules (#107) are in the hand-written sheets of both themes (<c>ph4blazor.css</c> of the Phoenix theme
/// and <c>ph4blazor-compat.css</c> of Bootstrap), with logical properties and respecting <c>prefers-reduced-motion</c>.
/// </summary>
public class LinkPreviewThemeResourcesTests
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

    public static TheoryData<string, string> Hojas => new()
    {
        { Path.Combine("src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "ph4blazor.css"), nameof(PhoenixStyleProvider) },
        { Path.Combine("src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css"), nameof(Bootstrap5StyleProvider) },
    };

    [Theory]
    [MemberData(nameof(Hojas))]
    public void Sheet_LinkPreviewRules_AreDefined(string hoja, string proveedor)
    {
        IStyleProvider p = proveedor == nameof(PhoenixStyleProvider) ? new PhoenixStyleProvider() : new Bootstrap5StyleProvider();
        var css = File.ReadAllText(Path.Combine(Raiz, hoja));
        var inicio = css.IndexOf("LinkPreview (#107)", StringComparison.Ordinal);
        // Up to the section of the next component (its header comment carries "(#N)"), if there is one.
        var siguiente = System.Text.RegularExpressions.Regex.Match(css[(inicio + 1)..], @"/\*[^*]*?\(#\d+\)");
        var bloque = siguiente.Success ? css.Substring(inicio, siguiente.Index + 1) : css[inicio..];

        Assert.Equal("p4b-link-preview popover", p.LinkPreviewPanel());
        Assert.Contains(".p4b-link-preview.popover {", bloque, StringComparison.Ordinal);
        Assert.Contains(".p4b-link-preview-loading {", bloque, StringComparison.Ordinal);
        Assert.Contains("@media (prefers-reduced-motion: reduce)", bloque, StringComparison.Ordinal);
        Assert.Contains("max-inline-size:", bloque, StringComparison.Ordinal);
        Assert.DoesNotContain("max-width:", bloque, StringComparison.Ordinal);
    }
}
