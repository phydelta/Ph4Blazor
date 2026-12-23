using System.Globalization;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Tablas;

/// <summary>Row of the advanced table and multiple selection examples.</summary>
public sealed record Persona(string Nombre, string Email, int Edad);

/// <summary>Payment status of <see cref="Compra"/> (the <c>badges</c> of the "Filter Example").</summary>
public enum EstadoDePago
{
    Pagado,
    Bloqueado,
    Pendiente,
}

/// <summary>Row of the "Filter Example" of the advanced tables.</summary>
public sealed record Compra(string Cliente, string Email, string Producto, EstadoDePago Estado);

/// <summary>Status of <see cref="Pedido"/> (the "Ajax Table" example).</summary>
public enum EstadoDelPedido
{
    Completado,
    EnCurso,
    Retenido,
    Pendiente,
}

/// <summary>Row of the "Ajax Table" example of the advanced tables.</summary>
public sealed record Pedido(string Numero, string Cliente, DateOnly Fecha, string Direccion, string Envio, EstadoDelPedido Estado, decimal Importe);

/// <summary>Data for the table pages, copied from the examples of the reference template.</summary>
public static class DatosDeTablas
{
    public static IReadOnlyList<Persona> Personas { get; } =
    [
        new("Anna", "anna@example.com", 18),
        new("Homer", "homer@example.com", 35),
        new("Oscar", "oscar@example.com", 52),
        new("Emily", "emily@example.com", 30),
        new("Jara", "jara@example.com", 25),
        new("Clark", "clark@example.com", 39),
        new("Jennifer", "jennifer@example.com", 52),
        new("Tony", "tony@example.com", 30),
        new("Tom", "tom@example.com", 25),
        new("Michael", "michael@example.com", 39),
        new("Antony", "antony@example.com", 39),
        new("Raymond", "raymond@example.com", 52),
        new("Marie", "marie@example.com", 30),
        new("Cohen", "cohen@example.com", 25),
        new("Rowen", "rowen@example.com", 39),
        new("John", "john@example.com", 25),
        new("Alice", "alice@example.com", 42),
        new("David", "david@example.com", 29),
        new("Sullivan Benton", "sullivan@example.com", 23),
        new("Uriah Nunez", "uriah@example.com", 32),
        new("Terry Lynch", "terry@example.com", 45),
        new("Lailah Green", "lailah@example.com", 25),
        new("Phillip Mack", "phillip@example.com", 21),
        new("Whitney Sawyer", "whitney@example.com", 12),
        new("Jaliyah Ritter", "jaliyah@example.com", 12),
        new("Clayton Arnold", "clayton@example.com", 52),
        new("Jett Donovan", "jett@example.com", 31),
        new("Javion Christensen", "javion@example.com", 25),
        new("Brittany Griffin", "brittany@example.com", 41),
        new("Dustin Middleton", "dustin@example.com", 45),
        new("Janessa Mann", "janessa@example.com", 65),
        new("Evangeline Santos", "evangeline@example.com", 32),
        new("Parker Todd", "parker@example.com", 41),
        new("Jaxson Gill", "jaxson@example.com", 33),
    ];

    public static IReadOnlyList<Compra> Compras { get; } =
    [
        new("Sylvia Plath", "john@gmail.com", "Slick - Drag & Drop Bootstrap Generator", EstadoDePago.Pagado),
        new("Homer", "sylvia@mail.ru", "Bose SoundSport Wireless Headphones", EstadoDePago.Pendiente),
        new("Edgar Allan Poe", "edgar@yahoo.com", "All-New Fire HD 8 Kids Edition Tablet", EstadoDePago.Bloqueado),
        new("William Butler Yeats", "william@gmail.com", "Apple iPhone XR (64GB)", EstadoDePago.Pagado),
        new("Rabindranath Tagore", "tagore@twitter.com", "ASUS Chromebook C202SA-YS02 11.6\"", EstadoDePago.Pendiente),
        new("Emily Dickinson", "emily@gmail.com", "Mirari OK to Wake! Alarm Clock & Night-Light", EstadoDePago.Bloqueado),
        new("Giovanni Boccaccio", "giovanni@outlook.com", "Summer Infant Contoured Changing Pad", EstadoDePago.Pendiente),
        new("Oscar Wilde", "oscar@hotmail.com", "Munchkin 6 Piece Fork and Spoon Set", EstadoDePago.Pagado),
        new("John Doe", "doe@gmail.com", "Falcon - Responsive Dashboard Template", EstadoDePago.Pagado),
        new("Emma Watson", "emma@gmail.com", "Apple iPhone XR (64GB)", EstadoDePago.Pendiente),
    ];

