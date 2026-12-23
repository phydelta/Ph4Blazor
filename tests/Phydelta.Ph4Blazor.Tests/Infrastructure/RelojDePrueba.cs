namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// <see cref="TimeProvider"/> stopped at an instant and with the local time zone fixed (UTC by default), so that "today" does not
/// depend on the date or the machine's time zone (#22: date picker).
/// </summary>
public sealed class RelojDePrueba(DateTimeOffset ahora, TimeZoneInfo? zona = null) : TimeProvider
{
    /// <summary>Wednesday 11 November 2026, 10:30 UTC.</summary>
    public static DateTimeOffset Instante { get; } = new(2026, 11, 11, 10, 30, 0, TimeSpan.Zero);

    /// <summary>Clock stopped at <see cref="Instante"/>, in UTC.</summary>
    public RelojDePrueba() : this(Instante)
    {
    }

    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => ahora;

    /// <inheritdoc />
    public override TimeZoneInfo LocalTimeZone => zona ?? TimeZoneInfo.Utc;
}
