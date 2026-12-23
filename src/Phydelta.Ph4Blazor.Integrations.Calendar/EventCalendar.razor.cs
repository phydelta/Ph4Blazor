using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.Calendar;

/// <summary>
/// Event calendar on <a href="https://fullcalendar.io">FullCalendar 6</a> (MIT) with the theme's look: month, week, day and
/// agenda views, events from .NET (<see cref="Events"/> and <see cref="EventsProvider"/>), dragging and resizing with
/// callbacks that can cancel the change, clicking an event, and selecting days or slots.
/// </summary>
/// <remarks>
/// <para><b>Toolbar.</b> Blazor paints it (not FullCalendar) with the classes of <see cref="Styling.IStyleProvider"/>:
/// "Today" (es: "Hoy"), previous and next with the period title (an <c>aria-live</c> region), and a group with the views of
/// <see cref="Views"/> (<c>aria-pressed</c> on the current one). It is hidden with <see cref="ShowToolbar"/> and controlled
/// from outside with <see cref="PreviousAsync"/>, <see cref="NextAsync"/>, <see cref="TodayAsync"/>,
/// <see cref="GoToDateAsync"/> and <see cref="View"/>.</para>
/// <para><b>Language.</b> FullCalendar's language comes from <see cref="Locale"/> or, if not given, from the culture of the
/// texts (<see cref="System.Globalization.CultureInfo.CurrentUICulture"/> or that of a <see cref="Ph4Culture"/>); the first
/// day of the week comes from <see cref="FirstDay"/> or from the culture of the formats. The toolbar buttons use the texts
/// of <see cref="IPh4Texts"/> (ADR-007).</para>
/// <para><b>Theme.</b> FullCalendar paints with its <c>fc-*</c> classes; the package stylesheet (<c>css/calendar.css</c>)
/// gives them the theme's look through its variables (<c>--p4b-theme-*</c>, with <c>--bs-*</c> fallback), so it follows
/// light/dark mode without JS. When <see cref="ThemeState"/> changes (RTL, collapsed side menu) the calendar rereads the
/// direction and recalculates its size. The module links the stylesheet and FullCalendar's if the page does not already
/// have them.</para>
/// <para><b>Render modes.</b> It requires interactivity. In <b>Static SSR</b> it does not load FullCalendar nor paint
/// controls: it shows a notice and the list of the events from <see cref="Events"/> (without <see cref="EventsProvider"/>),
/// with their date and link if they have <see cref="CalendarEvent.Url"/>. In <b>prerendering</b> it paints the toolbar
/// (without title) and the empty container; FullCalendar (module <c>EventCalendar.razor.js</c>) is loaded on the first
/// interactive render.</para>
/// <para><b>CSP.</b> Compatible with the strict CSP of <c>docs/csp.md</c>: everything is served from the same origin,
/// without <c>eval</c>. The package's copy of FullCalendar does not inject its <c>&lt;style&gt;</c> (its styles go in
/// <c>vendor/fullcalendar/fullcalendar.css</c>, with the icon font as a file) and it sets its positions via CSSOM.</para>
/// </remarks>
public partial class EventCalendar : Ph4ComponentBase, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Integrations.Calendar/EventCalendar.razor.js";
    internal const string CreateFunction = "create";
    internal const string SetEventsFunction = "setEvents";
    internal const string RefetchFunction = "refetch";
    internal const string SetOptionsFunction = "setOptions";
    internal const string CommandFunction = "command";
    internal const string ChangeViewFunction = "changeView";
    internal const string GoToDateFunction = "gotoDate";
    internal const string ThemeChangedFunction = "themeChanged";
    internal const string DisposeFunction = "dispose";

    private static readonly CalendarView[] DefaultViews = [CalendarView.Month, CalendarView.Week, CalendarView.Day, CalendarView.List];
    private static long _siguienteId;

    private readonly string _generatedId = $"p4b-calendar-{Interlocked.Increment(ref _siguienteId)}";
    private readonly Dictionary<string, CalendarEvent> _staticEvents = new(StringComparer.Ordinal);
    private Dictionary<string, CalendarEvent> _providerEvents = new(StringComparer.Ordinal);
    private long _siguienteClave;
    private ElementReference _element;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private CancellationTokenSource? _fetch;
    private ThemeState? _themeState;
    private IEnumerable<CalendarEvent>? _sentEvents;
    private CalendarView _view;
    private CalendarView? _lastViewParameter;
    private string? _sentOptions;
    private string _title = "";
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>
    /// Fixed events. Passing another collection sends them again; if you change the same collection (adding, removing or
    /// editing events), call <see cref="RefreshEventsAsync"/>.
    /// </summary>
    [Parameter] public IEnumerable<CalendarEvent>? Events { get; set; }

    /// <summary>
    /// Events by range, to load them on demand (from an API or a database): FullCalendar calls it with the visible range each
    /// time the period changes (only if it goes beyond what is already loaded). It can be combined with <see cref="Events"/>.
    /// If it throws an exception, the period is left without these events.
    /// </summary>
    [Parameter] public Func<CalendarEventsRequest, ValueTask<IEnumerable<CalendarEvent>>>? EventsProvider { get; set; }

    /// <summary>Current view (by default, <see cref="CalendarView.Month"/>). Supports <c>@bind-View</c>.</summary>
    [Parameter] public CalendarView View { get; set; }

    /// <summary>Raised when the user changes the view with the toolbar.</summary>
    [Parameter] public EventCallback<CalendarView> ViewChanged { get; set; }

    /// <summary>Toolbar views, in order (by default: month, week, day and agenda).</summary>
    [Parameter] public IReadOnlyList<CalendarView>? Views { get; set; }

    /// <summary>Date shown at the start (by default, today in the browser).</summary>
    [Parameter] public DateOnly? InitialDate { get; set; }

    /// <summary>Allows dragging and resizing events (<see cref="OnEventDrop"/>, <see cref="OnEventResize"/>).</summary>
    [Parameter] public bool Editable { get; set; }

    /// <summary>Allows selecting days or slots with the mouse or finger (<see cref="OnSelect"/>).</summary>
    [Parameter] public bool Selectable { get; set; }

    /// <summary>
    /// Maximum number of events per day in the month view before the "+N more" link (e.g. 3), or <see langword="null"/>
    /// for all.
    /// </summary>
    [Parameter] public int? DayMaxEvents { get; set; }

    /// <summary>Calendar height: <c>800px</c>, <c>auto</c>… (by default, FullCalendar's, based on the width).</summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Shows the week number (ISO 8601 if the culture starts on Monday).</summary>
    [Parameter] public bool WeekNumbers { get; set; }

    /// <summary>Shows a line at the current time in the week and day views.</summary>
    [Parameter] public bool NowIndicator { get; set; }

    /// <summary>First slot of the week and day views (by default, 00:00).</summary>
    [Parameter] public TimeOnly? SlotMinTime { get; set; }

    /// <summary>Time at which the week and day views end (by default, 24:00).</summary>
    [Parameter] public TimeOnly? SlotMaxTime { get; set; }

    /// <summary>First day of the week (by default, the one of the culture of the formats).</summary>
    [Parameter] public DayOfWeek? FirstDay { get; set; }

    /// <summary>
    /// FullCalendar's language (<c>es</c>, <c>en-gb</c>, <c>pt-br</c>…; by default, that of the texts' culture). If
    /// FullCalendar does not have the exact language, it uses the general one (<c>es-mx</c> → <c>es</c>) or English.
    /// </summary>
    [Parameter] public string? Locale { get; set; }

    /// <summary>Shows the toolbar (by default, yes).</summary>
    [Parameter] public bool ShowToolbar { get; set; } = true;

    /// <summary>Accessible name of the toolbar (by default, "Calendar navigation" (es: "Navegación del calendario")).</summary>
    [Parameter] public string? ToolbarLabel { get; set; }

    /// <summary>Text of the "Today" (es: "Hoy") button.</summary>
    [Parameter] public string? TodayText { get; set; }

    /// <summary>Accessible name of the previous-period button (by default, "Previous" (es: "Anterior")).</summary>
    [Parameter] public string? PreviousLabel { get; set; }

    /// <summary>Accessible name of the next-period button (by default, "Next" (es: "Siguiente")).</summary>
    [Parameter] public string? NextLabel { get; set; }

    /// <summary>Notice for the Static SSR fallback (by default, "The interactive calendar is not available…" (es: "El calendario interactivo no está disponible…")).</summary>
    [Parameter] public string? StaticText { get; set; }

    /// <summary>
    /// Click (or Enter with focus) on an event. With a handler, events are focusable and the click does not follow their
    /// <see cref="CalendarEvent.Url"/>.
    /// </summary>
    [Parameter] public EventCallback<CalendarEventClickEventArgs> OnEventClick { get; set; }

    /// <summary>Click on a day or on a time slot (for example, to open the creation of an event).</summary>
    [Parameter] public EventCallback<CalendarDateClickEventArgs> OnDateClick { get; set; }

    /// <summary>Selection of days or slots (requires <see cref="Selectable"/>).</summary>
    [Parameter] public EventCallback<CalendarSelectEventArgs> OnSelect { get; set; }

    /// <summary>Event dragged to another day or time (requires <see cref="Editable"/>); it can be canceled.</summary>
    [Parameter] public EventCallback<CalendarEventChangeEventArgs> OnEventDrop { get; set; }

    /// <summary>Event resized (requires <see cref="Editable"/>); it can be canceled.</summary>
    [Parameter] public EventCallback<CalendarEventChangeEventArgs> OnEventResize { get; set; }

    /// <summary>Change of period or view (also when loading).</summary>
    [Parameter] public EventCallback<CalendarDatesSetEventArgs> OnDatesSet { get; set; }

    /// <summary>Title of the visible period in the calendar's language (empty until FullCalendar loads).</summary>
    public string Title => _title;

    /// <summary>Current view.</summary>
    public CalendarView CurrentView => _view;

    private string CalendarId => $"{Id ?? _generatedId}-grid";

    private IReadOnlyList<CalendarView> CurrentViews => Views is { Count: > 0 } ? Views : DefaultViews;

    /// <summary>FullCalendar language code: <see cref="Locale"/>, or the name of the texts' culture in lowercase.</summary>
    internal string EffectiveLocale =>
        !string.IsNullOrWhiteSpace(Locale) ? Locale.Trim().ToLowerInvariant()
        : string.IsNullOrEmpty(UICulture.Name) ? "en"
        : UICulture.Name.ToLowerInvariant();

    /// <summary>First day of the week: <see cref="FirstDay"/> or the one of the culture of the formats.</summary>
    internal DayOfWeek EffectiveFirstDay => FirstDay ?? Culture.DateTimeFormat.FirstDayOfWeek;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _view = View;
        _lastViewParameter = View;
        _themeState = Services.GetService<ThemeState>();
        if (_themeState is not null)
        {
            _themeState.Changed += OnThemeChanged;
        }
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (_lastViewParameter != View)
        {
            _lastViewParameter = View;
            if (_view != View)
            {
                _view = View;
                await InvokeHandleAsync(ChangeViewFunction, View.ToFullCalendarName());
            }
        }

        if (_handle is null)
        {
            return;
        }

        if (!ReferenceEquals(_sentEvents, Events))
        {
            await RefreshStaticEventsAsync();
        }

        var opciones = BuildMutableOptions();
        var firma = Signature(opciones);
        if (firma != _sentOptions)
        {
            _sentOptions = firma;
            await InvokeHandleAsync(SetOptionsFunction, opciones);
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await AttachAsync();
        }
    }

    private async Task AttachAsync()
    {
        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            var opciones = BuildMutableOptions();
            _sentOptions = Signature(opciones);
            opciones["initialView"] = _view.ToFullCalendarName();
            if (InitialDate is { } inicio)
            {
                opciones["initialDate"] = CalendarDates.Format(inicio);
            }

            opciones["events"] = SerializeStaticEvents();
            opciones["hasProvider"] = EventsProvider is not null;
            _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _callbacks, opciones);
            if (_disposed)
            {
                await DisposeHandleAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // Without FullCalendar the container stays empty (the toolbar does nothing).
        }
    }

    // Options that can be changed after the calendar is created (setOptions).
    private Dictionary<string, object?> BuildMutableOptions()
    {
        var opciones = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["locale"] = EffectiveLocale,
            ["firstDay"] = (int)EffectiveFirstDay,
            ["editable"] = Editable,
            ["selectable"] = Selectable,
            ["dayMaxEvents"] = DayMaxEvents is { } maximo ? maximo : false,
            ["weekNumbers"] = WeekNumbers,
            ["nowIndicator"] = NowIndicator,
            ["slotMinTime"] = CalendarDates.Format(SlotMinTime ?? TimeOnly.MinValue),
            ["slotMaxTime"] = SlotMaxTime is { } fin ? CalendarDates.Format(fin) : "24:00:00",
            ["hasEventClick"] = OnEventClick.HasDelegate,
            ["hasDateClick"] = OnDateClick.HasDelegate,
            ["hasSelect"] = OnSelect.HasDelegate,
        };
        if (!string.IsNullOrWhiteSpace(Height))
        {
            opciones["height"] = Height.Trim();
        }

        return opciones;
    }

    private static string Signature(Dictionary<string, object?> opciones) =>
        string.Join(";", opciones.OrderBy(o => o.Key, StringComparer.Ordinal)
            .Select(o => $"{o.Key}={Convert.ToString(o.Value, CultureInfo.InvariantCulture)}"));

    private Dictionary<string, object?>[] SerializeStaticEvents()
    {
        _sentEvents = Events;
        _staticEvents.Clear();
        return Events is null ? [] : Events.Where(e => e is not null).Select(e => Serialize(e, "s", _staticEvents)).ToArray();
    }

    private Dictionary<string, object?> Serialize(CalendarEvent calendarEvent, string prefijo, Dictionary<string, CalendarEvent> mapa)
    {
        var clave = $"{prefijo}{++_siguienteClave}";
        mapa[clave] = calendarEvent;
        var clases = new CssBuilder(StyleProvider.CalendarEvent(calendarEvent.Color)).AddClass(calendarEvent.CssClass).Build();
        var datos = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["title"] = calendarEvent.Title,
            ["start"] = CalendarDates.Format(calendarEvent.Start, calendarEvent.AllDay),
            ["allDay"] = calendarEvent.AllDay,
            ["classNames"] = clases?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [],
            ["extendedProps"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["p4bKey"] = clave },
        };
        if (calendarEvent.Id is { Length: > 0 } id)
        {
            datos["id"] = id;
        }

        if (calendarEvent.End is { } fin)
        {
            datos["end"] = CalendarDates.Format(fin, calendarEvent.AllDay);
        }

        if (!string.IsNullOrEmpty(calendarEvent.Url))
        {
            datos["url"] = calendarEvent.Url;
        }

        if (calendarEvent.Editable is { } editable)
        {
            datos["editable"] = editable;
        }

        return datos;
    }

    private CalendarEvent? Find(string? key) =>
        key is null ? null
        : _staticEvents.TryGetValue(key, out var fijo) ? fijo
        : _providerEvents.TryGetValue(key, out var cargado) ? cargado
        : null;

    // ---------------------------------------------------------------------------------------------------
    // Public API
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sends <see cref="Events"/> again (after changing the collection or its events) and requests those of
    /// <see cref="EventsProvider"/> for the visible period.
    /// </summary>
    public async Task RefreshEventsAsync()
    {
        await RefreshStaticEventsAsync();
        if (EventsProvider is not null)
        {
            await InvokeHandleAsync(RefetchFunction);
        }
    }

    /// <summary>Goes to the previous period (month, week or day, depending on the view).</summary>
    public Task PreviousAsync() => InvokeHandleAsync(CommandFunction, "prev");

    /// <summary>Goes to the next period.</summary>
    public Task NextAsync() => InvokeHandleAsync(CommandFunction, "next");

    /// <summary>Goes to the period that contains today.</summary>
    public Task TodayAsync() => InvokeHandleAsync(CommandFunction, "today");

    /// <summary>Goes to the period that contains <paramref name="date"/>.</summary>
    public Task GoToDateAsync(DateOnly date) => InvokeHandleAsync(GoToDateFunction, CalendarDates.Format(date));

    /// <summary>Recalculates the size (after showing the calendar in a tab or panel that was hidden).</summary>
    public Task UpdateSizeAsync() => InvokeHandleAsync(CommandFunction, "updateSize");

    private async Task SelectViewAsync(CalendarView view)
    {
        if (view == _view)
        {
            return;
        }

        _view = view;
        await InvokeHandleAsync(ChangeViewFunction, view.ToFullCalendarName());
        await ViewChanged.InvokeAsync(view);
    }

    private async Task RefreshStaticEventsAsync() => await InvokeHandleAsync(SetEventsFunction, [SerializeStaticEvents()]);

    private async Task InvokeHandleAsync(string identifier, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        try
        {
            await _handle.InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser rejected the call: the component keeps its state.
        }
    }

    private void OnThemeChanged() => _ = InvokeAsync(() => InvokeHandleAsync(ThemeChangedFunction));

    // ---------------------------------------------------------------------------------------------------
    // Calls from EventCalendar.razor.js
    // ---------------------------------------------------------------------------------------------------

    /// <summary>FullCalendar requests the events from <see cref="EventsProvider"/> for a range (do not call it yourself).</summary>
    internal async Task<Dictionary<string, object?>[]> FetchEvents(string start, string end)
    {
        if (EventsProvider is null || _disposed)
        {
            return [];
        }

        if (_fetch is not null)
        {
            await _fetch.CancelAsync();
            _fetch.Dispose();
        }

        _fetch = new CancellationTokenSource();
        var token = _fetch.Token; // Read now: the source is released if another request arrives.
        var eventos = await EventsProvider(new CalendarEventsRequest(
            CalendarDates.Parse(start).Local, CalendarDates.Parse(end).Local, token));
        token.ThrowIfCancellationRequested();
        var mapa = new Dictionary<string, CalendarEvent>(StringComparer.Ordinal);
        var datos = (eventos ?? []).Where(e => e is not null).Select(e => Serialize(e, "p", mapa)).ToArray();
        _providerEvents = mapa;
        return datos;
    }

    /// <summary>FullCalendar notifies a change of period or view (do not call it yourself).</summary>
    internal async Task NotifyDatesSet(string view, string title, string start, string end, string currentStart, string currentEnd)
    {
        if (_disposed)
        {
            return;
        }

        var vista = CalendarViewExtensions.FromFullCalendarName(view);
        _title = title ?? "";
        var cambioDeVista = vista is { } v && v != _view;
        if (vista is { } nueva)
        {
            _view = nueva;
        }

        StateHasChanged();
        if (cambioDeVista)
        {
            await ViewChanged.InvokeAsync(_view);
        }

        await OnDatesSet.InvokeAsync(new CalendarDatesSetEventArgs(vista, _title, CalendarDates.Parse(start).Local,
            CalendarDates.Parse(end).Local, DateOnly.FromDateTime(CalendarDates.Parse(currentStart).Local),
            DateOnly.FromDateTime(CalendarDates.Parse(currentEnd).Local)));
    }

    /// <summary>Click on an event (do not call it yourself).</summary>
    internal async Task NotifyEventClick(string key)
    {
        if (!_disposed && Find(key) is { } evento)
        {
            await OnEventClick.InvokeAsync(new CalendarEventClickEventArgs(evento));
        }
    }

    /// <summary>Click on a day or slot (do not call it yourself).</summary>
    internal async Task NotifyDateClick(string date, bool allDay, string? view)
    {
        if (_disposed)
        {
            return;
        }

        var fecha = CalendarDates.Parse(date);
        await OnDateClick.InvokeAsync(new CalendarDateClickEventArgs(fecha.Local, fecha.Offset, allDay,
            CalendarViewExtensions.FromFullCalendarName(view)));
    }

    /// <summary>Selection of days or slots (do not call it yourself).</summary>
    internal async Task NotifySelect(string start, string end, bool allDay)
    {
        if (_disposed)
        {
            return;
        }

        var inicio = CalendarDates.Parse(start);
        var fin = CalendarDates.Parse(end);
        await OnSelect.InvokeAsync(new CalendarSelectEventArgs(inicio.Local, fin.Local, allDay, inicio.Offset, fin.Offset));
    }

    /// <summary>
    /// Event dragged (<c>drop</c>) or resized (<c>resize</c>); returns whether it is accepted (do not call it yourself).
    /// </summary>
    internal async Task<bool> NotifyEventChange(string kind, string key, string start, string? end, bool allDay)
    {
        if (_disposed || Find(key) is not { } evento)
        {
            return false;
        }

        var tipo = kind == "resize" ? CalendarEventChangeKind.Resize : CalendarEventChangeKind.Drop;
        var callback = tipo == CalendarEventChangeKind.Resize ? OnEventResize : OnEventDrop;
        var formato = evento.Start.Kind;
        var inicio = CalendarDates.Parse(start).As(formato);
        var fin = CalendarDates.ParseOptional(end)?.As(formato);
        var args = new CalendarEventChangeEventArgs(evento, tipo, inicio, fin, allDay, evento.Start, evento.End, evento.AllDay);
        await callback.InvokeAsync(args);
        if (args.Cancel || _disposed)
        {
            return false;
        }

        evento.Start = inicio;
        evento.End = fin;
        evento.AllDay = allDay;
        return true;
    }

    // ---------------------------------------------------------------------------------------------------
    // Release
    // ---------------------------------------------------------------------------------------------------

    private async Task DisposeHandleAsync()
    {
        try
        {
            if (_handle is not null)
            {
                await _handle.InvokeVoidAsync(DisposeFunction);
                await _handle.DisposeAsync();
            }

            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already closed: the browser has released the objects.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }
        finally
        {
            _handle = null;
            _module = null;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_themeState is not null)
        {
            _themeState.Changed -= OnThemeChanged;
        }

        if (_fetch is not null)
        {
            await _fetch.CancelAsync();
            _fetch.Dispose();
            _fetch = null;
        }

        await DisposeHandleAsync();
        _callbacks?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(EventCalendar owner)
    {
        /// <summary>FullCalendar requests the events from <see cref="EventsProvider"/> for a range (do not call it yourself).</summary>
        [JSInvokable]
        public Task<Dictionary<string, object?>[]> FetchEvents(string start, string end) =>
            owner.FetchEvents(start, end);

        /// <summary>FullCalendar notifies a change of period or view (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifyDatesSet(string view, string title, string start, string end, string currentStart,
            string currentEnd) =>
            owner.NotifyDatesSet(view, title, start, end, currentStart, currentEnd);

        /// <summary>Click on an event (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifyEventClick(string key) => owner.NotifyEventClick(key);

        /// <summary>Click on a day or slot (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifyDateClick(string date, bool allDay, string? view) => owner.NotifyDateClick(date, allDay, view);

        /// <summary>Selection of days or slots (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifySelect(string start, string end, bool allDay) => owner.NotifySelect(start, end, allDay);

        /// <summary>
        /// Event dragged (<c>drop</c>) or resized (<c>resize</c>); returns whether it is accepted (do not call it yourself).
        /// </summary>
        [JSInvokable]
        public Task<bool> NotifyEventChange(string kind, string key, string start, string? end, bool allDay) =>
            owner.NotifyEventChange(kind, key, start, end, allDay);
    }
}
