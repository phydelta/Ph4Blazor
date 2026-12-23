using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the content component classes (M2, issue #13): cards, lists, breadcrumbs, pagination,
// avatars and indicators. Kept apart from the main file so as not to mix them with those of the other components.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_ContentClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeContenido(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    private static IEnumerable<string> ClasesDeContenido(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.CardHeader(), p.CardBody(), p.CardFooter(), p.CardTitle(Color.Primary), p.CardText(),
            p.CardImageOverlay(), p.CardGroup(), p.Breadcrumb(), p.BreadcrumbItem(active: true),
            p.PageItem(active: true, disabled: true), p.PageLink(), p.AvatarGroup(dense: true), p.IndicatorNumber(),
            p.VisuallyHidden(),
        };

        cadenas.AddRange(Enum.GetValues<CardImagePosition>().Select(p.CardImage));
        cadenas.AddRange(Enum.GetValues<Breakpoint>().Select(b => p.ListGroup(flush: true, numbered: true, horizontal: b)));

        foreach (var color in Enum.GetValues<Color>())
        {
            cadenas.Add(p.Card(background: color));
        }

        foreach (var color in Enum.GetValues<Color>().Where(c => c.IsThemeColor()))
        {
            cadenas.Add(p.Card(border: color));
            cadenas.Add(p.ListGroupItem(color, action: true, active: true, disabled: true));
            cadenas.Add(p.Indicator(color, small: true));
        }

        foreach (var tamano in Enum.GetValues<Size>())
        {
            cadenas.AddRange(Enum.GetValues<Alignment>().Select(a => p.Pagination(tamano, a)));
        }

        foreach (var tamano in Enum.GetValues<AvatarSize>())
        {
            cadenas.AddRange(Enum.GetValues<AvatarStatus>().Select(e => p.Avatar(tamano, e, bordered: true)));
        }

        foreach (var forma in Enum.GetValues<AvatarShape>())
        {
            cadenas.Add(p.AvatarImage(forma));
            cadenas.Add(p.AvatarName(forma));
            cadenas.Add(p.AvatarEmoji(forma));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
