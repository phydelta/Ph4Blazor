using Phydelta.Ph4Blazor.Integrations.Maps;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Mapas;

/// <summary>
/// Demo map data (#37), invented for the demo: customers placed around the center of some cities, and the pin icon.
/// </summary>
public static class DatosDeMapas
{
    private const int ClientesPorCiudad = 4;

    /// <summary>A map point: position, name and address.</summary>
    public sealed record Punto(double Lat, double Lng, string Nombre, string Calle, string Localidad);

    private sealed record Ciudad(double Lat, double Lng, string Nombre);

    /// <summary>The demo's own pin: a 25×41 SVG in a <c>data:</c> URL.</summary>
    public static MapMarkerIcon IconoAlfiler { get; } = new(
        "data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIyNSIgaGVpZ2h0PSI0MSIgdmlld0JveD0iMCAwIDI1IDQxIj48cGF0aCBkPSJNMTIuNSA0MEMxMCAzMSAyIDIyIDIgMTIuNWExMC41IDEwLjUgMCAwIDEgMjEgMEMyMyAyMiAxNSAzMSAxMi41IDQweiIgZmlsbD0iIzBkNmVmZCIgc3Ryb2tlPSIjZmZmIiBzdHJva2Utd2lkdGg9IjEuNSIvPjxjaXJjbGUgY3g9IjEyLjUiIGN5PSIxMi41IiByPSI0IiBmaWxsPSIjZmZmIi8+PC9zdmc+",
        25, 41);

    /// <summary>The map markers, with the name as the title and the address as the text of the popup.</summary>
    public static IReadOnlyList<MapMarker> Marcadores { get; } =
    [
        .. Puntos().Select((p, i) => new MapMarker($"punto-{i}", new LatLng(p.Lat, p.Lng))
        {
            Title = p.Nombre,
            Popup = $"{p.Calle}, {p.Localidad}",
            Data = p,
        }),
    ];

    // Around each city, at fixed distances: the map is the same on every visit.
    private static IEnumerable<Punto> Puntos()
    {
        var numero = 0;
        foreach (var ciudad in Ciudades())
        {
            for (var i = 0; i < ClientesPorCiudad; i++)
            {
                numero++;
                var angulo = (numero * 137) % 360 * Math.PI / 180;
                var distancia = 0.1 + (0.15 * i);
                yield return new Punto(
                    Math.Round(ciudad.Lat + (distancia * Math.Sin(angulo)), 4),
                    Math.Round(ciudad.Lng + (distancia * Math.Cos(angulo)), 4),
                    $"Demo {numero:000}",
                    $"{numero} Demo Street",
                    ciudad.Nombre);
            }
        }
    }

    private static Ciudad[] Ciudades() =>
    [
        new(40.417, -3.704, "Madrid"),
        new(41.387, 2.169, "Barcelona"),
        new(38.722, -9.139, "Lisbon"),
        new(48.857, 2.352, "Paris"),
        new(45.764, 4.836, "Lyon"),
        new(51.507, -0.128, "London"),
        new(53.350, -6.260, "Dublin"),
        new(55.953, -3.188, "Edinburgh"),
        new(50.850, 4.352, "Brussels"),
        new(52.368, 4.904, "Amsterdam"),
        new(52.520, 13.405, "Berlin"),
        new(48.137, 11.576, "Munich"),
        new(47.377, 8.542, "Zurich"),
        new(45.464, 9.190, "Milan"),
        new(41.903, 12.496, "Rome"),
        new(48.208, 16.374, "Vienna"),
        new(50.076, 14.438, "Prague"),
        new(52.230, 21.012, "Warsaw"),
        new(55.676, 12.568, "Copenhagen"),
        new(59.914, 10.752, "Oslo"),
        new(59.329, 18.069, "Stockholm"),
        new(60.170, 24.938, "Helsinki"),
        new(37.984, 23.728, "Athens"),
        new(33.573, -7.590, "Casablanca"),
        new(-1.292, 36.822, "Nairobi"),
        new(-33.925, 18.424, "Cape Town"),
        new(40.713, -74.006, "New York"),
        new(41.878, -87.630, "Chicago"),
        new(43.653, -79.383, "Toronto"),
        new(45.502, -73.567, "Montreal"),
        new(37.775, -122.419, "San Francisco"),
        new(19.433, -99.133, "Mexico City"),
        new(4.711, -74.072, "Bogota"),
        new(-12.046, -77.043, "Lima"),
        new(-33.449, -70.669, "Santiago"),
        new(-34.604, -58.382, "Buenos Aires"),
        new(-23.551, -46.633, "Sao Paulo"),
        new(35.676, 139.650, "Tokyo"),
        new(1.352, 103.820, "Singapore"),
        new(-33.869, 151.209, "Sydney"),
    ];
}
