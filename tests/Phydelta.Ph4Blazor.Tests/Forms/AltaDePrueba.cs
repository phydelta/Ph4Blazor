using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Tests.Forms;

/// <summary>Model of the Wizard tests (#24): one required field per step, except the optional one.</summary>
public sealed class AltaDePrueba
{
    [Required(ErrorMessage = "Escribe el nombre.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "Escribe el email.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Escribe el teléfono.")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "Escribe la tarjeta.")]
    public string? Tarjeta { get; set; }

    /// <summary>Fills in the required fields of all steps.</summary>
    public AltaDePrueba Completa()
    {
        Nombre = "Ana";
        Email = "ana@example.com";
        Telefono = "600000000";
        Tarjeta = "4111";
        return this;
    }
}
