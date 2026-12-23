namespace Phydelta.Ph4Blazor;

/// <summary>
/// Semantic Bootstrap 5.3 colors and the Ph4Blazor extensions for the body text and background.
/// </summary>
/// <remarks>
/// Not every color makes sense in every component: buttons and alerts use the theme colors (<see cref="Primary"/>…<see cref="Dark"/>);
/// the body colors and <see cref="White"/>/<see
/// cref="Black"/> are for text and background utilities.
/// </remarks>
public enum Color
{
    /// <summary><c>primary</c>.</summary>
    Primary,

    /// <summary><c>secondary</c>.</summary>
    Secondary,

    /// <summary><c>success</c>.</summary>
    Success,

    /// <summary><c>info</c>.</summary>
    Info,

    /// <summary><c>warning</c>.</summary>
    Warning,

    /// <summary><c>danger</c>.</summary>
    Danger,

    /// <summary><c>light</c>.</summary>
    Light,

    /// <summary><c>dark</c>.</summary>
    Dark,

    /// <summary><c>body</c>.</summary>
    Body,

    /// <summary><c>body-secondary</c>.</summary>
    BodySecondary,

    /// <summary><c>body-tertiary</c>.</summary>
    BodyTertiary,

    /// <summary><c>body-emphasis</c>.</summary>
    BodyEmphasis,

    /// <summary><c>body-highlight</c> (Ph4Blazor extension).</summary>
    BodyHighlight,

    /// <summary><c>body-quaternary</c> (Ph4Blazor extension).</summary>
    BodyQuaternary,

    /// <summary><c>white</c>.</summary>
    White,

    /// <summary><c>black</c>.</summary>
    Black,
}

/// <summary>Size of a component (<c>btn-sm</c>, <c>btn-lg</c>…).</summary>
public enum Size
{
    /// <summary>Default size: adds no class.</summary>
    Medium,

    /// <summary>Small (<c>-sm</c>).</summary>
    Small,

    /// <summary>Large (<c>-lg</c>).</summary>
    Large,
}

/// <summary>Visual variant of a button.</summary>
public enum ButtonVariant
{
    /// <summary>Solid color fill (<c>btn-primary</c>).</summary>
    Solid,

    /// <summary>Border only (<c>btn-outline-primary</c>).</summary>
    Outline,

    /// <summary>Soft background of the color (<c>btn-subtle-primary</c>, Ph4Blazor extension).</summary>
    Subtle,

    /// <summary>
    /// Neutral button with colored text (Ph4Blazor extension; each theme decides the class). With the Bootstrap theme
    /// it degrades to <see cref="Outline"/>.
    /// </summary>
    Neutral,

    /// <summary>Link look (<c>btn-link</c>); the color is applied as the text color.</summary>
    Link,
}

/// <summary>Visual variant of a badge.</summary>
public enum BadgeVariant
{
    /// <summary>Solid color fill (<c>text-bg-primary</c>).</summary>
    Solid,

    /// <summary>Soft background with emphasized text (<c>bg-primary-subtle text-primary-emphasis</c>).</summary>
    Subtle,

    /// <summary>
    /// Own soft style (<c>p4b-badge-soft p4b-badge-soft-primary</c> with the Bootstrap theme, Ph4Blazor extension;
    /// a theme may override it).
    /// </summary>
    Soft,
}

/// <summary>Visual variant of an alert.</summary>
/// <remarks>
/// <c>alert-primary</c> is soft in Bootstrap and solid in other themes: the provider of each theme translates the variant
/// so that the look is the same in both.
/// </remarks>
public enum AlertVariant
{
    /// <summary>Soft background and emphasized text (<c>alert-primary</c> in Bootstrap; other themes use <c>alert-subtle-primary</c>).</summary>
    Subtle,

    /// <summary>Solid color fill with contrasting text (<c>alert-primary text-bg-primary</c> in Bootstrap).</summary>
    Solid,

    /// <summary>Transparent background with a border and colored text (<c>alert-outline-primary</c>, Ph4Blazor extension).</summary>
    Outline,

    /// <summary>
    /// Transparent background, neutral border and colored text (<c>p4b-alert-neutral-primary</c> with the Bootstrap theme,
    /// Ph4Blazor extension; a theme may override it).
    /// </summary>
    Neutral,
}

/// <summary>Type of loading indicator (<c>spinner-border</c> or <c>spinner-grow</c>).</summary>
public enum SpinnerType
{
    /// <summary>Rotating ring (<c>spinner-border</c>).</summary>
    Border,

    /// <summary>Circle that grows and fades out (<c>spinner-grow</c>).</summary>
    Grow,
}

/// <summary>Size of a placeholder (<c>placeholder-xs</c>…<c>placeholder-lg</c>).</summary>
public enum PlaceholderSize
{
    /// <summary>Default size (that of the text line): adds no class.</summary>
    Medium,

    /// <summary>Extra small (<c>-xs</c>).</summary>
    ExtraSmall,

    /// <summary>Small (<c>-sm</c>).</summary>
    Small,

    /// <summary>Large (<c>-lg</c>).</summary>
    Large,
}

/// <summary>Animation of a group of placeholders.</summary>
public enum PlaceholderAnimation
{
    /// <summary>Soft opacity blink (<c>placeholder-glow</c>).</summary>
    Glow,

    /// <summary>Shine wave that runs across the placeholder (<c>placeholder-wave</c>).</summary>
    Wave,
}

/// <summary>Bootstrap 5.3 breakpoints.</summary>
/// <remarks>
/// <see cref="ExtraSmall"/> is the class without infix (<c>navbar-expand</c>, <c>table-responsive</c>…): the behavior
/// applies at all widths. A parameter that can be turned off is a <c>Breakpoint?</c>: <see langword="null"/> means
/// never.
/// </remarks>
public enum Breakpoint
{
    /// <summary><c>xs</c> (≥ 0): no infix, at all widths.</summary>
    ExtraSmall,

    /// <summary><c>sm</c> (≥ 576 px).</summary>
    Small,

    /// <summary><c>md</c> (≥ 768 px).</summary>
    Medium,

    /// <summary><c>lg</c> (≥ 992 px).</summary>
    Large,

    /// <summary><c>xl</c> (≥ 1200 px).</summary>
    ExtraLarge,

    /// <summary><c>xxl</c> (≥ 1400 px).</summary>
    ExtraLarge2,
}

/// <summary>Relative position (offcanvas, toasts, tooltips, popovers…). Respects RTL: Start/End.</summary>
public enum Placement
{
    /// <summary>Top.</summary>
    Top,

    /// <summary>Bottom.</summary>
    Bottom,

    /// <summary>At the start (left in LTR, right in RTL).</summary>
    Start,

    /// <summary>At the end (right in LTR, left in RTL).</summary>
    End,
}

/// <summary>
/// Horizontal alignment (pagination, table columns, dropdown menus…). Respects RTL: Start/End.
/// </summary>
public enum Alignment
{
    /// <summary>At the start (left in LTR, right in RTL).</summary>
    Start,

    /// <summary>Centered. Not available in dropdown menus.</summary>
    Center,

    /// <summary>At the end (right in LTR, left in RTL).</summary>
    End,
}

/// <summary>Layout of a set of items (<see cref="SortableList{TItem}"/>, <see cref="SplitPane"/>…).</summary>
public enum Orientation
{
    /// <summary>One next to another, in a row.</summary>
    Horizontal,

    /// <summary>One on top of another, in a column.</summary>
    Vertical,
}
