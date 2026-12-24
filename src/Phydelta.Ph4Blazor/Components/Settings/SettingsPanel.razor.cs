using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Theme customization panel (<i>Theme Customizer</i>): an <see cref="Offcanvas"/> on the right with the color scheme, the color
/// palette and the typography (if the application registers any: <see cref="Ph4BlazorOptions.Palettes"/>), RTL direction, menu position, side menu appearance, and the shape and appearance of the top bar,
/// "Reset" (es: "Restablecer") button and, optionally, the floating button that opens it (<see cref="ShowToggle"/>).
/// </summary>
/// <remarks>
/// <para>It is bound to <see cref="ThemeState"/>: it shows <see cref="ThemeState.Settings"/>, and each change is applied with
/// <see cref="ThemeState.UpdateAsync"/> (it is saved in <c>localStorage</c> and in the cookie, and the <see cref="Ph4Layout"/>
/// is recomposed without reloading); "Reset" (es: "Restablecer") calls <see cref="ThemeState.ResetAsync"/>.
/// <b>Disables the options that are incompatible</b> with the menu position: the side menu appearance with horizontal or dual
/// navigation (there is no side menu), and the top bar shape with dual navigation
/// (it has no slim shape), with a notice (<see cref="VerticalNavbarAppearanceUnavailableText"/>, <see cref="TopNavbarShapeUnavailableText"/>).</para>
/// <para><b>Render modes</b>: opening and closing the panel requires interactivity (it is an <see cref="Offcanvas"/>). In
/// <b>Static SSR</b> it is rendered closed or, with <see cref="Visible"/> set to <see langword="true"/>, open and static; the
/// close (X) button is a link to <see cref="CloseHref"/> (or not painted), and the floating button is a link to
/// <see cref="ToggleHref"/> (or not painted). Its controls do work without interactivity: they are handled by the script of
/// <see cref="ThemeInitScript"/> (also in prerendering, until interactivity starts), which saves the change and,
/// except for the color scheme, palette, typography and RTL (which it applies on the spot), reloads the page so the server recomposes the
/// layout from the cookie. Changing the theme script changes its hash if it was in a CSP.</para>
/// <para>Accessibility: the panel is a dialog named by its title; each block is a <c>role="radiogroup"</c>
/// with its title (and the notice as description if disabled), RTL is a <c>role="switch"</c> with title and
/// description, and the floating button has <c>aria-controls</c>, <c>aria-expanded</c> and <c>aria-label</c>. Escape, the
/// backdrop and focus work as in <see cref="Offcanvas"/>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/> (default <c>settings-offcanvas</c>),
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the panel.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;SettingsPanel ShowToggle="true" /&gt;
///
/// &lt;SettingsPanel @bind-Visible="settings" ShowRtl="false" Title="Appearance"&gt;
///   &lt;p&gt;Custom content at the end of the panel.&lt;/p&gt;
/// &lt;/SettingsPanel&gt;
/// </code>
/// </example>
public partial class SettingsPanel
{
    /// <summary>Default ID of the panel.</summary>
    public const string DefaultId = "settings-offcanvas";

    private bool _visible;
    private bool _visibleParameter;

    /// <summary>Whether the panel is open. Supports <c>@bind-Visible</c>.</summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>Fires when the panel opens or closes (close button, Escape, backdrop, floating button, or from code).</summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    // Panel texts: those not given are the localized ones (IPh4Texts) in the panel's culture (ADR-007).

    /// <summary>Panel title. By default, <see cref="Ph4TextKeys.SettingsPanelTitle"/>.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Panel subtitle. By default, <see cref="Ph4TextKeys.SettingsPanelSubtitle"/>. An empty string hides it.</summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Accessible name of the close (X) button. By default, <see cref="Ph4TextKeys.Close"/>.</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>Button that returns to the default values. By default, <see cref="Ph4TextKeys.SettingsPanelReset"/>.</summary>
    [Parameter] public string? ResetText { get; set; }

    /// <summary>Title of the color scheme block. By default, <see cref="Ph4TextKeys.SettingsPanelColorScheme"/>.</summary>
    [Parameter] public string? ColorSchemeText { get; set; }

