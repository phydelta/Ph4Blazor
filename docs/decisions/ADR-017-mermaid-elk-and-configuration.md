# ADR-017 · MermaidDiagram: the application supplies ELK, and the configuration written in the diagram is bounded

- **Status:** Accepted (2026-12-06, issues #132 and #137)
- **Related:** [ADR-015](ADR-015-license-and-publishing.md) (MIT license of the public packages),
  [ADR-010](ADR-010-tinymce-editor.md) (TinyMCE, the same pattern: the application hosts the library), #126
  (MermaidDiagram).

## Context

**ELK (#132).** Mermaid 12 lays out by default with ELK (Eclipse Layout Kernel), an engine that reduces crossings, draws
orthogonal edges and respects subgraphs better than `dagre`. Its JavaScript version, `elkjs`, is licensed under
**EPL-2.0** (or GPL-3.0): a weak per-file *copyleft*, compatible with distributing it, but it requires including its
license and offering the source if it is modified. It also weighs more than 2 MB. In #126 it was left out of the
`Phydelta.Ph4Blazor.Integrations.Diagrams` package (the script replaces its fragment with one that throws an error) and
`layout: 'dagre'` was set. It remained to decide whether to offer it.

**Configuration of the diagram (#137).** A Mermaid text can change the configuration with an `%%{init: …}%%` directive or
with the `config` key of its frontmatter. By default Mermaid protects only six keys (its `secure` list): `secure`,
`securityLevel`, `startOnLoad`, `maxTextSize`, `suppressErrorRendering` and `maxEdges`. With the rest, an untrusted text
(written by a user or by an agent) can re-enable HTML labels (`htmlLabels`), change the DOMPurify configuration
(`dompurifyConfig`) or inject CSS (`themeCSS`). The last one weighs more with the component, because Mermaid's styles go
into **adopted** style sheets, which `style-src` does not reach. S-Brain was filtering the text on its own until the
component resolved it.

Mermaid applies the directives and the frontmatter `config` with its `sanitize` function, which removes the `secure`
keys **at any depth** (`htmlLabels` also removes `flowchart.htmlLabels`), plus those that start with `__` and values with
`<`, `>` or `url(data:`.

## Decision

### ELK: option 3, the application hosts it

- The package **still has no ELK** and remains MIT only; by default it lays out with `dagre`.
- `MermaidDiagramOptions.LayoutLoaders` (optional registration `AddPh4Blazor().AddMermaidDiagrams(o => …)`) receives paths
  to ES modules whose default export is a list of Mermaid *layout loaders*, like the ESM of `@mermaid-js/layout-elk`.
  The component's module imports them once and registers them with `mermaid.registerLayoutLoaders`, which replaces the ELK
  fragment that throws the error.
- `MermaidDiagramOptions.Layout` (global) and the `MermaidDiagram.Layout` parameter choose the default layout (`dagre`);
  a diagram can request its own (`layout: elk`) if it is allowed to configure itself.
- `scripts/actualizar-mermaid-elk.mjs` copies `@mermaid-js/layout-elk` (minified ESM, `.mjs` → `.js`, with the licenses of
  its dependencies) into the folder given to it; by default, into the demo (`wwwroot/lib/mermaid-layout-elk`), which
  versions it and registers it the same way it does with TinyMCE. Whoever hosts ELK complies with its license.

Discarded: not offering it (large diagrams look worse and there is no way out) and including it in the package (the
package would stop being MIT only, would weigh 2 MB more, and consumers would inherit the EPL obligations without
knowing it).

### Configuration written in the diagram: safe by default

1. **Protected keys.** The component gives Mermaid the extended `secure` list: Mermaid's six
   (`MermaidDiagramOptions.MermaidBuiltInSecureKeys`) plus `htmlLabels`, `dompurifyConfig`, `themeCSS`, `fontFamily`,
   `altFontFamily` and `logLevel` (`DefaultSecureKeys`), plus any the application adds (`SecureKeys`). The colors and the
   font of the theme arrive through `themeVariables` from the component, so the diagram does not need to change them.
2. **Labels as SVG text** (`htmlLabels: false`, configurable with `MermaidDiagramOptions.HtmlLabels`). Besides security,
   the exported SVG looks the same outside the browser (no `foreignObject`).
3. **Configurable limits**: `MaxTextSize` and `MaxEdges` (Mermaid's defaults if not given).
4. **`AllowDiagramConfiguration = false`** (global or per component): the module removes the directives from the text and,
   from the frontmatter, everything except `title` and `displayMode`, **keeping the number of lines** (errors still point
   to the right line). For texts that are not trusted.
5. `securityLevel` is always `strict`: there is no option to relax it.

## Consequences

- New, backward-compatible API in the package: `MermaidDiagramOptions`, `AddMermaidDiagrams`, `MermaidDiagram.Layout` and
  `MermaidDiagram.AllowDiagramConfiguration`. It goes into 1.2.0.
- **The default look changes**: labels go from HTML to SVG text. Whoever prefers HTML sets `HtmlLabels = true` (they are
  still sanitized by DOMPurify with `securityLevel: 'strict'`).
- Diagrams that used `%%{init}%%` to change the font or to add CSS stop doing so; the rest of the configuration (curves,
  theme, `themeVariables`, layout…) keeps working except with `AllowDiagramConfiguration = false`.
- The protection depends on Mermaid's `sanitize` and on how it recognizes directives and frontmatter: when updating
  Mermaid, `E2E/MermaidE2ETests` must be run (`TextConfiguration_DoesNotChangeProtectedKeys` and
  `Elk_RegisteredByApp_DrawsWithoutErrors`).
- A version of `@mermaid-js/layout-elk` must be compatible with the Mermaid version in the package (its *peer dependency*):
  when Mermaid moves to a new major version, the demo's version must also be updated.
