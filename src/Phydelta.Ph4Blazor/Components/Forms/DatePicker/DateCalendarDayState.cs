namespace Phydelta.Ph4Blazor;

/// <summary>
/// State of a day in <see cref="DateCalendar"/>, for its classes
/// (<see cref="Styling.IStyleProvider.DateCalendarDay(DateCalendarDayState)"/>). They combine: a day can be today,
/// a weekend, and chosen at the same time.
/// </summary>
[Flags]
public enum DateCalendarDayState
{
    /// <summary>Normal day of the month shown.</summary>
    None = 0,

    /// <summary>Today (according to the registered <see cref="TimeProvider"/>).</summary>
    Today = 1,

    /// <summary>Chosen date (or end of a range).</summary>
    Selected = 2,

    /// <summary>First day of a range.</summary>
    RangeStart = 4,

    /// <summary>Last day of a range.</summary>
    RangeEnd = 8,

    /// <summary>Day between the ends of a range.</summary>
    InRange = 16,

    /// <summary>Day of the previous or next month that completes the weeks.</summary>
    OutsideMonth = 32,

    /// <summary>Saturday or Sunday.</summary>
    Weekend = 64,

    /// <summary>Cannot be chosen: outside <c>Min</c>/<c>Max</c> or disabled.</summary>
    Disabled = 128,
}
