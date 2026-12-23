using System.Globalization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Conversion of the <see cref="DatePicker{TValue}"/> types without reflection (trimmable and AOT): <see cref="DateOnly"/>,
/// <see cref="DateTime"/>, <see cref="DateTimeOffset"/>, <see cref="TimeOnly"/>, and their nullable versions. Everything
/// goes through a "wall-clock" <see cref="DateTime"/> (local date and time, without a zone).
/// </summary>
internal static class DateValue<TValue>
{
    private static readonly Type Underlying = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

    /// <summary>Whether <typeparamref name="TValue"/> is nullable (allows the field to be empty).</summary>
    public static bool IsNullable { get; } = Nullable.GetUnderlyingType(typeof(TValue)) is not null;

    /// <summary>Whether the type is supported.</summary>
    public static bool IsSupported { get; } =
        Underlying == typeof(DateOnly) || Underlying == typeof(DateTime) || Underlying == typeof(DateTimeOffset)
        || Underlying == typeof(TimeOnly);

    /// <summary>Whether the type only stores the time (<see cref="TimeOnly"/>).</summary>
    public static bool IsTimeOnly { get; } = Underlying == typeof(TimeOnly);

    /// <summary>Whether the type only stores the date (<see cref="DateOnly"/>).</summary>
    public static bool IsDateOnly { get; } = Underlying == typeof(DateOnly);

    /// <summary>Throws if <typeparamref name="TValue"/> is not supported.</summary>
    public static void EnsureSupported(string component)
    {
        if (!IsSupported)
        {
            throw new InvalidOperationException(
                $"{component} does not support the type {typeof(TValue)}: use DateOnly, DateTime, DateTimeOffset or TimeOnly (or their nullable forms).");
        }
    }

    /// <summary>Wall-clock date and time of the value, or <see langword="null"/>. A <see cref="TimeOnly"/> is on 1/1/0001.</summary>
    public static DateTime? ToDateTime(TValue? value) => value switch
    {
        null => null,
        DateOnly d => d.ToDateTime(TimeOnly.MinValue),
        DateTime dt => dt,
        DateTimeOffset dto => dto.DateTime,
        TimeOnly t => DateTime.MinValue.Add(t.ToTimeSpan()),
        _ => null,
    };

    /// <summary>
    /// Value from a wall-clock date and time. For <see cref="DateTimeOffset"/>, with the offset of
    /// <paramref name="previous"/> or, if there is none, that of <paramref name="zone"/> on that date.
    /// </summary>
    public static TValue FromDateTime(DateTime value, TValue? previous, TimeZoneInfo zone)
    {
        object resultado;
        if (Underlying == typeof(DateOnly))
        {
            resultado = DateOnly.FromDateTime(value);
        }
        else if (Underlying == typeof(TimeOnly))
        {
            resultado = TimeOnly.FromDateTime(value);
        }
        else if (Underlying == typeof(DateTimeOffset))
        {
            var reloj = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
            var desplazamiento = previous is DateTimeOffset anterior ? anterior.Offset : zone.GetUtcOffset(reloj);
            resultado = new DateTimeOffset(reloj, desplazamiento);
        }
        else
        {
            var tipo = previous is DateTime anterior ? anterior.Kind : DateTimeKind.Unspecified;
            resultado = DateTime.SpecifyKind(value, tipo);
        }

        return (TValue)resultado;
    }

    /// <summary>
    /// Text for the <c>value</c> attribute of a native control (<c>date</c>, <c>datetime-local</c>, or <c>time</c>), with
    /// the invariant culture; <see langword="null"/> if there is no value.
    /// </summary>
    public static string? FormatNative(DateTime? value, DatePickerMode mode) => value is not { } v
        ? null
        : mode switch
        {
            DatePickerMode.DateTime => v.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
            DatePickerMode.Time => v.ToString("HH:mm", CultureInfo.InvariantCulture),
            _ => v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
}
