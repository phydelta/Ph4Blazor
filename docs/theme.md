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
| `ThemeSettings` | Immutable record: `ColorScheme` (Light/Dark/Auto), `Palette` and `Typography` ([below](#palettes-and-typographies)), `IsRtl`, `NavbarPosition` (Vertical/Horizontal/Combo/Dual), `NavbarVerticalStyle` and `NavbarTopStyle` (Default/Darker), `NavbarTopShape` (Default/Slim), `IsNavbarVerticalCollapsed`. Defaults: light, LTR, uncollapsed vertical menu; configurable in `Ph4BlazorOptions.DefaultTheme`. |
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
- Value: `color-scheme=dark&rtl=false&navigation-type=vertical&vertical-navbar-appearance=default&horizontal-navbar-shape=default&horizontal-navbar-appearance=default&navbar-vertical-collapsed=false&palette=default&typography=default`,
  with the same keys and values as the `theme-control` URL parameters (below), plus `rtl`, `palette` and `typography`.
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
SSR, live Auto and `theme-control`. RTL on reload (`dir="rtl"` and
the RTL sheet already when `<body>` is created, also with the cookie out of sync with `localStorage`), switch
to RTL and back on the fly (`dir` changes only once, with the new sheet already loaded), and enhanced navigation in RTL.

## Switching theme (`Themes.*` packages)

The look comes from an interchangeable theme package (ADR-001). Today there is one, `Phydelta.Ph4Blazor.Themes.Bootstrap`
(ADR-022); you can also write your own. No component changes with the theme, only these three lines:

| | Bootstrap (`Phydelta.Ph4Blazor.Themes.Bootstrap`) |
|---|---|
| Registration (server and WebAssembly client) | `.AddBootstrapTheme(o => …)` |
| `_Imports.razor` | `@using Phydelta.Ph4Blazor.Themes.Bootstrap` |
| `<head>` of `App.razor` | `<ThemeHead />` |
| CSS | `bootstrap[.rtl].min.css` 5.3, unmodified + `ph4blazor-compat.css`; system font |
| `IStyleProvider` | `Bootstrap5StyleProvider` from the core |
| Options | `Minified`, `IncludeCompat` |

`ThemeHead` emits, in this order, `meta color-scheme` → `<ThemeInitScript />` → the sheets with
`data-p4b-href-ltr`/`-rtl`; the `ThemeHead` of another theme must do the same, so that light/dark, Auto and RTL work
without *flash*. `AddXxxTheme()` **replaces** the registered provider: if several are called, the last one wins. The
Ph4Blazor extensions that the default provider emits (`btn-subtle-*`, `p4b-badge-soft-*`, `p4b-alert-neutral-*`,
`p4b-nav-segmented`, `p4b-offcanvas*`, `theme-control-toggle`…) and the `Color` utilities that Bootstrap does not have
(`text-body-highlight`, `bg-body-quaternary`…) are covered by `ph4blazor-compat.css`; details in the
[package README](../src/Phydelta.Ph4Blazor.Themes.Bootstrap/README.md).

### Palettes and typographies

They change independently of each other and of light/dark (ADR-023). The Bootstrap theme brings two of each:

| Palette | | Typography | |
|---|---|---|---|
| `BootstrapPalettes.Amethyst` | Violet on cool neutrals | `BootstrapTypographies.Inter` | Inter for everything |
| `BootstrapPalettes.Terracotta` | Burnt orange on warm neutrals | `BootstrapTypographies.Editorial` | Literata headings, Inter text |

```csharp
// Server and WebAssembly client
builder.Services.AddPh4Blazor(o =>
{
    o.Palettes.Add(BootstrapPalettes.Amethyst);              // the ones the user can choose from
    o.Typographies.Add(BootstrapTypographies.Editorial);
    o.DefaultTheme = ThemeSettings.Default with { Palette = BootstrapPalettes.Amethyst.Name };   // optional: the initial one
}).AddBootstrapTheme();
```

`<ThemeHead />` links the stylesheets of the registered ones, `SettingsPanel` offers them, and from code it is
`Theme.UpdateAsync(s => s with { Palette = "amethyst" })` (`null` goes back to Bootstrap's). `<html>` gets
`data-p4b-palette` and `data-p4b-typography`. Without any registered, nothing changes; a saved name that is no longer
registered counts as the default one.

**Your own**: `new ThemeVariant("corporate", "Corporate", "css/corporate.css")`, with a stylesheet that only declares
tokens. `css/palettes/amethyst.css` of the package is a complete example; the tokens you leave out keep Bootstrap's value.

- Colors: `--p4b-theme-{color}` and its `-rgb`, `-contrast` (text on it), `-hover`, `-active`, `-text-emphasis`,
  `-bg-subtle` and `-border-subtle`; `body-*`, `secondary-*`, `tertiary-*`, `emphasis-color`, `link-*`, `border-color`…
  Declare them for light and dark with the same selectors as the example.
- Typography: `--p4b-theme-body-font-family`, `-body-font-weight`, `-body-line-height`, `-font-monospace`,
  `-font-sans-serif` (integrations), `-heading-font-family`, `-heading-font-weight`, `-heading-line-height` and
  `-heading-letter-spacing`. Sizes are not included.
- With a palette chosen, override its `--p4b-theme-*` tokens rather than `--bs-*`: the integrations read the tokens first.
- On a theme color, use `text-bg-*` or the `-contrast` token instead of `text-white`: in dark mode the text is black.

### CSS variables

The Bootstrap theme uses Bootstrap's `--bs-*` variables; another theme may use its own prefix. So that CSS that does not
belong to a theme works with any of them without naming it, there is a **variable bridge** (ADR-014):

- Outside the theme (`Charts`, `Integrations.*`, the demo and your CSS) `var(--p4b-theme-x, var(--bs-x))` is always used,
  for example `color: var(--p4b-theme-primary, var(--bs-primary))`. With the Bootstrap theme the first variable is
  only defined if a palette or typography is chosen (ADR-023); otherwise the `--bs-*` one is used.
- A theme that does not use the `bs-` prefix declares the `--p4b-theme-*` variables from its own ones, in `:root` and in
  each `[data-bs-theme]`, so that they follow the light/dark mode also in a container with its own `data-bs-theme`.
- If the variable has no Bootstrap equivalent, use the closest `--bs-*` as the fallback, or a value
  (`var(--p4b-theme-primary-dark, var(--bs-primary-text-emphasis))`).

## Pending

- **Menus (M3):** `data-navbar-appearance` of the navbars, derived from `NavbarVerticalStyle`/`NavbarTopStyle`.
