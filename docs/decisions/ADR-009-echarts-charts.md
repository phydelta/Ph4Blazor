# ADR-009 · Charts: own wrapper for Apache ECharts

- **Status:** Proposed (2026-11-12, issue #34)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Plan:** section 3.3 (the "echarts" row) and [ADR-003](ADR-003-javascript-replacement.md) (wrapped by interop)

## Context

ADR-003 decided to wrap ECharts 6 via interop in the optional package `Ph4Blazor.Charts`. What remained to be decided was
how: use a third-party NuGet package (Blazor-ApexCharts, Plotly.Blazor, BlazorECharts…) or write the wrapper; how to
bring ECharts to the application; how to express the options (ECharts has hundreds) in C#, and how to apply the colors of
the active theme (which in the Phoenix theme template come from `getColor()` with the CSS variables at each
initialization).

## Decision

1. **Own wrapper** (`EChart`) and not a third-party package: the existing ones use another library (ApexCharts, Plotly),
   load from a CDN, serialize with reflection (they are not safe with trimming/AOT) or do not follow the theme or the
   strict CSP (`docs/csp.md`). The wrapper is small: a placed module (`EChart.razor.js`) and a component.
2. **ECharts copied into the package** (`wwwroot/vendor/echarts/echarts.js`, the self-contained minified ESM, and the
   translations `i18n/langXX.js`), updated with `scripts/actualizar-echarts.mjs` like Floating UI: the result is
   versioned and the build does not use npm. It is loaded on demand at the first interactive render (~1.1 MB, compressed
   by `MapStaticAssets`). A custom build by chart type is discarded: it would require a packaging step.
3. **Options: minimal typed model + JSON.** `EChartOptions` types the common elements (title, tooltip, legend, grid, axes,
   series, graphs) and each object carries `Extra` (`JsonObject`) for everything else; `EChartOptions.FromJson` accepts a
   whole object. It is serialized with a generated `System.Text.Json` context and passed as JSON text through the
   interop (neither Blazor's reflection-based serialization nor anonymous objects, except with `FromObject`, marked
   `RequiresUnreferencedCode`). Typing all of ECharts is not attempted: it would be enormous and would always lag behind.
4. **What is not JSON is resolved in the browser**: the colors are CSS strings with `var(--…)` (`ChartColors`), which the
   module converts to `rgb()` with a probe element; the functions (formatters, positions) are `p4b:…` names
   (`ChartFunctions`) from a registry in the module, with those of the template examples and extensible from the
   application (`registerFunction`). This way no `eval` is needed and it works with the strict CSP.
5. **Theme**: an ECharts theme built with the variables of the active theme (`--p4b-theme-*` or `--bs-*`), which is
   recalculated with `chart.setTheme()` (ECharts 6) when the scheme changes; the component follows `ThemeState` and the
   module observes `data-bs-theme`. The module keeps the unresolved options to resolve the colors again.

## Consequences

- No new NuGet dependencies; `Charts` remains trimmable and AOT-compatible.
- Complex options are written in JSON (or in `Extra`), without help from the compiler; the ECharts documentation applies
  as is.
- Arbitrary functions in the options are not possible from C#: they have to be registered in JS.
- The ECharts updates must be watched (Apache 2.0, with zrender BSD-3 and parts of d3) and the script repeated.
