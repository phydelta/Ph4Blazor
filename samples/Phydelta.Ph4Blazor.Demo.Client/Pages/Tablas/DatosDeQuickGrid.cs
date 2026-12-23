using Microsoft.AspNetCore.Components.QuickGrid;
using Phydelta.Ph4Blazor.Demo.Client.Textos;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Tablas;

/// <summary>
/// Medal table of a country (the "Typical usage" of the official QuickGrid demo: Tokyo 2020 Olympic Games). <c>Pais</c> is the
/// key of the name in the page's resources (ADR-018).
/// </summary>
public sealed record Medallero(string Codigo, string Pais, int Oros, int Platas, int Bronces)
{
    public int Total => Oros + Platas + Bronces;
}

/// <summary>Person in the "Columns" page of the official demo.</summary>
public sealed record Empleado(int Id, string Nombre, string Apellido, DateOnly Nacimiento);

/// <summary>Withdrawal of a product (the "Filtering remote data" example of the official demo, which uses OpenFDA).</summary>
public sealed record Retirada(int Id, string Provincia, string Ciudad, string Empresa, string Estado);

/// <summary>Product of the virtualization example (in the official demo, the NSDE from OpenFDA).</summary>
public sealed record Producto(int Id, string Nombre, string Tipo, DateOnly Inicio, DateOnly? Fin, string Registro);

