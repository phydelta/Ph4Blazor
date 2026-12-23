# Migration plan for the Phoenix theme template (v1.23.0) to Blazor

> **Note (2026-11-18).** Historical document: the library is now called **Ph4Blazor** and the Phoenix theme is one of
> its two themes ([ADR-014](decisions/ADR-014-rebranding-ph4blazor.md)). The package, type and route names in this plan
> have been updated; the decisions and the history have not.

> Status: **accepted** (2026-11-01, issue #5). M0 (infrastructure) published as `v0.1.0-alpha.1`;
> M1 (theme and styles) and M2 (base and interactive components) completed and published as `v0.2.0-alpha.1`;
> M3 (layout and navigation) published as `v0.3.0-alpha.1`; M4 (forms) published as `v0.4.0-beta.1`, the first
> beta; M5 (data: tables, visualization, *sortable* and diffs) and M6 (integrations: ECharts, TinyMCE,
> FullCalendar, Leaflet and CodeMirror), together with the rebranding to Ph4Blazor and the migration to .NET 11,
> published as `v0.5.0-beta.1`; the QuickGrid integration (#88), postponed at that time, is resumed in v1.2.0.
> Milestone S (components for S-Brain: `CommandPalette`, `TableOfContents`, `LinkPreview` and `ZoomPanViewer`)
> published as `v0.6.0-beta.1`. M7 closed with `v1.0.0` (2026-12-06, the first version on nuget.org) and
> `v1.1.0` (`MermaidDiagram`); the work after 1.0 is in [section 4.1](#41-after-10). Each block of work
> has its issue; this document is the design reference common to all of them. The architecture decisions
> are in [`decisions/`](decisions/README.md) (ADR-001 to ADR-013): if something changes, it is recorded in a new
> ADR.

## 1. Starting point

`vendor/phoenix-v1.23.0/` (removed from the repository in #97; it remains in the git history) was the distributable
of the Phoenix theme (ThemeWagon): a static dashboard template, generated with Gulp from:

| Folder | Content | Figures |
|---|---|---|
| `src/scss` | Theme on **Bootstrap 5.3.6** (`theme.scss` imports the Bootstrap SCSS and extends it). Own variables (`_variables.scss`, `_variables-dark.scss`), light/dark mode with CSS custom properties (`root/_light.scss`, `root/_dark.scss`) and RTL generated with `rtlcss`. | 101 files |
| `src/scss/theme` | Component styles (buttons, badges, avatar, cards, navbars…), **plugin** styles (`plugins/`: choices, flatpickr, dropzone, gantt, leaflet, swiper, tinymce…) and styles for **example pages** (`_crm`, `_ecommerce`, `_stock`, `_travel-agency`, `_landing`, `_kanban`, `_email`, `_chat`…). | ~75 partials |
| `src/js/theme` | About 70 initializers that look for `data-*` attributes in the DOM and mount third-party plugins (list.js, choices, flatpickr, dropzone, echarts, sortable, swiper, tinymce, fullcalendar…) or their own behavior (`theme-control.js`, `navbar-vertical.js`, `bulk-select.js`, `wizard.js`…). | 197 JS files |
| `src/js/config.js` | Configuration persisted in `localStorage`: light/dark/auto theme, menu position (vertical, horizontal, combo, dual), menu style, RTL, collapsed navbar. | |
| `src/pug` | Layouts, *mixins* (template components) and ~200 pages: dashboards (e-commerce, CRM, project management, travel agency, stock), apps (CRM, e-commerce, email, kanban, chat, calendar, gantt, file manager, social, events…), pages (auth, errors, pricing, FAQ, landing…) and module documentation (components, forms, tables, utilities, icons, ECharts). | 559 templates |
| `public/` | Compiled output: HTML, CSS (`theme.css`, `theme-rtl.css`, `user.css`), images (117 MB), video and `vendors/` (40 libraries). **Not versioned.** | 210 MB |

Relevant third-party dependencies (`package.json`): bootstrap 5.3.6, @popperjs/core 2, echarts 5.6,
chart.js 4, choices.js 11, flatpickr 4, dropzone 6 beta, list.js 2, tinymce 7, fullcalendar 6, dhtmlx-gantt 9,
leaflet 1.9 (+markercluster), mapbox-gl 3, swiper 11, sortablejs 1.15, nouislider 15, rater-js, glightbox,
bigpicture, isotope, simplebar, lottie, gsap, typed.js, countup, feather-icons, fontawesome-free 6.7,
unicons (CDN), dayjs, lodash, is_js, anchor-js, prismjs.

## 2. Goals

1. **Blazor as native as possible**: the behavior (collapsing, expanding, opening modals, tabs,
   filtering/sorting/paging tables, validation, multiple selection, wizard, light/dark theme…) is implemented
   in C# with the Blazor component model. **`bootstrap.js` is not loaded**, nor the `data-*` initializers of the
   Phoenix theme: no third-party script may touch the DOM that Blazor manages.
2. **Reusable libraries** published as NuGet packages (originally a private feed; nuget.org since 1.0.0, ADR-015),
   usable from any render mode: Static SSR, Interactive Server, Interactive WebAssembly and Auto. The components do
   not set `@rendermode`.
3. **Style separated from behavior**: the components do not include theme CSS. A theme package provides the CSS
   (and optionally a class mapping). Changing the style = changing the theme package.
4. JS interop only where the browser requires it (positioning popups, focus, scroll, `localStorage`, third-party
   libraries without a reasonable alternative in .NET), with ES modules placed alongside the components
   (`.razor.js`) and loaded on demand.
5. Update third-party libraries when it adds value (latest Bootstrap 5.3.x, Popper → Floating UI, ECharts 6,
   TinyMCE 8…) and remove those that Blazor makes unnecessary.

**Out of scope** (at least for 1.0, [ADR-005](decisions/ADR-005-scope-1.0.md)): porting the ~200 example pages one
by one. The dashboard/app pages are *demos* of the theme; a representative selection will be ported to the demo
project to validate the components, not as part of the libraries.

## 3. Proposed architecture

```
Ph4Blazor/
├─ src/
│  ├─ Ph4Blazor/                      ← RCL: components and behavior, WITHOUT theme CSS
│  ├─ Phydelta.Ph4Blazor.Icons/                ← RCL: Icon component + Feather set (inline SVG) + FontAwesome classes
│  ├─ Phydelta.Ph4Blazor.Themes.Phoenix/       ← static RCL: compiled CSS of the Phoenix SCSS (+RTL), fonts, brand images
│  ├─ Phydelta.Ph4Blazor.Themes.Bootstrap/     ← static RCL: "vanilla" Bootstrap 5.3 + compatibility layer
│  ├─ Phydelta.Ph4Blazor.Charts/               ← RCL: wrapper for Apache ECharts (JS interop)
│  └─ Phydelta.Ph4Blazor.Integrations.*/       ← optional RCLs per heavy library: Editor (TinyMCE), Calendar (FullCalendar), Maps (Leaflet)
├─ samples/
│  └─ Phydelta.Ph4Blazor.Demo/                 ← Blazor Web App (Auto: server project + .Client) with the living documentation
├─ tests/
│  ├─ Phydelta.Ph4Blazor.Tests/                ← xUnit + bUnit
│  └─ …Tests per package
├─ Directory.Build.props / Directory.Packages.props (single version and central package management)
└─ Ph4Blazor.slnx
```

Dependencies: `Themes.*` and `Integrations.*` depend on `Phydelta.Ph4Blazor`; `Phydelta.Ph4Blazor` does not depend
on any theme. An application references `Phydelta.Ph4Blazor` + **one** `Themes.*` package + the ones it needs.

- **.NET 11** (STS; migrated from .NET 10 LTS). C# with `nullable` and `TreatWarningsAsErrors`. Central version
  management (`Directory.Packages.props`), single version for all packages in `Directory.Build.props`.
- Registration: `builder.Services.AddPh4Blazor(o => …)` + `.AddPhoenixTheme()` (Phoenix theme) / `.AddBootstrapTheme()`.
- In the application's `<head>`: `<ThemeHead />` (provided by the theme package) emits the `<link>` tags for the CSS
  and a minimal inline script that applies `data-bs-theme`/`dir` before the first paint (avoids the light→dark
  *flash* during prerendering). Render modes: [ADR-002](decisions/ADR-002-render-modes.md).

### 3.1 Separation of style ([ADR-001](decisions/ADR-001-class-contract.md))

The **class contract** between components and themes is the **Bootstrap 5.3** vocabulary (`btn btn-primary`,
`card`, `nav nav-tabs`, `form-control`, `is-invalid`…) plus a small, explicit set of **extensions** added by the
Phoenix theme (variants `btn-phoenix-*`/`btn-subtle-*`, `badge-phoenix`, `avatar`, `navbar-vertical`,
`navbar-top`, the `phoenix-offcanvas` of the Phoenix theme…).

- Components do not write loose class literals; they get them from an **`IStyleProvider`** (registered in DI)
  with semantic methods (`Button(variant, size, outline)`, `Badge(...)`, `Alert(...)`…). The default
  implementation returns Bootstrap 5.3.
- A theme package provides: the CSS + (optionally) its `IStyleProvider`, which inherits from the Bootstrap one and
  only overrides what changes. This makes a "non-Bootstrap" theme (Tailwind, Fluent…) possible without touching the
  components, although the 1.0 goal is themes compatible with Bootstrap.
- Visual customization is done with **CSS custom properties** (`--bs-*` and those of the Phoenix theme), not by
  recompiling.
- `Themes.Bootstrap` includes a `ph4blazor-compat.css` layer that gives reasonable styling to the extensions, to
  show that the library works without the Phoenix theme. The demo will allow switching theme on the fly.
- Common parameters in all components: `Class`, `Style` and `AdditionalAttributes` (`CaptureUnmatchedValues`),
  which are combined with, and never replace, the generated classes.

### 3.2 Style pipeline

- The SCSS of the Phoenix theme is compiled **inside the build** of the `Themes.Phoenix` project (an MSBuild target
  that runs `npm ci` + `sass` with a cache based on inputs/outputs), taking Bootstrap from npm. The generated CSS is
  a static file of the RCL (`_content/Phydelta.Ph4Blazor.Themes.Phoenix/css/phoenix.min.css`).
- The SCSS is split into two outputs:
  - `phoenix.css` (Phoenix theme): variables, light/dark root, reboot, components, navbars, utilities. What any app
    needs.
  - `phoenix-apps.css` (Phoenix theme, optional): styles for example pages (`_crm`, `_ecommerce`, `_travel-agency`,
    `_stock`, `_landing`, `_kanban`, `_chat`, `_email`…), useful for the demo and for anyone who copies those screens.
  - The plugin styles (`plugins/_*.scss`) travel with their integration package.
- RTL outputs with `rtlcss` (`phoenix.rtl.min.css` in the Phoenix theme). The header component chooses the sheet
  according to the configuration.
- Customization by the consumer: document how to compile their own CSS with `_user-variables.scss` (the package
  includes the source SCSS in `scss/`) or by overriding custom properties.

### 3.3 Behavior: replacing JavaScript ([ADR-003](decisions/ADR-003-javascript-replacement.md))

| Phoenix theme / third party | Use in the Phoenix theme | In Blazor |
|---|---|---|
| bootstrap.js (collapse, accordion, tab, alert, button, carousel) | Component behavior | **Native C#** (state in the component, classes and `aria-*` from Razor, CSS animations with `transitionend` via event). |
| bootstrap.js (dropdown, tooltip, popover) + Popper 2 | Positioned popups | **Native** + minimal JS module with **Floating UI** (Popper's successor) only to calculate the position; closing on outside click / Escape. |
| bootstrap.js (modal, offcanvas, toast) | Overlays | **Native** (`ModalService`/`ToastService` + components) + minimal JS for the *focus trap* and locking the `body` scroll. |
| `config.js`, `theme-control.js`, `navbar-*.js` | Theme, layout, menu | **Native**: `ThemeState` (service + cascade) persisted in `localStorage` via interop and read during prerendering from a cookie. |
| list.js, `bulk-select.js`, `advance-ajax-table.js` | Tables with search, sorting, paging, selection | **Native**: `DataTable<TItem>` component (sorting, filtering, paging, selection, virtualization with `Virtualize`, `ItemsProvider` for remote data). Styling `QuickGrid` as an alternative is being considered. |
| choices.js | Select with search and multiple selection | **Native**: `Select<T>`/`MultiSelect<T>` with search, *tags* and keyboard support. |
| flatpickr | Date/range picker | **Native** for simple date/time (styled `InputDate`) + own `DatePicker` for ranges; flatpickr is discarded. |
| dropzone | File upload | **Native**: `FileDropZone` over `InputFile` (drag and drop, preview, progress). |
| rater-js | Rating | **Native**: `Rating`. |
| nouislider | Double-handle slider | **Native**: `RangeSlider` (two overlapping `input type=range`). |
| `wizard.js`, `form-validation.js`, `password-toggle.js`, `quantity.js` | Forms | **Native**: `Wizard`, integration with `EditForm`/`DataAnnotationsValidator`, `InputPassword`, `InputQuantity`. |
| swiper / carousel | Carousels | **Native**: `Carousel` (Bootstrap) in C#. Swiper is discarded unless a concrete need arises. |
| glightbox, bigpicture | Lightbox | **Native**: `Lightbox` over the `Modal`. |
| isotope | Grid filtering | **Native**: CSS grid + filtering in C#. |
| sortablejs | Drag and drop (kanban, lists) | **Native** with Blazor's HTML5 drag and drop (`ondragstart`/`ondrop`); SortableJS only if touch requires it. |
| simplebar, overlayscrollbars | Scrollbars | **Removed**: `scrollbar-width`/`::-webkit-scrollbar` in CSS. |
| countup, typed.js, lottie, gsap, anchor-js, prism, lodash, dayjs, is_js, imagesloaded | Effects and utilities | **Removed** or replaced by trivial components (`CountUp`, `TypedText`) in C#. |
| feather-icons, fontawesome (`all.min.js`), unicons | Icons | **`Phydelta.Ph4Blazor.Icons`**: Feather as inline SVG generated in C# (no JS); FontAwesome via CSS **webfont** (not the `all.min.js`, which replaces `<i>` with `<svg>` and breaks Blazor's *diffing*). |
| echarts (+ chart.js) | Charts | **`Phydelta.Ph4Blazor.Charts`**: wrapper for ECharts 6 via interop, typed options, light/dark themes linked to `ThemeState`. chart.js is discarded (a single chart uses it). |
| tinymce | Rich text editor | **`Integrations.Editor`**: over the official `TinyMCE.Blazor` package (or our own wrapper), with the Phoenix theme skin. |
| fullcalendar | Calendar | **`Integrations.Calendar`**: wrapper for FullCalendar 6 via interop. |
| leaflet (+markercluster) | Maps | **`Integrations.Maps`**: wrapper for Leaflet. Mapbox and Google Maps are out of scope (they require keys/licenses). |
| dhtmlx-gantt | Gantt chart | **Out of 1.0** (at that time, GPL/commercial license). Since version 10 the Community Edition is MIT: `GanttChart` in the optional `Integrations.Gantt` package ([ADR-020](decisions/ADR-020-gantt-chart.md), #152). |

### 3.4 Component inventory (core library)

- **Base**: `Button`, `ButtonGroup`, `Badge`, `Alert`, `Avatar`/`AvatarGroup`, `Card` (+Header/Body/Footer),
  `ListGroup`, `Breadcrumb`, `Pagination`, `Progress`, `Spinner`, `Placeholder`, `CloseButton`, `Indicator`.
- **Interactive**: `Collapse`, `Accordion`, `Tabs`/`Nav`, `Dropdown`, `Tooltip`, `Popover`, `Modal`,
  `Offcanvas`, `Toast`, `Carousel`, `Scrollspy`.
- **Layout**: `Ph4Layout` (shell), `NavbarVertical`, `NavbarTop` (default/slim), `NavbarCombo`,
  `NavbarDual`, `NavMenu`/`NavItem` with a data model, `SearchBox`, `NotificationDropdown`,
  `ThemeToggle`, `SettingsPanel` (customizer), `Footer`, authentication layouts (simple, card, split),
  error pages.
- **Forms**: styled `Input*` over Blazor's own (`InputText`, `InputNumber`, `InputSelect`,
  `InputCheckbox`, `InputRadioGroup`, `InputSwitch`, `InputTextArea`, `InputDate`, `InputFile`),
  `FloatingLabel`, `InputGroup`, `Select<T>`/`MultiSelect<T>`, `DatePicker`, `RangeSlider`, `Rating`,
  `FileDropZone`, `InputPassword`, `InputQuantity`, `Wizard`, styled `ValidationSummary`/`ValidationMessage`.
- **Data**: `DataTable<TItem>` (declarative columns, sorting, filtering, paging, bulk selection,
  `ItemsProvider`), `Timeline`, `TreeView`, `Stat`/KPI widgets, `EmptyState`.
- **Apps** (higher-level components, after 1.0): `Kanban`, `Chat` (+ `EmojiPicker`), `EmailList`/`EmailView`
  and `FileManager` in the core (#42); `Feed` is still pending.

## 4. Phases

| Milestone | Content | Result |
|---|---|---|
| **M0 · Infrastructure** | Repository, CI/CD, empty solution, conventions, empty tests and demo | `main` protected, PR with green CI, test release `v0.1.0-alpha.1` on the NuGet feed ✅ |
| **M1 · Theme and styles** | SCSS pipeline, `Themes.Phoenix`, `Themes.Bootstrap`, `IStyleProvider`, `ThemeState` (light/dark/auto, RTL), `ThemeHead`, icons | An empty app with the look of the Phoenix theme and theme switching without *flash* ✅ |
| **M2 · Base components** | Base and interactive components (section 3.4) | Parity with `modules/components` ✅ |
| **M3 · Layout and navigation** | Shell, navbars (vertical, top, slim, combo, dual), customizer, auth, errors | Parity with `documentation/layouts` and `pages/authentication` |
| **M4 · Forms** | Inputs, validation, select, dates, files, rating, slider, wizard | Parity with `modules/forms` |
| **M5 · Data** | DataTable, timeline, treeview, widgets | Parity with `modules/tables` and widgets |
| **M6 · Integrations** | Charts (ECharts), Editor, Calendar, Maps, CodeEditor | Optional packages published |
| **M7 · Demo, docs and 1.0** | Selection of dashboards/apps in the demo, documentation, accessibility, performance | Release `v1.0.0` on nuget.org ✅ (closed on 2026-12-06; what is pending moves to section 4.1) |

M1 blocks the rest (closed 2026-11-01). M2 closed 2026-11-01, with the review of render modes (#60). M2–M5 can
advance in parallel once `IStyleProvider` exists.

### 4.1 After 1.0

Reorganization of 2026-12-06. The 1.x versions do not break the API; breaking changes wait for a 2.0.

| Order | Milestone / block | Issues | Result |
|---|---|---|---|
| 1 | **v1.2.0** | #129 (CodeEditor: minimal change when receiving `Value`), #130 (English as the base language: internal texts and XML documentation), #124 phase 1 (unified names with `[Obsolete]` aliases), #88 (QuickGrid), #132 (decision on ELK in Mermaid) | Release `v1.2.0` |
| 2 | Demo images | #120 | The demo does not use template material |
| 3 | **GitHub** | #121 | Public code with a new history, **without `Themes.Phoenix`** (option B: the public demo uses the Bootstrap theme); Trusted Publishing on nuget.org |
| 4 | **Demo** | #82 (scalable i18n) → #81 (multilingual demo) → #38 (living documentation) | The demo as public documentation |
| — | No milestone | #119 (rewrite the Phoenix theme SCSS; it no longer blocks GitHub), #122 (migration guide, together with #119), #131 (API 2.0), #42 (Kanban, Chat, Email, FileManager; Gantt evaluated in ADR-020 and implemented in #152), #39 (example dashboards: commerce, CRM and projects in `/dashboards/*`) | Later |

## 5. Quality and ways of working

- Every change goes in through a **PR to `main`** (protected, *squash merge*), with the mandatory CI check.
  Details in [`workflow.md`](workflow.md).
- Each component is delivered with: bUnit tests (render, parameters, events, accessibility, *dispose*),
  a page in the demo and XML documentation of the public API.
- Accessibility: roles and `aria-*` equivalent to Bootstrap, keyboard navigation and focus management in
  all interactive components.
- Render compatibility: each component states whether it works in Static SSR (graceful degradation, e.g.
  `Collapse`/`Accordion` with `<details>`, links instead of buttons where possible) or requires interactivity.

## 6. Licenses and distribution ([ADR-004](decisions/ADR-004-packaging.md))

The Phoenix theme is derived from a **commercial template** from ThemeWagon. Its SCSS, images and compiled CSS
cannot be redistributed publicly: the repository is **private** and the packages are published only to the
**private NuGet feed** (superseded: see ADR-015, ADR-019 and ADR-021). `Phydelta.Ph4Blazor`, `Icons`, `Charts`,
`Integrations.*` and `Themes.Bootstrap` contain no Phoenix theme material and could be opened in the future if
desired; `Themes.Phoenix` never. Also review: TinyMCE 7+ (GPL or commercial license, requires a `license_key`),
FontAwesome Free (CC BY 4.0 / OFL / MIT), Feather (MIT), ECharts (Apache 2.0), standard FullCalendar (MIT),
Leaflet (BSD-2).

## 7. Risks

| Risk | Mitigation |
|---|---|
| SCSS of the Phoenix theme coupled to Bootstrap's `@import` (obsolete in Dart Sass) | Pin Dart Sass 1.x and silence deprecation warnings; migrate to `@use` only when Bootstrap does. |
| Theme *flash* and collapsed menu during prerendering | Cookie + inline script in `ThemeHead` before the CSS; `ThemeState` reads the cookie on the server. |
| Popups (dropdown/tooltip) in Static SSR | No interactivity means no popups: document it and offer degradation (`<details>`) where it makes sense. |
| Visual parity with the original | The demo reproduces the pages of `modules/` and they are compared with `public/` (Playwright screenshots as a later improvement). |
| Scope (hundreds of pages) | 1.0 covers components and layout; complete apps remain as optional examples. |
