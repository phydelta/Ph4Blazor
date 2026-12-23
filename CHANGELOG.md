# Changelog

All relevant changes to the Ph4Blazor packages (formerly Phoenix4Blazor, see ADR-014) are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/). All packages share the same version (`<Version>` in `Directory.Build.props`).

The public GitHub repository starts with a new history (#121): earlier versions have no tag there. The 1.x versions link
to their nuget.org page; the pre-releases (0.x) were only published to a private NuGet feed.

## [Unreleased]

## [2.0.0] - 2026-12-23

Major version: it unifies the public API and **breaks the 1.x names** (see the migration guide below). It is the first
version published from GitHub, and it brings three packages that were not on nuget.org: `Themes.Phoenix` (now MIT),
`Integrations.Gantt` and `Integrations.QuickGrid`. It includes the work planned for 1.2.0, which was never published.

### Added

- **New package `Phydelta.Ph4Blazor.Integrations.Gantt`** (#152, ADR-020 accepted): `GanttChart` on top of DHTMLX Gantt
  Community Edition 10.1.2 (MIT, copied into the package with `scripts/actualizar-dhtmlx-gantt.mjs`). Task grid with
  hierarchy, summaries and milestones, dependencies (`GanttLink`, all four types), scales day/week/month/quarter/year
  (`@bind-Scale`), bar dragging and progress (`OnTaskChange`), and cancelable new links (`OnLinkAdd`), `OnTaskClick`,
  `OnTaskOpen` (double click or Enter, instead of the DHTMLX lightbox), `OnLinkDoubleClick`, read-only overall or per
  task, Blazor toolbar (`IGanttStyleProvider`), light/dark theme with the theme variables, RTL and the language of the
  culture. In Static SSR, a task table. Requires `style-src-attr 'unsafe-inline'` (already in the recommended CSP).
  `Ph4TextKeys.Gantt*` texts in English and Spanish; demo page at `/apps/gantt`.
- **Application components** (#42), in the core and with no new dependencies:
  - `Kanban<TColumn, TItem>`: board of columns with draggable cards (mouse, pen, touch and keyboard) within a column
    and between columns, on top of `SortableList`; `OnItemMoved` with `KanbanItemMovedEventArgs.ApplyTo`.
  - `Chat` (two-panel frame), `ChatConversationList`/`ChatConversation`, `ChatHeader`, `ChatThread` (stays at the bottom
    without JS), `ChatMessage`, `ChatSeparator`, `ChatComposer` and `EmojiPicker` (replaces picmo; categories in
    `EmojiCatalog`).
  - `EmailList<TItem>` (inbox with selection, star, unread, attachments and date relative to the day), `EmailView` and
    `EmailAttachment`.
  - `FileManager<TItem>`: tile or list view, folders first, sorting by name, size or date, icons by type, and selection.
  - New methods in `IStyleProvider` (`Kanban*`, `Chat*`, `EmojiPicker*`, `Email*`, `FileManager*`) and their `p4b-*`
    rules in the shared layer of the two themes; internal texts in English and Spanish. Demo pages at `/apps/kanban`,
    `/apps/chat`, `/apps/correo` and `/apps/archivos`.
- **Migration guide from the Phoenix theme HTML** (#122): `docs/migrating-from-phoenix.md` maps the template's reusable
  *mixins*, layouts and `data-*` scripts to Ph4Blazor components, without reproducing template code.
  `MigrationGuideTests` checks that the tables are complete and that the components and demo routes cited exist.
- **Own, public Phoenix theme** (#119, ADR-019). `Phydelta.Ph4Blazor.Themes.Phoenix` has been rewritten from scratch,
  without material from the commercial template, and moves to the **MIT license** and to **nuget.org**. It is
  Bootstrap 5.3 with its own design tokens (light and dark palette, grays 50–1100, Nunito Sans) plus the
  `ph4blazor-compat.css` layer, shared with the Bootstrap theme, and the theme's own classes. The look belongs to the
  same family as the previous one, with small differences. The class and variable contract is checked by
  `PhoenixThemeContractTests`. The logo and the default avatars are original artwork.

- **`MermaidDiagram`: global configuration and ELK hosted by the application** (#132, #137, ADR-017). Optional
  registration `AddPh4Blazor().AddMermaidDiagrams(o => …)` with `MermaidDiagramOptions`:
  - `LayoutLoaders`: ES modules of *layout loaders* hosted by the application, such as `@mermaid-js/layout-elk`; the
    package still **ships without ELK** (elkjs is EPL-2.0). `scripts/actualizar-mermaid-elk.mjs` copies it into an
    application; the demo hosts it in `wwwroot/lib/mermaid-layout-elk` and uses it in `/integraciones/diagramas`.
  - `Layout` (and the `MermaidDiagram.Layout` parameter): default layout (`dagre`; `elk` if registered).
  - `AllowDiagramConfiguration` (and the parameter of the same name): with `false`, the `%%{init}%%` directives and the
    `config` in the front matter are ignored (the `title` is kept), for texts written by users or agents.
  - `SecureKeys`, `HtmlLabels`, `MaxTextSize` and `MaxEdges`.
- **QuickGrid integration** (#88), postponed from 0.5: the package `Phydelta.Ph4Blazor.Integrations.QuickGrid` is
  published on nuget.org and returns to the demo (`/tablas/quickgrid`). Updated to QuickGrid 11:
  - Sorting and the page go in the URL, as in QuickGrid 11 (`QueryParameterNameOptions`): the sortable headers of
    `ThemedPropertyColumn`/`ThemedTemplateColumn` and the pages of `ThemedPaginator` are links, so **sorting and
    paging also work in Static SSR**. `ThemedPaginator` takes the parameter name from the `ThemedQuickGrid` (with the
    original `QuickGrid`, `QueryParameterName`).
  - `ThemedQuickGrid` passes the new QuickGrid 11 parameters: `OnRowClick`, `QueryParameterNameOptions`,
    `InitialItemIndex`, `AnchorMode`, `ItemComparer`, and the method `ScrollToItemAsync`.
  - Styles of both themes: the headers of the `Themed*` columns looked like native buttons (with a border and not
    aligned with their column), because the scoped CSS of QuickGrid does not reach them; the original QuickGrid 11
    `Paginator` (links instead of buttons) recovers the theme icons, and the handle of the resizable columns no longer
    covers titles aligned to the end.
- **`Disabled` and `ReadOnly` on the form bases** (#124): `FormControlBase<TValue>` and `Ph4InputBase<TValue>` have both
  parameters, so all form controls accept them (`FormInput`, `FormTextArea`, `FormNumber`, `FormDate`, `FormSelect`,
  `FormCheck`, `FormRadioGroup`, `FormRange`, `InputPassword`, `InputQuantity`, `Rating`, `Select`, `MultiSelect`,
  `DatePicker`, `DateRangePicker`, `RangeSlider`, `FileDropZone`, `CodeEditor` and `TinyMceEditor`). The
  `disabled`/`readonly` attribute and the parameter are the same thing (Blazor does not distinguish case in parameter
  names). `FormRadioGroup Disabled` disables all its radio buttons. `CodeEditor` gains `Disabled`.
- **Package validation** (#124): when packing, ApiCompat compares the public API with that of the latest version on
  nuget.org (`PackageValidationBaselineVersion`) and fails if anything breaks. 2.0.0 is packed without a
  baseline, since it breaks the API on purpose (#131); once it is published, the baseline moves to 2.0.0.

### Breaking changes: migration guide from 1.x to 2.0 (#124, #131)

The 2.0 unifies the public API. 1.2.0 was never published, so the move goes straight from 1.1.0 to 2.0: the old names
**no longer exist** (there are no `[Obsolete]` aliases) and the compiler points out each use. In markup it is usually
enough to rename the attribute; where the type changes, the table says so.

**Names.**

| Before | Now |
| --- | --- |
| `Animation` (`Carousel`, `Lightbox`, `Modal`, `Toast`, `ModalOptions`, `ToastOptions`) | `Animated` |
| `CodeEditor`/`TinyMceEditor.DebounceMilliseconds` (`int`) | `Debounce` (`TimeSpan`) |
| `DataTable.SearchDelay` | `Debounce` |
| `Label` as accessible name (`TreeView`, `SortableList`, `SortableHandle`, `ZoomPanViewer`, `ThemeToggle`, `Spinner`, `Indicator`) | `AriaLabel` |
| `Select`/`MultiSelect`: `ValueSelector`, `TextSelector`, `DisabledSelector`, `GroupSelector`, `FilterFunc`, `SearchFunc` | `ItemValue`, `ItemText`, `ItemDisabled`, `ItemGroup`, `Filter`, `Search` |
| `TreeView`: `ChildrenSelector`, `TextSelector` | `ItemChildren`, `ItemText` |
| `Rating.AllowClear`, `DatePicker`/`DateRangePicker.ShowClear` | `Clearable` |
| `SearchBox.DismissLabel` | `ClearLabel` |
| `ModalHeader`/`OffcanvasHeader.ShowCloseButton` | `Dismissible` |
| `Alert.OnDismiss` | `OnHidden` |
| `Alert.Heading` | `HeadingContent` |
| `AccordionItem.Header`, `TabPanel.Header`, `PageHeader.TitleTemplate` | `TitleContent` |
| `Toast.Header`, `NavbarVertical.Header`, `Header` of the authentication forms | `HeaderContent` |
| `Footer` of the authentication forms and `SignOutForm` | `FooterContent` |
| `Accordion.Icon` (enum) | `IconStyle` |
| `DataTableColumn.Align` | `Alignment` |
| `DateCalendar.DateSelected` | `OnDateSelected` |
| `CodeEditor.LineNumbers` | `ShowLineNumbers` |
| `CommandPalette`: `IsOpen`, `OpenAsync`, `CloseAsync` | `IsVisible`, `ShowAsync`, `HideAsync` |
| `Lightbox`: `IsOpen`, `OpenAsync`, `CloseAsync`, `CurrentIndex` | `IsVisible`, `ShowAsync`, `HideAsync`, `ActiveIndex` |
| `Dropdown`, `Tooltip`/`Popover`, `DatePicker`/`DateRangePicker`: `ShowAsync`, `HideAsync` | `OpenAsync`, `CloseAsync` |
| `LinkPreview.HideAsync` | `CloseAsync` |
| `AddNavMenu`, `ReadThemeCookie` | `UseNavMenu`, `UseThemeCookie` |
| `Toast`/`ToastOptions.Autohide` | `AutoHide` |
| `Wizard.CurrentStep`, `CurrentStepChanged` (`@bind-CurrentStep`) | `ActiveIndex`, `ActiveIndexChanged` (`@bind-ActiveIndex`), as in `Carousel` |
| `TypedText.CurrentIndex` | `ActiveIndex`, as in `Lightbox` (`Wizard.CurrentIndex`, the effective step, and `WizardStepChangingEventArgs.CurrentStep`/`NewStep` do not change) |
| `DataTable.RowLabel` | `ItemLabel` |
| `DatePicker`/`DateRangePicker`/`DateCalendar.IsDateDisabled` | `ItemDisabled` |
| `FormControlBase<TValue>.Placeholder` (protected, for custom controls) | `EffectivePlaceholder` (`CodeEditor.Placeholder` no longer hides it with `new`) |

The rule they follow: the dialogs (`Modal`, `Offcanvas`, `Toast`, `CommandPalette`, `SettingsPanel`, `HotkeysHelp`,
`Lightbox`) use `Visible`/`IsVisible` with `ShowAsync`/`HideAsync`; the popups (`Dropdown`, `Tooltip`, `Popover`,
`Select`, `SearchBox`, `DatePicker`, `LinkPreview`, toolbar menus) use `Open`/`IsOpen` with `OpenAsync`/`CloseAsync`.

**Enums.**

| Before | Now |
| --- | --- |
| `DropdownAlignment`, `PaginationAlignment`, `TableColumnAlignment` | `Alignment` (`Start`, `Center`, `End`; `DropdownMenu` does not allow `Center`) |
| `SortableOrientation`, `SplitOrientation` | `Orientation` |
| `ModalSize.Default` | `ModalSize.Medium` |
| `Breakpoint.ExtraExtraLarge` | `Breakpoint.ExtraLarge2`, as `AvatarSize.ExtraLarge2` |
| `Breakpoint.None` | `Breakpoint.ExtraSmall`, except in `SplitPane.StackBelow` (see below) |
| `ModalFullscreen.ExtraExtraLargeDown` | `ModalFullscreen.ExtraLarge2Down` |

**Times as `TimeSpan`** (previously `int` in milliseconds; the name does not change): `Toast.Delay` and
`ToastOptions.Delay`, `Tooltip`/`Popover` `Delay` and `HideDelay`, `Carousel.Interval` and `CarouselItem.Interval`,
`LinkPreview` `OpenDelay` and `CloseDelay`, `SortableList.TouchDelay`. For example, `Delay="3000"` becomes
`Delay="TimeSpan.FromSeconds(3)"`.

**Breakpoints.** `Breakpoint.ExtraSmall` (the former `None`) is the class without infix: the behavior applies to all
widths. What can be disabled is a `Breakpoint?`, and `null` means "never".

- `Table`, `DataTable` and `ThemedQuickGrid`: `Responsive` changes from `bool` to `Breakpoint?` and
  `ResponsiveBreakpoint` disappears. `Responsive="true"` becomes `Responsive="Breakpoint.ExtraSmall"`;
  `Responsive="true" ResponsiveBreakpoint="Breakpoint.Medium"` becomes `Responsive="Breakpoint.Medium"`; in `DataTable`
  (which still scrolls by default), `Responsive="false"` becomes `Responsive="null"`.
- `Offcanvas.Responsive` changes to `Breakpoint?`: `null` (default) is a panel at all widths, as `None` was before.
- `SplitPane.StackBelow` changes to `Breakpoint?`: `null` (default) does not stack, as `None` did before; `ExtraSmall`
  stacks at all widths (new class `p4b-split-pane-stack-xs` in both themes). **Careful:**
  `StackBelow="Breakpoint.None"` must not be changed to `ExtraSmall` (it would compile and always stack): the attribute
  is removed.
- Custom style providers (`IStyleProvider`) change signature: `SplitPane(Orientation, Breakpoint?)`,
  `Pagination(Size, Alignment)`, `DropdownMenu(Alignment, Alignment?, Breakpoint)`, `DataTableHeaderCell(Alignment)`,
  `DataTableCell(Alignment)` and `SortableList(Orientation, bool)`; the default value of `Offcanvas`,
  `ContainedOffcanvasBackdrop` and `TableResponsive` becomes `Breakpoint.ExtraSmall`, and `BreakpointMinWidth` receives
  `ExtraSmall` instead of `None`.

**Namespace.** `Phydelta.Ph4Blazor.Theming` disappears: its types (`ThemeState`, `ThemeSettings`, `ColorScheme` and the
other theme enums, `IThemeSettingsSource`, `ThemeSettingsSerializer`, `ThemeToggle`, `InputColorScheme` and
`ThemeInitScript`) move to `Phydelta.Ph4Blazor`. The `@using`/`using Phydelta.Ph4Blazor.Theming` lines must be removed.
If the code uses another `ColorScheme` (for example, the one from Playwright) inside a `Phydelta.Ph4Blazor.*` namespace
or next to `using Phydelta.Ph4Blazor`, it must be qualified.

**`SettingsPanel`.** `Labels` (`SettingsPanelLabels`) is replaced by one parameter per text, as in the rest of the
components: `Title` and `Subtitle` keep their names, `Close` becomes `CloseLabel`, `ToggleLabel` stays, and the others
gain the suffix `Text` (`Reset` → `ResetText`, `Light` → `LightText`, `TopNavbarShapeUnavailable` →
`TopNavbarShapeUnavailableText`…). Those not set keep being the localized ones.

**Types and members that are no longer public** (they were implementation details): `EChartsJsonContext`,
`CalendarViewExtensions`, `ThemeSettingsSerializer.Serialize`/`Deserialize`/`FromQuery` (the constant
`ThemeControlParameter` stays public), `CookieThemeSettingsSource` (it is registered with `UseThemeCookie`),
`HotkeyService.DetectPlatformAsync` and `ThemeFieldCssClassProvider.Install`/`GetInstalled`/`IsValidShown` (to mark the
valid fields, use `<FieldValidationClasses ShowValid="true" />`). `Events.EventHandlers` stays public: the Razor
compiler does not recognize `@ontransitionend` if the class is internal.

**Immutable ECharts events.** The properties of `EChartEventArgs` and `EChartLegendSelectChangedEventArgs` become
`init`, and `EChartLegendSelectChangedEventArgs.Selected` becomes `IReadOnlyDictionary<string, bool>`.

**Removed.** `PhoenixThemeOptions.IncludeApps`, `PhoenixThemeAssets.AppsStylesheet` and `AppsStylesheetRtl` (#119),
which had no effect since `phoenix-apps.css` stopped existing.

### Changed

- Repository security: CodeQL analysis (C#, JavaScript and workflows), Dependabot, `CODEOWNERS`, protected release tags
  and approval before publishing. From this version, the packages attached to the GitHub release carry a build
  provenance attestation. README rewritten.
- `Phydelta.Ph4Blazor.Themes.Phoenix` is compiled with **Dart Sass 2**. Bootstrap 5.3 does not support it by itself: the
  new `scss/_compat-sass-2.scss` defines the color functions it needs. The look does not change. Whoever recompiles the
  theme needs Dart Sass 1.79 or later.
- GitHub Actions workflows on the Node.js 24 versions of the actions: `actions/checkout@v7` and
  `actions/upload-artifact@v7` (`NuGet/login@v1` already runs on Node.js 24).
- **The repository moves to GitHub** (#121, ADR-021): `phydelta/Ph4Blazor` becomes the main repository (issues,
  pull requests, CI and releases). The Gitea workflows (`.gitea/`) and the publishing to the private NuGet feed
  (`ci/publicar-release.sh`) are removed; releases publish on nuget.org with Trusted Publishing and create the GitHub
  release. `scripts/proteger-main.sh` configures the repository on GitHub, and `docs/workflow.md`, `CLAUDE.md` and the
  repository agents are in English and describe the GitHub workflow.
- Code comments and test names in English (#121): XML documentation, comments in C#, Razor, JS, CSS,
  SCSS, resx and scripts; test methods, classes, files, folders and namespaces (`Phydelta.Ph4Blazor.Tests.Components`,
  `...Demo.Tests.Documentation`…). The demo test filter is still `--filter-namespace Phydelta.Ph4Blazor.Demo.Tests.Http`.
  The inline script of `ThemeInitScript` changes only in its comments, but its **SHA-256 hash changes**: a CSP that
  hardcodes the hash must recompute it from `ThemeInitScript.Script` (`docs/csp.md`); computing it at startup, as
  that guide shows, needs no change.
- Documentation in English (#121, phase 2): `docs/`, the ADRs, this CHANGELOG, the READMEs and the third-party notices
  of the packages. The files get English names (`docs/decisions/`, `docs/components.md`, `docs/render-modes.md`,
  `docs/workflow.md`…; `samples/Phydelta.Ph4Blazor.Demo/IMAGES.md`) and every reference is updated.
- Publishing on GitHub (#121, phase 1): GitHub Actions workflows (`.github/workflows/`: CI and Release with
  **Trusted Publishing** on nuget.org and a GitHub release), `RepositoryUrl` and `PackageProjectUrl` set to
  `https://github.com/phydelta/Ph4Blazor`, SourceLink when building in GitHub Actions, `SECURITY.md`, `CONTRIBUTING.md`
  and the issue and PR templates. `ci/auditar-paquetes.sh` now requires the GitHub URLs in the `.nuspec`.
- Demo: new page **Guide › Render modes** (`/guia/modos-de-render`) with the compatibility of each component and service
  with Static SSR, prerendering and Server · WebAssembly · Auto (a summary of `docs/render-modes.md`; a test checks that
  each public component has its row). The page `/interactividad` disappears: its counter moves to the new page. Menu
  reorganized: Guide (with Render modes and Localization), Library, Layout, Integrations (also Calendar and Gantt) and
  Examples (dashboards, apps and authentication).
- `Phydelta.Ph4Blazor.Themes.Phoenix` (#119): `phoenix.css` changes internally, because it is now Bootstrap with tokens
  plus the compatibility layer. The classes and the `--phoenix-*` custom properties used by the components and the demo
  are kept; those of the template that nobody used (about 3,000) disappear. The package ships `scss/` with the new SCSS
  to recompile with your own variables.
- **Demo: own images instead of the template's** (#120). The backgrounds, the illustrations (sign-in, signed-out,
  sign-up completed, and the 403, 404 and 500 error pages, with a dark variant) and the avatars are our own SVGs in
  `wwwroot/img/demo/`, generated with `scripts/generar-imagenes-demo.py` (origin and license in
  `samples/Phydelta.Ph4Blazor.Demo/IMAGES.md`). `img/ph/` is deleted (1.4 MB). The demo no longer uses the avatars of
  `PhoenixThemeAssets`, the error pages show the code as text, and the sample names inherited from the template in the
  top bar, the notifications and sign-up are replaced by invented names (emails at `example.com`).
- **`MermaidDiagram`: the configuration written in the diagram can no longer relax the rendering** (#137, ADR-017). A
  `%%{init}%%` directive or the `config` in the front matter no longer changes `htmlLabels` (nor
  `flowchart.htmlLabels`), `dompurifyConfig`, `themeCSS`, `fontFamily`, `altFontFamily` or `logLevel`, in addition to the
  keys Mermaid already protected. Labels change from HTML (`foreignObject`) to **SVG text**, so the look of the diagrams
  changes a little, and the exported SVG looks the same outside the browser; `MermaidDiagramOptions.HtmlLabels = true`
  brings back HTML labels.

- **Error messages in English** (#124): usage errors (out-of-range parameters, a component outside its container,
  unsupported types…) change from Spanish to English, and so do the messages of the JavaScript modules.

- **English as the default language of internal texts** (#130, ADR-016): `Ph4Texts.resx` (neutral culture,
  `NeutralLanguage=en`) becomes English, and the Spanish moves to `Ph4Texts.es.resx` (satellite assembly
  `es/Phydelta.Ph4Blazor.resources.dll`). Applications with an `es-*` culture still see everything in Spanish. Those with
  another culture (French, German… or the **invariant** culture, common in containers) go from seeing the internal texts
  in Spanish to seeing them in English. In WebAssembly, Spanish now arrives in a satellite assembly: set the culture
  before `RunAsync` (see `docs/localization.md`); with `InvariantGlobalization` there is only English.
- **XML documentation in English** (#130): the comments of the public API of all the packages on nuget.org (what
  IntelliSense shows) change from Spanish to English. The code does not change.

### Fixed

- `CodeEditor` (#129): a new `Value` from outside no longer replaces the whole document. Only the span that changes is
  applied, so the cursor, the selection and the scroll position are kept, the diagnostics are repositioned, and the
  change is a step of its own in the undo history. What the user has typed and had not yet reached `ValueChanged`
  (because of the wait or because it was on its way) is no longer lost: it is merged with the external change. A
  `Value` with `\r\n` line breaks is no longer treated as different from the editor's text. Real case: a front matter form that rewrites the YAML
  header of a note while its body is being edited.

## [1.1.0] - 2026-12-06

Minor version with no breaking changes: a new package and new texts in the core, which the package needs. All packages
move to 1.1.0; those that do not change ship as they were in 1.0.0.

### Added

- Package **`Phydelta.Ph4Blazor.Integrations.Diagrams`** with `MermaidDiagram` (#126): Mermaid 12.4.1 diagrams (copied
  into the package, without the ELK layout engine) from their text, with the colors and font of the theme (light or
  dark, `--p4b-mermaid-*`, `ThemeVariables` or the Mermaid themes), a wait between changes (`RenderDelay`), syntax errors
  with their line (`OnError`), clicks and keyboard on the nodes (`OnNodeClick`), a bar to copy the code and download SVG
  or PNG, `Zoomable` (inside a `ZoomPanViewer`), and the text in a `<pre>` in Static SSR. Works with the strict CSP
  without a nonce. Classes in `IMermaidStyleProvider` (in the package, with a default implementation) and
  `MermaidDiagram*` texts in `Ph4TextKeys`. Demo: "Integrations › Mermaid diagrams".

## [1.0.0] - 2026-12-06

First stable version and first published on **nuget.org** (ADR-015): **MIT** license (Phydelta LTD), `Phydelta.Ph4Blazor.*`
packages and a reviewed public API. The Phoenix theme (`Phydelta.Ph4Blazor.Themes.Phoenix`) is still only on the private
Gitea package feed. Breaking changes from 0.6.0-beta.1: see the "Migration guide".

### Added

- Publication on nuget.org of `Phydelta.Ph4Blazor`, `.Icons`, `.Charts`, `.Themes.Bootstrap` and
  `.Integrations.Calendar`/`.CodeEditor`/`.Editor`/`.Maps` (#117), with an automatic audit of each package before it is
  published (#114).
- `IQuickGridStyleProvider` (package `Integrations.QuickGrid`): the QuickGrid classes move from `IStyleProvider` to their
  own interface, with a default implementation; a theme implements it only if it wants to change them.
- `[EditorRequired]` on `TemplateColumn.ChildContent`, `Hotkey.OnPressed` and `CommandPalette.Search`.

### Changed

- **MIT license** (#115); the Phoenix theme keeps its own license. The packages no longer link to the (private)
  repository and no longer carry SourceLink.
- **Breaking** (ADR-015, #113): packages, assemblies, projects and namespaces change from `Ph4Blazor[.X]` to
  `Phydelta.Ph4Blazor[.X]`, and static assets from `_content/Ph4Blazor[.X]/` to `_content/Phydelta.Ph4Blazor[.X]/`. The
  types and methods (`Ph4ComponentBase`, `AddPh4Blazor`…), the `p4b-` CSS prefix and the theme cookie key do not change.
- **Breaking** (#118): `RangeSlider` uses `Min`/`Max` for the limits, as the rest of the components; the bound values
  change to `Lower`/`Upper`. `InputRange` and `InputSwitch` become `FormRange` and `FormSwitch`. `OpenChanged`
  (`DatePicker`, `DateRangePicker`) and `VisibleChanged` (`InputPassword`), which could not be used with `@bind`, become
  `OnOpenChanged` and `OnVisibilityChanged`.
- **Breaking** (#118): the `[JSInvokable]` methods that the components' JavaScript calls stop being public
  (`SortableList.OnDragStart`…, `EventCalendar.FetchEvents`…, see the guide). They were not meant for applications.
- `IStyleProvider`: since 1.0, new members are added with a default implementation (they do not break custom
  implementations); removing or changing a member waits for a major version.
- `SortableList.Items`/`ItemTemplate`, `TableOfContents.Entries`, `LinkPreview.ContentProvider` and `CommandPalette.Search`
  become non-nullable (they were already `[EditorRequired]`).
- Descriptions and README of the public packages in English (#118).
- Bootstrap theme: the "Customize" button is a vertical tab attached to the edge, as in the Phoenix theme.
- Demo: no references to milestones (#116).

### Removed

- Icons from the commercial template in the public packages (#114): the gear of `SettingsPanel` becomes the Feather one,
  and the table sort icons of the Bootstrap theme become an original drawing.
- `QuickGrid*` members of `IStyleProvider` and `Bootstrap5StyleProvider` (now in `IQuickGridStyleProvider`).

### Migration guide from 0.6.0-beta.1

| Before | Now |
|---|---|
| `<PackageReference Include="Ph4Blazor[.X]" />` (Gitea feed) | `<PackageReference Include="Phydelta.Ph4Blazor[.X]" />` (nuget.org; the Phoenix theme stays on Gitea) |
| `@using Ph4Blazor[.X]` / `using Ph4Blazor[.X];` | `@using Phydelta.Ph4Blazor[.X]` / `using Phydelta.Ph4Blazor[.X];` |
| `_content/Ph4Blazor[.X]/…` | `_content/Phydelta.Ph4Blazor[.X]/…` |
| `<RangeSlider @bind-Min="a" @bind-Max="b" Minimum="0" Maximum="100" />` | `<RangeSlider @bind-Lower="a" @bind-Upper="b" Min="0" Max="100" />` |
| `RangeSlider.MinChanged`/`MaxChanged`/`MinExpression`/`MaxExpression` | `LowerChanged`/`UpperChanged`/`LowerExpression`/`UpperExpression` |
| `InputRange<TValue>` | `FormRange<TValue>` |
| `InputSwitch` | `FormSwitch` |
| `DatePicker`/`DateRangePicker` `OpenChanged` | `OnOpenChanged` |
| `InputPassword.VisibleChanged` | `OnVisibilityChanged` |
| `IStyleProvider.QuickGrid*()` implemented in a custom provider | Implement `IQuickGridStyleProvider` (`Phydelta.Ph4Blazor.Integrations.QuickGrid`) |
| Calls to `HotkeyService.OnHotkey`, `LinkPreview.OnLinkPreview*`, `SortableList.OnDrag*`/`OnItemKeyDown`, `SplitPane.OnSeparatorMoved`/`OnResized`, `ZoomPanViewer.OnScaleChanged`/`OnFullscreenExited`, `EChart.OnChartEvent`, `EventCalendar.FetchEvents`/`Notify*`, `CodeEditor.OnEditorChanged`/`OnCompletionRequested`, `LeafletMap.On*FromJs` | Internal: use the public parameters and events of each component |

## 0.6.0-beta.1 - 2026-12-06

Components for S-Brain (milestone S): `CommandPalette` (command palette with Ctrl+K), `TableOfContents` (index of the
headings with the active section), `LinkPreview` (preview of links in generated HTML) and `ZoomPanViewer` (zoom and pan
SVG diagrams and images). No breaking changes for applications; custom `IStyleProvider` implementations that do not
inherit from `Bootstrap5StyleProvider` must add the new members.

### Added

- `TableOfContents` (#106): index of the headings of a document (`TocEntry`: `Id`, `Text`, `Level`) as a nested list by
  levels (`MinLevel`/`MaxLevel`, by default 2–3), with an internal `Scrollspy` that marks the visible section
  (`ActiveSection`/`ActiveSectionChanged`, `ContainerId`, `Offset`, `Smooth`). `<nav>` with a localizable `aria-label`
  (text `TableOfContentsLabel`), optional title, fixed variant (`Sticky`) for side panels, and hidden with fewer than
  `MinEntries` entries. In Static SSR, a list of anchors without highlighting. `TocEntries.FromHtml` extracts the
  headings with `id` from generated HTML (no dependencies: it strips tags and anchors, and decodes entities). New
  members of `IStyleProvider` (`TableOfContents*`): implementations that do not inherit from
  `Bootstrap5StyleProvider` must add them.
- `CommandPalette<TItem>` (#105): command palette and modal quick jump. It opens with `Mod+K` (configurable with `Keys`,
  registered in `HotkeyService`) or with `OpenAsync()`; asynchronous, cancelable provider with `Debounce`; groups
  (`CommandGroup<TItem>`); recent items with an empty query (`RecentItems`); `ItemTemplate`/`ItemText`; `ItemHref`
  (navigate) or `OnItemSelected` (execute); detail and shortcut on the right (`ItemDetail`, `ItemShortcut`); ARIA
  combobox + listbox pattern (arrows, Home/End, Enter, Escape, `aria-activedescendant`); and focus trapped and returned.
  Interactive only (it is not rendered in Static SSR). `CommandHighlight` highlights the query, also in templates.
  `CommandPalette*` methods in `IStyleProvider` and `CommandPalette*` texts in Spanish and English.
- `LinkPreview` (#107): preview on pointer hover or focus for the links of generated HTML (for example, wikilinks in a
  `Prose`). Event delegation on the container with `Selector` (default `a[data-p4b-preview]`), content requested from
  `ContentProvider` with cancellation, `null` to show nothing, optional cache (`CacheContent`) and loading indicator
  (`ShowLoading`); panel positioned with Floating UI, open and close delays, kept open while the pointer is over it,
  Escape, and `aria-describedby`. Requires interactivity: in Static SSR the links work without a preview. New
  `IStyleProvider.LinkPreview()`, `LinkPreviewPanel()`, `LinkPreviewBody()` and `LinkPreviewLoading()`, and the text
  `LinkPreviewLoading`.
- `ZoomPanViewer` (#108): viewer that zooms and pans an inline SVG (Mermaid diagrams, org charts, floor plans) or an
  `<img>`. Ctrl + wheel (without taking over the page scroll), buttons, double click and pinch to zoom; drag (*pointer
  events*) and arrows to pan; "fit", "actual size", `MinScale`/`MaxScale` limits, and full screen (the browser's or a
  fixed layer). Keyboard `+`/`-`/`0`/`1`/arrows/Escape, buttons with a localizable accessible name (es/en), transform via
  CSSOM (strict CSP) and `prefers-reduced-motion`. In Static SSR the content is drawn at its natural size with scroll
  bars and without controls. New classes `IStyleProvider.ZoomPanViewer*` (`p4b-zoom-pan*` in both themes), enum
  `ZoomPanInitialView`, and demo page "Zoomable viewer".

## 0.5.0-beta.1 - 2026-12-05

Data (M5), integrations (M6), the rebranding to **Ph4Blazor** and the migration to **.NET 11**. `Table`, `DataTable`,
`Timeline`, `TreeView`, `SortableList` and `DiffView` arrive, along with the optional packages for charts (ECharts), rich
text editor (TinyMCE), calendar (FullCalendar), maps (Leaflet) and code editor (CodeMirror), with their own look and the
Phoenix look in the theme. Breaking changes from 0.4: the library, its packages and its public API change name
(`Phoenix4Blazor` → `Ph4Blazor`, prefix `Ph4`; see the migration table) and all packages move to `net11.0`. The QuickGrid
integration (#88) is postponed and is not published.

### Changed (breaking): .NET 11

- All packages move from `net10.0` to **`net11.0`** (SDK 11.0.100, ASP.NET Core 11.0.0 packages). Applications that use
  them must also be .NET 11.
- `SignInForm`, `SignUpForm` and the rest of the authentication forms disable the client-side validation that .NET 11 adds
  in Static SSR (`DataAnnotationsValidator.DisableClientValidation`): their rules do not respect the culture of a
  `Ph4Culture` (ADR-007). In Static SSR validation is still done on the server, on the POST.
- The validation messages of the authentication forms stay in the culture of `Ph4Culture` with the .NET 11 asynchronous
  validation (`EditForm` validates with `EditContext.ValidateAsync`).
- `DataTable` with `Virtualize` identifies the rows for `Virtualize.ItemComparer` with `ItemKey` (or the row itself).

### Changed (breaking): rebranding to Ph4Blazor

The library is renamed **Ph4Blazor**, and "Phoenix" remains only as the name of one of its themes
([ADR-014](docs/decisions/ADR-014-rebranding-ph4blazor.md), #91–#96). It is a clean break: there are no aliases or
obsolete types with the old names. Migration guide:

| Before | Now |
|---|---|
| Packages and namespaces `Phoenix4Blazor`, `Phoenix4Blazor.*` | `Ph4Blazor`, `Ph4Blazor.*` (the theme: `Ph4Blazor.Themes.Phoenix`) |
| Routes `_content/Phoenix4Blazor*/…` | `_content/Ph4Blazor*/…` |
| `AddPhoenix4Blazor()`, `Phoenix4BlazorOptions`, `IPhoenix4BlazorBuilder` | `AddPh4Blazor()`, `Ph4BlazorOptions`, `IPh4BlazorBuilder` |
| `PhoenixComponentBase`, `PhoenixInputBase` | `Ph4ComponentBase`, `Ph4InputBase` |
| `PhoenixLayout`, `PhoenixFooter`, `PhoenixLayoutContext` | `Ph4Layout`, `Ph4Footer`, `Ph4LayoutContext` |
| `PhoenixTexts`, `IPhoenixTexts`, `PhoenixTextKeys`, `PhoenixCulture`, `PhoenixValidationMessages` | `Ph4Texts`, `IPh4Texts`, `Ph4TextKeys`, `Ph4Culture`, `Ph4ValidationMessages` |
| `ButtonVariant.Phoenix` | `ButtonVariant.Neutral` |
| `BadgeVariant.Phoenix` | `BadgeVariant.Soft` |
| `AlertVariant.Phoenix` | `AlertVariant.Neutral` |
| `CarouselVariant.Phoenix` | `CarouselVariant.Styled` |
| `NavVariant.PhoenixPills` | `NavVariant.Segmented` |
| `OffcanvasVariant.Phoenix` | `OffcanvasVariant.Contained` |
| `IStyleProvider.PhoenixOffcanvas`, `PhoenixOffcanvasBackdrop`, `PhoenixOffcanvasContainer` | `ContainedOffcanvas`, `ContainedOffcanvasBackdrop`, `ContainedOffcanvasContainer` |
| `MapColorFilters.PhoenixDark`, `PhoenixLight` | `MapColorFilters.Dark`, `Light` |
| Stylesheet `phoenix4blazor-compat.css` (Bootstrap theme) | `ph4blazor-compat.css` |
| Stylesheet `phoenix4blazor.css` (Phoenix theme) | `ph4blazor.css` |
| Stylesheet `tinymce-phoenix.css` (Integrations.Editor) | `tinymce-skin.css` |
| Cookie and `localStorage` of the theme `phoenix4blazor-theme` | `ph4blazor-theme` (the saved preference is reset once) |

- With the default provider (`Bootstrap5StyleProvider`), the previous variants emit neutral classes (`p4b-badge-soft`,
  `p4b-alert-neutral-*`, `p4b-nav-segmented`, `p4b-offcanvas*`) that the compat layer of the Bootstrap theme covers.
  `PhoenixStyleProvider` still emits those of the Phoenix theme (`badge-phoenix`, `alert-phoenix-*`, `nav-phoenix-pills`,
  `phoenix-offcanvas*`). Custom providers that derive from `Bootstrap5StyleProvider` can override `BadgeSoftClass` and
  `NavSegmentedClass`.
- Outside the Phoenix theme, the styles read `--p4b-theme-*` variables with a `--bs-*` fallback (previously `--phoenix-*`);
  the Phoenix theme declares them from its own. `ChartColors.Theme`/`WithAlpha` generate `var(--p4b-theme-…, var(--bs-…))`.
- The template sources move to `vendor/phoenix-v1.23.0/` (first step to decouple the repository from it).
- The CI checks that "Phoenix" does not appear outside the theme and the allowed files (`ci/comprobar-marca.sh`).
- No template material outside the theme (#97): `Integrations.Calendar`, `Integrations.Editor`, `Integrations.Maps` and
  `Charts` have a **own**, neutral look (it works with any theme via `--p4b-theme-*` / `--bs-*`), and the Phoenix look moves
  to the Phoenix theme, which redefines the new variables of each package (`--p4b-calendar-*`, `--p4b-editor-*`,
  `--p4b-leaflet-*`, `--p4b-chart-*`; documented in each package's README). With the Phoenix theme the look is kept; with
  the Bootstrap theme or others it changes. Value changes (no API changes): `MapColorFilters.Dark`/`Light` have their own
  values (with the Phoenix theme, the Phoenix ones are used); `ChartColors.Palette` now goes primary, success, warning,
  danger, info and secondary; the tooltips of `ChartFunctions.Tooltip`/`TooltipItem` show rows with the value right-aligned
  and dates in medium format, and `TooltipPosition` places the tooltip next to the pointer, inside the chart. The demo
  images move to `img/ph/`.
- The copy of the template (`vendor/phoenix-v1.23.0/`) leaves the repository (#97): the build did not use it; it remains
  in the git history.

### Added

- Integration with QuickGrid (#88), **postponed**: it is out of the scope of this version so that it can be improved
  later. The code is kept and tested, but the package is not published (`IsPackable=false`) and the demo does not show it.
  What does arrive, because it lives in the core and the themes, are the `QuickGrid*` methods of `IStyleProvider`, the
  texts and the styles. Planned: optional package `Ph4Blazor.Integrations.QuickGrid` (depends on
  `Microsoft.AspNetCore.Components.QuickGrid`; the core does not) with `ThemedQuickGrid<TGridItem>` (QuickGrid with the
  theme classes: `Striped`, `Hover`, `Bordered`, `Small`, `Color`…, `Responsive`, `ResizableColumns` without JS, localized
  empty state and the same API: `Items`/`ItemsProvider`, `Pagination`, `Virtualize`, `RefreshDataAsync`…),
  `ThemedPropertyColumn`/`ThemedTemplateColumn` (localized options button, no dead controls in Static SSR) and
  `ThemedPaginator` (summary and `Pagination` of the theme over a `PaginationState`). New `QuickGrid*` methods of
  `IStyleProvider` (block "QuickGrid (#88)"; providers that implement the whole interface must add them), texts
  `QuickGridColumnOptions*` and styles in both themes (`ph4blazor-compat.css` and `Styles/ph4blazor/_quickgrid.scss`),
  which also serve a `QuickGrid` used without the wrapper. This revisits the decision in #31 not to integrate QuickGrid:
  `DataTable<TItem>` remains the library's data table (see `docs/tables.md`). Page `/tablas/quickgrid` in the demo with the
  examples of the official QuickGrid demo (it does not compile while it is postponed).
- Text diffs (#69): `DiffView` (side by side or unified with `@bind-Mode`/`ShowModeSwitch`, line numbers, changed words in
  `<ins>`/`<del>`, collapsible context with `Context`, headers with `DiffVersion` or `HeaderTemplate`, `ToolbarContent`, and
  `Virtualize` for files of thousands of lines) and `MergeView` (three-way merge: base, left and right; per-conflict choice
  of one side, both or the base; `@bind-Value`, `@bind-AllResolved`, `@bind-Resolutions` and `OnChoose`). The calculation is
  public API without an interface in `Ph4Blazor.Diffing`: `TextDiff` (Myers in linear space, by lines and words, `GetHunks`,
  `ToUnifiedDiff`) and `TextMerge` (diff3 with conflict markers); own algorithm, no new dependencies. `DiffView` works in
  Static SSR (folded hunks with `<details>`); `MergeView` requires interactivity to make a choice. New `Diff*` and `Merge*`
  methods of `IStyleProvider` (block "Diffs (#69)"; providers that implement the whole interface must add them), enums
  `DiffViewMode`, `DiffCellKind` and `DiffColumn`, own styles in both themes (`ph4blazor-compat.css` and
  `Styles/ph4blazor/_diff.scss`, variables `--p4b-diff-*`) and `Diff*`/`Merge*` texts. Page `/componentes/diferencias` in the
  demo.
- Visualization (#32): `Timeline`/`TimelineItem` (replaces `timeline-basic`), `TreeView<TItem>` (ARIA *tree* pattern with
  keyboard support, single or checkbox selection, and `<details>` in Static SSR; replaces `theme/treeview.js`), KPI widgets
  `StatCard` (layouts `Card`, `Inline` and `Centered`), `SectionTitle` and `EmptyState`, and the effects `CountUp` and
  `TypedText` (they replace countUp.js and typed.js; animated in .NET, final value in Static SSR, during prerendering and with
  `prefers-reduced-motion`). New `IStyleProvider` methods in the block "Visualization (#32)", enums
  `TreeViewSelectionMode` and `StatCardLayout`, and texts `TreeViewLabel` and `EmptyStateTitle`.
- Tables (#31): `Table` (variants, alternating rows, hover, borders, compact, responsive and title) and `DataTable<TItem>`,
  which replaces List.js, `bulk-select.js` and `advance-ajax-table.js`: `PropertyColumn` and `TemplateColumn` columns,
  single or multiple sorting, search with debounce, per-column filters, pagination (own, with `PagerContent`, "Show all"),
  in-memory data or `IQueryable` (`Items`) or remote and cancelable (`ItemsProvider`), `Virtualize`, multiple selection with
  bulk actions and state in the URL (`UseQueryString`) so that it works in Static SSR. New `IStyleProvider` methods in the
  block "Tables (#31)", `p4b-data-table*` styles in both themes and `DataTable*` texts. Wrapping QuickGrid was discarded (see
  `docs/tables.md`).
- Drag-and-drop sortable lists (#33): `SortableList<TItem>` (reorder, move items between lists of the same `Group`,
  vertical or horizontal `Orientation`, `Handle` with `SortableHandle`, `ItemDisabled`, `Disabled`, `TouchDelay`, `Data`,
  `Label`, `ItemLabel`) with the events `OnStart`, `OnUpdate`, `OnAdd`, `OnRemove` and `OnEnd` (`SortableEventArgs<TItem>`
  with source and target indexes and `ApplyTo`). It replaces SortableJS with an own JS module based on *pointer events*
  (mouse, pen and touch with long press; ADR-008) and accessible keyboard support (Space, arrows, Escape) with announcements
  in `aria-live`. New `IStyleProvider` methods in the block "Sortable (#33)" (classes `p4b-sortable-*` in both themes), enums
  `SortableOrientation` and `SortableItemState`, `Sortable*` texts and an internal service registered by `AddPh4Blazor()`.
  Requires interactivity (in Static SSR, the list is fixed). Page `/componentes/sortable` in the demo with the Phoenix examples
  and a kanban board.
- Rich text editor (#35): optional package `Ph4Blazor.Integrations.Editor` with `TinyMceEditor` (TinyMCE 8): `@bind-Value`
  with the HTML (`Immediate` to update while typing), `EditForm` validation with the theme classes and `FormField`,
  `ReadOnly`/`Disabled`, `Toolbar`, `Plugins`, `ShowMenuBar`/`MenuBar`, `ShowStatusBar`, `Height`, `Placeholder`, `Language`,
  `Options` and `OnReady`, with the Phoenix look (the package stylesheet with the theme variables, also for the Bootstrap
  theme) and light/dark according to `ThemeState`. **It does not include TinyMCE** (GPLv2+ or commercial): the application
  hosts it and registers it with `AddTinyMceEditor(o => …)` (`ScriptPath`, `LicenseKey` with no default value, `Languages`);
  `scripts/actualizar-tinymce.mjs` copies it without a CDN (ADR-010). In Static SSR, a `<textarea>` with a `name` that is
  submitted with the form; compatible with the strict CSP. New method `IStyleProvider.RichTextEditor()` (block "Rich text
  editor (#35)"; providers that implement the whole interface must add it). Page `/formularios/editor` in the demo (TinyMCE
  8.10.2 in `samples/Ph4Blazor.Demo/wwwroot/lib/tinymce`, GPL license).

- Code editor (#68): optional package `Ph4Blazor.Integrations.CodeEditor` with `CodeEditor`, a plain text editor with syntax
  highlighting based on **CodeMirror 6** (MIT), bundled in the package itself as a single ESM module
  (`wwwroot/vendor/codemirror/codemirror.js`, generated with esbuild by `scripts/actualizar-codemirror.mjs`; no CDN or npm in
  the build). `@bind-Value` with debounce (`DebounceMilliseconds`, and always on leaving the field), `Language`
  (`CodeEditorLanguage`: text, Markdown with GFM, YAML, JSON), `ReadOnly`, `LineNumbers`, `LineWrapping`, `Placeholder`,
  `TabIndents`, `AriaLabel`; integration with `EditForm`/`FormField` (validation with the theme classes, label,
  `aria-describedby`, `aria-invalid`); autocompletion served from C# (asynchronous and cancelable `CompletionProvider` with
  `CodeCompletionContext`/`CodeCompletionItem`, `CompletionTriggers` such as `"[["`, `"[@"`, `"#"`); per-line diagnostics
  (`Diagnostics` with `CodeDiagnostic` and `CodeDiagnosticSeverity`: gutter and underline with `@codemirror/lint`); commands
  `InsertAsync`, `WrapSelectionAsync`, `GoToLineAsync`, `FocusAsync` and `StartCompletionAsync`. It follows `ThemeState` and
  takes its colors from the theme variables (the package CSS). In Static SSR it degrades to a `<textarea>` with a `name` that
  is submitted with the form. CodeMirror injects its base styles with a `<style>`: with the strict CSP, the nonce must be
  added to `style-src` and published in `<meta property="csp-nonce" nonce="…">` or in `Nonce` (see `docs/csp.md`; the demo
  does it). New `CodeEditor`/`CodeEditorFallback` methods of `IStyleProvider` (block "Code editor (#68)"; providers that
  implement the whole interface must add them) and `CodeEditor*` texts (CodeMirror phrases). Page
  `/integraciones/editor-de-codigo` in the demo (Markdown note with preview and autocompletion of `[[enlaces]]`, `[@citas]`
  and `#etiquetas`, YAML with diagnostics, form and keyboard shortcuts).

- Maps (#37): optional package `Ph4Blazor.Integrations.Maps` with `LeafletMap`, the Leaflet map of the Phoenix dashboards:
  tile layers (`MapTileLayer`, OpenStreetMap by default, with its attribution always visible; several layers with a control),
  markers (`MapMarker` with `Id`, `Position`, `Title`, `Popup` as text, `Icon`, `Data`), popups rendered by Blazor
  (`PopupTemplate`, moved into the Leaflet popup without breaking *diffing*), clustering (`Cluster`, `MapClusterOptions`),
  a tile color filter tied to the dark mode of `ThemeState` (`DarkColorFilter`/`LightColorFilter`,
  `MapColorFilters.Dark`/`PhoenixLight`), events `OnClick`, `OnMarkerClick`, `OnMoveEnd`/`OnZoomEnd` (center, zoom and bounds:
  `MapViewEventArgs`, `LatLng`, `LatLngBounds`) and `OnReady`, and methods `SetViewAsync`, `FitBoundsAsync` and
  `InvalidateSizeAsync`. Leaflet 1.9.4 (BSD-2-Clause), Leaflet.markercluster 1.5.3 and Leaflet.TileLayer.ColorFilter 2.0.0
  (MIT) are copied into the package (`scripts/actualizar-leaflet.mjs`) and loaded once by injecting `<script>`/`<link>` from
  the app's own origin (ADR-012). Styles from `_leaflet.scss` in the package's isolated CSS. Requires interactivity (in
  Static SSR, `StaticContent`). New methods `LeafletMap()`/`LeafletMapStatic()` of `IStyleProvider` (block "Maps (#37)";
  providers that implement the whole interface must add them) and texts `MapLabel`, `MapZoomIn`, `MapZoomOut`. The CSP
  `img-src` must allow the tile server (`docs/csp.md`). Page `/mapas` in the demo with the maps of the e-commerce dashboard
  and of comparing hotels from Phoenix, Blazor popups, events and layers.

- Calendar (#36): optional package `Ph4Blazor.Integrations.Calendar` with `EventCalendar`, a wrapper of FullCalendar 6.1
  (MIT, copied into the package as an ES module, no CDN or npm): month, week, day and agenda views (`CalendarView`,
  `@bind-View`), fixed events (`Events`) or by range (`EventsProvider`, cancelable), an inheritable `CalendarEvent` (`ForDays`
  for all-day events), drag and resize with the cancelable `OnEventDrop`/`OnEventResize`, `OnEventClick`, `OnDateClick`,
  `OnSelect`, `OnDatesSet` and navigation methods. Toolbar rendered by Blazor (accessible, localized texts) with the new
  `Calendar*` methods of `IStyleProvider` (block "Calendar (#36)"; providers that implement the whole interface must add
  them), `Calendar*` texts, stylesheet `css/calendar.css` with the Phoenix look for both themes and dark mode, and the
  FullCalendar language taken from the culture. Compatible with the strict CSP (style injection disabled). In Static SSR, an
  event list. Page `/apps/calendario` in the demo (Phoenix's Calendar app with event creation and detail). Script
  `scripts/actualizar-fullcalendar.mjs` and ADR-011 (proposed).

- Charts (#34): package `Ph4Blazor.Charts` with the `EChart` component, an own *wrapper* of **Apache ECharts 6.1.0** (copied
  into the package with `scripts/actualizar-echarts.mjs`, with its translations; no CDN or npm in the build; ADR-009). Options
  with a minimal typed model (`EChartOptions`, `EChartSeries`, `EChartAxis`…, `EChartData`, graph nodes and edges) and JSON
  for the rest (`Extra` on each object, `EChartOptions.FromJson`), serialized with a source-generated
  `System.Text.Json` context (safe with trimming/AOT). Incremental updates (a new `Options` instance or `SetOptionAsync` with
  merging by `Id`, `NotMerge`, `replaceMerge`), `ResizeObserver`, `Loading`, `DispatchActionAsync`, events `OnClick`,
  `OnLegendSelectChanged` and `Events`/`OnEvent` with `EChartEventArgs` (data of the clicked node in a graph), GeoJSON maps
  (`Maps`, `EChartMap`, `RegisterMapAsync`) and accessible description (`AriaLabel`, `AutoDescription`, fallback content in
  `ChildContent`). An ECharts theme with the Phoenix colors that follows `ThemeState` (light/dark without recreating the
  chart), theme colors in the options with `ChartColors` (`var(--…)` resolved in the browser), and the formatters of
  `echarts-utils.js` as named functions (`ChartFunctions`, `p4b:…`; the application can register its own). Requires
  interactivity: in Static SSR, an empty slot or the fallback content. New `Chart`/`ChartCanvas` methods of `IStyleProvider`
  (block "Charts (#34)"; providers that implement the whole interface must add them; CSS in the package itself) and texts
  `ChartLabel`/`ChartLoading`. Pages `/graficos/*` in the demo with the examples from Phoenix's `modules/echarts` and a link
  graph of up to 2,000 nodes (S-Brain use case).

## 0.4.0-beta.1 - 2026-11-11

Forms (M4) and first beta: theme controls over the Blazor `Input*` components, validation (also in Static SSR),
`Select`/`MultiSelect`, `DatePicker`/`DateRangePicker`/`DateCalendar`, `FileDropZone`, `Rating`, `RangeSlider`, `Wizard`
and `ConfirmService`, which replace choices.js, flatpickr, dropzone, rater-js, nouislider, `wizard.js`, `quantity.js` and
`password-toggle.js`. It moves from alpha to **beta**: the API of M0–M4 is considered stable except for fixes (breaking
changes will be noted under "Changed"). Breaking change from 0.3: `IStyleProvider` gains new members (providers that
implement the whole interface without inheriting from `Bootstrap5StyleProvider` must add them).

### Added

- Theme form controls (#19): `FormField` (label, help, messages, horizontal layout, groups with `<fieldset>`, icon) and
  `FloatingLabel`; `FormInput`, `FormTextArea`, `FormNumber`, `FormDate`, `FormSelect`, `FormCheck`/`InputSwitch`,
  `FormRadioGroup`/`FormRadio`, `FormFile` over the Blazor `Input*` components; `InputGroup`, `InputGroupText`,
  `InputQuantity` (replaces `quantity.js`) and `InputRange`. Bases `FormControlBase<TValue>` and `PhoenixInputBase<TValue>`
  for the controls of the following issues. New `IStyleProvider` methods in the block "Forms (#19, #20)" and texts
  `QuantityDecrease`, `QuantityIncrease` and `ValidationNumber`.
- Validation with the theme classes (#20): `ThemeFieldCssClassProvider` (installed automatically; `is-invalid` and, with
  `ShowValid`, `is-valid`), `FieldValidationClasses`, `FormValidationMessage` and `FormValidationSummary`; forms in Static SSR
  with `FormName`. "Forms" pages in the demo and a guide in `docs/forms.md`.
- Confirmation dialog (#72): `ConfirmService.ConfirmAsync(ConfirmOptions)` (and `ConfirmAsync(message, title)`) returns
  `Task<bool>` over `ModalService` (rendered by the same `ModalHost`; registered as scoped by `AddPhoenix4Blazor()`).
  `ConfirmOptions`: title, message as text or `RenderFragment` (`MessageContent`), button texts, variant (`Color`, e.g.
  `Color.Danger`), typed confirmation (`RequireTypedText` with `TypedTextComparison` exact or case-insensitive,
  `TypedTextLabel`, `TypedTextPlaceholder`), `Culture`, size, centering, backdrop, `Class`, `Style` and
  `AdditionalAttributes`. Initial focus on the field or on the cancel button; Escape, the close button, the backdrop, cancel or
  a `CancellationToken` return `false`. Default localized texts (keys `ConfirmTitle`, `ConfirmAccept`, `ConfirmCancel`,
  `ConfirmTypedTextLabel`). New method `IStyleProvider.ConfirmField`. Requires interactivity: in Static SSR it returns `false`
  without opening anything. Page `/componentes/confirmacion` in the demo.
- `ModalOptions.Style` and `ModalOptions.AdditionalAttributes` for the `modal` element of `ModalService`.
- Step form (#24, replaces `wizard.js`): `Wizard` (an `EditForm` with the progress indicator `nav-wizard`, horizontal or
  `Vertical`, and the Previous/Skip/Next/Finish buttons), `WizardStep` (validation only of the fields in the step, `Optional`
  and `Final` steps) and `WizardResetButton`. Cancelable events `OnStepChanging` and `OnFinish`, `@bind-CurrentStep` and
  `OnReset`. Works in Static SSR with `FormName` (one POST per step with the state in hidden fields). New `IStyleProvider`
  methods in the block "Wizard (#24)", compat layer of the Bootstrap theme and texts `WizardFinish`, `WizardSkip`,
  `WizardOptional`, `WizardStartOver`, `WizardProgressLabel`, `WizardStepLabel`, `WizardStepCompleted` and
  `WizardStepOptional`. Page "Forms › Wizard" in the demo.
- Date picker (#22), replaces flatpickr: `DatePicker<TValue>` (`DateOnly`, `DateTime`, `DateTimeOffset`, `TimeOnly` and their
  `Nullable` versions; `Date`, `DateTime` and `Time` modes, 12/24 h and minute step), `DateRangePicker` (`DateRange`) and
  `DateCalendar`, with limits, disabled dates, first day of the week and names according to `Culture`, inline or popup, full
  keyboard support and grid and dialog ARIA. In Static SSR they degrade to native `<input type="date">`, `datetime-local` or
  `time`. New `IStyleProvider` methods in the block "DatePicker (#22)" (classes `p4b-datepicker*` and `p4b-calendar*`, with
  styles in both themes), icons `AuthIcons.Calendar` and `AuthIcons.Clock` and texts `DatePicker*`, `ValidationDate`,
  `ValidationTime` and `ValidationDateUnavailable`. Page "Date picker" in the demo.
- `FileDropZone`, `Rating` and `RangeSlider` (#23), which replace dropzone, rater-js and nouislider without third-party
  JavaScript. `FileDropZone` (over `InputFile`): drag and drop, multiple files, thumbnails, limits on type, size and number,
  upload with progress and per-file cancellation (`OnUpload`, `FileUploadEventArgs`, `FileDropZoneItem`), list and image
  variants, and `@bind-Value` with the accepted files; in Static SSR, `<input type="file">`. `Rating`: whole or half stars with
  radios (native keyboard), read-only, own icons and `AllowClear`; in Static SSR, native radios. `RangeSlider`: single
  (`@bind-Value`) or double (`@bind-Min`/`@bind-Max`) over `<input type="range">`, tooltips, marks, colors and Phoenix styles
  (track and tooltips via CSSOM, module `RangeSlider.razor.js`); in Static SSR, native `form-range`. Enums
  `FileDropZoneVariant`, `FileUploadStatus`, `RatingStarFill`, `RangeSliderTrack` and `RangeSliderHandle`; `IStyleProvider`
  methods in the block "FileDropZone, Rating and RangeSlider (#23)"; texts `FileDropZone*`, `RatingValue`, `RatingSummary`,
  `RangeSliderLower` and `RangeSliderUpper`. The Phoenix theme compiles its styles from
  `Styles/phoenix4blazor/_forms-advance.scss` and the Bootstrap one carries them in the compat layer. Demo: "File upload",
  "Rating" and "Slider" under Forms.
- `Select<TItem,TValue>` and `MultiSelect<TItem,TValue>` (#21), instead of Choices.js: local search (`FilterFunc`) or remote
  (`SearchFunc` with debounce and cancellation), groups, disabled options, templates, new labels (`AllowCreate`), `MaxItems`,
  `Clearable`, `Virtualize` and accessible *combobox* keyboard support; in Static SSR, a native `<select>` that is submitted
  with the form. New `IStyleProvider` methods in the block "Select and MultiSelect (#21)", `p4b-select-*` styles in both themes
  and texts `SelectNoResults`, `SelectNoChoices`, `SelectSearching`, `SelectMinLength`, `SelectCreate`, `SelectMaxItems`,
  `SelectRemoveItem`, `SelectClear` and `ValidationSelect`. Page "Advanced select" in the demo.

### Changed

- `InputPassword` moves to `Components/Forms` and inherits from `PhoenixInputBase<string?>` (same namespace and parameters;
  it now takes its id, help and size from a `FormField`).
- `IStyleProvider` gains `ConfirmField()`: a provider that implements the whole interface (without inheriting from
  `Bootstrap5StyleProvider`) must add it.

### Fixed

- `NavItem` and `ListGroupItem` render an anchor to the page itself (`Href="#seccion"`) relative to the current page
  (`ruta?consulta#seccion`): with `<base href="/">` the browser resolved it against the root and, in Static SSR, the click
  on a link of a `Scrollspy` led to the home page instead of the section.
## 0.3.0-alpha.1 - 2026-11-11

Layout and navigation (M3): application shell, navbars in all their positions, top bar widgets, personalization
panel, authentication and error pages, plus SplitPane, keyboard shortcuts, Prose, localization of the internal texts
(Spanish and English) and compatibility with a strict CSP. There are breaking changes compared with 0.2: text
parameters become `string?` (#74) and `TooltipBase.FloatingInitialStyle` is removed (#75).

### Added

- Application shell and navigation model (#25): `PhoenixLayout` (`main` / navbars / `.content` / Phoenix footer
  structure, composes the navbars according to `ThemeSettings.NavbarPosition` and cascades a `PhoenixLayoutContext`
  with the position, the menu and the active route), hierarchical `NavMenu` / `NavMenuSection` / `NavMenuItem` model
  (title, icon, `Href`, `Match`, badge, `Children`) with `FindActivePath`, `INavMenuProvider` and `AddNavMenu(...)`,
  `PhoenixFooter` and `PageHeader` (breadcrumbs, title, subtitle, actions and document title with
  `Phoenix4BlazorOptions.DocumentTitleFormat`). New `IStyleProvider` methods: `LayoutMain`, `LayoutContent`,
  `Footer*` and `PageHeader*`. `/layout` page in the demo.
- `NavbarVertical` (#26): Phoenix side menu built from the `NavMenu` of the layout, with collapsible groups (active
  route open, accordion at the first level), section labels, badges, disabled items, `Default`/`Darker` appearance
  (`ThemeSettings.NavbarVerticalStyle` or parameter), configurable breakpoint and a collapse button that saves
  `IsNavbarVerticalCollapsed` (when collapsed, each item shows a floating panel with its title and children on
  hover). Menu text and icons at the same scale as the rest of the page, configurable with
  `--p4b-navbar-vertical-font-size`, `--p4b-navbar-vertical-label-font-size` and `--p4b-navbar-vertical-icon-size`.
  `NavbarToggler` (hamburger button) opens the menu on small screens and closes it when navigating
  (`PhoenixLayoutContext.IsVerticalNavOpen`). In Static SSR and in the prerender, `ThemeInitScript` handles the
  groups, the hamburger and the collapse button (`data-p4b-collapse`, `data-p4b-navbar-vertical-toggle`). New
  `NavbarVertical*` and `NavbarToggler*` methods of `IStyleProvider` and rules in `phoenix4blazor-compat.css`. The
  demo already uses `PhoenixLayout` with `NavbarVertical`.
- `NavbarTop` and `NavbarTopMenu` (#27): top navbar that takes the shape of the menu position (vertical, horizontal,
  combo and dual; `Default`/`Slim` shape and `Default`/`Darker` appearance from `ThemeSettings` or by parameter), with
  slots for the brand, the search and the icons, and a scroll effect (`NavbarScrollEffect.Shadow` and `Soft`).
  `NavbarTopMenu` renders a `NavMenu` as first-level dropdowns (a section with a label = one dropdown), nested
  submenus, *mega menu* in columns (`NavMenuSection.MegaMenu`, `NavMenuItem.MegaMenu`, `NavMenuSection.Icon`) and
  "More" with whatever does not fit; `ThemeInitScript` handles it in all render modes (click, hover in horizontal,
  Escape, click outside). In combo, `NavbarVertical` adds a copy of the top menu on small screens (`ShowComboMenu`).
  `PhoenixLayout.TopMenu` and `PhoenixLayoutContext.TopMenu`, `TopActivePath`, `IsTopNavOpen`/`SetTopNavOpenAsync`;
  `NavbarToggler` opens the `navbarTopCollapse` panel in horizontal and dual. New `NavbarTop*`, `NavbarDual*`,
  `NavbarCombo*`, `NavbarLogo`, `NavbarBrand`, `NavbarScrollShadow` and `NavbarSoftOnScroll` methods of
  `IStyleProvider` and rules in `phoenix4blazor-compat.css` (Bootstrap theme) and `phoenix4blazor.css` (Phoenix
  theme). The demo uses `NavbarTop`, and its `/layout` page changes the position, shape and appearance.
- `SplitPane` and `SplitPanel` (#70): resizable panels, horizontal or vertical, with initial, minimum and maximum
  size per panel in pixels or percentage, collapsible panels (`Collapsed`/`CollapsedChanged`, toggled with Enter
  from the separator), and a separator that follows the ARIA *window splitter* pattern (`role="separator"`,
  `aria-valuenow/min/max`, `aria-controls`, arrows that respect RTL, Home and End). Mouse and touch dragging (pointer
  events) in the `SplitPane.razor.js` module, which applies the sizes through CSSOM (`style.flexGrow`, with no
  `style` attributes: compatible with a strict CSP); `StorageKey` saves them in `localStorage`; `StackBelow` stacks
  the panels below a breakpoint (CSS only). In Static SSR the separators are decorative. New `SplitOrientation`
  enum.
- Keyboard shortcuts (#71): `HotkeyService` (scoped, registered by `AddPhoenix4Blazor()`) with `RegisterAsync`
  (`HotkeyCombination` combinations such as `Mod+K`, `Ctrl+Shift+S` or `?`; `Mod` = Cmd on Mac and Ctrl on PC),
  `HotkeyOptions` (description, group, `PreventDefault`, `AllowInInputs`, scope, `ShowInHelp`) and
  `HotkeyRegistration` (removed with `DisposeAsync`); a single `keydown` listener in `Hotkey.razor.js`. Components
  `Hotkey` (declarative, removed when leaving the page), `HotkeyScope` (limits the shortcuts to focus inside its
  content), `HotkeysHelp` (modal with the active shortcuts grouped, opened with `?` or
  `HotkeyService.ShowHelp()`) and `KeyboardShortcut` (shows a combination with the keys of each system). They
  require interactivity.
- `Prose` (#73): reading styles for generated HTML (markdown), in the style of Tailwind Typography: line width,
  vertical rhythm, headings with anchors, lists and task lists, quotes, tables that scroll on mobile, code compatible
  with syntax highlighters (`:where()`), images and figures, `hr`, footnotes and `kbd`, in light and dark with both
  themes. No JavaScript.
- New `IStyleProvider` methods (#70, #71, #73): `SplitPane`, `SplitPanePanel`, `SplitPaneSeparator`, `HotkeyScope`,
  `KeyboardShortcut`, `KeyboardShortcutKey`, `KeyboardShortcutSeparator`, `HotkeysHelpTable`, `HotkeysHelpGroup`,
  `HotkeysHelpKeys` and `Prose`, with their `p4b-*` classes in `phoenix4blazor.css` (Phoenix theme) and
  `phoenix4blazor-compat.css` (Bootstrap theme). Demo pages `/componentes/split-pane`,
  `/componentes/atajos-de-teclado` and `/componentes/prosa` (in the "Advanced" group of the menu).

- Authentication and error pages (#30): `AuthLayout` (`Simple`, `Card` and `Split` variants of Phoenix, as a wrapper
  or as `@layout`, with logo, background image, side panel and footer) and the forms `SignInForm`, `SignUpForm`,
  `ForgotPasswordForm`, `ResetPasswordForm`, `TwoFactorForm`, `LockScreenForm` and `SignOutForm`, with no
  authentication logic (the app decides: Identity, OIDC...): `EditForm` with `FormName` that works in Static SSR
  with `[SupplyParameterFromForm]` and in interactive mode with `OnValidSubmit`, models with DataAnnotations
  (`SignInModel`, `SignUpModel`, `ForgotPasswordModel`, `ResetPasswordModel`, `TwoFactorModel`, `LockScreenModel`),
  slots for external providers, messages and footer. `InputPassword` (password field with an accessible
  show/hide button) and `ErrorPage` (403, 404, 500 or any other code, with built-in texts, a clear and a dark
  illustration, actions). New `Auth*`, `Form*`, `Password*`, `TwoFactor*`, `ColorSchemeImage` and `ErrorPage*`
  methods of `IStyleProvider` and rules in `phoenix4blazor-compat.css`. Pages `/autenticacion` and
  `/errores/{403|404|500}` in the demo; the not-found page uses `ErrorPage`.
- Top bar widgets (#28): `NavbarIcons` (the icon list, which cascades the narrow variant according to the shape of
  the bar), `NotificationDropdown` (card of read/unread notifications with `NotificationItem`, "Mark all as read",
  an action per notification with `OnReadChanged`, template, empty state and history), `UserDropdown` (avatar,
  name, free content, `NavMenuItem` links, sign-out as a slot or as a link, and footer), `AppLauncher` (grid of
  `AppLauncherItem` with logo or icon) and `SearchBox<TItem>` (asynchronous search with debounce and cancellation,
  results grouped with `SearchResultGroup<TItem>`, accessible combobox with arrows, Enter and Escape, and a GET
  form to `Action` without interactivity). `ThemeToggle` has a narrow variant (`Slim`, `SlimLightText`,
  `SlimDarkText`) and is wrapped in its `<li>` inside `NavbarIcons`. `DropdownToggle.Appearance`
  (`DropdownToggleAppearance.Button`, `NavLink`, `Bare`).
- `SettingsPanel` (#29): the Phoenix personalization panel (`Offcanvas` on the right) with color scheme, RTL,
  navigation type, side menu appearance and top bar shape and appearance, bound to `ThemeState`; "Reset", options
  disabled with a notice when they do not apply, texts in `SettingsPanelLabels`, optional sections (`Show*`),
  thumbnails (`PreviewImage`) and floating button (`ShowToggle`). Without interactivity it opens with links
  (`ToggleHref`/`CloseHref`) and `ThemeInitScript` handles its controls (reloads the page when the navigation
  changes); **the script changes, so its hash changes** if anyone had it in a CSP.
- New `IStyleProvider` methods for the widgets and the panel (`NavbarIcons*`, `DropdownToggleButton`,
  `NavbarUserToggle`, `NavbarDropdown*`, `Notification*`, `UserDropdown*`, `AppLauncher*`, `SearchBox*`,
  `ThemeToggleSlim*`, `SettingsPanel*`, `SettingsToggle*`) and rules in `phoenix4blazor-compat.css` (Bootstrap theme)
  and `phoenix4blazor.css` (Phoenix theme). The demo uses the widgets and the panel in its top bar, with the pages
  `/layout/barra-superior`, `/layout/personalizacion` and `/buscar` (search results).
- Compatibility with a strict *Content Security Policy* (#75, [docs/csp.md](docs/csp.md)): components no longer
  generate their own `style` attributes with their default values. `Modal` uses classes for `display` and stacking
  (new `IStyleProvider.ModalOpen()`, `ModalLevel(level)` and `ModalLevels`), `Tooltip`/`Popover` the class
  `FloatingInitial()` (`p4b-floating`) instead of `style="position: fixed; …"` (the protected constant
  `TooltipBase.FloatingInitialStyle` is removed), `Collapse` sets the animation height through CSSOM from
  `Collapse.razor.js` (third argument of `measure`), and the *mega menu* of `NavbarTopMenu` limits its height with
  `p4b-navbar-mega-menu-scroll` (inside `NavbarTopMegaMenuScroll()`). Rules in `phoenix4blazor.css` and
  `phoenix4blazor-compat.css`. Continuous values remain inline and documented: `ProgressBar`, `Progress.Height`,
  `Breadcrumb.Divider` and the images of `AuthLayout`; the recommended policy includes
  `style-src-attr 'unsafe-inline'`. `Demo__StrictCsp=true` mode in the demo (header with a per-request nonce), and
  HTTP and E2E tests with no violations.

- Localizable internal texts (#74, [ADR-007](docs/decisions/ADR-007-localization.md),
  [docs/localization.md](docs/localization.md)): resources in Spanish and English according to
  `CultureInfo.CurrentUICulture`, replaceable service `IPhoenixTexts` (`PhoenixTexts`, `UseTexts<T>()`), keys in
  `PhoenixTextKeys` and validation messages of the authentication forms (`PhoenixValidationMessages`).
  `PhoenixCulture` changes the culture only for the components inside it (texts, formats, dates and validation);
  `PhoenixComponentBase` exposes `Culture` and `UICulture`, and `IPhoenixTexts` gains `Get(key, culture)` (with a
  default implementation). **Breaking change**: text parameters become `string?` with no default value (in the
  optional ones, `""` removes the text). The demo is still in Spanish and shows both languages in `/localizacion`.

### Fixed

- `PhoenixLayout`: with an empty menu and the vertical position, the first cascaded context did not have the panel
  callbacks, and the `NavbarToggler` did not open the side menu.
- `ThemeInitScript`: with the dual position it no longer applies `data-navbar-horizontal-shape="slim"` (dual has no
  narrow shape and the bar had the wrong height). The script changes, so **its hash changes** if anyone had it in a
  CSP.
- Phoenix theme: the collapsed side menu (`NavbarVertical`) no longer scrolls with the page; it stays fixed like the
  expanded one (Phoenix sets it to `position: absolute`).
- Loose `NavbarTopMenu`, outside the top bar: the dropdowns, submenus and the *mega menu* (which came out narrow and
  with the columns stacked on top of each other) now have the bar's style in both themes.
- `ThemeInitScript` accepts `navigation-type=dual` as an alias of `dual-nav`, as the server does.
- Phoenix theme: `phoenix4blazor.css` was missing a closing brace after the `@media (prefers-reduced-motion)` of
  `Prose`, so `.p4b-dropdown-scroll` (maximum height of the bar's dropdowns) only applied with reduced motion.

## 0.2.0-alpha.1 - 2026-11-01

First pre-release with components: theme and styles (M1) and base and interactive components (M2), compatible with
Static SSR, Interactive Server, Interactive WebAssembly and Auto (with and without prerendering).

### Added

- `IStyleProvider` (class contract between components and themes, ADR-001) with `Bootstrap5StyleProvider` as the
  default (virtual methods) for buttons, button groups, badges, alerts and color utilities.
- `CssBuilder` and `StyleBuilder` to combine classes and conditional styles without duplicates.
- Common enums `Color`, `Size`, `ButtonVariant`, `BadgeVariant`, `Breakpoint` and `Placement`, with their translation
  to classes (`StyleTokens`).
- `PhoenixComponentBase` with `Id`, `Class`, `Style` and `AdditionalAttributes`.
- `UseStyleProvider<T>()` in the builder of `AddPhoenix4Blazor()` to replace the provider.
- Guide `docs/components.md` for adding components.
- `Phoenix4Blazor.Icons`: `Icon` component without JavaScript (inline SVG or CSS classes, accessible with `Title`),
  `FeatherIcons` set (feather-icons 4.29.2, trimmable by the IL trimmer) with `FeatherIconCatalog` for searches,
  `FontAwesomeIcons` with FontAwesome Free 7.3.1 as an optional static set, and `UniconsIcons` via CDN. Script
  `scripts/actualizar-iconos.mjs` and `/iconos` page in the demo.
- `Phoenix4Blazor.Themes.Phoenix`: the Phoenix v1.23.0 SCSS is compiled at build time (incremental MSBuild target
  with `npm ci` + Dart Sass + autoprefixer + rtlcss) and generates `css/phoenix(.rtl)(.min).css` and
  `css/phoenix-apps(.rtl)(.min).css` with sourcemaps. Plugin styles are emitted in the main sheet. The package
  includes the source SCSS (`scss/`) to recompile with your own variables. `-p:PhoenixSkipScss=true` to compile
  without Node. See `docs/styles.md`.
- `ThemeState` (scoped, with a cascaded `ThemeSettings` value): light/dark/auto mode, RTL and Phoenix navbar
  preferences, persisted in `localStorage` + cookie and compatible with the `theme-control` parameters of the
  original. `<ThemeInitScript />` applies the theme before the first paint (no flash in SSR, Server, WASM and Auto,
  and after enhanced navigation). Components `ThemeToggle` and `InputColorScheme` (they also work in Static SSR).
  `ReadThemeCookie(...)` so that the server prerender can read the cookie. `/tema` page in the demo and guide
  `docs/theme.md`.
- `Phoenix4Blazor.Themes.Phoenix`: `AddPhoenixTheme(o => …)` with `PhoenixThemeOptions` (`IncludeApps`, `Font`,
  `Minified`) and `PhoenixStyleProvider` (`btn-phoenix-*`, `alert-subtle-*`...). `<ThemeHead />` emits
  `meta color-scheme`, `<ThemeInitScript />`, the Nunito Sans font (self-hosted by default, or Google Fonts) and the
  LTR/RTL sheet with fingerprinted URLs (`MapStaticAssets`); switching to RTL on the fly does not produce a flash.
  Minimal brand images (logo, avatars) and `PhoenixThemeAssets` with their paths. The package contains no JS. The
  demo already uses the Phoenix theme.
- `Phoenix4Blazor.Themes.Bootstrap`: Bootstrap 5.3.8 unmodified (versioned copy, LTR/RTL, script
  `scripts/actualizar-bootstrap.mjs`) plus `phoenix4blazor-compat.css` for the Phoenix extensions (`btn-subtle-*`,
  `badge-phoenix`, `alert-subtle-*`, avatars, basic `navbar-vertical`/`navbar-top`, `phoenix-offcanvas`, theme
  switch, `body-highlight`/`body-quaternary` utilities). `AddBootstrapTheme(o => …)` with `BootstrapThemeOptions`
  and its own `<ThemeHead />`. No JS.
- Base components (M2, #12), without JavaScript and compatible with Static SSR (what needs events says so in its
  documentation): `Button` (variants, color, size, `Pill`, `Block`, `Href` → `<a role="button">`, `Disabled`,
  `Loading` with `aria-busy`, `IconStart`/`IconEnd`, `Type`, `OnClick`), `ButtonGroup`, `ButtonToolbar`,
  `CloseButton` (`aria-label` "Close", `White`), `Badge` (Solid/Subtle/Phoenix, pill, icon, link), `Alert`
  (variants, icon, `alert-heading` title, native dismiss with `OnDismiss`), `Spinner`, `ProgressBar` and `Progress`
  (Bootstrap 5.3 markup, stacked with `progress-stacked`), `Placeholder` and `PlaceholderGroup`.
- Enums `AlertVariant`, `SpinnerType`, `PlaceholderSize`, `PlaceholderAnimation` and `ButtonType`.
- `IStyleProvider`: `ButtonPill`, `ButtonBlock`, `ButtonIcon`, `ButtonToolbar`, `CloseButton`, `BadgeLabel`,
  `BadgeIcon`, `AlertWithIcon`, `AlertIcon`, `AlertBody`, `AlertHeading`, `Spinner`, `Progress`, `ProgressStacked`,
  `ProgressBar`, `Placeholder`, `PlaceholderGroup` and `VisuallyHidden`. `PhoenixComponentBase.GetAdditionalAttribute`.
- `phoenix4blazor-compat.css`: `alert-outline-*`, `alert-phoenix-*` and solid alerts (`alert-*` + `text-bg-*`). New
  Phoenix extensions in the contract (ADR-001): `alert-outline-*`, `alert-phoenix-*`, `badge-label`.
- Demo: `/componentes` index with the pages for buttons, badges, alerts, spinners, progress and placeholders.
- Demo: choice of the Phoenix or Bootstrap theme by configuration (`Demo:Theme`, `DEMO_THEME` in Docker) and on the
  fly from the header or `/tema`.
- Content components (#13): `Card` with `CardHeader`, `CardBody`, `CardFooter`, `CardTitle`, `CardText`, `CardImage`
  (top, bottom or background with overlaid content) and `CardGroup`; `ListGroup`/`ListGroupItem` (link with `Href`,
  button with `OnClick`, active with `aria-current`, disabled, colors, flush, numbered and horizontal by breakpoint);
  `Breadcrumb` with `Items` (`BreadcrumbItemModel`) or `BreadcrumbItem`, configurable divider and
  `aria-current="page"`; `Pagination` with `@bind-CurrentPage`, a page window with ellipses, first/last/previous/next,
  sizes, alignment and links mode (`PageHref`) for Static SSR; `Avatar` (image, initials, text, emoji or icon; status,
  `AvatarSize` sizes from 24 to 150 px, shape and border), `AvatarGroup` (dense and a "+N" counter) and `Indicator`
  (Phoenix `icon-indicator`, with an optional number). Enums `CardImagePosition`, `PaginationAlignment`, `AvatarSize`,
  `AvatarStatus` and `AvatarShape` (`ContentStyleTokens`). New methods in `IStyleProvider` (`Card*`, `ListGroup*`,
  `Breadcrumb*`, `Pagination`, `PageItem`, `PageLink`, `Avatar*`, `Indicator*`, `VisuallyHidden`); `PhoenixStyleProvider`
  uses `--phoenix-breadcrumb-divider`. The `icon-indicator` extension becomes part of the contract and is covered by
  `phoenix4blazor-compat.css`. Pages `/componentes/tarjetas`, `/componentes/listas`, `/componentes/migas`,
  `/componentes/paginacion` and `/componentes/avatares` in the demo.
- Dropdown menus (#15): `Dropdown` (`Placement` for `dropup`/`dropstart`/`dropend`, `Group` for a split button,
  `@bind-Open`, `AutoClose` `Any`/`Inside`/`Outside`/`Manual`, `OpenOnHover` with `HoverBreakpoint`, `Offset`,
  `ShowAsync`/`HideAsync`/`ToggleAsync`), `DropdownToggle` (button or link with `Href` as an alternative in Static
  SSR, `Split`, `Caret`), `DropdownMenu` (alignment and responsive alignment), `DropdownItem` (link or button, active,
  disabled), `DropdownHeader`, `DropdownDivider` and `DropdownText`; Escape and click outside, keyboard (arrows,
  Home/End, focus returned to the button), `aria-expanded`/`aria-haspopup` and `menu`/`menuitem` roles. No
  `bootstrap.js`: a JS support module `js/overlay.js` with **Floating UI 1.8.0** (MIT, versioned copy in
  `wwwroot/vendor/floating-ui`, `scripts/actualizar-floating-ui.mjs`) to position, close, navigate with the keyboard,
  open on hover, *focus trap*, scroll lock and `ResizeObserver`, loaded lazily and released in `DisposeAsync`. Enums
  `DropdownAlignment` and `DropdownAutoClose`. New `IStyleProvider` methods (`Dropdown*`, `DropdownPositionProperty`,
  `BreakpointMinWidth`); `PhoenixStyleProvider` uses `--phoenix-position` and `xxl` at 1540 px. The
  `dropdown-caret-none` extension becomes part of the contract and is covered by `phoenix4blazor-compat.css`. In
  Static SSR (#60) the button without `Href` and the menu buttons are disabled and have no
  `aria-haspopup`/`aria-expanded`; the prerender has the interactive markup and does not call JavaScript. Page
  `/componentes/dropdowns` in the demo (without `@rendermode`), with tests in the render modes and E2E.
- Render modes (#60): `PhoenixComponentBase.IsStaticRendering` and `IsPrerendering`, a common criterion to degrade in
  Static SSR without changing the prerender markup. Guide `docs/render-modes.md` with the compatibility table per
  component, the render mode boundary pattern and the checklist for new components.
- Demo as a test bench for render modes: each page is seen in Static SSR, Server, WebAssembly or Auto, with or without
  prerendering (header selector or `?modo=ssr|server|wasm|auto&prerender=false`), with the renderer and mode assigned
  to the view. Tests in `tests/Phoenix4Blazor.Demo.Tests`: each page in each mode over HTTP (`WebApplicationFactory`,
  in CI) and E2E with Playwright (skipped without a browser).
- Collapse, Accordion and Nav/Tabs (#14), with the state in C# instead of `bootstrap.js`: `Collapse` (`@bind-Expanded`,
  `ShowAsync`/`HideAsync`/`ToggleAsync`, `OnShown`/`OnHidden`, `Horizontal`, `Animated`) animates the height or width
  with `collapsing` and the `transitionend` event (plus a fallback timer and support for `prefers-reduced-motion`);
  to measure the content it loads on demand a minimal JS module (`Collapse.razor.js`) that is released in
  `DisposeAsync`. `Accordion`/`AccordionItem` (`AlwaysOpen`, `Flush`, `Icon` with `AccordionIcon.Arrow`,
  `HeadingLevel`, `@bind-Expanded`, `Header`/`Title`, ARIA `aria-expanded`/`aria-controls`/`role="region"`) degrades
  in Static SSR to `<details>`/`<summary>` (with a shared `name` if it is not `AlwaysOpen`; its look comes from the
  theme with the class `p4b-accordion-summary` of `IStyleProvider.AccordionSummary()`). `Nav`/`NavItem` (link with
  `Href` or button, `Active`, `Disabled`, `Match` like Blazor's `NavLink`) and `Tabs`/`TabPanel` (`@bind-ActiveTab`,
  ARIA tabs pattern with *roving tabindex*, arrows that respect RTL, Home/End and focus with `FocusAsync`, variants,
  vertical, `Fill`, `Fade`, `Lazy` and `KeepAlive`). In Static SSR (#60) they leave no dead controls: inactive tabs
  and `NavItem`s with `OnClick` but no `Href` render disabled, and `Collapse` stays in its initial state without JS;
  in the prerender the markup is the interactive one. Enums `NavVariant`, `NavFill` and `AccordionIcon`.
  `Phoenix4Blazor.Events.EventHandlers` declares `@ontransitionend` (the Razor compiler requires that name; it has its
  own namespace so it does not clash with `Microsoft.AspNetCore.Components.Web.EventHandlers`). New methods of
  `IStyleProvider` (`Collapse`, `Collapsing`, `Accordion*` with `AccordionSummary`, `Nav`, `NavItem`, `NavLink`,
  `TabContent`, `TabPane`, `TabsVertical`, `TabsVerticalNav`); `PhoenixStyleProvider` uses `accordion-button-arrow-icon`
  and `accordion-body pt-0`. New Phoenix extensions in the contract (ADR-001): `nav-phoenix-pills` (covered by
  `phoenix4blazor-compat.css`) and `accordion-button-arrow-icon` (Phoenix theme only; in Bootstrap the arrow is the
  default icon); own extension `p4b-accordion-summary`, covered by `phoenix4blazor-compat.css` (Bootstrap) and by the
  new `phoenix4blazor.css` sheet of the Phoenix theme (`PhoenixThemeAssets.ComponentsStylesheet`, which `ThemeHead`
  links after the theme). Pages `/componentes/collapse`, `/componentes/acordeon` and `/componentes/navs-y-tabs` in the
  demo, without `@rendermode` (walked by the HTTP tests in the 7 modes and by E2E cases).
- Tooltip and Popover (#16): `Tooltip` (`Text` or `Content`, `Light` with Phoenix `tooltip-light`, `TooltipClass`) and
  `Popover` (`Title`/`TitleContent`, `Text`/`Content`, `PopoverClass`), with a common base `TooltipBase`: they wrap the
  element that opens them; `Placement` (default top / end), `Trigger` (`TooltipTrigger` `Hover`/`Focus`/`Click`/`Manual`,
  combinable), `Delay`/`HideDelay`, `Offset`, `Disabled`, `@bind-Open` and `ShowAsync`/`HideAsync`/`ToggleAsync`. The
  arrow is positioned with Floating UI's `arrow` middleware; Escape (and click outside, for the popover); `role="tooltip"`,
  an id generated per instance, and `aria-describedby` (plus `aria-expanded` on the popover) on the focusable wrapped
  element. The JS module is extended additively: arrow, the `data-popper-placement` attribute, waiting for the first
  placement, and `annotate`. Enum `TooltipTrigger`. New methods of `IStyleProvider` (`TooltipTrigger`, `Tooltip`,
  `TooltipArrow`, `TooltipInner`, `Popover*`, `TooltipPlacementAttribute`); the `tooltip-light` extension becomes part of
  the contract and is covered by `phoenix4blazor-compat.css`. In Static SSR they do not open and the text moves to the
  native `title`; the prerender has the interactive markup and does not call JavaScript. Pages `/componentes/tooltips`
  and `/componentes/popovers` in the demo, with tests in the render modes and E2E.
- Modal, Offcanvas and native Toast (#17), without `bootstrap.js`. `Modal` with `ModalHeader`, `ModalTitle`,
  `ModalBody` and `ModalFooter`: sizes (`ModalSize`), centering, scrollable, full screen at a breakpoint
  (`ModalFullscreen`), static backdrop with bounce (`OverlayBackdrop`), `@bind-Visible`, `fade`/`show` animations that
  wait for the end of the transition, `role="dialog"`, `aria-modal`, `aria-labelledby` pointing to the title, initial
  focus (`autofocus`) returned on close, Escape only on the topmost one, and stacked modals. `ModalService` opens a
  component with parameters and returns `Task<ModalResult>` (`ModalReference.Close`/`Cancel`); it is rendered by
  `<ModalHost />`. `Offcanvas` with `OffcanvasHeader`, `OffcanvasTitle` and `OffcanvasBody`: start/end/top/bottom
  positions, `Responsive` (`offcanvas-lg`..., closes when it reaches the breakpoint), backdrop, `BodyScroll` and the
  `phoenix-offcanvas` variant (`OffcanvasVariant.Phoenix`, `PhoenixOffcanvasContainer` in `IStyleProvider`). `Toast` and
  `ToastContainer` (`ToastPosition`): colors, auto-hide with a `TimeProvider` timer that pauses on pointer or focus,
  `role="status"`/`alert` with `aria-live`; `ToastService.Show(...)` with `<ToastHost />`. Scoped services (per circuit
  in Server, per tab in WebAssembly) registered by `AddPhoenix4Blazor()` with `TryAdd`, as with `TimeProvider.System`.
  In Static SSR a `Visible="true"` is painted statically (with `CloseHref` as the close link) and the services do
  nothing; the prerender has the interactive markup. New methods of `IStyleProvider` (`Modal*`, `Offcanvas*`,
  `PhoenixOffcanvas*`, `Toast*`), with their CSS in `phoenix4blazor-compat.css` for the Bootstrap theme. `overlay.js`:
  `layer`, `reflow`, `waitForTransition` and a *focus trap* that stacks with `autofocus`. Pages `/componentes/modales`,
  `/componentes/offcanvas` and `/componentes/toasts` in the demo (without `@rendermode`), with tests in the render modes
  and E2E.
- Carousel, Scrollspy and native Lightbox (#18), without `bootstrap.js`, Swiper, GLightbox or BigPicture (cases not
  covered in ADR-006). `Carousel` and `CarouselItem`: slide or crossfade (`Fade`) until `transitionend`, indicators,
  controls (own icons with `PreviousIcon`/`NextIcon`), captions (`Caption`), `Dark`, the `theme-slider` variant
  (`CarouselVariant.Phoenix`), `@bind-ActiveIndex`, `OnSlid`, `Ride` (`CarouselRide`), per-slide `Interval` with
  `TimeProvider`, pause on pointer, focus, `prefers-reduced-motion` and a pause button (WCAG 2.2.2), `Wrap`, keyboard
  arrows and touch gestures; region with `aria-roledescription="carousel"` and slides "N of M". `Scrollspy`: marks
  `active` and `aria-current` on the anchor `NavItem` and `ListGroupItem` that point to the visible section
  (`IntersectionObserver`), with `@bind-ActiveSection`, `Offset`, `Smooth` and `ContainerId`. `Lightbox` and
  `LightboxItem`: image and video gallery over a full-screen `Modal` with a `Carousel`, counter, image captions, Escape,
  and `OpenAsync`/`CloseAsync`. In Static SSR the carousel shows the active slide without controls, the scrollspy leaves
  normal anchors, and the thumbnails are links to the image; the prerender has the interactive markup with no JS or
  timers. New methods of `IStyleProvider` (`Carousel*`, `Lightbox*`) with their CSS in `phoenix4blazor-compat.css` and
  `phoenix4blazor.css`; `overlay.js`: `carousel` and `scrollSpy`. Pages `/componentes/carrusel`,
  `/componentes/scrollspy` and `/componentes/lightbox` in the demo, with tests in the render modes and E2E.

### Changed

- `IStyleProvider.Alert(Color, bool)` becomes `Alert(AlertVariant, Color, bool)` (breaking change for anyone who
  implements or calls the interface): Subtle is the default variant and looks the same with both themes
  (`alert-subtle-*` in Phoenix, `alert-*` in Bootstrap). Themes that inherit from `Bootstrap5StyleProvider` can
  override only `AlertVariantClass`.
- In **Static SSR** (with no interactive mode assigned) there are no longer controls that do nothing (#60): `Alert`
  `Dismissible` does not render the close button (nor `alert-dismissible`); `Button` of type `button` without `Href`,
  `CloseButton` and `ListGroupItem` with `OnClick`, `Pagination` in buttons mode and a controlled `InputColorScheme`
  render disabled. In the prerender and in interactive mode nothing changes. The bUnit tests of anyone using these
  components must set the renderer (`SetRendererInfo(new RendererInfo("Server", true))`) if they did not already.

## 0.1.0-alpha.1 - 2026-11-01

Test pre-release of the infrastructure (M0): validates the `Release` workflow and the Gitea NuGet feed. The packages do
not contain components yet.

### Added

- Solution `Phoenix4Blazor.slnx` with the packages `Phoenix4Blazor`, `Phoenix4Blazor.Icons`,
  `Phoenix4Blazor.Themes.Phoenix`, `Phoenix4Blazor.Themes.Bootstrap` and `Phoenix4Blazor.Charts` (net10.0), with NuGet
  metadata, SourceLink and symbol packages (`.snupkg`).
- `AddPhoenix4Blazor()` to register the library in the dependency container.
- Test project (xUnit v3 + bUnit) with a base context and common helpers.
- Blazor Web App demo with Auto interactivity per page.

[Unreleased]: https://github.com/phydelta/Ph4Blazor/compare/v2.0.0...main
[2.0.0]: https://www.nuget.org/packages/Phydelta.Ph4Blazor/2.0.0
[1.1.0]: https://www.nuget.org/packages/Phydelta.Ph4Blazor/1.1.0
[1.0.0]: https://www.nuget.org/packages/Phydelta.Ph4Blazor/1.0.0
