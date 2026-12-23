using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Classes of TableOfContents (#106) in the compat layer. Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void CompatLayer_TableOfContentsClasses_AreDefined()
    {
        var p = new Bootstrap5StyleProvider();
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var propias = new[]
            {
                p.TableOfContents(sticky: true), p.TableOfContentsTitle(), p.TableOfContentsList(depth: 1),
                p.TableOfContentsItem(), p.TableOfContentsLink(active: true),
            }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct()
            .ToArray();

        Assert.Equal(7, propias.Length);
        Assert.All(propias, c => Assert.Contains(c, definidas));
        Assert.Contains(".p4b-toc-link.active", css, StringComparison.Ordinal);
        Assert.Contains("var(--p4b-toc-sticky-top", css, StringComparison.Ordinal);
    }
}
