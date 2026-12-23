# ADR-013 · Code editor: CodeMirror 6 packaged with its own bundle and base styles authorized with a nonce

- **Status:** Proposed (2026-11-12, issue #68)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Related:** [ADR-003](ADR-003-javascript-replacement.md) (wrapped JS libraries),
  [ADR-004](ADR-004-packaging.md) (`Integrations.*` packages), [csp.md](../csp.md).

## Context

S-Brain needs a plain-text editor (Markdown with preview, YAML headers), with highlighting, autocompletion of
`[[enlaces]]`/`[@citas]` served from C#, and errors per line. The Phoenix theme template has nothing similar (its
editor is TinyMCE, WYSIWYG). The issue fixes CodeMirror 6 (MIT), with no CDN and no npm step in the build. Three
problems:

1. **Distribution.** CodeMirror 6 is about 20 ESM modules (`@codemirror/*`, `@lezer/*`, `style-mod`…) that are imported
   with bare specifiers (`import … from "@codemirror/state"`). The browser does not resolve them without an *import
   map*, and copying them loose (as with Floating UI) would force rewriting the imports in every file and registering
   an import map that the application does not control (Blazor already generates its own with `<ImportMap />`).
2. **Size.** `markdown()` from `@codemirror/lang-markdown` imports `@codemirror/lang-html` (which brings CSS and
   JavaScript) for embedded HTML: the bundle goes from about 460 KB to about 620 KB minified.
3. **CSP.** CodeMirror injects its base styles at runtime with `style-mod`. In a document (not in a *shadow root*) it
   uses a `<style>` element, which `style-src 'self'` blocks: the editor is left unstyled.

## Decision

- **Optional package of our own** `Ph4Blazor.Integrations.CodeEditor` (the core does not depend on CodeMirror), with our
  own wrapper (`CodeEditor`, inherits from `FormControlBase<string?>`) and not a third-party NuGet package: none of
  them meets at the same time "no CDN", theme through CSS variables, autocompletion from C# and degradation in Static
  SSR.
- **A single own ESM bundle** generated with esbuild by `scripts/actualizar-codemirror.mjs`: it downloads pinned
  versions with `npm install --ignore-scripts` into a temporary directory, bundles an entry that re-exports only what
  `CodeEditor.razor.js` uses, and writes `wwwroot/vendor/codemirror/codemirror.js` (with a header listing the versions)
  and `LICENSE.txt` (licenses of the packages that went in, all MIT; the script fails if any is not MIT, if the bundle
  imports anything, or if it uses `eval`). The result **is versioned**; there is no npm in the build or in the CI,
  the same as with Floating UI.
- **Markdown without embedded HTML**: `markdownLanguage` (CommonMark + GFM) and `markdownKeymap` are used, and the
  component mounts the `LanguageSupport`; HTML inside the Markdown is not highlighted. It saves about 160 KB.
- **Styles**: colors, typography and highlighting (`tok-*` classes with our own `tagHighlighter`) go in the package's
  isolated CSS, with the theme variables (`--p4b-theme-*` with `--bs-*` as fallback), so they follow the theme and dark
  mode without injecting anything; `ThemeState` only activates `EditorView.darkTheme` for CodeMirror's base values. The
  CodeMirror **base styles** are left as they are and authorized with a **nonce** (`EditorView.cspNonce`), which the
  component takes from the `Nonce` parameter or from `<meta property="csp-nonce" nonce="…">` (Vite's convention). The
  recommended CSP for anyone using the editor becomes `style-src 'self' 'nonce-{nonce}'` (without `'unsafe-inline'`);
  the demo applies it.
- **Static SSR**: a `<textarea>` (`InputTextArea`) with the `name` from `@bind-Value`, which is sent with the form.

## Discarded alternatives

- **Copying the loose modules with an import map**: fragile (dozens of files and internal paths that change between
  versions) and clashes with Blazor's `<ImportMap />`.
- **Mounting the editor in a *shadow root*** so that `style-mod` uses `adoptedStyleSheets` (not subject to
  `style-src`): the page's CSS (theme, `::deep`) does not reach it, the `<label for>` cannot reach the editable area,
  and tooltips and panels stay inside the shadow. More complexity to avoid a nonce that the application already
  generates for scripts.
- **Extracting the base styles to a static `.css` file**: `style-mod` generates class names at runtime (`ͼ1`, `ͼ2`…)
  and CodeMirror offers no mode without injection; we would have to maintain a patch.
- **Monaco**: much heavier, with *workers* (more CSP directives) and poor mobile support.

## Consequences

- Updating CodeMirror means running the script, reviewing the diff (bundle and licenses), updating
  `THIRD-PARTY-NOTICES.md` and testing (`E2E/CodeEditorE2ETests`).
- Applications with a strict CSP that use the editor must add the nonce to `style-src` and publish it (documented in
  `docs/csp.md`). Without it the editor is not styled and the browser logs violations.
- The bundle (about 460 KB minified, about 150 KB with gzip/brotli from `MapStaticAssets`) is only downloaded on pages
  with an interactive editor, after the first render.
