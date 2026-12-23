# Phydelta.Ph4Blazor.Themes.Phoenix

**Phoenix** theme for `Phydelta.Ph4Blazor`: Bootstrap 5.3 with its own design tokens (light and dark palette,
grays 50–1100, Nunito Sans, scales, radii and shadows), compiled to CSS with RTL; class provider, `<ThemeHead />`
component, Nunito Sans font, logo and default avatars.

The theme was written from scratch in #119 ([ADR-019](../../docs/decisions/ADR-019-own-phoenix-theme.md)) and is
distributed under the MIT license, like the rest of the packages.

## Usage

```csharp
// Server Program.cs
builder.Services.AddHttpContextAccessor();
builder.Services.AddPh4Blazor()
    .AddPhoenixTheme()                     // or .AddPhoenixTheme(o => o.Font = PhoenixFont.GoogleFonts)
    .UseThemeCookie((sp, nombre) => sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.Request.Cookies[nombre]);

// WebAssembly client Program.cs (if any): the same provider for the interactive components.
builder.Services.AddPh4Blazor().AddPhoenixTheme();
```

```razor
@* App.razor *@
<head>
  <meta charset="utf-8" />
  <base href="/" />
  <ThemeHead />            @* before your stylesheets, so that they can override the theme *@
  <link rel="stylesheet" href="@Assets["app.css"]" />
  <ImportMap />
  <HeadOutlet />
</head>
```

With `@using Phydelta.Ph4Blazor.Themes.Phoenix` in `_Imports.razor`.

`<ThemeHead />` emits, in this order:

1. `<meta name="color-scheme" content="light dark">`.
2. The core `<ThemeInitScript />`: applies `data-bs-theme`, `dir`… to `<html>` before the first paint. It goes
   **before** the `<link>` elements: a synchronous script after a stylesheet would wait for the stylesheet to load.
3. The font: self-hosted `nunito-sans.css` (with `preload` of the latin `woff2`) or Google Fonts.
4. `phoenix.min.css` or `phoenix.rtl.min.css`.
5. `ph4blazor.css`, the components' own styles.

Parameter: `Nonce` (for a *Content Security Policy*; it is passed to the script). Recommended policy in
[docs/csp.md](../../docs/csp.md).

### Options (`PhoenixThemeOptions`)

| Option | Default | Use |
|---|---|---|
| `Font` | `SelfHosted` | `SelfHosted` (woff2 from the package), `GoogleFonts` or `None` (provided by the app). |
| `Minified` | `true` | `false` links the expanded `phoenix.css` (to debug styles). |

### Class provider (`PhoenixStyleProvider`)

`AddPhoenixTheme()` replaces the `IStyleProvider` with `PhoenixStyleProvider` (inherits from
`Bootstrap5StyleProvider`). Changes with respect to Bootstrap:

