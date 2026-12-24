using System.Net;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Phydelta.Ph4Blazor.Tests.StaticSsr;

/// <summary>
/// The authentication forms in a real Static SSR POST, on each target framework (#12): .NET 10 validates inside the
/// notification of the <c>EditContext</c> and .NET 11 with <c>ValidateAsync</c>. The demo, which only runs on .NET 11, does
/// not cover the first one.
/// </summary>
public sealed class StaticSsrFormTests : IAsyncLifetime
{
    private const string Ruta = "/static-ssr/signin";

    private WebApplication _app = default!;
    private HttpClient _http = default!;

    public async ValueTask InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        builder.Services.AddRazorComponents();
        builder.Services.AddPh4Blazor().AddBootstrapTheme();
        _app = builder.Build();
        _app.UseAntiforgery();
        _app.MapRazorComponents<AppDePrueba>();
        await _app.StartAsync(Xunit.TestContext.Current.CancellationToken);
        _http = new HttpClient { BaseAddress = new Uri(_app.Urls.Single()) };
    }

    public async ValueTask DisposeAsync()
    {
        _http.Dispose();
        await _app.DisposeAsync();
    }

    [Fact]
    public async Task Post_InvalidData_MessagesInLocalCulture()
    {
        var pagina = await EnviarAsync(email: "", password: "");

        Assert.Equal("Enter your email.", pagina.GetElementById("signin-email-error")?.TextContent);
        Assert.Equal("true", pagina.GetElementById("signin-email")?.GetAttribute("aria-invalid"));
        Assert.Null(pagina.GetElementById("resultado"));
    }

    [Fact]
    public async Task Post_ValidData_CallsOnValidSubmitWithModel()
    {
        var pagina = await EnviarAsync(email: "anna@example.com", password: "secret");

        Assert.Equal("anna@example.com", pagina.GetElementById("resultado")?.TextContent);
        Assert.Null(pagina.GetElementById("signin-email-error"));
    }

    [Fact]
    public async Task Get_Form_WithoutClientValidationAttributes()
    {
        var pagina = await LeerAsync(await _http.GetAsync(Ruta, Xunit.TestContext.Current.CancellationToken));

        Assert.NotNull(pagina.GetElementById("signin-email"));
        Assert.Null(pagina.QuerySelector("[data-val]"));
    }

    // Submits the form as the browser would: the fields of the page (antiforgery token and form name included).
    private async Task<IDocument> EnviarAsync(string email, string password)
    {
        var pagina = await LeerAsync(await _http.GetAsync(Ruta, Xunit.TestContext.Current.CancellationToken));
        var campos = pagina.QuerySelectorAll("form input[type=hidden]")
            .ToDictionary(c => c.GetAttribute("name")!, c => c.GetAttribute("value") ?? "", StringComparer.Ordinal);
        campos["Input.Email"] = email;
        campos["Input.Password"] = password;

        using var contenido = new FormUrlEncodedContent(campos);
        return await LeerAsync(await _http.PostAsync(Ruta, contenido, Xunit.TestContext.Current.CancellationToken));
    }

    private static async Task<IDocument> LeerAsync(HttpResponseMessage respuesta)
    {
        using (respuesta)
        {
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            return new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync(Xunit.TestContext.Current.CancellationToken));
        }
    }
}
