using Phydelta.Ph4Blazor.Integrations.Calendar;

namespace Phydelta.Ph4Blazor.Tests.IntegrationCalendar;

// .NET ↔ ISO 8601 date conversion for FullCalendar (#36). Culture-independent: a culture with another
// date format is set to verify it.
public class CalendarDatesTests
{
    [Fact]
    public void Format_FullDay_DateOnly()
    {
        using var _ = new CulturaDePrueba("es-ES"); // dd/MM/yyyy: the culture must not affect it.
        Assert.Equal("2026-11-12", CalendarDates.Format(new DateTime(2026, 11, 12, 10, 30, 0), allDay: true));
        Assert.Equal("2026-02-03", CalendarDates.Format(new DateOnly(2026, 2, 3)));
    }

    [Fact]
    public void Format_WithTime_ClockWithoutZoneAndUtcWithZ()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Assert.Equal("2026-11-12T10:30:00", CalendarDates.Format(new DateTime(2026, 11, 12, 10, 30, 0), allDay: false));
        Assert.Equal("2026-11-12T10:30:00", CalendarDates.Format(new DateTime(2026, 11, 12, 10, 30, 0, DateTimeKind.Local), allDay: false));
        Assert.Equal("2026-11-12T09:30:00Z", CalendarDates.Format(new DateTime(2026, 11, 12, 9, 30, 0, DateTimeKind.Utc), allDay: false));
        Assert.Equal("2026-11-12T09:30:00.250", CalendarDates.Format(new DateTime(2026, 11, 12, 9, 30, 0, 250), allDay: false));
        Assert.Equal("08:30:00", CalendarDates.Format(new TimeOnly(8, 30)));
    }

    [Fact]
    public void Parse_Date_FullDayWithoutInstant()
    {
        var fecha = CalendarDates.Parse("2026-11-12");
        Assert.True(fecha.IsDateOnly);
        Assert.Equal(new DateTime(2026, 11, 12), fecha.Local);
        Assert.Equal(DateTimeKind.Unspecified, fecha.Local.Kind);
        Assert.Null(fecha.Offset);
    }

    [Theory]
    [InlineData("2026-11-12T10:00:00+01:00", 10, 9)]
    [InlineData("2026-11-12T10:00:00-05:00", 10, 15)]
    [InlineData("2026-11-12T10:00:00Z", 10, 10)]
    public void Parse_WithZone_ClockOfThatZoneAndInstant(string texto, int horaReloj, int horaUtc)
    {
        var fecha = CalendarDates.Parse(texto);
        Assert.False(fecha.IsDateOnly);
        Assert.Equal(new DateTime(2026, 11, 12, horaReloj, 0, 0), fecha.Local);
        Assert.Equal(DateTimeKind.Unspecified, fecha.Local.Kind);
        Assert.Equal(new DateTime(2026, 11, 12, horaUtc, 0, 0, DateTimeKind.Utc), fecha.Offset!.Value.UtcDateTime);
        Assert.Equal(DateTimeKind.Utc, fecha.As(DateTimeKind.Utc).Kind);
        Assert.Equal(horaUtc, fecha.As(DateTimeKind.Utc).Hour);
        Assert.Equal(horaReloj, fecha.As(DateTimeKind.Unspecified).Hour);
    }

    [Fact]
    public void Parse_WithoutZone_Clock()
    {
        var fecha = CalendarDates.Parse("2026-11-12T10:15:00");
        Assert.Equal(new DateTime(2026, 11, 12, 10, 15, 0), fecha.Local);
        Assert.Null(fecha.Offset);
        Assert.Null(CalendarDates.ParseOptional(null));
        Assert.Null(CalendarDates.ParseOptional(""));
    }

    [Fact]
    public void Parse_NonIso_FormatException() => Assert.ThrowsAny<FormatException>(() => CalendarDates.Parse("12/11/2026"));

    [Fact]
    public void ForDays_ExclusiveEndAndLastDay()
    {
        var evento = CalendarEvent.ForDays("Expo", new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 18));
        Assert.True(evento.AllDay);
        Assert.Equal(new DateTime(2026, 11, 16), evento.Start);
        Assert.Equal(new DateTime(2026, 11, 19), evento.End);
        Assert.Equal(new DateOnly(2026, 11, 18), evento.LastDate);

        var unDia = CalendarEvent.ForDays("Uno", new DateOnly(2026, 11, 16));
        Assert.Null(unDia.End);
        Assert.Equal(unDia.StartDate, unDia.LastDate);
        Assert.Throws<ArgumentOutOfRangeException>(() => CalendarEvent.ForDays("Mal", new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 15)));
    }

    [Fact]
    public void Views_FullCalendarNamesRoundTrip()
    {
        foreach (var vista in Enum.GetValues<CalendarView>())
        {
            Assert.Equal(vista, CalendarViewExtensions.FromFullCalendarName(vista.ToFullCalendarName()));
        }

        Assert.Equal("dayGridMonth", CalendarView.Month.ToFullCalendarName());
        Assert.Equal("listYear", CalendarView.ListYear.ToFullCalendarName());
        Assert.Null(CalendarViewExtensions.FromFullCalendarName("multiMonthYear"));
    }
}
