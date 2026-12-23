using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// Classes of TableOfContents (#106) in ph4blazor.css. Kept apart from the main file.
public partial class PhoenixThemeResourcesTests
{
    [Fact]
    public void ComponentSheet_TableOfContentsClasses_AreDefinedWithPhoenixVariables()
    {
        var p = new PhoenixStyleProvider();
        var propias = new[]
            {
                p.TableOfContents(sticky: true), p.TableOfContentsTitle(), p.TableOfContentsList(depth: 1),
                p.TableOfContentsItem(), p.TableOfContentsLink(active: true),
            }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct()
            .ToArray();
        var css = Css();
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(7, propias.Length);
        Assert.All(propias, c => Assert.Contains(c, definidas));
        Assert.Contains("border-inline-start-color: var(--phoenix-primary)", css, StringComparison.Ordinal);
    }
}
