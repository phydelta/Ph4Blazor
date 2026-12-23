# ADR-020 · Gantt chart: optional integration on DHTMLX Gantt Community Edition (MIT)

- **Status:** Accepted (2026-12-20). Proposed in issue #42; implemented in #152 (`Phydelta.Ph4Blazor.Integrations.Gantt`).
- **Related:** [ADR-005](ADR-005-scope-1.0.md) (the Gantt was left out of 1.0),
  [ADR-015](ADR-015-license-and-publishing.md) (MIT packages), [ADR-011](ADR-011-fullcalendar-calendar.md) and
  [ADR-009](ADR-009-echarts-charts.md) (pattern of the integrations with a JS library).

## Context

The Phoenix theme template used **dhtmlx-gantt 9**, which at that time was only offered under a GPL or commercial license.
That is why the migration plan (section 3.3) left it out and asked to evaluate another license option compatible with MIT.
Issue #42 collects it as a task: "Evaluate `GanttChart` with a license-compatible library".

What a Ph4Blazor `GanttChart` would need: tasks with start, end and progress, hierarchy (phases), dependencies with arrows,
day/week/month scales, today marked, drag to move and resize (with an event to .NET), light and dark mode with the theme's
variables, RTL, strict CSP and reasonable accessibility (at least an alternative table).

## Options (status as of December 2026; the licenses are checked in the package before implementing)

| Option | License (according to their announcements; to be verified in the package) | Fit | Risks |
|---|---|---|---|
| **DHTMLX Gantt Community Edition** (v10) | MIT since 10.0, according to its announcement; the PRO edition remains commercial | The most complete (grid + chart, dependencies, scales, drag); it is the one the template used | Check what remains in the MIT edition and that it does not require notices or limitations; heavier; injected styles (CSP) |
| **Frappe Gantt** (v1) | MIT | Small, SVG, vanilla JS, day/week/month views, drag and progress, dependencies | Irregular maintenance; no task grid or hierarchy; theme to adapt |
| **SVAR Gantt** | MIT since 2.4 (*open source* edition) | Complete | Only React/Svelte: its runtime would have to be packaged; unnatural for a *wrapper* |
| **ECharts (`custom` series)** | Apache-2.0, already in `Phydelta.Ph4Blazor.Charts` | No new dependency; light/dark theme already solved | Read-only in practice: dragging, dependencies and hierarchy are our own work |
| **Native component** (CSS grid/SVG in Blazor, no JS) | MIT (ours) | Works in Static SSR, accessible by construction, no extra CSP | No dragging except with a *pointer events* module (like `SortableList`); scales and dependencies are our own work |

## Proposed decision (in the evaluation of #42)

1. The Gantt **does not go in the core**: it is an optional package `Phydelta.Ph4Blazor.Integrations.Gantt`, like Calendar
   or Maps.
2. As the first option, **DHTMLX Gantt Community Edition** if its package confirms the MIT license without extra conditions:
   it covers the list of requirements and it is the one the template had. If not confirmed, **Frappe Gantt**, accepting a
   smaller API (no grid or hierarchy).
3. Pattern of the other integrations: the library copied into the package (versioned, with its license in
   `THIRD-PARTY-NOTICES.md`), our own *wrapper* with typed options, change events to .NET, and styles without an injected
   `style` (or authorized with the CSP nonce, like CodeMirror). In Static SSR, the task table.

## Consequences

- There is no code change in #42: the decision and the implementation go in a new issue if this ADR is accepted.
- Before implementing: check the license in the `package.json`/`LICENSE` of the chosen package and its activity, and measure
  its weight and its behavior under the demo's strict CSP.

## Verification and decision (2026-12-20, issue #152)

Checked in the npm packages (`package.json` and `LICENSE*`), not only in the announcements:

- **`dhtmlx-gantt` 10.1.2**: `"license": "MIT"` and `LICENSE.md` with the MIT license (Copyright (c) 2026 XB Software), with
  no added clauses. It ships the source code and an ES module (`codebase/dhtmlxgantt.es.js`, 1.4 MB uncompressed) that exports
  the `Gantt` factory (several instances per page) and `escapeHTML`. No `eval` or `new Function` and no injected `<style>`;
  **it does** write `style="…"` attributes in its HTML (it needs `style-src-attr 'unsafe-inline'`), and its style sheet loaded
  Inter from Google Fonts and an icon font at a `data:` URL. The MIT edition does not include automatic scheduling, critical
  path, resources, work calendars, baselines or constraints (those are in PRO).
- **`frappe-gantt` 1.4.1**: MIT (Copyright (c) 2024 Frappe Technologies), 67 KB, compatible with the strict CSP (CSSOM), but
  without a task grid or hierarchy.

Decision (chosen by the user): **DHTMLX Gantt Community Edition 10**. It covers the list of requirements (grid, hierarchy,
milestones, dependencies, scales, bar dragging, progress and links, keyboard and WAI-ARIA, RTL, 32 languages), and the only
concession, `style-src-attr 'unsafe-inline'`, is already in the recommended policy of [csp.md](../csp.md).

How it is integrated:

- `scripts/actualizar-dhtmlx-gantt.mjs` copies the ESM and the style sheet into `wwwroot/vendor/dhtmlx-gantt/`, checks that the
  package is still MIT, removes the Google Fonts `@font-face` rules, extracts the icon font to a file and fails if anything from
  another origin remains.
- `GanttChart` creates its own instance, disables DHTMLX's lightbox and dialogs (events to .NET replace them), escapes task
  names, and reverts drags and links that .NET cancels. Theme with the `--dhx-gantt-*` variables redefined in `css/gantt.css`;
  Blazor classes in `IGanttStyleProvider` (an interface of the package with default values). In Static SSR, a task table.
- If a future version changed the license of the Community Edition, the script would stop copying it, and the version already
  published would remain MIT; the alternative would be Frappe Gantt with a smaller API.
