using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the Carousel, Scrollspy and Lightbox classes (M2, issue #18). Kept apart from the main file so as not
// to mix them with those of the other components.
public partial class BootstrapThemeResourcesTests
{
    // State classes that the components add themselves (active slide, animation, gesture, hidden texts).
    private static readonly string[] ClasesDeEstadoDelCarrusel =
    [
        "active", "carousel-item-next", "carousel-item-prev", "carousel-item-start", "carousel-item-end", "pointer-event",
        "visually-hidden",
    ];

    [Fact]
    public void Bootstrap5StyleProvider_CarouselAndLightboxClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDelCarrusel(new Bootstrap5StyleProvider())
            .Concat(ClasesDeEstadoDelCarrusel)
            .Distinct()
            // "slide" has no CSS in Bootstrap: it is the marker carousel.js uses to decide whether to animate; it is kept for
            // fidelity to the markup (the component animates according to its Animation parameter).
            .Where(c => c != "slide")
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_Carousel_DefinesPhoenixControlsPauseAndReducedMotion()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("Carousel, Scrollspy and Lightbox (#18)", compat, StringComparison.Ordinal);
        Assert.Contains(".theme-slider .carousel-control-prev", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-carousel-pause", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-lightbox-media", compat, StringComparison.Ordinal);
        Assert.Contains("prefers-reduced-motion", compat, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDelCarrusel(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.CarouselIndicators(), p.CarouselInner(), p.CarouselItem(), p.CarouselCaption(), p.CarouselPauseButton(),
            p.LightboxThumbnail(), p.LightboxContent(), p.LightboxHeader(), p.LightboxBody(), p.LightboxMedia(),
            p.LightboxCaption(),
        };

        foreach (var variante in Enum.GetValues<CarouselVariant>())
        {
            cadenas.Add(p.Carousel(slide: true, fade: true, dark: true, variante));
        }

        foreach (var sentido in Enum.GetValues<CarouselDirection>())
        {
            cadenas.Add(p.CarouselControl(sentido));
            cadenas.Add(p.CarouselControlIcon(sentido));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
