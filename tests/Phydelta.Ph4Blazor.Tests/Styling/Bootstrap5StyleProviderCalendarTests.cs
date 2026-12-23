using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the calendar (#36): IStyleProvider.Calendar* in both providers.
public class Bootstrap5StyleProviderCalendarTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void Calendar_BothThemes_ReturnsContainerClass()
    {
        Assert.Equal("p4b-calendar", _bootstrap.Calendar());
        Assert.Equal("p4b-calendar", _phoenix.Calendar());
        Assert.Equal("p4b-calendar-toolbar d-flex flex-wrap align-items-center justify-content-between gap-3 mb-3", _bootstrap.CalendarToolbar());
        Assert.Contains("py-3 mb-4 border-y border-translucent", _phoenix.CalendarToolbar(), StringComparison.Ordinal);
        Assert.Equal("d-flex align-items-center gap-2", _phoenix.CalendarToolbarGroup());
    }

    [Fact]
    public void Title_AndNavigationButtons_LikePhoenixHeader()
    {
        Assert.Equal("p4b-calendar-title h5 mb-0 px-2 text-center", _bootstrap.CalendarTitle());
        Assert.Equal("p4b-calendar-title h3 px-3 text-body-emphasis fw-semibold mb-0 text-center", _phoenix.CalendarTitle());
        Assert.Equal("btn btn-sm btn-link text-body px-2", _bootstrap.CalendarNavButton());
        Assert.Equal("btn icon-item icon-item-sm shadow-none text-body-emphasis p-0", _phoenix.CalendarNavButton());
    }

    [Fact]
    public void TodayAndViews_PhoenixButtonDegradesToOutline()
    {
        Assert.Equal("btn btn-outline-primary btn-sm px-4", _bootstrap.CalendarTodayButton());
        Assert.Equal("btn btn-phoenix-primary btn-sm px-4", _phoenix.CalendarTodayButton());
        Assert.Equal("btn btn-outline-secondary btn-sm", _bootstrap.CalendarViewButton());
        Assert.Equal("btn btn-phoenix-secondary btn-sm active", _phoenix.CalendarViewButton(active: true));
    }

    [Theory]
    [InlineData(null, "p4b-calendar-event")]
    [InlineData(Color.Success, "p4b-calendar-event p4b-calendar-event-success")]
    [InlineData(Color.BodyTertiary, "p4b-calendar-event p4b-calendar-event-body-tertiary")]
    public void Event_ColorClass(Color? color, string esperado)
    {
        Assert.Equal(esperado, _bootstrap.CalendarEvent(color));
        Assert.Equal(esperado, _phoenix.CalendarEvent(color));
    }

    [Fact]
    public void CalendarStatic_BothThemes_ReturnsFallbackClasses()
    {
        Assert.Equal("p4b-calendar-static border rounded p-3", _bootstrap.CalendarStatic());
        Assert.Equal("p4b-calendar-static border border-translucent rounded-3 p-3", _phoenix.CalendarStatic());
        Assert.Equal("list-unstyled mb-0", _phoenix.CalendarStaticList());
    }

    [Fact]
    public void ClassesP4b_AreInPackageStylesheet()
    {
        var css = File.ReadAllText(Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Integrations.Calendar", "wwwroot", "css", "calendar.css"));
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
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
