using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Hierarchical data tree that expands and is traversed with the keyboard (ARIA <i>tree</i> pattern), with single or
/// multiple selection with checkboxes (replaces the <c>.treeview</c> lists with <c>data-bs-toggle="collapse"</c> and the
/// JavaScript that handles them).
/// </summary>
/// <typeparam name="TItem">Type of the nodes (they are compared with <see cref="EqualityComparer{T}.Default"/>).</typeparam>
/// <example>
/// <code>
/// &lt;TreeView Items="folders" ItemChildren="c =&gt; c.Children" ItemText="c =&gt; c.Name"
///           @bind-ExpandedItems="expanded" SelectionMode="TreeViewSelectionMode.Single" @bind-SelectedItem="chosen"&gt;
///   &lt;IconTemplate&gt;&lt;Icon Source='@FontAwesomeIcons.Solid("folder")' /&gt;&lt;/IconTemplate&gt;
/// &lt;/TreeView&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: with interactivity it is a <c>role="tree"</c> with <c>treeitem</c> (<c>aria-level</c>,
/// <c>aria-setsize</c>, <c>aria-posinset</c>, <c>aria-expanded</c> and <c>aria-selected</c> or <c>aria-checked</c>) and a
/// roving focus: <b>arrows</b> up/down (previous/next visible node), <b>right</b> (expands, or enters the first child),
/// <b>left</b> (collapses, or goes up to the parent), <b>Home</b>/<b>End</b>, <b>Enter</b> (activates: expands, selects,
/// or follows the link of <see cref="ItemHref"/>), <b>Space</b> (selects or marks), <b>*</b> (expands the siblings),
/// and a <b>letter</b> (next node that starts with it). A minimal JS module (<c>TreeView.razor.js</c>, loaded on the
/// first interactive render) prevents those keys from scrolling the page. In <b>Static SSR</b> it degrades to nested
/// lists with <c>&lt;details&gt;</c>/<c>&lt;summary&gt;</c> that the browser opens (the ones in
/// <see cref="ExpandedItems"/> open), without ARIA keyboard handling or events; the links of <see cref="ItemHref"/> work,
/// and the checkboxes are rendered <b>disabled</b>, showing their state. In prerendering the interactive markup is
/// already rendered.</para>
/// <para>Collapsed children are not rendered (large trees at no cost) except in Static SSR, where they go inside their
/// <c>&lt;details&gt;</c>.</para>
/// <para>With <see cref="TreeViewSelectionMode.Multiple"/>, marking a node marks its whole branch; a node is marked if all
/// its children are, and if only some are, it is announced as <c>aria-checked="mixed"</c>.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the root list. The accessible name is <see cref="AriaLabel"/>,
/// an <c>aria-label</c>/<c>aria-labelledby</c> from the attributes or, with neither, the localized text
/// (<see cref="Ph4TextKeys.TreeViewLabel"/>).</para>
/// </remarks>
public partial class TreeView<TItem> : IAsyncDisposable
    where TItem : notnull
{
    private static readonly IEqualityComparer<TItem> Comparer = EqualityComparer<TItem>.Default;
    private static readonly IReadOnlyList<TItem> NoChildren = [];

    private readonly Dictionary<TItem, ElementReference> _refs = new(Comparer);
    private HashSet<TItem> _expanded = new(Comparer);
    private HashSet<TItem> _checked = new(Comparer);
    private IReadOnlyCollection<TItem>? _lastExpandedItems;
    private IReadOnlyCollection<TItem>? _lastSelectedItems;
    private TItem? _selected;
    private TItem? _lastSelectedItem;
    private bool _selectedInitialized;
    private TItem? _focused;
    private TItem? _tabStop;
    private bool _focusPending;
    private ElementReference _tree;
    private TreeViewJsModule? _module;
    private OverlayJsHandle? _keysHandle;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    /// <summary>Root nodes.</summary>
    [Parameter, EditorRequired] public IEnumerable<TItem> Items { get; set; } = [];

    /// <summary>Children of a node; if not set (or returning <see langword="null"/> or nothing), the node is a leaf.</summary>
    [Parameter] public Func<TItem, IEnumerable<TItem>?>? ItemChildren { get; set; }

    /// <summary>Text of a node (and for letter search); if not set, <see cref="object.ToString"/>.</summary>
    [Parameter] public Func<TItem, string>? ItemText { get; set; }

    /// <summary>Node content instead of the text (the icon and <see cref="EndTemplate"/> are rendered the same way).</summary>
    [Parameter] public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Icon before the text (decorative, <c>treeview-icon</c>).</summary>
    [Parameter] public RenderFragment<TItem>? IconTemplate { get; set; }

    /// <summary>
    /// What goes after the text: a counter (<see cref="Styling.IStyleProvider.TreeViewBadge"/>) or a colored dot
    /// (<see cref="Styling.IStyleProvider.TreeViewDot"/>), as in a file manager.
    /// </summary>
    [Parameter] public RenderFragment<TItem>? EndTemplate { get; set; }

    /// <summary>Link of a node (<see langword="null"/> if it has none): the text is an <c>&lt;a&gt;</c>, and Enter follows it.</summary>
    [Parameter] public Func<TItem, string?>? ItemHref { get; set; }

    /// <summary>Expanded nodes. Bind it with <c>@bind-ExpandedItems</c> to be notified of changes.</summary>
    [Parameter] public IReadOnlyCollection<TItem>? ExpandedItems { get; set; }

    /// <summary>Raised when a node is expanded or collapsed, with the expanded ones (requires interactivity).</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<TItem>> ExpandedItemsChanged { get; set; }

    /// <summary>How nodes are selected; default <see cref="TreeViewSelectionMode.None"/>.</summary>
    [Parameter] public TreeViewSelectionMode SelectionMode { get; set; }

    /// <summary>Node selected with <see cref="TreeViewSelectionMode.Single"/>; bind it with <c>@bind-SelectedItem</c>.</summary>
    [Parameter] public TItem? SelectedItem { get; set; }

    /// <summary>Raised when a node is selected with <see cref="TreeViewSelectionMode.Single"/> (requires interactivity).</summary>
    [Parameter] public EventCallback<TItem?> SelectedItemChanged { get; set; }

    /// <summary>Nodes marked with <see cref="TreeViewSelectionMode.Multiple"/>; bind it with <c>@bind-SelectedItems</c>.</summary>
    [Parameter] public IReadOnlyCollection<TItem>? SelectedItems { get; set; }

    /// <summary>Raised when a node is marked or unmarked with <see cref="TreeViewSelectionMode.Multiple"/> (requires interactivity).</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Raised when a node is activated (click or Enter), after it is expanded or selected (requires interactivity).</summary>
    [Parameter] public EventCallback<TItem> OnItemActivated { get; set; }

    /// <summary>Accessible name of the tree; if not set, that of the attributes, or the localized text.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    private string? AriaLabelOrDefault => AriaLabel
        ?? GetAdditionalAttribute("aria-label") as string
        ?? (GetAdditionalAttribute("aria-labelledby") is null ? GetText(Ph4TextKeys.TreeViewLabel) : null);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Items);

        if (!ReferenceEquals(ExpandedItems, _lastExpandedItems))
        {
            _lastExpandedItems = ExpandedItems;
            _expanded = new HashSet<TItem>(ExpandedItems ?? [], Comparer);
        }

        if (!ReferenceEquals(SelectedItems, _lastSelectedItems))
        {
            _lastSelectedItems = SelectedItems;
            _checked = new HashSet<TItem>(SelectedItems ?? [], Comparer);
        }

        if (!_selectedInitialized || !Equals(SelectedItem, _lastSelectedItem))
        {
            _selectedInitialized = true;
            _lastSelectedItem = SelectedItem;
            _selected = SelectedItem;
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed || IsStaticRendering)
        {
            return;
        }

        if (firstRender)
        {
            _module = new TreeViewJsModule(JS);
            _keysHandle = await _module.TreeAsync(_tree);
            if (_disposed && _keysHandle is not null)
            {
                await _keysHandle.DisposeAsync();
                _keysHandle = null;
            }
        }

        if (_focusPending)
        {
            _focusPending = false;
            if (_focused is { } foco && _refs.TryGetValue(foco, out var elemento))
            {
                try
                {
                    await elemento.FocusAsync();
                }
                catch (JSDisconnectedException)
                {
                    // The circuit is closed: there is no page left to talk to.
                }
                catch (JSException)
                {
                    // The element is no longer on the page.
                }
                catch (InvalidOperationException)
                {
                    // JavaScript is not available yet (prerendering).
                }
            }
        }
    }

    /// <summary>Whether the node is expanded.</summary>
    public bool IsExpanded(TItem item) => _expanded.Contains(item);

    /// <summary>Expands or collapses a node (and notifies with <see cref="ExpandedItemsChanged"/>).</summary>
    public Task SetExpandedAsync(TItem item, bool expanded)
    {
        var cambia = expanded ? _expanded.Add(item) : _expanded.Remove(item);
        return cambia ? NotifyExpandedAsync() : Task.CompletedTask;
    }

    /// <summary>Expands all nodes with children.</summary>
    public Task ExpandAllAsync()
    {
        var antes = _expanded.Count;
        foreach (var item in Descendants(Items).Where(i => GetChildren(i).Count > 0))
        {
            _expanded.Add(item);
        }

        return _expanded.Count != antes ? NotifyExpandedAsync() : Task.CompletedTask;
    }

    /// <summary>Collapses all nodes.</summary>
    public Task CollapseAllAsync()
    {
        if (_expanded.Count == 0)
        {
            return Task.CompletedTask;
        }

        _expanded.Clear();
        return NotifyExpandedAsync();
    }

    private async Task NotifyExpandedAsync()
    {
        var desplegados = _expanded.ToArray();
        _lastExpandedItems = desplegados;
        StateHasChanged();
        await ExpandedItemsChanged.InvokeAsync(desplegados);
    }

    private IReadOnlyList<TItem> GetChildren(TItem item) => ItemChildren?.Invoke(item) switch
    {
        null => NoChildren,
        IReadOnlyList<TItem> lista => lista,
        var otros => otros.ToList(),
    };

    private string GetItemText(TItem item) => ItemText?.Invoke(item) ?? item.ToString() ?? "";

    private bool IsSelected(TItem item) => SelectionMode switch
    {
        TreeViewSelectionMode.Single => _selected is not null && Comparer.Equals(_selected, item),
        TreeViewSelectionMode.Multiple => _checked.Contains(item),
        _ => false,
    };

    // Checked (true), unchecked (false) or partial (null: some descendant is checked).
    private bool? GetCheckState(TItem item)
    {
        if (_checked.Contains(item))
        {
            return true;
        }

        return Descendants(GetChildren(item)).Any(_checked.Contains) ? null : false;
    }

    private static string CheckAttribute(bool? state) =>
        state is { } marcado ? (marcado ? "true" : "false") : "mixed";

    private IEnumerable<TItem> Descendants(IEnumerable<TItem> items)
    {
        foreach (var item in items)
        {
            yield return item;
            foreach (var hijo in Descendants(GetChildren(item)))
            {
                yield return hijo;
            }
        }
    }

    // Visible nodes in order (children only of expanded nodes), with their parent.
    private List<(TItem Item, TItem? Parent)> Visible()
    {
        var visibles = new List<(TItem, TItem?)>();
        Add(Items, default);
        return visibles;

        void Add(IEnumerable<TItem> items, TItem? parent)
        {
            foreach (var item in items)
            {
                visibles.Add((item, parent));
                if (_expanded.Contains(item))
                {
                    Add(GetChildren(item), item);
                }
            }
        }
    }

    // Path from the root to the parent of item (empty if it is a root or is not present).
    private List<TItem> Ancestors(TItem item)
    {
        var camino = new List<TItem>();
        return Find(Items) ? camino : [];

        bool Find(IEnumerable<TItem> items)
        {
            foreach (var actual in items)
            {
                if (Comparer.Equals(actual, item))
                {
                    return true;
                }

                camino.Add(actual);
                if (Find(GetChildren(actual)))
                {
                    return true;
                }
                camino.RemoveAt(camino.Count - 1);
            }

            return false;
        }
    }

    // The node with tabindex=0: the focused one if visible; otherwise the chosen one if visible; otherwise the first.
    private TItem? FindTabStop()
    {
        var visibles = Visible();
        if (visibles.Count == 0)
        {
            return default;
        }

        if (_focused is { } foco && visibles.Exists(v => Comparer.Equals(v.Item, foco)))
        {
            return foco;
        }

        var elegido = visibles.Find(v => IsSelected(v.Item));
        return elegido.Item is not null && IsSelected(elegido.Item) ? elegido.Item : visibles[0].Item;
    }

    private bool IsTabStop(TItem item) => _tabStop is not null && Comparer.Equals(_tabStop, item);

    private void OnItemFocus(TItem item)
    {
        if (_focused is null || !Comparer.Equals(_focused, item))
        {
            _focused = item;
        }
    }

    private void FocusItem(TItem item)
    {
        _focused = item;
        _focusPending = true;
        StateHasChanged();
    }

    private async Task OnRowClickAsync(TItem item)
    {
        _focused = item;
        await ActivateAsync(item, fromKeyboard: false);
    }

    private async Task ActivateAsync(TItem item, bool fromKeyboard)
    {
        var desplegable = GetChildren(item).Count > 0;
        if (desplegable)
        {
            await SetExpandedAsync(item, !IsExpanded(item));
        }

        var href = ItemHref?.Invoke(item);
        if (SelectionMode == TreeViewSelectionMode.Single)
        {
            await SelectAsync(item);
        }
        else if (SelectionMode == TreeViewSelectionMode.Multiple && !desplegable && href is null)
        {
            await ToggleCheckAsync(item);
        }

        StateHasChanged();
        await OnItemActivated.InvokeAsync(item);

        // With the mouse the link navigates by itself; with Enter the focus is on the node, not on the link.
        if (fromKeyboard && href is not null)
        {
            Navigation.NavigateTo(href);
        }
    }

    private async Task SelectAsync(TItem item)
    {
        if (_selected is not null && Comparer.Equals(_selected, item))
        {
            return;
        }

        _selected = item;
        _lastSelectedItem = item;
        StateHasChanged();
        await SelectedItemChanged.InvokeAsync(item);
    }

    private async Task ToggleCheckAsync(TItem item)
    {
        _focused = item;
        var marcar = GetCheckState(item) != true;
        foreach (var nodo in Descendants([item]))
        {
            if (marcar)
            {
                _checked.Add(nodo);
            }
            else
            {
                _checked.Remove(nodo);
            }
        }

        // Ancestors are checked only if all their children are.
        var antecesores = Ancestors(item);
        for (var i = antecesores.Count - 1; i >= 0; i--)
        {
            var padre = antecesores[i];
            if (GetChildren(padre).All(_checked.Contains))
            {
                _checked.Add(padre);
            }
            else
            {
                _checked.Remove(padre);
            }
        }

        var marcados = _checked.ToArray();
        _lastSelectedItems = marcados;
        StateHasChanged();
        await SelectedItemsChanged.InvokeAsync(marcados);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.AltKey || e.CtrlKey || e.MetaKey)
        {
            return;
        }

        var visibles = Visible();
        if (visibles.Count == 0)
        {
            return;
        }

        var indice = _focused is { } foco ? visibles.FindIndex(v => Comparer.Equals(v.Item, foco)) : -1;
        if (indice < 0)
        {
            indice = _tabStop is { } parada ? Math.Max(0, visibles.FindIndex(v => Comparer.Equals(v.Item, parada))) : 0;
        }

        var (item, padre) = visibles[indice];
        var desplegable = GetChildren(item).Count > 0;
        switch (e.Key)
        {
            case "ArrowDown":
                if (indice < visibles.Count - 1)
                {
                    FocusItem(visibles[indice + 1].Item);
                }
                break;

            case "ArrowUp":
                if (indice > 0)
                {
                    FocusItem(visibles[indice - 1].Item);
                }
                break;

            case "ArrowRight":
                if (desplegable && !IsExpanded(item))
                {
                    await SetExpandedAsync(item, true);
                }
                else if (desplegable)
                {
                    FocusItem(GetChildren(item)[0]);
                }
                break;

            case "ArrowLeft":
                if (desplegable && IsExpanded(item))
                {
                    await SetExpandedAsync(item, false);
                }
                else if (padre is not null)
                {
                    FocusItem(padre);
                }
                break;

            case "Home":
                FocusItem(visibles[0].Item);
                break;

            case "End":
                FocusItem(visibles[^1].Item);
                break;

            case "Enter":
                _focused = item;
                await ActivateAsync(item, fromKeyboard: true);
                break;

            case " ":
                _focused = item;
                if (SelectionMode == TreeViewSelectionMode.Single)
                {
                    await SelectAsync(item);
                }
                else if (SelectionMode == TreeViewSelectionMode.Multiple)
                {
                    await ToggleCheckAsync(item);
                }
                break;

            case "*":
                var hermanos = padre is null ? Items : GetChildren(padre);
                var antes = _expanded.Count;
                foreach (var hermano in hermanos.Where(h => GetChildren(h).Count > 0))
                {
                    _expanded.Add(hermano);
                }
                if (_expanded.Count != antes)
                {
                    await NotifyExpandedAsync();
                }
                break;

            default:
                if (e.Key is { Length: 1 } letra && char.IsLetterOrDigit(letra[0]))
                {
                    for (var paso = 1; paso <= visibles.Count; paso++)
                    {
                        var candidato = visibles[(indice + paso) % visibles.Count].Item;
                        if (GetItemText(candidato).StartsWith(letra, StringComparison.CurrentCultureIgnoreCase))
                        {
                            FocusItem(candidato);
                            break;
                        }
                    }
                }
                break;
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

        if (_keysHandle is not null)
        {
            await _keysHandle.DisposeAsync();
            _keysHandle = null;
        }

        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }

        GC.SuppressFinalize(this);
    }
}