| Method | Bootstrap | Phoenix |
|---|---|---|
| `Button(ButtonVariant.Neutral, c)` | `btn-outline-c` | `btn-phoenix-c` (`light`/`dark`: `btn-outline-*`, the theme does not define them) |
| `Button(ButtonVariant.Subtle, c)` | `btn-subtle-c` | same; `light`/`dark` → `btn-light`/`btn-dark` (the theme does not define `btn-subtle-light/dark`) |
| `Alert(AlertVariant.Subtle, c)` | `alert-c` (soft) | `alert-subtle-c` (in the Phoenix theme `alert-c` is solid) |
| `Alert(AlertVariant.Solid, c)` | `alert-c text-bg-c` | `alert-c` |
| `Alert(AlertVariant.Outline / Neutral, c)` | `alert-outline-c` / `p4b-alert-neutral-c` (compat) | `alert-outline-c` / `alert-phoenix-c` (the theme's own) |
| `AlertIcon()` | `fs-3 me-3 flex-shrink-0` | `fs-5 me-3 flex-shrink-0` (same size on the theme's scale) |
| `Badge(BadgeVariant.Soft, c)` | `p4b-badge-soft p4b-badge-soft-c` (compat) | `badge-phoenix badge-phoenix-c` |
| `Nav(NavVariant.Segmented)` | `p4b-nav-segmented` (compat) | `nav-phoenix-pills` |
| `ContainedOffcanvas*()` (`OffcanvasVariant.Contained`) | `p4b-offcanvas`, `p4b-offcanvas-{position}`, `p4b-offcanvas-backdrop`, `p4b-offcanvas-container` | `phoenix-offcanvas`, `phoenix-offcanvas-{position}`, `phoenix-offcanvas-backdrop`, `phoenix-offcanvas-container` |
| `BreadcrumbDividerProperty()` | `--bs-breadcrumb-divider` | `--phoenix-breadcrumb-divider` |

The rest of the badge variants, the utilities (`text-body-highlight`…), the checkboxes and the theme switch
(`theme-control-toggle`) do not change. To adjust it, inherit from `PhoenixStyleProvider` and register it with
`.UseStyleProvider<MiProveedor>()` after `.AddPhoenixTheme()`.

## RTL without *flash*

- **Initial load:** `ThemeHead` picks the stylesheet with `ThemeState.Settings.IsRtl`, which on the server comes from
  the theme cookie (`UseThemeCookie`). If the browser has something else in `localStorage` (expired or deleted
  cookie), the script corrects the `href` as soon as the parser creates the `<link>`, before painting.
- **Hot change** (`ThemeState.UpdateAsync(s => s with { IsRtl = true })` or the script): each `<link>` carries its two
  URLs in `data-p4b-href-ltr` / `data-p4b-href-rtl` (`ThemeInitScript.LtrHrefAttribute` /
  `RtlHrefAttribute`). The script loads the new stylesheet next to the old one, removes the old one once the new one
  has loaded, and only then changes `dir`: it never paints without styles nor with the stylesheet of the other direction.
- **Enhanced navigation:** the server already renders the correct stylesheet (the cookie is in sync) and, if
  Blazor returned another `href`, the script corrects it again.

The package **contains no JavaScript**: everything is done by the inline script of `ThemeInitScript` (core).

## Static resources and fingerprints (`MapStaticAssets`)

Everything is served under `_content/Phydelta.Ph4Blazor.Themes.Phoenix/` (constants in `PhoenixThemeAssets`):

| Path | Contents |
|---|---|
| `css/phoenix[.rtl][.min].css` | Main stylesheet (Bootstrap 5.3 with the theme's tokens + the compat layer + the theme's own classes; light/dark with `data-bs-theme`). |
| `css/ph4blazor.css` | Own styles of the components that are not in `phoenix.css` (`p4b-*` classes, such as the accordion degraded to `<details>` in Static SSR) and, at the beginning, the `--p4b-theme-*` variable bridge that the charts, the integrations and the demo read (ADR-014, see [docs/theme.md](../../docs/theme.md#css-variables)). One stylesheet for LTR and RTL; `ThemeHead` links it last. |
| `fonts/nunito-sans/nunito-sans.css` | `@font-face` for Nunito Sans (family `'Nunito Sans'`, weights 200–1000). |
| `fonts/nunito-sans/*.woff2`, `OFL.txt` | Variable font (latin, latin-ext, cyrillic, cyrillic-ext, vietnamese subsets) and its license. |
| `img/icons/logo.png`, `logo-white.png` | Theme logo (`PhoenixThemeAssets.Logo`, `LogoWhite`). |
| `img/team/avatar.webp`, `avatar-placeholder.webp`, `avatar-rounded.webp` | Default avatars. |

`ThemeHead` resolves the stylesheets with `Assets["…"]`: with `app.MapStaticAssets()` and `MapRazorComponents<App>()`
the URL carries a fingerprint (`phoenix.min.{huella}.css`, immutable cache); without them the path is kept as is. Do the
same in your components: `<img src="@Assets[PhoenixThemeAssets.Logo]" />`. Requires `<base href="/">`.

The `url()` references inside the stylesheets (the `woff2` files of the font) are relative and go **without** a
fingerprint: `MapStaticAssets` also serves the paths without a fingerprint (with revalidatable cache). That is why the
font's `preload` uses the path without a fingerprint: the same URL the CSS requests.

Each integration package (editor, maps, calendar, charts…) comes with its own neutral look based on CSS variables.
`phoenix.css` only redefines those variables (and some rules) so that they take the theme's palette.

## Without `ThemeHead`

If you prefer to write the head by hand (e.g. with your own compiled CSS):

```razor
<ThemeInitScript />
<link rel="stylesheet" href="@Assets[PhoenixThemeAssets.FontStylesheet]" />
<link rel="stylesheet" href="@Assets[PhoenixThemeAssets.Stylesheet]"
      data-p4b-href-ltr="@Assets[PhoenixThemeAssets.Stylesheet]"
      data-p4b-href-rtl="@Assets[PhoenixThemeAssets.StylesheetRtl]" />
<link rel="stylesheet" href="@Assets[PhoenixThemeAssets.ComponentsStylesheet]" />
```

If you compile your own CSS, keep `ph4blazor.css` (or copy its rules): without it the accordion in Static SSR shows
the native `<summary>` marker and does not change its look when opened, and the charts and the integrations do not
take the theme's colors (without the `--p4b-theme-*` bridge they fall back to `--bs-*`).

## Customizing the theme with your variables

For small changes it is enough to override custom properties (`--phoenix-primary`, …) in your CSS. To change SCSS
variables (colors, typography, radii…) recompile the theme: the package includes the SCSS source in the `scss/` folder
(`~/.nuget/packages/phydelta.ph4blazor.themes.phoenix/<version>/scss`), with the compat layer already prepared
(`ph4blazor-compat.css`).

1. Install Dart Sass (1.79 or later, 2.x included) and the same Bootstrap version the package uses (5.3.x):

   ```sh
   npm install --save-dev sass bootstrap@5.3.8
   ```

2. Create your entry stylesheet, e.g. `Styles/mi-tema.scss`. Your variables go **before** `phoenix`: all of the
   theme's (`_tokens.scss`, `_variables-componentes.scss`) and Bootstrap's are `!default`.

   ```scss
   // Only if your variables use Bootstrap functions. compat-sass-2 (in this package) defines the color functions
   // that Bootstrap 5.3 calls and Dart Sass 2 removed.
   @import 'compat-sass-2';
   @import 'bootstrap/scss/functions';

   $primary: #e63757;
   $font-family-sans-serif: 'Inter', sans-serif;

   @import 'phoenix';
   ```

3. Compile with the package's SCSS and `node_modules` as load paths:

   ```sh
   npx sass --load-path=<ruta-del-paquete>/scss --load-path=node_modules \
     --silence-deprecation=import,global-builtin,if-function --quiet-deps \
     --style=compressed Styles/mi-tema.scss wwwroot/css/mi-tema.min.css
   ```

   For RTL compile in expanded style and pass the result through [rtlcss](https://rtlcss.com/)
   (`npx rtlcss entrada.css salida.css`). The compat layer goes between `/*rtl:begin:ignore*/` and
   `/*rtl:end:ignore*/`, because it already uses logical properties.

4. Link your stylesheets by hand (previous section) instead of `<ThemeHead />`.

## Licenses

MIT (the repository's). Third-party material in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md): Bootstrap (MIT),
Nunito Sans (SIL OFL 1.1) and Feather (MIT).

## Development

The CSS is generated on every `dotnet build` from `Styles/` (Node.js 18+ and npm on the PATH); it is not versioned.
Without Node: `dotnet build -p:PhoenixSkipScss=true` (uses the CSS already present in `wwwroot/css`). Details in
[docs/styles.md](../../docs/styles.md) and the SCSS structure in [Styles/README.md](Styles/README.md).
