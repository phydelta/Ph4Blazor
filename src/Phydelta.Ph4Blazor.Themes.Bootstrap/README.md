# Phydelta.Ph4Blazor.Themes.Bootstrap

Unmodified **Bootstrap 5.3** theme for `Phydelta.Ph4Blazor`, plus a `ph4blazor-compat.css` layer that gives
reasonable styling to the Ph4Blazor extensions used by the components (button and badge variants,
avatars, navbars, theme toggle…). It shows that the library does not depend on any commercial theme:
it can be published and used without one.

## Usage

```csharp
// Server Program.cs
builder.Services.AddHttpContextAccessor();
builder.Services.AddPh4Blazor()
    .AddBootstrapTheme()                    // or .AddBootstrapTheme(o => o.Minified = false)
    .UseThemeCookie((sp, name) => sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.Request.Cookies[name]);

// WebAssembly client Program.cs (if any): the same provider for the interactive components.
builder.Services.AddPh4Blazor().AddBootstrapTheme();
```

```razor
@* App.razor *@
<head>
  <meta charset="utf-8" />
  <base href="/" />
  <ThemeHead />            @* before your stylesheets, so they can override the theme *@
  <link rel="stylesheet" href="@Assets["app.css"]" />
  <ImportMap />
  <HeadOutlet />
</head>
```

With `@using Phydelta.Ph4Blazor.Themes.Bootstrap` in `_Imports.razor`. (If you also reference
another theme package with its own `ThemeHead`, use the fully qualified name,
`<Phydelta.Ph4Blazor.Themes.Bootstrap.ThemeHead />`.)

`<ThemeHead />` emits, in this order:

1. `<meta name="color-scheme" content="light dark">`.
2. The core's `<ThemeInitScript />`: applies `data-bs-theme`, `dir`… to `<html>` before the first paint. It goes
   **before** the `<link>` elements: a synchronous script after a stylesheet would wait for the stylesheet to load.
3. `bootstrap.min.css` or `bootstrap.rtl.min.css`, with both URLs in `data-p4b-href-ltr` /
   `data-p4b-href-rtl` so that the script switches stylesheets when `dir` changes (no *flash*, see
   docs/theme.md).
4. `ph4blazor-compat.css` (unless `IncludeCompat = false`). A single stylesheet for LTR and RTL: it uses logical
   properties, so it does not carry the `data-p4b-href-*` attributes.

5. If the application registers palettes or typographies, `ph4blazor-variants.css` and the stylesheet of each one.

By default it does not link any font: Bootstrap uses the system stack (`system-ui`, "Segoe UI", Roboto…). Parameter:
`Nonce` (for a *Content Security Policy*; it is passed to the script). Recommended policy in
docs/csp.md.

### Options (`BootstrapThemeOptions`)

| Option | Default | Use |
|---|---|---|
| `Minified` | `true` | `false` links the expanded `bootstrap.css` (for debugging styles). Does not affect the compatibility layer. |
| `IncludeCompat` | `true` | `false` does not link `ph4blazor-compat.css` (if you provide your own version of those classes). |

### Palettes and typographies

```csharp
builder.Services.AddPh4Blazor(o =>
{
    foreach (var palette in BootstrapPalettes.All) o.Palettes.Add(palette);                  // Amethyst, Terracotta
    foreach (var typography in BootstrapTypographies.All) o.Typographies.Add(typography);    // Inter, Editorial
}).AddBootstrapTheme();
```

The user chooses them in `SettingsPanel` (or your code, with `ThemeState`), independently of each other and of
light/dark. The initial ones go in `DefaultTheme`. For your own, see docs/theme.md.

### Class provider

`AddBootstrapTheme()` replaces the registered `IStyleProvider` —including that of another theme registered
earlier— with the core's `Bootstrap5StyleProvider`, unchanged: it already emits Bootstrap
classes and, for the Ph4Blazor extensions, only those covered by the compatibility layer
(`ButtonVariant.Neutral` → `btn-outline-*`, `ButtonVariant.Subtle` → `btn-subtle-*`, `BadgeVariant.Soft` →
`p4b-badge-soft p4b-badge-soft-*`, `Alert(AlertVariant.Subtle, …)` → `alert-*`, `AlertVariant.Solid` →
`alert-* text-bg-*`, `AlertVariant.Outline`/`Neutral` → `alert-outline-*`/`p4b-alert-neutral-*`, `ThemeToggle` →
`theme-control-toggle`). The package does not need a
provider of its own. To tweak it, inherit from `Bootstrap5StyleProvider` and register it with
`.UseStyleProvider<MiProveedor>()` after `.AddBootstrapTheme()`.

## Compatibility layer (`ph4blazor-compat.css`)

Plain, hand-written and commented CSS that only uses `--bs-*` variables (it works in light and dark mode, also with
a local `data-bs-theme`) and logical properties (LTR and RTL with the same stylesheet). It contains no third-party CSS.

