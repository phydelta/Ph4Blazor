using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Container with two or more panels (<see cref="SplitPanel"/>) separated by bars that are dragged to change their
/// size, side by side (<see cref="Orientation.Horizontal"/>) or one on top of the other
/// (<see cref="Orientation.Vertical"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;SplitPane StorageKey="editor" StackBelow="Breakpoint.Medium" Class="border rounded"&gt;
///   &lt;SplitPanel Size="60%" MinSize="240px"&gt;…editor…&lt;/SplitPanel&gt;
///   &lt;SplitPanel MinSize="20%" Collapsible="true" @bind-Collapsed="noPreview"&gt;…preview…&lt;/SplitPanel&gt;
/// &lt;/SplitPane&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Sizes: each panel can have an initial size (<see cref="SplitPanel.Size"/>), a minimum and a maximum, in
/// pixels (<c>"240px"</c>) or as a percentage of the available space (<c>"30%"</c>). Panels without a size share
/// what is left. Sizes are applied through CSSOM (<c>element.style.flexGrow</c>) from a JavaScript module, never with
/// generated <c>style</c> attributes: it works with a strict CSP (<c>style-src</c> without <c>'unsafe-inline'</c>). In
/// vertical, the container needs a height (with <see cref="Ph4ComponentBase.Class"/> or
/// <see cref="Ph4ComponentBase.Style"/>).</para>
/// <para>Accessibility: each separator follows the ARIA <i>window splitter</i> pattern: <c>role="separator"</c>, focusable,
/// <c>aria-valuenow</c>/<c>aria-valuemin</c>/<c>aria-valuemax</c> (size of the previous panel as a percentage),
/// <c>aria-controls</c> (that panel), <c>aria-orientation</c>, and <c>aria-label</c> (<see cref="SeparatorLabel"/>). Keyboard:
/// arrows along the separator's axis (they respect RTL) move it by <see cref="KeyboardStep"/>, Home and End move it to
/// the minimum and maximum, and Enter collapses or expands the adjacent collapsible panel
/// (<see cref="SplitPanel.Collapsible"/>).</para>
/// <para>Below the breakpoint <see cref="StackBelow"/> the panels stack at their natural height and the
/// separators are hidden (CSS only, also in Static SSR). With <see cref="StorageKey"/> the sizes and collapsed panels
/// are saved in <c>localStorage</c> and restored when coming back.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): in <b>Static SSR</b> the panels are rendered (the collapsed ones,
/// hidden) sharing the space equally, and the separators are decorative (<c>aria-hidden</c>, no focus or
/// events): they cannot be moved. In <b>prerendering</b> the markup is the interactive one; the initial sizes are applied
/// as soon as interactivity arrives (the percentages of <c>aria-valuenow</c> are already the initial ones). Dragging, the
/// keyboard and saving require interactivity; the <c>SplitPane.razor.js</c> module is loaded on the first
/// interactive render.</para>
/// <para>Panels are registered in the order they are rendered: do not add or remove them conditionally
/// (use <see cref="SplitPanel.Collapsed"/>). They can be nested: a <see cref="SplitPane"/> inside a panel.</para>
/// </remarks>
public partial class SplitPane : Ph4ComponentBase, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/SplitPane/SplitPane.razor.js";
    internal const string LoadFunction = "load";
    internal const string CreateFunction = "create";
    internal const string MeasureFunction = "measure";
    internal const string ApplyFunction = "apply";
    internal const string DisposeFunction = "dispose";

    private const double DefaultStep = 5;

    private readonly List<SplitPanel> _panels = [];
    private ElementReference _element;
    private SplitPaneLayout? _layout;
    private string? _storedState;
    private double _available;
    private bool _rtl;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>The <see cref="SplitPanel"/> items.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Panels side by side (default) or one on top of the other.</summary>
    [Parameter] public Orientation Orientation { get; set; }

    /// <summary>
    /// Below this breakpoint (window width) the panels stack and the separators are hidden;
    /// <see cref="Breakpoint.ExtraSmall"/>, at all widths. By default, <see langword="null"/>: never.
    /// </summary>
    [Parameter] public Breakpoint? StackBelow { get; set; }

    /// <summary>
    /// <c>localStorage</c> key used to save the sizes and collapsed panels; without a value (default) they are not
    /// saved. Use a different key for each <see cref="SplitPane"/>.
    /// </summary>
    [Parameter] public string? StorageKey { get; set; }

    /// <summary>How far the separator moves with each arrow: pixels (<c>"20px"</c>) or percentage (default <c>"5%"</c>).</summary>
    [Parameter] public string KeyboardStep { get; set; } = "5%";

    /// <summary>Accessible name of the separators (<c>aria-label</c>); each panel can change it. Without a value, the localized text (<see cref="Ph4TextKeys.SplitPaneSeparatorLabel"/>).</summary>
    [Parameter] public string? SeparatorLabel { get; set; }

    /// <summary>
    /// Fires when the user changes the sizes (when releasing the separator, with the keyboard, or when collapsing or expanding a
    /// panel), with the percentage of each panel (0 for collapsed ones).
    /// </summary>
    [Parameter] public EventCallback<IReadOnlyList<double>> SizesChanged { get; set; }

    /// <summary>Current sizes as a percentage of the available space (0 for collapsed ones), in panel order.</summary>
    public IReadOnlyList<double> Sizes => [.. EnsureLayout().Sizes];

    /// <summary>Returns to the initial sizes and collapsed state (and saves them if there is a <see cref="StorageKey"/>).</summary>
    public async Task ResetAsync()
    {
        var layout = EnsureLayout();
        var antes = Enumerable.Range(0, layout.Count).Select(layout.IsCollapsed).ToArray();
        layout.Reset();
        await ChangedAsync();
        await NotifyCollapsedAsync(antes);
    }

    internal bool Interactive => !IsStaticRendering;

    internal bool Vertical => Orientation == Orientation.Vertical;

    private string? ClassValue => CombineClass(StyleProvider.SplitPane(Orientation, StackBelow));

    internal void Register(SplitPanel panel)
    {
        _panels.Add(panel);
        _layout = null;
    }

    internal void Unregister(SplitPanel panel)
    {
        // It is recalculated on the next render (removing panels is not recommended: use Collapsed).
        if (_panels.Remove(panel))
        {
            _layout = null;
        }
    }

    internal int IndexOf(SplitPanel panel) => _panels.IndexOf(panel);

    internal bool IsCollapsed(SplitPanel panel)
    {
        var i = _panels.IndexOf(panel);
        return i >= 0 && EnsureLayout().IsCollapsed(i);
    }

    /// <summary>State of the separator that follows panel <paramref name="index"/>.</summary>
    internal SeparatorState GetSeparator(int index)
    {
        var layout = EnsureLayout();
        if (index < 0 || index + 1 >= layout.Count)
        {
            return new SeparatorState("0", "0", "100", null);
        }

        var (min, max) = layout.Limits(index);
        return new SeparatorState(Round(layout.Sizes[index]), Round(min), Round(max), _panels[index].PanelId);
    }

    internal async Task OnSeparatorKeyDownAsync(int index, KeyboardEventArgs e)
    {
        var layout = EnsureLayout();
        if (e.AltKey || e.CtrlKey || e.MetaKey || index < 0 || index + 1 >= layout.Count)
        {
            return;
        }

        if (e.Key == "Enter")
        {
            var objetivo = _panels[index].Collapsible ? index : _panels[index + 1].Collapsible ? index + 1 : -1;
            if (objetivo >= 0)
            {
                await SetCollapsedAsync(_panels[objetivo], !layout.IsCollapsed(objetivo), notify: true);
            }

            return;
        }

        var paso = SplitSize.Parse(KeyboardStep, nameof(KeyboardStep))?.ToPercent(layout.Available) ?? DefaultStep;
        var (min, max) = layout.Limits(index);
        var actual = layout.Sizes[index];
        double? nuevo = (e.Key, Vertical) switch
        {
            ("ArrowUp", true) => actual - paso,
            ("ArrowDown", true) => actual + paso,
            ("ArrowLeft", false) => _rtl ? actual + paso : actual - paso,
            ("ArrowRight", false) => _rtl ? actual - paso : actual + paso,
            ("Home", _) => min,
            ("End", _) => max,
            _ => null,
        };

        if (nuevo is { } valor && layout.Move(index, valor))
        {
            await ChangedAsync();
        }
    }

    internal async Task SetCollapsedAsync(SplitPanel panel, bool collapsed, bool notify)
    {
        var i = _panels.IndexOf(panel);
        if (i < 0 || !EnsureLayout().SetCollapsed(i, collapsed))
        {
            return;
        }

        await ChangedAsync();
        if (notify)
        {
            await panel.CollapsedChanged.InvokeAsync(collapsed);
        }
    }

    /// <summary>End of a drag (from JavaScript): panel <paramref name="index"/> measures <paramref name="size"/> %.</summary>
    internal Task OnSeparatorMoved(int index, double size) => InvokeAsync(async () =>
    {
        var layout = EnsureLayout();
        if (index >= 0 && index + 1 < layout.Count && layout.Move(index, size))
        {
            await ChangedAsync();
        }
        else
        {
            // What was rejected is undone in the browser.
            await ApplyAsync(persist: false);
        }
    });

    /// <summary>The available space has changed (from JavaScript).</summary>
    internal Task OnResized(double available, bool rtl) => InvokeAsync(async () =>
    {
        _available = available;
        _rtl = rtl;
        EnsureLayout().Resize(available);
        RefreshPanels();
        await ApplyAsync(persist: false);
    });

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
        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (!string.IsNullOrEmpty(StorageKey))
            {
                _storedState = await _module.InvokeAsync<string?>(LoadFunction, StorageKey);
            }

            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _callbacks,
                new Dictionary<string, object?> { ["vertical"] = Vertical, ["storageKey"] = StorageKey });
            var medida = await _handle.InvokeAsync<double[]>(MeasureFunction);
            if (_disposed)
            {
                return;
            }

            if (medida is [var disponible, var rtl, ..])
            {
                _available = disponible;
                _rtl = rtl > 0;
            }

            // With the space already measured, the sizes in pixels can be computed; afterwards, the saved state takes precedence.
            var antes = _layout is null ? null : Enumerable.Range(0, _layout.Count).Select(_layout.IsCollapsed).ToArray();
            _layout = null;
            var layout = EnsureLayout();
            RefreshPanels();
            await ApplyAsync(persist: false);
            if (antes is not null && antes.Length == layout.Count)
            {
                await NotifyCollapsedAsync(antes);
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // Without the module the panels stay split equally.
        }
    }

    private SplitPaneLayout EnsureLayout()
    {
        if (_layout is null || _layout.Count != _panels.Count)
        {
            var specs = _panels.Select(p => new SplitPaneLayout.Spec(
                SplitSize.Parse(p.Size, nameof(SplitPanel.Size)),
                SplitSize.Parse(p.MinSize, nameof(SplitPanel.MinSize)),
                SplitSize.Parse(p.MaxSize, nameof(SplitPanel.MaxSize)),
                p.Collapsed)).ToArray();
            _layout = new SplitPaneLayout(specs, _available);
            _layout.Restore(_storedState);
        }

        return _layout;
    }

    private async Task ChangedAsync()
    {
        RefreshPanels();
        await ApplyAsync(persist: true);
        await SizesChanged.InvokeAsync(Sizes);
    }

    private async Task NotifyCollapsedAsync(bool[] antes)
    {
        var layout = EnsureLayout();
        for (var i = 0; i < Math.Min(antes.Length, layout.Count); i++)
        {
            if (antes[i] != layout.IsCollapsed(i))
            {
                await _panels[i].CollapsedChanged.InvokeAsync(layout.IsCollapsed(i));
            }
        }
    }

    private void RefreshPanels()
    {
        foreach (var panel in _panels.ToArray())
        {
            panel.Refresh();
        }
    }

    private async Task ApplyAsync(bool persist)
    {
        if (_handle is null || _disposed)
        {
            return;
        }

        var layout = EnsureLayout();
        var limites = new double[Math.Max(0, layout.Count - 1) * 2];
        for (var i = 0; i + 1 < layout.Count; i++)
        {
            (limites[2 * i], limites[(2 * i) + 1]) = layout.Limits(i);
        }

        try
        {
            await _handle.InvokeVoidAsync(ApplyFunction, layout.Sizes.ToArray(), limites,
                persist && !string.IsNullOrEmpty(StorageKey) ? layout.Serialize() : null);
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser rejected the call: the component keeps its state.
        }
    }

    private static string Round(double value) =>
        Math.Round(value, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        try
        {
            if (_handle is not null)
            {
                await _handle.InvokeVoidAsync(DisposeFunction);
                await _handle.DisposeAsync();
            }

            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit has already closed: the browser has released the objects.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }

        _callbacks?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>ARIA values of a separator.</summary>
    internal readonly record struct SeparatorState(string Now, string Min, string Max, string? Controls);

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(SplitPane owner)
    {
        /// <summary>End of a drag (from JavaScript): panel <paramref name="index"/> measures <paramref name="size"/> %.</summary>
        [JSInvokable]
        public Task OnSeparatorMoved(int index, double size) => owner.OnSeparatorMoved(index, size);

        /// <summary>The available space has changed (from JavaScript).</summary>
        [JSInvokable]
        public Task OnResized(double available, bool rtl) => owner.OnResized(available, rtl);
    }
}
