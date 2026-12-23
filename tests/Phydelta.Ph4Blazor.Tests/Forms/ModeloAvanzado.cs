using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor.Tests.Forms;

/// <summary>Model of the FileDropZone, Rating and RangeSlider tests (#23).</summary>
public sealed class ModeloAvanzado
{
    [Range(1, 5, ErrorMessage = "Valora de 1 a 5.")]
    public int Estrellas { get; set; }

    public decimal? Nota { get; set; }

    public double Media { get; set; } = 2.5;

    public int Volumen { get; set; } = 10;

    public int Desde { get; set; } = 20;

    public int Hasta { get; set; } = 80;

    public decimal Precio { get; set; } = 50;

    [Required(ErrorMessage = "Adjunta un fichero.")]
    public IReadOnlyList<IBrowserFile>? Adjuntos { get; set; }
}
