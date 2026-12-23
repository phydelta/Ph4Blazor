using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// Classes of the date picker (#22): the p4b-date-* ones come from the shared layer ph4blazor-compat.css, which goes into the
// compiled sheet phoenix.css. Kept apart from the main file.
public partial class PhoenixThemeResourcesTests
{
    [Fact]
    public void CompiledSheet_DatePickerClasses_AreDefined()
    {
        var p = new PhoenixStyleProvider();
        var propias = new[]
            {
                p.DatePicker(), p.DatePickerInput(), p.DatePickerToggle(), p.DatePickerPopup(), p.DatePickerInline(),
                p.DatePickerTime(), p.DatePickerTimeInput(), p.DatePickerTimeSeparator(), p.DatePickerMeridiem(), p.DatePickerFooter(),
                p.DateCalendar(inline: true), p.DateCalendarHeader(), p.DateCalendarNavButton(), p.DateCalendarTitle(),
                p.DateCalendarYear(), p.DateCalendarGrid(), p.DateCalendarWeekday(),
                p.DateCalendarDay(DateCalendarDayState.Today | DateCalendarDayState.Selected | DateCalendarDayState.RangeStart
                    | DateCalendarDayState.RangeEnd | DateCalendarDayState.InRange | DateCalendarDayState.OutsideMonth
                    | DateCalendarDayState.Weekend | DateCalendarDayState.Disabled),
            }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct()
            .ToArray();
        var definidas = DefinidasEnLaHojaCompilada();

        var sinReglas = propias.Where(c => !definidas.Contains(c)).ToArray();

        Assert.Equal(27, propias.Length);
        Assert.Empty(sinReglas);
    }
}
