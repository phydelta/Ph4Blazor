using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Theming;

public class ThemeToggleTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop _modulo = default!;

    private void ConfigurarModulo(string? guardado = null, bool sistemaOscuro = false)
    {
        _modulo = JSInterop.SetupModule(ThemeState.ModulePath);
        _modulo.Setup<string?>(ThemeState.ReadFunction, _ => true).SetResult(guardado);
        _modulo.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(sistemaOscuro);
        _modulo.SetupVoid(ThemeState.WriteFunction, _ => true).SetVoidResult();
        _modulo.SetupModule(ThemeState.WatchFunction, _ => true)
            .SetupVoid(ThemeState.DisposeFunction).SetVoidResult();
    }

    private IRenderedComponent<ThemeToggle> RenderInteractivo(Action<ComponentParameterCollectionBuilder<ThemeToggle>>? parametros = null)
    {
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));
        return Render(parametros ?? (_ => { }));
    }

    [Fact]
    public void Render_LightMode_IsAccessibleToggleUnchecked()
    {
        ConfigurarModulo();

        var cut = RenderInteractivo();

        var boton = cut.Find("button");
        boton.ShouldHaveRole("switch").ShouldHaveAria("checked", "false").ShouldHaveAria("label", "Modo oscuro");
        Assert.Equal("button", boton.GetAttribute("type"));
        cut.Find("span.theme-control-toggle");
        Assert.False(cut.Find("[data-p4b-theme-icon=light]").HasAttribute("hidden"));
        Assert.True(cut.Find("[data-p4b-theme-icon=dark]").HasAttribute("hidden"));
    }

    [Fact]
    public void Render_DarkThemeSaved_AppearsCheckedAfterSync()
    {
        ConfigurarModulo(guardado: "color-scheme=dark");

        var cut = RenderInteractivo();

        cut.WaitForAssertion(() => cut.Find("button").ShouldHaveAria("checked", "true"));
        Assert.False(cut.Find("[data-p4b-theme-icon=dark]").HasAttribute("hidden"));
    }

    [Fact]
    public void Click_LightMode_GoesToDarkAndSaves()
    {
        ConfigurarModulo();
        var cut = RenderInteractivo();

        cut.Find("button").Click();

        cut.Find("button").ShouldHaveAria("checked", "true");
        Assert.Equal(ColorScheme.Dark, Services.GetRequiredService<ThemeState>().Settings.ColorScheme);
        Assert.Contains(_modulo.Invocations[ThemeState.WriteFunction],
            i => (string?)i.Arguments[1] == ThemeSettingsSerializer.Serialize(ThemeSettings.Default with { ColorScheme = ColorScheme.Dark }));
    }

    [Fact]
    public void Click_AutoWithDarkSystem_GoesToLight()
    {
        ConfigurarModulo(guardado: "color-scheme=auto", sistemaOscuro: true);
        var cut = RenderInteractivo();
        cut.WaitForAssertion(() => cut.Find("button").ShouldHaveAria("checked", "true"));

        cut.Find("button").Click();

        cut.Find("button").ShouldHaveAria("checked", "false");
        Assert.Equal(ColorScheme.Light, Services.GetRequiredService<ThemeState>().Settings.ColorScheme);
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutReplacing()
    {
        ConfigurarModulo();

        var cut = RenderInteractivo(p => p.Add(c => c.Class, "ms-2 theme-control-toggle-label"));

        cut.Find("button")
            .ShouldHaveClasses("theme-control-toggle-label", "border-0", "ms-2")
            .ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithAdditionalAttributes_PropagatesToButton()
    {
        ConfigurarModulo();

        var cut = RenderInteractivo(p => p
            .Add(c => c.Id, "tema")
            .Add(c => c.AriaLabel, "Dark mode")
            .AddUnmatched("data-test", "x"));

        var boton = cut.Find("button");
        Assert.Equal("tema", boton.Id);
        Assert.Equal("x", boton.GetAttribute("data-test"));
        boton.ShouldHaveAria("label", "Dark mode");
    }

    [Fact]
    public void Render_Interactive_DoesNotDelegateToScript()
    {
        ConfigurarModulo();

        var cut = RenderInteractivo();

        Assert.False(cut.Find("button").HasAttribute("data-p4b-theme-toggle"));
    }

    [Fact]
    public void Render_WithoutInteractivity_MarksForScriptAndDoesNotCallJavaScript()
    {
        Services.AddPh4Blazor().UseThemeCookie((_, _) => "color-scheme=dark");
        SetRendererInfo(new RendererInfo("Static", isInteractive: false));

        var cut = Render<ThemeToggle>();

        var boton = cut.Find("button");
        Assert.True(boton.HasAttribute("data-p4b-theme-toggle"));
        boton.ShouldHaveAria("checked", "true");
    }

    [Fact]
    public async Task Dispose_AfterUnmount_StopsListeningToChanges()
    {
        ConfigurarModulo();
        var cut = RenderInteractivo();
        var estado = Services.GetRequiredService<ThemeState>();

        await DisposeComponentsAsync();
        var renderizados = cut.RenderCount;
        estado.ApplyClientState("color-scheme=dark", prefersDark: false);

        Assert.Equal(renderizados, cut.RenderCount);
    }

    [Fact]
    public void Render_Slim_UsesNarrowVariantWithText()
    {
        ConfigurarModulo();

        var cut = RenderInteractivo(p => p.Add(c => c.Slim, true).Add(c => c.SlimLightText, "Dark").Add(c => c.SlimDarkText, "Light"));

        cut.Find("span.theme-control-toggle.theme-control-toggle-slim");
        Assert.Equal("Dark", cut.Find("[data-p4b-theme-icon=light] .fw-bold").TextContent);
        Assert.Equal("Light", cut.Find("[data-p4b-theme-icon=dark] .fw-bold").TextContent);
        Assert.NotNull(cut.Find("[data-p4b-theme-icon=light] svg"));
        // It is still the same accessible toggle.
        cut.Find("button").ShouldHaveRole("switch").ShouldHaveAria("label", "Modo oscuro");
    }

    [Fact]
    public void Render_OutsideNavbarIcons_NotWrappedInLi()
    {
        ConfigurarModulo();

        var cut = RenderInteractivo();

        Assert.Empty(cut.FindAll("li"));
        Assert.Empty(cut.FindAll(".theme-control-toggle-slim"));
    }

    [Fact]
    public void Render_InsideNarrowNavbarIcons_GoesInItsLiAndUsesNarrowVariant()
    {
        ConfigurarModulo();
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));

        var cut = Render(b =>
        {
            b.OpenComponent<NavbarIcons>(0);
            b.AddComponentParameter(1, nameof(NavbarIcons.Slim), true);
            b.AddComponentParameter(2, nameof(NavbarIcons.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<ThemeToggle>(0);
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        var li = cut.Find("ul.navbar-nav-icons > li.nav-item");
        Assert.NotNull(li.QuerySelector(".theme-control-toggle-slim button[role=switch]"));
    }

    [Fact]
    public void Render_SlimFalseInsideNarrowNavbarIcons_UsesNormalVariant()
    {
        ConfigurarModulo();
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));

        var cut = Render(b =>
        {
            b.OpenComponent<NavbarIcons>(0);
            b.AddComponentParameter(1, nameof(NavbarIcons.Slim), true);
            b.AddComponentParameter(2, nameof(NavbarIcons.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<ThemeToggle>(0);
                c.AddComponentParameter(1, nameof(ThemeToggle.Slim), false);
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        Assert.Empty(cut.FindAll(".theme-control-toggle-slim"));
    }
}