    /// <summary>Light option. By default, <see cref="Ph4TextKeys.ColorSchemeLight"/>.</summary>
    [Parameter] public string? LightText { get; set; }

    /// <summary>Dark option. By default, <see cref="Ph4TextKeys.ColorSchemeDark"/>.</summary>
    [Parameter] public string? DarkText { get; set; }

    /// <summary>Automatic option (the system's). By default, <see cref="Ph4TextKeys.ColorSchemeAuto"/>.</summary>
    [Parameter] public string? AutoText { get; set; }

    /// <summary>Title of the color palette block. By default, <see cref="Ph4TextKeys.SettingsPanelPalette"/>.</summary>
    [Parameter] public string? PaletteText { get; set; }

    /// <summary>Title of the typography block. By default, <see cref="Ph4TextKeys.SettingsPanelTypography"/>.</summary>
    [Parameter] public string? TypographyText { get; set; }

    /// <summary>Title of the text direction block. By default, <see cref="Ph4TextKeys.SettingsPanelRtl"/>.</summary>
    [Parameter] public string? RtlText { get; set; }

    /// <summary>Description of the text direction block. By default, <see cref="Ph4TextKeys.SettingsPanelRtlDescription"/>.</summary>
    [Parameter] public string? RtlDescriptionText { get; set; }

    /// <summary>Title of the menu position block. By default, <see cref="Ph4TextKeys.SettingsPanelNavigationType"/>.</summary>
    [Parameter] public string? NavigationTypeText { get; set; }

    /// <summary>Side menu. By default, <see cref="Ph4TextKeys.SettingsPanelVertical"/>.</summary>
    [Parameter] public string? VerticalText { get; set; }

    /// <summary>Top menu. By default, <see cref="Ph4TextKeys.SettingsPanelHorizontal"/>.</summary>
    [Parameter] public string? HorizontalText { get; set; }

    /// <summary>Side and top. By default, <see cref="Ph4TextKeys.SettingsPanelCombo"/>.</summary>
    [Parameter] public string? ComboText { get; set; }

    /// <summary>Double top bar. By default, <see cref="Ph4TextKeys.SettingsPanelDual"/>.</summary>
    [Parameter] public string? DualText { get; set; }

    /// <summary>Title of the side menu appearance block. By default, <see cref="Ph4TextKeys.SettingsPanelVerticalNavbarAppearance"/>.</summary>
    [Parameter] public string? VerticalNavbarAppearanceText { get; set; }

    /// <summary>Title of the top bar shape block. By default, <see cref="Ph4TextKeys.SettingsPanelTopNavbarShape"/>.</summary>
    [Parameter] public string? TopNavbarShapeText { get; set; }

    /// <summary>Title of the top bar appearance block. By default, <see cref="Ph4TextKeys.SettingsPanelTopNavbarAppearance"/>.</summary>
    [Parameter] public string? TopNavbarAppearanceText { get; set; }

    /// <summary>Default appearance, shape, palette or typography. By default, <see cref="Ph4TextKeys.SettingsPanelDefaultOption"/>.</summary>
    [Parameter] public string? DefaultOptionText { get; set; }

    /// <summary>Dark appearance. By default, <see cref="Ph4TextKeys.SettingsPanelDarker"/>.</summary>
    [Parameter] public string? DarkerText { get; set; }

    /// <summary>Slim shape. By default, <see cref="Ph4TextKeys.SettingsPanelSlim"/>.</summary>
    [Parameter] public string? SlimText { get; set; }

    /// <summary>Notice for the side menu appearance with horizontal or dual navigation, which have no side menu. By default, <see cref="Ph4TextKeys.SettingsPanelVerticalNavbarAppearanceUnavailable"/>.</summary>
    [Parameter] public string? VerticalNavbarAppearanceUnavailableText { get; set; }

    /// <summary>Notice for the top bar shape with dual navigation, which has no slim shape. By default, <see cref="Ph4TextKeys.SettingsPanelTopNavbarShapeUnavailable"/>.</summary>
    [Parameter] public string? TopNavbarShapeUnavailableText { get; set; }

    /// <summary>Text of the floating button. By default, <see cref="Ph4TextKeys.SettingsPanelToggle"/>.</summary>
    [Parameter] public string? ToggleText { get; set; }

