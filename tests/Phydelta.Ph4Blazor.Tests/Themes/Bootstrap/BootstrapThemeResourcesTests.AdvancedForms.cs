using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the FileDropZone, Rating and RangeSlider classes (#23). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_AdvancedFormClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeFormulariosAvanzados(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_AdvancedForms_OwnSectionAndPositionByVariables()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("FileDropZone, Rating and RangeSlider (#23)", compat, StringComparison.Ordinal);
        Assert.Contains("var(--p4b-range-start, 0)", compat, StringComparison.Ordinal);
        Assert.Contains("[dir=\"rtl\"] .p4b-range-slider-tooltip", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-dropzone-progress::-webkit-progress-value", compat, StringComparison.Ordinal);
    }

    internal static IEnumerable<string> ClasesDeFormulariosAvanzados(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.FileDropZone(FileDropZoneVariant.List, dragOver: true, disabled: true), p.FileDropZone(FileDropZoneVariant.Image),
            p.FileDropZoneInput(), p.FileDropZoneMessage(), p.FileDropZoneIcon(), p.FileDropZoneFiles(),
            p.FileDropZoneFile(FileUploadStatus.Failed), p.FileDropZoneThumbnailFrame(), p.FileDropZoneThumbnail(),
            p.FileDropZoneFileBody(), p.FileDropZoneFileMeta(), p.FileDropZoneFileName(), p.FileDropZoneFileSize(),
            p.FileDropZoneProgress(), p.FileDropZoneError(), p.FileDropZoneFileButton(), p.FileDropZoneImageFrame(),
            p.FileDropZoneImagePreview(), p.FileDropZoneImageButton(true), p.FileDropZoneImageButton(false),
            p.Rating(Size.Small, readOnly: true), p.Rating(Size.Large), p.RatingStar(RatingStarFill.Half),
            p.RatingStar(RatingStarFill.Full), p.RatingIcon(true), p.RatingIcon(false), p.RatingInput(),
            p.RatingHit(true, false), p.RatingHit(true, true), p.RatingNative(),
            p.RangeSlider(Color.Primary, RangeSliderTrack.Slim, RangeSliderHandle.Circle, solidHandle: true, dual: true),
            p.RangeSlider(Color.Secondary, RangeSliderTrack.Medium, RangeSliderHandle.Square),
            p.RangeSlider(Color.Success, RangeSliderTrack.Large), p.RangeSlider(Color.Info), p.RangeSlider(Color.Warning),
            p.RangeSlider(Color.Danger), p.RangeSlider(Color.Light), p.RangeSlider(Color.Dark),
            p.RangeSliderRail(), p.RangeSliderConnect(), p.RangeSliderInput(true), p.RangeSliderTooltip(true),
            p.RangeSliderTooltip(false), p.RangeSliderMarks(), p.RangeSliderMark(), p.RangeSliderNative(),
        };

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
