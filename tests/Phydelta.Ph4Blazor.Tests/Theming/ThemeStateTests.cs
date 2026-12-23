using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Theming;

public class ThemeStateTests : Ph4BlazorTestContext
{
    private const string Clave = Ph4BlazorOptions.DefaultThemeStorageKey;

    private ThemeState Estado => Services.GetRequiredService<ThemeState>();

    /// <summary>Declares the theme's JS module and its calls (strict mode).</summary>
    private BunitJSModuleInterop ConfigurarModulo(string? guardado = null, bool sistemaOscuro = false)
    {
        var modulo = JSInterop.SetupModule(ThemeState.ModulePath);
        modulo.Setup<string?>(ThemeState.ReadFunction, Clave).SetResult(guardado);
        modulo.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(sistemaOscuro);
        modulo.SetupVoid(ThemeState.WriteFunction, _ => true).SetVoidResult();
        var observador = modulo.SetupModule(ThemeState.WatchFunction, _ => true);
        observador.SetupVoid(ThemeState.DisposeFunction).SetVoidResult();
        return modulo;
    }

    [Fact]
    public void Settings_NothingSaved_ReturnsOptionDefaults()
    {
        var defaults = ThemeSettings.Default with { ColorScheme = ColorScheme.Auto, IsRtl = true };
        Services.Configure<Ph4BlazorOptions>(o => o.DefaultTheme = defaults);

        Assert.Equal(defaults, Estado.Settings);
        Assert.Equal(defaults, Estado.DefaultSettings);
    }

    [Fact]
    public void Settings_CookieReadOnServer_UsesCookieConfiguration()
    {
        string? nombreRecibido = null;
        Services.AddPh4Blazor().UseThemeCookie((_, nombre) =>
        {
            nombreRecibido = nombre;
            return "color-scheme%3Ddark%26rtl%3Dtrue";
        });

        Assert.Equal(ColorScheme.Dark, Estado.Settings.ColorScheme);
        Assert.True(Estado.Settings.IsRtl);
        Assert.Equal(Clave, nombreRecibido);
    }

    [Fact]
    public void Settings_ThemeControlInUrl_OverridesCookie()
    {
        Services.AddPh4Blazor().UseThemeCookie((_, _) => "color-scheme=dark&rtl=true");
        Services.GetRequiredService<NavigationManager>()
            .NavigateTo("/?theme-control=true&navbar-vertical-collapsed=true");

        // As in config.js: theme-control resets the default values and applies the parameters.
        Assert.Equal(ThemeSettings.Default with { IsNavbarVerticalCollapsed = true }, Estado.Settings);
    }

    [Fact]
    public void Settings_PersistedPrerenderState_OverridesCookie()
    {
        Services.AddPh4Blazor().UseThemeCookie((_, _) => "color-scheme=dark");
        var persistido = AddBunitPersistentComponentState();
        persistido.Persist(ThemeState.PersistenceKey, "color-scheme=auto&navigation-type=combo");

        Assert.Equal(ColorScheme.Auto, Estado.Settings.ColorScheme);
        Assert.Equal(NavbarPosition.Combo, Estado.Settings.NavbarPosition);
    }

    [Fact]
    public async Task SetAsync_NewConfiguration_NotifiesAndSavesInBrowser()
    {
        var modulo = ConfigurarModulo();
        var notificaciones = 0;
        Estado.Changed += () => notificaciones++;
        var nueva = ThemeSettings.Default with { ColorScheme = ColorScheme.Dark, IsRtl = true };

        await Estado.SetAsync(nueva);

        Assert.Equal(nueva, Estado.Settings);
        Assert.Equal(1, notificaciones);
        var escritura = Assert.Single(modulo.Invocations[ThemeState.WriteFunction]);
        Assert.Equal(Clave, escritura.Arguments[0]);
        Assert.Equal(ThemeSettingsSerializer.Serialize(nueva), escritura.Arguments[1]);
    }

