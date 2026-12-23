using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// Apache ECharts 6 chart (<see href="https://echarts.apache.org"/>) with the theme's look.
/// </summary>
/// <remarks>
/// <para><b>Options.</b> <see cref="Options"/> (minimal typed model + JSON, see <see cref="EChartOptions"/>). When
/// the <b>instance</b> of <see cref="Options"/> changes, it is applied with <c>setOption</c>, merging with the previous one
/// (<see cref="NotMerge"/> to replace): the chart is not re-created. To update without going through the
/// parameters (real-time data, a graph of thousands of nodes), use <see cref="SetOptionAsync(EChartOptions, bool, bool, IReadOnlyList{string}?)"/>
/// with only what changes; series with an <see cref="EChartSeries.Id"/> are replaced by id. Modifying the same object
/// without assigning a new one is not detected.</para>
/// <para><b>Theme.</b> With <see cref="ApplyTheme"/> (default), the chart uses an ECharts theme with the colors of the
/// active theme (palette, axes, grid, legend, and tooltip) and
/// the colors from <see cref="ChartColors"/> that the options carry. Both are recalculated when switching between light and
/// dark: the component follows <see cref="ThemeState"/>, and the JS module follows the <c>data-bs-theme</c> attribute of
/// <c>&lt;html&gt;</c>.</para>
/// <para><b>JavaScript.</b> The co-located module <c>EChart.razor.js</c> and ECharts (copied into the package,
/// <c>_content/Phydelta.Ph4Blazor.Charts/vendor/echarts/echarts.js</c>; see <c>scripts/actualizar-echarts.mjs</c>) are loaded
/// on the first interactive render, never during prerendering. The size follows the container (<c>ResizeObserver</c>). Without
/// <c>eval</c> or inline scripts: it works with the strict CSP of <c>docs/csp.md</c>.</para>
/// <para><b>Render modes.</b> It requires interactivity. In <b>Static SSR</b> it does not load JS: it paints an empty placeholder of the
/// same size (with <see cref="Label"/>) or, if there is <see cref="ChildContent"/>, that alternative content visible (for example
/// a table with the data). During prerendering it paints the same markup as the interactive version (the empty container), and the
/// chart appears when interactivity arrives. With interactivity, <see cref="ChildContent"/> is hidden from the
/// view and available to screen readers.</para>
/// <para><b>Accessibility.</b> The canvas is <c>role="img"</c> with <see cref="AriaLabel"/> (by default, "Chart" (es: "Gráfico")). With
/// <see cref="AutoDescription"/>, ECharts generates a description with the series and the data (in the UI language). For the full data,
/// use <see cref="ChildContent"/> with a table.</para>
/// </remarks>
public sealed partial class EChart : Ph4ComponentBase, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor.Charts/EChart.razor.js";
    internal const string CreateFunction = "create";
    internal const string SetOptionFunction = "setOption";
    internal const string RefreshThemeFunction = "refreshTheme";
    internal const string ResizeFunction = "resize";
    internal const string SetLoadingFunction = "setLoading";
    internal const string SetEventsFunction = "setEvents";
    internal const string DispatchActionFunction = "dispatchAction";
    internal const string ClearFunction = "clear";
    internal const string RegisterMapFunction = "registerMap";
    internal const string DisposeFunction = "dispose";

    internal const string ClickEvent = "click";
    internal const string LegendSelectChangedEvent = "legendselectchanged";

    private readonly List<PendingOption> _pending = [];
    private ElementReference _host;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private bool _attaching;
    private volatile bool _disposed;
    private bool _themeSubscribed;
    private bool _lastDark;
    private object? _sentOptions;
    private bool? _sentLoading;
    private string? _sentEvents;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private ThemeState ThemeState { get; set; } = default!;

    /// <summary>
    /// Options of the chart. Assigning a new instance applies them with <c>setOption</c> (merge, unless
    /// <see cref="NotMerge"/>); <see langword="null"/> empties the chart.
    /// </summary>
    [Parameter] public EChartOptions? Options { get; set; }

    /// <summary>
    /// Whether the new options in <see cref="Options"/> replace the previous ones (<c>notMerge</c>) instead of merging.
    /// </summary>
    [Parameter] public bool NotMerge { get; set; }

    /// <summary>
    /// Height of the chart (<c>"400px"</c>, <c>"20rem"</c>, <c>"50vh"</c>). If no value, 300 px (or whatever your CSS gives the
    /// container class, for example <c>Class="h-100"</c>).
    /// </summary>
    /// <remarks>It is emitted as a <c>style</c> attribute (continuous value: it needs <c>style-src-attr 'unsafe-inline'</c> under a
    /// strict CSP; without it, use your own class with the height).</remarks>
    [Parameter] public string? Height { get; set; }

    /// <summary>Whether the library's ECharts theme (colors of the active theme) is applied. Default: yes.</summary>
    [Parameter] public bool ApplyTheme { get; set; } = true;

    /// <summary>Drawing engine (only read when the chart is created).</summary>
    [Parameter] public EChartRenderer Renderer { get; set; }

    /// <summary>Shows the ECharts loading indicator (<c>showLoading</c>).</summary>
    [Parameter] public bool Loading { get; set; }

    /// <summary>Text of the loading indicator. If no value, the localized text (<see cref="Ph4TextKeys.ChartLoading"/>).</summary>
    [Parameter] public string? LoadingText { get; set; }

    /// <summary>
    /// Accessible name of the chart. If no value, the localized text (<see cref="Ph4TextKeys.ChartLabel"/>). If
    /// <see cref="AutoDescription"/> is active, ECharts replaces it with its description.
    /// </summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>
    /// Whether ECharts generates the chart's accessible description (<c>aria.enabled</c> option: title, series, and first
    /// data, in the UI language). It is only read when the chart is created.
    /// </summary>
    [Parameter] public bool AutoDescription { get; set; }

    /// <summary>
    /// GeoJSON maps that are registered before the options are applied (<c>map</c> series and <c>geo</c> component). They are only
    /// read when the chart is created; to register one later, use <see cref="RegisterMapAsync"/>.
    /// </summary>
    [Parameter] public IReadOnlyList<EChartMap>? Maps { get; set; }

    /// <summary>
    /// Alternative content: in Static SSR it is shown in place of the chart; with interactivity it is hidden from the view
    /// for screen readers (for example a table with the data).
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Click on an element of the chart (a bar, a sector, a node, or an edge of a graph…).</summary>
    [Parameter] public EventCallback<EChartEventArgs> OnClick { get; set; }

    /// <summary>Change of the legend selection (<c>legendselectchanged</c>).</summary>
    [Parameter] public EventCallback<EChartLegendSelectChangedEventArgs> OnLegendSelectChanged { get; set; }

    /// <summary>
    /// Other ECharts events that are listened to and arrive at <see cref="OnEvent"/> (<c>dblclick</c>, <c>mouseover</c>,
    /// <c>datazoom</c>, <c>legendselected</c>…). Each one crosses the interop: do not request very frequent events without need.
    /// </summary>
    [Parameter] public IReadOnlyList<string>? Events { get; set; }

    /// <summary>Events of <see cref="Events"/>.</summary>
    [Parameter] public EventCallback<EChartEventArgs> OnEvent { get; set; }

    /// <summary>Raised when the chart is created and the options are applied.</summary>
    [Parameter] public EventCallback OnReady { get; set; }

    /// <summary>Whether the chart is already created in the browser.</summary>
    public bool IsReady => _handle is not null;

    private string Label => AriaLabel ?? GetText(Ph4TextKeys.ChartLabel);

    private string? RootStyle => CombineStyle(new StyleBuilder().AddStyle("height", Height, !string.IsNullOrWhiteSpace(Height)));

    /// <summary>
    /// Applies options with <c>setOption</c> without going through <see cref="Options"/>: what is passed is merged with what
    /// the chart already has (series with an <see cref="EChartSeries.Id"/>, by id). If the chart is not yet created, they are
    /// applied when it is created.
    /// </summary>
    /// <param name="options">Options (complete or only what changes).</param>
    /// <param name="notMerge">Replaces all previous options.</param>
    /// <param name="lazyUpdate">Defers the redraw to the next frame.</param>
    /// <param name="replaceMerge">Components that are replaced instead of merged (<c>["series"]</c>: removes the series that are not passed).</param>
    public Task SetOptionAsync(EChartOptions options, bool notMerge = false, bool lazyUpdate = false,
        IReadOnlyList<string>? replaceMerge = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        return SetOptionJsonAsync(options.ToJson(), notMerge, lazyUpdate, replaceMerge);
    }

    /// <inheritdoc cref="SetOptionAsync(EChartOptions, bool, bool, IReadOnlyList{string}?)"/>
    public Task SetOptionAsync(JsonObject options, bool notMerge = false, bool lazyUpdate = false,
        IReadOnlyList<string>? replaceMerge = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        return SetOptionJsonAsync(options.ToJsonString(), notMerge, lazyUpdate, replaceMerge);
    }

    /// <summary>Recalculates the size (usually not needed: it follows the container).</summary>
    public Task ResizeAsync() => InvokeHandleAsync(ResizeFunction);

    /// <summary>
    /// Triggers an ECharts action (<c>dispatchAction</c>): <c>{ "type": "highlight", "seriesIndex": 0, "dataIndex": 2 }</c>,
    /// <c>showTip</c>, <c>legendToggleSelect</c>…
    /// </summary>
    public Task DispatchActionAsync(JsonObject action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return InvokeHandleAsync(DispatchActionFunction, action.ToJsonString());
    }

    /// <summary>Empties the chart (<c>clear</c>): removes all options.</summary>
    public Task ClearAsync() => InvokeHandleAsync(ClearFunction);

    /// <summary>Recalculates the theme colors (it does this by itself when switching between light and dark).</summary>
    public Task RefreshThemeAsync() => InvokeHandleAsync(RefreshThemeFunction);

    /// <summary>
    /// Registers a GeoJSON map (<c>echarts.registerMap</c>, global to the page) after the chart is created. For the
    /// maps in the initial options, use <see cref="Maps"/>. Returns <see langword="false"/> if it could not be done (no
    /// interactivity, chart not yet created, or invalid GeoJSON).
    /// </summary>
    public async Task<bool> RegisterMapAsync(EChartMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        if (_handle is null || _disposed)
        {
            return false;
        }

        try
        {
            return await _handle.InvokeAsync<bool>(RegisterMapFunction, map.Name, map.GeoJson, map.Url);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            return false;
        }
    }

    /// <summary>Target of the ECharts events requested by the component (called by the JS module).</summary>
    /// <param name="name">Name of the event.</param>
    /// <param name="payload">Event data in JSON.</param>
    internal async Task OnChartEvent(string name, string? payload)
    {
        if (_disposed)
        {
            return;
        }

        if (name == LegendSelectChangedEvent && OnLegendSelectChanged.HasDelegate)
        {
            await OnLegendSelectChanged.InvokeAsync(EChartLegendSelectChangedEventArgs.Parse(payload));
        }

        var args = (EChartEventArgs?)null;
        if (name == ClickEvent && OnClick.HasDelegate)
        {
            args = EChartEventArgs.Parse(name, payload);
            await OnClick.InvokeAsync(args);
        }

        if (OnEvent.HasDelegate && Events is not null && Events.Contains(name, StringComparer.Ordinal))
        {
            await OnEvent.InvokeAsync(args ?? EChartEventArgs.Parse(name, payload));
        }
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (_handle is not null && !_attaching)
        {
            await SyncAsync();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await AttachAsync();
        }
    }

    private async Task AttachAsync()
    {
        _attaching = true;
        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            var options = Options;
            var events = EventNames();
            var config = new Dictionary<string, object?>
            {
                ["options"] = options?.ToJson(),
                ["theme"] = ApplyTheme,
                ["renderer"] = Renderer == EChartRenderer.Svg ? "svg" : "canvas",
                ["locale"] = UICulture.Name,
                ["events"] = events,
                ["maps"] = Maps?.Select(m => new Dictionary<string, object?>
                {
                    ["name"] = m.Name,
                    ["url"] = m.Url,
                    ["geoJson"] = m.GeoJson,
                }).ToArray(),
                ["loading"] = Loading,
                ["loadingText"] = LoadingText ?? GetText(Ph4TextKeys.ChartLoading),
                ["aria"] = AutoDescription,
            };

            var handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _host, _callbacks, config);
            if (_disposed)
            {
                await ReleaseAsync(handle);
                return;
            }

            _handle = handle;
            _sentOptions = options;
            _sentEvents = string.Join('\n', events);
            _sentLoading = Loading;

            _lastDark = ThemeState.IsDark;
            ThemeState.Changed += OnThemeChanged;
            _themeSubscribed = true;
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // No JS (circuit closed) or no module: the container stays empty.
            return;
        }
        finally
        {
            _attaching = false;
        }

        // What changed or was requested while it was being created.
        await SyncAsync();
        foreach (var pending in _pending.ToArray())
        {
            await SetOptionJsonAsync(pending.Json, pending.NotMerge, pending.LazyUpdate, pending.ReplaceMerge);
        }

        _pending.Clear();
        await OnReady.InvokeAsync();
    }

    private async Task SyncAsync()
    {
        if (!ReferenceEquals(Options, _sentOptions))
        {
            _sentOptions = Options;
            if (Options is null)
            {
                await InvokeHandleAsync(ClearFunction);
            }
            else
            {
                await InvokeHandleAsync(SetOptionFunction, Options.ToJson(), NotMerge, false, null);
            }
        }

        if (Loading != _sentLoading)
        {
            _sentLoading = Loading;
            await InvokeHandleAsync(SetLoadingFunction, Loading, LoadingText ?? GetText(Ph4TextKeys.ChartLoading));
        }

        var events = EventNames();
        var signature = string.Join('\n', events);
        if (signature != _sentEvents)
        {
            _sentEvents = signature;
            await InvokeHandleAsync(SetEventsFunction, [events]);
        }
    }

    private string[] EventNames()
    {
        var names = new List<string>();
        if (OnClick.HasDelegate)
        {
            names.Add(ClickEvent);
        }

        if (OnLegendSelectChanged.HasDelegate)
        {
            names.Add(LegendSelectChangedEvent);
        }

        if (OnEvent.HasDelegate && Events is not null)
        {
            names.AddRange(Events.Where(e => !string.IsNullOrWhiteSpace(e)));
        }

        return [.. names.Distinct(StringComparer.Ordinal)];
    }

    private Task SetOptionJsonAsync(string json, bool notMerge, bool lazyUpdate, IReadOnlyList<string>? replaceMerge)
    {
        if (_handle is null)
        {
            if (!_disposed)
            {
                _pending.Add(new PendingOption(json, notMerge, lazyUpdate, replaceMerge));
            }

            return Task.CompletedTask;
        }

        return InvokeHandleAsync(SetOptionFunction, json, notMerge, lazyUpdate, replaceMerge?.ToArray());
    }

    private void OnThemeChanged()
    {
        var dark = ThemeState.IsDark;
        if (dark == _lastDark)
        {
            return;
        }

        _lastDark = dark;
        _ = InvokeAsync(RefreshThemeAsync);
    }

    private async Task InvokeHandleAsync(string function, params object?[] args)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        try
        {
            await _handle.InvokeVoidAsync(function, args);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException)
        {
            // The circuit is closing: there is no page left to update.
        }
    }

    private static async Task ReleaseAsync(IJSObjectReference handle)
    {
        try
        {
            await handle.InvokeVoidAsync(DisposeFunction);
            await handle.DisposeAsync();
        }
        catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
        {
            // There is no page left to talk to, or the browser rejected the call: nothing else to do.
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _pending.Clear();
        if (_themeSubscribed)
        {
            ThemeState.Changed -= OnThemeChanged;
        }

        if (_handle is not null)
        {
            await ReleaseAsync(_handle);
            _handle = null;
        }

        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or OperationCanceledException or JSException)
            {
                // The circuit is already closed: the browser has released the objects.
            }
        }

        _callbacks?.Dispose();
        _callbacks = null;
    }

    private sealed record PendingOption(string Json, bool NotMerge, bool LazyUpdate, IReadOnlyList<string>? ReplaceMerge);

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(EChart owner)
    {
        /// <summary>Target of the ECharts events requested by the component (called by the JS module).</summary>
        /// <param name="name">Name of the event.</param>
        /// <param name="payload">Event data in JSON.</param>
        [JSInvokable]
        public Task OnChartEvent(string name, string? payload) => owner.OnChartEvent(name, payload);
    }
}
