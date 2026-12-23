using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.Testing;
using Phydelta.Ph4Blazor.Demo.Client.ModosDeRender;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Each page of the demo in each render mode (issue #60): responds 200 without errors, the root carries the marker of the
/// requested mode and the prerender contains the page with the expected render state. Without a browser: it runs in the CI.
/// </summary>
public sealed partial class RenderModesHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = false,
    });

    [Fact]
    public void Pages_DemoPagesAreDiscovered()
    {
        Assert.Contains("componentes", PaginasDeLaDemo.Rutas);
        Assert.Contains("componentes/botones", PaginasDeLaDemo.Rutas);
        Assert.Contains("iconos", PaginasDeLaDemo.Rutas);
        Assert.Contains("tema", PaginasDeLaDemo.Rutas);
    }

    [Fact]
    public void Pages_NoneFixesRenderMode()
    {
        // @rendermode on a page cannot be changed at run time and breaks the selector's modes (an interactive mode cannot be nested
        // a different interactive mode inside the root). The mode is decided by App.razor.
        var conModo = PaginasDeLaDemo.Tipos
            .Where(t => t.GetCustomAttributes(typeof(RenderModeAttribute), inherit: true).Length > 0)
            .Select(t => t.FullName)
            .ToList();

        Assert.Empty(conModo);
    }

    [Theory]
    [MemberData(nameof(PaginasDeLaDemo.RutasPorModo), MemberType = typeof(PaginasDeLaDemo))]
    public async Task Get_PageInEachMode_RespondsWithModeMarkup(string ruta, string query)
    {
        var modo = ModoDeLaQuery(query);

        var respuesta = await _client.GetAsync($"/{ruta}?{query}", TestContext.Current.CancellationToken);
        var html = await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.DoesNotContain("blazor-error-boundary", html, StringComparison.Ordinal);
        Assert.DoesNotContain("An unhandled exception", html, StringComparison.Ordinal);

        var marcadores = MarcadorDeComponente().Matches(html).Select(m => m.Groups["tipo"].Value).Distinct().ToList();
        if (!modo.EsInteractivo)
        {
            Assert.Empty(marcadores);
        }
        else
        {
            Assert.Equal([TipoDeMarcador(modo.Modo)], marcadores);
            Assert.Equal(modo.Prerender, html.Contains("\"prerenderId\"", StringComparison.Ordinal));
        }

        var estado = EstadoDeRender().Match(html);
        if (modo.EsInteractivo && !modo.Prerender)
        {
            // Without prerender the server only emits the marker: the page is rendered in the browser.
            Assert.False(estado.Success, "Sin prerender no debería haber contenido de la página.");
            Assert.DoesNotContain("<main", html, StringComparison.Ordinal);
            return;
        }

        Assert.True(estado.Success, "Falta el estado de render del layout (#p4b-demo-render).");
        Assert.Contains("<main", html, StringComparison.Ordinal);
        Assert.Equal(modo.Token, Atributo(estado.Value, "data-modo"));
        // Static SSR and prerender: the server renderer is not interactive.
        Assert.Equal("Static", Atributo(estado.Value, "data-renderer"));
        Assert.Equal("false", Atributo(estado.Value, "data-interactivo"));
        Assert.Equal(modo.EsInteractivo ? NombreDelModoAsignado(modo.Modo) : "ninguno", Atributo(estado.Value, "data-asignado"));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("guia/instalacion", false)]
    [InlineData("guia/modos-de-render", false)]
    [InlineData("guia/terceros", false)]
    [InlineData("localizacion", false)]
    [InlineData("componentes", true)]
    [InlineData("componentes/botones", true)]
    [InlineData("dashboards/comercio", true)]
    public async Task Get_Page_ShowsModeSelectorExceptInHomeAndGuide(string ruta, bool visible)
    {
        var html = await _client.GetStringAsync($"/{ruta}?modo=ssr", TestContext.Current.CancellationToken);

        Assert.Equal(visible, html.Contains("data-p4b-demo-modo=", StringComparison.Ordinal));
        Assert.Equal(!visible, EstadoDeRender().Match(html).Value.Contains(" hidden", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Get_WithoutMode_UsesDefaultAutoWithPrerender()
    {
        var html = await _client.GetStringAsync("/componentes", TestContext.Current.CancellationToken);

        Assert.Contains("\"type\":\"auto\"", html, StringComparison.Ordinal);
        Assert.Contains("\"prerenderId\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_WithSelectorCookie_UsesSavedMode()
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Get, "/componentes");
        peticion.Headers.Add("Cookie", $"{ModoDeRenderDemo.CookieName}=wasm:false");

        var html = await (await _client.SendAsync(peticion, TestContext.Current.CancellationToken))
            .Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Contains("\"type\":\"webassembly\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("\"prerenderId\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_QueryAndCookie_QueryWins()
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Get, "/componentes?modo=ssr");
        peticion.Headers.Add("Cookie", $"{ModoDeRenderDemo.CookieName}=server");

        var html = await (await _client.SendAsync(peticion, TestContext.Current.CancellationToken))
            .Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Empty(MarcadorDeComponente().Matches(html));
    }

    [Fact]
    public async Task Get_Error_AlwaysStaticSsr()
    {
        var html = await _client.GetStringAsync("/Error?modo=server", TestContext.Current.CancellationToken);

        Assert.Empty(MarcadorDeComponente().Matches(html));
        Assert.Contains("data-modo=\"ssr\"", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("server", null, "server")]
    [InlineData("wasm", "false", "wasm:false")]
    [InlineData("ssr", "false", "ssr")]
    public async Task GetMode_Valid_StoresCookieAndReturns(string modo, string? prerender, string cookie)
    {
        var url = $"/demo/modo/{modo}?volver=%2Fcomponentes%2Fbotones" + (prerender is null ? "" : $"&prerender={prerender}");

        var respuesta = await _client.GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal("/componentes/botones", respuesta.Headers.Location?.OriginalString);
        Assert.Contains(respuesta.Headers.GetValues("Set-Cookie"),
            c => c.StartsWith($"{ModoDeRenderDemo.CookieName}={Uri.EscapeDataString(cookie)};", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("//evil.example")]
    [InlineData("/\\evil.example")]
    [InlineData("https://evil.example")]
    public async Task GetMode_ExternalReturn_RedirectsToRoot(string volver)
    {
        var respuesta = await _client.GetAsync($"/demo/modo/server?volver={Uri.EscapeDataString(volver)}",
            TestContext.Current.CancellationToken);

        Assert.Equal("/", respuesta.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task GetMode_Unknown_Returns404()
    {
        var respuesta = await _client.GetAsync("/demo/modo/turbo", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    private static ModoDeRenderDemo ModoDeLaQuery(string query)
    {
        var pares = query.Split('&').Select(p => p.Split('=', 2)).ToDictionary(p => p[0], p => p.Length > 1 ? p[1] : "");
        return ModoDeRenderDemo.Leer(pares[ModoDeRenderDemo.ModoParameter], pares.GetValueOrDefault(ModoDeRenderDemo.PrerenderParameter))
            ?? throw new InvalidOperationException(query);
    }

    private static string TipoDeMarcador(ModoDemo modo) => modo switch
    {
        ModoDemo.Server => "server",
        ModoDemo.WebAssembly => "webassembly",
        _ => "auto",
    };

    private static string NombreDelModoAsignado(ModoDemo modo) => modo switch
    {
        ModoDemo.Server => "InteractiveServer",
        ModoDemo.WebAssembly => "InteractiveWebAssembly",
        _ => "InteractiveAuto",
    };

    private static string? Atributo(string etiqueta, string nombre)
    {
        var m = Regex.Match(etiqueta, $"{Regex.Escape(nombre)}=\"(?<v>[^\"]*)\"");
        return m.Success ? m.Groups["v"].Value : null;
    }

    // Blazor comment that an interactive component starts with: <!--Blazor:{"type":"server",...
    [GeneratedRegex("<!--Blazor:\\{\"type\":\"(?<tipo>[a-z]+)\"")]
    private static partial Regex MarcadorDeComponente();

    [GeneratedRegex("<p id=\"p4b-demo-render\"[^>]*>")]
    private static partial Regex EstadoDeRender();
}
