using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor.Integrations.Calendar;

/// <summary>View of an <see cref="EventCalendar"/> (the FullCalendar views it supports).</summary>
public enum CalendarView
{
    /// <summary>Month grid (<c>dayGridMonth</c>).</summary>
    Month,

    /// <summary>Week with time slots (<c>timeGridWeek</c>).</summary>
    Week,

    /// <summary>Day with time slots (<c>timeGridDay</c>).</summary>
    Day,

    /// <summary>Agenda of the week (<c>listWeek</c>).</summary>
    List,

    /// <summary>Agenda of the month (<c>listMonth</c>).</summary>
    ListMonth,

    /// <summary>Agenda of the year (<c>listYear</c>).</summary>
    ListYear,
}

/// <summary>Conversions of <see cref="CalendarView"/>.</summary>
internal static class CalendarViewExtensions
{
    /// <summary>View name in FullCalendar: <c>dayGridMonth</c>, <c>timeGridWeek</c>…</summary>
    public static string ToFullCalendarName(this CalendarView view) => view switch
    {
        CalendarView.Month => "dayGridMonth",
        CalendarView.Week => "timeGridWeek",
        CalendarView.Day => "timeGridDay",
        CalendarView.List => "listWeek",
        CalendarView.ListMonth => "listMonth",
        CalendarView.ListYear => "listYear",
        _ => throw new ArgumentOutOfRangeException(nameof(view), view, null),
    };

    /// <summary>
    /// View from a FullCalendar name (<see cref="ToFullCalendarName"/>), or <see langword="null"/> if it is not one of the
    /// ones in <see cref="CalendarView"/>.
    /// </summary>
    public static CalendarView? FromFullCalendarName(string? name) => name switch
    {
        "dayGridMonth" => CalendarView.Month,
        "timeGridWeek" => CalendarView.Week,
        "timeGridDay" => CalendarView.Day,
        "listWeek" => CalendarView.List,
        "listMonth" => CalendarView.ListMonth,
        "listYear" => CalendarView.ListYear,
        _ => null,
    };

    /// <summary>Key of the view's text in <see cref="Ph4TextKeys"/> (toolbar buttons).</summary>
    internal static string TextKey(this CalendarView view) => view switch
    {
        CalendarView.Month => Ph4TextKeys.CalendarViewMonth,
        CalendarView.Week => Ph4TextKeys.CalendarViewWeek,
        CalendarView.Day => Ph4TextKeys.CalendarViewDay,
        CalendarView.List => Ph4TextKeys.CalendarViewList,
        CalendarView.ListMonth => Ph4TextKeys.CalendarViewListMonth,
        CalendarView.ListYear => Ph4TextKeys.CalendarViewListYear,
        _ => throw new ArgumentOutOfRangeException(nameof(view), view, null),
    };
}
