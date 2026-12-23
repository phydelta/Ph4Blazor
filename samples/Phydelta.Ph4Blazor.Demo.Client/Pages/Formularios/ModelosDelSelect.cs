using Phydelta.Ph4Blazor.Demo.Client.Textos;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios;

/// <summary>Data of the "Advanced select" page (#21): one value or a list per example, all in the same form.</summary>
public sealed class DatosDelSelect
{
    public IReadOnlyList<string> Organizadores { get; set; } = [];

    public string? Organizador { get; set; }

    public string? OrganizadorFlotante { get; set; } = SelectDeEjemplo.Organizadores[0];

    public IReadOnlyList<string> OrganizadoresFlotantes { get; set; } = [SelectDeEjemplo.Organizadores[0]];

    public int? Ciudad { get; set; }

    public string? Pais { get; set; }

    public IReadOnlyList<string> Etiquetas { get; set; } = ["blazor", "ph4blazor"];

    public int? Elemento { get; set; }

    public string? Talla { get; set; } = "M";

    public string? Pequeno { get; set; }

    public string? Grande { get; set; }
}

/// <summary>Validation form (the <c>needs-validation</c> example of the advanced select).</summary>
public sealed class ValidacionDelSelect
{
    [AlMenosUno(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeOrganizadores))]
    public IReadOnlyList<string> Organizadores { get; set; } = [];

    [Required(ErrorMessageResourceType = typeof(MensajesDeValidacion), ErrorMessageResourceName = nameof(MensajesDeValidacion.EligeOrganizador))]
    public string? Organizador { get; set; }
}

/// <summary>
/// List with at least one element: <c>[Required]</c> does not fail with an empty list. Without reflection (compatible with the
/// trimming of WebAssembly).
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AlMenosUnoAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is IEnumerable valores && valores.GetEnumerator().MoveNext();
}

/// <summary>Items of the examples.</summary>
public static class SelectDeEjemplo
{
    /// <summary>The options of the advanced select examples.</summary>
    public static readonly string[] Organizadores =
    [
        "Massachusetts Institute of Technology",
        "University of Chicago",
        "GSAS Open Labs At Harvard",
        "California Institute of Technology",
    ];

    public sealed record Ciudad(int Id, string Nombre, string Pais, int Habitantes);

    public static readonly Ciudad[] Ciudades =
    [
        new(1, "Madrid", "España", 3_416_771),
        new(2, "Barcelona", "España", 1_702_547),
        new(3, "Valencia", "España", 825_948),
        new(4, "Sevilla", "España", 684_234),
        new(5, "Lisboa", "Portugal", 545_923),
        new(6, "Oporto", "Portugal", 231_800),
        new(7, "París", "Francia", 2_102_650),
        new(8, "Lyon", "Francia", 522_250),
        new(9, "Marsella", "Francia", 873_076),
        new(10, "Roma", "Italia", 2_758_454),
        new(11, "Milán", "Italia", 1_371_498),
    ];

    /// <summary>
    /// Countries of the remote search in the demo language (#81): the name is both the text and the value, so
    /// there is one list per language, each in its alphabetical order.
    /// </summary>
    public static IReadOnlyList<string> Paises => IdiomasDeLaDemo.Actual == "en" ? PaisesEnIngles : PaisesEnCastellano;

    private static readonly string[] PaisesEnCastellano =
    [
        "Alemania", "Argentina", "Australia", "Austria", "Bélgica", "Bolivia", "Brasil", "Bulgaria", "Canadá", "Chile",
        "China", "Colombia", "Corea del Sur", "Costa Rica", "Croacia", "Cuba", "Dinamarca", "Ecuador", "Egipto",
        "El Salvador", "Eslovaquia", "Eslovenia", "España", "Estados Unidos", "Estonia", "Filipinas", "Finlandia",
        "Francia", "Grecia", "Guatemala", "Honduras", "Hungría", "India", "Indonesia", "Irlanda", "Islandia", "Italia",
        "Japón", "Letonia", "Lituania", "Luxemburgo", "Marruecos", "México", "Nicaragua", "Noruega", "Nueva Zelanda",
        "Países Bajos", "Panamá", "Paraguay", "Perú", "Polonia", "Portugal", "Reino Unido", "República Checa",
        "República Dominicana", "Rumanía", "Suecia", "Suiza", "Turquía", "Ucrania", "Uruguay", "Venezuela",
    ];

    private static readonly string[] PaisesEnIngles =
    [
        "Argentina", "Australia", "Austria", "Belgium", "Bolivia", "Brazil", "Bulgaria", "Canada", "Chile", "China",
        "Colombia", "Costa Rica", "Croatia", "Cuba", "Czech Republic", "Denmark", "Dominican Republic", "Ecuador",
        "Egypt", "El Salvador", "Estonia", "Finland", "France", "Germany", "Greece", "Guatemala", "Honduras", "Hungary",
        "Iceland", "India", "Indonesia", "Ireland", "Italy", "Japan", "Latvia", "Lithuania", "Luxembourg", "Mexico",
        "Morocco", "Netherlands", "New Zealand", "Nicaragua", "Norway", "Panama", "Paraguay", "Peru", "Philippines",
        "Poland", "Portugal", "Romania", "Slovakia", "Slovenia", "South Korea", "Spain", "Sweden", "Switzerland",
        "Turkey", "Ukraine", "United Kingdom", "United States", "Uruguay", "Venezuela",
    ];

    public static readonly string[] EtiquetasSugeridas = ["blazor", "dotnet", "ph4blazor", "bootstrap", "csharp", "razor"];

    public static readonly string[] Tallas = ["XS", "S", "M", "L", "XL"];

    /// <summary>5000 items for the virtualization example.</summary>
    public static readonly int[] Elementos = [.. Enumerable.Range(1, 5000)];

    /// <summary>
    /// "Server" of the remote search: it takes 400 ms and respects cancellation (if the user keeps typing, the
    /// previous search is cancelled and does not return anything).
    /// </summary>
    public static async Task<IEnumerable<string>> BuscarPaisesAsync(string texto, CancellationToken token)
    {
        await Task.Delay(400, token);
        return Paises.Where(p => p.Contains(texto, StringComparison.CurrentCultureIgnoreCase)).Take(20);
    }
}
