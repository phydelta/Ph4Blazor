using System.Globalization;

namespace Phydelta.Ph4Blazor;

/// <summary>Sizes of files as they are shown ("820 B", "2.4 MB"), with binary multiples and the culture's numbers.</summary>
internal static class FileSizes
{
    private static readonly string[] Unidades = ["B", "KB", "MB", "GB", "TB", "PB"];

    public static string Format(long bytes, CultureInfo culture)
    {
        if (bytes < 1024)
        {
            return string.Format(culture, "{0} {1}", Math.Max(bytes, 0), Unidades[0]);
        }

        var valor = (double)bytes;
        var unidad = 0;
        while (valor >= 1024 && unidad < Unidades.Length - 1)
        {
            valor /= 1024;
            unidad++;
        }

        // Rounds as it is going to be displayed and, if it reaches 1024, moves up a unit (1 048 575 B is "1 MB", not "1024 KB").
        var redondeado = Math.Round(valor, valor < 10 ? 1 : 0, MidpointRounding.AwayFromZero);
        if (redondeado >= 1024 && unidad < Unidades.Length - 1)
        {
            redondeado = 1;
            unidad++;
        }

        return string.Format(culture, redondeado < 10 ? "{0:0.#} {1}" : "{0:0} {1}", redondeado, Unidades[unidad]);
    }
}
