using Phydelta.Ph4Blazor.Demo.Client.Textos;
using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios;

/// <summary>Data of the controls, checkboxes, floating labels, input groups and layout pages.</summary>
public sealed class DatosDeEjemplo
{
    public string? Email { get; set; }

    public string? Texto { get; set; }

    public string? TextoGrande { get; set; }

    public string? TextoPequeno { get; set; }

    public string? SoloLectura { get; set; }

    public string? EmailFijo { get; set; } = "email@example.com";

    public string? Notas { get; set; }

    public string? Clave { get; set; }

    public string? Usuario { get; set; }

    public string? Ciudad { get; set; }

    public string? Pais { get; set; }

    public string? PaisGrande { get; set; }

    public string? PaisPequeno { get; set; }

    public int Cantidad { get; set; } = 1;

    public int CantidadPequena { get; set; } = 2;

    public int Edad { get; set; } = 30;

    public decimal? Importe { get; set; }

    public double Volumen { get; set; } = 2.5;

    public int Porcentaje { get; set; } = 50;

    public DateOnly? Fecha { get; set; }

    public bool Avisos { get; set; }

    public bool Marcada { get; set; } = true;

    public bool Recordarme { get; set; }

    public string? Plan { get; set; } = "personal";

    public string? Talla { get; set; }
}

/// <summary>Checkboxes, radios and switches of the checkbox page (one per control: they are all sent together).</summary>
public sealed class OpcionesDeEjemplo
{
    public bool PorDefecto { get; set; }

    public bool Marcada { get; set; } = true;

    public bool Deshabilitada { get; set; }

    public bool MarcadaDeshabilitada { get; set; } = true;

    public string? Plan { get; set; } = "personal";

    public bool Avisos { get; set; } = true;

    public bool InterruptorDeshabilitado { get; set; }

    public bool Uno { get; set; }

    public bool Dos { get; set; } = true;

    public bool Tres { get; set; }

    public string? Talla { get; set; } = "m";

    public bool Suelta { get; set; }

    public string? PlanDelCampo { get; set; }
}

/// <summary>
/// Form of the validation page with DataAnnotations. Only attributes without
/// reflection over other types (<c>Required</c>, <c>StringLength</c>, <c>RegularExpression</c>), safe when trimming.
/// </summary>
public sealed class Registro
{
    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeNombre))]
    public string? Nombre { get; set; } = "Mark";

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeApellidos))]
    public string? Apellidos { get; set; } = "Otto";

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeUsuario))]
    [StringLength(20, MinimumLength = 3, ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.UsuarioLongitud))]
    public string? Usuario { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeCiudad))]
    public string? Ciudad { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeProvincia))]
    public string? Provincia { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeCodigoPostal))]
    [RegularExpression(@"^\d{5}$", ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CodigoPostalCincoCifras))]
    public string? CodigoPostal { get; set; }

    // Checked by ValidadorDelRegistro (own validator with ValidationMessageStore).
    public bool Acepto { get; set; }
}

/// <summary>Form of the validation summary page (Blazor's <c>Input*</c> controls).</summary>
public sealed class Suscripcion
{
    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeUsuario))]
    [StringLength(20, MinimumLength = 3, ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.UsuarioLongitud))]
    public string? Usuario { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EscribeEmail))]
    [EmailAddress(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EmailNoValido))]
    public string? Email { get; set; }
}

/// <summary>Data of the examples of the date picker page (#22).</summary>
public sealed class DatosDeFechas
{
    public DateOnly? Inicio { get; set; }

    public TimeOnly? Hora { get; set; }

    public DateTime? InicioConHora { get; set; }

    public DateRange? Intervalo { get; set; }

    public DateOnly? Cita { get; set; }

    public DateOnly? EnLinea { get; set; }

    public DateRange? IntervaloEnLinea { get; set; }

    public DateTimeOffset? Reunion { get; set; }

    public DateOnly? Pequena { get; set; }
}

/// <summary>Validation of the date picker: the fields are required (as in the original example).</summary>
public sealed class FechasObligatorias
{
    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public DateOnly? Fecha { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.CampoObligatorio))]
    public DateTime? FechaYHora { get; set; }

    // Required is not enough: in Static SSR, with a single day, a DateRange without an end arrives.
    [CustomValidation(typeof(FechasObligatorias), nameof(ValidarEstancia))]
    public DateRange? Estancia { get; set; }

    /// <summary>The stay needs a start and an end.</summary>
    public static ValidationResult? ValidarEstancia(DateRange? estancia, ValidationContext context) =>
        estancia is { IsComplete: true }
            ? ValidationResult.Success
            : new ValidationResult(MensajesDeValidacion.EligeDosFechas, [context?.MemberName ?? nameof(Estancia)]);
}
