using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Date picker in Static SSR (#22): the pickers degrade to native controls with <c>name</c>, the POST reaches
/// the form by its <c>FormName</c> (also the <c>DateRange</c> of <c>{nombre}.Start</c> and <c>{nombre}.End</c>) and the
/// response carries the theme's messages.
/// </summary>
public sealed partial class DatePickerHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private const string Pagina = "/formularios/selector-de-fechas?modo=ssr";

    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true,
    });

    [Fact]
    public async Task Get_StaticSsr_NativeControlsWithName()
    {
        var html = await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken);

        Assert.Contains("type=\"date\"", html, StringComparison.Ordinal);
        Assert.Contains("type=\"time\"", html, StringComparison.Ordinal);
        Assert.Contains("type=\"datetime-local\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"Input.Inicio\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"Input.Intervalo.Start\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"Input.Intervalo.End\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("p4b-datepicker-toggle", html, StringComparison.Ordinal);
        Assert.DoesNotContain("p4b-datepicker-popup", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_WithoutData_ValidationMessages()
    {
        var html = await Enviar("fechas-validacion", new()
        {
            ["Obligatorias.Fecha"] = "",
            ["Obligatorias.FechaYHora"] = "",
            ["Obligatorias.Estancia.Start"] = "2026-12-01",
            ["Obligatorias.Estancia.End"] = "",
        });

        Assert.Contains("Este campo es obligatorio.", html, StringComparison.Ordinal);
        Assert.Contains("Elige las dos fechas.", html, StringComparison.Ordinal);
        Assert.Contains("form-control is-invalid", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Formulario válido", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_ValidData_BindsDatesAndInterval()
    {
        var html = await Enviar("fechas-validacion", new()
        {
            ["Obligatorias.Fecha"] = "2026-12-01",
            ["Obligatorias.FechaYHora"] = "2026-12-01T09:30",
            ["Obligatorias.Estancia.Start"] = "2026-12-01",
            ["Obligatorias.Estancia.End"] = "2026-12-05",
        });

        Assert.Contains("Formulario válido", html, StringComparison.Ordinal);
        Assert.Contains("value=\"2026-12-01T09:30\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"2026-12-05\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("form-control is-invalid", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_Examples_ReturnsSubmittedValues()
    {
        var html = await Enviar("fechas", new()
        {
            ["Input.Inicio"] = "2026-11-20",
            ["Input.Hora"] = "08:15",
            ["Input.Intervalo.Start"] = "2026-11-02",
            ["Input.Intervalo.End"] = "2026-11-06",
        });

        // The demo renders in "es" (Accept-Language es-ES, #81); the short date pattern depends on the CLDR version (dd/MM/yyyy or d/M/yyyy).
        var es = new CultureInfo("es"); // like UseRequestLocalization (the accepted culture is the neutral "es")
        string Fecha(int mes, int dia) => new DateOnly(2026, mes, dia).ToString("d", es);
        Assert.Contains($"Enviado: inicio {Fecha(11, 20)}, hora {new TimeOnly(8, 15).ToString("t", es)}, intervalo {Fecha(11, 2)} – {Fecha(11, 6)}.",
            Espacios().Replace(html, " "), StringComparison.Ordinal);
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

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacios();
}
