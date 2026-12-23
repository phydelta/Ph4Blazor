# Third-party notices · Ph4Blazor

This package includes third-party material under its own licenses.

## Floating UI 1.8.0 (`@floating-ui/dom` and `@floating-ui/core`)

- Source: npm packages [`@floating-ui/dom`](https://www.npmjs.com/package/@floating-ui/dom) and
  [`@floating-ui/core`](https://www.npmjs.com/package/@floating-ui/core) (<https://floating-ui.com>).
- Use: the browser ESM `dist/floating-ui.dom.browser.min.mjs` and `dist/floating-ui.core.browser.min.mjs`
  (which already include `@floating-ui/utils`), served as `_content/Phydelta.Ph4Blazor/vendor/floating-ui/floating-ui.dom.js`
  and `floating-ui.core.js`. Only the specifier `"@floating-ui/core"` is changed to the relative path and a header with
  the version and the license is added. The popup support module (`js/overlay.js`) imports them.
- Update: `node scripts/actualizar-floating-ui.mjs [--version x.y.z]`.
- License: **MIT**. Copyright (c) 2021-present Floating UI contributors. Full text in
  `staticwebassets/vendor/floating-ui/LICENSE.txt`.

## Feather

- Source: [Feather](https://feathericons.com) (<https://github.com/feathericons/feather>).
- Use: some icons (for example `settings`, `sliders`, `x`, `rotate-ccw`, `chevron-*`) copied as inline SVG in the
  components, so that the core does not depend on `Phydelta.Ph4Blazor.Icons`.
- License: **MIT**. Copyright (c) 2013-2023 Cole Bemis.
