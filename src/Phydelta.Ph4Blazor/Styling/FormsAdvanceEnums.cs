namespace Phydelta.Ph4Blazor;

// Enums of FileDropZone, Rating and RangeSlider (M4, issue #23). Apart from Enums.cs because they are specific to the components
// (docs/components.md, "Common enums").

/// <summary>Appearance of a <c>FileDropZone</c> (full or compact zone).</summary>
public enum FileDropZoneVariant
{
    /// <summary>Drag zone with the file list below (thumbnail, name, size, progress and error): <c>dropzone-multiple</c>.</summary>
    List,

    /// <summary>
    /// An image that, once chosen, fills the whole zone with buttons to change or remove it: <c>dropzone-single</c>.
    /// </summary>
    Image,
}

/// <summary>State of a file of a <c>FileDropZone</c>.</summary>
public enum FileUploadStatus
{
    /// <summary>Accepted and waiting to be uploaded (without <c>AutoUpload</c>, or without an upload handler).</summary>
    Pending,

    /// <summary>Uploading: the <c>OnUpload</c> handler is running.</summary>
    Uploading,

    /// <summary>Uploaded: the handler finished without errors.</summary>
    Completed,

    /// <summary>The handler threw an exception (the message is kept in <c>Error</c>).</summary>
    Failed,

    /// <summary>Canceled by the user (cancel button), or when it is removed or the component is released.</summary>
    Canceled,

    /// <summary>Exceeds the limits (type, size or number of files): it is not uploaded.</summary>
    Rejected,
}

/// <summary>Fill of a <c>Rating</c> star.</summary>
public enum RatingStarFill
{
    /// <summary>Empty.</summary>
    Empty,

    /// <summary>Half star (the start half, left in LTR).</summary>
    Half,

    /// <summary>Full.</summary>
    Full,
}

/// <summary>Thickness of the track of a <c>RangeSlider</c> (<c>noUi-slider-*</c> styles).</summary>
public enum RangeSliderTrack
{
    /// <summary>Normal track (0.75 rem).</summary>
    Default,

    /// <summary>Thin track (4 px): <c>noUi-slider-slim</c>.</summary>
    Slim,

    /// <summary>Medium track with the selected segment thinner: <c>noUi-slider-medium</c>.</summary>
    Medium,

    /// <summary>Thick track (2.5 rem) with the handles inside: <c>noUi-slider-large</c>.</summary>
    Large,
}

/// <summary>Shape of the handles of a <c>RangeSlider</c>.</summary>
public enum RangeSliderHandle
{
    /// <summary>Rectangle with two grip lines (noUiSlider's in the default theme).</summary>
    Default,

    /// <summary>Circle: <c>noUi-handle-circle</c>.</summary>
    Circle,

    /// <summary>Square: <c>noUi-handle-square</c>.</summary>
    Square,
}
