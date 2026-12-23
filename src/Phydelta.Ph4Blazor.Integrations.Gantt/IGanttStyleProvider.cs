using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.Gantt;

/// <summary>
/// Classes of <see cref="GanttChart"/> (#152) with the theme's look: an extension of <see cref="IStyleProvider"/> that
/// lives in this package so the core contract does not depend on it (like <c>IMermaidStyleProvider</c>).
/// </summary>
/// <remarks>
/// <para>All methods have a default implementation, built with Bootstrap 5.3 classes and with
/// <see cref="IStyleProvider.Button"/> and <see cref="IStyleProvider.Table"/>: a theme does not have to do anything. To
/// change any of them, the theme's provider also implements this interface and defines the methods it changes (for
/// example, <c>class MyTheme : Bootstrap5StyleProvider, IGanttStyleProvider</c>).</para>
/// <para>The component uses this interface if the registered <see cref="IStyleProvider"/> implements it and, if not, the
/// default values (<see cref="GanttStyleProviderExtensions"/>). The <c>p4b-gantt*</c> rules go in the package stylesheet
/// (<c>css/gantt.css</c>), which also gives DHTMLX Gantt the theme's colors.</para>
/// <para>As with <see cref="IStyleProvider"/>, new members are added with a default implementation.</para>
/// </remarks>
public interface IGanttStyleProvider : IStyleProvider
{
    /// <summary>
    /// Container of a <see cref="GanttChart"/>: <c>p4b-gantt</c>; in Static SSR (the tasks are shown as a table),
    /// <c>p4b-gantt p4b-gantt-static</c>.
    /// </summary>
    /// <param name="interactive">Whether there is interactivity (in Static SSR, <see langword="false"/>).</param>
    string GanttChart(bool interactive = true) => GanttStyleDefaults.Chart(interactive);

    /// <summary>
    /// Toolbar ("Today" and the scales):
    /// <c>p4b-gantt-toolbar d-flex flex-wrap align-items-center justify-content-between gap-2 mb-3</c>.
    /// </summary>
    string GanttToolbar() => GanttStyleDefaults.Toolbar;

    /// <summary>"Today" button: the small primary <see cref="ButtonVariant.Neutral"/> button with <c>px-3</c>.</summary>
    string GanttTodayButton() => GanttStyleDefaults.TodayButton(this);

    /// <summary>
    /// Button of a scale: the small secondary <see cref="ButtonVariant.Neutral"/> button, with <c>active</c> on the current
    /// one (in a <see cref="IStyleProvider.ButtonGroup"/>).
    /// </summary>
    /// <param name="active">Whether it is the current scale.</param>
    string GanttScaleButton(bool active = false) => GanttStyleDefaults.ScaleButton(this, active);

    /// <summary>
    /// Element where DHTMLX Gantt draws the chart: <c>p4b-gantt-canvas</c>. While there is no chart (prerendering, module
    /// loading), a placeholder with a minimum height: <c>p4b-gantt-canvas p4b-gantt-placeholder bg-body-tertiary rounded</c>.
    /// </summary>
    /// <param name="placeholder">Whether the chart has not been drawn yet.</param>
    string GanttCanvas(bool placeholder = false) => GanttStyleDefaults.Canvas(placeholder);

    /// <summary>
    /// Classes of a task bar with <see cref="GanttTask.Color"/>: <c>p4b-gantt-task-{color}</c> (for example,
    /// <c>p4b-gantt-task-success</c>), which sets the color of the bar and its progress; empty without a color or with a
    /// color that is not one of the eight of the brand (<see cref="Color.Primary"/> to <see cref="Color.Dark"/>).
    /// </summary>
    /// <param name="color">Color of the task, or <see langword="null"/>.</param>
    string GanttTaskBar(Color? color) => GanttStyleDefaults.TaskBar(color);

    /// <summary>
    /// Table of the tasks without interactivity (Static SSR): <see cref="IStyleProvider.Table"/> with
    /// <c>p4b-gantt-table align-middle</c>.
    /// </summary>
    string GanttStaticTable() => GanttStyleDefaults.StaticTable(this);

