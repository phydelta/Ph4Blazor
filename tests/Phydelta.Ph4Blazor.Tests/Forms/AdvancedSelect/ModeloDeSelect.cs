using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Tests.Forms.AdvancedSelect;

/// <summary>Item of the lists in the <c>Select</c>/<c>MultiSelect</c> tests (#21).</summary>
public sealed record Organizador(int Id, string Nombre, string Pais, bool Cerrado = false);

/// <summary>Model of the <c>Select</c>/<c>MultiSelect</c> tests (#21).</summary>
public sealed class ModeloDeSelect
{
    [Required(ErrorMessage = "Elige un organizador.")]
    public int? Organizador { get; set; }

    public string? Ciudad { get; set; }

    public int Numero { get; set; }

    [CustomValidation(typeof(ModeloDeSelect), nameof(AlMenosUno))]
    public IReadOnlyList<int> Organizadores { get; set; } = [];

    public IReadOnlyList<string> Etiquetas { get; set; } = [];

    /// <summary>At least one value (<c>[Required]</c> does not fail with an empty list).</summary>
    public static ValidationResult? AlMenosUno(IReadOnlyList<int>? valores, ValidationContext contexto) =>
        valores is { Count: > 0 } ? ValidationResult.Success : new ValidationResult("Elige al menos uno.", [contexto.MemberName!]);

    /// <summary>Those from the Phoenix theme demo (<c>advance-select.pug</c>).</summary>
    public static readonly Organizador[] Lista =
    [
        new(1, "Massachusetts Institute of Technology", "Estados Unidos"),
        new(2, "University of Chicago", "Estados Unidos"),
        new(3, "GSAS Open Labs At Harvard", "Estados Unidos", Cerrado: true),
        new(4, "California Institute of Technology", "Estados Unidos"),
        new(5, "Universidad Politécnica de Madrid", "España"),
        new(6, "Universitat de València", "España"),
    ];
}
