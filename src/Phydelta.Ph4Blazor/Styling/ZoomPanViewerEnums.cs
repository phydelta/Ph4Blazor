namespace Phydelta.Ph4Blazor;

// Enums of ZoomPanViewer (#108). Apart from Enums.cs because they are specific to the component (docs/components.md,
// "Common enums").

/// <summary>Initial view of a <c>ZoomPanViewer</c>.</summary>
public enum ZoomPanInitialView
{
    /// <summary>
    /// Fit: the whole content fits in the viewer, centered (it is enlarged if it is smaller, up to <c>MaxScale</c>). While it
    /// is not moved or zoomed, it is readjusted when the size of the viewer or of the content changes.
    /// </summary>
    Fit,

    /// <summary>Actual size (scale 1) from the top-left corner; centered if smaller than the viewer.</summary>
    ActualSize,
}
