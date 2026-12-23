using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Tests.Forms;

/// <summary>Model of the form tests (#19, #20), with DataAnnotations.</summary>
public sealed class ModeloDePrueba
{
    [Required(ErrorMessage = "Escribe el nombre.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "Escribe el email.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    public string? Email { get; set; }

    public string? Clave { get; set; }

    public string? Notas { get; set; }

    public int Cantidad { get; set; } = 1;

    public decimal? Precio { get; set; }

    public double Volumen { get; set; } = 5;

    public DateOnly? Fecha { get; set; }

    [Required(ErrorMessage = "Elige una ciudad.")]
    public string? Ciudad { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Tienes que aceptar.")]
    public bool Acepto { get; set; }

    public bool Avisos { get; set; }

    [Required(ErrorMessage = "Elige un plan.")]
    public string? Plan { get; set; }
}
