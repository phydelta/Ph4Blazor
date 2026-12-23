using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Forms in Static SSR (#20): the POST of the validation page reaches the form by its <c>FormName</c>, it is
/// validated on the server and the response carries the classes and the theme's messages; with valid data, the submission notice.
/// </summary>
public sealed partial class FormsHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private const string Pagina = "/formularios/validacion?modo=ssr";

    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true,
    });

    [Fact]
    public async Task Get_StaticSsr_FormsWithNameAndNoErrors()
    {
        var html = await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken);

        Assert.Contains("value=\"registro\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"registro-tooltips\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"registro-resumen\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("form-control is-invalid", html, StringComparison.Ordinal);
        Assert.DoesNotContain("invalid-feedback d-block", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_InvalidData_ResponseWithThemeErrors()
    {
        var html = await Enviar("registro", new()
        {
            ["Registro.Nombre"] = "Mark",
            ["Registro.Apellidos"] = "",
            ["Registro.Usuario"] = "admin",
            ["Registro.CodigoPostal"] = "123",
        });

        Assert.Contains("form-control is-invalid", html, StringComparison.Ordinal);
        Assert.Contains("class=\"form-control is-valid\" value=\"Mark\"", html, StringComparison.Ordinal);
        Assert.Contains("invalid-feedback d-block", html, StringComparison.Ordinal);
        Assert.Contains("Escribe los apellidos.", html, StringComparison.Ordinal);
        Assert.Contains("El código postal tiene cinco cifras.", html, StringComparison.Ordinal);
        // Own validator (ValidationMessageStore).
        Assert.Contains("El usuario «admin» ya existe.", html, StringComparison.Ordinal);
        Assert.Contains("Tienes que aceptar las condiciones antes de enviar.", html, StringComparison.Ordinal);
        Assert.Contains("<div class=\"valid-feedback d-block\">¡Bien!</div>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("válido (la demo no guarda nada)", html, StringComparison.Ordinal);
        // The other forms on the page still do not validate.
        Assert.DoesNotContain("<h4 class=\"alert-heading\">Revisa el formulario</h4>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ValidData_SubmissionNotice()
    {
        var html = await Enviar("registro", new()
        {
            ["Registro.Nombre"] = "Ana",
            ["Registro.Apellidos"] = "Pérez",
            ["Registro.Usuario"] = "ana",
            ["Registro.Ciudad"] = "Madrid",
            ["Registro.Provincia"] = "madrid",
            ["Registro.CodigoPostal"] = "28001",
            ["Registro.Acepto"] = "True",
        });

        Assert.DoesNotContain("form-control is-invalid", html, StringComparison.Ordinal);
        Assert.Contains("Registro de «ana» válido", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_Summary_AlertWithErrorList()
    {
        var html = await Enviar("registro-resumen", new()
        {
            ["RegistroConResumen.Usuario"] = "",
            ["RegistroConResumen.Email"] = "no-es-un-email",
        });

        Assert.Contains("<h4 class=\"alert-heading\">Revisa el formulario</h4>", html, StringComparison.Ordinal);
        Assert.Contains("<li>Elige un nombre de usuario.</li>", html, StringComparison.Ordinal);
        Assert.Contains("<li>El email no es válido.</li>", html, StringComparison.Ordinal);
        Assert.Contains("form-control is-invalid", html, StringComparison.Ordinal);
    }

    private async Task<string> Enviar(string formulario, Dictionary<string, string> campos)
    {
        var html = await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken);
        var token = TokenAntiforgery().Match(html);
        Assert.True(token.Success, "Falta el token antiforgery del formulario.");

        campos["_handler"] = formulario;
        campos["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups["valor"].Value);
        using var contenido = new FormUrlEncodedContent(campos);
        var respuesta = await _client.PostAsync(Pagina, contenido, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        return WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" value=\"(?<valor>[^\"]+)\"")]
    private static partial Regex TokenAntiforgery();
}
