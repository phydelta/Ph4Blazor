using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Tests.IntegrationEditor;

public sealed class ModeloDelEditor
{
    [Required(ErrorMessage = "El cuerpo es obligatorio.")]
    public string? Cuerpo { get; set; } = "<p>Hola</p>";
}
