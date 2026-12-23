using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Select and MultiSelect in Static SSR (#21): they are rendered as native <c>&lt;select&gt;</c> with the field's <c>name</c> and
/// the POST (one value per option chosen in the multiple) reaches the model with <c>[SupplyParameterFromForm]</c>, it is validated
/// on the server and the response carries the chosen values and the theme's messages.
/// </summary>
public sealed partial class AdvancedSelectHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private const string Pagina = "/formularios/select-avanzado?modo=ssr";

    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true,
    });

    [Fact]
    public async Task Get_StaticSsr_NativeSelectsWithNameAndNoCombobox()
    {
        var html = WebUtility.HtmlDecode(await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken));

        Assert.Contains("name=\"Datos.Organizadores\" multiple", html, StringComparison.Ordinal);
        Assert.Contains("name=\"Datos.Organizador\"", html, StringComparison.Ordinal);
        // <option value> is the empty option (value="").
        Assert.Contains("<option value>Elige un organizador…</option>", html, StringComparison.Ordinal);
        Assert.Contains("<optgroup label=\"España\">", html, StringComparison.Ordinal);
        Assert.Contains("<option value=\"blazor\" selected>blazor</option>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("p4b-select-search", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_MultipleValues_ReachModel()
    {
        var html = await Enviar("select-avanzado",
        [
            new("Datos.Organizadores", "University of Chicago"),
            new("Datos.Organizadores", "GSAS Open Labs At Harvard"),
            new("Datos.Organizador", "California Institute of Technology"),
            new("Datos.Ciudad", "5"),
            new("Datos.Etiquetas", "dotnet"),
            new("Datos.Etiquetas", "razor"),
        ]);

        Assert.Contains("Enviado: 2 organizador(es), «California Institute of Technology», ciudad 5", html, StringComparison.Ordinal);
        Assert.Contains("etiquetas [dotnet, razor]", html, StringComparison.Ordinal);
        Assert.Contains("<option value=\"GSAS Open Labs At Harvard\" selected>", html, StringComparison.Ordinal);
        Assert.Contains("<option value=\"5\" selected>Lisboa</option>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ValidationWithoutValues_ThemeErrors()
    {
        var html = await Enviar("select-validacion", []);

        Assert.Contains("Elige uno o varios organizadores.", html, StringComparison.Ordinal);
        Assert.Contains("Elige un organizador.", html, StringComparison.Ordinal);
        Assert.Contains("form-select is-invalid", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Formulario válido.", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ValidationWithValues_Valid()
    {
        var html = await Enviar("select-validacion",
        [
            new("Validacion.Organizadores", "University of Chicago"),
            new("Validacion.Organizador", "University of Chicago"),
        ]);

        Assert.Contains("Formulario válido.", html, StringComparison.Ordinal);
        Assert.DoesNotContain("form-select is-invalid", html, StringComparison.Ordinal);
    }

    private async Task<string> Enviar(string formulario, List<KeyValuePair<string, string>> campos)
    {
        var html = await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken);
        var token = TokenAntiforgery().Match(html);
        Assert.True(token.Success, "Falta el token antiforgery del formulario.");

        campos.Add(new("_handler", formulario));
        campos.Add(new("__RequestVerificationToken", WebUtility.HtmlDecode(token.Groups["valor"].Value)));
        using var contenido = new FormUrlEncodedContent(campos);
        var respuesta = await _client.PostAsync(Pagina, contenido, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        return WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" value=\"(?<valor>[^\"]+)\"")]
    private static partial Regex TokenAntiforgery();
}
