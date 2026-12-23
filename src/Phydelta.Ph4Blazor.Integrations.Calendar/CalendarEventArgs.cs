namespace Phydelta.Ph4Blazor.Integrations.Calendar;

/// <summary>
/// Request for events from <see cref="EventCalendar.EventsProvider"/>: the visible range (start included, end excluded)
/// and a token that is canceled if the user changes period before the events arrive or if the calendar is destroyed.
/// </summary>
/// <param name="Start">First visible instant (wall-clock time of the calendar; midnight in day views).</param>
/// <param name="End">Exclusive end of the visible range.</param>
/// <param name="CancellationToken">Canceled if the request is no longer needed.</param>
public readonly record struct CalendarEventsRequest(DateTime Start, DateTime End, CancellationToken CancellationToken)
{
    /// <summary>First visible day.</summary>
    public DateOnly StartDate => DateOnly.FromDateTime(Start);

    /// <summary>Day after the last visible one (exclusive).</summary>
    public DateOnly EndDate => DateOnly.FromDateTime(End);
}

/// <summary>Click (or Enter) on an event: <see cref="EventCalendar.OnEventClick"/>.</summary>
public sealed class CalendarEventClickEventArgs : EventArgs
{
    internal CalendarEventClickEventArgs(CalendarEvent calendarEvent) => Event = calendarEvent;

    /// <summary>The event clicked (the same instance passed to the calendar).</summary>
    public CalendarEvent Event { get; }
}

/// <summary>Click on a day or on an empty time slot: <see cref="EventCalendar.OnDateClick"/>.</summary>
public sealed class CalendarDateClickEventArgs : EventArgs
{
    internal CalendarDateClickEventArgs(DateTime date, DateTimeOffset? dateOffset, bool allDay, CalendarView? view)
    {
        Date = date;
        DateOffset = dateOffset;
        AllDay = allDay;
        View = view;
    }

    /// <summary>Date (midnight if <see cref="AllDay"/>) or wall-clock time of the clicked slot.</summary>
    public DateTime Date { get; }

    /// <summary>The same instant in the browser's time zone, or <see langword="null"/> if it is an all-day date.</summary>
    public DateTimeOffset? DateOffset { get; }

    /// <summary>Whether a day was clicked (month view or the "all day" row) instead of a time slot.</summary>
    public bool AllDay { get; }

    /// <summary>View in which the click happened.</summary>
    public CalendarView? View { get; }

    /// <summary>Clicked date.</summary>
    public DateOnly DateOnly => DateOnly.FromDateTime(Date);
}

/// <summary>Selection of a day or range with the mouse or finger: <see cref="EventCalendar.OnSelect"/>.</summary>
public sealed class CalendarSelectEventArgs : EventArgs
{
    internal CalendarSelectEventArgs(DateTime start, DateTime end, bool allDay, DateTimeOffset? startOffset, DateTimeOffset? endOffset)
    {
        Start = start;
        End = end;
        AllDay = allDay;
        StartOffset = startOffset;
        EndOffset = endOffset;
    }

    /// <summary>Start (wall-clock time; midnight if <see cref="AllDay"/>).</summary>
    public DateTime Start { get; }

    /// <summary>End <b>exclusive</b>: with <see cref="AllDay"/>, the day after the last selected one.</summary>
    public DateTime End { get; }

    /// <summary>Whether whole days were selected.</summary>
    public bool AllDay { get; }

    /// <summary>Start in the browser's time zone, or <see langword="null"/> if they are all-day dates.</summary>
    public DateTimeOffset? StartOffset { get; }

    /// <summary>End in the browser's time zone, or <see langword="null"/> if they are all-day dates.</summary>
    public DateTimeOffset? EndOffset { get; }

    /// <summary>First selected day.</summary>
    public DateOnly FirstDay => DateOnly.FromDateTime(Start);

