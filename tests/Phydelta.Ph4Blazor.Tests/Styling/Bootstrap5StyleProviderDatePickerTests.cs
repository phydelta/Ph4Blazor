using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the date picker (#22). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of the other
// components.
public class Bootstrap5StyleProviderDatePickerTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void PickerClasses_AreOwnPlusBootstrap()
    {
        Assert.Equal("p4b-datepicker position-relative", _proveedor.DatePicker());
        Assert.Equal("btn p4b-datepicker-toggle position-absolute top-0 end-0 h-100 px-3 py-0 text-body-tertiary", _proveedor.DatePickerToggle());
        Assert.Equal("dropdown-menu p4b-datepicker-popup", _proveedor.DatePickerPopup());
        Assert.Equal("p4b-datepicker-inline", _proveedor.DatePickerInline());
        Assert.Equal("p4b-datepicker-time", _proveedor.DatePickerTime());
        Assert.Equal("p4b-datepicker-time-input", _proveedor.DatePickerTimeInput());
        Assert.Equal("p4b-datepicker-time-separator", _proveedor.DatePickerTimeSeparator());
        Assert.Equal("p4b-datepicker-meridiem", _proveedor.DatePickerMeridiem());
        Assert.Equal("p4b-datepicker-footer", _proveedor.DatePickerFooter());
        Assert.Equal("btn btn-link text-primary btn-sm", _proveedor.DatePickerFooterButton());
    }

    [Theory]
    [InlineData(Size.Medium, "form-control p4b-datepicker-input")]
    [InlineData(Size.Small, "form-control form-control-sm p4b-datepicker-input")]
    [InlineData(Size.Large, "form-control form-control-lg p4b-datepicker-input")]
    public void DatePickerInput_BySize_ThemeFieldWithSpotForButton(Size tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DatePickerInput(tamano));
    }

    [Fact]
    public void CalendarClasses_AreOwn()
    {
        Assert.Equal("p4b-calendar", _proveedor.DateCalendar());
        Assert.Equal("p4b-calendar p4b-calendar-inline", _proveedor.DateCalendar(inline: true));
        Assert.Equal("p4b-calendar-header", _proveedor.DateCalendarHeader());
        Assert.Equal("p4b-calendar-nav", _proveedor.DateCalendarNavButton());
        Assert.Equal("p4b-calendar-title", _proveedor.DateCalendarTitle());
        Assert.Equal("p4b-calendar-year", _proveedor.DateCalendarYear());
        Assert.Equal("p4b-calendar-grid", _proveedor.DateCalendarGrid());
        Assert.Equal("p4b-calendar-weekday", _proveedor.DateCalendarWeekday());
    }

    [Theory]
    [InlineData(DateCalendarDayState.None, "p4b-calendar-day")]
    [InlineData(DateCalendarDayState.Today, "p4b-calendar-day p4b-calendar-day-today")]
    [InlineData(DateCalendarDayState.Selected | DateCalendarDayState.RangeStart, "p4b-calendar-day p4b-calendar-day-selected p4b-calendar-day-range-start")]
    [InlineData(DateCalendarDayState.RangeEnd, "p4b-calendar-day p4b-calendar-day-range-end")]
    [InlineData(DateCalendarDayState.InRange | DateCalendarDayState.Weekend, "p4b-calendar-day p4b-calendar-day-in-range p4b-calendar-day-weekend")]
    [InlineData(DateCalendarDayState.OutsideMonth | DateCalendarDayState.Disabled, "p4b-calendar-day p4b-calendar-day-outside p4b-calendar-day-disabled")]
    public void DateCalendarDay_ByState_OneClassPerState(DateCalendarDayState estado, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DateCalendarDay(estado));
    }

    [Fact]
    public void Phoenix_SameClasses_WithThemeLinkButton()
    {
        Assert.Equal(_proveedor.DatePicker(), _phoenix.DatePicker());
        Assert.Equal(_proveedor.DatePickerPopup(), _phoenix.DatePickerPopup());
        Assert.Equal(_proveedor.DateCalendarDay(DateCalendarDayState.Today), _phoenix.DateCalendarDay(DateCalendarDayState.Today));
        Assert.Equal("btn btn-link text-primary btn-sm", _phoenix.DatePickerFooterButton());
    }
}
