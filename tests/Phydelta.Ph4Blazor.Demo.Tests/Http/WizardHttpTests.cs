using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// Wizard in Static SSR (#24): one POST per step. The current step, the most advanced one, the skipped ones and whether it has finished go in
/// hidden fields; the pressed button sends the action (<c>next</c>, <c>prev</c>, <c>step-N</c>, <c>reset</c>) and the
/// wizard validates on the server only the fields of the step.
/// </summary>
public sealed partial class WizardHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private const string Pagina = "/formularios/asistente?modo=ssr";
    private const string ConValidacion = "asistente-validacion";
    private const string Progreso = "asistente-progreso";

    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true,
    });

    [Fact]
    public async Task Get_StaticSsr_ThreeWizardsOnFirstStepWithTheirState()
    {
        var html = WebUtility.HtmlDecode(await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken));

        foreach (var formulario in new[] { Progreso, ConValidacion, "asistente-vertical" })
        {
            Assert.Equal(0, PasoActual(html, formulario));
        }

        Assert.Contains("class=\"card theme-wizard mb-5\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"p4b-wizard-action\" value=\"next\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("value=\"prev\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("invalid-feedback d-block", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_NextWithoutData_StaysAndShowsOnlyStepErrors()
    {
        var html = await Enviar(ConValidacion, Estado(paso: 0, accion: "next"));

        Assert.Equal(0, PasoActual(html, ConValidacion));
        Assert.Contains("Elige un nombre de usuario.", html, StringComparison.Ordinal);
        Assert.Contains("Escribe tu email.", html, StringComparison.Ordinal);
        Assert.Contains("Tienes que aceptar los términos y la política de privacidad.", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Este campo es obligatorio.", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_NextWithValidStep_MovesToSecondKeepingData()
    {
        var campos = Estado(paso: 0, accion: "next");
        Cuenta(campos);

        var html = await Enviar(ConValidacion, campos);

        Assert.Equal(1, PasoActual(html, ConValidacion));
        Assert.Contains("value=\"ana@example.com\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"p4b-wizard-action\" value=\"prev\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"p4b-wizard-action\" value=\"step-0\"", html, StringComparison.Ordinal);
        Assert.Contains("OnStepChanging: del paso 1 al 2 (Next).", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Este campo es obligatorio.", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_DifferentPasswords_OwnValidatorError()
    {
        var campos = Estado(paso: 0, accion: "next");
        Cuenta(campos);
        campos["Modelo.ConfirmarClave"] = "otra";

        var html = await Enviar(ConValidacion, campos);

        Assert.Equal(0, PasoActual(html, ConValidacion));
        Assert.Contains("Las contraseñas no coinciden.", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_Previous_GoesBackWithoutValidating()
    {
        var html = await Enviar(ConValidacion, Estado(paso: 1, furthest: 1, accion: "prev"));

        Assert.Equal(0, PasoActual(html, ConValidacion));
        Assert.DoesNotContain("invalid-feedback d-block", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_UnvisitedIndicatorStep_DoesNotMove()
    {
        var html = await Enviar(ConValidacion, Estado(paso: 0, accion: "step-2"));

        Assert.Equal(0, PasoActual(html, ConValidacion));
    }

    [Fact]
    public async Task Post_FinishWithoutValidator_FinalStepWithoutFooter()
    {
        var html = await Enviar(Progreso, Estado(paso: 2, furthest: 2, accion: "next"));

        Assert.Equal(3, PasoActual(html, Progreso));
        Assert.Contains("name=\"p4b-wizard-finished\" value=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"p4b-wizard-action\" value=\"reset\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_StartOver_FirstStep()
    {
        var campos = Estado(paso: 3, furthest: 3, accion: "reset");
        campos["p4b-wizard-finished"] = "true";

        var html = await Enviar(Progreso, campos);

        Assert.Equal(0, PasoActual(html, Progreso));
        Assert.Contains("name=\"p4b-wizard-finished\" value=\"false\"", html, StringComparison.Ordinal);
    }

    private static Dictionary<string, string> Estado(int paso, string accion, int? furthest = null) => new()
    {
        ["p4b-wizard-step"] = paso.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["p4b-wizard-furthest"] = (furthest ?? paso).ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["p4b-wizard-skipped"] = "",
        ["p4b-wizard-finished"] = "false",
        ["p4b-wizard-action"] = accion,
    };

    private static void Cuenta(Dictionary<string, string> campos)
    {
        campos["Modelo.Nombre"] = "ana";
        campos["Modelo.Email"] = "ana@example.com";
        campos["Modelo.Clave"] = "secreta";
        campos["Modelo.ConfirmarClave"] = "secreta";
        campos["Modelo.Acepto"] = "True";
    }

    private static int PasoActual(string html, string formulario)
    {
        var paso = new Regex($"name=\"p4b-wizard\" value=\"{formulario}\"[^>]*>\\s*<input[^>]*name=\"p4b-wizard-step\" value=\"(\\d+)\"")
            .Match(html);
        Assert.True(paso.Success, $"No se encuentra el estado del asistente {formulario}.");
        return int.Parse(paso.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    private async Task<string> Enviar(string formulario, Dictionary<string, string> campos)
    {
        var html = await _client.GetStringAsync(Pagina, TestContext.Current.CancellationToken);
        var token = TokenAntiforgery().Match(html);
        Assert.True(token.Success, "Falta el token antiforgery del formulario.");

        campos["_handler"] = formulario;
        campos["p4b-wizard"] = formulario;
        campos["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups["valor"].Value);
        using var contenido = new FormUrlEncodedContent(campos);
        var respuesta = await _client.PostAsync(Pagina, contenido, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        return WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" value=\"(?<valor>[^\"]+)\"")]
    private static partial Regex TokenAntiforgery();
}
