using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Panel of a <see cref="SplitPane"/>.</summary>
/// <remarks>
/// <para>It must go directly inside a <see cref="SplitPane"/>; each panel except the first renders, in front of it, the
/// separator that joins it to the previous one. <see cref="Ph4ComponentBase.Id"/> is the panel's <c>id</c> (if not set,
/// one is generated: <c>aria-controls</c> uses it); <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the panel. The
/// panel has its own scrolling if its content does not fit.</para>
/// <para>Sizes are read when the panel is created (and when the container is measured): changing them later does not move the
/// separators; use <see cref="SplitPane.ResetAsync"/>. <see cref="Collapsed"/> can be changed at any
/// time, also in Static SSR (the collapsed panel is not shown).</para>
/// </remarks>
public partial class SplitPanel
{
    private string? _generatedId;
    private bool _initialized;
    private bool _lastCollapsed;

    [CascadingParameter] private SplitPane? Parent { get; set; }

    /// <summary>Panel content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Initial size: pixels (<c>"240px"</c>) or percentage (<c>"30%"</c>). Without a value, it shares the remaining space.</summary>
    [Parameter] public string? Size { get; set; }

    /// <summary>Minimum size: pixels or percentage.</summary>
    [Parameter] public string? MinSize { get; set; }

    /// <summary>Maximum size: pixels or percentage.</summary>
    [Parameter] public string? MaxSize { get; set; }

    /// <summary>Whether the user can collapse and expand it with Enter from the adjacent separator.</summary>
    [Parameter] public bool Collapsible { get; set; }

    /// <summary>
    /// Whether it is collapsed (hidden; its space goes to the next or previous panel). Bind it with <c>@bind-Collapsed</c>.
    /// The last expanded panel cannot be collapsed.
    /// </summary>
    [Parameter] public bool Collapsed { get; set; }

    /// <summary>Fires when the user collapses or expands it (Enter or this panel's methods).</summary>
    [Parameter] public EventCallback<bool> CollapsedChanged { get; set; }

    /// <summary>
    /// Accessible name (<c>aria-label</c>) of the separator in front of this panel; without a value, that of
    /// <see cref="SplitPane.SeparatorLabel"/>.
    /// </summary>
    [Parameter] public string? SeparatorLabel { get; set; }

    /// <summary>Whether it is collapsed now.</summary>
    public bool IsCollapsed => Parent?.IsCollapsed(this) == true;

    /// <summary>Collapses it and notifies with <see cref="CollapsedChanged"/> (requires interactivity).</summary>
    public Task CollapseAsync() => Parent!.SetCollapsedAsync(this, true, notify: true);

    /// <summary>Expands it and notifies with <see cref="CollapsedChanged"/> (requires interactivity).</summary>
    public Task ExpandAsync() => Parent!.SetCollapsedAsync(this, false, notify: true);

    /// <summary>Collapses it if it is expanded and vice versa.</summary>
    public Task ToggleAsync() => Parent!.SetCollapsedAsync(this, !IsCollapsed, notify: true);

    internal string PanelId => Id ?? (_generatedId ??= ElementIds.Next("split-panel"));

    private int Index => Parent!.IndexOf(this);

    private string? ClassValue => CombineClass(StyleProvider.SplitPanePanel(IsCollapsed));

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(SplitPanel)} must be inside a {nameof(SplitPane)}.");
        }

        Parent.Register(this);
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (!_initialized)
        {
            _initialized = true;
            _lastCollapsed = Collapsed;
            return;
        }

        if (Collapsed != _lastCollapsed)
        {
            _lastCollapsed = Collapsed;
            await Parent!.SetCollapsedAsync(this, Collapsed, notify: false);
        }
    }

    internal void Refresh() => StateHasChanged();

    /// <inheritdoc />
    public void Dispose() => Parent?.Unregister(this);
}
