using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>Texts of <see cref="SettingsPanel"/> (its <c>*Text</c>/<c>*Label</c> parameters), completed with the localized ones.</summary>
internal sealed record SettingsPanelLabels
{
    /// <summary>Default texts: all localized.</summary>
    public static SettingsPanelLabels Default { get; } = new();

    /// <summary>Panel title. Without a value, <see cref="Ph4TextKeys.SettingsPanelTitle"/>.</summary>
    public string? Title { get; init; }

    /// <summary>Panel subtitle. Without a value, <see cref="Ph4TextKeys.SettingsPanelSubtitle"/>.</summary>
    public string? Subtitle { get; init; }

    /// <summary>Accessible name of the close (X) button. Without a value, <see cref="Ph4TextKeys.Close"/>.</summary>
    public string? Close { get; init; }

    /// <summary>Button that returns to the default values. Without a value, <see cref="Ph4TextKeys.SettingsPanelReset"/>.</summary>
    public string? Reset { get; init; }

    /// <summary>Title of the color scheme block. Without a value, <see cref="Ph4TextKeys.SettingsPanelColorScheme"/>.</summary>
    public string? ColorScheme { get; init; }

    /// <summary>Light option. Without a value, <see cref="Ph4TextKeys.ColorSchemeLight"/>.</summary>
    public string? Light { get; init; }

    /// <summary>Dark option. Without a value, <see cref="Ph4TextKeys.ColorSchemeDark"/>.</summary>
    public string? Dark { get; init; }

    /// <summary>Automatic option (the system's). Without a value, <see cref="Ph4TextKeys.ColorSchemeAuto"/>.</summary>
    public string? Auto { get; init; }

    /// <summary>Title of the color palette block. Without a value, <see cref="Ph4TextKeys.SettingsPanelPalette"/>.</summary>
    public string? Palette { get; init; }

    /// <summary>Title of the typography block. Without a value, <see cref="Ph4TextKeys.SettingsPanelTypography"/>.</summary>
    public string? Typography { get; init; }

    /// <summary>Title of the text direction block. Without a value, <see cref="Ph4TextKeys.SettingsPanelRtl"/>.</summary>
    public string? Rtl { get; init; }

    /// <summary>Description of the text direction block. Without a value, <see cref="Ph4TextKeys.SettingsPanelRtlDescription"/>.</summary>
    public string? RtlDescription { get; init; }

    /// <summary>Title of the menu position block. Without a value, <see cref="Ph4TextKeys.SettingsPanelNavigationType"/>.</summary>
    public string? NavigationType { get; init; }

    /// <summary>Side menu. Without a value, <see cref="Ph4TextKeys.SettingsPanelVertical"/>.</summary>
    public string? Vertical { get; init; }

    /// <summary>Top menu. Without a value, <see cref="Ph4TextKeys.SettingsPanelHorizontal"/>.</summary>
    public string? Horizontal { get; init; }

    /// <summary>Side and top. Without a value, <see cref="Ph4TextKeys.SettingsPanelCombo"/>.</summary>
    public string? Combo { get; init; }

    /// <summary>Double top bar. Without a value, <see cref="Ph4TextKeys.SettingsPanelDual"/>.</summary>
    public string? Dual { get; init; }

    /// <summary>Title of the side menu appearance block. Without a value, <see cref="Ph4TextKeys.SettingsPanelVerticalNavbarAppearance"/>.</summary>
    public string? VerticalNavbarAppearance { get; init; }

    /// <summary>Title of the top bar shape block. Without a value, <see cref="Ph4TextKeys.SettingsPanelTopNavbarShape"/>.</summary>
    public string? TopNavbarShape { get; init; }

    /// <summary>Title of the top bar appearance block. Without a value, <see cref="Ph4TextKeys.SettingsPanelTopNavbarAppearance"/>.</summary>
    public string? TopNavbarAppearance { get; init; }

    /// <summary>Default appearance or shape. Without a value, <see cref="Ph4TextKeys.SettingsPanelDefaultOption"/>.</summary>
    public string? DefaultOption { get; init; }

    /// <summary>Dark appearance. Without a value, <see cref="Ph4TextKeys.SettingsPanelDarker"/>.</summary>
    public string? Darker { get; init; }

