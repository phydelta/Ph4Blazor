using System.Globalization;
using System.Resources;

namespace Phydelta.Ph4Blazor.Demo.Client.Textos;

/// <summary>
/// Validation messages of the demo's sample models (#81, ADR-018), in <c>MensajesDeValidacion.resx</c> and
/// <c>.es.resx</c>. DataAnnotations attributes do not accept an <c>IStringLocalizer</c>: they read a static property
/// with <c>ErrorMessageResourceType</c>/<c>ErrorMessageResourceName</c>, in the current culture when validating.
/// </summary>
/// <example>
/// <code>
/// [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeEmail))]
/// </code>
/// </example>
public static class MensajesDeValidacion
{
    private static readonly ResourceManager Recursos = new(typeof(MensajesDeValidacion));

    /// <summary>Text of <paramref name="clave"/> in the current culture (or in <paramref name="cultura"/>).</summary>
    public static string Texto(string clave, CultureInfo? cultura = null) =>
        Recursos.GetString(clave, cultura ?? CultureInfo.CurrentUICulture) ?? clave;

    /// <summary>The CVV has three digits.</summary>
    public static string CvvTresCifras => Texto(nameof(CvvTresCifras));

    /// <summary>The postal code has five digits.</summary>
    public static string CodigoPostalCincoCifras => Texto(nameof(CodigoPostalCincoCifras));

    /// <summary>The email is not valid.</summary>
    public static string EmailNoValido => Texto(nameof(EmailNoValido));

    /// <summary>The summary is required.</summary>
    public static string ResumenObligatorio => Texto(nameof(ResumenObligatorio));

    /// <summary>The summary cannot exceed 2000 characters (including the HTML).</summary>
    public static string ResumenMaximo => Texto(nameof(ResumenMaximo));

    /// <summary>The user name must be between 3 and 20 characters.</summary>
    public static string UsuarioLongitud => Texto(nameof(UsuarioLongitud));

    /// <summary>Choose when it starts.</summary>
    public static string EligeCuandoEmpieza => Texto(nameof(EligeCuandoEmpieza));

    /// <summary>Choose a user name.</summary>
    public static string EligeUsuario => Texto(nameof(EligeUsuario));

    /// <summary>Choose an organizer.</summary>
    public static string EligeOrganizador => Texto(nameof(EligeOrganizador));

    /// <summary>Choose a province.</summary>
    public static string EligeProvincia => Texto(nameof(EligeProvincia));

    /// <summary>Choose one or more organizers.</summary>
    public static string EligeOrganizadores => Texto(nameof(EligeOrganizadores));

    /// <summary>Enter the name.</summary>
    public static string EscribeNombre => Texto(nameof(EscribeNombre));

    /// <summary>Enter the surnames.</summary>
    public static string EscribeApellidos => Texto(nameof(EscribeApellidos));

    /// <summary>Enter your email.</summary>
    public static string EscribeTuEmail => Texto(nameof(EscribeTuEmail));

    /// <summary>Enter a postal code.</summary>
    public static string EscribeCodigoPostal => Texto(nameof(EscribeCodigoPostal));

    /// <summary>Enter an email.</summary>
    public static string EscribeEmail => Texto(nameof(EscribeEmail));

    /// <summary>Enter a title.</summary>
    public static string EscribeTitulo => Texto(nameof(EscribeTitulo));

    /// <summary>Enter a valid city.</summary>
    public static string EscribeCiudad => Texto(nameof(EscribeCiudad));

    /// <summary>Enter a password.</summary>
    public static string EscribeContrasena => Texto(nameof(EscribeContrasena));

    /// <summary>This field is required.</summary>
    public static string CampoObligatorio => Texto(nameof(CampoObligatorio));

    /// <summary>Repeat the password.</summary>
    public static string RepiteContrasena => Texto(nameof(RepiteContrasena));

    /// <summary>The user "{0}" already exists.</summary>
    public static string UsuarioYaExiste => Texto(nameof(UsuarioYaExiste));

    /// <summary>You must accept the terms before submitting.</summary>
    public static string AceptaCondiciones => Texto(nameof(AceptaCondiciones));

    /// <summary>The name is required.</summary>
    public static string NombreObligatorio => Texto(nameof(NombreObligatorio));

    /// <summary>The configuration is required.</summary>
    public static string ConfiguracionObligatoria => Texto(nameof(ConfiguracionObligatoria));

    /// <summary>The configuration must have at least 20 characters.</summary>
    public static string ConfiguracionMinimo => Texto(nameof(ConfiguracionMinimo));

    /// <summary>Attach at least one file.</summary>
    public static string AdjuntaFichero => Texto(nameof(AdjuntaFichero));

    /// <summary>The passwords do not match.</summary>
    public static string ContrasenasNoCoinciden => Texto(nameof(ContrasenasNoCoinciden));

    /// <summary>You must accept the terms and the privacy policy.</summary>
    public static string AceptaTerminos => Texto(nameof(AceptaTerminos));

    /// <summary>Choose both dates.</summary>
    public static string EligeDosFechas => Texto(nameof(EligeDosFechas));
}
