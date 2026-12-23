# Phydelta.Ph4Blazor

Native **Blazor** components (layout, navigation, forms, tables, overlays and services) built on the Bootstrap 5.3
class vocabulary plus Ph4Blazor's own extensions. **No theme CSS included**: the look comes from a theme package
(for example `Phydelta.Ph4Blazor.Themes.Bootstrap`), so styling is decoupled from behavior.

Works in every render mode (Static SSR, Interactive Server, Interactive WebAssembly and Auto): components never set
`@rendermode`, and those that need interactivity degrade gracefully in Static SSR.

## Getting started

```sh
dotnet add package Phydelta.Ph4Blazor
dotnet add package Phydelta.Ph4Blazor.Themes.Bootstrap
```

```csharp
// Program.cs (server, and the WebAssembly client if there is one)
builder.Services.AddPh4Blazor().AddBootstrapTheme();
```

```razor
@* _Imports.razor *@
@using Phydelta.Ph4Blazor

@* App.razor, inside <head>: the theme stylesheets and the no-flash init script *@
<Phydelta.Ph4Blazor.Themes.Bootstrap.ThemeHead />
```

The theme decides the CSS classes through `IStyleProvider` (Bootstrap 5.3 by default); you can override any of them
by deriving from `Bootstrap5StyleProvider`.

## What's included

- **Basics:** `Button`, `ButtonGroup`, `Badge`, `Alert`, `Spinner`, `Progress`, `Placeholder`, `Avatar`, `Card`,
  `ListGroup`, `Accordion`, `Collapse`, `Tabs`, `Nav`, `Breadcrumb`, `Pagination`, `Timeline`, `TreeView`, `Indicator`.
- **Layout and navigation:** `Ph4Layout`, vertical/top/combo navbars, `SettingsPanel`, `SplitPane`, `Scrollspy`,
  `TableOfContents`, `CommandPalette`, keyboard shortcuts (`Hotkey`, `HotkeyService`).
- **Overlays:** `Modal`, `Offcanvas`, `Dropdown`, `Tooltip`, `Popover`, `Toast` (with `ToastService`), confirmation
  dialogs, `Lightbox`, `Carousel`, `LinkPreview`, `ZoomPanViewer`.
- **Forms:** inputs over Blazor's `Input*` components with theme validation classes, `Select`/`MultiSelect`,
  `DatePicker`/`DateRangePicker`, `FileDropZone`, `Rating`, `RangeSlider`, `Wizard`, ready-made authentication forms.
- **Data:** `Table`, `DataTable<TItem>` (sorting, filtering, paging, selection), `SortableList`, `DiffView` and
  `MergeView`.
- **Theme and preferences:** light/dark/auto color scheme, RTL and layout preferences with `ThemeState`,
  `<ThemeInitScript />` (no flash during prerender), `ThemeToggle` and `InputColorScheme`.
- **Localization:** built-in texts in English (the fallback for any culture) and Spanish behind `IPh4Texts`, replaceable by your own.

Dropdowns, tooltips and popovers are positioned with [Floating UI](https://floating-ui.com) (MIT, bundled), loaded
from a JS module only when first needed. No `bootstrap.js` is required.

Optional packages: `Phydelta.Ph4Blazor.Icons` (Feather and Font Awesome Free), `Phydelta.Ph4Blazor.Charts` (Apache
ECharts), `Phydelta.Ph4Blazor.Integrations.Calendar` (FullCalendar), `.CodeEditor` (CodeMirror), `.Editor` (TinyMCE)
and `.Maps` (Leaflet).

## License

MIT. Third-party material bundled in this package is listed in `THIRD-PARTY-NOTICES.md`.
