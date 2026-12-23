using Phydelta.Ph4Blazor.Demo.Client.Textos;
using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios;

/// <summary>
/// Article of the editor page (#35). A single public constructor (bound from forms in Static SSR, see
/// docs/forms.md).
/// </summary>
public sealed class ArticuloDelEditor
{
    public string? Contenido { get; set; }

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.ResumenObligatorio))]
    [MaxLength(2000, ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.ResumenMaximo))]
    public string? Resumen { get; set; }

    public string? Notas { get; set; }

    public string? Condiciones { get; set; }
}
