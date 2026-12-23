using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class HotkeysHelpTests : Ph4BlazorTestContext
{
    private HotkeyService Servicio => Services.GetRequiredService<HotkeyService>();

    [Fact]
    public void Render_Closed_DoesNotRenderModalAndRegistersHelpShortcut()
    {
        var js = AtajosJs.Configurar(JSInterop);

        var cut = Render<HotkeysHelp>();

        Assert.Empty(cut.FindAll(".modal"));
        var registro = Assert.Single(Servicio.Registrations);
        Assert.Equal("?", registro.Combination.Key);
        Assert.Equal("Mostrar los atajos de teclado", registro.Description);
        Assert.False(registro.IsScoped);
        Assert.Single(js.Entradas());
    }

    [Fact]
    public void Render_NullKeys_DoesNotRegisterShortcutOrCallJs()
    {
        var cut = Render<HotkeysHelp>(p => p.Add(x => x.Keys, null));

        Assert.Empty(Servicio.Registrations);
        Assert.Empty(JSInterop.Invocations);
        Assert.Empty(cut.FindAll(".modal"));
    }

    [Fact]
    public async Task OnHotkey_QuestionMark_OpensHelpWithGroupedShortcuts()
    {
        AtajosJs.Configurar(JSInterop);
        SuperposicionJs.Configurar(JSInterop);
        var visibles = new List<bool>();
        var cut = Render<HotkeysHelp>(p => p.Add(x => x.VisibleChanged, v => visibles.Add(v)));
        await cut.InvokeAsync(async () =>
        {
            await Servicio.RegisterAsync("Mod+S", () => { }, new HotkeyOptions { Description = "Guardar", Group = "Edición" });
            await Servicio.RegisterAsync("Mod+K", () => { }, new HotkeyOptions { Description = "Buscar" });
            await Servicio.RegisterAsync("x", () => { }, new HotkeyOptions { Description = "Oculto", ShowInHelp = false });
        });

        var ayuda = Servicio.Registrations.First(r => r.Combination.Key == "?");
        await cut.InvokeAsync(() => Servicio.OnHotkey(ayuda.Id));

        Assert.True(cut.Instance.IsVisible);
        Assert.Equal([true], visibles);
        Assert.Equal("Atajos de teclado", cut.Find(".modal-title").TextContent);
        Assert.Equal(["Edición"], cut.FindAll("h3").Select(h => h.TextContent));
        Assert.Equal("h6 text-body-tertiary mt-3 mb-2", cut.Find("h3").GetAttribute("class"));
        var tablas = cut.FindAll("table");
        Assert.Equal(2, tablas.Count);
        Assert.All(tablas, t => Assert.Equal("table table-sm align-middle mb-0", t.GetAttribute("class")));
        var filas = cut.FindAll("tbody tr").Select(f => f.QuerySelector("td")!.TextContent).ToArray();
        Assert.Equal(["Mostrar los atajos de teclado", "Buscar", "Guardar"], filas);
        Assert.DoesNotContain("Oculto", cut.Markup, StringComparison.Ordinal);
        Assert.Equal("visually-hidden", cut.Find("thead").GetAttribute("class"));
        Assert.Equal("text-nowrap text-end", cut.Find("tbody td:last-child").GetAttribute("class"));
        Assert.NotNull(cut.Find("tbody td:last-child kbd.p4b-kbd"));
    }

    [Fact]
    public async Task ShowHelp_FromService_OpensHelp()
    {
        AtajosJs.Configurar(JSInterop);
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<HotkeysHelp>();

        await cut.InvokeAsync(Servicio.ShowHelp);

        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsVisible));
        Assert.NotNull(cut.Find(".modal"));
    }

    [Fact]
    public void Visible_WithoutShortcuts_ShowsEmptyTextAndOwnTexts()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Render<HotkeysHelp>(p => p
            .Add(x => x.Keys, null)
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Keyboard shortcuts")
            .Add(x => x.EmptyText, "No shortcuts.")
            .Add(x => x.CloseLabel, "Close"));

        Assert.Equal("Keyboard shortcuts", cut.Find(".modal-title").TextContent);
        Assert.Equal("No shortcuts.", cut.Find(".modal-body p").TextContent);
        cut.Find(".btn-close").ShouldHaveAria("label", "Close");
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    public async Task HideAsync_Open_ClosesAndNotifies()
    {
        SuperposicionJs.Configurar(JSInterop);
        var visibles = new List<bool>();
        var cut = Render<HotkeysHelp>(p => p
            .Add(x => x.Keys, null)
            .Add(x => x.Visible, true)
            .Add(x => x.VisibleChanged, v => visibles.Add(v)));

        await cut.InvokeAsync(cut.Instance.HideAsync);

        Assert.False(cut.Instance.IsVisible);
        Assert.Equal([false], visibles);
    }

    [Fact]
    public void Render_WithClassAndAttributes_GoToModal()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Render<HotkeysHelp>(p => p
            .Add(x => x.Keys, null)
            .Add(x => x.Visible, true)
            .Add(x => x.Id, "ayuda")
            .Add(x => x.Class, "atajos")
            .AddUnmatched("data-prueba", "ayuda"));

        var modal = cut.Find("[data-prueba=ayuda]");
        Assert.Equal("ayuda", modal.Id);
        modal.ShouldHaveClasses("modal", "atajos");
        modal.ShouldHaveRole("dialog");
    }

    [Fact]
    public void Render_StaticSsr_RendersNothingAndDoesNotCallJs()
    {
        UsarStaticSsr();

        var cut = Render<HotkeysHelp>();

        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(JSInterop.Invocations);
        Assert.Empty(Servicio.Registrations);
    }

    [Fact]
    public void Render_Prerender_WithoutJs()
    {
        UsarPrerender();

        Render<HotkeysHelp>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task Dispose_StopsListeningToService()
    {
        AtajosJs.Configurar(JSInterop);
        var cut = Render<HotkeysHelp>();
        var instancia = cut.Instance;

        await DisposeComponentsAsync();
        Servicio.ShowHelp();

        Assert.False(instancia.IsVisible);
        Assert.Empty(Servicio.Registrations);
    }
}
