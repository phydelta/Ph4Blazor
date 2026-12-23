using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Integrations.Gantt;

namespace Phydelta.Ph4Blazor.Tests.IntegrationGantt;

/// <summary>
/// GanttChart (#152): Static SSR table, options and data that DHTMLX receives (simulated JS), toolbar,
/// calls from JS ([JSInvokable] direct), render modes and disposal.
/// </summary>
public class GanttChartTests : Ph4BlazorTestContext
{
    private readonly BunitJSModuleInterop _modulo;
    private readonly BunitJSModuleInterop _gantt;

    public GanttChartTests()
    {
        _modulo = JSInterop.SetupModule(GanttChart.ModulePath);
        _gantt = _modulo.SetupModule(i => i.Identifier == GanttChart.CreateFunction);
        foreach (var funcion in new[]
                 {
                     GanttChart.SetDataFunction, GanttChart.SetOptionsFunction, GanttChart.ShowDateFunction,
                     GanttChart.ShowTaskFunction, GanttChart.ThemeChangedFunction, GanttChart.DisposeFunction,
                 })
        {
            _gantt.SetupVoid(funcion, _ => true).SetVoidResult();
        }
    }

    private static GanttTask T(string id, string texto, DateTime inicio, DateTime fin, string? padre = null) =>
        new() { Id = id, Text = texto, Start = inicio, End = fin, ParentId = padre };

    // Tasks in deliberately unsorted order: children before parents.
    private static List<GanttTask> Arbol() =>
    [
        new() { Id = "a1", Text = "Subtarea", ParentId = "a", Start = new DateTime(2026, 11, 17), End = new DateTime(2026, 11, 19), Progress = 1 },
        new() { Id = "a", Text = "Fase A", ParentId = "p", Start = new DateTime(2026, 11, 16), End = new DateTime(2026, 11, 20), Progress = 0.5 },
        new() { Id = "p", Text = "Proyecto", Type = GanttTaskType.Project, Start = new DateTime(2026, 11, 16), End = new DateTime(2026, 11, 30) },
        new() { Id = "h", Text = "Entrega", ParentId = "p", Type = GanttTaskType.Milestone, Start = new DateTime(2026, 11, 25), End = new DateTime(2026, 11, 30) },
        new() { Id = "a2", Text = "Detalle", ParentId = "a1", Start = new DateTime(2026, 11, 17), End = new DateTime(2026, 11, 18) },
        new() { Id = "a3", Text = "Detalle profundo", ParentId = "a2", Start = new DateTime(2026, 11, 17), End = new DateTime(2026, 11, 18) },
    ];

    private Dictionary<string, object?> OpcionesDeCreacion() =>
        Assert.IsType<Dictionary<string, object?>>(_modulo.Invocations[GanttChart.CreateFunction].Single().Arguments[2]);

    private static Dictionary<string, object?>[] TareasEnviadas(Dictionary<string, object?> opcionesODatos)
    {
        var datos = opcionesODatos.TryGetValue("data", out var d) ? (Dictionary<string, object?>)d! : opcionesODatos;
        return Assert.IsType<Dictionary<string, object?>[]>(datos["tasks"]);
    }

    private static Dictionary<string, object?>[] EnlacesEnviados(Dictionary<string, object?> opcionesODatos)
    {
        var datos = opcionesODatos.TryGetValue("data", out var d) ? (Dictionary<string, object?>)d! : opcionesODatos;
        return Assert.IsType<Dictionary<string, object?>[]>(datos["links"]);
    }

    private GanttChart.JsCallbacks Callbacks() =>
        ((DotNetObjectReference<GanttChart.JsCallbacks>)_modulo.Invocations[GanttChart.CreateFunction].Single().Arguments[1]!).Value;

    private static string Normalizar(string texto) => texto.Replace('\u00A0', ' ').Replace('\u202F', ' ').Trim();

