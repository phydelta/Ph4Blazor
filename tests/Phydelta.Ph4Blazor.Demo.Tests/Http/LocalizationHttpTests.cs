using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Localization in the demo: the language of the whole demo (#81) is the browser's or the one chosen in the top bar selector
/// (cookie), and <c>/localizacion</c> also changes the language of its content without reloading (<c>Ph4Culture</c> with
/// <c>?idioma=</c>, #74), also in Static SSR. The clients of <see cref="DemoFactory"/> request Spanish.
/// </summary>
public sealed class LocalizationHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private const string CampanaEnCastellano = "title=\"Notificaciones\"";
    private const string CampanaEnIngles = "title=\"Notifications\"";

    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = false,
    });

    private async Task<(HttpResponseMessage Respuesta, string Html)> PedirAsync(
        string ruta, string? idiomaDelNavegador = null, string? cookie = null)
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Get, ruta);
        if (idiomaDelNavegador is not null)
        {
            peticion.Headers.Add("Accept-Language", idiomaDelNavegador);
        }
        if (cookie is not null)
        {
            peticion.Headers.Add("Cookie", cookie);
        }

        var respuesta = await _client.SendAsync(peticion, TestContext.Current.CancellationToken);
        // Razor encodes non-ASCII characters ("ó" → &#xF3;): the decoded texts are compared.
        return (respuesta, WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)));
    }

    /// <summary>The page split into: what comes before the examples (top bar…), the switch examples and the columns es | en.</summary>
    private static (string Fuera, string Ejemplos, string Columnas) Partes(string html)
    {
        var inicio = html.IndexOf("id=\"ejemplos-localizados\"", StringComparison.Ordinal);
        var columnas = html.IndexOf("id=\"columnas-es-en\"", StringComparison.Ordinal);
        Assert.True(inicio > 0 && columnas > inicio, "No están los ejemplos de /localizacion.");
        return (html[..inicio], html[inicio..columnas], html[columnas..]);
    }

    public static TheoryData<string> Modos => ["modo=ssr", "modo=server", "modo=wasm", "modo=auto", "modo=auto&prerender=false"];

    [Theory]
    [MemberData(nameof(Modos))]
    public async Task Get_WithoutLanguage_ExamplesInSpanish(string query)
    {
        var (respuesta, html) = await PedirAsync($"/localizacion?{query}");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        if (query.Contains("prerender=false", StringComparison.Ordinal))
        {
            return; // Without prerender the page is rendered in the browser (E2E).
        }
        var (fuera, ejemplos, _) = Partes(html);
        Assert.Contains("data-cultura=\"es\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains(">Cargando...</span>", ejemplos, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Paginación\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains(">Iniciar sesión</h1>", ejemplos, StringComparison.Ordinal);
        Assert.DoesNotContain(">Loading...</span>", ejemplos, StringComparison.Ordinal);
        Assert.Contains(CampanaEnCastellano, fuera, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("modo=ssr")]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto")]
    public async Task Get_LanguageEn_OnlyExamplesInEnglish(string query)
    {
        var (_, html) = await PedirAsync($"/localizacion?{query}&idioma=en");

        var (fuera, ejemplos, _) = Partes(html);
        Assert.Contains("data-cultura=\"en\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains(">Loading...</span>", ejemplos, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Pagination\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Breadcrumb\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Previous page\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains(">Sign in</h1>", ejemplos, StringComparison.Ordinal);
        Assert.Contains("\"3 more\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains("August 7, 2021", ejemplos, StringComparison.Ordinal);
        Assert.Contains(CampanaEnIngles, ejemplos, StringComparison.Ordinal);
        Assert.DoesNotContain(">Cargando...</span>", ejemplos, StringComparison.Ordinal);

        // Outside Ph4Culture everything stays in Spanish: the document and the top bar.
        Assert.Contains("<html lang=\"es\">", html, StringComparison.Ordinal);
        Assert.Contains(CampanaEnCastellano, fuera, StringComparison.Ordinal);
        Assert.DoesNotContain(CampanaEnIngles, fuera, StringComparison.Ordinal);
        Assert.Contains("7 de agosto de 2021", fuera, StringComparison.Ordinal);
    }

    /// <summary>The page from its container (without the top bar or the menu) and the top bar.</summary>
    private static (string Pagina, string Barra) PaginaYBarra(string html)
    {
        var inicio = html.IndexOf("id=\"pagina-localizada\"", StringComparison.Ordinal);
        Assert.True(inicio > 0, "No está el contenido de /localizacion.");
        return (html[inicio..], html[..inicio]);
    }

    [Theory]
    [InlineData("modo=ssr")]
    [InlineData("modo=server")]
    [InlineData("modo=wasm")]
    [InlineData("modo=auto")]
    public async Task Get_LanguageEn_PageOwnTextsAlsoInEnglish(string query)
    {
        var (_, html) = await PedirAsync($"/localizacion?{query}&idioma=en");

        // Texts of Localizacion.resx (#82, ADR-018), also those with markup and the plural.
        var (pagina, barra) = PaginaYBarra(html);
        Assert.Contains("Page language:", pagina, StringComparison.Ordinal);
        Assert.Contains(">Side by side</h2>", pagina, StringComparison.Ordinal);
        Assert.Contains("<code>Localizacion.resx</code>", pagina, StringComparison.Ordinal);
        Assert.Contains("Links with <code>?idioma=es</code>", pagina, StringComparison.Ordinal);
        Assert.Contains(">4 unread notifications</span>", pagina, StringComparison.Ordinal);
        Assert.Contains("💬 Mentioned you in a comment.", pagina, StringComparison.Ordinal);
        Assert.DoesNotContain("Idioma de la página", pagina, StringComparison.Ordinal);
        Assert.DoesNotContain("Te ha mencionado", pagina[..pagina.IndexOf("id=\"columnas-es-en\"", StringComparison.Ordinal)], StringComparison.Ordinal);

        // The top bar stays in Spanish, including its sample data (TextosDeLaBarraSuperior.es.resx).
        Assert.Contains("💬 Te ha mencionado en un comentario.", barra, StringComparison.Ordinal);
        Assert.DoesNotContain("Mentioned you", barra, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_WithoutLanguage_OwnTextsInSpanish()
    {
        var (_, html) = await PedirAsync("/localizacion?modo=ssr");

        var (pagina, _) = PaginaYBarra(html);
        Assert.Contains("Idioma de la página:", pagina, StringComparison.Ordinal);
        Assert.Contains(">Lado a lado</h2>", pagina, StringComparison.Ordinal);
        Assert.Contains("Enlaces con <code>?idioma=en</code>", pagina, StringComparison.Ordinal);
        Assert.Contains(">4 notificaciones sin leer</span>", pagina, StringComparison.Ordinal);
        Assert.Contains("💬 Te ha mencionado en un comentario.", pagina, StringComparison.Ordinal);
        Assert.DoesNotContain("Page language", pagina, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("&idioma=en")]
    public async Task Get_SideBySide_OwnNoticeInEachColumnLanguage(string idioma)
    {
        var (_, html) = await PedirAsync($"/localizacion?modo=ssr{idioma}");

        var (_, _, columnas) = Partes(html);
        Assert.Contains("Aviso de la demo.", columnas, StringComparison.Ordinal);
        Assert.Contains("Demo alert.", columnas, StringComparison.Ordinal);
        Assert.True(columnas.IndexOf("Aviso de la demo.", StringComparison.Ordinal) < columnas.IndexOf("Demo alert.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Get_InteractiveEnLanguage_CarouselToo()
    {
        var (_, html) = await PedirAsync("/localizacion?modo=server&idioma=en");

        var (_, ejemplos, _) = Partes(html);
        Assert.Contains("aria-roledescription=\"carousel\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"1 of 3\"", ejemplos, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Resize panels\"", ejemplos, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("&idioma=en")]
    public async Task Get_SideBySide_OneColumnPerLanguageWhateverTheSwitch(string idioma)
    {
        var (_, html) = await PedirAsync($"/localizacion?modo=ssr{idioma}");

        var (_, _, columnas) = Partes(html);
        Assert.Contains(">Cargando...</span>", columnas, StringComparison.Ordinal);
        Assert.Contains(">Loading...</span>", columnas, StringComparison.Ordinal);
        Assert.Contains("placeholder=\"Buscar…\"", columnas, StringComparison.Ordinal);
        Assert.Contains("placeholder=\"Search…\"", columnas, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("idioma=EN", "en")]
    [InlineData("idioma=fr", "es")]
    [InlineData("idioma=", "es")]
    public async Task Get_LanguageFromUrl_OnlySwitchesToEnglish(string idioma, string esperado)
    {
        var (_, html) = await PedirAsync($"/localizacion?modo=ssr&{idioma}");

        Assert.Contains($"data-cultura=\"{esperado}\"", Partes(html).Ejemplos, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", "en")]
    [InlineData("&idioma=es", "es")]
    [InlineData("&idioma=fr", "en")]
    public async Task Get_DemoInEnglish_PageStartsInDemoLanguage(string idioma, string esperado)
    {
        var (_, html) = await PedirAsync($"/localizacion?modo=ssr{idioma}", "en-US");

        Assert.Contains($"data-cultura=\"{esperado}\"", Partes(html).Ejemplos, StringComparison.Ordinal);
        // The link to the demo's language removes the parameter; the other one adds it.
        Assert.Contains("href=\"http://localhost/localizacion?modo=ssr&idioma=es\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"http://localhost/localizacion?modo=ssr\"", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", "es", "en")]
    [InlineData("&idioma=en", "en", "es")]
    public async Task Get_Switch_LinksToSamePageKeepingMode(string idioma, string activo, string otro)
    {
        var (_, html) = await PedirAsync($"/localizacion?modo=ssr{idioma}");

        Assert.Contains("href=\"http://localhost/localizacion?modo=ssr&idioma=en\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"http://localhost/localizacion?modo=ssr\"", html, StringComparison.Ordinal);
        Assert.Contains($"""aria-current="true" data-idioma="{activo}" """, html, StringComparison.Ordinal);
        Assert.DoesNotContain($"""aria-current="true" data-idioma="{otro}" """, html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("en-US,en;q=0.9", null, "en")]
    [InlineData("es-MX,es;q=0.9", null, "es")]
    [InlineData("fr-FR,fr;q=0.9", null, "en")]
    [InlineData("es-ES", ".AspNetCore.Culture=c%3Den%7Cuic%3Den", "en")]
    [InlineData("en-GB", ".AspNetCore.Culture=c%3Des%7Cuic%3Des", "es")]
    public async Task Get_Language_CookieOrBrowserOrEnglishByDefault(string idiomaDelNavegador, string? cookie, string esperado)
    {
        var (_, html) = await PedirAsync("/componentes/botones?modo=ssr", idiomaDelNavegador, cookie);

        Assert.Contains($"<html lang=\"{esperado}\">", html, StringComparison.Ordinal);
        Assert.Contains(esperado == "es" ? CampanaEnCastellano : CampanaEnIngles, html, StringComparison.Ordinal);
        Assert.DoesNotContain(esperado == "es" ? CampanaEnIngles : CampanaEnCastellano, html, StringComparison.Ordinal);
        // The side menu belongs to the demo: it changes too.
        Assert.Contains(esperado == "es" ? ">Botones<" : ">Buttons<", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("en-US", "c%3Den%7Cuic%3Den")]
    [InlineData("es-ES", "c%3Des%7Cuic%3Des")]
    public async Task Get_WithoutCookie_StoresBrowserLanguageInSessionCookie(string idiomaDelNavegador, string valor)
    {
        // The Interactive Server circuit does not always carry Accept-Language: the cookie makes it start in the language
        // of the prerender. Session cookie: the next time the browser sends it again.
        var (respuesta, _) = await PedirAsync("/componentes/botones?modo=server", idiomaDelNavegador);

        var cookie = Assert.Single(respuesta.Headers.GetValues("Set-Cookie"), c => c.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal));
        Assert.StartsWith($".AspNetCore.Culture={valor};", cookie, StringComparison.Ordinal);
        Assert.DoesNotContain("max-age", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("expires", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_WithCookie_DoesNotRewriteIt()
    {
        var (respuesta, _) = await PedirAsync("/componentes/botones?modo=ssr", "en-US", ".AspNetCore.Culture=c%3Des%7Cuic%3Des");

        Assert.False(respuesta.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(c => c.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal)));
    }

    [Theory]
    [InlineData("es-ES", "es", "en")]
    [InlineData("en-US", "en", "es")]
    public async Task Get_Layout_LanguageSelectorWithActiveMarked(string idiomaDelNavegador, string activo, string otro)
    {
        var (_, html) = await PedirAsync("/componentes/botones?modo=ssr", idiomaDelNavegador);

        Assert.Contains("id=\"p4b-demo-idioma\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"demo/idioma/en?volver=%2Fcomponentes%2Fbotones%3Fmodo%3Dssr\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"demo/idioma/es?volver=%2Fcomponentes%2Fbotones%3Fmodo%3Dssr\"", html, StringComparison.Ordinal);
        Assert.Contains($"""aria-current="true" data-idioma-demo="{activo}" """.TrimEnd(), html, StringComparison.Ordinal);
        Assert.DoesNotContain($"""aria-current="true" data-idioma-demo="{otro}" """.TrimEnd(), html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("en", "c%3Den%7Cuic%3Den")]
    [InlineData("ES", "c%3Des%7Cuic%3Des")]
    public async Task GetLanguage_StoresCookieForOneYearAndReturns(string idioma, string valor)
    {
        var respuesta = await _client.GetAsync($"/demo/idioma/{idioma}?volver=%2Fcomponentes%3Fmodo%3Dssr", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal("/componentes?modo=ssr", respuesta.Headers.Location?.OriginalString);
        var cookie = respuesta.Headers.GetValues("Set-Cookie").Last(c => c.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal));
        Assert.StartsWith($".AspNetCore.Culture={valor};", cookie, StringComparison.Ordinal);
        Assert.Contains("max-age=31536000", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("//ejemplo.com")]
    [InlineData("/\\ejemplo.com")]
    [InlineData("https://ejemplo.com")]
    [InlineData("/\t/ejemplo.com")]
    public async Task GetLanguage_BackOutsideDemo_GoesHome(string volver)
    {
        var respuesta = await _client.GetAsync($"/demo/idioma/en?volver={Uri.EscapeDataString(volver)}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal("/", respuesta.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData("/_framework/blazor.web.js")]
    [InlineData("/app.css")]
    public async Task Get_StaticFiles_WithoutLanguageCookie(string ruta)
    {
        var (respuesta, _) = await PedirAsync(ruta, "en-US");

        Assert.False(respuesta.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(c => c.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task GetLanguage_NotAllowed_404()
    {
        var respuesta = await _client.GetAsync("/demo/idioma/fr", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task GetLanguage_Browser_ClearsCookie()
    {
        using var peticion = new HttpRequestMessage(HttpMethod.Get, "/demo/idioma/navegador");
        peticion.Headers.Add("Cookie", ".AspNetCore.Culture=c%3Den%7Cuic%3Den");

        var respuesta = await _client.SendAsync(peticion, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        var cookie = Assert.Single(respuesta.Headers.GetValues("Set-Cookie"), c => c.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal));
        Assert.Contains("expires=Thu, 01 Jan 1970", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_SideMenu_LinksPage()
    {
        var (_, html) = await PedirAsync("/?modo=ssr");

        Assert.Contains("href=\"localizacion\"", html, StringComparison.Ordinal);
    }
}
