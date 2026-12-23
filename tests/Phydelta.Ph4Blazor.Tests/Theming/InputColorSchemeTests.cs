using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Theming;

public class InputColorSchemeTests : Ph4BlazorTestContext
{
    public InputColorSchemeTests() => SetRendererInfo(new RendererInfo("Server", isInteractive: true));

    private BunitJSModuleInterop ConfigurarModulo(string? guardado = null)
    {
        var modulo = JSInterop.SetupModule(ThemeState.ModulePath);
        modulo.Setup<string?>(ThemeState.ReadFunction, _ => true).SetResult(guardado);
        modulo.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(false);
        modulo.SetupVoid(ThemeState.WriteFunction, _ => true).SetVoidResult();
        modulo.SetupModule(ThemeState.WatchFunction, _ => true)
            .SetupVoid(ThemeState.DisposeFunction).SetVoidResult();
        return modulo;
    }

    [Fact]
    public void Render_BoundToThemeState_ShowsThreeOptionsAndMarksCurrent()
    {
        ConfigurarModulo(guardado: "color-scheme=auto");

        var cut = Render<InputColorScheme>(p => p.Add(c => c.Id, "tema"));

        cut.Find("[role=radiogroup]").ShouldHaveAria("label", "Tema");
        var radios = cut.FindAll("input[type=radio]");
        Assert.Equal(["light", "dark", "auto"], radios.Select(r => r.GetAttribute("value")));
        Assert.All(radios, r => Assert.Equal("tema", r.GetAttribute("name")));
        cut.WaitForAssertion(() => Assert.True(cut.Find("#tema-auto").HasAttribute("checked")));
        Assert.Equal("Automático", cut.Find("label[for=tema-auto]").TextContent);
        cut.Find("#tema-light").ShouldHaveClasses("form-check-input");
    }

    [Fact]
    public void Change_BoundToThemeState_ChangesTheme()
    {
        ConfigurarModulo();
        var cut = Render<InputColorScheme>(p => p.Add(c => c.Id, "tema"));

        cut.Find("#tema-dark").Change("dark");

        Assert.Equal(ColorScheme.Dark, Services.GetRequiredService<ThemeState>().Settings.ColorScheme);
        Assert.True(cut.Find("#tema-dark").HasAttribute("checked"));
    }

    [Fact]
    public void Change_Controlled_NotifiesWithoutChangingTheme()
    {
        ColorScheme? recibido = null;
        var cut = Render<InputColorScheme>(p => p
            .Add(c => c.Id, "pref")
            .Add(c => c.Value, ColorScheme.Light)
            .Add(c => c.ValueChanged, v => recibido = v));

        cut.Find("#pref-auto").Change("auto");

        Assert.Equal(ColorScheme.Auto, recibido);
        Assert.Equal(ColorScheme.Light, Services.GetRequiredService<ThemeState>().Settings.ColorScheme);
        // Controlled: does not talk to JavaScript.
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_WithClassAndAttributes_AppliesToGroup()
    {
        ConfigurarModulo();

        var cut = Render<InputColorScheme>(p => p
            .Add(c => c.Class, "mb-3")
            .Add(c => c.Inline, false)
            .AddUnmatched("data-test", "x"));

        var grupo = cut.Find("[role=radiogroup]");
        grupo.ShouldHaveClasses("mb-3");
        Assert.Equal("x", grupo.GetAttribute("data-test"));
        Assert.All(cut.FindAll(".form-check"), d => d.ShouldNotHaveClasses("form-check-inline"));
    }
}