/// <summary>
/// Data of <c>/tablas/quickgrid</c>: the examples of <see href="https://aspnet.github.io/quickgridsamples/"/> with data
/// local data (the remote APIs of the official demo are simulated with a delay).
/// </summary>
public static class DatosDeQuickGrid
{
    public static IReadOnlyList<Medallero> Medalleros { get; } =
    [
        new("US", "PaisUS", 39, 41, 33), new("CN", "PaisCN", 38, 32, 18), new("JP", "PaisJP", 27, 14, 17),
        new("GB", "PaisGB", 22, 21, 22), new("RU", "PaisRU", 20, 28, 23), new("AU", "PaisAU", 17, 7, 22),
        new("NL", "PaisNL", 10, 12, 14), new("FR", "PaisFR", 10, 12, 11), new("DE", "PaisDE", 10, 11, 16),
        new("IT", "PaisIT", 10, 10, 20), new("CA", "PaisCA", 7, 6, 11), new("BR", "PaisBR", 7, 6, 8),
        new("NZ", "PaisNZ", 7, 6, 7), new("CU", "PaisCU", 7, 3, 5), new("HU", "PaisHU", 6, 7, 7),
        new("KR", "PaisKR", 6, 4, 10), new("PL", "PaisPL", 4, 5, 5), new("CZ", "PaisCZ", 4, 4, 3),
        new("KE", "PaisKE", 4, 4, 2), new("NO", "PaisNO", 4, 2, 2), new("JM", "PaisJM", 4, 1, 4),
        new("ES", "PaisES", 3, 8, 6), new("SE", "PaisSE", 3, 6, 0), new("CH", "PaisCH", 3, 4, 6),
        new("DK", "PaisDK", 3, 4, 4), new("HR", "PaisHR", 3, 3, 2), new("IR", "PaisIR", 3, 2, 2),
        new("RS", "PaisRS", 3, 1, 5), new("BE", "PaisBE", 3, 1, 3), new("BG", "PaisBG", 3, 1, 2),
        new("SI", "PaisSI", 3, 1, 1), new("UZ", "PaisUZ", 3, 0, 2), new("GE", "PaisGE", 2, 5, 1),
        new("TW", "PaisTW", 2, 4, 6), new("TR", "PaisTR", 2, 2, 9), new("GR", "PaisGR", 2, 1, 1),
        new("UG", "PaisUG", 2, 1, 1), new("EC", "PaisEC", 2, 1, 0), new("IE", "PaisIE", 2, 0, 2),
        new("IL", "PaisIL", 2, 0, 2), new("QA", "PaisQA", 2, 0, 1), new("BS", "PaisBS", 2, 0, 0),
        new("XK", "PaisXK", 2, 0, 0), new("UA", "PaisUA", 1, 6, 12), new("BY", "PaisBY", 1, 3, 3),
        new("RO", "PaisRO", 1, 3, 0), new("VE", "PaisVE", 1, 3, 0), new("IN", "PaisIN", 1, 2, 4),
        new("HK", "PaisHK", 1, 2, 3), new("PH", "PaisPH", 1, 2, 1), new("SK", "PaisSK", 1, 2, 1),
        new("ZA", "PaisZA", 1, 2, 0), new("AT", "PaisAT", 1, 1, 5), new("EG", "PaisEG", 1, 1, 4),
        new("ID", "PaisID", 1, 1, 3), new("ET", "PaisET", 1, 1, 2), new("PT", "PaisPT", 1, 1, 2),
        new("TN", "PaisTN", 1, 1, 0), new("EE", "PaisEE", 1, 0, 1), new("FJ", "PaisFJ", 1, 0, 1),
        new("LV", "PaisLV", 1, 0, 1), new("TH", "PaisTH", 1, 0, 1), new("BM", "PaisBM", 1, 0, 0),
        new("MA", "PaisMA", 1, 0, 0), new("PR", "PaisPR", 1, 0, 0), new("CO", "PaisCO", 0, 4, 1),
        new("AZ", "PaisAZ", 0, 3, 4), new("DO", "PaisDO", 0, 3, 2), new("AM", "PaisAM", 0, 2, 2),
        new("KG", "PaisKG", 0, 2, 1), new("MN", "PaisMN", 0, 1, 3), new("AR", "PaisAR", 0, 1, 2),
        new("SM", "PaisSM", 0, 1, 2), new("JO", "PaisJO", 0, 1, 1), new("MY", "PaisMY", 0, 1, 1),
        new("NG", "PaisNG", 0, 1, 1), new("BH", "PaisBH", 0, 1, 0), new("SA", "PaisSA", 0, 1, 0),
        new("LT", "PaisLT", 0, 1, 0), new("MK", "PaisMK", 0, 1, 0), new("NA", "PaisNA", 0, 1, 0),
        new("TM", "PaisTM", 0, 1, 0), new("KZ", "PaisKZ", 0, 0, 8), new("MX", "PaisMX", 0, 0, 4),
        new("FI", "PaisFI", 0, 0, 2), new("BW", "PaisBW", 0, 0, 1), new("BF", "PaisBF", 0, 0, 1),
        new("CI", "PaisCI", 0, 0, 1), new("GH", "PaisGH", 0, 0, 1), new("GD", "PaisGD", 0, 0, 1),
        new("KW", "PaisKW", 0, 0, 1), new("MD", "PaisMD", 0, 0, 1), new("SY", "PaisSY", 0, 0, 1),
    ];

    public static IReadOnlyList<Empleado> Empleados { get; } =
    [
        new(1, "Jean", "Martin", new(1985, 3, 16)),
        new(2, "António", "Langa", new(1991, 12, 1)),
        new(3, "Julie", "Smith", new(1958, 10, 10)),
        new(4, "Nur", "Sari", new(1922, 4, 27)),
        new(5, "Jose", "Hernandez", new(2011, 5, 3)),
        new(6, "Kenji", "Sato", new(2004, 1, 9)),
    ];

    private static readonly string[] Provincias = ["Madrid", "Barcelona", "Valencia", "Sevilla", "Zaragoza", "Málaga", "Murcia", "Asturias"];
    private static readonly string[] Ciudades = ["Alcalá", "Badalona", "Gandía", "Écija", "Calatayud", "Marbella", "Lorca", "Gijón", "Getafe", "Sabadell"];
    private static readonly string[] Empresas = ["Laboratorios Norte", "Farmacias Unidas", "BioSur", "Alimentos del Valle", "Química Levante", "Distribuciones Centro"];
    private static readonly string[] Estados = ["EstadoEnCurso", "EstadoTerminada", "EstadoPendiente"];
    private static readonly string[] Tipos = ["TipoMedicamentoConReceta", "TipoSinReceta", "TipoVacuna", "TipoProductoSanitario"];
    private static readonly string[] Prefijos = ["Ibuprofeno", "Paracetamol", "Amoxicilina", "Omeprazol", "Loratadina", "Salbutamol", "Metformina", "Atorvastatina"];

