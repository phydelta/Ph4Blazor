# ADR-003 · JavaScript replacement

- **Status:** Accepted (2026-11-01, issue #5); the *sortable* point, modified by [ADR-008](ADR-008-drag-and-drop.md)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Plan:** section 3.3 (complete table per library)

## Context

The Phoenix theme template runs its behavior with ~70 initializers that look for `data-*` attributes in the DOM, and
with about 40 third-party libraries. A script that modifies the DOM managed by Blazor breaks its *diffing*.

## Decision

For each piece of JavaScript of the Phoenix theme, one of three solutions is applied (details in table 3.3 of the plan):

1. **Native in C#** (default): all of `bootstrap.js` (collapse, accordion, tabs, alert, carousel, modal, offcanvas,
   toast, dropdown, tooltip, popover), theme/layout (`config.js`, `theme-control.js`, `navbar-*.js`), tables
   (list.js → `DataTable<TItem>`), choices, flatpickr (ranges with our own `DatePicker`), dropzone, rater, nouislider,
   wizard and validation, carousels, lightbox, isotope and sortable (HTML5 drag and drop). **`bootstrap.js` is not
   loaded.**
2. **Minimal JS** in ES modules placed alongside the components (`.razor.js`), loaded on demand, only where the browser
   requires it: positioning popups with **Floating UI** (replaces Popper), *focus trap* and body scroll locking,
   `localStorage`.
3. **Wrapped by interop**, in optional packages: **ECharts 6** (`Charts`), **TinyMCE** (`Integrations.Editor`),
   **FullCalendar 6** (`Integrations.Calendar`) and **Leaflet** (`Integrations.Maps`).
4. **Discarded**: chart.js, swiper, simplebar/overlayscrollbars (CSS), countup, typed.js, lottie, gsap, anchor-js,
   prism, lodash, dayjs, is_js, imagesloaded, FontAwesome's `all.min.js` (a CSS webfont instead), **mapbox-gl** and
   **Google Maps** (keys and licenses), and **dhtmlx-gantt** (GPL/commercial; it will be reconsidered with another
   option after 1.0).

## Consequences

- No third-party script touches the DOM managed by Blazor; the behavior is tested with bUnit.
- More own C# code (selects, date picker, data table) in exchange for not depending on `data-*` plugins.
- Licenses to watch in the optional packages: TinyMCE 7+ (GPL or commercial, `license_key`).
