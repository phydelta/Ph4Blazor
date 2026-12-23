# Third-party notices · Phydelta.Ph4Blazor.Integrations.CodeEditor

This package includes third-party material under its own licenses.

## CodeMirror 6

- Source: npm packages of [CodeMirror 6](https://codemirror.net) (<https://github.com/codemirror>) and their dependencies:
  `@codemirror/autocomplete` 6.20.4, `@codemirror/commands` 6.11.1, `@codemirror/lang-json` 6.0.2,
  `@codemirror/lang-markdown` 6.5.2, `@codemirror/lang-yaml` 6.1.3, `@codemirror/language` 6.13.1,
  `@codemirror/lint` 6.9.7, `@codemirror/search` 6.7.2, `@codemirror/state` 6.7.6, `@codemirror/view` 6.43.15,
  `@lezer/common` 1.5.7, `@lezer/highlight` 1.2.5, `@lezer/json` 1.0.3, `@lezer/lr` 1.4.13, `@lezer/markdown` 1.8.3,
  `@lezer/yaml` 1.0.4, `@marijn/find-cluster-break` 1.0.4, `crelt` 1.0.7, `style-mod` 4.1.5 and `w3c-keyname` 2.2.8.
- Use: a single minified ESM module generated with esbuild from those packages (without changes to their code), served
  as `_content/Phydelta.Ph4Blazor.Integrations.CodeEditor/vendor/codemirror/codemirror.js`, with a header listing the
  packages, their versions and the license. The component's module (`CodeEditor.razor.js`) imports it.
- Update: `node scripts/actualizar-codemirror.mjs` (versions pinned in the script itself).
- License: **MIT** (all packages). Copyright (C) 2016-2024 by Marijn Haverbeke and others (some packages,
  also Arun Srinivasan). Full texts, grouped by package, in `staticwebassets/vendor/codemirror/LICENSE.txt`.