    public static IReadOnlyList<Pedido> Pedidos { get; } =
    [
        P("#2181", "Carry Anna", "10/03/2023", "Carry Anna, 2392 Main Avenue, Penasauka, New Jersey 02149", "EnvioContraReembolso", EstadoDelPedido.Completado, 99),
        P("#2182", "Milind Mikuja", "10/03/2023", "Milind Mikuja, 1 Hollywood Blvd,Beverly Hills, California 90210", "EnvioContraReembolso", EstadoDelPedido.EnCurso, 120),
        P("#2183", "Stanly Drinkwater", "30/04/2023", "Stanly Drinkwater, 1 Infinite Loop, Cupertino, California 90210", "EnvioLocal", EstadoDelPedido.Retenido, 70),
        P("#2184", "Bucky Robert", "30/04/2023", "Bucky Robert, 1 Infinite Loop, Cupertino, California 90210", "EnvioGratuito", EstadoDelPedido.Pendiente, 92),
        P("#2185", "Josef Stravinsky", "30/04/2023", "Josef Stravinsky, 1 Infinite Loop, Cupertino, California 90210", "EnvioViaLibre", EstadoDelPedido.Retenido, 120),
        P("#2186", "Igor Borvibson", "30/04/2023", "Igor Borvibson, 1 Infinite Loop, Cupertino, California 90210", "EnvioGratuito", EstadoDelPedido.EnCurso, 145),
        P("#2187", "Katerina Karenin", "30/04/2023", "Katerina Karenin, 1 Infinite Loop, Cupertino, California 90210", "EnvioTarifaPlana", EstadoDelPedido.Completado, 55),
        P("#2188", "Roy Anderson", "29/04/2023", "Roy Anderson, 1 Infinite Loop, Cupertino, California 90210", "EnvioLocal", EstadoDelPedido.Retenido, 90),
        P("#2189", "Thomas Stephenson", "29/04/2023", "Thomas Stephenson, 116 Ballifeary Road, Bamff", "EnvioTarifaPlana", EstadoDelPedido.EnCurso, 52),
        P("#2190", "Evie Singh", "29/04/2023", "Evie Singh, 54 Castledore Road, Tunstead", "EnvioTarifaPlana", EstadoDelPedido.Completado, 90),
        P("#2191", "David Peters", "29/04/2023", "David Peters, Rhyd Y Groes, Rhosgoch, LL66 0AT", "EnvioLocal", EstadoDelPedido.Completado, 69),
        P("#2192", "Jennifer Johnson", "28/04/2023", "Jennifer Johnson, Rhyd Y Groes, Rhosgoch, LL66 0AT", "EnvioTarifaPlana", EstadoDelPedido.EnCurso, 112),
        P("#2193", "Demarcus Okuneva", "28/04/2023", "Demarcus Okuneva, 90555 Upton Drive Jeffreyview, UT 08771", "EnvioTarifaPlana", EstadoDelPedido.Completado, 99),
        P("#2194", "Lavon Haley", "27/04/2023", "Lavon Haley, 30998 Adonis Locks McGlynnside, ID 27241", "EnvioGratuito", EstadoDelPedido.Pendiente, 70),
        P("#2196", "Trace Farrell", "26/04/2023", "Trace Farrell, 431 Steuber Mews Apt. 252 Germanland, AK 25882", "EnvioGratuito", EstadoDelPedido.Completado, 70),
        P("#2199", "Estell Nienow", "26/04/2023", "Estell Nienow, 4167 Laverna Manor Marysemouth, NV 74590", "EnvioGratuito", EstadoDelPedido.Completado, 59),
        P("#2200", "Miles Haley", "24/04/2023", "Miles Haley, 53150 Thad Squares Apt. 263 Archibaldfort, MO 00837", "EnvioTarifaPlana", EstadoDelPedido.Completado, 55),
        P("#2202", "Garry Brainstrow", "23/04/2023", "Garry Brainstrow, 13572 Kurt Mews South Merritt, IA 52491", "EnvioGratuito", EstadoDelPedido.Completado, 139),
        P("#2205", "Estell Pollich", "23/04/2023", "Estell Pollich, 13572 Kurt Mews South Merritt, IA 52491", "EnvioGratuito", EstadoDelPedido.Retenido, 49),
        P("#2206", "Ara Mueller", "23/04/2023", "Ara Mueller, 91979 Kohler Place Waelchiborough, CT 41291", "EnvioTarifaPlana", EstadoDelPedido.Retenido, 19),
        P("#2207", "Laverne Haag", "22/04/2023", "Laverne Haag, 2327 Kaylee Mill East Citlalli, AZ 89582-3143", "EnvioTarifaPlana", EstadoDelPedido.Retenido, 49),
        P("#2209", "Dimitri Boehm", "23/04/2023", "Dimitri Boehm, 71603 Wolff Plains Apt. 885 Johnstonton, MI 01581", "EnvioTarifaPlana", EstadoDelPedido.Retenido, 111),
    ];

    /// <summary>Many generated rows for the virtualization example.</summary>
    public static IReadOnlyList<Persona> MuchasPersonas { get; } =
        [.. Enumerable.Range(1, 1000).Select(i => Personas[i % Personas.Count] with
        {
            Nombre = $"{Personas[i % Personas.Count].Nombre} {i}",
            Edad = 18 + (i * 7 % 60),
        })];

    /// <summary>
    /// Simulates a remote API (the JSON of the "Ajax Table" example): it waits a bit, searches, sorts with the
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