    /// <summary>Accessible name of the floating button. By default, <see cref="Ph4TextKeys.SettingsPanelToggleLabel"/>.</summary>
    [Parameter] public string? ToggleLabel { get; set; }

    private SettingsPanelLabels _labels = SettingsPanelLabels.Default;

    /// <summary>Renders the floating button that opens the panel (<c>setting-toggle</c>).</summary>
    [Parameter] public bool ShowToggle { get; set; }

    /// <summary>In Static SSR, target of the floating button (a page that shows the panel with <see cref="Visible"/>).</summary>
    [Parameter] public string? ToggleHref { get; set; }

    /// <summary>In Static SSR, target of the close (X) button (the page without the panel open).</summary>
    [Parameter] public string? CloseHref { get; set; }

    /// <summary>Shows the "Reset" (es: "Restablecer") button (default: yes).</summary>
    [Parameter] public bool ShowReset { get; set; } = true;

    /// <summary>Shows the color scheme block (default: yes).</summary>
    [Parameter] public bool ShowColorScheme { get; set; } = true;

    /// <summary>Shows the color palette block if there are <see cref="Ph4BlazorOptions.Palettes"/> (default: yes).</summary>
    [Parameter] public bool ShowPalette { get; set; } = true;

    /// <summary>Shows the typography block if there are <see cref="Ph4BlazorOptions.Typographies"/> (default: yes).</summary>
    [Parameter] public bool ShowTypography { get; set; } = true;

    /// <summary>Shows the RTL switch (default: yes).</summary>
    [Parameter] public bool ShowRtl { get; set; } = true;

    /// <summary>Shows the menu position block (default: yes).</summary>
    [Parameter] public bool ShowNavigationType { get; set; } = true;

    /// <summary>Shows the side menu appearance block (default: yes).</summary>
    [Parameter] public bool ShowVerticalNavbarAppearance { get; set; } = true;

    /// <summary>Shows the top bar shape block (default: yes).</summary>
    [Parameter] public bool ShowTopNavbarShape { get; set; } = true;

    /// <summary>Shows the top bar appearance block (default: yes).</summary>
    [Parameter] public bool ShowTopNavbarAppearance { get; set; } = true;

    /// <summary>
    /// Sample image of each option: it receives the block key and the value (those of the
    /// <c>?theme-control</c> query string: <c>("navigation-type", "combo")</c>, <c>("color-scheme", "dark")</c>…) and
    /// returns the URL or <see langword="null"/>. E.g. screenshots of each variant; without them, only the text.
    /// </summary>
    [Parameter] public Func<string, string, string?>? PreviewImage { get; set; }

    /// <summary>Own content at the end of the panel.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Whether the panel is open now.</summary>
    public bool IsVisible => _visible;

    private string PanelId => Id ?? DefaultId;

    // Without interactivity (Static SSR and prerender) the controls are handled by the ThemeInitScript script.
    private bool HandledByScript => !RendererInfo.IsInteractive;

    /// <summary>Opens the panel.</summary>
    public Task ShowAsync() => SetVisibleAsync(true);

    /// <summary>Closes the panel.</summary>
    public Task HideAsync() => SetVisibleAsync(false);

    /// <summary>Opens the panel if it is closed and closes it if it is open.</summary>
    public Task ToggleAsync() => SetVisibleAsync(!_visible);

