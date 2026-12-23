# Phydelta.Ph4Blazor.Integrations.Calendar

Optional integration of `Phydelta.Ph4Blazor` with **FullCalendar 6** (MIT): `EventCalendar`, an event calendar
with month, week, day and agenda views, events from .NET (fixed or by range), drag and resize with
callbacks that can cancel the change, event click, and selection of days or time slots. FullCalendar ships inside the
package (no CDN or npm) and works with any theme, in light and dark mode.

```sh
dotnet add package Phydelta.Ph4Blazor.Integrations.Calendar
```

```razor
@* _Imports.razor *@
@using Phydelta.Ph4Blazor.Integrations.Calendar
```

Nothing needs to be registered. The component's module links its stylesheets (`vendor/fullcalendar/fullcalendar.css` and
`css/calendar.css`) the first time a calendar is created; to avoid a flash of unstyled content you can link them yourself
in the `<head>` of `App.razor` (the module doesn't duplicate them):

```razor
<link rel="stylesheet" href="@Assets["_content/Phydelta.Ph4Blazor.Integrations.Calendar/vendor/fullcalendar/fullcalendar.css"]" />
<link rel="stylesheet" href="@Assets["_content/Phydelta.Ph4Blazor.Integrations.Calendar/css/calendar.css"]" />
```

## Styles and themes

`css/calendar.css` is a custom, understated look on top of FullCalendar. Everything comes from `--p4b-calendar-*` variables
declared on `.p4b-calendar` (`-bg`, `-color`, `-muted-color`, `-border-color`, `-header-bg`, `-other-month-bg`,
`-primary`, `-today-bg`, `-radius`, `-event-color`, `-event-tint`, `-event-font-size`, `-slot-height`, etc.), with
fallbacks to `--p4b-theme-*` and `--bs-*`. To customize them, redefine them with a selector more specific than
`.p4b-calendar` (e.g. `:root .p4b-calendar`): that way they win even if the package stylesheet is linked later. The
library's themes do exactly this and add their own rules.

## Usage

```razor
<EventCalendar @ref="calendar" Events="events" @bind-View="view" Editable="true" DayMaxEvents="3" Height="800px"
               OnEventClick="Open" OnDateClick="Add" OnEventDrop="OnMoved" />

@code {
    EventCalendar? calendar;
    CalendarView view = CalendarView.Month;
    List<CalendarEvent> events =
    [
        new() { Title = "Meeting", Start = new DateTime(2026, 11, 12, 10, 0, 0), End = new DateTime(2026, 11, 12, 11, 0, 0), Color = Color.Info },
        CalendarEvent.ForDays("Conference", new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 18)),
    ];

    async Task Add(CalendarDateClickEventArgs e)
    {
        events.Add(new() { Title = "New", Start = e.Date, AllDay = e.AllDay });
        await calendar!.RefreshEventsAsync(); // same list: the calendar must be notified
    }

    void OnMoved(CalendarEventChangeEventArgs e) => e.Cancel = e.Start < DateTime.Today; // snaps back to its place
}
```

Events by range (from an API): the calendar requests the events for the visible period whenever it moves beyond what
is already loaded, and cancels the previous request.

```razor
<EventCalendar EventsProvider="LoadAsync" View="CalendarView.Week" Selectable="true" OnSelect="OnSelected" />

@code {
    async ValueTask<IEnumerable<CalendarEvent>> LoadAsync(CalendarEventsRequest request) =>
        await api.GetEventsAsync(request.Start, request.End, request.CancellationToken);
}
```

| Type | What it is |
|---|---|
| `EventCalendar` | The calendar. Its own toolbar (today, previous/next with the title, views) using the `IStyleProvider.Calendar*` classes; `Events`, `EventsProvider`, `View`/`ViewChanged`, `Views`, `InitialDate`, `Editable`, `Selectable`, `DayMaxEvents`, `Height`, `WeekNumbers`, `NowIndicator`, `SlotMinTime`/`SlotMaxTime`, `FirstDay`, `Locale`, `ShowToolbar` and texts. Events: `OnEventClick`, `OnDateClick`, `OnSelect`, `OnEventDrop`, `OnEventResize`, `OnDatesSet`. Methods: `RefreshEventsAsync`, `PreviousAsync`, `NextAsync`, `TodayAsync`, `GoToDateAsync`, `UpdateSizeAsync`. |
| `CalendarEvent` | Event: `Id`, `Title`, `Start`, `End` (exclusive), `AllDay`, `Color`, `CssClass`, `Url`, `Editable`, `Data`. Can be inherited from to add data. `ForDays(title, firstDay, lastDay)` for all-day events. |
| `CalendarView` | `Month`, `Week`, `Day`, `List` (week agenda), `ListMonth`, `ListYear`. |
| `CalendarEventsRequest`, `Calendar*EventArgs` | Requested range and data for each event (`Cancel` on the drag ones). |

### Dates

- **All-day** (`AllDay`): only the date matters, and `End` is the day after the last one (as in FullCalendar and
  iCalendar). `CalendarEvent.ForDays` computes it; `LastDate` reverses it.
- **Timed**: an `Unspecified` or `Local` `DateTime` is a wall-clock time and is displayed as is; a `Utc` one is an instant
  and is displayed in the browser's time zone. For a `DateTimeOffset`, use `UtcDateTime` (instant) or `DateTime` (wall clock).
- When dragging or resizing, the new dates follow the same rule (if `Start` was UTC, they stay in UTC) and are
  copied into the event unless the handler cancels. Click and selection arguments carry the wall-clock time and,
  separately, the `DateTimeOffset` with the browser's time zone.

### Language

FullCalendar's language (days, months, "all-day", "+2 more"…) comes from `Locale` or from the UI text culture
(`CultureInfo.CurrentUICulture`, or that of a `Ph4Culture`): `es-ES` → `es-es`, which FullCalendar resolves to `es`. The
first day of the week comes from `FirstDay` or from the formatting culture. The toolbar buttons use `IPh4Texts`.

## Render modes

Requires interactivity. In **Static SSR** it doesn't load FullCalendar or render controls: a notice and the list of the
events in `Events` (with date and link). During **prerendering** it renders the toolbar and the empty container; FullCalendar
arrives with the first interactive render (module `EventCalendar.razor.js`).

## CSP

Compatible with the strict CSP in `docs/csp.md`: everything same-origin, no `eval`. The bundled FullCalendar copy doesn't
inject `<style>` (its styles are in `fullcalendar.css`) nor use `data:` URLs for its icon font.

## Updating FullCalendar

```sh
node scripts/actualizar-fullcalendar.mjs [--version 6.x.y]
```

Only the 6.x branch (version 7 changes the API and the styles). See `THIRD-PARTY-NOTICES.md`.
