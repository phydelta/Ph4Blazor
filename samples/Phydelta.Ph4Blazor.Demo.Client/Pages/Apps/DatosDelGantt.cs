using Phydelta.Ph4Blazor.Demo.Client.Textos;
using Phydelta.Ph4Blazor.Integrations.Gantt;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Apps;

/// <summary>Tasks and links of a sample plan for <c>GanttChart</c>: each page creates its own (they are mutated).</summary>
public sealed record PlanDeDemo(List<GanttTask> Tareas, List<GanttLink> Enlaces);

/// <summary>
/// Fictitious sample plan ("web launch") with dates relative to today. The texts are keys of the resources of
/// <c>Gantt</c> (ADR-018): they are translated when created, with the <see cref="TextosLocales"/> of the page.
/// </summary>
public static class DatosDelGantt
{
    /// <summary>Creates the tasks and links of the plan with the dates of <paramref name="hoy"/>.</summary>
    public static PlanDeDemo Crear(DateTime hoy, TextosLocales t)
    {
        DateTime D(int dias) => hoy.AddDays(dias);

        var tareas = new List<GanttTask>
        {
            new() { Id = "diseno", Text = t["TareaDiseno"], Type = GanttTaskType.Project, Start = D(-14), End = D(3), Progress = 0.6, Color = Color.Success },
            new() { Id = "maquetas", ParentId = "diseno", Text = t["TareaMaquetas"], Start = D(-14), End = D(-8), Progress = 1 },
            new() { Id = "sistema", ParentId = "diseno", Text = t["TareaSistemaDeDiseno"], Start = D(-10), End = D(-3), Progress = 0.8 },
            new() { Id = "legal", ParentId = "diseno", Text = t["TareaAprobacionLegal"], Start = D(-3), End = D(1), Progress = 0.3, ReadOnly = true },
            new() { Id = "desarrollo", Text = t["TareaDesarrollo"], Type = GanttTaskType.Project, Start = D(-6), End = D(18), Progress = 0.3, Color = Color.Info },
            new() { Id = "plantillas", ParentId = "desarrollo", Text = t["TareaPlantillas"], Start = D(-6), End = D(4), Progress = 0.6 },
            new() { Id = "formulario", ParentId = "desarrollo", Text = t["TareaFormulario"], Start = D(4), End = D(9), Progress = 0 },
            new() { Id = "blog", ParentId = "desarrollo", Text = t["TareaBlog"], Start = D(2), End = D(12), Progress = 0.2 },
            new() { Id = "lanzamiento", Text = t["TareaLanzamiento"], Type = GanttTaskType.Project, Start = D(9), End = D(20), Progress = 0, Color = Color.Warning },
            new() { Id = "accesibilidad", ParentId = "lanzamiento", Text = t["TareaAccesibilidad"], Start = D(12), End = D(16), Progress = 0 },
            new() { Id = "publicacion", ParentId = "lanzamiento", Text = t["TareaPublicacion"], Start = D(17), End = D(19), Progress = 0 },
            new() { Id = "comunicacion", ParentId = "lanzamiento", Text = t["TareaComunicacion"], Start = D(15), End = D(20), Progress = 0.1 },
            new() { Id = "revision", Text = t["HitoRevision"], Type = GanttTaskType.Milestone, Start = D(1), Color = Color.Danger },
            new() { Id = "salida", Text = t["HitoSalida"], Type = GanttTaskType.Milestone, Start = D(19), Color = Color.Danger },
        };

        return new PlanDeDemo(tareas, Enlaces());
    }

    /// <summary>Plan dependencies: seven finish-to-start and one start-to-start.</summary>
    public static List<GanttLink> Enlaces() =>
    [
        new() { Id = "e1", SourceId = "maquetas", TargetId = "sistema", Type = GanttLinkType.FinishToStart },
        new() { Id = "e2", SourceId = "sistema", TargetId = "legal", Type = GanttLinkType.FinishToStart },
        new() { Id = "e3", SourceId = "legal", TargetId = "revision", Type = GanttLinkType.FinishToStart },
        new() { Id = "e4", SourceId = "plantillas", TargetId = "formulario", Type = GanttLinkType.FinishToStart },
        new() { Id = "e5", SourceId = "plantillas", TargetId = "blog", Type = GanttLinkType.StartToStart },
        new() { Id = "e6", SourceId = "formulario", TargetId = "accesibilidad", Type = GanttLinkType.FinishToStart },
        new() { Id = "e7", SourceId = "accesibilidad", TargetId = "publicacion", Type = GanttLinkType.FinishToStart },
        new() { Id = "e8", SourceId = "publicacion", TargetId = "salida", Type = GanttLinkType.FinishToStart },
    ];
}