    /// <inheritdoc />
    protected override void OnInitialized() => Theme.Changed += OnThemeChanged;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _labels = new SettingsPanelLabels
        {
            Title = Title,
            Subtitle = Subtitle,
            Close = CloseLabel,
            Reset = ResetText,
            ColorScheme = ColorSchemeText,
            Light = LightText,
            Dark = DarkText,
            Auto = AutoText,
            Palette = PaletteText,
            Typography = TypographyText,
            Rtl = RtlText,
            RtlDescription = RtlDescriptionText,
            NavigationType = NavigationTypeText,
            Vertical = VerticalText,
            Horizontal = HorizontalText,
            Combo = ComboText,
            Dual = DualText,
            VerticalNavbarAppearance = VerticalNavbarAppearanceText,
            TopNavbarShape = TopNavbarShapeText,
            TopNavbarAppearance = TopNavbarAppearanceText,
            DefaultOption = DefaultOptionText,
            Darker = DarkerText,
            Slim = SlimText,
            VerticalNavbarAppearanceUnavailable = VerticalNavbarAppearanceUnavailableText,
            TopNavbarShapeUnavailable = TopNavbarShapeUnavailableText,
            Toggle = ToggleText,
            ToggleLabel = ToggleLabel,
        }.Resolve(GetText);
        if (Visible != _visibleParameter)
        {
            _visibleParameter = Visible;
            _visible = Visible;
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await Theme.InitializeAsync();
        }
    }

    /// <summary>The side menu appearance does not apply without a side menu.</summary>
    internal static bool IsVerticalAppearanceDisabled(ThemeSettings settings) =>
        settings.NavbarPosition is NavbarPosition.Horizontal or NavbarPosition.Dual;

    /// <summary>The dual navbar has no slim shape.</summary>
    internal static bool IsTopShapeDisabled(ThemeSettings settings) =>
        settings.NavbarPosition == NavbarPosition.Dual;

    private async Task SetVisibleAsync(bool visible)
    {
        if (_visible == visible)
        {
            return;
        }

        _visible = visible;
        StateHasChanged();
        await VisibleChanged.InvokeAsync(visible);
    }

    private Task OnOffcanvasVisibleChangedAsync(bool visible)
    {
        if (_visible == visible)
        {
            return Task.CompletedTask;
        }

        _visible = visible;
        return VisibleChanged.InvokeAsync(visible);
    }

    private Task ResetAsync() => Theme.ResetAsync();

    private Task OnRtlChangedAsync(ChangeEventArgs args)
    {
        var rtl = args.Value switch
        {
            bool b => b,
            string s => bool.TryParse(s, out var b) && b,
            _ => false,
        };
        return Theme.UpdateAsync(s => s with { IsRtl = rtl });
    }

    private string SectionId(string key) => $"{PanelId}-{key}";

    private void OnThemeChanged() => _ = InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    public void Dispose() => Theme.Changed -= OnThemeChanged;

    private SettingOption Option(ColorScheme value, string? text, ColorScheme current, Func<ColorScheme, Func<ThemeSettings, ThemeSettings>> update) =>
        CreateOption(ThemeSettingsSerializer.ToToken(value), text, value == current, update(value));

    private SettingOption Option(NavbarPosition value, string? text, NavbarPosition current, Func<NavbarPosition, Func<ThemeSettings, ThemeSettings>> update) =>
        CreateOption(ThemeSettingsSerializer.ToToken(value), text, value == current, update(value));

    private SettingOption Option(NavbarAppearance value, string? text, NavbarAppearance current, Func<NavbarAppearance, Func<ThemeSettings, ThemeSettings>> update) =>
        CreateOption(ThemeSettingsSerializer.ToToken(value), text, value == current, update(value));

    private SettingOption Option(NavbarTopShape value, string? text, NavbarTopShape current, Func<NavbarTopShape, Func<ThemeSettings, ThemeSettings>> update) =>
        CreateOption(ThemeSettingsSerializer.ToToken(value), text, value == current, update(value));

    private List<SettingOption> VariantOptions(
        IEnumerable<ThemeVariant> variants, string? current, Func<string?, Func<ThemeSettings, ThemeSettings>> update)
    {
        var known = variants.DistinctBy(v => v.Name).ToList();
        // A saved name that is no longer registered looks like the default option.
        var isDefault = !known.Exists(v => v.Name == current);
        return
        [
            CreateOption(ThemeVariant.DefaultName, _labels.DefaultOption, isDefault, update(null)),
            .. known.Select(v => CreateOption(v.Name, v.DisplayName, v.Name == current, update(v.Name))),
        ];
    }

    private SettingOption CreateOption(string token, string? text, bool isChecked, Func<ThemeSettings, ThemeSettings> update) =>
        new(token, text ?? string.Empty, isChecked, () => Theme.UpdateAsync(update));

    /// <summary>An option of a block: value in the cookie's format, text, whether it is checked, and how to apply it.</summary>
    private sealed record SettingOption(string Token, string Text, bool Checked, Func<Task> Select);
}
