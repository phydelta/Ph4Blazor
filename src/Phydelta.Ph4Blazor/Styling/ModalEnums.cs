namespace Phydelta.Ph4Blazor;

// Enums of the overlays (M2, issue #17): Modal, Offcanvas and Toast.

/// <summary>Width of a <see cref="Modal"/> (<c>modal-sm</c>, <c>modal-lg</c>, <c>modal-xl</c>).</summary>
public enum ModalSize
{
    /// <summary>Medium (500 px), Bootstrap's default.</summary>
    Medium,

    /// <summary>Small (<c>modal-sm</c>, 300 px).</summary>
    Small,

    /// <summary>Large (<c>modal-lg</c>, 800 px).</summary>
    Large,

    /// <summary>Extra large (<c>modal-xl</c>, 1140 px).</summary>
    ExtraLarge,
}

/// <summary>
/// When a <see cref="Modal"/> covers the whole window (<c>modal-fullscreen</c> and
/// <c>modal-fullscreen-{breakpoint}-down</c>).
/// </summary>
public enum ModalFullscreen
{
    /// <summary>Never (default).</summary>
    None,

    /// <summary>Always (<c>modal-fullscreen</c>).</summary>
    Always,

    /// <summary>Below 576 px (<c>modal-fullscreen-sm-down</c>).</summary>
    SmallDown,

    /// <summary>Below 768 px (<c>modal-fullscreen-md-down</c>).</summary>
    MediumDown,

    /// <summary>Below 992 px (<c>modal-fullscreen-lg-down</c>).</summary>
    LargeDown,

    /// <summary>Below 1200 px (<c>modal-fullscreen-xl-down</c>).</summary>
    ExtraLargeDown,

    /// <summary>Below the <c>xxl</c> breakpoint (<c>modal-fullscreen-xxl-down</c>).</summary>
    ExtraLarge2Down,
}

/// <summary>
/// Darkened background of a <see cref="Modal"/> or an <see cref="Offcanvas"/> (Bootstrap's <c>backdrop</c> option).
/// </summary>
public enum OverlayBackdrop
{
    /// <summary>With background; a click on it closes it (<c>backdrop: true</c>, default).</summary>
    Dismissible,

    /// <summary>
    /// With background that does not close on click (<c>backdrop: 'static'</c>); in a modal, the click makes the
    /// dialog "bounce" (<c>modal-static</c>).
    /// </summary>
    Static,

    /// <summary>No background (<c>backdrop: false</c>).</summary>
    None,
}

/// <summary>Look of an <see cref="Offcanvas"/>.</summary>
public enum OffcanvasVariant
{
    /// <summary>Bootstrap's <c>offcanvas</c>: a fixed panel over the page.</summary>
    Default,

    /// <summary>
    /// Contained panel (<c>p4b-offcanvas</c> with the Bootstrap theme): an absolute panel inside a positioned container
    /// (<see cref="Styling.IStyleProvider.ContainedOffcanvasContainer"/>) or a fixed one (<see cref="Offcanvas.Fixed"/>),
    /// with its own background (<see cref="Styling.IStyleProvider.ContainedOffcanvasBackdrop"/>). It is meant for the side
    /// bars of applications such as mail, chat or filters.
    /// </summary>
    Contained,
}

/// <summary>Position of a <see cref="ToastContainer"/> in the window (or in its positioned container).</summary>
public enum ToastPosition
{
    /// <summary>Top start (<c>top-0 start-0</c>).</summary>
    TopStart,

    /// <summary>Top centered (<c>top-0 start-50 translate-middle-x</c>).</summary>
    TopCenter,

    /// <summary>Top end (<c>top-0 end-0</c>).</summary>
    TopEnd,

    /// <summary>Middle start (<c>top-50 start-0 translate-middle-y</c>).</summary>
    MiddleStart,

    /// <summary>Center (<c>top-50 start-50 translate-middle</c>).</summary>
    MiddleCenter,

    /// <summary>Middle end (<c>top-50 end-0 translate-middle-y</c>).</summary>
    MiddleEnd,

    /// <summary>Bottom start (<c>bottom-0 start-0</c>).</summary>
    BottomStart,

    /// <summary>Bottom centered (<c>bottom-0 start-50 translate-middle-x</c>).</summary>
    BottomCenter,

    /// <summary>Bottom end (<c>bottom-0 end-0</c>), like a live notice ("live toast").</summary>
    BottomEnd,
}
