# Third-party notices · Phydelta.Ph4Blazor.Charts

This package includes third-party material under its own licenses.

## Apache ECharts 6.1.0

- Source: npm package [`echarts`](https://www.npmjs.com/package/echarts) (<https://echarts.apache.org>).
- Use: the browser ESM `dist/echarts.esm.min.mjs` (self-contained: includes zrender and tslib), served as
  `_content/Phydelta.Ph4Blazor.Charts/vendor/echarts/echarts.js` without changes (only the source map comment is removed
  and a header with the version and the license is added), and the translations `lib/i18n/langXX.js`, served as
  `vendor/echarts/i18n/langXX.js`. The component's module (`EChart.razor.js`) imports them on demand.
- Update: `node scripts/actualizar-echarts.mjs [--version x.y.z]`.
- License: **Apache License 2.0**. Copyright 2017-2026 The Apache Software Foundation. Full text in
  `staticwebassets/vendor/echarts/LICENSE.txt` and notice in `NOTICE.txt`.
- Also includes (within `echarts.js`):
  - **zrender** (BSD-3-Clause, Baidu Inc.), the drawing library of ECharts: text in
    `staticwebassets/vendor/echarts/LICENSE-zrender.txt`.
  - **tslib** (0BSD, Microsoft Corporation): text in `staticwebassets/vendor/echarts/LICENSE-tslib.txt`.
  - Parts of **d3** (BSD-3-Clause, Mike Bostock): text in `staticwebassets/vendor/echarts/LICENSE-d3.txt`.
