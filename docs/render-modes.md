# Render modes

How Ph4Blazor components behave in each Blazor render mode and how to verify it. The background decision is in [ADR-002](decisions/ADR-002-render-modes.md); the audit is in issue #60.

References: [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
and [Prerender](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0).

## .NET versions

The behavior is the same on .NET 10 and .NET 11 (#12), with these differences:

- `Integrations.QuickGrid` (`ThemedQuickGrid`, `ThemedPaginator`…) only supports .NET 11.
- The authentication forms validate with `EditContext.Validate` on .NET 10 and with `ValidateAsync` on .NET 11, also in
  the Static SSR POST. The result is the same: messages in the culture of the `Ph4Culture`.
- `DataTable` with `Virtualize` identifies the rows by `ItemKey` for `Virtualize.ItemComparer` only on .NET 11: .NET 10
  does not have that parameter.

## Summary

- The library **does not set `@rendermode`**: the application decides it (per page, per own component, or globally).
- All components **render** in the four modes (Static SSR, Interactive Server, Interactive WebAssembly and Auto), with and
  without prerendering.
- In **Static SSR** events (`OnClick`, `OnHidden`, `CurrentPageChanged`, `ValueChanged`…) never fire. No component leaves
  a control that looks usable and does nothing: it has an alternative without events (a link, a form, the theme script),
  or it is rendered **disabled**, or it is not rendered.
- In the **prerendering** of an interactive mode the markup is **the same** as in interactive mode (there is no flicker at
  startup); events work as soon as the circuit or WebAssembly starts.
- The library's JS (the theme script, the measuring module of `Collapse` and the popup support module, `js/overlay.js`) is
  not used in prerendering or in Static SSR and tolerates the circuit disconnecting.

## Compatibility by component

"✔" works the same as in interactive mode; "degrades" says what changes. The demo publishes a summary of this table on
the page **Guide › Render modes** (`/guia/modos-de-render`, data in
`samples/Phydelta.Ph4Blazor.Demo.Client/Pages/Guia/Compatibilidad.cs`; a test checks that each public component has its
row). Server, WebAssembly and Auto behave the same, with and without prerendering (column "Prerender": the HTML that
arrives before interactivity).

| Component | Static SSR | Prerender (Server/WASM/Auto) | Server · WASM · Auto |
|---|---|---|---|
| `ThemeInitScript` / `ThemeHead` (Bootstrap theme) | ✔ (inline script: theme applied before the first paint, survives enhanced navigation) | ✔ | ✔ |
| `ThemeToggle` | ✔ handled by the `ThemeInitScript` script | ✔ handled by the script until there is interactivity | ✔ (`ThemeState`) |
| `InputColorScheme` bound to `ThemeState` | ✔ handled by the script | ✔ script until interactivity | ✔ |
| `InputColorScheme` controlled (`@bind-Value`) | degrades: radios **disabled** | ✔ (enabled) | ✔ |
| `Icon` | ✔ | ✔ | ✔ |
| `Button` without `OnClick` / with `Href` / `Type="Submit"`·`Reset` | ✔ (native link or form) | ✔ | ✔ |
| `Button` `Type="Button"` with `OnClick` and without `Href` | degrades: **disabled** | ✔ (enabled) | ✔ |
| `ButtonGroup`, `ButtonToolbar` | ✔ (markup only) | ✔ | ✔ |
| `CloseButton` without `OnClick` | ✔ | ✔ | ✔ |
| `CloseButton` with `OnClick` | degrades: **disabled** | ✔ | ✔ |
| `Badge` (also with a link) | ✔ | ✔ | ✔ |
| `Alert` | ✔ | ✔ | ✔ |
| `Alert Dismissible` | degrades: **no close button** nor `alert-dismissible` | ✔ (close button; closes once there is interactivity) | ✔ `OnHidden` |
| `Spinner`, `Progress`/`ProgressBar`, `Placeholder`/`PlaceholderGroup` | ✔ | ✔ | ✔ |
| `Card*` | ✔ | ✔ | ✔ |
| `ListGroup`, `ListGroupItem` without action or with `Href` | ✔ | ✔ | ✔ |
| `ListGroupItem` with `OnClick` | degrades: button **disabled** (use `Href` for SSR) | ✔ | ✔ |
| `Breadcrumb`, `BreadcrumbItem` | ✔ (links) | ✔ | ✔ |
| `Pagination` with `PageHref` (links mode) | ✔ (the page reads `?pagina=` with `[SupplyParameterFromQuery]`) | ✔ | ✔ |
| `Pagination` in buttons mode (`@bind-CurrentPage`) | degrades: buttons **disabled**, the current one marked | ✔ | ✔ |
| `Avatar`, `AvatarGroup`, `Indicator` | ✔ | ✔ | ✔ |
| `Collapse` | degrades: initial state (`Expanded`), no animation or JS; the consumer's trigger (`Button` with `OnClick`) comes out **disabled** | ✔ (initial state, no JS) | ✔ `@bind-Expanded` animated; the module `Collapse.razor.js` loads on the first `OnAfterRenderAsync` that animates |
| `Accordion`, `AccordionItem` | degrades: native `<details>`/`<summary>` that the browser opens (with a common `name` unless it is `AlwaysOpen`); no `ExpandedChanged`. Style in the theme (`IStyleProvider.AccordionSummary` → `p4b-accordion-summary`) | ✔ (buttons and regions, as in interactive mode) | ✔ |
| `Nav`, `NavItem` with `Href` (also `Match`) | ✔ (links; `Match` reads the request URL) | ✔ | ✔ |
| `NavItem` with `OnClick` and without `Href` | degrades: button **disabled** | ✔ (enabled) | ✔ |
| `Tabs`, `TabPanel` | degrades: list and panel of `ActiveTab`; the other tabs **disabled** (to change panel without interactivity, `Nav` with links and `[SupplyParameterFromQuery]`) | ✔ (all enabled) | ✔ `@bind-ActiveTab`, keyboard and focus |
| `Dropdown` + `DropdownToggle` without `Href` | degrades: menu closed and button **disabled** (no `aria-haspopup`/`aria-expanded`); no JS | ✔ (enabled; opens as soon as there is interactivity; no JS) | ✔ (Floating UI, Escape, outside click, keyboard) |
| `DropdownToggle` with `Href` | degrades: normal **link** to `Href` (event-free alternative) | ✔ (navigates if pressed before interactivity) | ✔ opens the menu, does not navigate |
| `Dropdown Open="true"`, `DropdownItem` | degrades: menu visible with static position; links navigate, buttons **disabled** | ✔ (static position until the JS arrives) | ✔ |
| `Tooltip` | degrades: does not open; the wrapper listens to no events and carries `title="@Text"` (native tooltip; with only `Content`, nothing); no JS | ✔ (no `title`; opens as soon as there is interactivity; no JS) | ✔ (Floating UI with arrow, pointer/focus/click, delay, Escape, `aria-describedby`) |
| `Popover` | degrades: does not open; the wrapper listens to no events and carries `title` with `Title` and `Text`; the wrapped element belongs to the consumer (disable it or do not render it in SSR if it only opens the popover); no JS | ✔ (no `title`; `Open="true"` is painted hidden until the JS arrives) | ✔ (click, outside click, Escape, focus, `aria-expanded`/`aria-describedby`) |
| `Modal` closed | ✔ renders nothing (the button that opens it, with `OnClick`, comes out **disabled**) | ✔ | ✔ (animation, Escape, backdrop, *focus trap*, stacking) |
| `Modal Visible="true"` | degrades: **static** modal open (with backdrop) without close button; `ModalHeader CloseHref` turns it into a **link** to the page without the modal | ✔ same markup, no entrance animation; the JS (focus, Escape) arrives with interactivity | ✔ |
| `Offcanvas` closed / `Visible="true"` | ✔ hidden panel / degrades: panel **open** with backdrop, no close button except `OffcanvasHeader CloseHref` (link) | ✔ | ✔ (`showing`/`hiding`, Escape, backdrop, *focus trap*, `Responsive`) |
| `Offcanvas Variant="OffcanvasVariant.Contained"` | ✔ (panel and backdrop contained, from `IStyleProvider.ContainedOffcanvas*`; open with `Visible="true"`) | ✔ | ✔ |
| `Toast Visible="true"`, `ToastContainer` | degrades: **static** notification, no close button or auto-dismiss | ✔ (no timer until interactivity) | ✔ (auto-dismiss with `TimeProvider`, paused by pointer or focus) |
| `Carousel`, `CarouselItem` | degrades: only the `ActiveIndex` slide, **no controls** nor pause button; indicators **disabled** (they show which slide is current); no autoplay nor JS | ✔ (interactive markup with controls and indicators; no timer or JS until interactivity) | ✔ (`@bind-ActiveIndex`, animation until `transitionend`, autoplay with `TimeProvider` and pause on pointer, focus, `prefers-reduced-motion` and button; arrows and touch gesture by `overlay.js`) |
| `Scrollspy` with anchor `NavItem`/`ListGroupItem` | degrades: **normal anchors** (the browser jumps to the section); marks the section of `ActiveSection` if given; no JS | ✔ (no JS until interactivity) | ✔ (`IntersectionObserver`, `active` + `aria-current="true"`, `@bind-ActiveSection`, `Offset`, `Smooth`, `ContainerId`) |
| `Lightbox`, `LightboxItem` | degrades: thumbnails as **links to the image** (no `aria-haspopup`), no modal nor JS | ✔ (same thumbnails with `aria-haspopup="dialog"`; the modal opens as soon as there is interactivity) | ✔ (full-screen `Modal` with a `Carousel`: counter, arrows, keyboard, gesture, Escape) |
| `Ph4Layout` | ✔ (menu position and active route from the theme cookie and the request URL; recalculated on each enhanced navigation) | ✔ | ✔ (re-rendered when navigating and when the position changes in `ThemeState`) |
| `Ph4Footer`, `PageHeader` | ✔ (markup only; the document title is set by `HeadOutlet`) | ✔ | ✔ |
| `NavbarVertical` | ✔ same markup (groups of the active route open, collapsed state and appearance from the cookie); the groups and the collapse button are handled by the `ThemeInitScript` script | ✔ script until interactivity | ✔ (accordion, `ThemeState`, expands on navigation) |
| `NavbarToggler` | ✔ handled by the `ThemeInitScript` script (opens the `navbarVerticalCollapse` panel or, without a side menu, `navbarTopCollapse`) | ✔ script until interactivity | ✔ (`Ph4LayoutContext`, closes on navigation) |
| `NavbarTop` | ✔ same markup (position, shape and appearance from the cookie); scroll effects by the `ThemeInitScript` script | ✔ | ✔ (re-rendered when position, shape or appearance change in `ThemeState`) |
| `NavbarTopMenu` | ✔ dropdowns, submenus, opening on hover, "More", Escape and outside click handled by the `ThemeInitScript` script | ✔ same (the script, also with interactivity) | ✔ same: it is only markup, with no Blazor events |
| `SplitPane`, `SplitPanel` | degrades: panels split into equal parts (the `Collapsed` ones, hidden; `StackBelow` stacks them with CSS) and **decorative** separators (`aria-hidden`, no focus); no JS | ✔ (separators with `role="separator"` and initial ARIA values; sizes arrive by CSSOM with interactivity) | ✔ (drag with mouse and touch, keyboard, collapsing, `StorageKey`; module `SplitPane.razor.js` on the first interactive render) |
| `Hotkey`, `HotkeysHelp` | degrades: they do nothing (no shortcuts nor JS; the closed help paints nothing) | ✔ (no JS until interactivity) | ✔ (`HotkeyService`, a `keydown` listener, help modal with `?`) |
| `HotkeyScope`, `KeyboardShortcut` | ✔ (markup only; `KeyboardShortcut` with the PC keys) | ✔ | ✔ (`KeyboardShortcut` asks whether it is a Mac when the combination uses `Mod`) |
| `Prose` | ✔ (markup and CSS only) | ✔ | ✔ |
| `AuthLayout` | ✔ (markup only: `Simple`/`Card`/`Split` variant, logo and background images) | ✔ | ✔ |
| `SignInForm`, `SignUpForm`, `ForgotPasswordForm`, `ResetPasswordForm`, `LockScreenForm` | ✔ `EditForm` with `FormName` sent by POST: the page receives the model with `[SupplyParameterFromForm(FormName = …)]` (`Input.*` fields), validates on the server and renders the errors and `Message` again | ✔ (interactive markup; if it is submitted before interactivity it is a normal POST) | ✔ (`OnValidSubmit`, validation while typing) |
| `InputPassword` (`Components/Forms`; also in `FormField`) | degrades: **without** show/hide button (the field works the same) | ✔ (button visible; acts as soon as there is interactivity) | ✔ (`Visible`/`OnVisibilityChanged`, `aria-pressed`) |
| `FormField`, `FloatingLabel`, `InputGroup`, `InputGroupText` | ✔ (markup only; the messages come in the response to the form POST) | ✔ | ✔ (updated on validation) |
| `FormInput`, `FormTextArea`, `FormNumber`, `FormDate`, `FormSelect`, `FormCheck`, `FormSwitch`, `FormRadioGroup`, `FormRadio`, `FormRange` | ✔ (native controls with `name`: sent with an `EditForm` with `FormName`) | ✔ | ✔ (`@bind-Value`, validation on change; `FormRange Immediate` while dragging) |
| `Select`, `MultiSelect` | degrades: native `<select>` (`multiple`, `<optgroup>`, empty option with `Placeholder`) with `name`; no search, templates nor new tags | ✔ (interactive markup; the values go in hidden fields with `name` and are sent the same way) | ✔ (local or remote search, tags, combobox keyboard, `Virtualize`; outside click with the JS support module) |
| `FormFile` | ✔ (the file goes in the POST if the form is `multipart/form-data`); `OnChange` does not fire | ✔ | ✔ `OnChange` |
| `InputQuantity` | degrades: **no buttons** (numeric field with the browser's arrows) | ✔ (with buttons; they add up as soon as there is interactivity) | ✔ (buttons with limits and step) |
| `DatePicker<TValue>`, `DateRangePicker` (#22) | degrades: **native** controls with `name` (`<input type="date">`, `datetime-local` or `time` with `min`/`max`; the range, two `date` `{name}.Start`/`{name}.End` that bind to `DateRange`); no pop-up calendar nor individual disabled dates (the server validates them) | ✔ (interactive markup: text field and button; the calendar opens as soon as there is interactivity) | ✔ (own calendar in C#, keyboard and focus with a minimal JS module: `preventDefault` of the navigation keys and Tab inside the dialog; position and closing on outside click with the overlay module) |
| `DateCalendar` (#22) | degrades: **read-only** month calendar (disabled days, no navigation) | ✔ | ✔ (`role="grid"` grid with roving focus, arrows, Home/End, PageUp/PageDown and Shift+PageUp/PageDown for the year) |
| `FileDropZone` | degrades: normal `<input type="file" class="form-control">` (`Name`, `Multiple`, `Accept`) sent with a `multipart/form-data` form; **requires interactivity** for drag and drop, thumbnails, limits, progress, cancellation and events | ✔ (the zone; a file chosen before interactivity is not processed) | ✔ (`InputFile`, parallel uploads with progress and cancellation) |
| `Rating` | degrades: **native radios** with the number of each value (sent with the form); `ReadOnly` looks the same in all modes | ✔ (hidden radios with native keyboard; the stars update as soon as there is interactivity) | ✔ (`@bind-Value`, pointer, half stars) |
| `RangeSlider` | degrades: one or two native `<input type="range" class="form-range">` (with a label in the double case) and the marks in a `<datalist>`; no colored track nor tooltips (the server checks that the minimum does not exceed the maximum) | ✔ (interactive markup; track not placed until the JS arrives) | ✔ (module `RangeSlider.razor.js` on the first interactive render: track and tooltips by CSSOM, handles that do not cross) |
| `ThemeFieldCssClassProvider`, `FieldValidationClasses`, `FormValidationMessage`, `FormValidationSummary` | ✔ (classes and messages in the response to the POST) | ✔ | ✔ |
| `Wizard`, `WizardStep`, `WizardResetButton` | ✔ with `FormName`: one POST per step (state in hidden fields `p4b-wizard-*`; the buttons, including those of the indicator, are submit buttons with their action; all steps are in the form). Without `FormName` you cannot change step (the reset comes out disabled) | ✔ (interactive markup: `type="button"` buttons) | ✔ (per-step validation with `NotifyFieldChanged`, focus to the new panel, `@bind-ActiveIndex`) |
| `TwoFactorForm` | degrades: checkboxes with `maxlength="1"`, no focus jump nor splitting of the pasted code; button **enabled** (the server validates the full code) | ✔ (interactive markup: button disabled until complete) | ✔ (focus to the next/previous one with `FocusAsync`, arrows, backspace, paste the code; no own JS) |
| `SignOutForm` | ✔ (link to `SignInHref` or, with `Action`, a POST form with anti-forgery token and `ReturnUrl` to the app's sign-out endpoint) | ✔ | ✔ same (the POST is handled by the server) |
| `Ph4Culture` | ✔ (fixed culture of the request, e.g. from `?idioma=`) | ✔ | ✔ (changing `Culture` re-renders the content) |
| `ErrorPage` | ✔ (markup only; light/dark images with `d-dark-none`/`d-light-none`) | ✔ | ✔ |
| `NavbarIcons` | ✔ (markup only; the narrow variant follows the bar shape in the theme cookie) | ✔ | ✔ |
| `NotificationDropdown`, `UserDropdown`, `AppLauncher` | ✔ with `HistoryHref`/`Href` the icon is a link to a page with the same content; without it, disabled button. "Mark all as read" disabled | ✔ closed, no JS until interactivity | ✔ (dropdown with the JS support module; the component reports read changes with events) |
| `SearchBox<TItem>` | ✔ with `Action` it is a GET form (`?q=…`) to the results page; without it, the box is disabled. No close button nor live results | ✔ same until interactivity | ✔ (debounced, cancelable search; combobox with arrows, Enter and Escape; outside click with the JS support module) |
| `ThemeToggle` (also narrow) | ✔ handled by the `ThemeInitScript` script | ✔ script until interactivity | ✔ (`ThemeState`) |
| `DiffView` (#69) | ✔ (computed in C#, no JS); the collapsed sections are native `<details>`/`<summary>`; degrades: no view buttons (`ShowModeSwitch`; uses `Mode` with links) and no `Virtualize` (everything is painted) | ✔ (buttons of the collapsed sections and the view, as in interactive mode) | ✔ (expanding sections, `@bind-Mode`, `Virtualize`) |
| `MergeView` (#69) | degrades: three columns, conflicts and result (with the choices of `Resolutions`) **read-only**: choice buttons **disabled**, collapsed sections with `<details>`. **Requires interactivity to choose** | ✔ (buttons enabled; they choose as soon as there is interactivity) | ✔ (`@bind-Value`, `@bind-AllResolved`, `@bind-Resolutions`, `OnChoose`) |
| `SettingsPanel` | ✔ opens and closes with links (`ToggleHref`/`CloseHref` with `Visible` from the URL); the controls (`data-p4b-theme-setting`) and "Reset" (`data-p4b-theme-reset`) are handled by the `ThemeInitScript` script, which applies the scheme, palette, typography and RTL on the site and **reloads the page** when the navigation changes | ✔ script until interactivity | ✔ (`Offcanvas` and `ThemeState`: changes apply without reloading) |
| `Timeline`, `TimelineItem` | ✔ (markup and CSS only; the CSS hides the bar of the last item) | ✔ | ✔ |
| `TreeView<TItem>` | degrades: nested lists with `<details>`/`<summary>` that the browser opens (the ones in `ExpandedItems` are open), links from `ItemHref` and checkboxes **disabled** with their state; no ARIA keyboard nor events | ✔ (interactive markup: `role="tree"`, roving focus) | ✔ (ARIA keyboard, single or checkbox selection, `@bind-ExpandedItems`; module `TreeView.razor.js` on the first interactive render) |
| `StatCard`, `SectionTitle`, `EmptyState` | ✔ (markup only) | ✔ | ✔ |
| `CountUp` | degrades: shows the final value, no animation | ✔ final value (no flicker) | ✔ animates after the first render if there is no `prefers-reduced-motion` (module `js/motion.js`); the screen reader reads the final value |
| `TypedText` | degrades: shows the first sentence, no animation | ✔ first sentence | ✔ types and erases the sentences (timer in .NET) if there is no `prefers-reduced-motion` |
| `Table` (#31) | ✔ (markup only) | ✔ | ✔ |
| `DataTable<TItem>` (#31) | degrades: first page with the initial order; headers as text, and search, filters, checkboxes, pagination and "Show all" **disabled**. With `UseQueryString` ✔: order, page, search and filters in the URL (links and GET form); selection stays disabled. `Virtualize` paginates as without it | ✔ (interactive markup, no JS) | ✔ (order, search with debounce, filters, pagination, cancelable `ItemsProvider`, `Virtualize`; selection with a minimal JS module for the indeterminate checkbox) |
| `ThemedQuickGrid`, `ThemedPropertyColumn`, `ThemedTemplateColumn` (#88, `Integrations.QuickGrid`) | ✔ order and page in the URL (headers and `ThemedPaginator` as links, as in QuickGrid 11); no options button; `Virtualize` paints only the first items | ✔ (interactive markup; the options button is already there, no JS) | ✔ (order, pagination, `ItemsProvider`, `Virtualize`, column options with the QuickGrid module `QuickGrid.razor.js`) |
| `ThemedPaginator` (#88) | degrades: summary and pages **disabled** | ✔ | ✔ |
| `SortableList`, `SortableHandle` (#33) | degrades: **requires interactivity**. List in the order of `Items`, no focus, instructions nor `aria-live` region; the handle is a decorative icon; no JS | ✔ (interactive markup: focusable elements, instructions; dragging starts when the module arrives) | ✔ (pointer and touch with the module `SortableList.razor.js` of the first interactive render, keyboard, announcements, `OnUpdate`/`OnAdd`/`OnRemove`/`OnEnd`) |
| `TinyMceEditor` (#35, `Integrations.Editor`) | degrades: `<textarea class="form-control">` with the HTML and the field's `name`, edited as text and sent with the form (`FormName`); `ReadOnly`/`Disabled` as `readonly`/`disabled`. No JS nor TinyMCE | ✔ (the same `<textarea>`; TinyMCE replaces it on the first interactive render) | ✔ (TinyMCE with the module `TinyMceEditor.razor.js`: `@bind-Value`, validation, `ReadOnly`, dark with `ThemeState`; if TinyMCE does not load, the bound `<textarea>` stays) |
| `CodeEditor` (#68, `Integrations.CodeEditor`) | degrades: **requires interactivity** for the editor. A `<textarea>` (`CodeEditorFallback()`) with the `name` of `@bind-Value` that is sent with the form and validated on the server; no highlighting, suggestions, diagnostics nor commands (`InsertAsync`… do nothing); `Rows` sets its height | ✔ (the same empty container, with its minimum height; the editor appears when the module loads) | ✔ (CodeMirror 6 with the module `CodeEditor.razor.js` of the first interactive render: `@bind-Value` with debounce, suggestions from C#, diagnostics, commands; follows `ThemeState`) |
| `LeafletMap` (#37, `Integrations.Maps`) | degrades: **requires interactivity**. Only the container (`role="region"`, with its height) and `StaticContent`, no controls nor JS; the methods (`SetViewAsync`…) do nothing | ✔ (empty container, same as the first interactive render; the map appears when the module arrives) | ✔ (Leaflet and its plugins loaded once by `LeafletMap.razor.js` after the first interactive render; markers, clusters, Blazor popups, filter that follows `ThemeState`, `OnClick`/`OnMarkerClick`/`OnMoveEnd`/`OnZoomEnd`) |
| `EventCalendar` (#36, `Integrations.Calendar`) | degrades: **requires interactivity**. Notice and list of the `Events` sorted (with `<time>` and a link); no FullCalendar, toolbar nor JS | ✔ (toolbar and empty container, no title; FullCalendar arrives on the first interactive render) | ✔ (FullCalendar with the module `EventCalendar.razor.js`: views, fixed or range events, drag/resize that can be canceled, click and selection) |
| `GanttChart` (#152, `Integrations.Gantt`) | degrades: **requires interactivity**. Notice and table of the tasks in tree order (name indented, start and end with `<time>`, duration and progress); no DHTMLX, toolbar nor JS | ✔ (toolbar and empty placeholder; DHTMLX arrives on the first interactive render) | ✔ (DHTMLX Gantt with the module `GanttChart.razor.js`: scales, hierarchy, dependencies, bar dragging, progress and links that can be canceled, opening with double click or Enter, keyboard) |
| `EChart` (#34, `Charts`) | degrades: **requires interactivity**. No JS: empty gap of the same height (`role="img"` with `AriaLabel`, soft background from the theme) or, if there is `ChildContent`, that alternative content visible (e.g. a table with the data) in its place | ✔ (empty container, as in the first interactive render; `ChildContent` hidden from view) | ✔ (module `EChart.razor.js` and ECharts on the first interactive render: incremental options, `ResizeObserver`, events to .NET, light/dark theme with `ThemeState`) |
| `MermaidDiagram` (#126, `Integrations.Diagrams`) | degrades: **requires interactivity** to draw. Shows the diagram text in a `<pre>` (`MermaidDiagramSource()`, with `Title` as accessible name); no toolbar nor JS | ✔ (placeholder with minimum height and the text hidden from view for screen readers and search engines; toolbar disabled; the diagram appears when the module loads) | ✔ (Mermaid with the module `MermaidDiagram.razor.js` of the first interactive render: redraws after `RenderDelay`, errors with their line, clicks on nodes, export; follows `ThemeState`) |
| `TableOfContents` (#106), `TocEntries.FromHtml` | degrades: list of **normal anchors** (the browser jumps to the section), no highlighting of the active section (except `ActiveSection`, if given); no JS. `TocEntries.FromHtml` is pure .NET | ✔ (no JS until interactivity) | ✔ (internal `Scrollspy`: `IntersectionObserver`, `active` + `aria-current="true"`, `@bind-ActiveSection`, `Offset`, `Smooth`, `ContainerId`) |
| `CommandPalette<TItem>`, `CommandHighlight` (#105) | degrades: **requires interactivity**. The palette is not painted (not even with `Visible="true"`) and its shortcut is not registered; `CommandHighlight` is (markup only) | ✔ closed, it paints nothing; the shortcut (`Mod+K`) and the module `CommandPalette.razor.js` arrive with interactivity | ✔ (modal with *focus trap* and focus returned, debounced and cancelable search, combobox + listbox with arrows, Home/End, Enter and Escape) |
| `LinkPreview` (#107) | degrades: only the container with its content; the links work **without preview** (no JS) | ✔ (same markup, no JS until interactivity) | ✔ (delegation of `pointerenter`/`pointerleave` and `focusin`/`focusout` with `LinkPreview.razor.js` on the first interactive render; panel with Floating UI, Escape, `aria-describedby`; opening on tap with `TapSelector` and keyboard access to the panel with `Interactive`) |
| `ZoomPanViewer` (#108) | degrades: content at **natural size** in a frame with native scrollbars (`p4b-zoom-pan-static`), **no button bar**, no focus nor JS; `Height` does not count (height from the theme or from a class) | ✔ (interactive markup with the bar; content at real size until the JS arrives, which applies `InitialView`) | ✔ (Ctrl + wheel, drag and pinch with *pointer events*, double click, keyboard, browser full screen or fixed layer; module `ZoomPanViewer.razor.js` on the first interactive render) |
| `Kanban<TColumn, TItem>` (#42) | degrades like `SortableList`: board with the cards in their order, no drag, focus nor JS; headers, counters and footers are painted the same | ✔ (interactive markup; dragging starts when the `SortableList` module arrives) | ✔ (drag between columns and keyboard; `OnItemMoved` once per move) |
| `Chat`, `ChatConversationList`, `ChatHeader`, `ChatThread`, `ChatMessage`, `ChatSeparator` (#42) | ✔ (markup only; the thread is anchored to the end with CSS, no JS) | ✔ | ✔ |
| `ChatConversation` (#42) | degrades: with `Href`, link ✔; the button with `OnClick` comes out disabled | ✔ | ✔ |
| `ChatComposer`, `EmojiPicker` (#42) | degrades: **requires interactivity**. Field and buttons (also the one of the emoji picker) disabled | ✔ (enabled; they respond as soon as there is interactivity) | ✔ (`OnSend` with Enter or the button; the picker is a `Dropdown`, no own JS) |
| `EmailList<TItem>` (#42) | degrades: the `ItemHref` links work; checkboxes, stars and rows that only have `OnItemClick` disabled | ✔ | ✔ (selection, star, `OnItemClick`) |
| `EmailView`, `EmailAttachment` (#42) | ✔ (markup only; the attachments are links) | ✔ | ✔ |
| `FileManager<TItem>` (#42) | degrades: the `ItemHref` links work; view change, sorting, checkboxes and names that only have `OnItemOpen` disabled (with `Sortable`, sort by name and folders first) | ✔ | ✔ (view, sorting with `aria-sort`, selection, `OnItemOpen`) |

Stateful service:

| Service | Static SSR | Server | WebAssembly | Auto |
|---|---|---|---|---|
| `ThemeState` (scoped) | one per request; reads the cookie (`UseThemeCookie`) | one per circuit | one per tab; server state through `PersistentComponentState` (also without prerendering) and `localStorage` | persisted for both (`RenderMode.InteractiveAuto`); the Server→WebAssembly step keeps the theme |
| `ModalService` + `<ModalHost />` (scoped) | does nothing: without an interactive host `IsAvailable` is `false` and `ShowAsync` returns `ModalResult.Cancel()` immediately | one per circuit | one per tab | that of each phase; when moving Server→WebAssembly the open modals of the circuit are canceled (not persisted) |
| `ConfirmService` (scoped, over `ModalService` + `<ModalHost />`) | does nothing: `ConfirmAsync` returns `false` immediately (without an interactive host, `IsAvailable` is `false`); the buttons that open it, with `OnClick`, come out **disabled**. To confirm without interactivity, a page or a form of your own | one per circuit | one per tab | that of each phase; a dialog open in the circuit is canceled (`false`) when moving to WebAssembly |
| `ToastService` + `<ToastHost />` (scoped) | does nothing (`Show` returns an already closed reference) | one per circuit | one per tab | that of each phase; the notifications of the circuit are lost when moving to WebAssembly |
| `HotkeyService` (scoped) | does nothing: the shortcuts stay in the list without listening (components register nothing without interactivity) | one per circuit | one per tab | that of each phase; when moving Server→WebAssembly the components register again in the new one |

The hosts (`ModalHost`, `ToastHost`, in the layout) only register with the service when there is interactivity: in
prerendering and in Static SSR they paint no overlay (`ToastHost`, only its empty container), as in the first interactive
render. While the host has not started, the service is not available either: if a page opens a modal in `OnInitialized`,
it should check `IsAvailable` or open it from `OnAfterRenderAsync`/an event; or put the host **before** `@Body` so that it
registers first (the demo puts it at the end of the layout because it opens everything from buttons). Saved state: none (a
modal or a notification is ephemeral); the result of a modal arrives through the `Task<ModalResult>` of whoever opened it,
within the same circuit or the same tab.

Verified by the tests in `tests/Phydelta.Ph4Blazor.Demo.Tests` (see [below](#how-it-is-verified)).

### Degradation criterion

`Ph4ComponentBase` exposes two protected properties so that all components decide the same way:

| Property | True when | Use |
|---|---|---|
| `IsStaticRendering` | `AssignedRenderMode is null && !RendererInfo.IsInteractive`: Static SSR, there will never be events | disable, hide, or replace with an alternative without events |
| `IsPrerendering` | `AssignedRenderMode is not null && !RendererInfo.IsInteractive`: prerendering of an interactive mode | almost never: the prerender markup must be the interactive one; JS only in `OnAfterRenderAsync` |

Why `AssignedRenderMode` and not only `RendererInfo.IsInteractive`: in prerendering `IsInteractive` is `false`, but the
component **will be** interactive. If it were degraded by `IsInteractive`, the prerender HTML (hidden close button,
disabled buttons) would change when it starts: flicker and jumps. `AssignedRenderMode` is inherited from the mode boundary
(it also gives it to the children), and it is `null` only in Static SSR. `IsInteractive` is also checked for interactive
hosts without an assigned mode (BlazorWebView, bUnit).

The components that depend on the **theme script** (`ThemeToggle`, a bound `InputColorScheme`, the groups and the collapse
button of `NavbarVertical`, `NavbarToggler`, the controls of `SettingsPanel`) use `RendererInfo.IsInteractive` instead:
while there is no interactivity (SSR **and** prerender) the script handles the click. `NavbarTopMenu` goes further: it has
no Blazor events and the script handles it **in all modes** (the markup is identical in the three), because it needs hover,
Escape and outside click, which with interactivity would require JS anyway.

## Mode boundaries: the pattern for consumers

A `@rendermode` creates a **boundary**: the parameters that cross it are **serialized** (JSON). `RenderFragment`
(`ChildContent`, templates), delegates (`Func<>`, `EventCallback`), `Type`, `Assembly` or classes without serialization
(like `IconSource`) **cannot cross it** and give `Cannot pass the parameter 'ChildContent' to component … with rendermode …`.

Almost all the library's components receive some of those parameters (`ChildContent`, `IconStart`, `PageHref`, `Source`…),
so:

- **Do not apply `@rendermode` directly to a library component** (`<Pagination @rendermode=… />`,
  `<Alert @rendermode=…>…</Alert>`).
- Put the mode **on the page** (`@rendermode InteractiveServer` below `@page`), **in a component of your own** that
  contains the library ones and receives only serializable parameters, or **globally** in `App.razor`
  (`<Routes @rendermode="…" />`).

```razor
@* Wrong: ChildContent cannot be serialized. *@
<Alert @rendermode="InteractiveServer" Dismissible="true">Guardado.</Alert>

@* Right: a component of your own decides the mode and builds the content inside the boundary. *@
<AvisoGuardado @rendermode="InteractiveServer" Mensaje="Guardado." />

@* AvisoGuardado.razor *@
<Alert Dismissible="true" OnHidden="Cerrar">@Mensaje</Alert>
@code { [Parameter] public string Mensaje { get; set; } = ""; ... }
```

- For **WebAssembly and Auto**, the interactive components (and what they use) must live in the **client** project
  (`*.Client`). The library has no server dependencies and is trimmable/AOT (`IsTrimmable`/`IsAotCompatible`).
- Register Ph4Blazor **in both** `Program.cs` files (server and client) with the same theme; `UseThemeCookie(...)` only on
  the server.
- In Static SSR, replace the events with HTTP mechanisms: `Button Href`/`Type="Submit"` in a form, `ListGroupItem Href`,
  `Pagination PageHref` + `[SupplyParameterFromQuery]`, a `<form method="get">` (like the `/iconos` search in the demo).

## The demo as a test bench

Each demo page can be seen in any mode:

- **Selector** below the header: Static SSR / Server / WebAssembly / Auto and "Prerender: yes/no". It saves the choice in
  the cookie `p4b-demo-modo` (endpoint `/demo/modo/{modo}?prerender=false&volver=…`) and reloads.
- **URL**: `?modo=ssr|server|wasm|auto&prerender=false` forces the mode of that request (it takes priority over the cookie;
  it is not saved). Without anything, **Auto with prerendering**.
- The bar shows the **requested mode**, `RendererInfo.Name` (`Static`, `Server`, `WebAssembly`), whether it is interactive,
  and `AssignedRenderMode`.

How it works: `App.razor` (server, always static) resolves the mode of the request and applies it to the root,
`<Routes @rendermode="…" />` and `<HeadOutlet @rendermode="…" />`, as in the
[global interactivity of the documentation](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0#apply-a-render-mode-to-the-entire-app).
That is why `Routes`, `MainLayout` and all the pages live in `Phydelta.Ph4Blazor.Demo.Client` and **no page sets
`@rendermode`** (a test checks it). It was chosen this way because:

- `@rendermode` on a page definition is a compile-time attribute: it cannot change per request.
- A wrapper component on the server cannot pass the page (a `RenderFragment` or a `Type`) across the boundary; it would have
  to duplicate each page or map routes to types by hand. Duplicated routes (`/server/componentes/…`) multiply the pages and
  break the relative links.
- With the interactive root, the layout (and its `ThemeToggle`) is also tested in each mode, and the only parameter that
  crosses the boundary is the mode as a `string` (the pattern recommended to consumers).

The home page and the guide do not show the selector (`DemoMenu.ConSelectorDeModo`): they keep the saved mode, `?modo=` still
works and the render state stays in the HTML, hidden, for the tests.

Details: the root's mode only changes on a new request, which is why the selector reloads (from an interactive mode the
router does not know `/demo/modo/…` and forces the reload). `/Error` uses `HttpContext` and carries
`[ExcludeFromInteractiveRouting]`: it is always in Static SSR.

## How it is verified

- **bUnit** (`tests/Phydelta.Ph4Blazor.Tests`, `RenderModes/RenderModesTests.cs`): each degradation in Static SSR and
  that prerendering does not change the markup. `Ph4BlazorTestContext` renders as interactive by default;
  `UsarStaticSsr()` and `UsarPrerender()` + `ps.SetAssignedRenderMode(RenderMode.InteractiveServer)` simulate the other
  cases.
- **HTTP** (`tests/Phydelta.Ph4Blazor.Demo.Tests/Http`, in CI): `WebApplicationFactory` requests **each page** of the demo
  (discovered by reflection: the new ones are picked up automatically) in the 7 modes: 200, no error, the mode marker
  (`<!--Blazor:{"type":"server"…`), `prerenderId` only with prerendering, and in the HTML the expected render state.
- **E2E** (`tests/Phydelta.Ph4Blazor.Demo.Tests/E2E`, Playwright): the demo in Kestrel and headless Chromium: real click in
  Server, WebAssembly and Auto (with and without prerendering), degradation in SSR, the `Alert` close button, mode change
  with the selector, `Dropdown` (click, Escape and outside click in Server and WebAssembly, with and without prerendering;
  disabled button and link in SSR), `NavbarTop` menu (dropdowns, submenus, Escape, outside click, hover, "More" and
  hamburger in SSR, Server and WebAssembly), `Collapse`, `Accordion` and `Tabs` (including the keyboard), `ThemeToggle`
  after enhanced navigation in SSR, theme recovered in each mode, Auto Server→WebAssembly step and **console without
  errors**. They are **skipped** if there is no browser (the CI Alpine container has none: Playwright does not support
  musl) or with `P4B_E2E=0`.

To run the E2E tests locally:

```sh
dotnet build tests/Phydelta.Ph4Blazor.Demo.Tests
pwsh tests/Phydelta.Ph4Blazor.Demo.Tests/bin/Debug/net11.0/playwright.ps1 install chromium   # once per machine
dotnet test --project tests/Phydelta.Ph4Blazor.Demo.Tests                                     # or --filter-class "*E2E*"
```

If there is already a Chromium of another Playwright version in `ms-playwright`, that one is used;
`P4B_E2E_CHROMIUM=/ruta/chrome` forces a specific one. To run the demo by hand: `dotnet run --project samples/Phydelta.Ph4Blazor.Demo`
and use the selector.

## Checklist for new components

Copy it into the PR of each component (the rule is also in [components.md](components.md#5-render-modes)):

- [ ] No `@rendermode` on the component.
- [ ] Renders in Static SSR without exceptions and without JS.
- [ ] Each `EventCallback`/`@onclick`/`@bind` has, in Static SSR, an **event-free alternative** (link, form, `<details>`,
      theme script) or the control is **disabled/hidden** with `IsStaticRendering`. Never a control that looks usable and
      does nothing.
- [ ] The **prerender** markup is the same as the first interactive render (do not degrade by `RendererInfo.IsInteractive`
      unless a script handles it in the meantime).
- [ ] JS only in `OnAfterRenderAsync(firstRender)` or in events with interactivity (never in prerendering), with a
      `.razor.js` module (or the popup support module, `OverlayJsModule`) and released in `DisposeAsync` catching
      `JSDisconnectedException` and `TaskCanceledException`.
- [ ] Nothing that exists only on the server (`HttpContext`, `IHttpContextAccessor`): the library runs in WebAssembly.
- [ ] Shared state in **scoped** services; if it must survive the prerender → interactive step, with
      `PersistentComponentState` and `RenderMode.InteractiveAuto` (Server and WebAssembly).
- [ ] XML documentation (`<remarks>`) with its behavior in Static SSR, a row in the table of this document and in the
      demo's `Compatibilidad.cs` (with its note in both languages).
- [ ] bUnit tests for Static SSR (`UsarStaticSsr()`) and for prerendering (`UsarPrerender()` + `SetAssignedRenderMode`).
- [ ] Demo page **without `@rendermode`**, checked with the selector in the four modes (the HTTP tests walk through them
      on their own); if it has events, one E2E case.
