using System.Globalization;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Tablas;

/// <summary>Row of the advanced table and multiple selection examples.</summary>
public sealed record Persona(string Nombre, string Email, int Edad);

/// <summary>Payment status of <see cref="Compra"/> (the filter example).</summary>
public enum EstadoDePago
{
    Pagado,
    Bloqueado,
    Pendiente,
}

/// <summary>Row of the filter example of the advanced tables.</summary>
public sealed record Compra(string Cliente, string Email, string Producto, EstadoDePago Estado);

/// <summary>Status of <see cref="Pedido"/> (the remote data example).</summary>
public enum EstadoDelPedido
{
    Completado,
    EnCurso,
    Retenido,
    Pendiente,
}

/// <summary>Row of the remote data example of the advanced tables.</summary>
public sealed record Pedido(string Numero, string Cliente, DateOnly Fecha, string Direccion, string Envio, EstadoDelPedido Estado, decimal Importe);

/// <summary>Data for the table pages, invented for the demo.</summary>
public static class DatosDeTablas
{
    public static IReadOnlyList<Persona> Personas { get; } =
    [
        new("Alba Moreno", "alba.moreno@example.com", 34),
        new("Bruno Salas", "bruno.salas@example.com", 47),
        new("Carla Nunez", "carla.nunez@example.com", 29),
        new("Daniel Ferrer", "daniel.ferrer@example.com", 52),
        new("Eva Santos", "eva.santos@example.com", 38),
        new("Felix Romero", "felix.romero@example.com", 61),
        new("Gloria Pardo", "gloria.pardo@example.com", 26),
        new("Hector Lara", "hector.lara@example.com", 44),
        new("Ines Cano", "ines.cano@example.com", 31),
        new("Jorge Medina", "jorge.medina@example.com", 57),
        new("Karen Blake", "karen.blake@example.com", 36),
        new("Leo Fischer", "leo.fischer@example.com", 23),
        new("Marina Costa", "marina.costa@example.com", 41),
        new("Nadia Haddad", "nadia.haddad@example.com", 33),
        new("Oscar Prieto", "oscar.prieto@example.com", 49),
        new("Paula Rivas", "paula.rivas@example.com", 28),
        new("Quique Soler", "quique.soler@example.com", 55),
        new("Rosa Marin", "rosa.marin@example.com", 63),
        new("Samuel Ortiz", "samuel.ortiz@example.com", 37),
        new("Teresa Gil", "teresa.gil@example.com", 45),
        new("Unai Etxeberria", "unai.etxeberria@example.com", 30),
        new("Valeria Rossi", "valeria.rossi@example.com", 27),
        new("Walter Klein", "walter.klein@example.com", 58),
        new("Ximena Rojas", "ximena.rojas@example.com", 35),
        new("Yago Castro", "yago.castro@example.com", 42),
        new("Zoe Martin", "zoe.martin@example.com", 24),
        new("Adrian Vega", "adrian.vega@example.com", 39),
        new("Beatriz Leon", "beatriz.leon@example.com", 51),
        new("Cesar Molina", "cesar.molina@example.com", 46),
        new("Diana Popa", "diana.popa@example.com", 32),
        new("Emilio Reyes", "emilio.reyes@example.com", 64),
        new("Fatima Benali", "fatima.benali@example.com", 40),
        new("Gael Dupont", "gael.dupont@example.com", 22),
        new("Helena Novak", "helena.novak@example.com", 48),
    ];

    public static IReadOnlyList<Compra> Compras { get; } =
    [
        new("Lumen Studio", "lumen.studio@example.com", "Wireless keyboard", EstadoDePago.Pagado),
        new("Nordwind", "nordwind@example.com", "27-inch monitor", EstadoDePago.Pendiente),
        new("Solaris Lab", "solaris.lab@example.com", "Desk lamp", EstadoDePago.Bloqueado),
        new("Kappa Design", "kappa.design@example.com", "USB-C dock", EstadoDePago.Pagado),
        new("Orbita", "orbita@example.com", "Office chair", EstadoDePago.Pendiente),
        new("Vertex Media", "vertex.media@example.com", "Noise-cancelling headset", EstadoDePago.Bloqueado),
        new("Delta Foods", "delta.foods@example.com", "Laptop stand", EstadoDePago.Pendiente),
        new("Mosaic", "mosaic@example.com", "Webcam", EstadoDePago.Pagado),
        new("Atlas Travel", "atlas.travel@example.com", "External drive (1 TB)", EstadoDePago.Pagado),
        new("Quanta", "quanta@example.com", "Standing desk", EstadoDePago.Pendiente),
    ];