    // ---------------------------------------------------------------------------------------------------
    // Static SSR
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_Table_TreeOrderWithIndentation()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()).Add(c => c.Class, "extra"));

        cut.Find("div").ShouldHaveClasses("p4b-gantt", "p4b-gantt-static", "extra").ShouldHaveRole("region");
        var filas = cut.FindAll("tbody tr");
        Assert.Equal(new[] { "Proyecto", "Fase A", "Subtarea", "Detalle", "Detalle profundo", "Entrega" },
            filas.Select(f => f.QuerySelector("th")!.TextContent.Trim()));
        Assert.Null(filas[0].QuerySelector("th")!.GetAttribute("class"));
        filas[1].QuerySelector("th")!.ShouldHaveClasses("ps-3");
        filas[2].QuerySelector("th")!.ShouldHaveClasses("ps-4");
        filas[3].QuerySelector("th")!.ShouldHaveClasses("ps-5");
        filas[4].QuerySelector("th")!.ShouldHaveClasses("ps-5");
        filas[5].QuerySelector("th")!.ShouldHaveClasses("ps-3");
        Assert.Equal(new[] { "Tarea", "Inicio", "Fin", "Duración", "Progreso" },
            cut.FindAll("thead th").Select(th => th.TextContent.Trim()));
        Assert.Contains("necesita JavaScript", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("button"));
        Assert.Empty(cut.FindAll("[role=toolbar]"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_Rows_DatesDurationAndProgressWithCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()));

        var fase = cut.FindAll("tbody tr")[1].QuerySelectorAll("td");
        Assert.Equal("2026-11-16", fase[0].QuerySelector("time")!.GetAttribute("datetime"));
        Assert.Equal("16/11/2026", fase[0].TextContent.Trim());
        // The end is exclusive: the last day is the 19th.
        Assert.Equal("2026-11-19", fase[1].QuerySelector("time")!.GetAttribute("datetime"));
        Assert.Equal("19/11/2026", fase[1].TextContent.Trim());
        Assert.Equal("4", fase[2].TextContent.Trim());
        var progreso = Normalizar(fase[3].TextContent);
        Assert.Contains("50", progreso, StringComparison.Ordinal);
        Assert.Contains("%", progreso, StringComparison.Ordinal);
    }

    [Fact]
    public void StaticSsr_UsCulture_FormatAndPercentage()
    {
        using var _ = new CulturaDePrueba("en-US");
        UsarStaticSsr();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()));

        var fase = cut.FindAll("tbody tr")[1].QuerySelectorAll("td");
        Assert.Equal("11/16/2026", fase[0].TextContent.Trim());
        Assert.Equal("11/19/2026", fase[1].TextContent.Trim());
        Assert.Equal("50%", Normalizar(fase[3].TextContent));
        Assert.Equal(new[] { "Task", "Start", "End", "Duration", "Progress" },
            cut.FindAll("thead th").Select(th => th.TextContent.Trim()));
    }

    [Fact]
    public void StaticSsr_Milestone_NoEndDateAndZeroDuration()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()));

        var hito = cut.FindAll("tbody tr").Single(f => f.QuerySelector("th")!.TextContent.Trim() == "Entrega").QuerySelectorAll("td");
        Assert.Equal("2026-11-25", hito[0].QuerySelector("time")!.GetAttribute("datetime"));
        Assert.Equal(string.Empty, hito[1].TextContent.Trim());
        Assert.Null(hito[1].QuerySelector("time"));
        Assert.Equal("0", hito[2].TextContent.Trim());
    }

    [Fact]
    public void StaticSsr_Texts_Customized()
    {
        UsarStaticSsr();
        var cut = Render<GanttChart>(p => p
            .Add(c => c.Tasks, Arbol())
            .Add(c => c.StaticText, "Sin JS.")
            .Add(c => c.TaskNameText, "N")
            .Add(c => c.StartText, "I")
            .Add(c => c.EndText, "F")
            .Add(c => c.DurationText, "D")
            .Add(c => c.ProgressText, "P")
            .Add(c => c.AriaLabel, "Plan"));

        Assert.Contains("Sin JS.", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(new[] { "N", "I", "F", "D", "P" }, cut.FindAll("thead th").Select(th => th.TextContent.Trim()));
        cut.Find("[role=region]").ShouldHaveAria("label", "Plan");
    }

    [Theory]
    [InlineData("es-ES", "Sin tareas")]
    [InlineData("en-US", "No tasks")]
    public void StaticSsr_NoTasks_Notice(string cultura, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);
        UsarStaticSsr();
        var cut = Render<GanttChart>();

        Assert.Contains(esperado, cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    public void StaticSsr_ParentIdCycle_DoesNotHangOrLoseTasks()
    {
        UsarStaticSsr();
        var tareas = new List<GanttTask>
        {
            T("x", "X", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "y"),
            T("y", "Y", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "x"),
            T("z", "Z", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "z"),
            T("r", "Raíz", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3)),
        };
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        var nombres = cut.FindAll("tbody tr").Select(f => f.QuerySelector("th")!.TextContent.Trim()).ToList();
        Assert.Equal(4, nombres.Count);
        // The x↔y cycle is cut at the first task (x stays on top and y hangs from it); a task that is its own parent goes
        // to the top level. Same parents as in interactive mode (GanttChart.ValidParents).
        Assert.Equal(new[] { "X", "Y", "Z", "Raíz" }, nombres);
        Assert.Equal("Y", Assert.Single(cut.FindAll("tbody th[class]")).TextContent.Trim());
    }

    [Fact]
    public void Data_ParentIdCycle_IsCutAsInStaticSsr()
    {
        var tareas = new List<GanttTask>
        {
            T("x", "X", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "y"),
            T("y", "Y", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "x"),
            T("z", "Z", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "z"),
            T("a", "A", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "c"),
            T("b", "B", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "a"),
            T("c", "C", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3), padre: "b"),
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        var padres = TareasEnviadas(OpcionesDeCreacion()).ToDictionary(t => (string)t["id"]!, t => (string?)t["parent"]);
        Assert.Null(padres["x"]);
        Assert.Equal("x", padres["y"]);
        Assert.Null(padres["z"]);
        // Three-task cycle: it is cut at "a", the first in the order of Tasks.
        Assert.Null(padres["a"]);
        Assert.Equal("a", padres["b"]);
        Assert.Equal("b", padres["c"]);
    }

    [Fact]
    public void StaticSsr_DuplicateAndEmptyIds_AreIgnored()
    {
        UsarStaticSsr();
        var tareas = new List<GanttTask>
        {
            T("d", "Primera", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3)),
            T("d", "Repetida", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3)),
            T("", "SinId", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3)),
        };
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        Assert.Equal(new[] { "Primera" }, cut.FindAll("tbody tr th").Select(th => th.TextContent.Trim()));
    }

    [Fact]
    public void StaticSsr_TaskText_IsEscaped()
    {
        UsarStaticSsr();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks,
            [T("e", "<b>negrita</b>", new DateTime(2026, 11, 2), new DateTime(2026, 11, 3))]));

        Assert.Empty(cut.FindAll("tbody b"));
        Assert.Equal("<b>negrita</b>", cut.Find("tbody th").TextContent);
    }

    // ---------------------------------------------------------------------------------------------------
    // Interactive render and options
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Interactive_ContainerAndToolbar()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var cut = Render<GanttChart>(p => p.Add(c => c.Id, "plan").Add(c => c.Class, "mi-gantt"));

        cut.Find("#plan").ShouldHaveClasses("p4b-gantt", "mi-gantt").ShouldHaveNoDuplicateClasses().ShouldHaveRole("region")
            .ShouldHaveAria("label", "Diagrama de Gantt");
        Assert.DoesNotContain("p4b-gantt-static", cut.Find("#plan").ClassName, StringComparison.Ordinal);
        cut.Find("[role=toolbar]").ShouldHaveClasses("p4b-gantt-toolbar").ShouldHaveAria("label", "Herramientas del diagrama de Gantt")
            .ShouldHaveAria("controls", "plan-chart");
        Assert.NotNull(cut.Find("#plan-chart"));
        Assert.Equal("Hoy", cut.Find("[role=toolbar] > button").TextContent.Trim());
        cut.Find("[role=group]").ShouldHaveAria("label", "Escala de tiempo");
        var escalas = cut.FindAll("[role=group] button");
        Assert.Equal(new[] { "Días", "Semanas", "Meses", "Trimestres", "Años" }, escalas.Select(b => b.TextContent.Trim()));
        escalas[0].ShouldHaveAria("pressed", "true").ShouldHaveClasses("active");
        Assert.All(escalas.Skip(1), b => b.ShouldHaveAria("pressed", "false").ShouldNotHaveClasses("active"));
        Assert.Equal(new[] { "day", "week", "month", "quarter", "year" }, escalas.Select(b => b.GetAttribute("data-p4b-scale")));
    }

    [Fact]
    public void Render_English_Texts()
    {
        using var _ = new CulturaDePrueba("en-US");
        var cut = Render<GanttChart>(p => p.Add(c => c.Scales, [GanttScale.Month, GanttScale.Year]));

        Assert.Equal("Today", cut.Find("[role=toolbar] > button").TextContent.Trim());
        Assert.Equal(new[] { "Months", "Years" }, cut.FindAll("[role=group] button").Select(b => b.TextContent.Trim()));
        cut.Find("[role=region]").ShouldHaveAria("label", "Gantt chart");
    }

    [Fact]
    public void Render_ClassStyleAndAttributes_MergeTogether()
    {
        var cut = Render<GanttChart>(p => p
            .Add(c => c.Style, "min-height: 10rem")
            .AddUnmatched("data-prueba", "1")
            .AddUnmatched("aria-label", "Plan"));

        var raiz = cut.Find(".p4b-gantt");
        Assert.Equal("min-height: 10rem", raiz.GetAttribute("style"));
        Assert.Equal("1", raiz.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Create_ImportsModuleAndCallsCreateWithElementCallbacksAndOptions()
    {
        Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()));

        Assert.Equal(GanttChart.ModulePath, Assert.Single(JSInterop.Invocations, i => i.Identifier == "import").Arguments[0]);
        var creacion = Assert.Single(_modulo.Invocations[GanttChart.CreateFunction]);
        Assert.Equal(3, creacion.Arguments.Count);
        Assert.IsType<ElementReference>(creacion.Arguments[0]);
        Assert.IsType<DotNetObjectReference<GanttChart.JsCallbacks>>(creacion.Arguments[1]);
        Assert.IsType<Dictionary<string, object?>>(creacion.Arguments[2]);
    }

    [Fact]
    public void Create_SpanishCulture_LocaleAndColumnTexts()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Render<GanttChart>();

        var o = OpcionesDeCreacion();
        Assert.Equal("es", o["locale"]);
        Assert.Equal("day", o["scale"]);
        Assert.Equal(false, o["readOnly"]);
        Assert.Equal(true, o["showGrid"]);
        Assert.Equal(360, o["gridWidth"]);
        Assert.Null(o["rowHeight"]);
        Assert.Null(o["height"]);
        Assert.Null(o["startDate"]);
        Assert.Null(o["endDate"]);
        Assert.Equal(1, o["firstDay"]);
        Assert.Equal("Tarea", o["taskNameText"]);
        Assert.Equal("Inicio", o["startText"]);
        Assert.Equal("Duración", o["durationText"]);
        Assert.Equal(false, o["hasTaskClick"]);
        Assert.Equal(false, o["hasTaskOpen"]);
        Assert.Equal(false, o["hasLinkAdd"]);
        Assert.Equal(false, o["hasLinkDoubleClick"]);
    }

    [Fact]
    public void Create_InvariantCulture_EnglishLocale()
    {
        using var _ = new CulturaDePrueba("");
        Render<GanttChart>();

        Assert.Equal("en", OpcionesDeCreacion()["locale"]);
    }

    [Fact]
    public void Create_UsCulture_EnglishAndSunday()
    {
        using var _ = new CulturaDePrueba("en-US");
        Render<GanttChart>();

        var o = OpcionesDeCreacion();
        Assert.Equal("en", o["locale"]);
        Assert.Equal(0, o["firstDay"]);
        Assert.Equal("Task", o["taskNameText"]);
    }

    [Fact]
    public void Create_ExplicitLocale_Wins()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Render<GanttChart>(p => p.Add(c => c.Locale, " FR "));

        Assert.Equal("fr", OpcionesDeCreacion()["locale"]);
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
                b.OpenComponent<GanttChart>(0);
                b.CloseComponent();
            }));
            builder.CloseComponent();
        });

        Assert.Equal("en", OpcionesDeCreacion()["locale"]);
    }

    [Fact]
    public void Create_Parameters_TravelInOptions()
    {
        Render<GanttChart>(p => p
            .Add(c => c.Scale, GanttScale.Quarter)
            .Add(c => c.ReadOnly, true)
            .Add(c => c.ShowGrid, false)
            .Add(c => c.GridWidth, 420)
            .Add(c => c.RowHeight, 40)
            .Add(c => c.Height, " 32rem ")
            .Add(c => c.StartDate, new DateTime(2026, 11, 1))
            .Add(c => c.EndDate, new DateTime(2027, 2, 1))
            .Add(c => c.TaskNameText, "Nombre")
            .Add(c => c.StartText, "Desde")
            .Add(c => c.DurationText, "Días")
            .Add(c => c.OnTaskClick, (GanttTaskEventArgs _) => { })
            .Add(c => c.OnTaskOpen, (GanttTaskEventArgs _) => { })
            .Add(c => c.OnLinkAdd, (GanttLinkAddEventArgs _) => { })
            .Add(c => c.OnLinkDoubleClick, (GanttLinkEventArgs _) => { }));

        var o = OpcionesDeCreacion();
        Assert.Equal("quarter", o["scale"]);
        Assert.Equal(true, o["readOnly"]);
        Assert.Equal(false, o["showGrid"]);
        Assert.Equal(420, o["gridWidth"]);
        Assert.Equal(40, o["rowHeight"]);
        Assert.Equal("32rem", o["height"]);
        Assert.Equal("2026-11-01", o["startDate"]);
        Assert.Equal("2027-02-01", o["endDate"]);
        Assert.Equal("Nombre", o["taskNameText"]);
        Assert.Equal("Desde", o["startText"]);
        Assert.Equal("Días", o["durationText"]);
        Assert.Equal(true, o["hasTaskClick"]);
        Assert.Equal(true, o["hasTaskOpen"]);
        Assert.Equal(true, o["hasLinkAdd"]);
        Assert.Equal(true, o["hasLinkDoubleClick"]);
    }

    [Fact]
    public void Create_InvalidRange_IsNotSent()
    {
        Render<GanttChart>(p => p
            .Add(c => c.StartDate, new DateTime(2026, 11, 10))
            .Add(c => c.EndDate, new DateTime(2026, 11, 10)));

        Assert.Null(OpcionesDeCreacion()["startDate"]);
        Assert.Null(OpcionesDeCreacion()["endDate"]);
    }

    // ---------------------------------------------------------------------------------------------------
    // Serialized data
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Data_Tasks_IsoDatesExclusiveEndAndMinimumOneDay()
    {
        var tareas = new List<GanttTask>
        {
            T("a", "Normal", new DateTime(2026, 11, 2, 14, 30, 0), new DateTime(2026, 11, 6, 9, 0, 0)),
            T("b", "SinFin", new DateTime(2026, 11, 2), default),
            T("c", "MismoDia", new DateTime(2026, 11, 10), new DateTime(2026, 11, 10, 18, 0, 0)),
            T("d", "FinAntes", new DateTime(2026, 11, 10), new DateTime(2026, 11, 1)),
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        var d = TareasEnviadas(OpcionesDeCreacion());
        Assert.Equal(new[] { "a", "b", "c", "d" }, d.Select(t => (string)t["id"]!));
        Assert.Equal("2026-11-02", d[0]["start"]);
        Assert.Equal("2026-11-06", d[0]["end"]);
        Assert.Equal("2026-11-03", d[1]["end"]);
        Assert.Equal("2026-11-11", d[2]["end"]);
        Assert.Equal("2026-11-11", d[3]["end"]);
        Assert.Equal("Normal", d[0]["text"]);
        Assert.Equal("task", d[0]["type"]);
        Assert.Equal(true, d[0]["open"]);
        Assert.Equal(false, d[0]["readonly"]);
    }

    [Fact]
    public void Data_Milestone_ZeroDurationAndNoEnd()
    {
        Render<GanttChart>(p => p.Add(c => c.Tasks,
            [new GanttTask { Id = "h", Text = "Hito", Type = GanttTaskType.Milestone, Start = new DateTime(2026, 11, 5), End = new DateTime(2026, 11, 9) }]));

        var hito = Assert.Single(TareasEnviadas(OpcionesDeCreacion()));
        Assert.Equal("milestone", hito["type"]);
        Assert.Equal(0, hito["duration"]);
        Assert.False(hito.ContainsKey("end"));
        Assert.Equal("2026-11-05", hito["start"]);
    }

    [Fact]
    public void Data_TypeAndParent_NonexistentParentIsRemoved()
    {
        var tareas = new List<GanttTask>
        {
            new() { Id = "p", Text = "P", Type = GanttTaskType.Project, Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 9), Open = false },
            T("h", "Hija", new DateTime(2026, 11, 2), new DateTime(2026, 11, 4), padre: "p"),
            T("o", "Huérfana", new DateTime(2026, 11, 2), new DateTime(2026, 11, 4), padre: "no-existe"),
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        var d = TareasEnviadas(OpcionesDeCreacion());
        Assert.Equal("project", d[0]["type"]);
        Assert.Equal(false, d[0]["open"]);
        Assert.Null(d[0]["parent"]);
        Assert.Equal("p", d[1]["parent"]);
        Assert.Null(d[2]["parent"]);
    }

    [Fact]
    public void Data_Progress_ClampedToZeroToOne()
    {
        var tareas = new List<GanttTask>
        {
            new() { Id = "a", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 3), Progress = 1.7 },
            new() { Id = "b", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 3), Progress = -2 },
            new() { Id = "c", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 3), Progress = double.NaN },
            new() { Id = "d", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 3), Progress = 0.25 },
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        Assert.Equal(new[] { 1d, 0d, 0d, 0.25 }, TareasEnviadas(OpcionesDeCreacion()).Select(t => (double)t["progress"]!));
    }

    [Fact]
    public void Data_Css_BrandColorPlusOwnClass()
    {
        var f = new DateTime(2026, 11, 2);
        var tareas = new List<GanttTask>
        {
            new() { Id = "a", Start = f, End = f.AddDays(1), Color = Color.Success, CssClass = "propia" },
            new() { Id = "b", Start = f, End = f.AddDays(1), CssClass = "solo-propia" },
            new() { Id = "c", Start = f, End = f.AddDays(1), Color = Color.Body },
            new() { Id = "d", Start = f, End = f.AddDays(1) },
            new() { Id = "e", Start = f, End = f.AddDays(1), Color = Color.Danger, ReadOnly = true },
            new() { Id = "g", Start = f, End = f.AddDays(1), Color = Color.Body, CssClass = "x" },
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        var d = TareasEnviadas(OpcionesDeCreacion());
        Assert.Equal("p4b-gantt-task-success propia", d[0]["css"]);
        Assert.Equal("solo-propia", d[1]["css"]);
        Assert.Equal("", d[2]["css"]);
        Assert.Equal("", d[3]["css"]);
        Assert.Equal("p4b-gantt-task-danger", d[4]["css"]);
        Assert.Equal(true, d[4]["readonly"]);
        Assert.Equal("x", d[5]["css"]);
    }

    [Fact]
    public void Data_DuplicateAndNullIds_AreIgnored()
    {
        var f = new DateTime(2026, 11, 2);
        var tareas = new List<GanttTask>
        {
            new() { Id = "a", Text = "Uno", Start = f, End = f.AddDays(1) },
            new() { Id = "a", Text = "Repetida", Start = f, End = f.AddDays(1) },
            new() { Id = "", Text = "Vacía", Start = f, End = f.AddDays(1) },
            null!,
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        Assert.Equal("Uno", Assert.Single(TareasEnviadas(OpcionesDeCreacion()))["text"]);
    }

    [Fact]
    public void Data_Links_TypeAsTextAndInvalidOmitted()
    {
        var f = new DateTime(2026, 11, 2);
        var tareas = new List<GanttTask>
        {
            new() { Id = "a", Start = f, End = f.AddDays(1) },
            new() { Id = "b", Start = f, End = f.AddDays(1) },
        };
        var enlaces = new List<GanttLink>
        {
            new() { Id = "l0", SourceId = "a", TargetId = "b", Type = GanttLinkType.FinishToStart },
            new() { Id = "l1", SourceId = "a", TargetId = "b", Type = GanttLinkType.StartToStart, Lag = 2 },
            new() { Id = "l2", SourceId = "b", TargetId = "a", Type = GanttLinkType.FinishToFinish },
            new() { Id = "l3", SourceId = "b", TargetId = "a", Type = GanttLinkType.StartToFinish, Lag = -1 },
            new() { Id = "malo1", SourceId = "a", TargetId = "no" },
            new() { Id = "malo2", SourceId = "no", TargetId = "b" },
            new() { Id = "l0", SourceId = "a", TargetId = "b" },
        };
        Render<GanttChart>(p => p.Add(c => c.Tasks, tareas).Add(c => c.Links, enlaces));

        var d = EnlacesEnviados(OpcionesDeCreacion());
        Assert.Equal(new[] { "l0", "l1", "l2", "l3" }, d.Select(l => (string)l["id"]!));
        Assert.Equal(new[] { "0", "1", "2", "3" }, d.Select(l => (string)l["type"]!));
        Assert.Equal("a", d[0]["source"]);
        Assert.Equal("b", d[0]["target"]);
        Assert.Equal(2, d[1]["lag"]);
        Assert.Equal(-1, d[3]["lag"]);
    }

    // ---------------------------------------------------------------------------------------------------
    // Render modes
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Prerender_RendersBarAndMarkerWithoutJs()
    {
        UsarPrerender();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol())
            .SetAssignedRenderMode(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer));

        Assert.NotNull(cut.Find("[role=toolbar]"));
        Assert.Empty(cut.FindAll("table"));
        Assert.Empty(cut.FindAll(".p4b-gantt-static"));
        cut.Find(".p4b-gantt-canvas").ShouldHaveClasses("p4b-gantt-placeholder");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_MarkupSameAsInteractiveBeforeDrawing()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarPrerender();
        var prerender = Render<GanttChart>(p => p.Add(c => c.Id, "g").Add(c => c.Tasks, Arbol())
            .SetAssignedRenderMode(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer));

        SetRendererInfo(Interactivo);
        var interactivo = Render<GanttChart>(p => p.Add(c => c.Id, "g").Add(c => c.Tasks, Arbol()));

        // The only thing that changes when drawing is that the canvas loses the marker.
        Assert.Contains("p4b-gantt-placeholder", prerender.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("p4b-gantt-placeholder", interactivo.Markup, StringComparison.Ordinal);
        static string SinIdsDeEvento(string marcado) => System.Text.RegularExpressions.Regex.Replace(marcado, "blazor:(onclick|elementReference)=\"[^\"]*\"", "");
        Assert.Equal(SinIdsDeEvento(prerender.Markup).Replace(" p4b-gantt-placeholder bg-body-tertiary rounded", ""), SinIdsDeEvento(interactivo.Markup));
    }

    [Fact]
    public void Create_WhenDone_CanvasLosesMarker()
    {
        var cut = Render<GanttChart>();

        Assert.Single(_modulo.Invocations[GanttChart.CreateFunction]);
        var lienzo = cut.Find(".p4b-gantt-canvas");
        lienzo.ShouldHaveClasses("p4b-gantt-canvas").ShouldNotHaveClasses("p4b-gantt-placeholder");
        Assert.Single(lienzo.Children, e => e.ClassList.Contains("p4b-gantt-host"));
    }

    // ---------------------------------------------------------------------------------------------------
    // Toolbar and API
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Toolbar_Scale_ChangesNotifiesAndSendsOptions()
    {
        GanttScale? avisada = null;
        var cut = Render<GanttChart>(p => p.Add(c => c.ScaleChanged, s => avisada = s));

        cut.Find("button[data-p4b-scale=week]").Click();

        Assert.Equal(GanttScale.Week, avisada);
        Assert.Equal(GanttScale.Week, cut.Instance.CurrentScale);
        var opciones = Assert.IsType<Dictionary<string, object?>>(Assert.Single(_gantt.Invocations[GanttChart.SetOptionsFunction]).Arguments[0]);
        Assert.Equal("week", opciones["scale"]);
        cut.Find("button[data-p4b-scale=week]").ShouldHaveAria("pressed", "true");
        cut.Find("button[data-p4b-scale=day]").ShouldHaveAria("pressed", "false");

        // The same scale again does nothing.
        cut.Find("button[data-p4b-scale=week]").Click();
        Assert.Single(_gantt.Invocations[GanttChart.SetOptionsFunction]);
    }

    [Fact]
    public void Parameter_Scale_ChangesScaleAndSendsOptions()
    {
        var cut = Render<GanttChart>();

        cut.Render(p => p.Add(c => c.Scale, GanttScale.Month));

        var opciones = Assert.IsType<Dictionary<string, object?>>(Assert.Single(_gantt.Invocations[GanttChart.SetOptionsFunction]).Arguments[0]);
        Assert.Equal("month", opciones["scale"]);
        cut.Find("button[data-p4b-scale=month]").ShouldHaveAria("pressed", "true");
    }

    [Fact]
    public void Toolbar_SingleScale_DoesNotShowGroup()
    {
        var cut = Render<GanttChart>(p => p.Add(c => c.Scales, [GanttScale.Week]));

        Assert.Empty(cut.FindAll("[role=group]"));
        Assert.Empty(cut.FindAll("[data-p4b-scale]"));
        Assert.Single(cut.FindAll("[role=toolbar] button"));
    }

    [Fact]
    public void Toolbar_WithoutToolbar_NotRendered()
    {
        var cut = Render<GanttChart>(p => p.Add(c => c.ShowToolbar, false));

        Assert.Empty(cut.FindAll("[role=toolbar]"));
        Assert.Empty(cut.FindAll("button"));
        Assert.NotNull(cut.Find(".p4b-gantt-canvas"));
    }

    [Fact]
    public void Toolbar_CustomTexts()
    {
        var cut = Render<GanttChart>(p => p.Add(c => c.TodayText, "Ahora").Add(c => c.ToolbarLabel, "Plan"));

        Assert.Equal("Ahora", cut.Find("[role=toolbar] > button").TextContent.Trim());
        cut.Find("[role=toolbar]").ShouldHaveAria("label", "Plan");
    }

    [Fact]
    public void Toolbar_Today_CallsShowDateWithToday()
    {
        var cut = Render<GanttChart>();

        cut.Find("[role=toolbar] > button").Click();

        Assert.Equal(DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            Assert.Single(_gantt.Invocations[GanttChart.ShowDateFunction]).Arguments[0]);
    }

    [Fact]
    public async Task Api_GoToDateAndShowTask()
    {
        var tareas = Arbol();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        await cut.InvokeAsync(() => cut.Instance.ScrollToDateAsync(new DateTime(2027, 3, 1, 15, 0, 0)));
        await cut.InvokeAsync(() => cut.Instance.ShowTaskAsync(tareas[0]));

        Assert.Equal("2027-03-01", Assert.Single(_gantt.Invocations[GanttChart.ShowDateFunction]).Arguments[0]);
        Assert.Equal("a1", Assert.Single(_gantt.Invocations[GanttChart.ShowTaskFunction]).Arguments[0]);
    }

    [Fact]
    public void Parameter_OtherCollection_SendsSetData()
    {
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()));
        Assert.Empty(_gantt.Invocations[GanttChart.SetDataFunction]);

        cut.Render(p => p.Add(c => c.Tasks, [T("n", "Nueva", new DateTime(2026, 12, 1), new DateTime(2026, 12, 3))]));

        var datos = Assert.IsType<Dictionary<string, object?>>(Assert.Single(_gantt.Invocations[GanttChart.SetDataFunction]).Arguments[0]);
        Assert.Equal("Nueva", Assert.Single(TareasEnviadas(datos))["text"]);
        Assert.Empty(EnlacesEnviados(datos));
    }

    [Fact]
    public void Parameter_OtherLinks_SendsSetData()
    {
        var tareas = Arbol();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        cut.Render(p => p.Add(c => c.Tasks, tareas)
            .Add(c => c.Links, [new GanttLink { Id = "l", SourceId = "a", TargetId = "h" }]));

        var datos = Assert.IsType<Dictionary<string, object?>>(Assert.Single(_gantt.Invocations[GanttChart.SetDataFunction]).Arguments[0]);
        Assert.Single(EnlacesEnviados(datos));
    }

    [Fact]
    public void Parameter_SameCollection_SendsNothing()
    {
        var tareas = Arbol();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        cut.Render(p => p.Add(c => c.Tasks, tareas));

        Assert.Empty(_gantt.Invocations[GanttChart.SetDataFunction]);
        Assert.Empty(_gantt.Invocations[GanttChart.SetOptionsFunction]);
    }

    [Fact]
    public async Task Api_Refresh_SendsSetDataWithModifiedCollection()
    {
        var tareas = Arbol();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas));

        tareas.RemoveAt(0);
        await cut.InvokeAsync(cut.Instance.RefreshAsync);

        var datos = Assert.IsType<Dictionary<string, object?>>(Assert.Single(_gantt.Invocations[GanttChart.SetDataFunction]).Arguments[0]);
        Assert.Equal(5, TareasEnviadas(datos).Length);
    }

    [Fact]
    public void Parameter_ReadOnly_SendsSetOptionsOnce()
    {
        var cut = Render<GanttChart>();

        cut.Render(p => p.Add(c => c.ReadOnly, true));
        cut.Render(p => p.Add(c => c.ReadOnly, true));

        var opciones = Assert.IsType<Dictionary<string, object?>>(Assert.Single(_gantt.Invocations[GanttChart.SetOptionsFunction]).Arguments[0]);
        Assert.Equal(true, opciones["readOnly"]);
    }

    [Fact]
    public async Task ThemeState_OnChange_NotifiesDiagram()
    {
        var cut = Render<GanttChart>();
        var tema = Services.GetService(typeof(ThemeState)) as ThemeState;
        Assert.NotNull(tema);
        JSInterop.Mode = JSRuntimeMode.Loose; // The theme saves the choice with its own JS.

        await cut.InvokeAsync(() => tema.SetColorSchemeAsync(ColorScheme.Dark));

        cut.WaitForAssertion(() => Assert.NotEmpty(_gantt.Invocations[GanttChart.ThemeChangedFunction]));
    }

    // ---------------------------------------------------------------------------------------------------
    // Calls from JS
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Js_ClickOpenAndLink_DeliverOriginalInstance()
    {
        var tareas = Arbol();
        var enlace = new GanttLink { Id = "l", SourceId = "a", TargetId = "h" };
        GanttTask? clic = null, apertura = null;
        GanttLink? doble = null;
        var cut = Render<GanttChart>(p => p
            .Add(c => c.Tasks, tareas)
            .Add(c => c.Links, [enlace])
            .Add(c => c.OnTaskClick, a => clic = a.Task)
            .Add(c => c.OnTaskOpen, a => apertura = a.Task)
            .Add(c => c.OnLinkDoubleClick, a => doble = a.Link));

        await cut.InvokeAsync(() => Callbacks().NotifyTaskClick("a"));
        await cut.InvokeAsync(() => Callbacks().NotifyTaskOpen("h"));
        await cut.InvokeAsync(() => Callbacks().NotifyLinkDoubleClick("l"));

        Assert.Same(tareas[1], clic);
        Assert.Same(tareas[3], apertura);
        Assert.Same(enlace, doble);
    }

    [Fact]
    public async Task Js_UnknownIds_DoNotFailOrCallHandlers()
    {
        var llamadas = 0;
        var cut = Render<GanttChart>(p => p
            .Add(c => c.Tasks, Arbol())
            .Add(c => c.OnTaskClick, _ => llamadas++)
            .Add(c => c.OnTaskOpen, _ => llamadas++)
            .Add(c => c.OnTaskChange, _ => llamadas++)
            .Add(c => c.OnLinkAdd, _ => llamadas++)
            .Add(c => c.OnLinkDoubleClick, _ => llamadas++));

        await cut.InvokeAsync(() => Callbacks().NotifyTaskClick("nada"));
        await cut.InvokeAsync(() => Callbacks().NotifyTaskOpen("nada"));
        await cut.InvokeAsync(() => Callbacks().NotifyLinkDoubleClick("nada"));
        Assert.False(await cut.InvokeAsync(() => Callbacks().NotifyTaskChange("nada", "move", "2026-11-01", "2026-11-02", 0)));
        Assert.Null(await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("nada", "a", "0")));
        Assert.Null(await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("a", "nada", "0")));

        Assert.Equal(0, llamadas);
    }

    [Fact]
    public async Task Js_Drag_AcceptedWritesToTaskKeepingKind()
    {
        var tarea = new GanttTask
        {
            Id = "u", Text = "Utc",
            Start = new DateTime(2026, 11, 2, 0, 0, 0, DateTimeKind.Utc), End = new DateTime(2026, 11, 6, 0, 0, 0, DateTimeKind.Utc), Progress = 0.1,
        };
        GanttTaskChangeEventArgs? args = null;
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, new[] { tarea }).Add(c => c.OnTaskChange, a => args = a));

        var aceptado = await cut.InvokeAsync(() => Callbacks().NotifyTaskChange("u", "move", "2026-11-05", "2026-11-09", 0.4));

        Assert.True(aceptado);
        Assert.NotNull(args);
        Assert.Same(tarea, args.Task);
        Assert.Equal(GanttTaskChangeKind.Move, args.Kind);
        Assert.Equal(new DateTime(2026, 11, 2, 0, 0, 0, DateTimeKind.Utc), args.OldStart);
        Assert.Equal(new DateTime(2026, 11, 6, 0, 0, 0, DateTimeKind.Utc), args.OldEnd);
        Assert.Equal(0.1, args.OldProgress);
        Assert.Equal(new DateTime(2026, 11, 5), args.Start);
        Assert.Equal(new DateTime(2026, 11, 9), args.End);
        Assert.Equal(0.4, args.Progress);
        Assert.Equal(new DateTime(2026, 11, 5), tarea.Start);
        Assert.Equal(DateTimeKind.Utc, tarea.Start.Kind);
        Assert.Equal(new DateTime(2026, 11, 9), tarea.End);
        Assert.Equal(DateTimeKind.Utc, tarea.End.Kind);
        Assert.Equal(0.4, tarea.Progress);
    }

    [Fact]
    public async Task Js_Drag_WithCancelReturnsFalseAndLeavesTask()
    {
        var tarea = new GanttTask { Id = "u", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 6), Progress = 0.1 };
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, new[] { tarea }).Add(c => c.OnTaskChange, a => a.Cancel = true));

        var aceptado = await cut.InvokeAsync(() => Callbacks().NotifyTaskChange("u", "resize", "2026-11-02", "2026-11-12", 0.9));

        Assert.False(aceptado);
        Assert.Equal(new DateTime(2026, 11, 2), tarea.Start);
        Assert.Equal(new DateTime(2026, 11, 6), tarea.End);
        Assert.Equal(0.1, tarea.Progress);
    }

    [Theory]
    [InlineData("move", GanttTaskChangeKind.Move)]
    [InlineData("resize", GanttTaskChangeKind.Resize)]
    [InlineData("progress", GanttTaskChangeKind.Progress)]
    [InlineData("otro", GanttTaskChangeKind.Move)]
    public async Task Js_Drag_KindFollowsMode(string modo, GanttTaskChangeKind esperado)
    {
        var tarea = new GanttTask { Id = "u", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 6) };
        GanttTaskChangeKind? kind = null;
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, new[] { tarea }).Add(c => c.OnTaskChange, a => kind = a.Kind));

        await cut.InvokeAsync(() => Callbacks().NotifyTaskChange("u", modo, "2026-11-02", "2026-11-06", 0));

        Assert.Equal(esperado, kind);
    }

    [Fact]
    public async Task Js_Drag_ProgressOutOfRange_IsClamped()
    {
        var tarea = new GanttTask { Id = "u", Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 6) };
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, new[] { tarea }));

        await cut.InvokeAsync(() => Callbacks().NotifyTaskChange("u", "progress", "2026-11-02", "2026-11-06", 1.8));

        Assert.Equal(1, tarea.Progress);
    }

    [Fact]
    public async Task Js_Drag_Milestone_EndFollowsStart()
    {
        var hito = new GanttTask { Id = "h", Type = GanttTaskType.Milestone, Start = new DateTime(2026, 11, 2), End = new DateTime(2026, 11, 2) };
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, new[] { hito }));

        Assert.True(await cut.InvokeAsync(() => Callbacks().NotifyTaskChange("h", "move", "2026-11-10", "2026-11-10", 0)));

        Assert.Equal(new DateTime(2026, 11, 10), hito.Start);
        Assert.Equal(new DateTime(2026, 11, 10), hito.End);
    }

    [Fact]
    public async Task Js_NewLink_WithoutHandler_IsRejected()
    {
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()));

        Assert.Null(await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("a", "h", "0")));
    }

    [Fact]
    public async Task Js_NewLink_WithHandler_ReturnsIdAndArguments()
    {
        var tareas = Arbol();
        var recibidos = new List<GanttLinkAddEventArgs>();
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas).Add(c => c.OnLinkAdd, a => recibidos.Add(a)));

        var primero = await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("a", "h", "2"));
        var segundo = await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("h", "a", "3"));
        await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("a", "h", "1"));
        await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("a", "h", "0"));

        Assert.Equal("p4b-link-1", primero);
        Assert.Equal("p4b-link-2", segundo);
        Assert.Same(tareas[1], recibidos[0].Source);
        Assert.Same(tareas[3], recibidos[0].Target);
        Assert.Equal("a", recibidos[0].Link.SourceId);
        Assert.Equal("h", recibidos[0].Link.TargetId);
        Assert.Equal("p4b-link-1", recibidos[0].Link.Id);
        Assert.Equal(new[] { GanttLinkType.FinishToFinish, GanttLinkType.StartToFinish, GanttLinkType.StartToStart, GanttLinkType.FinishToStart },
            recibidos.Select(r => r.Link.Type));
    }

    [Fact]
    public async Task Js_NewLink_WithCancel_ReturnsNull()
    {
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, Arbol()).Add(c => c.OnLinkAdd, a => a.Cancel = true));

        Assert.Null(await cut.InvokeAsync(() => Callbacks().NotifyLinkAdd("a", "h", "0")));
    }

    // ---------------------------------------------------------------------------------------------------
    // Disposal
    // ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Dispose_CallsDiagramDisposeAndIsIdempotent()
    {
        var tareas = Arbol();
        var llamadas = 0;
        var cut = Render<GanttChart>(p => p.Add(c => c.Tasks, tareas).Add(c => c.OnTaskClick, _ => llamadas++));
        var callbacks = Callbacks();

        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());
        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());

        Assert.Single(_gantt.Invocations[GanttChart.DisposeFunction]);
        // After disposing, nothing reaches JS or the handlers.
        await cut.InvokeAsync(cut.Instance.ScrollToTodayAsync);
        await cut.InvokeAsync(cut.Instance.RefreshAsync);
        await cut.InvokeAsync(() => callbacks.NotifyTaskClick("a"));
        Assert.Empty(_gantt.Invocations[GanttChart.ShowDateFunction]);
        Assert.Empty(_gantt.Invocations[GanttChart.SetDataFunction]);
        Assert.Equal(0, llamadas);
        Assert.False(await cut.InvokeAsync(() => callbacks.NotifyTaskChange("a", "move", "2026-11-01", "2026-11-02", 0)));
    }
}
