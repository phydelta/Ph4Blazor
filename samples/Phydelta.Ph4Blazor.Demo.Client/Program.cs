using Phydelta.Ph4Blazor.Themes.Bootstrap;
using System.Globalization;
using Phydelta.Ph4Blazor.Demo.Client.Layout;
using Phydelta.Ph4Blazor.Demo.Client.Textos;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Same registration as on the server (Phydelta.Ph4Blazor.Demo/Program.cs).
builder.Services.AddPh4Blazor(o =>
    {
        // Palettes and typographies to choose from in the settings panel and in /tema (ADR-023).
        foreach (var paleta in BootstrapPalettes.All) o.Palettes.Add(paleta);
        foreach (var tipografia in BootstrapTypographies.All) o.Typographies.Add(tipografia);
    })
    .AddBootstrapTheme()
    .UseNavMenu<DemoMenuProvider>()
    .AddDemoEditor()
    .AddDemoDiagrams();
// The demo's own texts: IStringLocalizer<T> over the .resx of each page (ADR-018).
builder.Services.AddLocalization();

var host = builder.Build();

// Language of the demo (#81): the one the server chose for the prerender (<html lang>, which the initializer
// Phydelta.Ph4Blazor.Demo.Client.lib.module.js reads). Without this, WebAssembly would take the browser's language, even if
// another one had been chosen in the selector.
var cultura = CultureInfo.GetCultureInfo(IdiomaDelDocumento(host.Services) ?? IdiomasDeLaDemo.PorDefecto);
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

await host.RunAsync();

// Language of <html lang> (exposed by the JS initializer), or null if it cannot be read.
static string? IdiomaDelDocumento(IServiceProvider servicios)
{
    try
    {
        return IdiomasDeLaDemo.De(((IJSInProcessRuntime)servicios.GetRequiredService<IJSRuntime>()).Invoke<string?>("ph4DemoIdioma"));
    }
    catch (JSException)
    {
        return null;
    }
}