    /// <summary>Last selected day (included).</summary>
    public DateOnly LastDay => AllDay && DateOnly.FromDateTime(End).AddDays(-1) is var ultimo && ultimo >= FirstDay
        ? ultimo
        : DateOnly.FromDateTime(End);
}

/// <summary>Type of change of an event made with the mouse or finger.</summary>
public enum CalendarEventChangeKind
{
    /// <summary>Dragged to another day or time.</summary>
    Drop,

    /// <summary>Its duration was changed by pulling the edge.</summary>
    Resize,
}

/// <summary>
/// Dragged or resized event: <see cref="EventCalendar.OnEventDrop"/> and <see cref="EventCalendar.OnEventResize"/>.
/// Set <see cref="Cancel"/> to <see langword="true"/> to undo it.
/// </summary>
/// <remarks>
/// The dates follow the event's rules (<see cref="CalendarEvent"/>): wall-clock times, or UTC instants if
/// <see cref="CalendarEvent.Start"/> was UTC. If not canceled, the calendar copies them to <see cref="Event"/> after
/// calling the handler.
/// </remarks>
public sealed class CalendarEventChangeEventArgs : EventArgs
{
    internal CalendarEventChangeEventArgs(CalendarEvent calendarEvent, CalendarEventChangeKind kind, DateTime start, DateTime? end,
        bool allDay, DateTime oldStart, DateTime? oldEnd, bool oldAllDay)
    {
        Event = calendarEvent;
        Kind = kind;
        Start = start;
        End = end;
        AllDay = allDay;
        OldStart = oldStart;
        OldEnd = oldEnd;
        OldAllDay = oldAllDay;
    }

    /// <summary>The event (still with the dates from before the change).</summary>
    public CalendarEvent Event { get; }

    /// <summary>Drag or duration change.</summary>
    public CalendarEventChangeKind Kind { get; }

    /// <summary>New start.</summary>
    public DateTime Start { get; }

    /// <summary>New exclusive end, or <see langword="null"/> if there is none.</summary>
    public DateTime? End { get; }

    /// <summary>Whether it is now an all-day event (it can be dragged between the "all day" row and the hours).</summary>
    public bool AllDay { get; }

    /// <summary>Previous start.</summary>
    public DateTime OldStart { get; }

    /// <summary>Previous end.</summary>
    public DateTime? OldEnd { get; }

    /// <summary>Whether it was an all-day event before.</summary>
    public bool OldAllDay { get; }

    /// <summary>Set it to <see langword="true"/> to undo the change (the event goes back to its place).</summary>
    public bool Cancel { get; set; }
}

/// <summary>Change of period or view: <see cref="EventCalendar.OnDatesSet"/>.</summary>
public sealed class CalendarDatesSetEventArgs : EventArgs
{
    internal CalendarDatesSetEventArgs(CalendarView? view, string title, DateTime start, DateTime end, DateOnly currentStart,
        DateOnly currentEnd)
    {
        View = view;
        Title = title;
        Start = start;
        End = end;
        CurrentStart = currentStart;
        CurrentEnd = currentEnd;
    }

    /// <summary>Current view (<see langword="null"/> if it changed to a view that is not in <see cref="CalendarView"/>).</summary>
    public CalendarView? View { get; }

    /// <summary>Calendar title for the period, in the calendar's language (e.g. "November 2026" (es: "noviembre de 2026"), "10 – 16 Nov 2026" (es: "10 – 16 nov 2026")).</summary>
    public string Title { get; }

    /// <summary>First visible instant (in the month, includes days from neighboring months).</summary>
    public DateTime Start { get; }

    /// <summary>Exclusive end of what is visible.</summary>
    public DateTime End { get; }

    /// <summary>First day of the period (day 1 in the month view).</summary>
    public DateOnly CurrentStart { get; }

    /// <summary>Day after the last day of the period (exclusive).</summary>
    public DateOnly CurrentEnd { get; }
}
