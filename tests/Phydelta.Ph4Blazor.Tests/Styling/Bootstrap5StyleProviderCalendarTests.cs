using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the calendar (#36): IStyleProvider.Calendar* in the Bootstrap provider.
public class Bootstrap5StyleProviderCalendarTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();

    [Fact]
    public void Calendar_ByDefault_ReturnsContainerAndToolbarClasses()
    {
        Assert.Equal("p4b-calendar", _bootstrap.Calendar());
        Assert.Equal("p4b-calendar-toolbar d-flex flex-wrap align-items-center justify-content-between gap-3 mb-3", _bootstrap.CalendarToolbar());
        Assert.Equal("d-flex align-items-center gap-2", _bootstrap.CalendarToolbarGroup());
    }

    [Fact]
    public void Title_AndNavigationButtons_ReturnExpectedClasses()
    {
        Assert.Equal("p4b-calendar-title h5 mb-0 px-2 text-center", _bootstrap.CalendarTitle());
        Assert.Equal("btn btn-sm btn-link text-body px-2", _bootstrap.CalendarNavButton());
    }

    [Fact]
    public void TodayAndViews_NeutralButtonDegradesToOutline()
    {
        Assert.Equal("btn btn-outline-primary btn-sm px-4", _bootstrap.CalendarTodayButton());
        Assert.Equal("btn btn-outline-secondary btn-sm", _bootstrap.CalendarViewButton());
    }

    [Theory]
    [InlineData(null, "p4b-calendar-event")]
    [InlineData(Color.Success, "p4b-calendar-event p4b-calendar-event-success")]
    [InlineData(Color.BodyTertiary, "p4b-calendar-event p4b-calendar-event-body-tertiary")]
    public void Event_ColorClass(Color? color, string esperado)
    {
        Assert.Equal(esperado, _bootstrap.CalendarEvent(color));
    }

    [Fact]
    public void CalendarStatic_ByDefault_ReturnsFallbackClasses()
    {
        Assert.Equal("p4b-calendar-static border rounded p-3", _bootstrap.CalendarStatic());
        Assert.Equal("list-unstyled mb-0", _bootstrap.CalendarStaticList());
    }

    [Fact]
    public void ClassesP4b_AreInPackageStylesheet()
    {
        var css = File.ReadAllText(Path.Join(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Integrations.Calendar", "wwwroot", "css", "calendar.css"));
        foreach (var clase in new[] { "p4b-calendar", "p4b-calendar-title", "p4b-calendar-toolbar", "p4b-calendar-icon" }
                     .Concat(Enum.GetValues<Color>().Select(c => _bootstrap.CalendarEvent(c).Split(' ')[1])))
        {
            Assert.Contains("." + clase, css, StringComparison.Ordinal);
        }
    }

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
