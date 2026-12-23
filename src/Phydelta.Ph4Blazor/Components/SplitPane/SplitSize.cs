using System.Globalization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Size of a <see cref="SplitPane"/> panel in pixels (<c>"240px"</c>) or as a percentage of the available space
/// (<c>"30%"</c>; a number without a unit is also a percentage).
/// </summary>
internal readonly record struct SplitSize(double Value, bool IsPixels)
{
    /// <summary>
    /// Reads <c>"240px"</c>, <c>"30%"</c>, or <c>"30"</c>. Returns <see langword="null"/> if <paramref name="text"/> is
    /// empty, and throws <see cref="FormatException"/> if it is not a valid size (negative, or with another unit).
    /// </summary>
    public static SplitSize? Parse(string? text, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var valor = text.Trim();
        var pixeles = valor.EndsWith("px", StringComparison.OrdinalIgnoreCase);
        if (pixeles)
        {
            valor = valor[..^2];
        }
        else if (valor.EndsWith('%'))
        {
            valor = valor[..^1];
        }

        if (!double.TryParse(valor.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var numero)
            || numero < 0 || double.IsInfinity(numero) || double.IsNaN(numero))
        {
            throw new FormatException(
                $"'{text}' is not a valid size for {parameterName}: use pixels (\"240px\") or a percentage (\"30%\").");
        }

        return new SplitSize(pixeles ? numero : Math.Min(numero, 100), pixeles);
    }

    /// <summary>
    /// The percentage size of <paramref name="available"/> pixels, or <see langword="null"/> if it is in pixels and
    /// the available space is not yet known (without JavaScript).
    /// </summary>
    public double? ToPercent(double available) =>
        !IsPixels ? Value : available > 0 ? Math.Min(100, Value / available * 100) : null;
}
