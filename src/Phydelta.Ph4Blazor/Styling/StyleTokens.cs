namespace Phydelta.Ph4Blazor.Styling;

/// <summary>
/// Conversion of the common enums to Bootstrap class fragments (<c>primary</c>, <c>-lg</c>…).
/// No reflection, so that it is safe with trimming and AOT.
/// </summary>
public static class StyleTokens
{
    /// <summary>Name of the color in Bootstrap classes: <c>primary</c>, <c>body-tertiary</c>…</summary>
    public static string ToCssName(this Color color) => color switch
    {
        Color.Primary => "primary",
        Color.Secondary => "secondary",
        Color.Success => "success",
        Color.Info => "info",
        Color.Warning => "warning",
        Color.Danger => "danger",
        Color.Light => "light",
        Color.Dark => "dark",
        Color.Body => "body",
        Color.BodySecondary => "body-secondary",
        Color.BodyTertiary => "body-tertiary",
        Color.BodyEmphasis => "body-emphasis",
        Color.BodyHighlight => "body-highlight",
        Color.BodyQuaternary => "body-quaternary",
        Color.White => "white",
        Color.Black => "black",
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, null),
    };

    /// <summary>
    /// Indicates whether this is a theme color (<c>primary</c>…<c>dark</c>), that is, whether
    /// <c>btn-*</c>, <c>alert-*</c>, <c>text-bg-*</c> or <c>*-subtle</c> exist for it.
    /// </summary>
    public static bool IsThemeColor(this Color color) => color is >= Color.Primary and <= Color.Dark;

    /// <summary>Size suffix: <c>sm</c>, <c>lg</c> or <see langword="null"/> for the default size.</summary>
    public static string? ToCssName(this Size size) => size switch
    {
        Size.Medium => null,
        Size.Small => "sm",
        Size.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, null),
    };

    /// <summary>Name of the spinner type: <c>border</c> or <c>grow</c>.</summary>
    public static string ToCssName(this SpinnerType type) => type switch
    {
        SpinnerType.Border => "border",
        SpinnerType.Grow => "grow",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    /// <summary>
    /// Size suffix of a placeholder: <c>xs</c>, <c>sm</c>, <c>lg</c> or <see langword="null"/> for
    /// the default size.
    /// </summary>
    public static string? ToCssName(this PlaceholderSize size) => size switch
    {
        PlaceholderSize.Medium => null,
        PlaceholderSize.ExtraSmall => "xs",
        PlaceholderSize.Small => "sm",
        PlaceholderSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, null),
    };

    /// <summary>Name of the placeholder animation: <c>glow</c> or <c>wave</c>.</summary>
    public static string ToCssName(this PlaceholderAnimation animation) => animation switch
    {
        PlaceholderAnimation.Glow => "glow",
        PlaceholderAnimation.Wave => "wave",
        _ => throw new ArgumentOutOfRangeException(nameof(animation), animation, null),
    };

    /// <summary>Name of the breakpoint: <c>sm</c>…<c>xxl</c>, or <see langword="null"/> for none.</summary>
    public static string? ToCssName(this Breakpoint breakpoint) => breakpoint switch
    {
        Breakpoint.ExtraSmall => null,
        Breakpoint.Small => "sm",
        Breakpoint.Medium => "md",
        Breakpoint.Large => "lg",
        Breakpoint.ExtraLarge => "xl",
        Breakpoint.ExtraLarge2 => "xxl",
        _ => throw new ArgumentOutOfRangeException(nameof(breakpoint), breakpoint, null),
    };

    /// <summary>
    /// Breakpoint infix for responsive classes: <c>"-lg"</c> (<c>navbar-expand-lg</c>) or
    /// <c>""</c> for <see cref="Breakpoint.ExtraSmall"/> (<c>navbar-expand</c>).
    /// </summary>
    public static string ToInfix(this Breakpoint breakpoint) =>
        breakpoint.ToCssName() is { } nombre ? "-" + nombre : string.Empty;

    /// <summary>Name of the position: <c>top</c>, <c>bottom</c>, <c>start</c> or <c>end</c>.</summary>
    public static string ToCssName(this Placement placement) => placement switch
    {
        Placement.Top => "top",
        Placement.Bottom => "bottom",
        Placement.Start => "start",
        Placement.End => "end",
        _ => throw new ArgumentOutOfRangeException(nameof(placement), placement, null),
    };
}