    /// <summary>Slim shape. Without a value, <see cref="Ph4TextKeys.SettingsPanelSlim"/>.</summary>
    public string? Slim { get; init; }

    /// <summary>Notice for the side menu appearance with horizontal or dual navigation, which have no side menu. Without a value, <see cref="Ph4TextKeys.SettingsPanelVerticalNavbarAppearanceUnavailable"/>.</summary>
    public string? VerticalNavbarAppearanceUnavailable { get; init; }

    /// <summary>Notice for the top bar shape with dual navigation, which has no slim shape. Without a value, <see cref="Ph4TextKeys.SettingsPanelTopNavbarShapeUnavailable"/>.</summary>
    public string? TopNavbarShapeUnavailable { get; init; }

    /// <summary>Text of the floating button. Without a value, <see cref="Ph4TextKeys.SettingsPanelToggle"/>.</summary>
    public string? Toggle { get; init; }

    /// <summary>Accessible name of the floating button. Without a value, <see cref="Ph4TextKeys.SettingsPanelToggleLabel"/>.</summary>
    public string? ToggleLabel { get; init; }

    /// <summary>Copy with the missing texts taken from <paramref name="text"/> (the text of each key).</summary>
    internal SettingsPanelLabels Resolve(Func<string, string> text) =>
        new()
        {
            Title = Title ?? text(Ph4TextKeys.SettingsPanelTitle),
            Subtitle = Subtitle ?? text(Ph4TextKeys.SettingsPanelSubtitle),
            Close = Close ?? text(Ph4TextKeys.Close),
            Reset = Reset ?? text(Ph4TextKeys.SettingsPanelReset),
            ColorScheme = ColorScheme ?? text(Ph4TextKeys.SettingsPanelColorScheme),
            Light = Light ?? text(Ph4TextKeys.ColorSchemeLight),
            Dark = Dark ?? text(Ph4TextKeys.ColorSchemeDark),
            Auto = Auto ?? text(Ph4TextKeys.ColorSchemeAuto),
            Palette = Palette ?? text(Ph4TextKeys.SettingsPanelPalette),
            Typography = Typography ?? text(Ph4TextKeys.SettingsPanelTypography),
            Rtl = Rtl ?? text(Ph4TextKeys.SettingsPanelRtl),
            RtlDescription = RtlDescription ?? text(Ph4TextKeys.SettingsPanelRtlDescription),
            NavigationType = NavigationType ?? text(Ph4TextKeys.SettingsPanelNavigationType),
            Vertical = Vertical ?? text(Ph4TextKeys.SettingsPanelVertical),
            Horizontal = Horizontal ?? text(Ph4TextKeys.SettingsPanelHorizontal),
            Combo = Combo ?? text(Ph4TextKeys.SettingsPanelCombo),
            Dual = Dual ?? text(Ph4TextKeys.SettingsPanelDual),
            VerticalNavbarAppearance = VerticalNavbarAppearance ?? text(Ph4TextKeys.SettingsPanelVerticalNavbarAppearance),
            TopNavbarShape = TopNavbarShape ?? text(Ph4TextKeys.SettingsPanelTopNavbarShape),
            TopNavbarAppearance = TopNavbarAppearance ?? text(Ph4TextKeys.SettingsPanelTopNavbarAppearance),
            DefaultOption = DefaultOption ?? text(Ph4TextKeys.SettingsPanelDefaultOption),
            Darker = Darker ?? text(Ph4TextKeys.SettingsPanelDarker),
            Slim = Slim ?? text(Ph4TextKeys.SettingsPanelSlim),
            VerticalNavbarAppearanceUnavailable = VerticalNavbarAppearanceUnavailable ?? text(Ph4TextKeys.SettingsPanelVerticalNavbarAppearanceUnavailable),
            TopNavbarShapeUnavailable = TopNavbarShapeUnavailable ?? text(Ph4TextKeys.SettingsPanelTopNavbarShapeUnavailable),
            Toggle = Toggle ?? text(Ph4TextKeys.SettingsPanelToggle),
            ToggleLabel = ToggleLabel ?? text(Ph4TextKeys.SettingsPanelToggleLabel),
        };
}
