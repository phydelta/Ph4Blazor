using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// The LinkPreview rules (#107) are in the hand-written sheet of the Bootstrap theme (<c>ph4blazor-compat.css</c>), with
/// logical properties and respecting <c>prefers-reduced-motion</c>.
/// </summary>
public class LinkPreviewThemeResourcesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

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

    [Fact]
    public void Sheet_LinkPreviewRules_AreDefined()
    {
        var p = new Bootstrap5StyleProvider();
        var css = File.ReadAllText(Path.Join(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css"));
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
