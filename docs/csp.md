# Content Security Policy (CSP)

How to use Ph4Blazor with a strict *Content Security Policy* (issue #75): scripts and styles only from the application's
own origin, with no `'unsafe-inline'` nor `'unsafe-eval'` in `script-src`, and no `'unsafe-inline'` in `style-src`. This
is what S-Brain requires, for example.

References: [CSP on MDN](https://developer.mozilla.org/docs/Web/HTTP/CSP) and
[Blazor and CSP](https://learn.microsoft.com/aspnet/core/blazor/security/content-security-policy?view=aspnetcore-11.0).

## Recommended policy

```text
default-src 'self';
script-src 'self' 'nonce-{nonce}' 'wasm-unsafe-eval';
style-src 'self';
style-src-attr 'unsafe-inline';
img-src 'self' data:;
font-src 'self';
connect-src 'self';
object-src 'none';
base-uri 'self';
form-action 'self';
frame-ancestors 'none'
```

(In the header, on a single line; `{nonce}` is a new random value on each request.)

| Directive | Why |
|---|---|
| `script-src 'self' 'nonce-…'` | The library's scripts are files from the origin (`_content/Phydelta.Ph4Blazor/js/overlay.js`, the `.razor.js` files, Floating UI copied into the package) except **one inline script**: `ThemeInitScript` (included by `ThemeHead`), which has to run before the first paint. Pass it the nonce (`<ThemeHead Nonce="@nonce" />` or `<ThemeInitScript Nonce="@nonce" />`). If you use `<ImportMap />`, which is also an inline script, pass it the nonce too: `<ImportMap nonce="@nonce" />`. |
| `'wasm-unsafe-eval'` | Only for Interactive WebAssembly and Auto: the .NET runtime compiles WebAssembly. An app with only Server or Static SSR can remove it. `'unsafe-eval'` is never needed. |
| `style-src 'self'` | The theme stylesheets (`ThemeHead`), `ph4blazor[-compat].css`, FontAwesome and the CSS isolation (`{App}.styles.css`) are files from the origin. No component emits `<style>`. |
| `style-src-attr 'unsafe-inline'` | Allows `style` **attributes** (not `<style>` nor third-party stylesheets). It is needed for the `Style` parameter of any component and for the few continuous values that the library puts inline (table below). See [what fails without it](#without-style-src-attr). |
| `img-src 'self' data:` | The Bootstrap and Phoenix themes draw icons with SVG in `data:` URLs from CSS (checkboxes, `form-select`, accordion, `btn-close`, `navbar-toggler`, the breadcrumb divider). Without `data:` they disappear. |
| `font-src 'self'` | The Nunito Sans font of the Phoenix theme (`PhoenixFont.SelfHosted`, the default) and the FontAwesome fonts ship in the packages. |
| `connect-src 'self'` | Interactive Server opens a WebSocket (SignalR) to the same origin (`'self'` includes `ws:`/`wss:` of the same host in CSP level 3); WebAssembly downloads `_framework/` with `fetch`. |
| `form-action 'self'` | The authentication forms (`SignInForm`…, `SignOutForm`) and the searches (`SearchBox Action`) submit to the application's own origin. |
| `frame-ancestors` | Blazor already adds its own `Content-Security-Policy: frame-ancestors 'self'` header in apps with Interactive Server (`ContentSecurityFrameAncestorsPolicy`); the browser applies both. |

In **development** with `dotnet watch` or Visual Studio hot reload, `/_framework/aspnetcore-browser-refresh.js` is
injected, which opens a WebSocket to another port: it relaxes `connect-src` only in Development (`dotnet run` does not
inject it).

### With a hash instead of a nonce

The content of the theme script is constant (`ThemeInitScript.Script`; the key and the default values go in `data-*`
attributes), so it can also be authorized with its hash instead of a nonce:

```csharp
var hash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(ThemeInitScript.Script)));
// script-src 'self' 'sha256-{hash}' 'wasm-unsafe-eval'
```

The hash of `<ImportMap />` changes with each build (it carries the file fingerprints): for it, use a nonce.

## How to add it to an application

A middleware that generates the nonce and sets the header, and `App.razor` (which is always rendered on the server, also
with global interactivity) that passes the nonce to the inline scripts:

```csharp
// Program.cs (server), before MapStaticAssets/MapRazorComponents.
app.Use(async (context, next) =>
{
    var nonce = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
    context.Items["csp-nonce"] = nonce;
    context.Response.Headers.ContentSecurityPolicy =
        $"default-src 'self'; script-src 'self' 'nonce-{nonce}' 'wasm-unsafe-eval'; style-src 'self'; " +
        "style-src-attr 'unsafe-inline'; img-src 'self' data:; font-src 'self'; connect-src 'self'; " +
        "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
    await next(context);
});
```

```razor
@* App.razor *@
<head>
  …
  <ThemeHead Nonce="@Nonce" />
  <ImportMap nonce="@Nonce" />
  <HeadOutlet @rendermode="…" />
</head>
…
@code {
    [CascadingParameter] private HttpContext HttpContext { get; set; } = default!;
    private string? Nonce => HttpContext.Items["csp-nonce"] as string;
}
```

Use a **hexadecimal or Base64 URL** nonce: with normal Base64, Razor encodes `+` and `/` in the attribute (the browser
decodes it and it works, but it is easy to get wrong when comparing). The demo does it this way in
`samples/Phydelta.Ph4Blazor.Demo/Seguridad/DemoCsp.cs`.

## What the library does to avoid needing `'unsafe-inline'`

In interactive mode Blazor applies the attributes with `setAttribute('style', …)`, which `style-src` without
`'unsafe-inline'` blocks just like the attribute in the HTML; the assignments through CSSOM (`element.style.x = …`,
`element.style.setProperty(…)`) are allowed. That is why the components:

- **Do not generate their own `style` attributes** with their default values: they use classes (Bootstrap utilities or
  `p4b-*` classes from the provider, defined in both themes).
- Values that change in the browser are set by their **JavaScript through CSSOM**: the position of the popups (Floating UI
  in `overlay.js`), the sizes of `SplitPane`, the height of the `Collapse` animation, the scroll lock of the `body`,
  `--p4b-scroll-progress` (theme script), the position of the `RangeSlider` track and tooltips
  (`--p4b-range-start`/`--p4b-range-end`, `RangeSlider.razor.js`, #23), the copy that follows the pointer while dragging in
  `SortableList` (`SortableList.razor.js`, #33) and the position of the `LinkPreview` panel (`LinkPreview.razor.js`, with
  `position()` from `overlay.js`, #107). The progress of `FileDropZone` is a native `<progress>` (no `style`), and its
  thumbnails are `data:` URLs (`img-src 'self' data:`).

Audit (#75), across all packages (`Phydelta.Ph4Blazor`, `Icons`, `Themes.Phoenix`, `Themes.Bootstrap`, `Charts`):

| Component | Used to generate | Now |
|---|---|---|
| `Modal` | `style="display: block"` always, and `z-index` when stacking | class `IStyleProvider.ModalOpen()` (`d-block`) and `ModalLevel(n)` (`p4b-modal-level-1`…`5` on the modal and its backdrop) |
| `Tooltip`, `Popover` | `style="position: fixed; top: 0; left: 0"` on the floating element | class `FloatingInitial()` (`p4b-floating`); the final position was already set by CSSOM |
| `Collapse` (and `AccordionItem`, which uses it) | `style="height: …px"` (or `width`) during the animation | `Collapse.razor.js` sets and removes it by CSSOM |
| `NavbarTopMenu` (*mega menu*) | `style="max-height: 60vh"` | class `p4b-navbar-mega-menu-scroll` inside `NavbarTopMegaMenuScroll()` |
| `SplitPane` | — (already by CSSOM since #70) | no changes |
| `Dropdown`, `Offcanvas`, `Toast`, `Carousel`, `Scrollspy`, `Lightbox`, layout, `SettingsPanel`, navbars, forms, `Icon`… | nothing of their own (only the consumer's `Style`) | no changes |
| `EChart` (`Charts`, #34) | — (new) | nothing of its own except `Height` (below); ECharts sets its styles by CSSOM and draws on a `<canvas>` |
| `ZoomPanViewer` (#108) | — (new) | the transformation (`style.transform`), the height (`--p4b-zoom-pan-height`, from `Height`) and the size of an SVG without its own width, by CSSOM from `ZoomPanViewer.razor.js` |

They still use a `style` attribute (they need `style-src-attr 'unsafe-inline'`), because they are continuous or
consumer values:

| Component | When | Alternative with a stricter CSP |
|---|---|---|
| Any | `Style` parameter (or `style` in the attributes) | own classes in your CSS |
| `ProgressBar` | always: the width is any percentage; also `Height` | — (or the utilities `w-25`, `w-50`… in `BarClass` with a fixed width) |
| `Progress` | `Height` | a class with the height |
| `Breadcrumb` | `Divider` / `DividerCss` | the property from `IStyleProvider.BreadcrumbDividerProperty()` in your stylesheet (`--bs-breadcrumb-divider`; with the Phoenix theme, `--phoenix-breadcrumb-divider`) |
| `AuthLayout` | `BackgroundImage` / `AsideBackgroundImage` (`background-image`) | no image; or the image in your stylesheet over the background class |
| `Modal` | more than `ModalLevels` (5) modals stacked on top of the first one: `z-index` | — |
| `Select`, `MultiSelect` | `Virtualize`: the spacers of Blazor's `Virtualize` carry `style="height: …px"` | without `Virtualize` (short lists, or `Search` with few results) |
| `DataTable<TItem>` | `Virtualize`: the spacers (`<tr>`) of Blazor's `Virtualize` carry `style="height: …px"` | paging (`PageSize`) instead of `Virtualize` |
| `EChart` (#34) | `Height`: `style="height: …"` on the container | without `Height` (300 px from the `p4b-chart` class) or an own class with the height |
| `EChart` (#34) | ECharts' **default** tooltip: its HTML (`innerHTML`) carries color marks with `style="…"`; without `style-src-attr` the marks show no color (the rest of the tooltip looks fine, ECharts positions it by CSSOM) | the `ChartFunctions` tooltips (`Tooltip`, `TooltipItem`), which build the DOM and set the color by CSSOM |
| `ThemedQuickGrid` (#88) | `Virtualize`: the spacers of Blazor's `Virtualize` carry `style="height: …px"`. The QuickGrid module (`_content/Microsoft.AspNetCore.Components.QuickGrid/QuickGrid.razor.js`, `script-src 'self'`) places the options panel with `element.style.transform` (CSSOM: the CSP does not block it) | `Pagination` instead of `Virtualize` |
| `GanttChart` (`Integrations.Gantt`, #152) | **always**: DHTMLX Gantt generates its HTML with `innerHTML` and `style="…"` attributes (position and width of each bar, cell and arrow); without `style-src-attr` the diagram comes out misplaced. The height (`Height`) goes by CSSOM | — (in Static SSR, the task table does not need them) |

### Without `style-src-attr`

If the policy does not include `style-src-attr 'unsafe-inline'`, `style-src 'self'` also applies to the attributes: all the
`style` attributes in the table above are **ignored** (the progress bar does not show its width, the background image does
not appear, the custom divider falls back to the theme's, the sixth stacked modal ends up under the others), and the
browser logs a violation in the console for each one, and again each time Blazor applies them in interactive mode. The
rest of the components work the same, except `GanttChart`, which cannot be used (see [Gantt chart](#gantt-chart-dhtmlx-gantt)).
The demo shows this situation with `Demo__CspStyleAttributes=false` (its pages use `Style` in quite a few examples, so you
will see violations from the demo itself).

## Inline scripts and `on*` handlers

- The library emits **one** inline script, that of `ThemeInitScript` (with `Nonce`). No component emits `onclick="…"`
  or `javascript:` handlers: the events are Blazor's, or the theme script's through delegation (`data-p4b-*`).
- In the demo: `blazor.web.js` and the module of `ReconnectModal` are files; the `<ImportMap />` carries the nonce.

## Third-party resources

No package loads anything from outside the origin **by default**:

| Resource | Default | Optional |
|---|---|---|
| Nunito Sans (`Themes.Phoenix`) | in the package (`PhoenixFont.SelfHosted`) | `PhoenixFont.GoogleFonts` (adds `https://fonts.googleapis.com` to `style-src` and `https://fonts.gstatic.com` to `font-src`) or `PhoenixFont.None` |
| FontAwesome Free (`Icons`) | in the package (`FontAwesomeIcons.StylesheetPath`) | — |
| Feather (`Icons`) | inline SVG in the markup | — |
| Unicons (`Icons`) | **not** included: `UniconsIcons.CdnStylesheet` is only a constant with the CDN URL, which the app can link | if you link it, add `https://unicons.iconscout.com` to `style-src` and `font-src` |
| Floating UI (core) | copied into the package (`wwwroot/vendor/floating-ui`) | — |
| FullCalendar 6 (`Integrations.Calendar`) | copied into the package (`wwwroot/vendor/fullcalendar`), with the `<style>` injection disabled: its styles go in `fullcalendar.css` and the icon font as `fcicons.ttf` (not a `data:` URL) | — |
| DHTMLX Gantt 10 CE (`Integrations.Gantt`, #152) | copied into the package (`wwwroot/vendor/dhtmlx-gantt`), without the Google Fonts and with the icon font as `dhx-gantt-icons.woff2` (not a `data:` URL) | needs `style-src-attr 'unsafe-inline'` ([Gantt chart](#gantt-chart-dhtmlx-gantt)) |
| Theme images | in the packages | — |
| Apache ECharts (`Charts`) | copied into the package (`wwwroot/vendor/echarts`, with the translations), loaded by the `EChart` module; no `eval` (`script-src 'self'`) | GeoJSON maps of `EChartMap.FromUrl`: `fetch` to the application's own origin (`connect-src 'self'`); from another origin, add it to `connect-src` |
| TinyMCE (`Integrations.Editor`, #35) | **not** in the package: the application hosts it on its own origin (`TinyMceEditorOptions.ScriptPath`, default `lib/tinymce/tinymce.min.js`) | if you load it from another origin (a Tiny CDN), add it to `script-src`, `style-src`, `img-src`, `font-src` and `connect-src` |
| CodeMirror 6 (`Integrations.CodeEditor`, #68) | copied into the package as a single module (`wwwroot/vendor/codemirror/codemirror.js`) | — |
| Mermaid (`Integrations.Diagrams`, #126) | copied into the package (`wwwroot/vendor/mermaid/`, loaded in on-demand fragments); its `<style>` elements are diverted to adopted stylesheets ([Mermaid diagrams](#mermaid-diagrams-126)) | — |
| Leaflet 1.9, Leaflet.markercluster and Leaflet.TileLayer.ColorFilter (`Integrations.Maps`) | copied into the package (`wwwroot/vendor/`); `LeafletMap.razor.js` injects their `<script>` and `<link>` from the own origin | — |
| **Tiles** of the maps (`Integrations.Maps`) | `LeafletMap` requests them from the server of their layer: **OpenStreetMap** (`https://tile.openstreetmap.org`) by default | any `MapTileLayer`; see [Maps](#maps-leaflet) |

### Editor (TinyMCE)

`TinyMceEditor` works with the recommended policy **without adding anything** (verified with the demo with
`Demo__StrictCsp=true` in Server, WebAssembly and Auto, in Chromium, with no violations):

- **Scripts**: the module loads `tinymce.min.js` with a `<script src>` from the own origin, and TinyMCE in turn loads its
  theme, model, icons, plugins and languages (`script-src 'self'`; scripts inserted by another script with a `src` from the
  origin do not need a nonce). No `eval`.
- **Styles**: the skins (`skins/ui/oxide[-dark]/skin.min.css`), the content (`skins/content/…/content.min.css`) and the two
  package sheets (`tinymce-skin.css`, `tinymce-content.css`) are `<link>` elements from the origin (`style-src 'self'`).
  The component **does not use `content_style`** (which TinyMCE inserts as a `<style>` in the iframe): the theme colors
  reach the content as `--p4b-editor-*` properties set by CSSOM. TinyMCE places menus and dialogs with CSSOM and some
  `style` attributes (covered by `style-src-attr 'unsafe-inline'`); the content the user writes (alignment, colors) also
  uses `style` attributes.
- **Iframe**: the editing area is an `<iframe srcdoc>` (in Firefox, `about:blank` with `document.write`), which inherits the
  page's CSP; it needs no `frame-src` and does not clash with `frame-ancestors`. In some browsers TinyMCE adds a
  `<style id="mceDefaultStyles">` with `body { min-height: 150px }`: without `'unsafe-inline'` in `style-src` it is
  blocked (a console violation, with no visible effect: `tinymce-content.css` already sets that height).
- **Images**: the icons are inline SVG; images inserted by URL must comply with `img-src` (with `'self' data:`, only those
  from the origin and those pasted as `data:`). If you allow pasting or uploading images as `blob:`, add `blob:` to
  `img-src`.
- **If you use `Options`** with `content_style`, or the preview plugin with inline styles, you will need `'unsafe-inline'`
  in `style-src`: avoid it and put those styles in a sheet of your own with `content_css`.
- **Without `style-src-attr`** (not verified with the editor): TinyMCE's `style` attributes and those of the content
  (alignment, table and image sizes) would be ignored and would generate violations. Not recommended with the editor.

## Code editor (CodeMirror 6, #68)

`CodeEditor` (package `Phydelta.Ph4Blazor.Integrations.CodeEditor`) loads two files from the origin (`CodeEditor.razor.js`
and `vendor/codemirror/codemirror.js`, without `eval` nor `new Function`), so `script-src` does not change. But CodeMirror
**injects its base styles at runtime** (the `style-mod` library): a `<style>` element in the `<head>` with the structural
rules (margins, cursor, selection, panels, tooltips). With a normal document it does not use `adoptedStyleSheets` (only
inside a *shadow root*), and `style-src 'self'` blocks that `<style>`: the editor is left unformatted. What has been
verified (E2E in Chromium with the policy above):

- Without anything else, the browser logs `style-src-elem` violations (one per update of the `<style>`) and the editor is
  left unformatted (for example, the margin of the line numbers stops being a column).
- With a **nonce** it works without violations: CodeMirror puts it on its `<style>` (`EditorView.cspNonce`).

Therefore, if you use `CodeEditor` with a strict CSP:

1. Add the request's nonce to `style-src` as well (still without `'unsafe-inline'`): `style-src 'self' 'nonce-{nonce}'`.
   It only authorizes `<style>` elements with that nonce; the `style` attributes still depend on `style-src-attr`.
2. Publish it on the page, in the `<head>` of `App.razor` (the Vite convention, also used by other tools), and the editor
   takes it by itself:

   ```razor
   <meta property="csp-nonce" nonce="@Nonce" />
   ```

   Or pass it in the component's `Nonce` parameter. The browser hides the `nonce` attribute from CSS selectors, but the
   origin's scripts read it through the `nonce` property. It has to be the one of the request that loaded the document
   (the one of the header in force): with global interactivity the page is not requested again and it stays valid.

The rest of the values that CodeMirror changes in the browser (cursor position, tooltips and autocomplete positions, height
of the margins) it sets by CSSOM, which the CSP does not block. Colors, typography and syntax highlighting are not
injected: they go in the package's isolated CSS (`CodeEditor.razor.css`, a file from the origin) with `tok-*` classes and
the theme variables. Without a nonce (or with `'unsafe-inline'` in `style-src`, which is not recommended), there is no
alternative: the editor needs its base styles. In Static SSR the component is a `<textarea>` and injects nothing.

The demo (`Demo__StrictCsp=true`) does it this way: `style-src 'self' 'nonce-…'` and the `<meta>` in `App.razor`.
`E2E/CodeEditorE2ETests` and the page in `E2E/CspE2ETests` check it (no violations in the four modes).

## Mermaid diagrams (#126)

`MermaidDiagram` (package `Phydelta.Ph4Blazor.Integrations.Diagrams`) works with the recommended policy **as it is, without
a nonce in `style-src`** (unlike `CodeEditor`). Mermaid loads its fragments with `import()` from the origin
(`script-src 'self'`) and does not use `eval`. What had to be solved were its styles:

- `mermaid.render` creates a `<style>` (`document.createElement` + `innerHTML`) and puts it in the SVG **before drawing**:
  Mermaid measures the texts with those styles. With `style-src 'self'` it is blocked: the diagram comes out without colors
  and, worse, with the layout computed with the default font (taller nodes, texts that do not fit). Applying the CSS
  afterwards does not fix the measurements, and a nonce does not help because that `<style>` does not carry it.
- Chromium checks the CSP on **any** connected `<style>`, even if it is empty or has a `type` that is not CSS.
- Cytoscape (mindmap diagrams) puts `<style id="__________cytoscape_stylesheet">` in `<head>` if there is no element with
  that id already.

What `MermaidDiagram.razor.js` does, only while each render lasts (queued, never two at a time):

1. The `<style>` elements created with `document.createElement`/`createElementNS` do not receive their CSS: the one that
   contains `#<diagram id>` (Mermaid already scopes its CSS to the diagram) goes to an adopted sheet of its own for
   the diagram (`new CSSStyleSheet()` + `replaceSync` in `document.adoptedStyleSheets`, CSSOM: the CSP does not block it),
   **before** Mermaid measures.
2. Those `<style>` elements are never connected: `Node.prototype.insertBefore`/`appendChild` discard them (everything else
   goes through as usual).
3. At the end (`finally`) everything is restored. When drawing again, the previous sheet is removed once the new SVG is
   already on the page (no flicker), and also when the component is released.
4. For Cytoscape, the module sets once a `<link id="__________cytoscape_stylesheet">` to `mermaid-cytoscape.css`, from the
   package (`style-src 'self'`), with the same rule.

Verified result (issue #126, Chromium): 0 violations and the same drawing, pixel by pixel, as without CSP, in flowchart,
sequence, class, state, ER, Gantt, pie and mindmap diagrams. `E2E/MermaidE2ETests` checks it again with the demo in strict
CSP mode (no violations, no `<style>` in the SVGs nor in `<head>`, the text with the theme font); if a new version of
Mermaid changes how it creates its `<style>` elements, it fails. The PNG export draws the SVG from a `data:` URL
(`img-src 'self' data:`).

**Adopted sheets and diagram configuration (#137).** The adopted sheets are not covered by `style-src`, so the CSS that a
text could inject with `themeCSS` (the `%%{init}%%` directive or the frontmatter `config`) would not be stopped by the CSP.
That is why `themeCSS`, `dompurifyConfig`, `htmlLabels` and the fonts are protected keys: the diagram cannot change them
(`MermaidDiagramOptions.DefaultSecureKeys`, ADR-017), and with `AllowDiagramConfiguration = false` all the configuration
written in the text is ignored.

**ELK (#132).** If the application hosts `@mermaid-js/layout-elk` (`LayoutLoaders`), the module loads it with `import()`: from
the own origin, `script-src 'self'` is enough; if it comes from another one, it has to be added to `script-src`.

## Maps (Leaflet)

`LeafletMap` (`Phydelta.Ph4Blazor.Integrations.Maps`, #37) works with the recommended policy except for the **tiles**, which
are images from another origin:

- **`img-src`** must allow the server of each layer: `img-src 'self' data: https://tile.openstreetmap.org` with the default
  layer (OpenStreetMap). With subdomains, the wildcard: `https://*.basemaps.cartocdn.com` (CARTO, the one used by the
  Phoenix theme's template). Without it, the map is gray (with its controls and markers) and the console logs a violation
  per tile.
- **Mandatory attribution.** The ODbL license of OpenStreetMap and its
  [tile usage policy](https://operations.osmfoundation.org/policies/tiles/) require showing "© OpenStreetMap contributors"
  with a link to <https://www.openstreetmap.org/copyright>. `LeafletMap` always shows it (the Phoenix theme hid
  `.leaflet-control-attribution`; the package's CSS shows it again), and each `MapTileLayer` carries its own. The
  `tile.openstreetmap.org` server does not allow heavy traffic: in production, use your own server or a provider (and its
  host in `img-src`).
- Scripts and sheets: Leaflet, its plugins and its CSS are served from `_content/Phydelta.Ph4Blazor.Integrations.Maps/vendor/`;
  the module injects them as `<script src>`/`<link>` from the application's own origin (`script-src 'self'`,
  `style-src 'self'`; with `'strict-dynamic'` they also work, because a trusted script creates them). No `eval` nor inline
  scripts.
- Styles: Leaflet and its plugins place panels, tiles, markers and filters by **CSSOM** (`element.style.…`), which
  `style-src` does not block; they need no `style-src-attr`. Marker icons: from the own origin or `data:` URLs
  (`img-src … data:`).

## Gantt chart (DHTMLX Gantt)

`GanttChart` (`Phydelta.Ph4Blazor.Integrations.Gantt`, #152, [ADR-020](decisions/ADR-020-gantt-chart.md)) uses DHTMLX Gantt
Community Edition, which **needs `style-src-attr 'unsafe-inline'`** (included in the recommended policy):

- Scripts, sheets and the icon font are served from `_content/Phydelta.Ph4Blazor.Integrations.Gantt/` (`script-src 'self'`,
  `style-src 'self'`, `font-src 'self'`). No `eval`, no `new Function` and no injected `<style>`.
- The update script (`scripts/actualizar-dhtmlx-gantt.mjs`) removes from DHTMLX's sheet the `@font-face` rules of Inter,
  which were downloaded from Google Fonts (`font-src` would block them, and they would also tell a third party about each
  visit), and takes the icon font out of its `data:` URL into a file (`font-src 'self'` does not allow `data:`). It fails
  if a new version loads something from another origin again.
- DHTMLX draws bars, cells, scales and arrows with `innerHTML` and `style="…"` attributes with their position and size. With
  `style-src-attr 'unsafe-inline'` it works; without it (`Demo__CspStyleAttributes=false`), the browser ignores those
  attributes and the diagram comes out misplaced. There is no alternative with the Community Edition.
- Task names are always escaped (own templates with DHTMLX's `escapeHTML`): no HTML is injected from the data.

## Trying it with the demo

- `Demo__StrictCsp=true` (or `"Demo": { "StrictCsp": true }` in `appsettings.json`) adds the recommended policy with a nonce
  per request to each response (`samples/Phydelta.Ph4Blazor.Demo/Seguridad/DemoCsp.cs`), and `App.razor` passes the nonce to
  `ThemeHead` and `ImportMap`. Its `img-src` adds the tile servers of the `/mapas` page (`DemoCsp.TileServers`: OpenStreetMap
  and CARTO). `Demo__CspStyleAttributes=false` also removes `style-src-attr`.
- Locally: `Demo__StrictCsp=true dotnet run --project samples/Phydelta.Ph4Blazor.Demo`; in Docker:
  `DEMO_STRICT_CSP=true docker compose up -d` ([docker.md](docker.md)).
- Verified by `tests/Phydelta.Ph4Blazor.Demo.Tests`:
  - `Http/CspHttpTests` (in CI): the header, a different nonce on each request and the two inline scripts with that nonce,
    with no `on*` handlers.
  - `E2E/CspE2ETests` (Playwright, skipped without a browser): the main pages in Static SSR, Server, WebAssembly and Auto
    **without any violation** (`securitypolicyviolation` event and console), and stacked modals.
  - `CspWithoutAttributesE2ETests`, without `style-src-attr`: opening and stacking modals, animating a `Collapse` and placing a
    tooltip adds no violation.
  - `E2E/CalendarE2ETests` (`CalendarCspE2ETests`): the `/apps/calendario` page with FullCalendar, switching views and
    opening the detail of an event, **without any violation**.

## For new components

- Do not generate `style` attributes with fixed values or from a small set: ask the provider for a class (`p4b-*` in
  `ph4blazor.css` and `ph4blazor-compat.css`, see [components.md](components.md#3-if-the-component-needs-new-classes-extend-the-provider)).
- Values that the browser computes (positions, sizes, animations): by CSSOM from the component's JS module.
- Continuous values that come from a parameter (percentages, URLs): `style` attribute, documented in `<remarks>` and in this
  document's table.
- No inline scripts nor `on*` handlers: `.razor.js` modules.