    /// <summary>Generated withdrawals (25,333, as in the official demo).</summary>
    public static IReadOnlyList<Retirada> Retiradas { get; } =
        [.. Enumerable.Range(1, 25333).Select(i => new Retirada(i, Provincias[i % Provincias.Length], Ciudades[i * 7 % Ciudades.Length],
            Empresas[i * 3 % Empresas.Length], Estados[i * 11 % Estados.Length]))];

    /// <summary>Generated products (22,490, as in the official demo).</summary>
    public static IReadOnlyList<Producto> Productos { get; } =
        [.. Enumerable.Range(1, 22490).Select(i => new Producto(i, $"{Prefijos[i % Prefijos.Length]} {(i % 9 + 1) * 100} mg ({i})",
            Tipos[i * 5 % Tipos.Length], new DateOnly(2000, 1, 1).AddDays(i % 8000), i % 4 == 0 ? new DateOnly(2020, 1, 1).AddDays(i % 1500) : null,
            $"REG-{i:D6}"))];

    /// <summary>
    /// Simulates a remote API with a filter by province and company: it waits a bit, filters, sorts with the expressions of
    /// the columns (<see cref="GridItemsProviderRequest{TGridItem}.ApplySorting(IQueryable{TGridItem})"/>) and returns the
    /// requested page and the total. With a real API, <c>GetSortByProperties()</c> and the filters would be translated to its query.
    /// </summary>
    public static async ValueTask<GridItemsProviderResult<Retirada>> ObtenerRetiradasAsync(
        GridItemsProviderRequest<Retirada> peticion, string? provincia, string? empresa)
    {
        await Task.Delay(300, peticion.CancellationToken);

        var consulta = Retiradas.AsQueryable();
        if (!string.IsNullOrWhiteSpace(provincia))
        {
            consulta = consulta.Where(r => r.Provincia.Contains(provincia, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(empresa))
        {
            consulta = consulta.Where(r => r.Empresa.Contains(empresa, StringComparison.CurrentCultureIgnoreCase));
        }

        return Pagina(peticion, consulta);
    }

    /// <summary>
    /// Products for the virtualization: a short wait and the requested slice. The type (a key, ADR-018) is translated with
    /// <paramref name="textos"/> before sorting and paginating.
    /// </summary>
    public static async ValueTask<GridItemsProviderResult<Producto>> ObtenerProductosAsync(
        GridItemsProviderRequest<Producto> peticion, TextosLocales textos)
    {
        await Task.Delay(150, peticion.CancellationToken);
        // The 4 types are translated once per request, not once per product.
        var tipos = Tipos.ToDictionary(t => t, t => textos[t]);
        return Pagina(peticion, Productos.Select(p => p with { Tipo = tipos[p.Tipo] }).AsQueryable());
    }

    /// <summary>The medal tables with the country translated with <paramref name="textos"/> (<see cref="Medallero.Pais"/> is a key).</summary>
    public static IReadOnlyList<Medallero> Traducir(IEnumerable<Medallero> medalleros, TextosLocales textos) =>
        medalleros.Select(m => m with { Pais = textos[m.Pais] }).ToList();

    private static GridItemsProviderResult<T> Pagina<T>(GridItemsProviderRequest<T> peticion, IQueryable<T> consulta)
    {
        var total = consulta.Count();
        var pagina = peticion.ApplySorting(consulta).Skip(peticion.StartIndex);
        if (peticion.Count is { } cuantos)
        {
            pagina = pagina.Take(cuantos);
        }

        return GridItemsProviderResult.From([.. pagina], total);
    }
}
