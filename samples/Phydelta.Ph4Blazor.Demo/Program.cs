using Phydelta.Ph4Blazor.Demo.Autenticacion;
using Phydelta.Ph4Blazor.Demo.Client.Layout;
using Phydelta.Ph4Blazor.Demo.Client.Temas;
using Phydelta.Ph4Blazor.Demo.Components;
using Phydelta.Ph4Blazor.Demo.Idiomas;
using Phydelta.Ph4Blazor.Demo.ModosDeRender;
using Phydelta.Ph4Blazor.Demo.Seguridad;
using Phydelta.Ph4Blazor.Demo.Temas;

var builder = WebApplication.CreateBuilder(args);

// The three interactive modes: App.razor applies the chosen one to <Routes> (?modo= or the header selector).
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Same registration as in Phydelta.Ph4Blazor.Demo.Client/Program.cs: the prerender and the Server mode need it.
// Server only: UseThemeCookie reads the theme cookie so that the prerender already comes out with the
// user's theme (the core does not depend on ASP.NET Core; the application provides access to the request).
// AddDemoThemes registers the two themes (the Phoenix theme and Bootstrap) and a class provider that picks according to
// DemoThemeSelection: the p4b-demo-theme cookie or, if there is none, "Demo:Theme" from appsettings.json (Demo__Theme).
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IDemoThemeSource, CookieDemoThemeSource>();
builder.Services.AddPh4Blazor()
    .AddDemoThemes()
    .UseNavMenu<DemoMenuProvider>()
    .AddDemoEditor()
    .AddDemoDiagrams()
    .UseThemeCookie((sp, nombre) => sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.Request.Cookies[nombre]);
// The demo's own texts (ADR-018), as in the client: the prerender and the Server mode need them.
builder.Services.AddLocalization();

var app = builder.Build();

// .NET 11: WebAssembly debugging is launched by Visual Studio and VS Code (UseWebAssemblyDebugging is obsolete).
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
// Strict CSP mode (Demo__StrictCsp=true, docs/csp.md): Content-Security-Policy header with a nonce per request.
app.UseDemoCsp();

// Language of the demo (#81): the browser's or the one chosen in the top bar (cookie), in English or Spanish. It sets the
// culture of Static SSR, of the prerender and of the Interactive Server circuits. How to do it in an application:
// docs/localization.md.
app.UseIdiomaDeLaDemo();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapDemoThemeEndpoints();
app.MapIdiomaEndpoints();
app.MapModoDeRenderEndpoints();
app.MapDemoAuthEndpoints();
// The Server, WebAssembly and Auto modes (Auto uses both) need their two AddInteractive*RenderMode calls.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Phydelta.Ph4Blazor.Demo.Client._Imports).Assembly);

app.Run();

/// <summary>Entry point of the demo; public for the integration tests (WebApplicationFactory).</summary>
public partial class Program;
