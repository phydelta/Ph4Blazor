using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.Gantt;

/// <summary>
/// Gantt chart on <a href="https://dhtmlx.com/docs/products/dhtmlxGantt/">DHTMLX Gantt</a> Community Edition (MIT) with the
/// theme's look: tasks with hierarchy (<see cref="GanttTask.ParentId"/>), summaries and milestones, dependencies
/// (<see cref="Links"/>), zoomable time scales, and dragging of bars, progress and new links with callbacks that can cancel
/// the change.
/// </summary>
/// <remarks>
/// <para><b>Data.</b> <see cref="Tasks"/> and <see cref="Links"/> are sent again when the collection changes (another
/// instance); after changing them in place, call <see cref="RefreshAsync"/>. A reload keeps the branches the user expanded
/// or collapsed and the scroll position. Dates are days with an exclusive end (<see cref="GanttTask"/>); summary tasks keep
/// the dates given. The handlers receive the instances the application passed. Tasks and links only change through
/// .NET: DHTMLX's keyboard shortcuts and dialogs that would delete, add or move tasks are disabled.</para>
/// <para><b>Editing.</b> DHTMLX's own editor (the lightbox) is disabled: double-clicking a task or pressing Enter on it
/// raises <see cref="OnTaskOpen"/> (also in read-only charts and tasks), so the application opens its own form (for
/// example a <c>Modal</c>). Dragging a bar
/// raises <see cref="OnTaskChange"/>; drawing a link, <see cref="OnLinkAdd"/> (only allowed when it has a handler);
/// double-clicking a link, <see cref="OnLinkDoubleClick"/> instead of DHTMLX's confirmation to delete it.
/// <see cref="ReadOnly"/> disables all dragging; <see cref="GanttTask.ReadOnly"/> disables it for one task.</para>
/// <para><b>Toolbar.</b> Blazor paints it with the classes of <see cref="IGanttStyleProvider"/>: "Today" (es: "Hoy") and a
/// group with the scales of <see cref="Scales"/> (<c>aria-pressed</c> on the current one). It is hidden with
/// <see cref="ShowToolbar"/>; <see cref="Scale"/> and <see cref="ScrollToTodayAsync"/> do the same from outside.</para>
/// <para><b>Language.</b> DHTMLX's language (month names, durations) comes from <see cref="Locale"/> or, if not given, from
/// the language of the culture of the texts (<see cref="CultureInfo.CurrentUICulture"/> or that of a
/// <see cref="Ph4Culture"/>); unknown languages fall back to English. Column headers and the toolbar use the texts of
/// <see cref="IPh4Texts"/> (ADR-007).</para>
/// <para><b>Theme.</b> The package stylesheet (<c>css/gantt.css</c>) gives DHTMLX's variables (<c>--dhx-gantt-*</c>) the
/// theme's colors (<c>--p4b-theme-*</c>, with <c>--bs-*</c> fallback), so it follows light/dark mode without JS. When
/// <see cref="ThemeState"/> changes (RTL, collapsed side menu) the chart rereads the direction and recalculates its size.
/// The module links the stylesheet and DHTMLX's if the page does not already have them.</para>
/// <para><b>Render modes.</b> It requires interactivity. In <b>Static SSR</b> it does not load DHTMLX nor paint controls: it
/// shows a notice and a table of the tasks (name, start, end, duration and progress) in tree order. In
/// <b>prerendering</b> it paints the toolbar and an empty placeholder; DHTMLX (module <c>GanttChart.razor.js</c>) is loaded
/// on the first interactive render.</para>
/// <para><b>CSP.</b> Everything is served from the same origin, without <c>eval</c> nor <c>&lt;style&gt;</c>, but DHTMLX
/// writes <c>style="…"</c> attributes in the HTML it generates: it needs <c>style-src-attr 'unsafe-inline'</c>, which the
/// recommended policy of <c>docs/csp.md</c> already includes. Texts of tasks are escaped.</para>
/// </remarks>
public partial class GanttChart : Ph4ComponentBase, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Integrations.Gantt/GanttChart.razor.js";
    internal const string CreateFunction = "create";
    internal const string SetDataFunction = "setData";
    internal const string SetOptionsFunction = "setOptions";
    internal const string ShowDateFunction = "showDate";
    internal const string ShowTaskFunction = "showTask";
    internal const string ThemeChangedFunction = "themeChanged";
    internal const string DisposeFunction = "dispose";
    internal const string DateFormat = "yyyy-MM-dd";

    private static readonly GanttScale[] DefaultScales =
        [GanttScale.Day, GanttScale.Week, GanttScale.Month, GanttScale.Quarter, GanttScale.Year];

    private static long _siguienteId;

    private readonly string _generatedId = $"p4b-gantt-{Interlocked.Increment(ref _siguienteId)}";
    private Dictionary<string, GanttTask> _tasks = new(StringComparer.Ordinal);
    private Dictionary<string, GanttLink> _links = new(StringComparer.Ordinal);
    private long _siguienteEnlace;
    private ElementReference _element;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private ThemeState? _themeState;
    private IEnumerable<GanttTask>? _sentTasks;
    private IEnumerable<GanttLink>? _sentLinks;
    private GanttScale _scale;
    private GanttScale? _lastScaleParameter;
    private string? _sentOptions;
    private bool _drawn;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>Tasks of the chart. Each <see cref="GanttTask.Id"/> must be unique.</summary>
    [Parameter] public IEnumerable<GanttTask>? Tasks { get; set; }

    /// <summary>Dependencies between the tasks. Links to tasks that are not in <see cref="Tasks"/> are ignored.</summary>
    [Parameter] public IEnumerable<GanttLink>? Links { get; set; }

    /// <summary>Time scale of the timeline (<see cref="GanttScale.Day"/> by default). Two-way with <c>@bind-Scale</c>.</summary>
    [Parameter] public GanttScale Scale { get; set; }

    /// <summary>Raised when the user picks another scale in the toolbar.</summary>
    [Parameter] public EventCallback<GanttScale> ScaleChanged { get; set; }

    /// <summary>Scales offered in the toolbar, in this order (all of them by default; with one, no group is shown).</summary>
    [Parameter] public IReadOnlyList<GanttScale>? Scales { get; set; }

    /// <summary>Whether nothing can be dragged (bars, progress or links).</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Whether the grid of tasks (name, start, duration) is shown to the left of the timeline (<see langword="true"/> by default).</summary>
    [Parameter] public bool ShowGrid { get; set; } = true;

    /// <summary>Width of the grid in CSS pixels (360 by default).</summary>
    [Parameter] public int? GridWidth { get; set; }

    /// <summary>Height of each row in CSS pixels (DHTMLX's, 36, by default).</summary>
    [Parameter] public int? RowHeight { get; set; }

    /// <summary>
    /// Height of the chart as a CSS length (for example <c>"32rem"</c>), with scroll inside. Without it, the chart grows
    /// with its rows.
    /// </summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>First day of the timeline. Without it (and without <see cref="EndDate"/>), the range fits the tasks.</summary>
    [Parameter] public DateTime? StartDate { get; set; }

    /// <summary>Day after the last one of the timeline (exclusive end). Only used together with <see cref="StartDate"/>.</summary>
    [Parameter] public DateTime? EndDate { get; set; }

    /// <summary>DHTMLX language code (for example <c>"es"</c>). Without it, the language of the culture of the texts.</summary>
    [Parameter] public string? Locale { get; set; }

    /// <summary>Whether the toolbar is shown (<see langword="true"/> by default).</summary>
    [Parameter] public bool ShowToolbar { get; set; } = true;

    /// <summary>Accessible name of the chart. Default: "Gantt chart" (es: "Diagrama de Gantt").</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Accessible name of the toolbar. Default: "Gantt chart tools".</summary>
    [Parameter] public string? ToolbarLabel { get; set; }

    /// <summary>Text of the "Today" button.</summary>
    [Parameter] public string? TodayText { get; set; }

    /// <summary>Header of the column of names. Default: "Task" (es: "Tarea").</summary>
    [Parameter] public string? TaskNameText { get; set; }

    /// <summary>Header of the column of start dates. Default: "Start" (es: "Inicio").</summary>
    [Parameter] public string? StartText { get; set; }

    /// <summary>Header of the column of end dates (Static SSR table). Default: "End" (es: "Fin").</summary>
    [Parameter] public string? EndText { get; set; }

    /// <summary>Header of the column of durations. Default: "Duration" (es: "Duración").</summary>
    [Parameter] public string? DurationText { get; set; }

    /// <summary>Header of the column of progress (Static SSR table). Default: "Progress" (es: "Progreso").</summary>
    [Parameter] public string? ProgressText { get; set; }

    /// <summary>Notice of the Static SSR table.</summary>
    [Parameter] public string? StaticText { get; set; }

    /// <summary>Click on a task (bar or row).</summary>
    [Parameter] public EventCallback<GanttTaskEventArgs> OnTaskClick { get; set; }

    /// <summary>
    /// Double click on a task or Enter on its row (also with <see cref="ReadOnly"/> or <see cref="GanttTask.ReadOnly"/>):
    /// the place to open the application's editor or a detail view.
    /// </summary>
    [Parameter] public EventCallback<GanttTaskEventArgs> OnTaskOpen { get; set; }

    /// <summary>A bar was dragged (moved, resized or its progress changed); it can be cancelled.</summary>
    [Parameter] public EventCallback<GanttTaskChangeEventArgs> OnTaskChange { get; set; }

    /// <summary>A link was drawn between two tasks; it can be cancelled. Without a handler, links cannot be drawn.</summary>
    [Parameter] public EventCallback<GanttLinkAddEventArgs> OnLinkAdd { get; set; }

    /// <summary>Double click on a link (for example, to ask whether to delete it).</summary>
    [Parameter] public EventCallback<GanttLinkEventArgs> OnLinkDoubleClick { get; set; }

    /// <summary>Current scale (that of <see cref="Scale"/> or the last one picked in the toolbar).</summary>
    public GanttScale CurrentScale => _scale;

    private string CanvasId => $"{Id ?? _generatedId}-chart";

    private string Label => AriaLabel ?? GetText(Ph4TextKeys.GanttChartLabel);

    private IReadOnlyList<GanttScale> CurrentScales => Scales is { Count: > 0 } ? Scales : DefaultScales;

    internal string EffectiveLocale
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Locale))
            {
                return Locale.Trim().ToLowerInvariant();
            }

            var idioma = UICulture.TwoLetterISOLanguageName;
            return string.IsNullOrEmpty(idioma) || idioma == "iv" ? "en" : idioma.ToLowerInvariant();
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _scale = Scale;
        _lastScaleParameter = Scale;
        _themeState = Services.GetService<ThemeState>();
        if (_themeState is not null)
        {
            _themeState.Changed += OnThemeChanged;
        }
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (_lastScaleParameter != Scale)
        {
            _lastScaleParameter = Scale;
            _scale = Scale;
        }

        if (_handle is null)
        {
            return;
        }

        if (!ReferenceEquals(_sentTasks, Tasks) || !ReferenceEquals(_sentLinks, Links))
        {
            await RefreshAsync();
        }

        await SendOptionsIfChangedAsync();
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
            var opciones = BuildOptions();
            _sentOptions = Signature(opciones);
            opciones["data"] = SerializeData();
            _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _callbacks, opciones);
            if (_disposed)
            {
                await DisposeHandleAsync();
                return;
            }

            _drawn = true;

            // What changed while the module was loading and the chart was being created (new Tasks/Links, scale picked in the
            // toolbar, ReadOnly…) was not sent because there was no handle yet: it is sent now.
            if (!ReferenceEquals(_sentTasks, Tasks) || !ReferenceEquals(_sentLinks, Links))
            {
                await RefreshAsync();
            }

            await SendOptionsIfChangedAsync();
            StateHasChanged();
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
            // Without DHTMLX the container keeps the placeholder (the toolbar does nothing).
        }
    }

    /// <summary>
    /// Sends <see cref="Tasks"/> and <see cref="Links"/> to the chart again: call it after changing the collections or their
    /// items in place (a new collection is sent without calling it). Expanded branches and the scroll position are kept.
    /// </summary>
    public async Task RefreshAsync()
    {
        if (_handle is null)
        {
            return;
        }

        await InvokeHandleAsync(SetDataFunction, SerializeData());
    }

    /// <summary>Scrolls the timeline to today.</summary>
    public Task ScrollToTodayAsync() => InvokeHandleAsync(ShowDateFunction, DateTime.Today.ToString(DateFormat, CultureInfo.InvariantCulture));

    /// <summary>Scrolls the timeline to a day.</summary>
    /// <param name="date">Day to show.</param>
    public Task ScrollToDateAsync(DateTime date) => InvokeHandleAsync(ShowDateFunction, date.ToString(DateFormat, CultureInfo.InvariantCulture));

    /// <summary>Expands the parents of a task and scrolls the chart to it.</summary>
    /// <param name="task">The task (one of <see cref="Tasks"/>).</param>
    public Task ShowTaskAsync(GanttTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return InvokeHandleAsync(ShowTaskFunction, task.Id);
    }

    private async Task SelectScaleAsync(GanttScale scale)
    {
        if (_scale == scale)
        {
            return;
        }

        _scale = scale;
        await SendOptionsIfChangedAsync();
        await ScaleChanged.InvokeAsync(scale);
    }

    private async Task SendOptionsIfChangedAsync()
    {
        if (_handle is null)
        {
            return;
        }

        var opciones = BuildOptions();
        var firma = Signature(opciones);
        if (firma != _sentOptions)
        {
            _sentOptions = firma;
            await InvokeHandleAsync(SetOptionsFunction, opciones);
        }
    }

    // DHTMLX options that can be changed after the chart is created (setOptions).
    internal Dictionary<string, object?> BuildOptions()
    {
        var opciones = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["locale"] = EffectiveLocale,
            ["scale"] = ScaleName(_scale),
            ["readOnly"] = ReadOnly,
            ["showGrid"] = ShowGrid,
            ["gridWidth"] = GridWidth is > 0 ? GridWidth : 360,
            ["rowHeight"] = RowHeight is > 0 ? RowHeight : null,
            ["height"] = string.IsNullOrWhiteSpace(Height) ? null : Height.Trim(),
            ["startDate"] = StartDate is { } inicio && EndDate is { } fin && fin > inicio ? inicio.ToString(DateFormat, CultureInfo.InvariantCulture) : null,
            ["endDate"] = StartDate is { } i2 && EndDate is { } f2 && f2 > i2 ? f2.ToString(DateFormat, CultureInfo.InvariantCulture) : null,
            ["firstDay"] = (int)Culture.DateTimeFormat.FirstDayOfWeek,
            ["taskNameText"] = TaskNameText ?? GetText(Ph4TextKeys.GanttTaskName),
            ["startText"] = StartText ?? GetText(Ph4TextKeys.GanttStart),
            ["durationText"] = DurationText ?? GetText(Ph4TextKeys.GanttDuration),
            ["hasTaskClick"] = OnTaskClick.HasDelegate,
            ["hasTaskOpen"] = OnTaskOpen.HasDelegate,
            ["hasLinkAdd"] = OnLinkAdd.HasDelegate,
            ["hasLinkDoubleClick"] = OnLinkDoubleClick.HasDelegate,
        };
        return opciones;
    }

    private static string Signature(Dictionary<string, object?> opciones) =>
        string.Join(";", opciones.OrderBy(o => o.Key, StringComparer.Ordinal)
            .Select(o => $"{o.Key}={Convert.ToString(o.Value, CultureInfo.InvariantCulture)}"));

    internal Dictionary<string, object?> SerializeData()
    {
        _sentTasks = Tasks;
        _sentLinks = Links;
        var tareas = new Dictionary<string, GanttTask>(StringComparer.Ordinal);
        foreach (var tarea in Tasks ?? [])
        {
            if (tarea is not null && !string.IsNullOrEmpty(tarea.Id) && !tareas.ContainsKey(tarea.Id))
            {
                tareas[tarea.Id] = tarea;
            }
        }

        var enlaces = new Dictionary<string, GanttLink>(StringComparer.Ordinal);
        foreach (var enlace in Links ?? [])
        {
            if (enlace is not null && !string.IsNullOrEmpty(enlace.Id) && !enlaces.ContainsKey(enlace.Id)
                && tareas.ContainsKey(enlace.SourceId) && tareas.ContainsKey(enlace.TargetId))
            {
                enlaces[enlace.Id] = enlace;
            }
        }

        _tasks = tareas;
        _links = enlaces;
        var padres = ValidParents(tareas);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            // Subtasks whose parent is missing (or forms a cycle) are shown at the top level.
            ["tasks"] = tareas.Values.Select(t => SerializeTask(t, padres[t.Id])).ToArray(),
            ["links"] = enlaces.Values.Select(SerializeLink).ToArray(),
        };
    }

    // Effective parent of each task: that of ParentId if it exists and does not form a cycle (A→B→A, or the task as its own
    // parent); otherwise null (top level). The first member of a cycle in the order of Tasks stays on top and the rest hang from it.
    internal static Dictionary<string, string?> ValidParents(IReadOnlyDictionary<string, GanttTask> tareas)
    {
        var padres = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var tarea in tareas.Values)
        {
            padres[tarea.Id] = tarea.ParentId is { } p && tareas.ContainsKey(p) && p != tarea.Id ? p : null;
        }

        foreach (var tarea in tareas.Values)
        {
            var vistos = new HashSet<string>(StringComparer.Ordinal) { tarea.Id };
            for (var actual = padres[tarea.Id]; actual is not null; actual = padres[actual])
            {
                if (!vistos.Add(actual))
                {
                    // Cycle: it is cut at this task.
                    padres[tarea.Id] = null;
                    break;
                }
            }
        }

        return padres;
    }

    private Dictionary<string, object?> SerializeTask(GanttTask tarea, string? padre)
    {
        var clases = new CssBuilder(StyleProvider.GanttTaskBar(tarea.Color)).AddClass(tarea.CssClass).Build();
        var datos = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["id"] = tarea.Id,
            ["text"] = tarea.Text ?? "",
            ["start"] = tarea.Start.ToString(DateFormat, CultureInfo.InvariantCulture),
            ["parent"] = padre,
            ["progress"] = double.IsFinite(tarea.Progress) ? Math.Clamp(tarea.Progress, 0, 1) : 0,
            ["type"] = TypeName(tarea.Type),
            ["open"] = tarea.Open,
            ["css"] = clases ?? "",
            ["readonly"] = tarea.ReadOnly,
        };
        if (tarea.Type == GanttTaskType.Milestone)
        {
            datos["duration"] = 0;
        }
        else
        {
            // A task whose end is on the same day as its start or before occupies at least one day.
            var fin = tarea.End.Date > tarea.Start.Date ? tarea.End : tarea.Start.Date.AddDays(1);
            datos["end"] = fin.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        return datos;
    }

    private static Dictionary<string, object?> SerializeLink(GanttLink enlace) => new(StringComparer.Ordinal)
    {
        ["id"] = enlace.Id,
        ["source"] = enlace.SourceId,
        ["target"] = enlace.TargetId,
        ["type"] = ((int)enlace.Type).ToString(CultureInfo.InvariantCulture),
        ["lag"] = enlace.Lag,
    };

    internal static string ScaleName(GanttScale scale) => scale switch
    {
        GanttScale.Week => "week",
        GanttScale.Month => "month",
        GanttScale.Quarter => "quarter",
        GanttScale.Year => "year",
        _ => "day",
    };

    internal static string ScaleTextKey(GanttScale scale) => scale switch
    {
        GanttScale.Week => Ph4TextKeys.GanttScaleWeek,
        GanttScale.Month => Ph4TextKeys.GanttScaleMonth,
        GanttScale.Quarter => Ph4TextKeys.GanttScaleQuarter,
        GanttScale.Year => Ph4TextKeys.GanttScaleYear,
        _ => Ph4TextKeys.GanttScaleDay,
    };

    private static string TypeName(GanttTaskType type) => type switch
    {
        GanttTaskType.Project => "project",
        GanttTaskType.Milestone => "milestone",
        _ => "task",
    };

    private static GanttLinkType LinkType(string? type) => type switch
    {
        "1" => GanttLinkType.StartToStart,
        "2" => GanttLinkType.FinishToFinish,
        "3" => GanttLinkType.StartToFinish,
        _ => GanttLinkType.FinishToStart,
    };

    // Static SSR table: tree order (parents before their children, siblings in the order of Tasks), with the same effective
    // parents as the interactive mode (ValidParents).
    private List<(GanttTask Task, int Level)>? StaticRows
    {
        get
        {
            var tareas = new Dictionary<string, GanttTask>(StringComparer.Ordinal);
            foreach (var tarea in Tasks ?? [])
            {
                if (tarea is not null && !string.IsNullOrEmpty(tarea.Id))
                {
                    tareas.TryAdd(tarea.Id, tarea);
                }
            }

            if (tareas.Count == 0)
            {
                return null;
            }

            var padres = ValidParents(tareas);
            var hijos = tareas.Values.ToLookup(t => padres[t.Id]);
            var filas = new List<(GanttTask, int)>(tareas.Count);
            void Recorrer(string? padre, int nivel)
            {
                foreach (var tarea in hijos[padre])
                {
                    filas.Add((tarea, nivel));
                    Recorrer(tarea.Id, nivel + 1);
                }
            }

            Recorrer(null, 0);
            return filas;
        }
    }

    private static DateTime LastDay(GanttTask tarea) =>
        tarea.End.Date > tarea.Start.Date ? tarea.End.Date.AddDays(-1) : tarea.Start.Date;

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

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
    // Calls from GanttChart.razor.js
    // ---------------------------------------------------------------------------------------------------

    internal async Task NotifyTaskClick(string id)
    {
        if (!_disposed && _tasks.TryGetValue(id, out var tarea))
        {
            await OnTaskClick.InvokeAsync(new GanttTaskEventArgs(tarea));
        }
    }

    internal async Task NotifyTaskOpen(string id)
    {
        if (!_disposed && _tasks.TryGetValue(id, out var tarea))
        {
            await OnTaskOpen.InvokeAsync(new GanttTaskEventArgs(tarea));
        }
    }

    internal async Task<bool> NotifyTaskChange(string id, string mode, string start, string end, double progress)
    {
        if (_disposed || !_tasks.TryGetValue(id, out var tarea))
        {
            return false;
        }

        var tipo = mode switch
        {
            "resize" => GanttTaskChangeKind.Resize,
            "progress" => GanttTaskChangeKind.Progress,
            _ => GanttTaskChangeKind.Move,
        };
        var inicio = ParseDate(start, tarea.Start.Kind);
        // A milestone has no end of its own: it gets the same day as the start so that End does not keep the old value.
        var fin = tarea.Type == GanttTaskType.Milestone ? inicio : ParseDate(end, tarea.End.Kind);
        var progreso = double.IsFinite(progress) ? Math.Clamp(progress, 0, 1) : tarea.Progress;
        var args = new GanttTaskChangeEventArgs(tarea, tipo, inicio, fin, progreso);
        await OnTaskChange.InvokeAsync(args);
        if (args.Cancel || _disposed)
        {
            return false;
        }

        tarea.Start = inicio;
        tarea.End = fin;
        tarea.Progress = progreso;
        return true;
    }

    internal async Task<string?> NotifyLinkAdd(string source, string target, string type)
    {
        if (_disposed || !OnLinkAdd.HasDelegate || !_tasks.TryGetValue(source, out var origen)
            || !_tasks.TryGetValue(target, out var destino))
        {
            return null;
        }

        string id;
        do
        {
            id = $"p4b-link-{++_siguienteEnlace}";
        }
        while (_links.ContainsKey(id));

        var enlace = new GanttLink { Id = id, SourceId = source, TargetId = target, Type = LinkType(type) };
        var args = new GanttLinkAddEventArgs(enlace, origen, destino);
        await OnLinkAdd.InvokeAsync(args);
        if (args.Cancel || _disposed)
        {
            return null;
        }

        _links[id] = enlace;
        return id;
    }

    internal async Task NotifyLinkDoubleClick(string id)
    {
        if (!_disposed && _links.TryGetValue(id, out var enlace))
        {
            await OnLinkDoubleClick.InvokeAsync(new GanttLinkEventArgs(enlace));
        }
    }

    private static DateTime ParseDate(string value, DateTimeKind kind) =>
        DateTime.SpecifyKind(DateTime.ParseExact(value, DateFormat, CultureInfo.InvariantCulture), kind);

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

        await DisposeHandleAsync();
        _callbacks?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(GanttChart owner)
    {
        /// <summary>Click on a task (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifyTaskClick(string id) => owner.NotifyTaskClick(id);

        /// <summary>Double click or Enter on a task (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifyTaskOpen(string id) => owner.NotifyTaskOpen(id);

        /// <summary>A bar was dragged; returns whether it is accepted (do not call it yourself).</summary>
        [JSInvokable]
        public Task<bool> NotifyTaskChange(string id, string mode, string start, string end, double progress) =>
            owner.NotifyTaskChange(id, mode, start, end, progress);

        /// <summary>A link was drawn; returns its identifier or <see langword="null"/> if rejected (do not call it yourself).</summary>
        [JSInvokable]
        public Task<string?> NotifyLinkAdd(string source, string target, string type) => owner.NotifyLinkAdd(source, target, type);

        /// <summary>Double click on a link (do not call it yourself).</summary>
        [JSInvokable]
        public Task NotifyLinkDoubleClick(string id) => owner.NotifyLinkDoubleClick(id);
    }
}
