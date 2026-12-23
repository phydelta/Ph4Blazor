using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class HotkeyTests : Ph4BlazorTestContext
{
    private HotkeyService Servicio => Services.GetRequiredService<HotkeyService>();

    [Fact]
    public void Render_Interactive_RendersNothingAndRegistersShortcut()
    {
        var js = AtajosJs.Configurar(JSInterop);

        var cut = Render<Hotkey>(p => p
            .Add(x => x.Keys, "Mod+K")
            .Add(x => x.Description, "Buscar")
            .Add(x => x.Group, "General"));

        Assert.Empty(cut.Markup.Trim());
        var registro = Assert.Single(Servicio.Registrations);
        Assert.Same(registro, cut.Instance.Registration);
        Assert.Equal(HotkeyCombination.Parse("Mod+K"), registro.Combination);
        Assert.Equal("Buscar", registro.Description);
        Assert.Equal("General", registro.Group);
        Assert.True(registro.Options.PreventDefault);
        Assert.False(registro.Options.AllowInInputs);
        Assert.True(registro.Options.ShowInHelp);
        Assert.Equal("k", Assert.Single(js.Entradas())["key"]);
    }

    [Fact]
    public async Task OnHotkey_FromBrowser_FiresOnPressed()
    {
        AtajosJs.Configurar(JSInterop);
        var pulsado = 0;
        var cut = Render<Hotkey>(p => p.Add(x => x.Keys, "?").Add(x => x.OnPressed, () => pulsado++));

        await cut.InvokeAsync(() => Servicio.OnHotkey(cut.Instance.Registration!.Id));

        Assert.Equal(1, pulsado);
    }

    [Fact]
    public void Render_Options_ReachBrowser()
    {
        var js = AtajosJs.Configurar(JSInterop);

        Render<Hotkey>(p => p
            .Add(x => x.Keys, "Ctrl+S")
            .Add(x => x.PreventDefault, false)
            .Add(x => x.AllowInInputs, true)
            .Add(x => x.ShowInHelp, false));

        var entrada = Assert.Single(js.Entradas());
        Assert.Equal(false, entrada["preventDefault"]);
        Assert.Equal(true, entrada["allowInInputs"]);
        Assert.Equal(true, entrada["ctrl"]);
        Assert.False(Assert.Single(Servicio.Registrations).Options.ShowInHelp);
    }

    [Fact]
    public void Enabled_WhenDisablingAndEnabling_RemovesAndRegistersAgain()
    {
        var js = AtajosJs.Configurar(JSInterop);
        var cut = Render<Hotkey>(p => p.Add(x => x.Keys, "g"));

        cut.Render(p => p.Add(x => x.Enabled, false));

        Assert.Empty(Servicio.Registrations);
        Assert.Null(cut.Instance.Registration);
        Assert.Empty(js.Entradas());

        cut.Render(p => p.Add(x => x.Enabled, true));

        Assert.Single(Servicio.Registrations);
    }

    [Fact]
    public void Keys_OnChange_ReplacesRegistration()
    {
        AtajosJs.Configurar(JSInterop);
        var cut = Render<Hotkey>(p => p.Add(x => x.Keys, "g"));
        var anterior = cut.Instance.Registration!;

        cut.Render(p => p.Add(x => x.Keys, "h"));

        Assert.False(anterior.IsActive);
        Assert.Equal("h", Assert.Single(Servicio.Registrations).Combination.Key);
    }

    [Fact]
    public void Render_SameParameters_DoesNotRegisterAgain()
    {
        var js = AtajosJs.Configurar(JSInterop);
        var cut = Render<Hotkey>(p => p.Add(x => x.Keys, "g").Add(x => x.Description, "Ir"));

        cut.Render(p => p.Add(x => x.Keys, "g").Add(x => x.Description, "Ir"));

        Assert.Equal(1, js.Llamadas(HotkeyService.UpdateFunction));
    }

    [Fact]
    public void Render_InsideHotkeyScope_LimitsShortcutToElement()
    {
        var js = AtajosJs.Configurar(JSInterop);

        Render<HotkeyScope>(p => p.AddChildContent<Hotkey>(h => h.Add(x => x.Keys, "Mod+Enter")));

        var registro = Assert.Single(Servicio.Registrations);
        Assert.True(registro.IsScoped);
        Assert.IsType<ElementReference>(Assert.Single(js.Entradas())["scope"]);
    }

    [Fact]
    public void Render_GlobalInsideHotkeyScope_IsGlobal()
    {
        var js = AtajosJs.Configurar(JSInterop);

        Render<HotkeyScope>(p => p.AddChildContent<Hotkey>(h => h.Add(x => x.Keys, "Mod+K").Add(x => x.Global, true)));

        Assert.False(Assert.Single(Servicio.Registrations).IsScoped);
        Assert.Null(Assert.Single(js.Entradas())["scope"]);
    }

    [Fact]
    public async Task DisposeAsync_OnLeavingPage_RemovesShortcut()
    {
        var js = AtajosJs.Configurar(JSInterop);
        var cut = Render<Hotkey>(p => p.Add(x => x.Keys, "g"));
        var registro = cut.Instance.Registration!;

        await DisposeComponentsAsync();

        Assert.False(registro.IsActive);
        Assert.Empty(Servicio.Registrations);
        Assert.Empty(js.Entradas());
    }

    [Fact]
    public void Render_InvalidKeys_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => Render<Hotkey>(p => p.Add(x => x.Keys, "Ctrl+")));
    }

    [Fact]
    public void Render_StaticSsr_DoesNotRegisterOrCallJs()
    {
        UsarStaticSsr();

        Render<Hotkey>(p => p.Add(x => x.Keys, "Mod+K"));

        Assert.Empty(Servicio.Registrations);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Prerender_DoesNotRegisterOrCallJs()
    {
        UsarPrerender();

        Render<Hotkey>(p => p.Add(x => x.Keys, "Mod+K").SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(Servicio.Registrations);
        Assert.Empty(JSInterop.Invocations);
    }
}
