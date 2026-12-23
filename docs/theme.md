# Theme and layout (`ThemeState`)

Color scheme, direction and menu layout, with persistence and no *flash* (issue #9, ADR-002 and ADR-003).
Everything lives in the core, in the root namespace `Phydelta.Ph4Blazor` (up to 1.x, `Phydelta.Ph4Blazor.Theming`).

## Usage

```csharp
// Server (Program.cs)
builder.Services.AddHttpContextAccessor();
builder.Services.AddPh4Blazor(o => o.DefaultTheme = ThemeSettings.Default with { ColorScheme = ColorScheme.Auto })
    .UseThemeCookie((sp, nombre) => sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.Request.Cookies[nombre]);

// WebAssembly client (Program.cs): same options, without UseThemeCookie.
builder.Services.AddPh4Blazor(o => o.DefaultTheme = ThemeSettings.Default with { ColorScheme = ColorScheme.Auto });
```

```razor
@* App.razor, in the <head>: the <ThemeHead /> of the theme package includes <ThemeInitScript /> before its sheets.
   Without a theme package, put <ThemeInitScript /> by hand before the style sheets. *@
<ThemeHead />

@* In any page or layout, with or without interactivity *@
<ThemeToggle />
<InputColorScheme />
```

```csharp
@inject ThemeState Theme
await Theme.UpdateAsync(s => s with { IsRtl = true });

[CascadingParameter] public ThemeSettings? Settings { get; set; }   // cascading value from DI
```

## Parts

| Part | What it does |
|---|---|
| `ThemeSettings` | Immutable record: `ColorScheme` (Light/Dark/Auto), `IsRtl`, `NavbarPosition` (Vertical/Horizontal/Combo/Dual), `NavbarVerticalStyle` and `NavbarTopStyle` (Default/Darker), `NavbarTopShape` (Default/Slim), `IsNavbarVerticalCollapsed`. Defaults: light, LTR, uncollapsed vertical menu; configurable in `Ph4BlazorOptions.DefaultTheme`. |
| `ThemeState` | Scoped service with the `Changed` event, `SetAsync`/`UpdateAsync`/`SetColorSchemeAsync`/`ToggleColorSchemeAsync`/`ResetAsync`, `EffectiveColorScheme`/`IsDark`/`SystemPrefersDark` and `InitializeAsync` (syncs with the browser). |
| `CascadingValueSource<ThemeSettings>` | Registered by `AddPh4Blazor()`: `[CascadingParameter] ThemeSettings` in any render mode. |
| `IThemeSettingsSource` | Saved settings that the server reads during prerendering. `UseThemeCookie(...)` registers `CookieThemeSettingsSource`. |
| `ThemeSettingsSerializer` | `clave=valor&…` format shared by `localStorage`, cookie, script and query string (no JSON: trimming/AOT). |
| `ThemeInitScript` | Inline script that applies the theme to `<html>` before the first paint. `Nonce` parameter for CSP (recommended policy in [csp.md](csp.md)). |
| `ThemeToggle` | Light/dark `<button role="switch" aria-checked>` (checked = dark), parameters `Label`, `LightContent`, `DarkContent`. |
| `InputColorScheme` | `role="radiogroup"` Light/Dark/Automatic. Bound to `ThemeState` or controlled with `@bind-Value`. |

New `IStyleProvider` classes: `FormCheck(inline)`, `FormCheckInput()`, `FormCheckLabel()`, `ThemeToggle()`
(`theme-control-toggle`) and `ThemeToggleButton()` (`theme-control-toggle-label border-0`).

## Persistence

- Key `ph4blazor-theme` (configurable in `Ph4BlazorOptions.ThemeStorageKey`) in **`localStorage`** (the source of
  truth in the browser) and in a **cookie** with the same name (`path=/`, one year, `SameSite=Lax`, `Secure` over
  HTTPS) so the server can read it.
- Value: `color-scheme=dark&rtl=false&navigation-type=vertical&vertical-navbar-appearance=default&horizontal-navbar-shape=default&horizontal-navbar-appearance=default&navbar-vertical-collapsed=false`,
  with the same keys and values as the `theme-control` URL parameters (below), plus `rtl`.
- Query string: `?theme-control=true&color-scheme=dark&navigation-type=combo…` resets the values to the defaults,
  applies the ones given and saves them. After the first explicit change it is removed from the URL
  (`history.replaceState`).

### Reading the cookie on the server

The core only references `Microsoft.AspNetCore.Components.Web` (which is also used in WebAssembly), so it cannot touch
`HttpContext`, and Blazor has no `[SupplyParameterFromCookie]`. That is why the `IThemeSettingsSource` abstraction is
in the core and **the application provides access to the request** with one line in the server's `Program.cs`
(`UseThemeCookie`). A `Phydelta.Ph4Blazor.Server` package was discarded because it would be a whole package (with a
`FrameworkReference` to ASP.NET Core) for a lambda; if more server-only pieces appear, they can be extracted there
without changing the core API. Since `ThemeState` is scoped, in Static SSR and during prerendering the lambda runs
within the request; in a Server circuit or in WebAssembly the state arrives from the prerender through
`PersistentComponentState` and does not depend on `HttpContext`.

## Priority order for the initial value of `ThemeState`

1. Persisted state from the prerender (`PersistentComponentState`, when Server or WebAssembly starts).
2. The `theme-control` query string.
3. `IThemeSettingsSource` (cookie, server only).
4. `Ph4BlazorOptions.DefaultTheme`.

Once interactive, `InitializeAsync` (called by `ThemeToggle` and `InputColorScheme` in their first
`OnAfterRenderAsync`) reads `localStorage` and `prefers-color-scheme` and listens for their changes: another tab
(`storage`), the system (`matchMedia`) and changes made without interactivity in the same tab.

## No *flash*

- **Reload (any mode, including Static SSR):** `<ThemeInitScript />` is a synchronous inline script in the `<head>`:
  it runs before the parser creates `<body>`, so `data-bs-theme`, `dir`, `data-navigation-type`,
  `data-navbar-horizontal-shape` and `navbar-vertical-collapsed` are already on `<html>` when the page is first
  painted. It reads `localStorage` (or the cookie) without waiting for Blazor or the network.
- **Auto:** the same script resolves `prefers-color-scheme` with `matchMedia` before painting and follows the live
  `change` event.
- **Enhanced navigation:** Blazor syncs the DOM with the server's HTML and can remove the attributes on `<html>`. A
  `MutationObserver` on those attributes restores them; its callbacks are microtasks, which run before the next paint.
- **RTL sheet:** the `<link>` elements with `data-p4b-href-ltr` and `data-p4b-href-rtl` (emitted by `<ThemeHead />`,
  `ThemeInitScript.LtrHrefAttribute`/`RtlHrefAttribute`) follow `dir`. The server already picks the sheet from the
  cookie; if it does not match `localStorage`, another `MutationObserver` on `<head>` corrects the `href` when the
  parser creates the `<link>` (before painting). On the fly, the new sheet is loaded next to the old one, the old one
  is removed when the new one loads, and `dir` changes at that moment: there is never a paint without styles or with
  a `dir` and sheet that do not match. That observer also corrects the `href` if enhanced navigation puts it back to
  the server's value.
- **Components:** the server reads the cookie, so `ThemeToggle` and `InputColorScheme` are prerendered in their
  current state (except `Auto`, whose effective scheme the server does not know: the script corrects `aria-checked`
  and the icon when the DOM loads and after each enhanced navigation).
- **Without interactivity:** `ThemeToggle` and `InputColorScheme` (bound to `ThemeState`) carry `data-p4b-*` and the
  script handles them through event delegation; the controlled mode of `InputColorScheme` requires interactivity.

Verified in the demo (`/tema`) with headless Chromium: reload in dark and in Auto with the system in dark
(`data-bs-theme="dark"` already when `<body>` is created), enhanced navigation back and forth, the toggle in Static
SSR, live Auto and `theme-control`. With the Phoenix theme's `<ThemeHead />` (#8): RTL on reload (`dir="rtl"` and
`phoenix.rtl.min.css` already when `<body>` is created, also with the cookie out of sync with `localStorage`), switch
to RTL and back on the fly (`dir` changes only once, with the new sheet already loaded), and enhanced navigation in RTL.

