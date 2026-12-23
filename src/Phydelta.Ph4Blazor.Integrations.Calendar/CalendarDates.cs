using System.Globalization;

namespace Phydelta.Ph4Blazor.Integrations.Calendar;

/// <summary>
/// Date or time received from FullCalendar (ISO 8601): the wall-clock time (<see cref="Local"/>), the instant if FullCalendar
/// gave the time zone (<see cref="Offset"/>), and whether it was only a date (<see cref="IsDateOnly"/>).
/// </summary>
internal readonly record struct CalendarDate(DateTime Local, DateTimeOffset? Offset, bool IsDateOnly)
{
    /// <summary>
    /// Value for an event whose <see cref="CalendarEvent.Start"/> had the given <see cref="DateTimeKind"/>: the instant in
    /// UTC if it was <see cref="DateTimeKind.Utc"/> (and there is a time zone), otherwise the wall-clock time.
    /// </summary>
    public DateTime As(DateTimeKind kind) =>
        kind == DateTimeKind.Utc && Offset is { } instante && !IsDateOnly ? instante.UtcDateTime : Local;
}

/// <summary>
/// Date conversion between .NET and FullCalendar (ISO 8601, invariant culture). See the rules in
/// <see cref="CalendarEvent"/>.
/// </summary>
internal static class CalendarDates
{
    /// <summary>
    /// Date of an event for FullCalendar: <c>yyyy-MM-dd</c> if it is an all-day event; otherwise <c>yyyy-MM-ddTHH:mm:ss</c>
    /// (with <c>.fff</c> if there are milliseconds) and a final <c>Z</c> if it is <see cref="DateTimeKind.Utc"/>.
    /// </summary>
    public static string Format(DateTime value, bool allDay)
    {
        if (allDay)
        {
            return value.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture);
        }

        var formato = value.Millisecond == 0 ? "yyyy'-'MM'-'dd'T'HH':'mm':'ss" : "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff";
        var texto = value.ToString(formato, CultureInfo.InvariantCulture);
        return value.Kind == DateTimeKind.Utc ? texto + "Z" : texto;
    }

    /// <summary>Date only: <c>yyyy-MM-dd</c>.</summary>
    public static string Format(DateOnly value) => value.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture);

    /// <summary>Time: <c>HH:mm:ss</c> (the <c>slotMinTime</c>/<c>slotMaxTime</c> of FullCalendar).</summary>
    public static string Format(TimeOnly value) => value.ToString("HH':'mm':'ss", CultureInfo.InvariantCulture);

    /// <summary>
    /// Reads a date from FullCalendar: <c>2026-11-12</c> (all-day), <c>2026-11-12T10:00:00+01:00</c> or <c>…Z</c> (with time
    /// zone: the wall-clock time in that zone and the instant), or <c>2026-11-12T10:00:00</c> (wall-clock time without zone).
    /// </summary>
    /// <exception cref="FormatException">If it is not ISO 8601.</exception>
    public static CalendarDate Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var texto = value.Trim();
        if (texto.Length == 10)
        {
            var fecha = DateOnly.ParseExact(texto, "yyyy'-'MM'-'dd", CultureInfo.InvariantCulture);
            return new CalendarDate(fecha.ToDateTime(TimeOnly.MinValue), null, IsDateOnly: true);
        }

        if (TieneZona(texto))
        {
            var instante = DateTimeOffset.Parse(texto, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            return new CalendarDate(DateTime.SpecifyKind(instante.DateTime, DateTimeKind.Unspecified), instante, IsDateOnly: false);
        }

        var reloj = DateTime.Parse(texto, CultureInfo.InvariantCulture, DateTimeStyles.None);
        return new CalendarDate(DateTime.SpecifyKind(reloj, DateTimeKind.Unspecified), null, IsDateOnly: false);
    }

    /// <summary><see cref="Parse(string)"/> of an optional value.</summary>
    public static CalendarDate? ParseOptional(string? value) => string.IsNullOrEmpty(value) ? null : Parse(value);

    // Zone at the end of the time part: Z, +hh:mm, -hh:mm (or without the colon).
    private static bool TieneZona(string texto)
    {
        var t = texto.IndexOf('T', StringComparison.Ordinal);
        if (t < 0)
        {
            return false;
        }

        var hora = texto.AsSpan(t + 1);
        return hora.EndsWith("Z", StringComparison.OrdinalIgnoreCase) || hora.IndexOfAny('+', '-') >= 0;
    }
}
