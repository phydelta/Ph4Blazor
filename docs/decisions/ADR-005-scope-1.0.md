# ADR-005 · Scope of version 1.0

- **Status:** Accepted (2026-11-01, issue #5)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Plan:** sections 2 (out of scope), 3.4 and 4

## Context

The Phoenix theme template includes ~200 example pages (dashboards, complete apps, documentation pages). Porting all of
them would indefinitely delay a usable version of the libraries.

## Decision

1.0 includes:

- The Phoenix and Bootstrap themes, `IStyleProvider`, `ThemeState` and `ThemeHead` (M1).
- The base, interactive, forms and data components from the inventory in 3.4 (M2, M4, M5).
- The complete layout: shell, navbars (vertical, top, slim, combo, dual), customizer, authentication and errors (M3).
- The optional integrations Charts, Editor, Calendar and Maps (M6).
- In the demo, a **representative selection of dashboards** to validate the components (M7).

**After 1.0**: the complete apps (`Kanban`, `Chat`, `EmailList`, `FileManager`, `Feed`…), the rest of the example pages
and the Gantt chart.

## Consequences

- Parity is measured against `modules/components`, `modules/forms`, `modules/tables`, `documentation/layouts` and
  `pages/authentication` of the Phoenix theme template, not against all the pages.
- The ported pages live in the demo, not in the libraries.
