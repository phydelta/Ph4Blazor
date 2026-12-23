using System.Globalization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Conversion of the numeric types of <see cref="InputQuantity{TValue}"/> and <see cref="FormRange{TValue}"/> without
/// reflection (trimmable and AOT): <see cref="int"/>, <see cref="long"/>, <see cref="short"/>, <see cref="float"/>,
/// <see cref="double"/>, <see cref="decimal"/>, and their nullable versions, with the invariant culture (that of the
/// <c>&lt;input type="number"&gt;</c> and <c>type="range"</c>).
/// </summary>
internal static class NumericValue<TValue>
{
    // Above it, the conversion from float/double to decimal overflows.
    private const double DecimalLimit = 7.9e28;

    private static readonly Type Underlying = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

    /// <summary>Whether <typeparamref name="TValue"/> is nullable (allows the field to be empty).</summary>
    public static bool IsNullable { get; } = Nullable.GetUnderlyingType(typeof(TValue)) is not null;

    /// <summary>Whether the type is supported.</summary>
    public static bool IsSupported { get; } =
        Underlying == typeof(int) || Underlying == typeof(long) || Underlying == typeof(short)
        || Underlying == typeof(float) || Underlying == typeof(double) || Underlying == typeof(decimal);

    /// <summary>Whether the type is an integer (so as not to accept decimals when typing).</summary>
    public static bool IsInteger { get; } = Underlying == typeof(int) || Underlying == typeof(long) || Underlying == typeof(short);

    /// <summary>Throws if <typeparamref name="TValue"/> is not supported.</summary>
    public static void EnsureSupported(string component)
    {
        if (!IsSupported)
        {
            throw new InvalidOperationException(
                $"{component} does not support the type {typeof(TValue)}: use int, long, short, float, double or decimal (or their nullable forms).");
        }
    }

    /// <summary>Text of the value with the invariant culture (that of the <c>value</c> attribute), or <see langword="null"/>.</summary>
    public static string? Format(TValue? value) => value switch
    {
        null => null,
        float f => f.ToString("r", CultureInfo.InvariantCulture),
        double d => d.ToString("r", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString(),
    };

    /// <summary>Converts the control's text; empty is <see langword="default"/> (valid only if the type is nullable).</summary>
    public static bool TryParse(string? text, out TValue? result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return IsNullable;
        }

        const NumberStyles Estilo = NumberStyles.Float;
        var cultura = CultureInfo.InvariantCulture;
        object? valor = null;
        if (Underlying == typeof(int) && int.TryParse(text, NumberStyles.Integer, cultura, out var i))
        {
            valor = i;
        }
        else if (Underlying == typeof(long) && long.TryParse(text, NumberStyles.Integer, cultura, out var l))
        {
            valor = l;
        }
        else if (Underlying == typeof(short) && short.TryParse(text, NumberStyles.Integer, cultura, out var s))
        {
            valor = s;
        }
        else if (Underlying == typeof(float) && float.TryParse(text, Estilo, cultura, out var f))
        {
            valor = f;
        }
        else if (Underlying == typeof(double) && double.TryParse(text, Estilo, cultura, out var d))
        {
            valor = d;
        }
        else if (Underlying == typeof(decimal) && decimal.TryParse(text, Estilo, cultura, out var m))
        {
            valor = m;
        }

        if (valor is null)
        {
            return false;
        }

        result = (TValue)valor;
        return true;
    }

    /// <summary>The value as a <see cref="decimal"/> (to add, subtract, and compare), or <see langword="null"/>.</summary>
    public static decimal? ToDecimal(TValue? value) => value switch
    {
        null => null,
        int i => i,
        long l => l,
        short s => s,
        float f => float.IsFinite(f) && Math.Abs(f) < DecimalLimit ? (decimal)f : null,
        double d => double.IsFinite(d) && Math.Abs(d) < DecimalLimit ? (decimal)d : null,
        decimal m => m,
        _ => null,
    };

    /// <summary>A <see cref="decimal"/> as <typeparamref name="TValue"/> (rounded if the type is an integer and clamped to its range).</summary>
    public static TValue FromDecimal(decimal value)
    {
        object valor = Underlying == typeof(int) ? (int)Math.Clamp(Math.Round(value), int.MinValue, int.MaxValue)
            : Underlying == typeof(long) ? (long)Math.Clamp(Math.Round(value), long.MinValue, long.MaxValue)
            : Underlying == typeof(short) ? (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue)
            : Underlying == typeof(float) ? (float)value
            : Underlying == typeof(double) ? (double)value
            : value;
        return (TValue)valor;
    }
}
