using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Integrations.Calendar;

namespace Phydelta.Ph4Blazor.Tests.IntegrationCalendar;

/// <summary>
/// EventCalendar (#36): markup and theme classes, options that FullCalendar receives (language and first day from the culture),
/// toolbar, .NET events and calls from JS (simulated), render modes and disposal.
/// </summary>
public class EventCalendarTests : Ph4BlazorTestContext
{
    private readonly BunitJSModuleInterop _modulo;
    private readonly BunitJSModuleInterop _calendario;

    public EventCalendarTests()
    {
        _modulo = JSInterop.SetupModule(EventCalendar.ModulePath);
        _calendario = _modulo.SetupModule(i => i.Identifier == EventCalendar.CreateFunction);
        foreach (var funcion in new[]
                 {
                     EventCalendar.SetEventsFunction, EventCalendar.RefetchFunction, EventCalendar.SetOptionsFunction,
                     EventCalendar.CommandFunction, EventCalendar.ChangeViewFunction, EventCalendar.GoToDateFunction,
                     EventCalendar.ThemeChangedFunction, EventCalendar.DisposeFunction,
                 })
        {
            _calendario.SetupVoid(funcion, _ => true).SetVoidResult();
        }
    }

    private static List<CalendarEvent> Eventos() =>
    [
        new() { Id = "a", Title = "Reunión", Start = new DateTime(2026, 11, 12, 10, 0, 0), End = new DateTime(2026, 11, 12, 11, 0, 0), Color = Color.Success },
        CalendarEvent.ForDays("Expo", new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 18)),
        new() { Title = "Con enlace", Start = new DateTime(2026, 11, 3), AllDay = true, Url = "https://example.com/", CssClass = "propia", Editable = false },
    ];

    private Dictionary<string, object?> OpcionesDeCreacion() =>
        Assert.IsType<Dictionary<string, object?>>(_modulo.Invocations[EventCalendar.CreateFunction].Single().Arguments[2]);

    private static Dictionary<string, object?>[] EventosEnviados(Dictionary<string, object?> opciones) =>
        Assert.IsType<Dictionary<string, object?>[]>(opciones["events"]);

    private static string Clave(Dictionary<string, object?> evento) =>
        (string)((Dictionary<string, object?>)evento["extendedProps"]!)["p4bKey"]!;

    // ---------------------------------------------------------------------------------------------------
    // Render
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Interactive_ToolbarAndContainer()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var cut = Render<EventCalendar>(p => p.Add(c => c.Id, "agenda"));

        var raiz = cut.Find("#agenda");
        raiz.ShouldHaveClasses("p4b-calendar").ShouldHaveNoDuplicateClasses();
        var barra = cut.Find("[role=toolbar]");
        barra.ShouldHaveClasses("p4b-calendar-toolbar").ShouldHaveAria("label", "Navegación del calendario").ShouldHaveAria("controls", "agenda-grid");
        Assert.NotNull(cut.Find("#agenda-grid"));
        Assert.Equal("Hoy", cut.Find("button.px-4").TextContent.Trim());
        Assert.Equal(new[] { "Anterior", "Siguiente" }, cut.FindAll("button[aria-label]").Select(b => b.GetAttribute("aria-label")));
        cut.Find(".p4b-calendar-title").ShouldHaveAria("live", "polite");
        var vistas = cut.FindAll("[role=group] button");
        Assert.Equal(new[] { "Mes", "Semana", "Día", "Agenda" }, vistas.Select(b => b.TextContent.Trim()));
        vistas[0].ShouldHaveAria("pressed", "true").ShouldHaveClasses("active");
        vistas[1].ShouldHaveAria("pressed", "false").ShouldNotHaveClasses("active");
        cut.Find("[role=group]").ShouldHaveAria("label", "Vistas del calendario");
    }

    [Fact]
    public void Render_ClassStyleAndAttributes_MergeTogether()
    {
        var cut = Render<EventCalendar>(p => p
            .Add(c => c.Class, "mi-calendario")
            .Add(c => c.Style, "min-height: 10rem")
            .AddUnmatched("data-prueba", "1")
            .AddUnmatched("aria-label", "Agenda"));

        var raiz = cut.Find(".p4b-calendar");
        raiz.ShouldHaveClasses("p4b-calendar", "mi-calendario");
        Assert.Equal("min-height: 10rem", raiz.GetAttribute("style"));
        Assert.Equal("1", raiz.GetAttribute("data-prueba"));
        Assert.Equal("Agenda", raiz.GetAttribute("aria-label"));
    }

    [Fact]
    public void Render_WithoutToolbarAndOneView_TextParameters()
    {
        var sinBarra = Render<EventCalendar>(p => p.Add(c => c.ShowToolbar, false));
        Assert.Empty(sinBarra.FindAll("[role=toolbar]"));

        var cut = Render<EventCalendar>(p => p
            .Add(c => c.Views, [CalendarView.Day])
            .Add(c => c.TodayText, "Ahora")
            .Add(c => c.PreviousLabel, "Atrás")
            .Add(c => c.NextLabel, "Adelante")
            .Add(c => c.ToolbarLabel, "Agenda"));
        Assert.Empty(cut.FindAll("[role=group]"));
        Assert.Equal("Ahora", cut.Find("button.px-4").TextContent.Trim());
        Assert.Equal(new[] { "Atrás", "Adelante" }, cut.FindAll("button[aria-label]").Select(b => b.GetAttribute("aria-label")));
        cut.Find("[role=toolbar]").ShouldHaveAria("label", "Agenda");
    }

    [Fact]
    public void Render_English_ToolbarTexts()
    {
        using var _ = new CulturaDePrueba("en-US");
        var cut = Render<EventCalendar>(p => p.Add(c => c.Views, [CalendarView.Month, CalendarView.ListYear]));

        Assert.Equal("Today", cut.Find("button.px-4").TextContent.Trim());
        Assert.Equal(new[] { "Month", "Year" }, cut.FindAll("[role=group] button").Select(b => b.TextContent.Trim()));
    }

    // ---------------------------------------------------------------------------------------------------
    // FullCalendar options
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Create_SpanishCulture_LanguageAndMonday()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Render<EventCalendar>(p => p.Add(c => c.View, CalendarView.Week).Add(c => c.InitialDate, new DateOnly(2026, 11, 12)));

        var opciones = OpcionesDeCreacion();
        Assert.Equal("es-es", opciones["locale"]);
        Assert.Equal(1, opciones["firstDay"]);
        Assert.Equal("timeGridWeek", opciones["initialView"]);
        Assert.Equal("2026-11-12", opciones["initialDate"]);
        Assert.Equal(false, opciones["hasProvider"]);
        Assert.Equal(false, opciones["dayMaxEvents"]);
        Assert.Equal("00:00:00", opciones["slotMinTime"]);
        Assert.Equal("24:00:00", opciones["slotMaxTime"]);
        Assert.False(opciones.ContainsKey("height"));
    }

    [Fact]
    public void Create_UsCulture_SundayAndParameters()
    {
        using var _ = new CulturaDePrueba("en-US");
        Render<EventCalendar>(p => p
            .Add(c => c.Editable, true)
            .Add(c => c.Selectable, true)
            .Add(c => c.DayMaxEvents, 3)
            .Add(c => c.Height, "800px")
            .Add(c => c.SlotMinTime, new TimeOnly(8, 0))
            .Add(c => c.SlotMaxTime, new TimeOnly(19, 30))
            .Add(c => c.WeekNumbers, true)
            .Add(c => c.NowIndicator, true)
            .Add(c => c.OnEventClick, (CalendarEventClickEventArgs _) => { }));

        var opciones = OpcionesDeCreacion();
        Assert.Equal("en-us", opciones["locale"]);
        Assert.Equal(0, opciones["firstDay"]);
        Assert.Equal(true, opciones["editable"]);
        Assert.Equal(true, opciones["selectable"]);
        Assert.Equal(3, opciones["dayMaxEvents"]);
        Assert.Equal("800px", opciones["height"]);
        Assert.Equal("08:00:00", opciones["slotMinTime"]);
        Assert.Equal("19:30:00", opciones["slotMaxTime"]);
        Assert.Equal(true, opciones["weekNumbers"]);
        Assert.Equal(true, opciones["nowIndicator"]);
        Assert.Equal(true, opciones["hasEventClick"]);
        Assert.Equal(false, opciones["hasDateClick"]);
    }

    [Fact]
    public void Create_ExplicitLocaleAndFirstDay_Win()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Render<EventCalendar>(p => p.Add(c => c.Locale, "PT-BR").Add(c => c.FirstDay, DayOfWeek.Saturday));

        var opciones = OpcionesDeCreacion();
        Assert.Equal("pt-br", opciones["locale"]);
        Assert.Equal(6, opciones["firstDay"]);
    }

    [Fact]
    public void Create_Ph4Culture_UsesItsCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Render(builder =>
        {
            builder.OpenComponent<Ph4Culture>(0);
            builder.AddComponentParameter(1, nameof(Ph4Culture.Culture), "en-GB");
            builder.AddComponentParameter(2, nameof(Ph4Culture.ChildContent), (RenderFragment)(b =>
            {
                b.OpenComponent<EventCalendar>(0);
                b.CloseComponent();
            }));
            builder.CloseComponent();
        });

        var opciones = OpcionesDeCreacion();
        Assert.Equal("en-gb", opciones["locale"]);
        Assert.Equal(1, opciones["firstDay"]);
    }

    [Fact]
    public void Create_Events_IsoDatesClassesAndData()
    {
        Render<EventCalendar>(p => p.Add(c => c.Events, Eventos()));

        var eventos = EventosEnviados(OpcionesDeCreacion());
        Assert.Equal(3, eventos.Length);
        Assert.Equal("a", eventos[0]["id"]);
        Assert.Equal("Reunión", eventos[0]["title"]);
        Assert.Equal("2026-11-12T10:00:00", eventos[0]["start"]);
        Assert.Equal("2026-11-12T11:00:00", eventos[0]["end"]);
        Assert.Equal(false, eventos[0]["allDay"]);
        Assert.Equal(new[] { "p4b-calendar-event", "p4b-calendar-event-success" }, eventos[0]["classNames"]);
        Assert.False(eventos[0].ContainsKey("url"));

        Assert.Equal("2026-11-16", eventos[1]["start"]);
        Assert.Equal("2026-11-19", eventos[1]["end"]);
        Assert.Equal(true, eventos[1]["allDay"]);
        Assert.False(eventos[1].ContainsKey("id"));

        Assert.Equal("https://example.com/", eventos[2]["url"]);
        Assert.Equal(false, eventos[2]["editable"]);
        Assert.Equal(new[] { "p4b-calendar-event", "propia" }, eventos[2]["classNames"]);
        Assert.Equal(3, eventos.Select(Clave).Distinct().Count());
    }

    [Fact]
    public void Prerender_RendersToolbarWithoutJs()
    {
        UsarPrerender();
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, Eventos())
            .SetAssignedRenderMode(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer));

        Assert.NotNull(cut.Find("[role=toolbar]"));
        Assert.Empty(cut.FindAll(".p4b-calendar-static"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_EventListWithoutControlsOrJs()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, Eventos()).Add(c => c.Class, "extra"));

        cut.Find("div").ShouldHaveClasses("p4b-calendar", "p4b-calendar-static", "extra");
        Assert.Empty(cut.FindAll("button"));
        Assert.Empty(cut.FindAll("[role=toolbar]"));
        Assert.Contains("El calendario interactivo no está disponible", cut.Markup, StringComparison.Ordinal);
        var elementos = cut.FindAll("li");
        Assert.Equal(new[] { "Con enlace", "Reunión", "Expo" }, elementos.Select(li => li.TextContent.Split('·').Last().Trim()));
        Assert.Equal("2026-11-03", elementos[0].QuerySelector("time")!.GetAttribute("datetime"));
        Assert.Equal("https://example.com/", elementos[0].QuerySelector("a")!.GetAttribute("href"));
        Assert.Contains("12/11/2026 10:00", elementos[1].TextContent, StringComparison.Ordinal);
        Assert.Contains("16/11/2026 – 18/11/2026 (Todo el día)", elementos[2].TextContent, StringComparison.Ordinal);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_NoEvents_Notice()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();
        var cut = Render<EventCalendar>(p => p.Add(c => c.StaticText, "Sin JS."));

        Assert.Contains("Sin JS.", cut.Markup, StringComparison.Ordinal);
        Assert.Contains("No hay eventos.", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("ul"));
    }

    // ---------------------------------------------------------------------------------------------------
    // Toolbar and API
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Toolbar_TodayPreviousNext_CallFullCalendar()
    {
        var cut = Render<EventCalendar>();

        cut.Find("button.px-4").Click();
        cut.FindAll("button[aria-label]")[0].Click();
        cut.FindAll("button[aria-label]")[1].Click();

        Assert.Equal(new[] { "today", "prev", "next" },
            _calendario.Invocations[EventCalendar.CommandFunction].Select(i => (string)i.Arguments[0]!));
    }

    [Fact]
    public void Toolbar_View_ChangesViewAndNotifies()
    {
        CalendarView? avisada = null;
        var cut = Render<EventCalendar>(p => p.Add(c => c.ViewChanged, v => avisada = v));

        cut.Find("button[data-p4b-view=timeGridWeek]").Click();

        Assert.Equal(CalendarView.Week, avisada);
        Assert.Equal("timeGridWeek", _calendario.Invocations[EventCalendar.ChangeViewFunction].Single().Arguments[0]);
        cut.Find("button[data-p4b-view=timeGridWeek]").ShouldHaveAria("pressed", "true");
        cut.Find("button[data-p4b-view=dayGridMonth]").ShouldHaveAria("pressed", "false");
        Assert.Equal(CalendarView.Week, cut.Instance.CurrentView);

        // The same view again does nothing.
        cut.Find("button[data-p4b-view=timeGridWeek]").Click();
        Assert.Single(_calendario.Invocations[EventCalendar.ChangeViewFunction]);
    }

    [Fact]
    public void Parameter_View_ChangesView()
    {
        var cut = Render<EventCalendar>();
        cut.Render(p => p.Add(c => c.View, CalendarView.ListYear));

        Assert.Equal("listYear", _calendario.Invocations[EventCalendar.ChangeViewFunction].Single().Arguments[0]);
        cut.Find("button[data-p4b-view=dayGridMonth]").ShouldHaveAria("pressed", "false");
    }

    [Fact]
    public void Parameter_OtherEvents_AreSent()
    {
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, Eventos()));
        Assert.Empty(_calendario.Invocations[EventCalendar.SetEventsFunction]);

        cut.Render(p => p.Add(c => c.Events, [new CalendarEvent { Title = "Nuevo", Start = new DateTime(2026, 1, 1) }]));

        var enviados = Assert.IsType<Dictionary<string, object?>[]>(_calendario.Invocations[EventCalendar.SetEventsFunction].Single().Arguments[0]);
        Assert.Equal("Nuevo", Assert.Single(enviados)["title"]);
    }

    [Fact]
    public void Parameter_Options_AreSentOnlyIfChanged()
    {
        var cut = Render<EventCalendar>();
        cut.Render(p => p.Add(c => c.ShowToolbar, true));
        Assert.Empty(_calendario.Invocations[EventCalendar.SetOptionsFunction]);

        cut.Render(p => p.Add(c => c.Editable, true));
        var opciones = Assert.IsType<Dictionary<string, object?>>(_calendario.Invocations[EventCalendar.SetOptionsFunction].Single().Arguments[0]);
        Assert.Equal(true, opciones["editable"]);
    }

    [Fact]
    public async Task Api_RefreshGoToDateAndSize()
    {
        var eventos = Eventos();
        var cut = Render<EventCalendar>(p => p
            .Add(c => c.Events, eventos)
            .Add(c => c.EventsProvider, _ => ValueTask.FromResult<IEnumerable<CalendarEvent>>([])));

        eventos.RemoveAt(0);
        await cut.InvokeAsync(cut.Instance.RefreshEventsAsync);
        await cut.InvokeAsync(() => cut.Instance.GoToDateAsync(new DateOnly(2027, 3, 1)));
        await cut.InvokeAsync(cut.Instance.UpdateSizeAsync);

        Assert.Equal(2, Assert.IsType<Dictionary<string, object?>[]>(_calendario.Invocations[EventCalendar.SetEventsFunction].Single().Arguments[0]).Length);
        Assert.Single(_calendario.Invocations[EventCalendar.RefetchFunction]);
        Assert.Equal("2027-03-01", _calendario.Invocations[EventCalendar.GoToDateFunction].Single().Arguments[0]);
        Assert.Equal("updateSize", _calendario.Invocations[EventCalendar.CommandFunction].Single().Arguments[0]);
        Assert.Equal(true, OpcionesDeCreacion()["hasProvider"]);
    }

    // ---------------------------------------------------------------------------------------------------
    // Calls from JS
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Js_DatesSet_ViewTitleAndEvent()
    {
        CalendarDatesSetEventArgs? args = null;
        CalendarView? avisada = null;
        var cut = Render<EventCalendar>(p => p
            .Add(c => c.OnDatesSet, a => args = a)
            .Add(c => c.ViewChanged, v => avisada = v));

        await cut.InvokeAsync(() => cut.Instance.NotifyDatesSet("timeGridDay", "12 de noviembre de 2026",
            "2026-11-12T00:00:00+01:00", "2026-11-13T00:00:00+01:00", "2026-11-12", "2026-11-13"));

        Assert.Equal("12 de noviembre de 2026", cut.Find(".p4b-calendar-title").TextContent);
        Assert.Equal("12 de noviembre de 2026", cut.Instance.Title);
        Assert.Equal(CalendarView.Day, avisada);
        Assert.NotNull(args);
        Assert.Equal(CalendarView.Day, args.View);
        Assert.Equal(new DateTime(2026, 11, 12), args.Start);
        Assert.Equal(new DateTime(2026, 11, 13), args.End);
        Assert.Equal(new DateOnly(2026, 11, 12), args.CurrentStart);
        cut.Find("button[data-p4b-view=timeGridDay]").ShouldHaveAria("pressed", "true");
    }

    [Fact]
    public async Task Js_ClickOnEvent_SameInstance()
    {
        var eventos = Eventos();
        CalendarEvent? pulsado = null;
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, eventos).Add(c => c.OnEventClick, a => pulsado = a.Event));
        var clave = Clave(EventosEnviados(OpcionesDeCreacion())[1]);

        await cut.InvokeAsync(() => cut.Instance.NotifyEventClick(clave));
        Assert.Same(eventos[1], pulsado);

        pulsado = null;
        await cut.InvokeAsync(() => cut.Instance.NotifyEventClick("desconocida"));
        Assert.Null(pulsado);
    }

    [Fact]
    public async Task Js_ClickOnDayAndSelection()
    {
        CalendarDateClickEventArgs? dia = null;
        CalendarSelectEventArgs? seleccion = null;
        var cut = Render<EventCalendar>(p => p
            .Add(c => c.OnDateClick, a => dia = a)
            .Add(c => c.OnSelect, a => seleccion = a));

        await cut.InvokeAsync(() => cut.Instance.NotifyDateClick("2026-11-20", true, "dayGridMonth"));
        Assert.Equal(new DateTime(2026, 11, 20), dia!.Date);
        Assert.True(dia.AllDay);
        Assert.Null(dia.DateOffset);
        Assert.Equal(CalendarView.Month, dia.View);

        await cut.InvokeAsync(() => cut.Instance.NotifyDateClick("2026-11-20T09:30:00+01:00", false, "timeGridWeek"));
        Assert.Equal(new DateTime(2026, 11, 20, 9, 30, 0), dia.Date);
        Assert.Equal(TimeSpan.FromHours(1), dia.DateOffset!.Value.Offset);

        await cut.InvokeAsync(() => cut.Instance.NotifySelect("2026-11-16", "2026-11-19", true));
        Assert.Equal(new DateOnly(2026, 11, 16), seleccion!.FirstDay);
        Assert.Equal(new DateOnly(2026, 11, 18), seleccion.LastDay);
        Assert.Equal(new DateTime(2026, 11, 19), seleccion.End);
    }

    [Fact]
    public async Task Js_Drag_AcceptedUpdatesEvent()
    {
        var eventos = Eventos();
        CalendarEventChangeEventArgs? args = null;
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, eventos).Add(c => c.OnEventDrop, a => args = a));
        var clave = Clave(EventosEnviados(OpcionesDeCreacion())[0]);

        var aceptado = await cut.InvokeAsync(() => cut.Instance.NotifyEventChange("drop", clave,
            "2026-11-14T12:00:00+01:00", "2026-11-14T13:00:00+01:00", false));

        Assert.True(aceptado);
        Assert.Equal(CalendarEventChangeKind.Drop, args!.Kind);
        Assert.Equal(new DateTime(2026, 11, 12, 10, 0, 0), args.OldStart);
        Assert.Equal(new DateTime(2026, 11, 14, 12, 0, 0), args.Start);
        Assert.Equal(new DateTime(2026, 11, 14, 12, 0, 0), eventos[0].Start);
        Assert.Equal(new DateTime(2026, 11, 14, 13, 0, 0), eventos[0].End);
        Assert.Equal(DateTimeKind.Unspecified, eventos[0].Start.Kind);
    }

    [Fact]
    public async Task Js_Resize_CancelledChangesNothing()
    {
        var eventos = Eventos();
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, eventos).Add(c => c.OnEventResize, a => a.Cancel = true));
        var clave = Clave(EventosEnviados(OpcionesDeCreacion())[1]);

        var aceptado = await cut.InvokeAsync(() => cut.Instance.NotifyEventChange("resize", clave, "2026-11-16", "2026-11-21", true));

        Assert.False(aceptado);
        Assert.Equal(new DateTime(2026, 11, 19), eventos[1].End);
    }

    [Fact]
    public async Task Js_Drag_UtcEvent_StaysUtcAndBecomesAllDay()
    {
        var evento = new CalendarEvent { Title = "UTC", Start = new DateTime(2026, 11, 12, 9, 0, 0, DateTimeKind.Utc) };
        var cut = Render<EventCalendar>(p => p.Add(c => c.Events, new[] { evento }));
        Assert.Equal("2026-11-12T09:00:00Z", EventosEnviados(OpcionesDeCreacion())[0]["start"]);
        var clave = Clave(EventosEnviados(OpcionesDeCreacion())[0]);

        Assert.True(await cut.InvokeAsync(() => cut.Instance.NotifyEventChange("drop", clave, "2026-11-13T11:00:00+01:00", null, false)));
        Assert.Equal(new DateTime(2026, 11, 13, 10, 0, 0, DateTimeKind.Utc), evento.Start);
        Assert.Equal(DateTimeKind.Utc, evento.Start.Kind);

        Assert.True(await cut.InvokeAsync(() => cut.Instance.NotifyEventChange("drop", clave, "2026-11-15", null, true)));
        Assert.True(evento.AllDay);
        Assert.Equal(new DateTime(2026, 11, 15), evento.Start);
    }

    [Fact]
    public async Task Js_EventsByRange_ProviderWithRangeAndOwnKeys()
    {
        CalendarEventsRequest? peticion = null;
        CalendarEvent? pulsado = null;
        var cargado = new CalendarEvent { Title = "Del servidor", Start = new DateTime(2026, 11, 10, 9, 0, 0), Color = Color.Info };
        var cut = Render<EventCalendar>(p => p
            .Add(c => c.EventsProvider, r => { peticion = r; return ValueTask.FromResult<IEnumerable<CalendarEvent>>([cargado]); })
            .Add(c => c.OnEventClick, a => pulsado = a.Event));

        var datos = await cut.InvokeAsync(() => cut.Instance.FetchEvents("2026-10-26T00:00:00+01:00", "2026-12-07T00:00:00+01:00"));

        Assert.Equal(new DateTime(2026, 10, 26), peticion!.Value.Start);
        Assert.Equal(new DateOnly(2026, 12, 7), peticion.Value.EndDate);
        Assert.False(peticion.Value.CancellationToken.IsCancellationRequested);
        var dato = Assert.Single(datos);
        Assert.Equal("2026-11-10T09:00:00", dato["start"]);
        Assert.Equal(new[] { "p4b-calendar-event", "p4b-calendar-event-info" }, dato["classNames"]);
        await cut.InvokeAsync(() => cut.Instance.NotifyEventClick(Clave(dato)));
        Assert.Same(cargado, pulsado);
    }

    [Fact]
    public async Task Js_EventsByRange_NewRequestCancelsPrevious()
    {
        var tokens = new List<CancellationToken>();
        var primera = new TaskCompletionSource<IEnumerable<CalendarEvent>>();
        var cut = Render<EventCalendar>(p => p.Add(c => c.EventsProvider, r =>
        {
            tokens.Add(r.CancellationToken);
            return tokens.Count == 1 ? new ValueTask<IEnumerable<CalendarEvent>>(primera.Task) : ValueTask.FromResult<IEnumerable<CalendarEvent>>([]);
        }));

        var lenta = cut.InvokeAsync(() => cut.Instance.FetchEvents("2026-11-01", "2026-12-01"));
        await cut.InvokeAsync(() => cut.Instance.FetchEvents("2026-12-01", "2027-01-01"));
        Assert.True(tokens[0].IsCancellationRequested);
        primera.SetResult([]);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => lenta);
    }

    [Fact]
    public async Task Js_WithoutProvider_Empty()
    {
        var cut = Render<EventCalendar>();
        Assert.Empty(await cut.InvokeAsync(() => cut.Instance.FetchEvents("2026-11-01", "2026-12-01")));
    }

    // ---------------------------------------------------------------------------------------------------
    // Theme and disposal
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task ThemeState_OnChange_NotifiesCalendar()
    {
        var cut = Render<EventCalendar>();
        var tema = Services.GetService(typeof(Phydelta.Ph4Blazor.ThemeState)) as Phydelta.Ph4Blazor.ThemeState;
        Assert.NotNull(tema);
        JSInterop.Mode = JSRuntimeMode.Loose; // The theme saves the choice with its own JS.

        await cut.InvokeAsync(() => tema.SetColorSchemeAsync(Phydelta.Ph4Blazor.ColorScheme.Dark));

        cut.WaitForAssertion(() => Assert.NotEmpty(_calendario.Invocations[EventCalendar.ThemeChangedFunction]));
    }

    [Fact]
    public async Task Dispose_DestroysCalendarAndToleratesDisconnection()
    {
        var cut = Render<EventCalendar>();
        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());

        Assert.Single(_calendario.Invocations[EventCalendar.DisposeFunction]);
        // After disposing, nothing reaches JS or the handlers.
        await cut.InvokeAsync(cut.Instance.NextAsync);
        Assert.Empty(_calendario.Invocations[EventCalendar.CommandFunction]);
        Assert.False(await cut.InvokeAsync(() => cut.Instance.NotifyEventChange("drop", "s1", "2026-11-01", null, true)));
        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());
    }

    [Fact]
    public async Task Dispose_ClosedCircuit_DoesNotThrow()
    {
        var modulo = new ModuloDesconectado();
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Render<EventCalendar>();
        // Replaces the calendar with one that throws JSDisconnectedException.
        typeof(EventCalendar).GetField("_handle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(cut.Instance, modulo);

        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());
        Assert.True(modulo.Llamado);
    }

    private sealed class ModuloDesconectado : IJSObjectReference
    {
        public bool Llamado { get; private set; }

        public ValueTask DisposeAsync() => throw new JSDisconnectedException("cerrado");

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        {
            Llamado = true;
            throw new JSDisconnectedException("cerrado");
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Llamado = true;
            throw new JSDisconnectedException("cerrado");
        }
    }
}
