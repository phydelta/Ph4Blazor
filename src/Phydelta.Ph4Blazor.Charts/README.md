# Phydelta.Ph4Blazor.Charts

Charts for `Phydelta.Ph4Blazor` with **Apache ECharts 6** (bundled in the package: no CDN or npm). The `EChart`
component takes typed and JSON options, keeps the chart theme in sync with the light/dark `ThemeState`, updates
incrementally, raises events to .NET and supports GeoJSON maps. Requires interactivity (Server, WebAssembly or Auto);
in Static SSR it renders an empty placeholder or the fallback content you pass.

```razor
@using Phydelta.Ph4Blazor.Charts

<EChart Options="_options" Height="20rem" AriaLabel="Sales per month" OnClick="OnChartClick" />

@code {
    private readonly EChartOptions _options = new()
    {
        Tooltip = new() { Trigger = "axis", Formatter = ChartFunctions.Tooltip },
        XAxis = [new() { Type = "category", Data = ["Jan", "Feb", "Mar"] }],
        YAxis = [new() { Type = "value" }],
        Series = [new() { Type = EChartSeriesType.Bar, Data = EChartData.From([120.0, 200, 150]),
                          ItemStyle = new() { ["color"] = ChartColors.Primary } }],
    };

    private void OnChartClick(EChartEventArgs e) => Console.WriteLine($"{e.Name}: {e.Value}");
}
```

- Anything not typed goes as JSON: `Extra` on every object, or `EChartOptions.FromJson("""{ … }""")`.
- Theme colors: `ChartColors` (`var(--…)`, recomputed in dark mode). Named formatters: `ChartFunctions`.
- Theming: the chart theme (palette, axes, grid, legend, tooltip…) reads the `--p4b-chart-*` custom properties
  (`--p4b-chart-color-1`…`-6`, `-text`, `-text-muted`, `-axis-line`, `-split-line`, `-split-line-type`,
  `-axis-label-margin`, `-tooltip-bg`, `-tooltip-padding-x`…; the full list is `chartTokens` in `EChart.razor.js`).
  Without them it uses `--p4b-theme-*`, falling back to `--bs-*`.
- Update without recreating the chart: assign a new `Options` instance, or call `SetOptionAsync` with what changed
  (series with an `Id`).
- Maps: `Maps="[EChartMap.FromUrl("world", "data/world.json")]"` or `RegisterMapAsync`.

Third-party licenses in `THIRD-PARTY-NOTICES.md` (Apache ECharts: Apache 2.0).
