using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// DataTable in Static SSR (#31): without <c>UseQueryString</c> the first page is rendered with the controls disabled;
/// with it, the order, the page, the search and the filters arrive in the URL and the response carries links and a
/// GET form. The page's own filter (GET form with <c>pago</c>) is applied on the server.
/// </summary>
public sealed class TablesHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    private async Task<string> Get(string url) =>
        WebUtility.HtmlDecode(await _client.GetStringAsync(url, TestContext.Current.CancellationToken));

    [Fact]
    public async Task Advanced_StateInUrl_SortPageAndFilterFromQuery()
    {
        var html = await Get("/tablas/avanzadas?modo=ssr&t-sort=Nombre&t-page=2&f.Email=");

        // 34 people sorted by name, second page of 5.
        Assert.Contains("6 a 10 de 34 elementos", html, StringComparison.Ordinal);
        Assert.Contains("href=\"tablas/avanzadas?modo=ssr&t-sort=-Nombre", html, StringComparison.Ordinal);
        Assert.Contains("name=\"t-q\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"t-f.Email\"", html, StringComparison.Ordinal);
        Assert.Contains("t-page=3", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Advanced_SearchInUrl_FiltersOnServer()
    {
        var html = await Get("/tablas/avanzadas?modo=ssr&t-q=popa");

        Assert.Contains("1 a 1 de 1 elementos", html, StringComparison.Ordinal);
        Assert.Contains("diana.popa@example.com", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Advanced_PaymentFilter_OnlyPurchasesOfThatStatus()
    {
        var html = await Get("/tablas/avanzadas?modo=ssr&pago=Bloqueado");

        Assert.Contains("<option value=\"Bloqueado\" selected>", html, StringComparison.Ordinal);
        Assert.Contains("Solaris Lab", html, StringComparison.Ordinal);
        Assert.Contains("Vertex Media", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Lumen Studio", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task MultiSelection_StaticSsr_CheckboxesAndButtonsDisabled()
    {
        var html = await Get("/tablas/seleccion-multiple?modo=ssr");

        Assert.Contains("aria-label=\"Seleccionar todas las filas de la página\" disabled", html, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Seleccionar la fila Alba Moreno\" disabled", html, StringComparison.Ordinal);
        Assert.Contains("1 a 5 de 34 elementos", html, StringComparison.Ordinal);
    }
}
