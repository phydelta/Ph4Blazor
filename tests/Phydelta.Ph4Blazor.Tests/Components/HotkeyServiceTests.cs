using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class HotkeyServiceTests : Ph4BlazorTestContext
{
    private HotkeyService Servicio => Services.GetRequiredService<HotkeyService>();

    [Fact]
    public void AddPh4Blazor_Registration_HotkeyServiceScoped()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor();
        services.AddPh4Blazor();

        var d = Assert.Single(services, s => s.ServiceType == typeof(HotkeyService));
        Assert.Equal(ServiceLifetime.Scoped, d.Lifetime);
    }

    [Fact]
    public async Task RegisterAsync_FirstShortcut_ImportsModuleListensAndSendsList()
    {
        var js = AtajosJs.Configurar(JSInterop);

        var registro = await Servicio.RegisterAsync("Mod+S", () => Task.CompletedTask,
            new HotkeyOptions { Description = "Guardar", Group = "Edición", AllowInInputs = true, PreventDefault = false });

        Assert.True(registro.IsActive);
        Assert.Equal("Guardar", registro.Description);
        Assert.Equal("Edición", registro.Group);
        Assert.False(registro.IsScoped);
        Assert.Single(js.Modulo.Invocations[HotkeyService.ListenFunction]);
        var entrada = Assert.Single(js.Entradas());
        Assert.Equal(registro.Id, entrada["id"]);
        Assert.Equal("s", entrada["key"]);
        Assert.Equal(true, entrada["mod"]);
        Assert.Equal(false, entrada["ctrl"]);
        Assert.Equal(false, entrada["preventDefault"]);
        Assert.Equal(true, entrada["allowInInputs"]);
        Assert.Null(entrada["scope"]);
        Assert.Same(registro, Assert.Single(Servicio.Registrations));
    }

    [Fact]
    public async Task RegisterAsync_SeveralShortcuts_SingleListenerWithWholeList()
    {
        var js = AtajosJs.Configurar(JSInterop);

        await Servicio.RegisterAsync("Mod+K", () => { });
        await Servicio.RegisterAsync("?", () => { });

        Assert.Single(js.Modulo.Invocations[HotkeyService.ListenFunction]);
        Assert.Single(js.Modulo.Invocations[HotkeyService.IsMacFunction]);
        Assert.Equal(["k", "?"], js.Entradas().Select(e => (string?)e["key"]));
        Assert.Equal(true, js.Entradas()[0]["preventDefault"]);
        Assert.Equal(false, js.Entradas()[0]["allowInInputs"]);
    }

    [Fact]
    public async Task RegisterAsync_InvalidCombination_ThrowsFormatException()
    {
        await Assert.ThrowsAsync<FormatException>(async () => await Servicio.RegisterAsync("Hyper+K", () => { }));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task OnHotkey_RegisteredId_RunsHandler()
    {
        AtajosJs.Configurar(JSInterop);
        var pulsado = 0;
        var registro = await Servicio.RegisterAsync("Mod+K", () => pulsado++);

        await Servicio.OnHotkey(registro.Id);
        await Servicio.OnHotkey(9999);

        Assert.Equal(1, pulsado);
    }

    [Fact]
    public async Task DisposeAsync_OfRegistration_RemovesItAndUpdatesBrowser()
    {
        var js = AtajosJs.Configurar(JSInterop);
        var pulsado = 0;
        var registro = await Servicio.RegisterAsync("Mod+K", () => pulsado++);

        await registro.DisposeAsync();
        await registro.DisposeAsync();
        await Servicio.OnHotkey(registro.Id);

        Assert.False(registro.IsActive);
        Assert.Empty(Servicio.Registrations);
        Assert.Empty(js.Entradas());
        Assert.Equal(2, js.Llamadas(HotkeyService.UpdateFunction));
        Assert.Equal(0, pulsado);
    }

    [Fact]
    public async Task Changed_OnRegisterAndRemove_IsNotified()
    {
        AtajosJs.Configurar(JSInterop);
        var avisos = 0;
        Servicio.Changed += () => avisos++;

        var registro = await Servicio.RegisterAsync("a", () => { });
        await registro.DisposeAsync();

        Assert.Equal(2, avisos);
    }

    [Fact]
    public async Task IsMac_AppleBrowser_KnownOnRegisterAndNotified()
    {
        AtajosJs.Configurar(JSInterop, mac: true);
        var avisos = 0;
        Servicio.Changed += () => avisos++;

        Assert.False(Servicio.IsMac);
        await Servicio.RegisterAsync("Mod+K", () => { });

        Assert.True(Servicio.IsMac);
        Assert.Equal(2, avisos);
    }

    [Fact]
    public async Task DetectPlatformAsync_AsksOnlyOnce()
    {
        var js = AtajosJs.Configurar(JSInterop, mac: true);

        await Servicio.DetectPlatformAsync();
        await Servicio.DetectPlatformAsync();

        Assert.True(Servicio.IsMac);
        Assert.Single(js.Modulo.Invocations[HotkeyService.IsMacFunction]);
        Assert.Empty(js.Modulo.Invocations[HotkeyService.ListenFunction]);
    }

    [Fact]
    public void ShowHelp_WithSubscriber_RaisesHelpRequested()
    {
        var pedida = false;
        Servicio.HelpRequested += () => pedida = true;

        Servicio.ShowHelp();

        Assert.True(pedida);
    }

    [Fact]
    public async Task DisposeAsync_OfService_ReleasesListenerAndRegistrations()
    {
        var js = AtajosJs.Configurar(JSInterop);
        var registro = await Servicio.RegisterAsync("a", () => { });

        await Servicio.DisposeAsync();
        await Servicio.DisposeAsync();

        Assert.Equal(1, js.Llamadas(HotkeyService.DisposeFunction));
        Assert.False(registro.IsActive);
        Assert.Empty(Servicio.Registrations);
        await registro.DisposeAsync();
        await Assert.ThrowsAsync<ObjectDisposedException>(async () => await Servicio.RegisterAsync("b", () => { }));
    }
}
