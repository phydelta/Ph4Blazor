using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of FileDropZone, Rating and RangeSlider (#23). Kept apart from Bootstrap5StyleProviderTests.
public class Bootstrap5StyleProviderAdvancedFormsTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Theory]
    [InlineData(FileDropZoneVariant.List, false, false, "p4b-dropzone p4b-dropzone-list")]
    [InlineData(FileDropZoneVariant.Image, false, false, "p4b-dropzone p4b-dropzone-image")]
    [InlineData(FileDropZoneVariant.List, true, true, "p4b-dropzone p4b-dropzone-list p4b-dropzone-drag-over p4b-dropzone-disabled")]
    public void FileDropZone_ByVariantAndState_ReturnsClasses(FileDropZoneVariant variante, bool encima, bool deshabilitada, string esperado)
    {
        Assert.Equal(esperado, _proveedor.FileDropZone(variante, encima, deshabilitada));
    }

    [Theory]
    [InlineData(FileUploadStatus.Pending, false)]
    [InlineData(FileUploadStatus.Completed, false)]
    [InlineData(FileUploadStatus.Failed, true)]
    [InlineData(FileUploadStatus.Rejected, true)]
    public void FileDropZoneFile_WithError_AddsErrorClass(FileUploadStatus estado, bool error)
    {
        var clases = _proveedor.FileDropZoneFile(estado);

        Assert.StartsWith("p4b-dropzone-file d-flex align-items-center mt-3 pb-3 border-bottom px-2", clases, StringComparison.Ordinal);
        Assert.Equal(error, clases.Contains("p4b-dropzone-file-error", StringComparison.Ordinal));
    }

    [Fact]
    public void FileDropZone_SimpleClasses_AreExpected()
    {
        Assert.Equal("p4b-dropzone-input", _proveedor.FileDropZoneInput());
        Assert.Equal("p4b-dropzone-message", _proveedor.FileDropZoneMessage());
        Assert.Equal("p4b-dropzone-icon me-2", _proveedor.FileDropZoneIcon());
        Assert.Equal("list-unstyled m-0 d-flex flex-column", _proveedor.FileDropZoneFiles());
        Assert.Equal("border p-2 rounded-2 me-2 flex-shrink-0", _proveedor.FileDropZoneThumbnailFrame());
        Assert.Equal("p4b-dropzone-thumbnail rounded-2", _proveedor.FileDropZoneThumbnail());
        Assert.Equal("flex-grow-1", _proveedor.FileDropZoneFileBody());
        Assert.Equal("d-flex align-items-center", _proveedor.FileDropZoneFileMeta());
        Assert.Equal("d-block h6 mb-1 text-break", _proveedor.FileDropZoneFileName());
        Assert.Equal("mb-0 small text-body-secondary lh-1", _proveedor.FileDropZoneFileSize());
        Assert.Equal("p4b-dropzone-progress ms-3", _proveedor.FileDropZoneProgress());
        Assert.Equal("d-block small text-danger", _proveedor.FileDropZoneError());
        Assert.Equal("btn btn-link btn-sm text-body-secondary", _proveedor.FileDropZoneFileButton());
        Assert.Equal("p4b-dropzone-image-frame position-relative rounded-2", _proveedor.FileDropZoneImageFrame());
        Assert.Equal("rounded-2 w-100 h-100 object-fit-cover", _proveedor.FileDropZoneImagePreview());
        Assert.Equal("btn border-0 position-absolute top-0 end-0 me-3 z-3 bg-black bg-opacity-50 text-white mt-3 px-3", _proveedor.FileDropZoneImageButton(end: true));
        Assert.Equal("btn border-0 position-absolute top-0 start-0 ms-3 z-3 bg-black bg-opacity-50 text-white mt-3 px-3", _proveedor.FileDropZoneImageButton(end: false));
    }

    [Fact]
    public void FileDropZone_InPhoenix_FileUploaderUtilities()
    {
        Assert.Contains("border-bottom border-translucent", _phoenix.FileDropZoneFile(FileUploadStatus.Pending), StringComparison.Ordinal);
        Assert.Equal("mb-0 fs-9 text-body-quaternary lh-1", _phoenix.FileDropZoneFileSize());
        Assert.Equal("d-block fs-10 text-danger", _phoenix.FileDropZoneError());
        Assert.Equal("btn btn-link btn-sm text-body-quaternary", _phoenix.FileDropZoneFileButton());
        Assert.Contains(" z-5 ", _phoenix.FileDropZoneImageButton(end: true), StringComparison.Ordinal);
        Assert.Equal(_proveedor.FileDropZone(FileDropZoneVariant.Image, true), _phoenix.FileDropZone(FileDropZoneVariant.Image, true));
    }

    [Theory]
    [InlineData(Size.Medium, false, "p4b-rating")]
    [InlineData(Size.Small, false, "p4b-rating p4b-rating-sm")]
    [InlineData(Size.Large, true, "p4b-rating p4b-rating-lg p4b-rating-readonly")]
    public void Rating_BySizeAndReadOnly_ReturnsClasses(Size tamano, bool soloLectura, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Rating(tamano, soloLectura));
    }

    [Fact]
    public void Rating_Pieces_AreExpected()
    {
        Assert.Equal("p4b-rating-star", _proveedor.RatingStar(RatingStarFill.Empty));
        Assert.Equal("p4b-rating-star p4b-rating-star-half", _proveedor.RatingStar(RatingStarFill.Half));
        Assert.Equal("p4b-rating-star p4b-rating-star-full", _proveedor.RatingStar(RatingStarFill.Full));
        Assert.Equal("p4b-rating-icon p4b-rating-icon-filled", _proveedor.RatingIcon(filled: true));
        Assert.Equal("p4b-rating-icon p4b-rating-icon-empty", _proveedor.RatingIcon(filled: false));
        Assert.Equal("p4b-rating-input", _proveedor.RatingInput());
        Assert.Equal("p4b-rating-hit", _proveedor.RatingHit(half: false, end: true));
        Assert.Equal("p4b-rating-hit p4b-rating-hit-start", _proveedor.RatingHit(half: true, end: false));
        Assert.Equal("p4b-rating-hit p4b-rating-hit-end", _proveedor.RatingHit(half: true, end: true));
        Assert.Equal("p4b-rating-native", _proveedor.RatingNative());
    }

    [Theory]
    [InlineData(Color.Primary, RangeSliderTrack.Default, RangeSliderHandle.Default, false, false, "p4b-range-slider p4b-range-slider-primary")]
    [InlineData(Color.Warning, RangeSliderTrack.Medium, RangeSliderHandle.Circle, true, true,
        "p4b-range-slider p4b-range-slider-warning p4b-range-slider-medium p4b-range-slider-handle-circle p4b-range-slider-handle-solid p4b-range-slider-double")]
    [InlineData(Color.BodySecondary, RangeSliderTrack.Large, RangeSliderHandle.Square, false, false, "p4b-range-slider p4b-range-slider-large p4b-range-slider-handle-square")]
    public void RangeSlider_ByStyle_ReturnsClasses(Color color, RangeSliderTrack pista, RangeSliderHandle tirador, bool solido, bool doble, string esperado)
    {
        Assert.Equal(esperado, _proveedor.RangeSlider(color, pista, tirador, solido, doble));
    }

    [Fact]
    public void RangeSlider_Pieces_AreExpected()
    {
        Assert.Equal("p4b-range-slider-rail", _proveedor.RangeSliderRail());
        Assert.Equal("p4b-range-slider-connect", _proveedor.RangeSliderConnect());
        Assert.Equal("p4b-range-slider-input", _proveedor.RangeSliderInput(upper: false));
        Assert.Equal("p4b-range-slider-input p4b-range-slider-input-upper", _proveedor.RangeSliderInput(upper: true));
        Assert.Equal("p4b-range-slider-tooltip p4b-range-slider-tooltip-lower", _proveedor.RangeSliderTooltip(upper: false));
        Assert.Equal("p4b-range-slider-tooltip p4b-range-slider-tooltip-upper", _proveedor.RangeSliderTooltip(upper: true));
        Assert.Equal("p4b-range-slider-marks", _proveedor.RangeSliderMarks());
        Assert.Equal("p4b-range-slider-mark", _proveedor.RangeSliderMark());
        Assert.Equal("p4b-range-slider-native", _proveedor.RangeSliderNative());
    }
}
