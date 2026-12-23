using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// List whose items are reordered by dragging them with the mouse, finger or pen, or with the keyboard, and which can
/// pass them to other lists of the same <see cref="Group"/> (kanban-style boards). It replaces SortableJS
/// (<c>data-sortable</c>).
/// </summary>
/// <typeparam name="TItem">Type of the items.</typeparam>
/// <example>
/// <code>
/// &lt;SortableList TItem="Task" Items="tasks" Group="board" Data="column" Label="To do"
///               OnUpdate="e =&gt; e.ApplyTo(tasks)" OnRemove="e =&gt; tasks.RemoveAt(e.OldIndex)"
///               OnAdd="e =&gt; tasks.Insert(e.NewIndex, e.Item)" ItemLabel="t =&gt; t.Title"&gt;
///   &lt;ItemTemplate&gt;&lt;div class="card"&gt;@context.Title&lt;/div&gt;&lt;/ItemTemplate&gt;
/// &lt;/SortableList&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><b>Controlled list.</b> The component does not change <see cref="Items"/>: during the drag it paints the provisional position
/// and, on drop, notifies with <see cref="OnUpdate"/> (same list), <see cref="OnRemove"/> (in the source list) and
/// <see cref="OnAdd"/> (in the target list), and always <see cref="OnEnd"/>. The consumer applies the move to its
/// collection (<see cref="SortableEventArgs{TItem}.ApplyTo(IList{TItem})"/>); if it does not, the item goes back to its
/// place. Items must be distinct from each other (they are used as <c>@key</c>) or provide <see cref="ItemKey"/>. With
/// lambdas in the events, state the type (<c>TItem="Task"</c>): Razor does not infer it from <see cref="Items"/> in that case.</para>
/// <para><b>Pointer.</b> Dragging with <i>pointer events</i> from its own JavaScript module
/// (<c>SortableList.razor.js</c>, ADR-008): mouse and pen after some pixels of movement; with a finger, after
/// holding it down for <see cref="TouchDelay"/> (if it moves before that, the page scrolls), except from the handle, which
/// starts when moved. A copy of the item (<see cref="Styling.IStyleProvider.SortableMirror"/>) follows the pointer
/// and the list is reordered live; the page and the scrolling containers scroll on their own near the
/// edges. Escape cancels. The module does not change the DOM that Blazor paints: the copy goes in the <c>body</c> and the
/// provisional position is painted by this component.</para>
/// <para><b>Keyboard and accessibility.</b> The list is <c>role="list"</c> (named with <see cref="AriaLabel"/>) and each
/// item <c>role="listitem"</c>. The item (or its <see cref="SortableHandle"/> with <see cref="Handle"/>) is
/// focusable, with <c>aria-roledescription</c> and hidden instructions in <c>aria-describedby</c>. Space or Enter picks it
/// up; the arrows of the list's axis move it, Home and End take it to the start or end, and those of the other axis
/// move it to the previous or next list of the group; Space or Enter drops it, and Escape or Tab cancels. Each step is
/// announced in an <c>aria-live</c> region (localized texts, <see cref="ItemLabel"/> to name the items).
/// Disabled items (<see cref="ItemDisabled"/>) cannot be picked up but others can be dropped around them.</para>
/// <para><b>Render modes</b> (<c>docs/render-modes.md</c>): <b>requires interactivity</b>. In Static SSR it paints the
/// list in the order of <see cref="Items"/>, without focus, instructions or JavaScript, and the handle is decorative. In
/// prerendering the markup is the interactive one; the module loads on the first interactive render.</para>
/// </remarks>
public partial class SortableList<TItem> : Ph4ComponentBase, ISortableList, IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Sortable/SortableList.razor.js";
    internal const string CreateFunction = "create";
    internal const string FocusFunction = "focus";
    internal const string DisposeFunction = "dispose";

    private SortableRegistry? _registry;
    private string? _listId;
    private string? _instructionsId;
    private ElementReference _element;
    private IJSObjectReference? _module;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<JsCallbacks>? _callbacks;
    private string? _announcement;
    private int? _focusIndex;
    private bool _focusGrabbed;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>Items of the list, in order. The list does not change them: apply the moves in the events.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<TItem> Items { get; set; } = default!;

    /// <summary>Content of each item.</summary>
    [Parameter, EditorRequired] public RenderFragment<TItem> ItemTemplate { get; set; } = default!;

    /// <summary>Key of each item for <c>@key</c>; by default, the item itself.</summary>
    [Parameter] public Func<TItem, object>? ItemKey { get; set; }

    /// <summary>
    /// Group of lists that pass items between each other (the ones with the same name on the page). Without a value (by
    /// default), items are only reordered within this list.
    /// </summary>
    [Parameter] public string? Group { get; set; }

    /// <summary>Items one below the other (default) or one next to the other.</summary>
    [Parameter] public Orientation Orientation { get; set; } = Orientation.Vertical;

    /// <summary>If <see langword="true"/>, items cannot be picked up from the list or dropped into it.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Items that cannot be picked up (others can be dropped around them). By default, none.</summary>
    [Parameter] public Func<TItem, bool>? ItemDisabled { get; set; }

    /// <summary>
    /// If <see langword="true"/>, items are only dragged from their <see cref="SortableHandle"/> (which is
    /// also what receives keyboard focus). By default they are dragged from any point.
    /// </summary>
    [Parameter] public bool Handle { get; set; }

    /// <summary>Classes of each item (the wrapper of <see cref="ItemTemplate"/>), e.g. <c>mb-3</c>.</summary>
    [Parameter] public string? ItemClass { get; set; }

    /// <summary>
    /// Time the finger must stay on an item to start dragging it (outside the handle); before that, the
    /// gesture scrolls the page. Default 100 ms.
    /// </summary>
    [Parameter] public TimeSpan TouchDelay { get; set; } = TimeSpan.FromMilliseconds(100);

    /// <summary>Consumer data that identifies the list (e.g. the column of the board); it arrives in the events.</summary>
    [Parameter] public object? Data { get; set; }

    /// <summary>Accessible name of the list (<c>aria-label</c>), also used in the announcements when moving between lists.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Name of each item in the keyboard announcements. Without a value, the localized text (<see cref="Ph4TextKeys.SortableItem"/>).</summary>
    [Parameter] public Func<TItem, string>? ItemLabel { get; set; }

    /// <summary>Keyboard instructions (hidden text). Without a value, the localized text (<see cref="Ph4TextKeys.SortableInstructions"/>).</summary>
    [Parameter] public string? Instructions { get; set; }

    /// <summary>Raised when an item is picked up (<see cref="SortableEventArgs{TItem}.NewIndex"/> is its current position).</summary>
    [Parameter] public EventCallback<SortableEventArgs<TItem>> OnStart { get; set; }

    /// <summary>Raised when an item is dropped in another position of the same list.</summary>
    [Parameter] public EventCallback<SortableEventArgs<TItem>> OnUpdate { get; set; }

    /// <summary>Raised in the target list when an item from another list is dropped into it.</summary>
    [Parameter] public EventCallback<SortableEventArgs<TItem>> OnAdd { get; set; }

    /// <summary>Raised in the source list when one of its items is dropped into another list (before <see cref="OnAdd"/>).</summary>
    [Parameter] public EventCallback<SortableEventArgs<TItem>> OnRemove { get; set; }

    /// <summary>Raised in the source list when any drag that is not canceled ends (also without a change of position).</summary>
    [Parameter] public EventCallback<SortableEventArgs<TItem>> OnEnd { get; set; }

    /// <summary>Identifier of the list in the <c>data-p4b-sortable</c> attribute.</summary>
    internal string ListId => _listId ??= ElementIds.Next("sortable");

    string ISortableList.ListId => ListId;

    private string InstructionsId => _instructionsId ??= ElementIds.Next("sortable-help");

    private bool Interactive => !IsStaticRendering;

    private string RoleDescription => GetText(Ph4TextKeys.SortableRoleDescription);

    private SortableRegistry Registry => _registry ??= Services.GetService<SortableRegistry>() ?? new SortableRegistry();

    private SortableDrag<TItem>? ActiveDrag => Registry.Active as SortableDrag<TItem>;

    /// <inheritdoc />
    protected override void OnInitialized() => Registry.Add(this);

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && RendererInfo.IsInteractive)
        {
            await AttachAsync();
        }

        if (_handle is null)
        {
            return;
        }

        // Focus returns to the grabbed item (Blazor has moved it in the DOM) or to the one just dropped.
        var indice = _focusGrabbed && ActiveDrag is { Keyboard: true } drag && ReferenceEquals(drag.Target, this)
            ? BuildView().FindIndex(e => e.State == SortableItemState.Grabbed)
            : _focusIndex ?? -1;
        _focusGrabbed = false;
        _focusIndex = null;
        if (indice >= 0)
        {
            await InvokeHandleAsync(FocusFunction, indice);
        }
    }

    void ISortableList.Refresh() => StateHasChanged();

    // -------------------------------------------------------------------------------------------------------------
    // View: the items with the provisional position of the drag in progress.
    // -------------------------------------------------------------------------------------------------------------

    internal readonly record struct Entry(TItem Item, SortableItemState State);

    private List<Entry> BuildView()
    {
        var items = Items ?? [];
        var drag = ActiveDrag;
        var vista = new List<Entry>(items.Count + 1);
        for (var i = 0; i < items.Count; i++)
        {
            if (drag is not null && ReferenceEquals(drag.Source, this) && i == drag.SourceIndex)
            {
                // The original: if the item is now in another list, it stays hidden in its place.
                if (!ReferenceEquals(drag.Target, this))
                {
                    vista.Add(new Entry(items[i], SortableItemState.Hidden));
                }

                continue;
            }

            vista.Add(new Entry(items[i], SortableItemState.Normal));
        }

        if (drag is not null && ReferenceEquals(drag.Target, this))
        {
            var visibles = vista.Count(e => e.State != SortableItemState.Hidden);
            var destino = Math.Clamp(drag.TargetIndex, 0, visibles);
            vista.Insert(PhysicalIndex(vista, destino),
                new Entry(drag.Item, drag.Keyboard ? SortableItemState.Grabbed : SortableItemState.Ghost));
        }

        return vista;
    }

    // Position in the view of the logical position "index" (not counting the hidden original).
    private static int PhysicalIndex(List<Entry> vista, int index)
    {
        var visibles = 0;
        for (var i = 0; i < vista.Count; i++)
        {
            if (vista[i].State == SortableItemState.Hidden)
            {
                continue;
            }

            if (visibles == index)
            {
                return i;
            }

            visibles++;
        }

        return vista.Count;
    }

    private int Count => Items?.Count ?? 0;

    // Number of positions where the dragged item can drop in this list.
    private int SlotsFor(SortableDrag drag) => ReferenceEquals(drag.Source, this) ? Count - 1 : Count;

    private object KeyOf(TItem item) => ItemKey is not null ? ItemKey(item) : item!;

    private bool IsItemDisabled(TItem item) => ItemDisabled?.Invoke(item) ?? false;

    private string? ItemClassValue(SortableItemState state, bool draggable) =>
        new CssBuilder(StyleProvider.SortableItem(state, draggable)).AddClass(ItemClass).Build();

    private SortableItemContext ContextFor(bool enabled) => new(Handle, enabled, InstructionsId, RoleDescription);

    private string NameOf(TItem item) => ItemLabel?.Invoke(item) ?? GetText(Ph4TextKeys.SortableItem);

    // Name of the drag's item in this list: that of its source list or, if it has none, that of this one.
    private string NameOf(SortableDrag<TItem> drag) =>
        (((SortableList<TItem>)drag.Source).ItemLabel ?? ItemLabel)?.Invoke(drag.Item) ?? GetText(Ph4TextKeys.SortableItem);

    private string ListName()
    {
        if ((AriaLabel ?? GetAdditionalAttribute("aria-label") as string) is { Length: > 0 } nombre)
        {
            return nombre;
        }

        var posicion = Group is null ? 0 : Registry.InGroup(Group).ToList().IndexOf(this);
        return FormatText(Ph4TextKeys.SortableList, Math.Max(posicion, 0) + 1);
    }

    // -------------------------------------------------------------------------------------------------------------
    // Pointer drag (from the JavaScript module).
    // -------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Internal use (JavaScript module): starts dragging item <paramref name="index"/> with the pointer. Returns
    /// <see langword="false"/> if it cannot.
    /// </summary>
    internal async Task<bool> OnDragStart(int index)
    {
        var aceptado = false;
        await InvokeAsync(async () =>
        {
            if (Registry.Active is { } anterior)
            {
                Cancel(anterior, focus: false);
            }

            aceptado = await StartAsync(index, keyboard: false);
        });
        return aceptado;
    }

    /// <summary>
    /// Internal use (JavaScript module): the item being dragged with the pointer would fall at position
    /// <paramref name="index"/> of the list <paramref name="listId"/>.
    /// </summary>
    internal Task OnDragMove(string listId, int index) => InvokeAsync(() =>
    {
        if (ActiveDrag is { Keyboard: false } drag && ReferenceEquals(drag.Source, this)
            && Registry.Find(listId) is SortableList<TItem> destino && CanDropIn(destino))
        {
            MoveTo(drag, destino, index);
        }
    });

    /// <summary>Internal use (JavaScript module): end of the pointer drag; <paramref name="commit"/> is false if canceled.</summary>
    internal Task OnDragEnd(bool commit) => InvokeAsync(async () =>
    {
        if (ActiveDrag is { Keyboard: false } drag && ReferenceEquals(drag.Source, this))
        {
            if (commit)
            {
                await CommitAsync(drag);
            }
            else
            {
                Cancel(drag, focus: false);
            }
        }
    });

    // -------------------------------------------------------------------------------------------------------------
    // Keyboard (the JavaScript module filters the keys of the focused element and prevents their default action).
    // -------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Internal use (JavaScript module): key <paramref name="key"/> on item <paramref name="index"/> (or its
    /// handle); <paramref name="rtl"/> if the list is written right to left.
    /// </summary>
    internal Task OnItemKeyDown(int index, string key, bool rtl) => InvokeAsync(async () =>
    {
        if (Registry.Active is SortableDrag<TItem> { Keyboard: true } drag && ReferenceEquals(drag.Target, this))
        {
            await KeyWhileGrabbedAsync(drag, key, rtl);
        }
        else if (key is " " or "Enter" && Registry.Active is null)
        {
            await StartAsync(index, keyboard: true);
        }
    });

    private async Task KeyWhileGrabbedAsync(SortableDrag<TItem> drag, string key, bool rtl)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        (string Previous, string Next, string PreviousList, string NextList) teclas = horizontal
            ? (rtl ? "ArrowRight" : "ArrowLeft", rtl ? "ArrowLeft" : "ArrowRight", "ArrowUp", "ArrowDown")
            : ("ArrowUp", "ArrowDown", rtl ? "ArrowRight" : "ArrowLeft", rtl ? "ArrowLeft" : "ArrowRight");

        if (key is " " or "Enter")
        {
            // The events come from the source list (this one is the target).
            await ((SortableList<TItem>)drag.Source).CommitAsync(drag);
        }
        else if (key == "Escape")
        {
            Cancel(drag, focus: true);
        }
        else if (key == "Tab")
        {
            Cancel(drag, focus: false);
        }
        else if (key == teclas.Previous || key == teclas.Next || key is "Home" or "End")
        {
            var destino = key == teclas.Previous ? drag.TargetIndex - 1
                : key == teclas.Next ? drag.TargetIndex + 1
                : key == "Home" ? 0
                : SlotsFor(drag);
            if (destino >= 0 && destino <= SlotsFor(drag) && destino != drag.TargetIndex)
            {
                MoveTo(drag, this, destino);
            }
        }
        else if ((key == teclas.PreviousList || key == teclas.NextList) && Group is not null)
        {
            var grupo = Registry.InGroup(Group);
            var paso = key == teclas.NextList ? 1 : -1;
            for (var i = grupo.ToList().IndexOf(this) + paso; i >= 0 && i < grupo.Count; i += paso)
            {
                if (grupo[i] is SortableList<TItem> lista && CanDropIn(drag, lista))
                {
                    MoveTo(drag, lista, Math.Min(drag.TargetIndex, lista.SlotsFor(drag)));
                    break;
                }
            }
        }
    }

    // -------------------------------------------------------------------------------------------------------------
    // Drag state (common to pointer and keyboard).
    // -------------------------------------------------------------------------------------------------------------

    private async Task<bool> StartAsync(int index, bool keyboard)
    {
        if (Disabled || !Interactive || Items is not { } items || index < 0 || index >= items.Count || IsItemDisabled(items[index]))
        {
            return false;
        }

        var drag = new SortableDrag<TItem>(this, index, items[index], keyboard);
        Registry.Active = drag;
        if (keyboard)
        {
            Announce(FormatText(Ph4TextKeys.SortableGrabbed, NameOf(drag.Item), index + 1, Count));
            _focusGrabbed = true;
        }

        StateHasChanged();
        await OnStart.InvokeAsync(new SortableEventArgs<TItem>(drag.Item, index, index, Data, Data, sameList: true));
        return true;
    }

    private bool CanDropIn(SortableList<TItem> destino) => ActiveDrag is { } drag && CanDropIn(drag, destino);

    private static bool CanDropIn(SortableDrag drag, SortableList<TItem> destino) =>
        ReferenceEquals(destino, drag.Source)
        || (!destino.Disabled && drag.Source.Group is { } grupo && string.Equals(grupo, destino.Group, StringComparison.Ordinal));

    private static void MoveTo(SortableDrag<TItem> drag, SortableList<TItem> destino, int index)
    {
        var anterior = (SortableList<TItem>)drag.Target;
        var posicion = Math.Clamp(index, 0, destino.SlotsFor(drag));
        if (ReferenceEquals(anterior, destino) && posicion == drag.TargetIndex)
        {
            return;
        }

        drag.Target = destino;
        drag.TargetIndex = posicion;
        if (drag.Keyboard)
        {
            var total = destino.SlotsFor(drag) + 1;
            var nombre = destino.NameOf(drag);
            destino.Announce(ReferenceEquals(anterior, destino)
                ? destino.FormatText(Ph4TextKeys.SortableMoved, nombre, posicion + 1, total)
                : destino.FormatText(Ph4TextKeys.SortableMovedToList, nombre, destino.ListName(), posicion + 1, total));
            destino._focusGrabbed = true;
        }

        Refresh(drag.Source, anterior, destino);
    }

    private static void Refresh(params ISortableList[] lists)
    {
        foreach (var lista in lists.Distinct())
        {
            lista.Refresh();
        }
    }

    private async Task CommitAsync(SortableDrag<TItem> drag)
    {
        Registry.Active = null;
        var destino = (SortableList<TItem>)drag.Target;
        var misma = ReferenceEquals(destino, this);
        var args = new SortableEventArgs<TItem>(drag.Item, drag.SourceIndex, drag.TargetIndex, Data, destino.Data, misma);

        var total = destino.Count + (misma ? 0 : 1);
        var aviso = !drag.Keyboard ? null : misma
            ? destino.FormatText(Ph4TextKeys.SortableDropped, destino.NameOf(drag), drag.TargetIndex + 1, total)
            : destino.FormatText(Ph4TextKeys.SortableDroppedInList, destino.NameOf(drag), destino.ListName(), drag.TargetIndex + 1, total);

        if (misma)
        {
            if (drag.TargetIndex != drag.SourceIndex)
            {
                await OnUpdate.InvokeAsync(args);
            }
        }
        else
        {
            await OnRemove.InvokeAsync(args);
            await destino.OnAdd.InvokeAsync(args);
        }

        await OnEnd.InvokeAsync(args);

        // After the events, once the consumer has applied the move: focus goes to the item in its place
        // (and, if the consumer has not applied it, the lists return to their order).
        if (aviso is not null)
        {
            destino.Announce(aviso);
            destino._focusIndex = drag.TargetIndex;
        }

        Refresh(this, destino);
    }

    private void Cancel(SortableDrag drag, bool focus)
    {
        Registry.Active = null;
        if (drag is SortableDrag<TItem> { Keyboard: true } d && d.Source is SortableList<TItem> origen)
        {
            origen.Announce(origen.FormatText(Ph4TextKeys.SortableCancelled, origen.NameOf(d.Item), d.SourceIndex + 1, origen.Count));
            if (focus)
            {
                origen._focusIndex = d.SourceIndex;
            }
        }

        Refresh(drag.Source, drag.Target);
    }

    private void Announce(string text) => _announcement = text;

    // -------------------------------------------------------------------------------------------------------------
    // JavaScript
    // -------------------------------------------------------------------------------------------------------------

    private async Task AttachAsync()
    {
        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _callbacks = DotNetObjectReference.Create(new JsCallbacks(this));
            _handle = await _module.InvokeAsync<IJSObjectReference>(CreateFunction, _element, _callbacks,
                new Dictionary<string, object?>
                {
                    ["touchDelay"] = Math.Max(0, (int)TouchDelay.TotalMilliseconds),
                    ["mirrorClass"] = StyleProvider.SortableMirror(),
                    ["draggingClass"] = StyleProvider.SortableDragging(),
                });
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
            // Without the module the list stays fixed (it is painted the same).
        }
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

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Registry.Remove(this);
        if (Registry.Active is { } drag && (ReferenceEquals(drag.Source, this) || ReferenceEquals(drag.Target, this)))
        {
            Registry.Active = null;
            foreach (var lista in new[] { drag.Source, drag.Target }.Distinct())
            {
                if (!ReferenceEquals(lista, this))
                {
                    lista.Refresh();
                }
            }
        }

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

    /// <summary>What the JS module calls (outside the component's public API).</summary>
    internal sealed class JsCallbacks(SortableList<TItem> owner)
    {
        /// <summary>
        /// Internal use (JavaScript module): starts dragging item <paramref name="index"/> with the pointer. Returns
        /// <see langword="false"/> if it cannot.
        /// </summary>
        [JSInvokable]
        public Task<bool> OnDragStart(int index) => owner.OnDragStart(index);

        /// <summary>
        /// Internal use (JavaScript module): the item being dragged with the pointer would fall at position
        /// <paramref name="index"/> of the list <paramref name="listId"/>.
        /// </summary>
        [JSInvokable]
        public Task OnDragMove(string listId, int index) => owner.OnDragMove(listId, index);

        /// <summary>Internal use (JavaScript module): end of the pointer drag; <paramref name="commit"/> is false if canceled.</summary>
        [JSInvokable]
        public Task OnDragEnd(bool commit) => owner.OnDragEnd(commit);

        /// <summary>
        /// Internal use (JavaScript module): key <paramref name="key"/> on item <paramref name="index"/> (or its
        /// handle); <paramref name="rtl"/> if the list is written right to left.
        /// </summary>
        [JSInvokable]
        public Task OnItemKeyDown(int index, string key, bool rtl) => owner.OnItemKeyDown(index, key, rtl);
    }
}

/// <summary>What a <see cref="SortableHandle"/> needs to know about the item that contains it.</summary>
/// <param name="HandleMode">Whether the list is dragged only from the handle.</param>
/// <param name="Enabled">Whether the item can be picked up (interactivity, list and item enabled).</param>
/// <param name="InstructionsId">Id of the keyboard instructions.</param>
/// <param name="RoleDescription">Text of <c>aria-roledescription</c>.</param>
internal sealed record SortableItemContext(bool HandleMode, bool Enabled, string InstructionsId, string RoleDescription);
