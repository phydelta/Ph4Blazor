# Migrating from the Phoenix theme HTML (#122)

Guide to moving an application built with the HTML of the Phoenix theme template (v1.23.0, generated with Pug and
Gulp) to Blazor with Ph4Blazor. It explains what is replaced and why. It does not reproduce template code, which is
commercial material from ThemeWagon: it only cites the names of its *mixins*, files and attributes so they can be
located.

The [parity table in `docs/theme.md`](theme.md#parity-with-the-phoenix-theme-template-modules) maps the 80 module
documentation pages of the template (`src/pug/modules/`) to the demo pages. This guide complements it with the reusable
*mixins* (`src/pug/mixins/`), the layouts (`src/pug/layouts/`) and the scripts in `src/js/theme/`. The tests in
`Documentation/MigrationGuideTests` check that the tables cover all of them, that each cited component exists and that
each cited demo route exists.

## 1. What changes

| In the template | In Ph4Blazor |
|---|---|
| Static HTML generated with Pug; the *mixins* repeat markup | Razor components with parameters; the component generates the markup |
| `bootstrap.js` and some 70 initializers that look for `data-*` attributes and mount plugins on the DOM | Behavior in C# ([ADR-003](decisions/ADR-003-javascript-replacement.md)); only minimal JS modules remain (popup positioning, focus, integrations). **`bootstrap.js` and `phoenix.js` are not loaded**: they would touch the DOM that Blazor manages |
| `phoenix.min.css`/`theme.css` and the `vendors/` sheets linked by hand | `<ThemeHead />` from the theme package; each integration brings its own styles |
| `config.js`: settings in `localStorage` applied by a script in `<head>` | `ThemeState`/`ThemeSettings`, without *flash* also in Static SSR ([theme.md](theme.md)) |
| Bootstrap classes and theme utilities written in the markup | The same classes still work in your markup; in the components, the theme's `IStyleProvider` applies them ([styles.md](styles.md)) |

The template CSS classes used by your markup (utilities, `card`, `table`, `badge`…) keep working with Ph4Blazor's
Phoenix theme, which is Bootstrap 5.3 with its own tokens, plus `ph4blazor-compat.css` and the theme's own classes
([ADR-019](decisions/ADR-019-own-phoenix-theme.md)). With the Bootstrap theme, only the part covered by
`ph4blazor-compat.css` is available. The classes the demo uses with each theme are checked by `DemoUtilitiesTests`.

## 2. Steps

1. **Packages.** `Phydelta.Ph4Blazor` and a theme (`Phydelta.Ph4Blazor.Themes.Phoenix` or `.Themes.Bootstrap`); depending
   on what you use, `Phydelta.Ph4Blazor.Icons`, `.Charts` and the `Integrations.*` packages (package table in the
   [README](../README.md#packages)).
2. **Registration** in the server's `Program.cs` (and in the WebAssembly client's, if there is one):
   `AddPh4Blazor(...).AddPhoenixTheme()` and, on the server, `UseThemeCookie(...)` to read the settings during
   prerendering ([theme.md](theme.md#usage)).
3. **`App.razor`.** In `<head>`, use `<ThemeHead />` instead of the template's sheets. Remove `phoenix.js`,
   `bootstrap.js`, `config.js`, Popper and the `vendors/` scripts; keep the Blazor script.
4. **Layout.** The skeleton of `Layout.pug` (side menu, top bar, content, footer) is `Ph4Layout` with a `NavMenu` (menu
   model: sections, links, badges, mega menu). The menu position (vertical, horizontal, combo, dual) and its
   appearance come from `ThemeSettings`, and the user can change them with `SettingsPanel` (demo: `/layout`,
   `/layout/personalizacion`).
5. **Pages.** Each Pug page becomes a component with `@page`. Replace each *mixin* or `data-*` attribute with its
   component (tables below), and keep as plain markup whatever is only layout (grid, utilities, `<section>`).
6. **Render modes.** Choose each page's mode according to what it needs: Static SSR by default, and interactivity only
   where it is needed. The components state what works without interactivity ([render-modes.md](render-modes.md)).
7. **Texts.** The components' internal texts are in English and Spanish ([localization.md](localization.md)).

### `config.js` settings

| Template key | `ThemeSettings` |
|---|---|
| `phoenixTheme` | `ColorScheme` (`ColorScheme.Light`, `ColorScheme.Dark`, `ColorScheme.Auto`) |
| `phoenixIsRTL` | `IsRtl` |
| `phoenixNavbarPosition` | `NavbarPosition` (`NavbarPosition.Vertical`, `NavbarPosition.Horizontal`, `NavbarPosition.Combo`, `NavbarPosition.Dual`) |
| `phoenixNavbarVerticalStyle` | `NavbarVerticalStyle` (`NavbarAppearance.Default`, `NavbarAppearance.Darker`) |
| `phoenixNavbarTopStyle` | `NavbarTopStyle` (`NavbarAppearance.Default`, `NavbarAppearance.Darker`) |
| `phoenixNavbarTopShape` | `NavbarTopShape` (`NavbarTopShape.Default`, `NavbarTopShape.Slim`) |
| `phoenixIsNavbarVerticalCollapsed` | `IsNavbarVerticalCollapsed` |
| `phoenixSupportChat` | — (the template's support chat has not been migrated) |

Settings are saved under the key `ph4blazor-theme` in `localStorage` and in a cookie with the same name. The template's
`theme-control` URL parameters (`?theme-control=true&color-scheme=dark…`) are kept.

## 3. Reusable *mixins*

One row per *mixin* (`carpeta/Mixin`, under `src/pug/mixins/`) or, in the folders that only contain examples from the
template documentation, one row per file (`carpeta/Fichero.pug`). "—" means there is no component: write it as plain
markup, or it is out of scope, depending on the note.

### `authentication/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `authentication/SocialButtons` | `SignInForm`, `SignUpForm` | `Providers` parameter (external provider buttons above the form, with a separator). Demo: `/autenticacion`. |

### `calendar/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `calendar/CalendarEventDetailsModal` | `EventCalendar`, `Modal` | Event details in a `Modal`, opened from the calendar's click event. Demo: `/apps/calendario`. |
| `calendar/CalendarAddEventModal` | `EventCalendar`, `Modal` |  |
| `calendar/CalendarAddEventModalForm` | `FormInput`, `DatePicker` | Plain form inside the `Modal`. |

### `common/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `common/Avatar` | `Avatar`, `AvatarGroup` | Demo: `/componentes/avatares`. |
| `common/AvatarDropdownMenu` | `UserDropdown` |  |
| `common/CardNotification` | `NotificationDropdown` | Each notification is a `NotificationItem`. |
| `common/ComponentCard` | — | Frame for the examples in the template documentation (the demo has its own). |
| `common/ComponentCardLib` | — | Same. |
| `common/CopyNotificationToast` | `ToastHost`, `ToastService` | The "copied" notice is a toast from the service. |
| `common/Footer` | `Ph4Footer` | Goes in the `Footer` parameter of `Ph4Layout`. |
| `common/Checkbox` | `FormCheck` | Demo: `/formularios/casillas`. |
| `common/Logo` | `NavbarTop`, `NavbarVertical`, `AuthLayout` | `Brand`, `HeaderContent` and `Logo` parameters; the Phoenix theme includes its logo. |
| `common/PageHeader` | `PageHeader` | Title, subtitle, breadcrumbs and actions. |
| `common/Rating` | `Rating` | Demo: `/formularios/valoracion`. |
| `common/RevealBtn` | `InputPassword` | Show/hide button included. |
| `common/NavbarStyle` | `SettingsPanel` |  |
| `common/NavbarTopStyle` | `SettingsPanel` |  |
| `common/SettingsPanel` | `SettingsPanel` | Demo: `/layout/personalizacion`. |
| `common/SupportContent` | — | Support chat from the template's demo: not migrated (with the apps, #42). |
| `common/ReceivedSupport` | — | Same. |
| `common/SentSupport` | — | Same. |
| `common/SupportChat` | — | Same. |

### `components/`

Examples from the template's component documentation.

| File | Ph4Blazor | Notes |
|---|---|---|
| `components/Badge.pug` | `Badge` | `Solid`, `Subtle` and `Soft` variants (`Soft` is the badge specific to the Phoenix theme). Demo: `/componentes/insignias`. |
| `components/Button.pug` | `Button`, `ButtonGroup`, `ButtonToolbar`, `CloseButton` | `Solid`, `Outline`, `Subtle` and `Neutral` variants (`Neutral` is the button specific to the Phoenix theme). Demo: `/componentes/botones`. |
| `components/Card.pug` | `Card`, `CardHeader`, `CardBody`, `CardFooter` | Demo: `/componentes/tarjetas`. |
| `components/Carousel.pug` | `Carousel`, `CarouselItem` | Demo: `/componentes/carrusel`. |
| `components/Collapse.pug` | `Collapse` | Demo: `/componentes/collapse`. |
| `components/Dropdown.pug` | `Dropdown`, `DropdownToggle`, `DropdownMenu`, `DropdownItem` | Demo: `/componentes/dropdowns`. |
| `components/ListGroup.pug` | `ListGroup`, `ListGroupItem` | Demo: `/componentes/listas`. |
| `components/OffCanvas.pug` | `Offcanvas` | Demo: `/componentes/offcanvas`. |
| `components/Pagination.pug` | `Pagination` | Demo: `/componentes/paginacion`. |
| `components/Placeholder.pug` | `Placeholder`, `PlaceholderGroup` | Demo: `/componentes/placeholders`. |
| `components/Popovers.pug` | `Popover` | Demo: `/componentes/popovers`. |
| `components/Scrollspy.pug` | `Scrollspy` | Demo: `/componentes/scrollspy`. |
| `components/Spinners.pug` | `Spinner` | Demo: `/componentes/spinners`. |
| `components/Toast.pug` | `Toast`, `ToastContainer`, `ToastHost` | Demo: `/componentes/toasts`. |
| `components/Tooltips.pug` | `Tooltip` | Demo: `/componentes/tooltips`. |

### `core/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `core/Background` | — | Background of a section: plain markup with utilities. On the authentication pages, `AuthLayout` (`BackgroundImage`). |
| `core/Section` | — | Plain `<section>`. |
| `core/ThemeStyle` | `ThemeHead` | Theme sheets, light/dark and RTL. |
| `core/escape` | — | Pug helper function: Razor already encodes the text. |
| `core/cleanText` | — | Pug helper function. |
| `core/getFirstLetter` | `Avatar` | `Avatar` calculates the initials from `Name`. |
| `core/hash` | — | Pug helper function: the components generate the identifiers. |
| `core/NavLinkTitle` | `NavMenuItem` | Title of a menu link. |
| `core/FlatArray` | — | Pug helper function. |
| `core/componentCode` | — | Shows the code of the examples in the template documentation. |

### `forms/`

| File | Ph4Blazor | Notes |
|---|---|---|
| `forms/basic/FormsLayout.pug` | `FormField`, `FormInput`, `FormSelect` | Form layouts with the Bootstrap grid: plain markup around the controls. Demo: `/formularios/disposicion`. |

### `icons/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `icons/IconExampleCard` | `Icon` | Feather as SVG and Font Awesome as a web font. Demo: `/iconos`. |
| `icons/IconExampleWithIndicatorCard` | `Icon`, `Indicator` |  |
| `icons/IconListHeader` | — | Header of the template's icons page. |
| `icons/IconCard` | `Icon` |  |
| `icons/IconSearchFallback` | — | Icons page of the template. |

### `layouts/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `layouts/LayoutContent` | `Ph4Layout` | Content with the menus according to `NavbarPosition`. Demo: `/layout`. |
| `layouts/LayoutContentProd` | `Ph4Layout` |  |

### `navbars/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `navbars/LinkLooper` | `NavMenu`, `NavMenuItem` | Menus are described with the model, not by repeating markup. |
| `navbars/NewTopNav` | `NavbarTop` |  |
| `navbars/NavbarSearch` | `SearchBox` | `Search` parameter of `NavbarTop`. Demo: `/buscar`. |
| `navbars/NavSearch` | `SearchBox` |  |
| `navbars/NavbarBrand` | `NavbarTop` | `Brand` and `BrandHref` parameters. |
| `navbars/NavbarToggleIcon` | `NavbarToggler` |  |
| `navbars/NavbarIcons` | `NavbarIcons` | `End` parameter of `NavbarTop`. |
| `navbars/NavbarIconsSlim` | `NavbarIcons` |  |
| `navbars/NavbarLogo` | `NavbarTop` | `Brand` parameter. |
| `navbars/NavbarLogoSlim` | `NavbarTop` |  |
| `navbars/ProfileDropdown` | `UserDropdown` |  |
| `navbars/NineDotsMenuItem` | `AppLauncherItem` |  |
| `navbars/NineDotsDropdown` | `AppLauncher` |  |
| `navbars/navbarTopMenus` | `NavbarTopMenu`, `NavMenu` | Horizontal menu from the same model as the vertical one. |
| `navbars/TopNavItem` | `NavMenuItem` |  |
| `navbars/TopNavLooper` | `NavbarTopMenu` |  |
| `navbars/TopNavDropdownItem` | `NavMenuItem` |  |
| `navbars/TopNavDropdownLink` | `NavMenuItem` |  |
| `navbars/DropdownIcon` | `NavMenuItem` | `Icon` property. |
| `navbars/TopNavMegaMenu` | `NavMenuSection`, `NavMenuItem` | `MegaMenu` property. |
| `navbars/TopNavMegaMenuItemsLooper` | `NavbarTopMenu` |  |
| `navbars/TopNavMegaMenuItems` | `NavbarTopMenu` |  |
| `navbars/NavbarBottom` | — | Bottom bar of the app example pages: plain markup. |
| `navbars/NavbarCombo` | `Ph4Layout` | `NavbarPosition.Combo`. |
| `navbars/NavbarComboSlim` | `Ph4Layout` | `NavbarPosition.Combo` with `NavbarTopShape.Slim`. |
| `navbars/Navbar` | — | Bar of the template's showcase page. |
| `navbars/NavbarStandard` | — | Bar of the *landing* pages: plain Bootstrap markup. |
| `navbars/NavbarTop` | `NavbarTop` | `NavbarPosition.Horizontal`. Demo: `/layout/barra-superior`. |
| `navbars/NavbarTopSlim` | `NavbarTop` | `Shape` parameter (`NavbarTopShape.Slim`). |
| `navbars/DualNav` | `Ph4Layout` | `NavbarPosition.Dual`. |
| `navbars/LinkTopParent` | `NavMenuItem` |  |
| `navbars/PageLooper` | `NavbarVertical` |  |
| `navbars/Looper` | `NavbarVertical` |  |
| `navbars/NavbarVertical` | `NavbarVertical` | Collapsible, with a normal or darker appearance (`ThemeSettings.NavbarVerticalStyle`: `NavbarAppearance.Darker`). |
| `navbars/NotificationItems` | `NotificationItem` |  |
| `navbars/NotificationDropdown` | `NotificationDropdown` |  |
| `navbars/SearchTotalResult` | `SearchBox` | Grouped results are `SearchResultGroup`. |
| `navbars/SearchResultTitle` | `SearchResultGroup` |  |
| `navbars/SearchedItems` | `SearchBox` |  |
| `navbars/SearchSuggestion` | `SearchBox` |  |
| `navbars/SuggestedFilter` | `SearchBox` |  |
| `navbars/Search` | `SearchBox`, `CommandPalette` | To search commands with the keyboard, `CommandPalette` (demo: `/componentes/paleta-de-ordenes`). |
| `navbars/ToggleThemeBtn` | `ThemeToggle` | `InputColorScheme` as well (light/dark/automatic). |
| `navbars/ToggleThemeBtnSlim` | `ThemeToggle` |  |
| `navbars/TopNav` | `NavbarTop` |  |
| `navbars/TopNavSlim` | `NavbarTop` |  |

### `tables/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `tables/TableOverview` | `Table` | Demo: `/tablas/basicas`. |
| `tables/TableVariants` | `Table` | Colored rows and cells with `IStyleProvider.TableVariant`. |
| `tables/Table` | `Table`, `DataTable` | With sorting, search or paging, use `DataTable` ([tables.md](tables.md)). |
| `tables/TableActive` | `Table` | `IStyleProvider.TableActive`. |

### `utilities/`

Examples from the template's utilities documentation. There are no components: they are CSS classes, and they still work
in your markup. Demo: `/utilidades`.

| File | Ph4Blazor | Notes |
|---|---|---|
| `utilities/Backgrounds.pug` | — | Background and gradient classes. |
| `utilities/Borders.pug` | — | Border classes. |
| `utilities/Clearfix.pug` | — | `clearfix`. |
| `utilities/ColoredLinks.pug` | — | `link-*`. |
| `utilities/Colors.pug` | — | Text color classes. |
| `utilities/Display.pug` | — | `d-*`. |
| `utilities/Embed.pug` | — | `ratio`. |
| `utilities/Flex.pug` | — | Flexbox classes. |
| `utilities/Float.pug` | — | `float-*`. |
| `utilities/Grid.pug` | — | Bootstrap grid. |
| `utilities/Interactions.pug` | — | `user-select-*`, `pe-*`. |
| `utilities/Opacity.pug` | — | `opacity-*`. |
| `utilities/Overflow.pug` | — | `overflow-*`. |
| `utilities/Position.pug` | — | `position-*`. |
| `utilities/Shadows.pug` | — | `shadow-*`. |
| `utilities/Sizing.pug` | — | `w-*`, `h-*`. |
| `utilities/Spacing.pug` | — | Margins, padding and `gap`. |
| `utilities/Stacks.pug` | — | `vstack`, `hstack`. |
| `utilities/StretchedLink.pug` | — | `stretched-link`. |
| `utilities/Text.pug` | — | Text classes. |
| `utilities/TextTrunCation.pug` | — | `text-truncate`. |
| `utilities/Typography.pug` | — | Typography classes. |
| `utilities/VerticalAlign.pug` | — | `align-*`. |
| `utilities/Visibility.pug` | — | `visible`, `invisible`. |

### `widgets/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `widgets/ECommerce` | `Card`, `StatCard` | Widgets are composed from cards, charts and tables. Demo: `/componentes/widgets`. |
| `widgets/Forms` | `Card`, `FormInput` |  |
| `widgets/Others` | `Card`, `Timeline` |  |
| `widgets/Stats` | `StatCard` | `Card` and `Inline` layouts. |
| `widgets/Tables` | `Card`, `DataTable` |  |
| `widgets/Users` | `Card`, `Avatar` |  |
| `widgets/WidgetNavbar` | — | Navigation of the template's widgets page. |
| `widgets/WidgetSectionTitle` | `SectionTitle` |  |

### `wizard/`

| *Mixin* | Ph4Blazor | Notes |
|---|---|---|
| `wizard/WizardContent` | `Wizard`, `WizardStep` | Validates each step with `EditForm`. Demo: `/formularios/asistente`. |
| `wizard/ErrorModalContent` | `Wizard` | Each step's errors are shown in the step itself. |
| `wizard/AccountForm` | `WizardStep` | Example forms from the template: each one is a `WizardStep`. |
| `wizard/PersonalForm` | `WizardStep` |  |
| `wizard/BillingForm` | `WizardStep` |  |
| `wizard/WizardHeader` | `Wizard` | The step header is generated by `Wizard`. |
| `wizard/FormWizardHeader` | `Wizard` |  |
| `wizard/WizardPager` | `Wizard` | Previous, Next and Finish buttons (`PreviousText`, `NextText`, `FinishText`). |
| `wizard/WizardVerticalHeader` | `Wizard` | `Vertical` parameter. |

### Example app, *landing* and showcase pages

The *mixins* in `chat/`, `crm/`, `e-commerce/`, `email/`, `events/`, `file-manager/`, `gallery/`, `gantt-chart/`,
`kanban/`, `landing/`, `project-management/`, `showcase/`, `social/`, `stock/` and `travel-agency/` build the example
pages of the template. Ph4Blazor does not turn them into components: those screens are written with the components
above (`Card`, `DataTable`, `StatCard`, `EChart`, `Tabs`, `Offcanvas`, `Wizard`, `SortableList`…). The exceptions are the
apps of #42, which do have a component in the core: `Kanban` (demo: `/apps/kanban`), `Chat` with its parts and
`EmojiPicker` (`/apps/chat`), `EmailList`/`EmailView` (`/apps/correo`) and `FileManager` (`/apps/archivos`). The
template dashboards (`index.pug`, `dashboard/crm.pug` and `dashboard/project-management.pug`) have their equivalent in
the demo, built only with those components and without page style sheets (#39): `/dashboards/comercio`,
`/dashboards/crm` and `/dashboards/proyectos`. The travel agency and stock dashboards have not been ported. The Gantt
chart is `GanttChart`, in the optional package `Phydelta.Ph4Blazor.Integrations.Gantt`
([ADR-020](decisions/ADR-020-gantt-chart.md), #152; demo page `/apps/gantt`).

## 4. Layouts (`src/pug/layouts/`)

| File | Ph4Blazor | Notes |
|---|---|---|
| `Layout.pug` | `Ph4Layout` | Skeleton of the pages with a menu. |
| `LayoutTheme.pug` | `ThemeHead`, `Ph4Layout` |  |
| `LayoutComponent.pug` | — | Pages from the template documentation. |
| `LayoutSimpleAuth.pug` | `AuthLayout` | `AuthLayoutVariant.Simple`. Demo: `/autenticacion/simple/login`. |
| `LayoutCardAuth.pug` | `AuthLayout` | `AuthLayoutVariant.Card`. Demo: `/autenticacion/tarjeta/login`. |
| `LayoutSplitAuth.pug` | `AuthLayout` | `AuthLayoutVariant.Split`. Demo: `/autenticacion/dividido/login`. |
| `LayoutEcommerce.pug` | — | Example page from the template (shop). The commerce dashboard is `/dashboards/comercio` (#39). |
| `LayoutEmail.pug` | `EmailList`, `EmailView` | Demo: `/apps/correo`. |
| `LayoutFileManager.pug` | `FileManager` | Demo: `/apps/archivos`. |
| `LayoutFlight.pug` | — | Example page from the template. |
| `LayoutHotel.pug` | — | Example page from the template. |
| `LayoutTrip.pug` | — | Example page from the template. |
| `LayoutShowcase.pug` | — | Showcase page of the template. |

The authentication pages have their forms (`SignInForm`, `SignUpForm`, `ForgotPasswordForm`, `ResetPasswordForm`,
`TwoFactorForm`, `LockScreenForm`, `SignOutForm`), and the error pages use `ErrorPage` (demo: `/errores/404`).

## 5. Scripts and `data-*` attributes (`src/js/theme/`)

One row per script, or per folder when the script is split across several files.

| Script | Ph4Blazor | Notes |
|---|---|---|
| `2fa-verification.js` | `TwoFactorForm` |  |
| `advance-ajax-table.js` | `DataTable` | `ItemsProvider` for remote data. |
| `anchor.js` | `TableOfContents` | No automatic anchors: the index links the headings. Demo: `/componentes/indice-de-contenidos`. |
| `bigPicture.js` | `Lightbox` | Demo: `/componentes/lightbox`. |
| `bulk-select.js` | `DataTable` | `Selectable` and `BulkActions`. Demo: `/tablas/seleccion-multiple`. |
| `calendar/` | `EventCalendar` | Demo: `/apps/calendario`. |
| `charts/` | `EChart` | ECharts with the light/dark theme; Chart.js has not been migrated. Demo: `/graficos`. |
| `chat.js` | `Chat`, `ChatComposer`, `EmojiPicker` | Demo: `/apps/chat`. |
| `choices.js` | `Select`, `MultiSelect` | Demo: `/formularios/select-avanzado`. |
| `collapse-all.js` | `Accordion`, `Collapse` | Opening or closing everything is state in C#. |
| `copyLink.js` | — | No component: write your own interop with `navigator.clipboard` (in the demo, `BotonCopiar`). |
| `countUp.js` | `CountUp` | Demo: `/componentes/efectos`. |
| `create-board.js` | `Wizard` | Wizard for creating a board in the Kanban app; the board itself is `Kanban` (`/apps/kanban`). |
| `detector.js` | — | Removed: it added classes depending on the browser. |
| `dropdown-on-hover.js` | `NavbarTop`, `NavbarTopMenu`, `Dropdown` | `OpenOnHover` parameter on all three. |
| `dropzone.js` | `FileDropZone` | Demo: `/formularios/subida-de-ficheros`. |
| `faq-tab.js` | `Tabs` |  |
| `featherIcons.js` | `Icon` | SVG generated on the server, no JS. |
| `file-manager/` | `FileManager` | Demo: `/apps/archivos`. |
| `flatpickr.js` | `DatePicker`, `DateRangePicker`, `FormDate` | Demo: `/formularios/selector-de-fechas`. |
| `flight-map.js` | `LeafletMap` | Mapbox has not been migrated (it needs a key and a license). Demo: `/mapas`. |
| `form-validation.js` | `FormValidationMessage`, `FormValidationSummary` | `EditForm` validation ([forms.md](forms.md)). Demo: `/formularios/validacion`. |
| `fullcalendar.js` | `EventCalendar` |  |
| `ganttchart/` | `GanttChart` | Optional package `Phydelta.Ph4Blazor.Integrations.Gantt`, with DHTMLX Gantt Community Edition 10 (MIT) instead of the template's version 9 ([ADR-020](decisions/ADR-020-gantt-chart.md), #152). |
| `glightbox.js` | `Lightbox` |  |
| `googleMap.js` | `LeafletMap` | Google Maps has not been migrated (it needs a key). Demo: `/mapas`. |
| `icons.js` | `Icon` | Demo: `/iconos`. |
| `isotope.js` | — | Filter in C# and lay out with the CSS grid. |
| `kanban.js` | `SortableList` | Drag and drop between lists; the full board is `Kanban` (`/apps/kanban`). Demo: `/componentes/sortable`. |
| `leaflet.js` | `LeafletMap` | Demo: `/mapas`. |
| `list.js` | `DataTable` | Sorting, search, filter and paging. Demo: `/tablas/avanzadas`. |
| `lottie.js` | — | Removed. |
| `mapbox-cluster.js` | `LeafletMap` | Marker clusters with Leaflet. |
| `mapbox.js` | `LeafletMap` |  |
| `modal.js` | `Modal`, `ModalService` | Demo: `/componentes/modales`. |
| `navbar-combo.js` | `Ph4Layout` |  |
| `navbar-shadow-on-scroll.js` | `NavbarTop` | `ScrollEffect` parameter. |
| `navbar-soft-on-scroll.js` | `NavbarTop` | `ScrollEffect` parameter. |
| `navbar-vertical.js` | `NavbarVertical` |  |
| `node.js` | — | Internal utilities of the template. |
| `nouislider.js` | `RangeSlider` | Demo: `/formularios/deslizador`. |
| `password-toggle.js` | `InputPassword` |  |
| `phoenix-offcanvas.js` | `Offcanvas` |  |
| `picmo.js` | — | Emoji picker: out of scope (operating systems already include one). |
| `play-on-hover.js` | — | Removed. |
| `popover.js` | `Popover` |  |
| `price-tier-form.js` | — | Example page from the template. |
| `product-details.js` | `Carousel`, `InputQuantity` | Example page from the template. |
| `quantity.js` | `InputQuantity` |  |
| `randomColor.js` | — | Removed. |
| `rater.js` | `Rating` |  |
| `responsiveNavItems.js` | `NavbarTop` | `ShowMore` and `MoreText` parameters. |
| `revenue-map.js` | `EChart` | ECharts choropleth map. Demo: `/graficos/mapas`. |
| `search.js` | `SearchBox` |  |
| `showcase-parallax.js` | — | Showcase page of the template. |
| `simplabar.js` | — | Removed: scrollbars are done with CSS. |
| `sortable.js` | `SortableList`, `SortableHandle` |  |
| `stop-propagation.js` | — | Blazor's `@onclick:stopPropagation`. |
| `support-chat.js` | — | The template's support chat: not migrated. |
| `swiper.js` | `Carousel` | Swiper is replaced by `Carousel` ([ADR-006](decisions/ADR-006-carousels-and-galleries.md)). |
| `theme-control.js` | `ThemeState`, `ThemeToggle`, `SettingsPanel` |  |
| `tinymce.js` | `TinyMceEditor` | Demo: `/formularios/editor`. |
| `toast.js` | `Toast`, `ToastService` |  |
| `todoOffCanvas.js` | `Offcanvas` |  |
| `tooltip.js` | `Tooltip` |  |
| `treeview.js` | `TreeView` | Demo: `/componentes/arbol`. |
| `typed.js` | `TypedText` | Demo: `/componentes/efectos`. |
| `wizard.js` | `Wizard` | Demo: `/formularios/asistente`. |

Outside `src/js/theme/`: `config.js` becomes `ThemeSettings` (section 2), `phoenix.js` and `utils.js` disappear (the
startup code of the scripts above and their utilities), and `src/js/pages/` and `src/js/data/` belong to the example
pages.