| Classes | What it does |
|---|---|
| `btn-subtle-{color}` | Background `--bs-{color}-bg-subtle`, text `--bs-{color}-text-emphasis`; *hover* with `--bs-{color}-border-subtle`. The 8 theme colors (including `light` and `dark`). |
| `p4b-badge-soft` + `p4b-badge-soft-{color}` | Uppercase, soft background, strong text and border in the color (`BadgeVariant.Soft`). |
| `alert-subtle-{color}` | The soft look of `alert-*` (in case it is written by hand or emitted by another class provider). |
| `alert-outline-{color}`, `p4b-alert-neutral-{color}` | Transparent background and text in the color; border in the color (outline) or neutral `--bs-border-color` (neutral). |
| `.alert` + `text-bg-{color}` | Solid alert (`AlertVariant.Solid`): transparent border and links in the text color. |
| `text-body-highlight`, `bg-body-highlight`, `text-body-quaternary`, `bg-body-quaternary`, `bg-body-emphasis` | The Ph4Blazor utilities that exist as `Color` values in the core and that Bootstrap lacks (computed with `color-mix()` over `--bs-body-color`, `--bs-emphasis-color`, `--bs-secondary-bg`…). |
| `theme-control-toggle`, `theme-control-toggle-label`, `-slim`, `-input` | Round 2 rem toggle: amber in light mode, primary in dark mode; visible focus. |
| `avatar`, `avatar-s` … `avatar-5xl`, `avatar-name`, `avatar-placeholder`, `avatar-emoji`, `avatar-bordered`, `status-*`, `avatar-group(-dense)`, `rounded-soft` | Avatars from 24 to 150 px, initials, status dot on the end side and overlapping groups. |
| `navbar-top`, `navbar-top ~ .content` | Basic top bar (height `--p4b-navbar-top-height`, border, icons) and the padding of the content below it. |
| `navbar-vertical` + `navbar-expand-lg` / `-xl` | Side menu fixed from the breakpoint up (width `--p4b-navbar-vertical-width`), labels, links, submenus, `dropdown-indicator` and `html.navbar-vertical-collapsed` (icons only). On small screens it takes the full width below the top bar. |
| `p4b-offcanvas(-container, -start, -end, -top, -bottom, -fixed, -backdrop)` | Sliding panel without JavaScript (opened with `.show`). |
| `icon-indicator`, `icon-indicator-sm`, `icon-indicator-number`, `icon-indicator-{color}` | Notification dot (with optional number) in the top corner on the end side; the 8 theme colors (`Indicator` component). |

Custom variables (`:root`): `--p4b-navbar-top-height` (4rem), `--p4b-navbar-vertical-width` (15.875rem),
`--p4b-navbar-vertical-collapsed-width` (4rem), `--p4b-content-padding-x` (2.5rem).

Out of scope: horizontal, *combo* and *dual* navbars, `navbar-top-slim`, `darker`
appearances and the vertical navbar footer.

## Static assets and fingerprints (`MapStaticAssets`)

Everything is served under `_content/Phydelta.Ph4Blazor.Themes.Bootstrap/` (constants in `BootstrapThemeAssets`):

| Path | Contents |
|---|---|
| `css/bootstrap[.rtl][.min].css` | Unmodified Bootstrap 5.3.8 (light/dark with `data-bs-theme`). |
| `css/ph4blazor-compat.css` | Compatibility layer. |
| `css/ph4blazor-variants.css` | Applies the palettes and typographies to Bootstrap (generated). |
| `css/palettes/*.css`, `css/typographies/*.css` | One stylesheet per palette and typography. |
| `fonts/` | Inter and Literata, the latter also in italic (woff2, latin and latin-ext), and their licenses. Only downloaded with a typography that uses them; the italic, only if the page has italic text in Literata. |
| `css/bootstrap-LICENSE.txt` | Bootstrap MIT license. |

`ThemeHead` resolves the stylesheets with `Assets["…"]`: with `app.MapStaticAssets()` and `MapRazorComponents<App>()`
the URL carries a fingerprint; without them the path stays as is. Requires `<base href="/">`.

The package **contains no JavaScript** (not even `bootstrap.bundle.js`): the only script is the inline one from
`ThemeInitScript` (core). The behaviors that use JS in Bootstrap (dropdowns, collapsibles,
modals…) are implemented by the Ph4Blazor components in C#.

## Without `ThemeHead`

```razor
<ThemeInitScript />
<link rel="stylesheet" href="@Assets[BootstrapThemeAssets.Stylesheet]"
      data-p4b-href-ltr="@Assets[BootstrapThemeAssets.Stylesheet]"
      data-p4b-href-rtl="@Assets[BootstrapThemeAssets.StylesheetRtl]" />
<link rel="stylesheet" href="@Assets[BootstrapThemeAssets.CompatStylesheet]" />
```

You can also link your own compiled Bootstrap (another 5.3.x version or one with your SCSS variables) instead
of the package's and keep using only `CompatStylesheet`.

## Updating Bootstrap

The CSS is a versioned copy of the `bootstrap` npm package (there is no npm pipeline in the build).

```sh
# 1. Copy the CSS of that version to this package (npm in a temporary directory, --ignore-scripts)
node scripts/actualizar-bootstrap.mjs --version 5.3.x
# 2. Regenerate the layer of the palettes, whose fallbacks come from bootstrap.css
node scripts/generar-paletas.mjs
# 3. Review the diff, build and test
sh ci/build-y-test.sh
```

The script copies `dist/css/bootstrap{,.rtl}{,.min}.css` (removing only the `sourceMappingURL` comment) and the
license. Update the version by hand in `THIRD-PARTY-NOTICES.md` and in this README, and
`VERSION_POR_DEFECTO` in the script.

## Licenses

See `THIRD-PARTY-NOTICES.md`: Bootstrap (MIT), Inter and Literata (SIL OFL 1.1). The compatibility layer and the palettes belong to
Ph4Blazor (MIT).
