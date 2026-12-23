namespace Phydelta.Ph4Blazor;

/// <summary>
/// Configuration of the theme and layout: color scheme, direction and position, shape and appearance of the menus.
/// Immutable: changes are made with <c>with</c> and applied with <see cref="ThemeState.SetAsync"/>.
/// </summary>
/// <remarks>
/// The default values are those of <see cref="Default"/> and are changed for the whole application in
/// <see cref="Ph4BlazorOptions.DefaultTheme"/>.
/// </remarks>
public sealed record ThemeSettings
{
    /// <summary>Default values: light, LTR, uncollapsed vertical menu.</summary>
    public static ThemeSettings Default { get; } = new();

    /// <summary>Color scheme (<c>color-scheme</c>).</summary>
    public ColorScheme ColorScheme { get; init; } = ColorScheme.Light;

    /// <summary>Right-to-left direction (<c>rtl</c>).</summary>
    public bool IsRtl { get; init; }

    /// <summary>Position of the main menu (<c>navigation-type</c>).</summary>
    public NavbarPosition NavbarPosition { get; init; } = NavbarPosition.Vertical;

    /// <summary>Appearance of the side menu (<c>vertical-navbar-appearance</c>).</summary>
    public NavbarAppearance NavbarVerticalStyle { get; init; } = NavbarAppearance.Default;

    /// <summary>Shape of the top menu (<c>horizontal-navbar-shape</c>).</summary>
    public NavbarTopShape NavbarTopShape { get; init; } = NavbarTopShape.Default;

    /// <summary>Appearance of the top menu (<c>horizontal-navbar-appearance</c>).</summary>
    public NavbarAppearance NavbarTopStyle { get; init; } = NavbarAppearance.Default;

    /// <summary>Side menu collapsed (<c>navbar-vertical-collapsed</c>).</summary>
    public bool IsNavbarVerticalCollapsed { get; init; }
}
