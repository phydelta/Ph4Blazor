namespace Phydelta.Ph4Blazor.Integrations.Calendar;

/// <summary>
/// Event of an <see cref="EventCalendar"/>. You can inherit it to add your own data (description, place…), or use
/// <see cref="Data"/>.
/// </summary>
/// <remarks>
/// <para><b>Dates</b> (sent to FullCalendar in ISO 8601):</para>
/// <list type="bullet">
/// <item>With <see cref="AllDay"/>, only the date counts (<c>2026-11-12</c>) and <see cref="End"/> is the day
/// <b>after</b> the last one (exclusive, as in FullCalendar and iCalendar): an event from the 12th to the 14th has
/// <c>End</c> = 15. <see cref="ForDays(string, DateOnly, DateOnly?)"/> calculates it from the last day.</item>
/// <item>Without <see cref="AllDay"/>, a <see cref="DateTime"/> with <see cref="DateTimeKind.Unspecified"/> or
/// <see cref="DateTimeKind.Local"/> is a wall-clock time and is rendered as is (<c>2026-11-12T10:00:00</c>, no zone); one
/// with <see cref="DateTimeKind.Utc"/> is an instant (<c>…Z</c>) and FullCalendar converts it to the browser's time. For a
/// <see cref="DateTimeOffset"/>, use its <see cref="DateTimeOffset.UtcDateTime"/> (instant) or its
/// <see cref="DateTimeOffset.DateTime"/> (wall-clock time).</item>
/// <item>When dragging or resizing, the calendar updates <see cref="Start"/>, <see cref="End"/> and <see cref="AllDay"/>
/// with the same rules (if <see cref="Start"/> was UTC, the new dates are too), unless the handler cancels the
/// change.</item>
/// </list>
/// </remarks>
public class CalendarEvent
{
    /// <summary>Own identifier (the event's <c>id</c> in FullCalendar). Optional.</summary>
    public string? Id { get; set; }

    /// <summary>Event title.</summary>
    public string Title { get; set; } = "";

    /// <summary>Start (see the date rules in the class description).</summary>
    public DateTime Start { get; set; }

    /// <summary>
    /// End, exclusive, or <see langword="null"/> if there is none (FullCalendar gives it the default duration: one hour, or
    /// one day if it is all-day).
    /// </summary>
    public DateTime? End { get; set; }

    /// <summary>All-day event: only the dates of <see cref="Start"/> and <see cref="End"/> count.</summary>
    public bool AllDay { get; set; }

    /// <summary>
    /// Event color (the dot and the text, with <c>IStyleProvider.CalendarEvent</c>), or <see langword="null"/> for the
    /// theme's primary color.
    /// </summary>
    public Color? Color { get; set; }

    /// <summary>Additional CSS classes for the event (added to the theme's).</summary>
    public string? CssClass { get; set; }

    /// <summary>
    /// Event link: without <see cref="EventCalendar.OnEventClick"/>, clicking navigates to it; with it, clicking calls the
    /// handler and does not navigate.
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// Whether this event can be dragged and resized, or <see langword="null"/> to follow <see cref="EventCalendar.Editable"/>.
    /// </summary>
    public bool? Editable { get; set; }

    /// <summary>Application's own data (not sent to the browser).</summary>
    public object? Data { get; set; }

    /// <summary>First day of the event (date of <see cref="Start"/>).</summary>
    public DateOnly StartDate => DateOnly.FromDateTime(Start);

    /// <summary>
    /// Last day of the event: for an all-day one, the day before <see cref="End"/> (or <see cref="StartDate"/> if it has no
    /// end); for one with a time, the date of <see cref="End"/> (or of <see cref="Start"/>).
    /// </summary>
    public DateOnly LastDate
    {
        get
        {
            if (End is not { } fin)
            {
                return StartDate;
            }

            var ultimo = AllDay ? DateOnly.FromDateTime(fin).AddDays(-1) : DateOnly.FromDateTime(fin);
            return ultimo > StartDate ? ultimo : StartDate;
        }
    }

    /// <summary>
    /// All-day event from day <paramref name="firstDay"/> to <paramref name="lastDay"/>, both included (calculates the
    /// exclusive <see cref="End"/>).
    /// </summary>
    /// <param name="title">Title.</param>
    /// <param name="firstDay">First day.</param>
    /// <param name="lastDay">Last day (included), or <see langword="null"/> for a single-day event.</param>
    public static CalendarEvent ForDays(string title, DateOnly firstDay, DateOnly? lastDay = null)
    {
        if (lastDay is { } ultimo && ultimo < firstDay)
        {
            throw new ArgumentOutOfRangeException(nameof(lastDay), lastDay, "The last day cannot be before the first one.");
        }

        return new CalendarEvent
        {
            Title = title,
            Start = firstDay.ToDateTime(TimeOnly.MinValue),
            End = lastDay is { } fin && fin > firstDay ? fin.AddDays(1).ToDateTime(TimeOnly.MinValue) : null,
            AllDay = true,
        };
    }
}