    [Fact]
    public async Task SetAsync_SameConfiguration_DoesNotNotifyOrCallJavaScript()
    {
        var notificaciones = 0;
        Estado.Changed += () => notificaciones++;

        await Estado.SetAsync(ThemeSettings.Default);

        Assert.Equal(0, notificaciones);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task InitializeAsync_WithLocalStorageValue_AdoptsAndNotifies()
    {
        ConfigurarModulo(guardado: "color-scheme=auto", sistemaOscuro: true);
        var notificaciones = 0;
        Estado.Changed += () => notificaciones++;

        await Estado.InitializeAsync();

        Assert.Equal(ColorScheme.Auto, Estado.Settings.ColorScheme);
        Assert.True(Estado.SystemPrefersDark);
        Assert.Equal(ColorScheme.Dark, Estado.EffectiveColorScheme);
        Assert.True(Estado.IsDark);
        Assert.Equal(1, notificaciones);
    }

    [Fact]
    public async Task InitializeAsync_CalledSeveralTimes_ImportsModuleOnce()
    {
        var modulo = ConfigurarModulo();

        await Estado.InitializeAsync();
        await Estado.InitializeAsync();

        Assert.Single(modulo.Invocations[ThemeState.ReadFunction]);
        Assert.Single(modulo.Invocations[ThemeState.WatchFunction]);
    }

    [Fact]
    public async Task ToggleColorSchemeAsync_AutoWithDarkSystem_GoesToLight()
    {
        ConfigurarModulo(guardado: "color-scheme=auto", sistemaOscuro: true);
        await Estado.InitializeAsync();

        await Estado.ToggleColorSchemeAsync();

        Assert.Equal(ColorScheme.Light, Estado.Settings.ColorScheme);
        Assert.False(Estado.IsDark);
    }

    [Fact]
    public void ApplyClientState_SystemChangeInAuto_Notifies()
    {
        Services.Configure<Ph4BlazorOptions>(o => o.DefaultTheme = ThemeSettings.Default with { ColorScheme = ColorScheme.Auto });
        var notificaciones = 0;
        Estado.Changed += () => notificaciones++;

        Estado.ApplyClientState(stored: null, prefersDark: true);

        Assert.Equal(1, notificaciones);
        Assert.True(Estado.IsDark);
    }

    [Fact]
    public void ApplyClientState_SystemChangeWithFixedScheme_DoesNotNotify()
    {
        var notificaciones = 0;
        Estado.Changed += () => notificaciones++;

        Estado.ApplyClientState(stored: null, prefersDark: true);

        Assert.Equal(0, notificaciones);
        Assert.False(Estado.IsDark);
    }

    [Fact]
    public async Task ResetAsync_ChangedConfiguration_ReturnsToDefaults()
    {
        ConfigurarModulo();
        await Estado.UpdateAsync(s => s with { IsRtl = true, NavbarTopShape = NavbarTopShape.Slim });

        await Estado.ResetAsync();

        Assert.Equal(ThemeSettings.Default, Estado.Settings);
    }

    [Fact]
    public async Task CascadingValue_ThemeChange_UpdatesConsumers()
    {
        ConfigurarModulo();
        var consumidor = Render<ConsumidorDeTema>();
        Assert.Equal("Light", consumidor.Find(".esquema").TextContent);

        await consumidor.InvokeAsync(() => Estado.SetColorSchemeAsync(ColorScheme.Dark));

        consumidor.WaitForAssertion(() => Assert.Equal("Dark", consumidor.Find(".esquema").TextContent));
    }

    [Fact]
    public async Task DisposeAsync_AfterInitialize_ReleasesBrowserObserver()
    {
        var modulo = JSInterop.SetupModule(ThemeState.ModulePath);
        modulo.Setup<string?>(ThemeState.ReadFunction, Clave).SetResult(null);
        modulo.Setup<bool>(ThemeState.PrefersDarkFunction).SetResult(false);
        var observador = modulo.SetupModule(ThemeState.WatchFunction, _ => true);
        observador.SetupVoid(ThemeState.DisposeFunction).SetVoidResult();
        var estado = Estado;
        await estado.InitializeAsync();

        await estado.DisposeAsync();

        Assert.Single(observador.Invocations[ThemeState.DisposeFunction]);
    }
}
