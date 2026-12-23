# Third-party notices · Phydelta.Ph4Blazor.Integrations.Diagrams

This package includes third-party material under its own licenses.

## Mermaid 12.4.1

- Source: npm package [`mermaid`](https://www.npmjs.com/package/mermaid) (<https://mermaid.js.org>).
- Use: the minified ESM for browsers (`dist/mermaid.esm.min.mjs` and its fragments `dist/chunks/mermaid.esm.min/*.mjs`),
  served as `_content/Phydelta.Ph4Blazor.Integrations.Diagrams/vendor/mermaid/mermaid.js` and `vendor/mermaid/chunks/*.js`.
  Only what is essential changes: the file extension (`.js`) and the relative imports between them; the source maps are
  removed and a header with the version and the license is added. The component's module (`MermaidDiagram.razor.js`)
  imports them; each diagram type is loaded on demand.
- **Not included**: the ELK layout engine (elkjs, EPL-2.0 or GPL-3.0): its fragment is replaced by a module that throws
  an error, so `layout: elk` is not available unless the application hosts ELK and registers it
  (`MermaidDiagramOptions.LayoutLoaders`, ADR-017): then the application complies with its license. The fragments that
  only ELK used are not included either.
- Update: `node scripts/actualizar-mermaid.mjs [--version x.y.z]`.
- License: **MIT**. Copyright (c) 2014 - 2022 Knut Sveidqvist. Full text in `staticwebassets/vendor/mermaid/LICENSE.txt`;
  Mermaid's own notices, in `THIRD_PARTY_NOTICES.txt`.
- Also includes (within the fragments) its dependencies, each with its license in
  `staticwebassets/vendor/mermaid/licenses/` and an index in `licenses/README.txt`:
  - **MIT**: Cytoscape (and cose-bilkent, fcose, cose-base, layout-base), dagre-d3-es, KaTeX, khroma, marked, roughjs, stylis,
    Day.js, es-toolkit, @iconify/utils, @braintree/sanitize-url, @upsetjs/venn.js, @mermaid-js/parser, Langium and others.
  - **ISC**: d3 and its modules, among others.
  - **BSD-3-Clause**: d3-sankey, d3-array 2, d3-path 1, d3-shape 1, d3-ease and rw.
  - **Apache-2.0**: Chevrotain and its modules.
  - **DOMPurify** (dual license MPL-2.0 or Apache-2.0): used under **Apache-2.0**.
  - **Unlicense**: robust-predicates.
