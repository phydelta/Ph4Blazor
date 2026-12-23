namespace Phydelta.Ph4Blazor.Integrations.Gantt;

/// <summary>Kind of a <see cref="GanttTask"/>, which changes how its bar is drawn.</summary>
public enum GanttTaskType
{
    /// <summary>Ordinary task: a bar from <see cref="GanttTask.Start"/> to <see cref="GanttTask.End"/>.</summary>
    Task,

    /// <summary>
    /// Summary task (project): a bar, usually over its subtasks. Its dates are those given: the chart does not compute them
    /// from the children nor changes them when a child is dragged (the application decides, for example in
    /// <see cref="GanttChart.OnTaskChange"/>).
    /// </summary>
    Project,

    /// <summary>Milestone: a diamond on <see cref="GanttTask.Start"/>, without duration (<see cref="GanttTask.End"/> is ignored).</summary>
    Milestone,
}

/// <summary>Kind of dependency of a <see cref="GanttLink"/>.</summary>
public enum GanttLinkType
{
    /// <summary>The target starts when the source finishes (the usual one).</summary>
    FinishToStart,

    /// <summary>The target starts when the source starts.</summary>
    StartToStart,

    /// <summary>The target finishes when the source finishes.</summary>
    FinishToFinish,

    /// <summary>The target finishes when the source starts.</summary>
    StartToFinish,
}

/// <summary>Time scale of a <see cref="GanttChart"/>: the unit of each column of the timeline.</summary>
public enum GanttScale
{
    /// <summary>One column per day, under the month.</summary>
    Day,

    /// <summary>One column per week, under the month.</summary>
    Week,

    /// <summary>One column per month, under the year.</summary>
    Month,

    /// <summary>One column per quarter, under the year.</summary>
    Quarter,

    /// <summary>One column per year.</summary>
    Year,
}

/// <summary>A task of a <see cref="GanttChart"/>.</summary>
/// <remarks>
/// <para><b>Dates.</b> The chart works in days: <see cref="Start"/> is the first day and <see cref="End"/> the day after
/// the last one (exclusive end, as in DHTMLX Gantt), so a one-day task on 3 March goes from 3 March to 4 March. The time
/// of day is ignored and <see cref="DateTime.Kind"/> is kept as given.</para>
/// <para><b>Changes.</b> When the user drags a bar (and the handler does not cancel it), the component writes the new
/// <see cref="Start"/>, <see cref="End"/> and <see cref="Progress"/> into this same instance.</para>
/// </remarks>
public sealed class GanttTask
{
    /// <summary>Unique identifier of the task within the chart; links and subtasks refer to it.</summary>
    public required string Id { get; init; }

    /// <summary>Name of the task (plain text: it is shown escaped).</summary>
    public string Text { get; set; } = "";

    /// <summary>First day of the task.</summary>
    public DateTime Start { get; set; }

    /// <summary>
    /// Day after the last day of the task (exclusive end). Ignored in milestones (when one is dragged, the component sets it
    /// to the new <see cref="Start"/>).
    /// </summary>
    public DateTime End { get; set; }

    /// <summary><see cref="Id"/> of the parent task, or <see langword="null"/> for a top-level task.</summary>
    public string? ParentId { get; set; }

    /// <summary>Progress from 0 to 1 (out-of-range values are clamped).</summary>
    public double Progress { get; set; }

    /// <summary>Kind of task (task, summary or milestone).</summary>
    public GanttTaskType Type { get; set; }

    /// <summary>Whether its subtasks are shown at first. The user can then expand and collapse it.</summary>
    public bool Open { get; set; } = true;

    /// <summary>
    /// Color of the bar (<see cref="IGanttStyleProvider.GanttTaskBar"/>), or <see langword="null"/> for that of its type.
    /// </summary>
    public Color? Color { get; set; }

    /// <summary>Extra CSS classes of the bar.</summary>
    public string? CssClass { get; set; }

    /// <summary>Whether this task cannot be dragged, resized nor have its progress changed.</summary>
    public bool ReadOnly { get; set; }

    /// <summary>Any data of the application linked to the task (the component does not use it).</summary>
    public object? Tag { get; set; }

    /// <summary>
    /// Duration in days as the chart draws it: <see cref="End"/> − <see cref="Start"/>, at least 1 (a task whose end is not
    /// after its start takes one day); 0 in milestones.
    /// </summary>
    public int Duration => Type == GanttTaskType.Milestone ? 0 : Math.Max(1, (End.Date - Start.Date).Days);
}

/// <summary>A dependency between two tasks of a <see cref="GanttChart"/>, drawn as an arrow.</summary>
public sealed class GanttLink
{
    /// <summary>Unique identifier of the link within the chart.</summary>
    public required string Id { get; init; }

    /// <summary><see cref="GanttTask.Id"/> of the task where the arrow starts.</summary>
    public required string SourceId { get; init; }

    /// <summary><see cref="GanttTask.Id"/> of the task where the arrow ends.</summary>
    public required string TargetId { get; init; }

    /// <summary>Kind of dependency (finish to start by default).</summary>
    public GanttLinkType Type { get; init; }

    /// <summary>Lag in days (negative for an overlap). Only drawn; the chart does not move tasks.</summary>
    public int Lag { get; init; }
}
