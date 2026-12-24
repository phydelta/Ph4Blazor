using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class SettingsPanelTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop _tema = default!;

    private void ConfigurarTema(string? guardado = null)
    {
        _tema = JSInterop.SetupModule(ThemeState.ModulePath);
        _tema.Setup<string?>(ThemeState.ReadFunction, _ => true).SetResult(guardado);
        _tema.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(false);
        _tema.SetupVoid(ThemeState.WriteFunction, _ => true).SetVoidResult();
        _tema.SetupModule(ThemeState.WatchFunction, _ => true)
            .SetupVoid(ThemeState.DisposeFunction).SetVoidResult();
    }

    private ThemeState Tema => Services.GetRequiredService<ThemeState>();

    private static IElement Panel(IRenderedComponent<SettingsPanel> cut) => cut.Find(".offcanvas");

    private static IElement Opcion(IRenderedComponent<SettingsPanel> cut, string clave, string valor) =>
        cut.Find($"[data-p4b-setting-section='{clave}'] input[value='{valor}']");

    private static IElement Seccion(IRenderedComponent<SettingsPanel> cut, string clave) =>
        cut.Find($"[data-p4b-setting-section='{clave}']");

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersClosedPanelWithAllSections()
    {
        ConfigurarTema();

        var cut = Render<SettingsPanel>();

        var panel = Panel(cut);
        Assert.Equal(SettingsPanel.DefaultId, panel.Id);
        panel.ShouldHaveClasses("offcanvas", "offcanvas-end", "settings-panel").ShouldNotHaveClasses("show");
        Assert.Equal("Personalizar el tema", cut.Find(".offcanvas-title").TextContent.Trim());
        Assert.Equal(6, cut.FindAll("[data-p4b-setting-section]").Count);
        Assert.Equal(
            ["color-scheme", "rtl", "navigation-type", "vertical-navbar-appearance", "horizontal-navbar-shape", "horizontal-navbar-appearance"],
            cut.FindAll("[data-p4b-setting-section]").Select(s => s.GetAttribute("data-p4b-setting-section")!));
        cut.Find(".offcanvas-header button[aria-label='Cerrar']");
        Assert.Equal("Restablecer", cut.Find(".offcanvas-header > button").TextContent.Trim());
        // Interactive: the component handles the controls, not the script.
        Assert.Empty(cut.FindAll("[data-p4b-theme-setting]"));
        Assert.Empty(cut.FindAll("[data-p4b-theme-reset]"));
        Assert.Empty(cut.FindAll(".setting-toggle"));
    }

    [Fact]
    public void Render_Options_AreAccessibleRadioGroupsWithCurrentValue()
    {
        ConfigurarTema("color-scheme=dark&navigation-type=combo");

        var cut = Render<SettingsPanel>();

        cut.WaitForAssertion(() => Assert.True(Opcion(cut, "color-scheme", "dark").HasAttribute("checked")));
        Assert.False(Opcion(cut, "color-scheme", "light").HasAttribute("checked"));
        Assert.True(Opcion(cut, "navigation-type", "combo").HasAttribute("checked"));
        var grupo = Seccion(cut, "color-scheme").QuerySelector("[role=radiogroup]")!;
        var titulo = Seccion(cut, "color-scheme").QuerySelector("h5")!;
        grupo.ShouldHaveAria("labelledby", titulo.Id!);
        Assert.Equal("Esquema de color", titulo.TextContent);
        var claro = Opcion(cut, "color-scheme", "light");
        Assert.Equal("radio", claro.GetAttribute("type"));
        Assert.Equal("Claro", cut.Find($"label[for='{claro.Id}']").TextContent.Trim());
        var rtl = Seccion(cut, "rtl").QuerySelector("input")!;
        rtl.ShouldHaveRole("switch");
        Assert.Equal("checkbox", rtl.GetAttribute("type"));
    }

    [Fact]
    public void Render_ShowAndLabels_HideSectionsAndChangeTexts()
    {
        ConfigurarTema();

        var cut = Render<SettingsPanel>(p => p
            .Add(c => c.ShowRtl, false)
            .Add(c => c.ShowNavigationType, false)
            .Add(c => c.ShowVerticalNavbarAppearance, false)
            .Add(c => c.ShowReset, false)
            .Add(c => c.Title, "Theme")
            .Add(c => c.ColorSchemeText, "Scheme")
            .Add(c => c.LightText, "Light")
            .Add(c => c.ChildContent, (RenderFragment)(b => b.AddMarkupContent(0, "<div id=\"propia\"></div>"))));

        Assert.Equal(3, cut.FindAll("[data-p4b-setting-section]").Count);
        Assert.Equal("Theme", cut.Find(".offcanvas-title").TextContent.Trim());
        Assert.Equal("Scheme", Seccion(cut, "color-scheme").QuerySelector("h5")!.TextContent);
        Assert.Empty(cut.FindAll(".offcanvas-header > button"));
        cut.Find(".offcanvas-body #propia");
    }

    [Fact]
    public async Task Palettes_Registered_AreOfferedAndApplied()
    {
        Services.Configure<Ph4BlazorOptions>(o =>
        {
            o.Palettes.Add(new ThemeVariant("one", "One"));
            o.Palettes.Add(new ThemeVariant("two", "Two"));
            o.Typographies.Add(new ThemeVariant("serif", "Serif"));
        });
        ConfigurarTema("palette=two");

        var cut = Render<SettingsPanel>();

        cut.WaitForAssertion(() => Assert.True(Opcion(cut, "palette", "two").HasAttribute("checked")));
        Assert.Equal(["default", "one", "two"], Seccion(cut, "palette").QuerySelectorAll("input").Select(i => i.GetAttribute("value")));
        Assert.Equal("Paleta de colores", Seccion(cut, "palette").QuerySelector("h5")!.TextContent);
        Assert.True(Opcion(cut, "typography", "default").HasAttribute("checked"));

        var theme = Services.GetRequiredService<ThemeState>();
        await Opcion(cut, "palette", "one").ChangeAsync(new ChangeEventArgs { Value = "one" });
        await Opcion(cut, "typography", "serif").ChangeAsync(new ChangeEventArgs { Value = "serif" });
        Assert.Equal(("one", "serif"), (theme.Settings.Palette, theme.Settings.Typography));

        await Opcion(cut, "palette", "default").ChangeAsync(new ChangeEventArgs { Value = "default" });
        Assert.Equal((null, "serif"), (theme.Settings.Palette, theme.Settings.Typography));
    }

    [Fact]
    public void Palettes_SavedNameNotRegistered_ShowsDefaultOption()
    {
        Services.Configure<Ph4BlazorOptions>(o => o.Palettes.Add(new ThemeVariant("one", "One")));
        ConfigurarTema("palette=removed");

        var cut = Render<SettingsPanel>();

        Assert.True(Opcion(cut, "palette", "default").HasAttribute("checked"));
        Assert.False(Opcion(cut, "palette", "one").HasAttribute("checked"));
    }

    [Fact]
    public void Palettes_ShowPaletteFalse_HidesBlock()
    {
        Services.Configure<Ph4BlazorOptions>(o => o.Palettes.Add(new ThemeVariant("one", "One")));
        ConfigurarTema();

        var cut = Render<SettingsPanel>(p => p.Add(c => c.ShowPalette, false));

        Assert.Empty(cut.FindAll("[data-p4b-setting-section=palette]"));
    }

    [Fact]
    public void Render_PreviewImage_RendersThumbnailOfEachOption()
    {
        ConfigurarTema();

        var cut = Render<SettingsPanel>(p => p.Add(c => c.PreviewImage, (clave, valor) => clave == "color-scheme" ? $"/img/{valor}.png" : null));

        Assert.Equal("/img/dark.png", cut.Find($"label[for='{Opcion(cut, "color-scheme", "dark").Id}'] img").GetAttribute("src"));
        Assert.Empty(Seccion(cut, "navigation-type").QuerySelectorAll("img"));
    }

    [Fact]
    public void Render_OwnId_PrefixesSectionIds()
    {
        ConfigurarTema();

        var cut = Render<SettingsPanel>(p => p.Add(c => c.Id, "ajustes"));

        Assert.Equal("ajustes", Panel(cut).Id);
        Assert.Equal("ajustes-color-scheme", Seccion(cut, "color-scheme").QuerySelector("h5")!.Id);
    }

    [Theory]
    [InlineData(NavbarPosition.Vertical, false, false)]
    [InlineData(NavbarPosition.Combo, false, false)]
    [InlineData(NavbarPosition.Horizontal, true, false)]
    [InlineData(NavbarPosition.Dual, true, true)]
    public void Options_ByNavigation_DisableNotApplicableOnes(NavbarPosition posicion, bool lateral, bool forma)
    {
        Assert.Equal(lateral, SettingsPanel.IsVerticalAppearanceDisabled(ThemeSettings.Default with { NavbarPosition = posicion }));
        Assert.Equal(forma, SettingsPanel.IsTopShapeDisabled(ThemeSettings.Default with { NavbarPosition = posicion }));
    }

    [Fact]
    public void Render_DoubleNavigation_DisablesWithNotice()
    {
        ConfigurarTema("navigation-type=dual");

        var cut = Render<SettingsPanel>();

        cut.WaitForAssertion(() => Assert.True(Opcion(cut, "vertical-navbar-appearance", "darker").HasAttribute("disabled")));
        Assert.True(Opcion(cut, "horizontal-navbar-shape", "slim").HasAttribute("disabled"));
        Assert.False(Opcion(cut, "horizontal-navbar-appearance", "darker").HasAttribute("disabled"));
        var aviso = Seccion(cut, "horizontal-navbar-shape").QuerySelector("p")!;
        Assert.Equal("No disponible con la navegación doble.", aviso.TextContent);
        Seccion(cut, "horizontal-navbar-shape").QuerySelector("[role=radiogroup]")!.ShouldHaveAria("describedby", aviso.Id!);
    }

    [Fact]
    public void Render_AllTexts_ReplaceLocalizedOnes()
    {
        // #131: each text parameter reaches its place (with double navigation both notices are visible).
        Services.Configure<Ph4BlazorOptions>(o =>
        {
            o.Palettes.Add(new ThemeVariant("one", "One"));
            o.Typographies.Add(new ThemeVariant("serif", "Serif"));
        });
        ConfigurarTema("navigation-type=dual");
        var textos = typeof(SettingsPanel).GetProperties()
            .Where(p => p.PropertyType == typeof(string) && p.GetCustomAttributes(typeof(ParameterAttribute), true).Length > 0
                && (p.Name.EndsWith("Text", StringComparison.Ordinal) || p.Name.EndsWith("Label", StringComparison.Ordinal)
                    || p.Name is "Title" or "Subtitle"))
            .ToList();
        Assert.Equal(27, textos.Count);

        var cut = Render(b =>
        {
            b.OpenComponent<SettingsPanel>(0);
            b.AddAttribute(1, nameof(SettingsPanel.ShowToggle), true);
            foreach (var texto in textos)
            {
                b.AddAttribute(2, texto.Name, $"t-{texto.Name}");
            }

            b.CloseComponent();
        }).FindComponent<SettingsPanel>();

        cut.WaitForAssertion(() => Assert.True(Opcion(cut, "horizontal-navbar-shape", "slim").HasAttribute("disabled")));
        Assert.All(textos, t => Assert.Contains($"t-{t.Name}<", cut.Markup.Replace("\"", "<", StringComparison.Ordinal),
            StringComparison.Ordinal));
    }

    // -----------------------------------------------------------------------------------------------------
    // Events
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Change_OnOption_UpdatesAndSavesTheme()
    {
        ConfigurarTema();
        var cut = Render<SettingsPanel>();

        Opcion(cut, "color-scheme", "dark").Change("dark");
        Opcion(cut, "navigation-type", "horizontal").Change("horizontal");

        Assert.Equal(ColorScheme.Dark, Tema.Settings.ColorScheme);
        Assert.Equal(NavbarPosition.Horizontal, Tema.Settings.NavbarPosition);
        cut.WaitForAssertion(() => Assert.True(Opcion(cut, "vertical-navbar-appearance", "default").HasAttribute("disabled")));
        Assert.NotEmpty(_tema.Invocations[ThemeState.WriteFunction]);
    }

    [Theory]
    [InlineData("vertical-navbar-appearance", "darker")]
    [InlineData("horizontal-navbar-shape", "slim")]
    [InlineData("horizontal-navbar-appearance", "darker")]
    public void Change_BarOptions_UpdateTheirFit(string clave, string valor)
    {
        ConfigurarTema();
        var cut = Render<SettingsPanel>();

        Opcion(cut, clave, valor).Change(valor);

        var s = Tema.Settings;
        Assert.Equal(clave == "vertical-navbar-appearance" ? NavbarAppearance.Darker : NavbarAppearance.Default, s.NavbarVerticalStyle);
        Assert.Equal(clave == "horizontal-navbar-shape" ? NavbarTopShape.Slim : NavbarTopShape.Default, s.NavbarTopShape);
        Assert.Equal(clave == "horizontal-navbar-appearance" ? NavbarAppearance.Darker : NavbarAppearance.Default, s.NavbarTopStyle);
    }

    [Fact]
    public void Change_RtlToggle_ChangesDirection()
    {
        ConfigurarTema();
        var cut = Render<SettingsPanel>();

        Seccion(cut, "rtl").QuerySelector("input")!.Change(true);
        Assert.True(Tema.Settings.IsRtl);

        Seccion(cut, "rtl").QuerySelector("input")!.Change(false);
        Assert.False(Tema.Settings.IsRtl);
    }

    [Fact]
    public void Click_Reset_RestoresDefaultValues()
    {
        ConfigurarTema("color-scheme=dark&navigation-type=dual&rtl=true");
        var cut = Render<SettingsPanel>();
        cut.WaitForAssertion(() => Assert.Equal(NavbarPosition.Dual, Tema.Settings.NavbarPosition));

        cut.Find(".offcanvas-header > button").Click();

        Assert.Equal(ThemeSettings.Default, Tema.Settings);
        cut.WaitForAssertion(() => Assert.True(Opcion(cut, "navigation-type", "vertical").HasAttribute("checked")));
    }

    [Fact]
    public void Click_FloatingButton_OpensPanelAndNotifies()
    {
        ConfigurarTema();
        var js = SuperposicionJs.Configurar(JSInterop);
        bool? visible = null;
        var cut = Render<SettingsPanel>(p => p.Add(c => c.ShowToggle, true).Add(c => c.VisibleChanged, (bool v) => visible = v));
        var boton = cut.Find("button.setting-toggle");
        boton.ShouldHaveAria("controls", SettingsPanel.DefaultId).ShouldHaveAria("expanded", "false").ShouldHaveAria("label", "Personalizar el tema");
        Assert.Equal("Personalizar", boton.QuerySelector("small")!.TextContent);

        boton.Click();

        Assert.True(visible);
        Assert.True(cut.Instance.IsVisible);
        cut.WaitForAssertion(() => Panel(cut).ShouldHaveClasses("show"));
        cut.Find("button.setting-toggle").ShouldHaveAria("expanded", "true");
        Assert.Equal(1, js.Llamadas(OverlayJsModule.LayerFunction));
    }

    [Fact]
    public void Click_CloseButton_ClosesVisiblePanel()
    {
        ConfigurarTema();
        SuperposicionJs.Configurar(JSInterop);
        bool? visible = null;
        var cut = Render<SettingsPanel>(p => p.Add(c => c.Visible, true).Add(c => c.VisibleChanged, (bool v) => visible = v));
        cut.WaitForAssertion(() => Panel(cut).ShouldHaveClasses("show"));

        cut.Find(".offcanvas-header button[aria-label='Cerrar']").Click();

        Assert.False(visible);
        cut.WaitForAssertion(() => Panel(cut).ShouldNotHaveClasses("show"));
    }

    [Fact]
    public async Task ShowAsyncHideAsyncToggleAsync_ChangeVisibility()
    {
        ConfigurarTema();
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<SettingsPanel>();

        await cut.InvokeAsync(cut.Instance.ShowAsync);
        Assert.True(cut.Instance.IsVisible);
        await cut.InvokeAsync(cut.Instance.ToggleAsync);
        Assert.False(cut.Instance.IsVisible);
        await cut.InvokeAsync(cut.Instance.ToggleAsync);
        await cut.InvokeAsync(cut.Instance.HideAsync);
        Assert.False(cut.Instance.IsVisible);
    }

    [Fact]
    public async Task Dispose_Visible_ReleasesLayerAndStopsListeningToTheme()
    {
        ConfigurarTema();
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Render<SettingsPanel>(p => p.Add(c => c.Visible, true));
        cut.WaitForAssertion(() => Assert.Equal(1, js.Llamadas(OverlayJsModule.LayerFunction)));

        await DisposeComponentsAsync();
        await Tema.SetColorSchemeAsync(ColorScheme.Dark);

        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Capa));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_Controls_CarryKeyForThemeScript()
    {
        UsarStaticSsr();

        var cut = Render<SettingsPanel>();

        Assert.Equal("color-scheme", Opcion(cut, "color-scheme", "dark").GetAttribute("data-p4b-theme-setting"));
        Assert.Equal("rtl", Seccion(cut, "rtl").QuerySelector("input")!.GetAttribute("data-p4b-theme-setting"));
        Assert.Equal("navigation-type", Opcion(cut, "navigation-type", "dual-nav").GetAttribute("data-p4b-theme-setting"));
        Assert.Equal(14, cut.FindAll("[data-p4b-theme-setting]").Count);
        Assert.True(cut.Find(".offcanvas-header > button").HasAttribute("data-p4b-theme-reset"));
        // The X would do nothing without interactivity.
        Assert.Empty(cut.FindAll(".offcanvas-header button[aria-label='Cerrar'], .offcanvas-header a"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_VisibleWithLinks_RendersOpenPanelAndLinks()
    {
        UsarStaticSsr();

        var cut = Render<SettingsPanel>(p => p
            .Add(c => c.Visible, true)
            .Add(c => c.ShowToggle, true)
            .Add(c => c.ToggleHref, "/?ajustes=true")
            .Add(c => c.CloseHref, "/"));

        Panel(cut).ShouldHaveClasses("show");
        Assert.Equal("/", cut.Find(".offcanvas-header a[aria-label='Cerrar']").GetAttribute("href"));
        var toggle = cut.Find("a.setting-toggle");
        Assert.Equal("/?ajustes=true", toggle.GetAttribute("href"));
        toggle.ShouldHaveAria("label", "Personalizar el tema");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_ShowToggleWithoutToggleHref_DoesNotRenderButton()
    {
        UsarStaticSsr();

        var cut = Render<SettingsPanel>(p => p.Add(c => c.ShowToggle, true));

        Assert.Empty(cut.FindAll(".setting-toggle"));
    }

    [Fact]
    public void Prerender_Render_RendersPanelWithKeysWithoutJs()
    {
        UsarPrerender();

        var cut = Render<SettingsPanel>(p => p.Add(c => c.ShowToggle, true).SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.NotEmpty(cut.FindAll("[data-p4b-theme-setting]"));
        Panel(cut).ShouldNotHaveClasses("show");
        Assert.Empty(JSInterop.Invocations);
    }
}