    public static IReadOnlyList<Pedido> Pedidos { get; } =
    [
        P("#1001", "Alba Moreno", "28/09/2026", "Demo Street 3, Madrid", "EnvioLocal", EstadoDelPedido.Completado, 25),
        P("#1002", "Felix Romero", "27/09/2026", "Demo Street 10, Barcelona", "EnvioContraReembolso", EstadoDelPedido.Completado, 62),
        P("#1003", "Karen Blake", "26/09/2026", "Demo Street 17, Valencia", "EnvioGratuito", EstadoDelPedido.Pendiente, 99),
        P("#1004", "Paula Rivas", "25/09/2026", "Demo Street 24, Sevilla", "EnvioViaLibre", EstadoDelPedido.EnCurso, 136),
        P("#1005", "Unai Etxeberria", "24/09/2026", "Demo Street 31, Bilbao", "EnvioTarifaPlana", EstadoDelPedido.EnCurso, 173),
        P("#1006", "Zoe Martin", "23/09/2026", "Demo Street 38, Zaragoza", "EnvioLocal", EstadoDelPedido.Retenido, 50),
        P("#1007", "Emilio Reyes", "22/09/2026", "Demo Street 5, Madrid", "EnvioContraReembolso", EstadoDelPedido.Completado, 87),
        P("#1008", "Bruno Salas", "21/09/2026", "Demo Street 12, Barcelona", "EnvioGratuito", EstadoDelPedido.Completado, 124),
        P("#1009", "Gloria Pardo", "20/09/2026", "Demo Street 19, Valencia", "EnvioViaLibre", EstadoDelPedido.Completado, 161),
        P("#1010", "Leo Fischer", "19/09/2026", "Demo Street 26, Sevilla", "EnvioTarifaPlana", EstadoDelPedido.Pendiente, 38),
        P("#1011", "Quique Soler", "18/09/2026", "Demo Street 33, Bilbao", "EnvioLocal", EstadoDelPedido.EnCurso, 75),
        P("#1012", "Valeria Rossi", "17/09/2026", "Demo Street 40, Zaragoza", "EnvioContraReembolso", EstadoDelPedido.EnCurso, 112),
        P("#1013", "Adrian Vega", "16/09/2026", "Demo Street 7, Madrid", "EnvioGratuito", EstadoDelPedido.Retenido, 149),
        P("#1014", "Fatima Benali", "15/09/2026", "Demo Street 14, Barcelona", "EnvioViaLibre", EstadoDelPedido.Completado, 26),
        P("#1015", "Carla Nunez", "14/09/2026", "Demo Street 21, Valencia", "EnvioTarifaPlana", EstadoDelPedido.Completado, 63),
        P("#1016", "Hector Lara", "13/09/2026", "Demo Street 28, Sevilla", "EnvioLocal", EstadoDelPedido.Completado, 100),
        P("#1017", "Marina Costa", "12/09/2026", "Demo Street 35, Bilbao", "EnvioContraReembolso", EstadoDelPedido.Pendiente, 137),
        P("#1018", "Rosa Marin", "11/09/2026", "Demo Street 42, Zaragoza", "EnvioGratuito", EstadoDelPedido.EnCurso, 174),
        P("#1019", "Walter Klein", "10/09/2026", "Demo Street 9, Madrid", "EnvioViaLibre", EstadoDelPedido.EnCurso, 51),
        P("#1020", "Beatriz Leon", "09/09/2026", "Demo Street 16, Barcelona", "EnvioTarifaPlana", EstadoDelPedido.Retenido, 88),
        P("#1021", "Gael Dupont", "08/09/2026", "Demo Street 23, Valencia", "EnvioLocal", EstadoDelPedido.Completado, 125),
        P("#1022", "Daniel Ferrer", "07/09/2026", "Demo Street 30, Sevilla", "EnvioContraReembolso", EstadoDelPedido.Completado, 162),
    ];

    /// <summary>Many generated rows for the virtualization example.</summary>
    public static IReadOnlyList<Persona> MuchasPersonas { get; } =
        [.. Enumerable.Range(1, 1000).Select(i => Personas[i % Personas.Count] with
        {
            Nombre = $"{Personas[i % Personas.Count].Nombre} {i}",
            Edad = 18 + (i * 7 % 60),
        })];

    /// <summary>
    /// Simulates a remote API (the remote data example): it waits a bit, searches, sorts with the
    /// expressions of the columns (<see cref="DataTableItemsProviderRequest{TItem}.ApplySorting(IQueryable{TItem})"/>)
    /// and returns only the requested page. With EF Core it would be the same query on the <c>DbSet</c>.
    /// </summary>
    public static async ValueTask<DataTableItemsProviderResult<Pedido>> ObtenerPedidosAsync(DataTableItemsProviderRequest<Pedido> peticion)
    {
        await Task.Delay(400, peticion.CancellationToken);

        var consulta = Pedidos.AsQueryable();
        if (peticion.SearchText.Length > 0)
        {
            consulta = consulta.Where(p => p.Numero.Contains(peticion.SearchText, StringComparison.OrdinalIgnoreCase)
                || p.Cliente.Contains(peticion.SearchText, StringComparison.OrdinalIgnoreCase)
                || p.Direccion.Contains(peticion.SearchText, StringComparison.OrdinalIgnoreCase));
        }

        var total = consulta.Count();
        var pagina = peticion.ApplySorting(consulta).Skip(peticion.StartIndex);
        if (peticion.Count is { } cuantos)
        {
            pagina = pagina.Take(cuantos);
        }

        return new([.. pagina], total);
    }

    private static Pedido P(string numero, string cliente, string fecha, string direccion, string envio, EstadoDelPedido estado, decimal importe) =>
        new(numero, cliente, DateOnly.ParseExact(fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture), direccion, envio, estado, importe);
}
