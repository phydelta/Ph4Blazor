# Phydelta.Ph4Blazor.Integrations.Gantt

Optional integration of `Phydelta.Ph4Blazor` with **DHTMLX Gantt Community Edition** (MIT): `GanttChart`, a Gantt chart
with a grid of tasks, hierarchy (summary tasks), milestones, dependencies, zoomable time scales (day, week, month,
quarter, year), and dragging of bars, progress and new links with callbacks that can cancel the change. DHTMLX Gantt ships
inside the package (no CDN or npm) and works with any theme, in light and dark mode, and right to left.

```sh
dotnet add package Phydelta.Ph4Blazor.Integrations.Gantt
```

```razor
@* _Imports.razor *@
@using Phydelta.Ph4Blazor.Integrations.Gantt
```

Nothing needs to be registered. The component's module links its stylesheets (`vendor/dhtmlx-gantt/dhtmlxgantt.css` and
`css/gantt.css`) the first time a chart is created; to avoid a flash of unstyled content you can link them yourself in the
`<head>` of `App.razor` (the module doesn't duplicate them):

```razor
<link rel="stylesheet" href="@Assets["_content/Phydelta.Ph4Blazor.Integrations.Gantt/vendor/dhtmlx-gantt/dhtmlxgantt.css"]" />
<link rel="stylesheet" href="@Assets["_content/Phydelta.Ph4Blazor.Integrations.Gantt/css/gantt.css"]" />
```

## Usage

```razor
<GanttChart @ref="gantt" Tasks="tasks" Links="links" @bind-Scale="scale" Height="32rem"
            OnTaskChange="OnChanged" OnLinkAdd="OnLinkAdded" OnTaskOpen="Edit" />

@code {
    private GanttChart? gantt;
    private GanttScale scale = GanttScale.Week;

    private readonly List<GanttTask> tasks =
    [
        new() { Id = "1", Text = "Website", Type = GanttTaskType.Project, Start = new(2027, 3, 1), End = new(2027, 3, 20) },
        new() { Id = "2", Text = "Design", ParentId = "1", Start = new(2027, 3, 1), End = new(2027, 3, 8), Progress = 0.6 },
        new() { Id = "3", Text = "Build", ParentId = "1", Start = new(2027, 3, 8), End = new(2027, 3, 20), Color = Color.Info },
        new() { Id = "4", Text = "Launch", Type = GanttTaskType.Milestone, Start = new(2027, 3, 20) },
    ];

    private readonly List<GanttLink> links =
    [
        new() { Id = "l1", SourceId = "2", TargetId = "3" },
        new() { Id = "l2", SourceId = "3", TargetId = "4" },
    ];

    private void OnChanged(GanttTaskChangeEventArgs e) => e.Cancel = e.Start < DateTime.Today;

    private void OnLinkAdded(GanttLinkAddEventArgs e) => links.Add(e.Link);

    private Task Edit(GanttTaskEventArgs e) => /* open your own form */ Task.CompletedTask;
}
```

- **Dates** are days with an **exclusive end**: a one-day task on 3 March goes from 3 March to 4 March. The time of day
  is ignored. A milestone only uses `Start`.
- **Changes**: when a drag is accepted the component writes the new `Start`, `End` and `Progress` into the same
  `GanttTask`. A new link only appears if `OnLinkAdd` has a handler; add `e.Link` to your list so it stays when the list
  is sent again. `OnLinkDoubleClick` replaces DHTMLX's confirmation to delete a link.
- **Data**: a new `Tasks` or `Links` instance is sent automatically; after changing a list in place, call
  `gantt.RefreshAsync()`. `ScrollToTodayAsync`, `ScrollToDateAsync` and `ShowTaskAsync` move the view.
- **No lightbox**: DHTMLX's own editor is disabled. Double-click or Enter on a task raises `OnTaskOpen`, also in read-only
  charts. DHTMLX's keyboard shortcuts that would delete, add or move tasks are disabled: data only changes through .NET.
- **Summary tasks** (`GanttTaskType.Project`) keep the dates you give; they are not recalculated from their children.
- **Reloads** (`RefreshAsync` or a new list) keep the branches the user expanded or collapsed and the scroll position.
- **Read-only**: `ReadOnly` for the whole chart, `GanttTask.ReadOnly` for one task.
- **Dependencies are only drawn.** Automatic scheduling, critical path, resources, work calendars and baselines belong to
  DHTMLX's commercial PRO edition and are not included.

## Language

DHTMLX's language (month names, units) comes from the `Locale` parameter or from the language of the current UI culture
(`es`, `en`, `fr`… — 32 languages, English for the rest). The toolbar and column headers use the texts of `IPh4Texts`
(English and Spanish included) and can be changed with `TodayText`, `TaskNameText`, `StartText`, `DurationText`, etc.

## Styles and themes

`css/gantt.css` gives DHTMLX's variables (`--dhx-gantt-*`) the theme's colors through `--p4b-gantt-*` variables declared on
`.p4b-gantt` (`-bg`, `-color`, `-muted-color`, `-border-color`, `-header-bg`, `-select-bg`, `-primary`, `-task-bg`,
`-project-bg`, `-milestone-bg`, `-task-text`, `-progress`, `-link-color`, `-radius`, `-font-family`, `-font-size`), with
fallbacks to `--p4b-theme-*` and `--bs-*`, so it follows light and dark mode without JS. To customize them, redefine them
with a selector more specific than `.p4b-gantt` (e.g. `:root .p4b-gantt`). `GanttTask.Color` paints one bar with a brand
color (`p4b-gantt-task-success`…). The classes of the toolbar, the placeholder and the Static SSR table come from
`IGanttStyleProvider`: a theme's style provider can implement it to change them (all members have defaults).

## Render modes

It requires interactivity (Server, WebAssembly or Auto). In **Static SSR** it does not load DHTMLX: it shows a notice and a
table of the tasks (name, start, end, duration, progress) in tree order. In prerendering it paints the toolbar and a
placeholder; the chart is drawn on the first interactive render.

## Content Security Policy

Everything is served from the same origin, without `eval`, without injected `<style>` and without web fonts from other
origins (the package removes DHTMLX's Google Fonts and serves its icon font as a file). DHTMLX does write `style="…"`
attributes in the HTML it generates, so the policy needs **`style-src-attr 'unsafe-inline'`** (already in the
recommended policy of Ph4Blazor). Task names are always escaped.

## License

The package is MIT. It includes DHTMLX Gantt 10 Community Edition (MIT, © XB Software): see `THIRD-PARTY-NOTICES.md`.