    /// <summary>
    /// Indentation of the name of a subtask in the Static SSR table: empty at the top level, <c>ps-3</c>, <c>ps-4</c> and
    /// <c>ps-5</c> from the third level on.
    /// </summary>
    /// <param name="level">Depth of the task (0 at the top level).</param>
    string GanttStaticIndent(int level) => GanttStyleDefaults.StaticIndent(level);
}

/// <summary>
/// Classes of <see cref="GanttChart"/> from any <see cref="IStyleProvider"/>: those of <see cref="IGanttStyleProvider"/>
/// if the provider implements it and, if not, its default values.
/// </summary>
public static class GanttStyleProviderExtensions
{
    /// <inheritdoc cref="IGanttStyleProvider.GanttChart"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="interactive">Whether there is interactivity (in Static SSR, <see langword="false"/>).</param>
    public static string GanttChart(this IStyleProvider styles, bool interactive = true)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttChart(interactive) : GanttStyleDefaults.Chart(interactive);
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttToolbar"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string GanttToolbar(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttToolbar() : GanttStyleDefaults.Toolbar;
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttTodayButton"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string GanttTodayButton(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttTodayButton() : GanttStyleDefaults.TodayButton(styles);
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttScaleButton"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="active">Whether it is the current scale.</param>
    public static string GanttScaleButton(this IStyleProvider styles, bool active = false)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttScaleButton(active) : GanttStyleDefaults.ScaleButton(styles, active);
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttCanvas"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="placeholder">Whether the chart has not been drawn yet.</param>
    public static string GanttCanvas(this IStyleProvider styles, bool placeholder = false)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttCanvas(placeholder) : GanttStyleDefaults.Canvas(placeholder);
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttTaskBar"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="color">Color of the task, or <see langword="null"/>.</param>
    public static string GanttTaskBar(this IStyleProvider styles, Color? color)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttTaskBar(color) : GanttStyleDefaults.TaskBar(color);
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttStaticTable"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string GanttStaticTable(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttStaticTable() : GanttStyleDefaults.StaticTable(styles);
    }

    /// <inheritdoc cref="IGanttStyleProvider.GanttStaticIndent"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="level">Depth of the task (0 at the top level).</param>
    public static string GanttStaticIndent(this IStyleProvider styles, int level)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IGanttStyleProvider gantt ? gantt.GanttStaticIndent(level) : GanttStyleDefaults.StaticIndent(level);
    }
}

internal static class GanttStyleDefaults
{
    internal const string Toolbar = "p4b-gantt-toolbar d-flex flex-wrap align-items-center justify-content-between gap-2 mb-3";

    internal static string Chart(bool interactive) => interactive ? "p4b-gantt" : "p4b-gantt p4b-gantt-static";

    internal static string Canvas(bool placeholder) =>
        placeholder ? "p4b-gantt-canvas p4b-gantt-placeholder bg-body-tertiary rounded" : "p4b-gantt-canvas";

    internal static string TodayButton(IStyleProvider styles) =>
        new CssBuilder(styles.Button(ButtonVariant.Neutral, Color.Primary, Size.Small)).AddClass("px-3").Build()!;

    internal static string ScaleButton(IStyleProvider styles, bool active) =>
        new CssBuilder(styles.Button(ButtonVariant.Neutral, Color.Secondary, Size.Small)).AddClass("active", active).Build()!;

    // Only the brand colors have a rule in css/gantt.css; the rest get no class (the color of their type).
    internal static string TaskBar(Color? color) => color switch
    {
        Color.Primary or Color.Secondary or Color.Success or Color.Info or Color.Warning or Color.Danger or Color.Light
            or Color.Dark => $"p4b-gantt-task-{color.Value.ToString().ToLowerInvariant()}",
        _ => "",
    };

    internal static string StaticTable(IStyleProvider styles) =>
        new CssBuilder(styles.Table()).AddClass("p4b-gantt-table align-middle").Build()!;

    internal static string StaticIndent(int level) => level switch
    {
        <= 0 => "",
        1 => "ps-3",
        2 => "ps-4",
        _ => "ps-5",
    };
}
