# ADR-011 · Calendar: our own wrapper of FullCalendar 6, packaged as an ES module

- **Status:** Proposed (2026-11-12, issue #36)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Builds on:** [ADR-003](ADR-003-javascript-replacement.md) (FullCalendar is on the list of libraries that are
  **wrapped**) and [ADR-004](ADR-004-packaging.md) (optional package `Ph4Blazor.Integrations.Calendar`).

## Context

The Calendar app in the Phoenix theme template uses FullCalendar 6, loaded as a global script from `vendors/`, with
its own header (`headerToolbar: false` and `data-event`/`data-fc-view` buttons) and its own styles. For Blazor we had
to decide:

1. **Which FullCalendar.** Third-party Blazor wrappers exist (paid or unmaintained) that fix their own API and their
   own copy of the library. Branch 7 (`latest` on npm since 2026) changes the API and ships CSS separately;
   the Phoenix theme template (v1.23.0) is built on 6.
2. **How to load it without npm in the build and under the strict CSP** of `docs/csp.md`. Version 6 is published as ESM
   with bare specifiers (`@fullcalendar/core`, `preact`) or as a global *bundle* (`var FullCalendar=…`), and it
   **injects its styles from JS** into a `<style>` (with `style-src 'self'` this is blocked and the browser logs it as
   an error), with the icon font at a `data:` URL (`font-src 'self'` blocks it).
3. **Who draws the toolbar**: FullCalendar's (classes `fc-button`, texts in its own language) or our own.

## Decision

- **Our own wrapper** (`EventCalendar`) over **FullCalendar 6.1.x standard (MIT)**, the same version the Phoenix theme
  template uses. No premium plugins (resource/timeline) and no new NuGet dependencies.
- **Versioned copy in the package** with `scripts/actualizar-fullcalendar.mjs` (same pattern as Floating UI): the
  minified global bundle is turned into an ES module by adding `export default FullCalendar;` (and the locales, which
  import it); the CSS it injects is extracted to `fullcalendar.css`, the icon font to `fcicons.ttf`, and the injection
  is disabled (the function that creates the `<style>` returns without doing anything). Each change checks that its
  pattern appears exactly once: if a version changes that code, the script fails. The component's module
  (`EventCalendar.razor.js`) imports FullCalendar with a relative path and links the two style sheets if the page does
  not have them. Result: no CDN, no `eval`, no `<style>` and no `data:`; the strict CSP needs no exceptions.
- **Toolbar in Blazor** (`headerToolbar: false`, as in the Phoenix theme template) with classes from
  `IStyleProvider.Calendar*` and texts from `IPh4Texts`: the look follows the theme (Phoenix or Bootstrap) and it is
  accessible (`role="toolbar"`, `aria-live` title, `aria-pressed` on the views). The calendar itself is drawn by
  FullCalendar with its `fc-*` classes; the package's style sheet `css/calendar.css` gives them the theme's look
  (derived from third-party styles, see THIRD-PARTY-NOTICES.md; with `var(--p4b-theme-…, var(--bs-…))`), instead of
  the shared style sheets of the themes.
- **Data in .NET**: `CalendarEvent` (ISO 8601 dates: `yyyy-MM-dd` for all-day events with an exclusive end, wall-clock
  time without zone for `Unspecified`/`Local`, `Z` for `Utc`), fixed events (`Events`) and range-based events
  (`EventsProvider`, with cancellation), and drag and resize callbacks that .NET can **cancel** (JS waits for the
  response and calls `revert()`). JS keeps only one key per event; the handlers receive the same instance the
  application passed.
- **Language** from the culture (`CurrentUICulture` → FullCalendar's `locale`; first day of the week from
  `CurrentCulture`).

## Consequences

- Updating FullCalendar means running the script and reviewing the diff; if version 6 changes internally, the script
  warns. Moving to version 7 will require reviewing the wrapper and the style sheet (another ADR).
- The package weighs about 340 KB of static files (FullCalendar + locales), which are only downloaded when the first
  calendar is created.
- Our copy of FullCalendar carries its own change (no style injection), documented in `THIRD-PARTY-NOTICES.md`.
- Requires interactivity: in Static SSR a list of the fixed events is rendered, without controls.
