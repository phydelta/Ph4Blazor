# ADR-010 · Editor: own wrapper for TinyMCE 8, provided by the application (no TinyMCE in the package)

- **Status:** Proposed (2026-11-12, issue #35)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Makes concrete:** [ADR-003](ADR-003-javascript-replacement.md) (TinyMCE "wrapped by interop" in
  `Integrations.Editor`) and [ADR-004](ADR-004-packaging.md) (optional package). Provisional number: it will be
  renumbered when M6 is integrated.

## Context

The Phoenix theme template sets up TinyMCE 7 on `textarea[data-tinymce]`: no menu or status bar, a fixed bar (undo,
format, alignment, lists, link), `content_style` with the theme colors and a listener that re-injects styles when
switching to dark; the look is adjusted by `plugins/_tinymce.scss`. The issue asks for TinyMCE 8 with a configurable
`license_key`, `@bind-Value`, `EditForm` validation with the theme classes, read-only mode, a configurable bar, the theme
skin (light and dark), a demo without CDN and with the strict CSP, and a `<textarea>` in Static SSR.

Two questions:

1. **Official package `TinyMCE.Blazor` or own wrapper.**
2. **License.** TinyMCE 7+ is GPLv2+ or commercial (`license_key: 'gpl'` or a key; without a key, TinyMCE 8 disables the
   editor). The packages are published to a private feed, but we do not want a NuGet reference to bring GPL code into an
   application without its author deciding so.

## Options

### Official package `TinyMCE.Blazor` (MIT)

- Loads TinyMCE from Tiny Cloud (CDN, with `ApiKey`) by default, or from `ScriptSrc`/the NuGet package `TinyMCE` (which
  brings all of TinyMCE: GPL inside the NuGet).
- Its script has to be added to the page by hand; it is not an `InputBase`: no `EditContext`/`FieldCssClassProvider`, no
  `FormField` (`id`, `aria-describedby`), no `name` for Static SSR, and no degradation (in Static SSR it paints nothing
  usable).
- It does not follow `ThemeState`, and its usual `content_style` clashes with `style-src` without `'unsafe-inline'`.
- On top of that, all of this would have to be adapted anyway: little saving and one more dependency.

### Own wrapper (chosen)

An `InputBase<string?>` (`Ph4InputBase`) with a placed JS module of ~250 lines, in the style of the rest of the library
(ADR-002, ADR-003).

### Where TinyMCE lives

- **(a)** Copied into the package (`wwwroot/vendor/tinymce` with its `license.md`) and `license_key: 'gpl'` by default.
  Zero configuration, but any application that references the package distributes TinyMCE and accepts the GPL by default
  (exactly what we do not want), ~3 MB per package and the TinyMCE version tied to the library's version.
- **(b)** The application provides it (configurable path to `tinymce.min.js`, self-hosted, no CDN by default); the package
  only brings the wrapper and the skin.
- **(c)** A combination: (b) plus a separate package `…Editor.TinyMce` with the GPL copy. More packages and versions to
  maintain in order to save one copy of a folder.

## Decision

1. **Own wrapper**: `TinyMceEditor : Ph4InputBase<string?>`, in `Ph4Blazor.Integrations.Editor`.
2. **Option (b)**: the package **does not contain TinyMCE**. `AddPh4Blazor().AddTinyMceEditor(o => …)` configures
   `TinyMceEditorOptions`: `ScriptPath` (default `lib/tinymce/tinymce.min.js`, relative to `<base href>`),
   `LicenseKey` (**with no default value**: the application writes `"gpl"` or its commercial key; without it TinyMCE warns
   and disables the editor) and `Languages` (packages in `langs/`, chosen by the interface culture). To host it,
   `scripts/actualizar-tinymce.mjs` is provided (following the pattern of `actualizar-floating-ui.mjs`: `npm install --ignore-scripts` in a temporary folder and copying of the minified files that are loaded, with `license.md`,
   `notices.txt` and the languages from `tinymce-i18n`), which the demo uses for its versioned copy in
   `samples/Ph4Blazor.Demo/wwwroot/lib/tinymce` (the demo is not published as a package).
3. **Markup**: a container (`IStyleProvider.RichTextEditor()`, `p4b-editor`) with a `<textarea>`
   (`FormInput(size)`, the label's `id`, `name`, `aria-describedby`, `aria-invalid`). This is what is painted in Static SSR
   and during prerendering; with interactivity, TinyMCE is created on it (`target`) in `OnAfterRenderAsync(firstRender)`
   and hides it. If TinyMCE does not load, the `<textarea>` remains bound (`@onchange`).
4. **Value**: TinyMCE's `change`/`undo`/`redo`/`blur` (and with `Immediate`, `input` with a wait) → .NET; .NET calls
   `setContent` only if the value changes from outside (no echo). `ReadOnly`, `Disabled` and the validation state are
   applied on the fly (`mode.set`, `options.set('disabled')`, `aria-invalid`); the bar, plugins, menus, height, language,
   light/dark and RTL recreate the editor (TinyMCE only reads them when it starts).
5. **Look**: CSS **of the package**, not of the themes (`tinymce-skin.css`, derived from third-party styles, see
   THIRD-PARTY-NOTICES.md; variables `--p4b-theme-*` with a fallback to `--bs-*`, so it works for both themes), which the
   module links the first time. Skin `oxide`/`oxide-dark` and content `default`/`dark` according to `ThemeState.IsDark`.
   The content (iframe) uses `tinymce-content.css` with `--p4b-editor-*` properties that the module copies from the active
   theme **via CSSOM** (instead of `content_style`, which is a `<style>`), and copies again when the attributes of the
   `<html>` change.

## Consequences

- Referencing the package does not distribute GPL code: the application decides the license and hosts TinyMCE. In
  exchange there is an installation step (copying the folder and registering the path and the license), documented in
  the package's README.
- No CDN by default. With the CSP in `docs/csp.md` no new directive is needed: verified in the demo with
  `Demo__StrictCsp=true` on Server, WebAssembly and Auto (Chromium) with no violations (details in `docs/csp.md`).
- The TinyMCE version is chosen by the application (8.x tested with 8.10.2); the module uses the public API of
  TinyMCE 7.6+/8 (`target`, `license_key`, `mode`, `options.set('disabled')`).
- Recreating the editor when switching to dark loses the undo history (rare: it is a user action).
- The value is unsanitized HTML: the component and the README document it.
- bUnit tests with the simulated JS; the real integration (loading, writing, dark mode, CSP) was checked with Playwright
  against the demo.