## Switching theme (`Themes.*` packages)

The look comes from an interchangeable theme package (ADR-001). Switching theme means changing **three lines**; no
component changes:

| | Phoenix (`Phydelta.Ph4Blazor.Themes.Phoenix`) | Bootstrap (`Phydelta.Ph4Blazor.Themes.Bootstrap`) |
|---|---|---|
| Registration (server and WebAssembly client) | `.AddPhoenixTheme(o => …)` | `.AddBootstrapTheme(o => …)` |
| `_Imports.razor` | `@using Phydelta.Ph4Blazor.Themes.Phoenix` | `@using Phydelta.Ph4Blazor.Themes.Bootstrap` |
| `<head>` of `App.razor` | `<ThemeHead />` | `<ThemeHead />` |
| CSS | `phoenix[.rtl].min.css` (Bootstrap 5.3 with the theme tokens + `ph4blazor-compat` + the theme's own classes, ADR-019) + Nunito Sans | `bootstrap[.rtl].min.css` 5.3, unmodified + `ph4blazor-compat.css`; system font |
| `IStyleProvider` | `PhoenixStyleProvider` (`btn-phoenix-*`, `alert-subtle-*`, solid `alert-*`…) | `Bootstrap5StyleProvider` from the core |
| Options | `Font`, `Minified` | `Minified`, `IncludeCompat` |

Both `ThemeHead` components emit the same things in the same order (`meta color-scheme` → `<ThemeInitScript />` → sheets
with `data-p4b-href-ltr`/`-rtl`), so light/dark, Auto and RTL without *flash* work the same way. `AddXxxTheme()`
**replaces** the registered provider: if both are called, the last one wins. The Ph4Blazor extensions that the default
provider emits (`btn-subtle-*`, `p4b-badge-soft-*`, `p4b-alert-neutral-*`, `p4b-nav-segmented`, `p4b-offcanvas*`,
`theme-control-toggle`…) and the `Color` utilities that Bootstrap does not have (`text-body-highlight`,
`bg-body-quaternary`…) are covered by `ph4blazor-compat.css`; details in the
[package README](../src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md).

### CSS variables

Each theme declares its variables with its own prefix: the Bootstrap theme uses Bootstrap's `--bs-*`; the Phoenix theme
compiles Bootstrap with the `phoenix-` prefix, so its variables are `--phoenix-*` (`--phoenix-primary`,
`--phoenix-border-color`…). So that CSS that does not belong to a theme works with both without naming either, there
is a **variable bridge** (ADR-014):

- The Phoenix theme declares `--p4b-theme-*` variables from its own (`--p4b-theme-primary:
  var(--phoenix-primary)`…) in a block at the top of its `ph4blazor.css`, in `:root` and in each `[data-bs-theme]`, so
  they follow the light/dark mode, including in a container with its own `data-bs-theme`.
- Outside the theme (`Charts`, `Integrations.*`, the demo and your CSS) `var(--p4b-theme-x, var(--bs-x))` is always
  used: with the Phoenix theme the bridge variable wins; with the Bootstrap theme it is not defined and the Bootstrap
  one is used. For example, `color: var(--p4b-theme-primary, var(--bs-primary))`.
- A `--phoenix-*` variable is never read outside the Phoenix theme (`ci/comprobar-marca.sh` checks this).
- **If a new variable is used outside the theme**, it must be added to the bridge (`--p4b-theme-x: var(--phoenix-x);`
  in the block of the Phoenix theme's `ph4blazor.css`); otherwise, with that theme, the `--bs-x` fallback will always be
  used, which the Phoenix theme does not define with its values. If the variable has no Bootstrap equivalent, use the
  closest `--bs-*` as the fallback, or a value (`var(--p4b-theme-primary-dark, var(--bs-primary-text-emphasis))`).

A new theme that does not use the `bs-` prefix would do the same: declare the `--p4b-theme-*` variables from its own
variables.

### Choosing the theme at runtime (the demo)

A normal application uses a single theme. The demo carries both to compare them, with a switch that **lives in the
demo** (`samples/Phydelta.Ph4Blazor.Demo.Client/Temas`), not in the packages:

- **Configuration:** `"Demo": { "Theme": "Phoenix" | "Bootstrap" }` in the server's `appsettings.json`, or the
  environment variable `Demo__Theme=Bootstrap` (e.g. in `docker-compose.yml`). The default is the Phoenix theme.
- **On the fly:** the selector in the header (and the one on `/tema`) is a link to
  `GET /demo/tema/{Phoenix|Bootstrap}?volver=…`, which saves the cookie `p4b-demo-theme`, redirects to the page and
  **reloads it entirely** (`data-enhance-nav="false"`). `/demo/tema/config` deletes the cookie and returns to the
  configured theme. It works the same in Static SSR, Server and WebAssembly because it does not need interactivity.
- **How it is applied:** `DemoThemeSelection` (scoped) resolves the theme: on the server, cookie first and then
  configuration (`CookieDemoThemeSource`); it persists it during prerendering (`PersistentComponentState`,
  `InteractiveAuto`), and the WebAssembly client or the Server circuit takes it from there, like `ThemeState`.
  `App.razor` renders the `ThemeHead` of the selected theme, and `DemoStyleProvider` (registered **scoped** instead of
  the singleton from `UseStyleProvider`, because it depends on the user) delegates to `PhoenixStyleProvider` or
  `Bootstrap5StyleProvider`. `AddDemoThemes()` does the registration, the same in the server's and the client's
  `Program.cs`.
- Why it reloads: the sheets in `<head>` change (which enhanced navigation does not reliably replace), and so does the
  provider already instantiated in WebAssembly or in the circuit; reloading redoes everything consistently.

## Parity with the Phoenix theme template (`modules/`)

Mapping of the 80 module documentation pages of the Phoenix v1.23.0 theme template (`src/pug/modules/`, in the history
of `vendor/phoenix-v1.23.0/`) to the demo pages (#38). The test `Documentation/ParityWithModulesTests` checks that the
table has all 80 and that each route exists in the demo. The template's mixins, layouts and scripts are covered in the
[migration guide](migrating-from-phoenix.md).

| Template page | Demo page | Notes |
|---|---|---|
| `components/accordion` | `/componentes/acordeon` |  |
| `components/alerts` | `/componentes/alertas` |  |
| `components/avatar` | `/componentes/avatares` |  |
| `components/badge` | `/componentes/insignias` |  |
| `components/breadcrumb` | `/componentes/migas` |  |
| `components/button` | `/componentes/botones` |  |
| `components/calendar` | `/apps/calendario` | `EventCalendar` (FullCalendar). |
| `components/card` | `/componentes/tarjetas` |  |
| `components/carousel/bootstrap` | `/componentes/carrusel` |  |
| `components/carousel/swiper` | `/componentes/carrusel` | Swiper replaced by the native `Carousel` (ADR-006). |
| `components/chat-widget` | `/apps/chat` | `Chat` and its parts (#42). |
| `components/collapse` | `/componentes/collapse` |  |
| `components/dhtmlx-gantt` | — | Not migrated: assessment in ADR-020 (#42). |
| `components/dropdown` | `/componentes/dropdowns` |  |
| `components/list-group` | `/componentes/listas` |  |
| `components/modal` | `/componentes/modales` |  |
| `components/navs-and-tabs/navbar` | `/layout` | And `/layout/barra-superior`. |
| `components/navs-and-tabs/navs` | `/componentes/navs-y-tabs` |  |
| `components/navs-and-tabs/tabs` | `/componentes/navs-y-tabs` |  |
| `components/offcanvas` | `/componentes/offcanvas` |  |
| `components/pagination` | `/componentes/paginacion` |  |
| `components/placeholder` | `/componentes/placeholders` |  |
| `components/popovers` | `/componentes/popovers` |  |
| `components/progress-bar` | `/componentes/progreso` |  |
| `components/scrollspy` | `/componentes/scrollspy` |  |
| `components/sortable` | `/componentes/sortable` |  |
| `components/spinners` | `/componentes/spinners` |  |
| `components/toast` | `/componentes/toasts` |  |
| `components/tooltips` | `/componentes/tooltips` |  |
| `components/typed-text` | `/componentes/efectos` | `TypedText` (and `CountUp`). |
| `echarts/how-to-use` | `/graficos` |  |
| `echarts/bar-charts` | `/graficos/barras` |  |
| `echarts/candlestick-charts` | `/graficos/velas` |  |
| `echarts/gauge-chart` | `/graficos/indicadores` |  |
| `echarts/geo-map` | `/graficos/mapas` |  |
| `echarts/heatmap-charts` | `/graficos/mapas-de-calor` |  |
| `echarts/line-charts` | `/graficos/lineas` |  |
| `echarts/pie-charts` | `/graficos/tartas` |  |
| `echarts/radar-charts` | `/graficos/radar` |  |
| `echarts/scatter-charts` | `/graficos/dispersion` |  |
| `forms/basic/form-control` | `/formularios/controles` |  |
| `forms/basic/select` | `/formularios/controles` | `FormSelect`; the advanced one is at `/formularios/select-avanzado`. |
| `forms/basic/checks` | `/formularios/casillas` |  |
| `forms/basic/range` | `/formularios/controles` | `FormRange`. |
| `forms/basic/input-group` | `/formularios/grupos-de-entrada` |  |
| `forms/basic/floating-labels` | `/formularios/etiquetas-flotantes` |  |
| `forms/basic/layout` | `/formularios/disposicion` |  |
| `forms/advance/advance-select` | `/formularios/select-avanzado` |  |
| `forms/advance/date-picker` | `/formularios/selector-de-fechas` |  |
| `forms/advance/editor` | `/formularios/editor` |  |
| `forms/advance/emoji-button` | — | Out of scope: operating systems already provide their emoji picker (<kbd>Win</kbd>+<kbd>.</kbd>, <kbd>Ctrl</kbd>+<kbd>Cmd</kbd>+<kbd>Space</kbd>). |
| `forms/advance/file-uploader` | `/formularios/subida-de-ficheros` |  |
| `forms/advance/range` | `/formularios/deslizador` |  |
| `forms/advance/rating` | `/formularios/valoracion` |  |
| `forms/validation` | `/formularios/validacion` |  |
| `forms/wizard` | `/formularios/asistente` |  |
| `icons/feather` | `/iconos` |  |
| `icons/font-awesome` | `/iconos` |  |
| `icons/unicons` | `/iconos` |  |
| `tables/basic-tables` | `/tablas/basicas` |  |
| `tables/advance-tables` | `/tablas/avanzadas` | And `/tablas/quickgrid`. |
| `tables/bulk-select` | `/tablas/seleccion-multiple` |  |
| `utilities/background` | `/utilidades` | A single page with a section per group. |
| `utilities/borders` | `/utilidades` |  |
| `utilities/colors` | `/utilidades` |  |
| `utilities/display` | `/utilidades` |  |
| `utilities/flex` | `/utilidades` |  |
| `utilities/float` | `/utilidades` |  |
| `utilities/grid` | `/utilidades` |  |
| `utilities/interactions` | `/utilidades` |  |
| `utilities/opacity` | `/utilidades` |  |
| `utilities/overflow` | `/utilidades` |  |
| `utilities/position` | `/utilidades` |  |
| `utilities/shadows` | `/utilidades` |  |
| `utilities/sizing` | `/utilidades` |  |
| `utilities/spacing` | `/utilidades` |  |
| `utilities/stacks` | `/utilidades` |  |
| `utilities/typography` | `/utilidades` |  |
| `utilities/vertical-align` | `/utilidades` |  |
| `utilities/visibility` | `/utilidades` |  |

## Pending

- **Menus (M3):** `data-navbar-appearance` of the navbars, derived from `NavbarVerticalStyle`/`NavbarTopStyle`.
- The support chat (`phoenixSupportChat`) of the Phoenix theme template has not been migrated (it belongs to its demo).
