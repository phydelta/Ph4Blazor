# Third-party notices · Phydelta.Ph4Blazor.Integrations.Gantt

This package includes third-party material under its own licenses.

## DHTMLX Gantt 10.1.2 (Community Edition)

- Source: npm package [`dhtmlx-gantt`](https://www.npmjs.com/package/dhtmlx-gantt) (<https://dhtmlx.com/docs/products/dhtmlxGantt/>).
  Only the Community Edition, published under the MIT license since version 10; the features of the PRO edition
  (automatic scheduling, critical path, resources, work calendars, baselines…) are not in the package.
- Use: the ES module `codebase/dhtmlxgantt.es.js`, served as
  `_content/Phydelta.Ph4Blazor.Integrations.Gantt/vendor/dhtmlx-gantt/dhtmlxgantt.js` without the source map comment;
  and the stylesheet `codebase/dhtmlxgantt.css` as `dhtmlxgantt.css`, without the `@font-face` rules for the Inter font
  (they were downloaded from Google Fonts: the component uses the theme's font) and with the icon font, which was in a
  `data:` URL, as `dhx-gantt-icons.woff2`. The component's module (`GanttChart.razor.js`) imports and links them.
- Update: `node scripts/actualizar-dhtmlx-gantt.mjs [--version 10.x.y]` (only branch 10). The script checks the SHA-512
  fingerprint of the package (the npm `dist.integrity`) against the one recorded for each reviewed version.
- License: **MIT**. Copyright (c) 2026 XB Software. Full text in `staticwebassets/vendor/dhtmlx-gantt/LICENSE.md`.
