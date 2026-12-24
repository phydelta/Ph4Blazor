using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the date picker classes (#22). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_DatePickerClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDelSelectorDeFechas(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_DatePicker_OwnSectionWithFlatpickrLook()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("DatePicker (#22)", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-datepicker-popup {", compat, StringComparison.Ordinal);
        Assert.Contains("width: 322px;", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-calendar-day-today { color: var(--p4b-theme-primary-contrast, var(--bs-white)); background-color: var(--bs-primary) !important;", compat, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDelSelectorDeFechas(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.DatePicker(), p.DatePickerToggle(), p.DatePickerPopup(), p.DatePickerInline(), p.DatePickerTime(),
            p.DatePickerTimeInput(), p.DatePickerTimeSeparator(), p.DatePickerMeridiem(), p.DatePickerFooter(),
            p.DatePickerFooterButton(), p.DateCalendar(), p.DateCalendar(inline: true), p.DateCalendarHeader(),
            p.DateCalendarNavButton(), p.DateCalendarTitle(), p.DateCalendarYear(), p.DateCalendarGrid(), p.DateCalendarWeekday(),
            p.DateCalendarDay(DateCalendarDayState.Today | DateCalendarDayState.Selected | DateCalendarDayState.RangeStart
                | DateCalendarDayState.RangeEnd | DateCalendarDayState.InRange | DateCalendarDayState.OutsideMonth
                | DateCalendarDayState.Weekend | DateCalendarDayState.Disabled),
        };

        foreach (var tamano in new[] { Size.Small, Size.Medium, Size.Large })
        {
            cadenas.Add(p.DatePickerInput(tamano));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
