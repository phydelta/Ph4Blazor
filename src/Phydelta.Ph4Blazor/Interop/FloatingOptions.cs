namespace Phydelta.Ph4Blazor.Interop;

/// <summary>
/// Positioning options of a floating element (Floating UI) for
/// <see cref="OverlayJsModule.PositionAsync"/>.
/// </summary>
internal sealed record FloatingOptions
{
    /// <summary>Side of the reference on which it is placed. <see cref="Placement.Start"/>/<see cref="Placement.End"/> respect RTL.</summary>
    public Placement Side { get; init; } = Placement.Bottom;

    /// <summary>
    /// Alignment with the reference on the other axis: <see cref="FloatingAlignment.Start"/> or
    /// <see cref="FloatingAlignment.End"/> (they respect RTL in <see cref="Placement.Top"/>/<see cref="Placement.Bottom"/>);
    /// <see langword="null"/> for centering.
    /// </summary>
    public FloatingAlignment? Alignment { get; init; } = FloatingAlignment.Start;

    /// <summary>
    /// Custom CSS property of the floating element that, if it is <c>start</c> or <c>end</c>, takes precedence over
    /// <see cref="Alignment"/> (the <c>--bs-position</c> of Bootstrap's responsive alignments).
    /// </summary>
    public string? AlignmentProperty { get; init; }

    /// <summary>Distance in px between the reference and the floating element.</summary>
    public double Offset { get; init; }

    /// <summary>Switches side if it does not fit (<c>flip</c> middleware).</summary>
    public bool Flip { get; init; } = true;

    /// <summary>Shifts so it does not go past the edge of the window (<c>shift</c> middleware).</summary>
    public bool Shift { get; init; } = true;

    /// <summary>Margin in px from the window edges for <see cref="Flip"/> and <see cref="Shift"/>.</summary>
    public double Padding { get; init; }

    /// <summary>
    /// <c>position: fixed</c> instead of <c>absolute</c>: escapes containers with <c>overflow</c> (but not those
    /// that have <c>transform</c>).
    /// </summary>
    public bool Fixed { get; init; }

    // Tooltip and Popover (#16). They are only sent if used: the Dropdown options do not change.

    /// <summary>
    /// Margin in px between the arrow and the corners of the floating element (<c>arrow</c> middleware; the arrow is passed to
    /// <see cref="OverlayJsModule.PositionAsync"/>).
    /// </summary>
    public double ArrowPadding { get; init; }

    /// <summary>
    /// Attribute of the floating element in which the final side (<c>top</c>, <c>right-start</c>…) is written after
    /// <c>flip</c>, for the theme's CSS (<c>data-popper-placement</c> in Bootstrap), or none.
    /// </summary>
    public string? PlacementAttribute { get; init; }

    /// <summary>
    /// <see cref="OverlayJsModule.PositionAsync"/> does not finish until the first placement: the component can
    /// show the floating element already in place.
    /// </summary>
    public bool WaitForFirstPosition { get; init; }

    /// <summary>
    /// Options as a dictionary of primitive values for JS interop: it is serialized without reflection over own
    /// types (safe with trimming/AOT).
    /// </summary>
    internal Dictionary<string, object?> ToJs()
    {
        var js = ToJsBase();
        if (ArrowPadding is not 0)
        {
            js["arrowPadding"] = ArrowPadding;
        }
        if (PlacementAttribute is not null)
        {
            js["placementAttribute"] = PlacementAttribute;
        }
        if (WaitForFirstPosition)
        {
            js["awaitFirst"] = true;
        }
        return js;
    }

    private Dictionary<string, object?> ToJsBase() => new()
    {
        ["side"] = Side switch
        {
            Placement.Top => "top",
            Placement.Bottom => "bottom",
            Placement.Start => "start",
            Placement.End => "end",
            _ => throw new ArgumentOutOfRangeException(nameof(Side), Side, null),
        },
        ["align"] = Alignment switch
        {
            FloatingAlignment.Start => "start",
            FloatingAlignment.End => "end",
            null => null,
            _ => throw new ArgumentOutOfRangeException(nameof(Alignment), Alignment, null),
        },
        ["alignProperty"] = AlignmentProperty,
        ["offset"] = Offset,
        ["flip"] = Flip,
        ["shift"] = Shift,
        ["padding"] = Padding,
        ["strategy"] = Fixed ? "fixed" : "absolute",
    };
}

/// <summary>Alignment of a floating element with its reference (<see cref="FloatingOptions.Alignment"/>).</summary>
internal enum FloatingAlignment
{
    /// <summary>With the start edge.</summary>
    Start,

    /// <summary>With the end edge.</summary>
    End,
}
