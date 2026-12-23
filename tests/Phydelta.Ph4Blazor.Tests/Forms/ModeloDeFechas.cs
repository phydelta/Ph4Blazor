using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Tests.Forms;

/// <summary>Model of the date picker tests (#22).</summary>
public sealed class ModeloDeFechas
{
    [Required(ErrorMessage = "Elige una fecha.")]
    public DateOnly? Fecha { get; set; }

    public DateOnly Dia { get; set; } = new(2026, 11, 20);

    public DateTime? Momento { get; set; }

    public DateTimeOffset? Reunion { get; set; }

    public TimeOnly? Hora { get; set; }

    public DateRange? Intervalo { get; set; }

    public string? Texto { get; set; }
}
