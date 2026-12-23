using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Command palette and quick jump (#105): a <see cref="Modal"/> with a search field and a list of items by
/// groups ("Pages", "Actions"...) that is navigated only with the keyboard. It is opened with <see cref="Keys"/> (default
/// <c>Mod+K</c>, registered in <see cref="HotkeyService"/>), with <see cref="ShowAsync"/> or with <c>@bind-Visible</c>.
/// </summary>
/// <typeparam name="TItem">Type of the items (pages, commands...).</typeparam>
/// <remarks>
/// <para><b>Search</b>: while typing, it waits for <see cref="Debounce"/> and calls <see cref="Search"/> (asynchronous and
/// cancelable: a new search cancels the previous one and its late results are discarded). With an empty query it shows
/// <see cref="RecentItems"/> (if any). Each item is a link (<see cref="ItemHref"/>: navigates) or a button that
/// fires <see cref="OnItemSelected"/> (runs a command); on its right it can have a detail
/// (<see cref="ItemDetail"/>) and a shortcut (<see cref="ItemShortcut"/>). The match is highlighted in the text
/// (<see cref="CommandHighlight"/>, also usable in <see cref="ItemTemplate"/>). When opened, the query starts
/// empty.</para>
/// <para><b>Keyboard</b> (ARIA <i>combobox</i> + <i>listbox</i> pattern): down/up arrows move through the items (circularly),
/// Home/End go to the first/last, Enter picks the active one and Escape closes. The active one is announced with
/// <c>aria-activedescendant</c> and kept in view. Focus goes to the field when opened, is trapped in the palette and
/// returns to the element that had it when closed (<see cref="Modal"/> does this). Pressing the shortcut again closes it.</para>
/// <para><b>Render modes</b> (<c>docs/render-modes.md</c>): requires interactivity. In <b>Static SSR</b> nothing is
/// rendered (not even the shortcut). In <b>prerendering</b>, when closed, nothing is painted either, and the shortcut and the
/// JavaScript (module <c>CommandPalette.razor.js</c>: stops the arrows, Home and End from moving the caret in the field and scrolls the list
/// to the active one) arrive with interactivity. Place only one per page, usually in the layout.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>
/// and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <see cref="Modal"/> (which has <c>aria-label</c> with
/// <see cref="AriaLabel"/>).</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;CommandPalette TItem="Command" Search="SearchAsync" ItemText="o =&gt; o.Title" ItemHref="o =&gt; o.Url"
///                 ItemShortcut="o =&gt; o.Shortcut" OnItemSelected="RunAsync" RecentItems="recent" /&gt;
///
/// @code {
///     async Task&lt;IEnumerable&lt;CommandGroup&lt;Command&gt;&gt;&gt; SearchAsync(string text, CancellationToken ct) =&gt;
///         [new("Pages", await api.SearchPagesAsync(text, ct)), new("Actions", FilterActions(text))];
/// }
/// </code>
/// </example>
public partial class CommandPalette<TItem> : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/CommandPalette/CommandPalette.razor.js";
    internal const string AttachFunction = "attach";
    internal const string DisposeFunction = "dispose";

    private readonly string _baseId = $"p4b-cmdk-{Guid.NewGuid():N}"[..17];

    private ElementReference _input;
    private ElementReference _list;
    private string _query = string.Empty;
    private IReadOnlyList<CommandGroup<TItem>> _visibleGroups = [];
    private List<TItem> _flat = [];
    private int _active = -1;
    private bool _visible;
    private bool _initialized;
    private bool _lastVisible;
    private bool _searching;
    private bool _searched;
    private CancellationTokenSource? _search;

    private IJSObjectReference? _module;
    private IJSObjectReference? _keyboard;
    private volatile bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    /// <summary>
    /// Search: receives the text and a <see cref="CancellationToken"/> (canceled if the user keeps typing or the
    /// palette is closed) and returns the groups of items.
    /// </summary>
    [Parameter, EditorRequired] public Func<string, CancellationToken, Task<IEnumerable<CommandGroup<TItem>>>> Search { get; set; } = default!;

    /// <summary>Recent items: shown (with the title <see cref="RecentTitle"/>) with an empty query.</summary>
    [Parameter] public IEnumerable<TItem>? RecentItems { get; set; }

    /// <summary>Title of the recent group. Without a value, the localized text (<see cref="Ph4TextKeys.CommandPaletteRecent"/>).</summary>
    [Parameter] public string? RecentTitle { get; set; }

    /// <summary>
    /// Template for the text of each item. Without it, <see cref="ItemText"/> (or <c>ToString()</c>) with the match
    /// highlighted. Inside, <see cref="CommandHighlight"/> highlights the current query.
    /// </summary>
    [Parameter] public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Text of each item if there is no <see cref="ItemTemplate"/>.</summary>
    [Parameter] public Func<TItem, string?>? ItemText { get; set; }

    /// <summary>Destination of each item: with it, the item is a link and choosing it navigates; without it, a button.</summary>
    [Parameter] public Func<TItem, string?>? ItemHref { get; set; }

    /// <summary>Detail on the right of each item (e.g. the folder or the vault).</summary>
    [Parameter] public Func<TItem, string?>? ItemDetail { get; set; }

    /// <summary>
    /// Shortcut on the right of each item, as a combination for <see cref="HotkeyCombination.Parse"/> (<c>"Mod+N"</c>);
    /// only displayed (<see cref="KeyboardShortcut"/>), not registered.
    /// </summary>
    [Parameter] public Func<TItem, string?>? ItemShortcut { get; set; }

    /// <summary>Fires when an item is chosen (click or Enter), after closing the palette.</summary>
    [Parameter] public EventCallback<TItem> OnItemSelected { get; set; }

    /// <summary>Whether it is open. Supports <c>@bind-Visible</c>.</summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>Fires when it is opened or closed.</summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    /// <summary>Shortcut that opens and closes it (default <c>"Mod+K"</c>: Ctrl+K, or Cmd+K on Mac); empty or <see langword="null"/>, none.</summary>
    [Parameter] public string? Keys { get; set; } = "Mod+K";

    /// <summary>Description of the shortcut in the help (<see cref="HotkeysHelp"/>). Without a value, the localized text (<see cref="Ph4TextKeys.CommandPaletteHotkeyDescription"/>).</summary>
    [Parameter] public string? HotkeyDescription { get; set; }

    /// <summary>Group of the shortcut in the help.</summary>
    [Parameter] public string? HotkeyGroup { get; set; }

    /// <summary>Wait after the last keystroke before searching (default 200 ms; <see cref="TimeSpan.Zero"/>: no wait).</summary>
    [Parameter] public TimeSpan Debounce { get; set; } = TimeSpan.FromMilliseconds(200);

    /// <summary>Minimum number of characters to search (default 1).</summary>
    [Parameter] public int MinLength { get; set; } = 1;

    /// <summary>Help text of the field. Without a value, the localized text (<see cref="Ph4TextKeys.CommandPalettePlaceholder"/>).</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Accessible name of the dialog, the field, and the list. Without a value, the localized text (<see cref="Ph4TextKeys.CommandPaletteAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Text while searching (if there are no results yet). Without a value, the localized text (<see cref="Ph4TextKeys.CommandPaletteSearching"/>).</summary>
    [Parameter] public string? SearchingText { get; set; }

    /// <summary>Text with no results. Without a value, the localized text (<see cref="Ph4TextKeys.CommandPaletteNoResults"/>).</summary>
    [Parameter] public string? NoResultsText { get; set; }

    /// <summary>
    /// Notice (hidden, for screen readers) with the total of results (by default, the localized texts
    /// <see cref="Ph4TextKeys.CommandPaletteCountOne"/> and <see cref="Ph4TextKeys.CommandPaletteCountMany"/>).
    /// </summary>
    [Parameter] public Func<int, string> CountText { get; set; }

    /// <summary>Creates the palette with the localized total of results.</summary>
    public CommandPalette() => CountText = n => n == 1
        ? GetText(Ph4TextKeys.CommandPaletteCountOne)
        : FormatText(Ph4TextKeys.CommandPaletteCountMany, n);

    /// <summary>Whether it is visible now.</summary>
    public bool IsVisible => _visible;

    /// <summary>Query typed now.</summary>
    public string Query => _query;

    private string AriaLabelOrDefault => AriaLabel ?? GetText(Ph4TextKeys.CommandPaletteAriaLabel);

    private string InputId => $"{_baseId}-input";

    private string ListId => $"{_baseId}-list";

    private bool HasQuery => _query.Trim().Length >= Math.Max(1, MinLength);

    private string? HighlightQuery => HasQuery ? _query : null;

    private IReadOnlyDictionary<string, object> ModalAttributes
    {
        get
        {
            var atributos = new Dictionary<string, object> { ["aria-label"] = AriaLabelOrDefault };
            if (AdditionalAttributes is not null)
            {
                foreach (var (nombre, valor) in AdditionalAttributes)
                {
                    atributos[nombre] = valor;
                }
            }
            return atributos;
        }
    }

    private string OptionId(int index) => $"{_baseId}-option-{index}";

    /// <summary>Shows it (with an empty query) and notifies with <see cref="VisibleChanged"/>.</summary>
    public Task ShowAsync() => SetVisibleAsync(true);

    /// <summary>Hides it and notifies with <see cref="VisibleChanged"/>.</summary>
    public Task HideAsync() => SetVisibleAsync(false);

    /// <summary>Opens it if it is closed and closes it if it is open.</summary>
    public Task ToggleAsync() => SetVisibleAsync(!_visible);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!_initialized || Visible != _lastVisible)
        {
            _initialized = true;
            _lastVisible = Visible;
            if (Visible != _visible)
            {
                ApplyVisible(Visible);
            }
        }

        // The recent items can change while it is open (without losing the active one).
        if (!HasQuery)
        {
            ShowRecent(keepActive: true);
        }
    }

    private void ApplyVisible(bool visible)
    {
        _visible = visible;
        CancelSearch();
        _query = string.Empty;
        _searching = false;
        _searched = false;
        ShowRecent();
    }

    private async Task SetVisibleAsync(bool visible)
    {
        if (_visible == visible || _disposed)
        {
            return;
        }

        ApplyVisible(visible);
        StateHasChanged();
        await VisibleChanged.InvokeAsync(visible);
    }

    private Task OnModalVisibleChangedAsync(bool visible) => SetVisibleAsync(visible);

    private void ShowRecent(bool keepActive = false)
    {
        var recientes = RecentItems?.ToList() ?? [];
        SetGroups(recientes.Count == 0 ? [] : [new CommandGroup<TItem>(RecentTitle ?? GetText(Ph4TextKeys.CommandPaletteRecent), recientes)], keepActive);
    }

    // The active item starts at the first one: Enter picks the first result without touching the arrows.
    private void SetGroups(IReadOnlyList<CommandGroup<TItem>> groups, bool keepActive = false)
    {
        _visibleGroups = groups;
        _flat = [.. groups.SelectMany(g => g.Items)];
        _active = keepActive && _active >= 0 && _active < _flat.Count ? _active
            : _flat.Count > 0 ? 0 : -1;
    }

    private async Task OnInputAsync(ChangeEventArgs args)
    {
        _query = args.Value?.ToString() ?? string.Empty;
        await StartSearchAsync(_query);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        if (args.IsComposing)
        {
            return;
        }

        switch (args.Key)
        {
            case "ArrowDown":
                Move(1);
                break;
            case "ArrowUp":
                Move(-1);
                break;
            case "Home":
                _active = _flat.Count > 0 ? 0 : -1;
                break;
            case "End":
                _active = _flat.Count - 1;
                break;
            case "Enter":
                if (_active >= 0 && _active < _flat.Count)
                {
                    await SelectAsync(_flat[_active], navigate: true);
                }
                break;
            case "Escape":
                await SetVisibleAsync(false);
                break;
        }
    }

    private void Move(int delta)
    {
        if (_flat.Count == 0)
        {
            return;
        }

        _active = _active < 0
            ? (delta > 0 ? 0 : _flat.Count - 1)
            : (_active + delta + _flat.Count) % _flat.Count;
    }

    private async Task SelectAsync(TItem item, bool navigate)
    {
        await SetVisibleAsync(false);
        await OnItemSelected.InvokeAsync(item);
        // A click on a link navigates by itself; with Enter it has to navigate from here.
        if (navigate && ItemHref?.Invoke(item) is { } href)
        {
            Navigation.NavigateTo(href);
        }
    }

    private async Task StartSearchAsync(string query)
    {
        CancelSearch();
        if (!HasQuery || Search is null)
        {
            _searched = false;
            _searching = false;
            if (HasQuery)
            {
                SetGroups([]);
            }
            else
            {
                ShowRecent();
            }
            return;
        }

        using var cts = new CancellationTokenSource();
        _search = cts;
        try
        {
            if (Debounce > TimeSpan.Zero)
            {
                await Task.Delay(Debounce, TimeProvider, cts.Token);
            }

            _searching = true;
            _searched = false;
            SetGroups([]);
            StateHasChanged();

            var groups = (await Search(query, cts.Token)).ToList();
            if (cts.IsCancellationRequested || _disposed)
            {
                return;
            }

            SetGroups(groups);
            _searched = true;
            _searching = false;
            StateHasChanged();
        }
        catch (OperationCanceledException)
        {
            // Another key arrived, the query was cleared or the palette was closed: this search's results are no longer valid.
        }
        finally
        {
            if (ReferenceEquals(_search, cts))
            {
                _search = null;
            }
        }
    }

    private void CancelSearch()
    {
        var actual = _search;
        _search = null;
        actual?.Cancel();
    }

    // Once it has finished opening (the field is already on the page): field keys and scrolling to the active item, in the browser.
    private async Task AttachJsAsync()
    {
        if (_disposed || _keyboard is not null || !RendererInfo.IsInteractive)
        {
            return;
        }

        try
        {
            _module ??= await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            var keyboard = await _module.InvokeAsync<IJSObjectReference>(AttachFunction, _input, _list);
            if (_disposed || !_visible)
            {
                await DisposeKeyboardAsync(keyboard);
            }
            else
            {
                _keyboard = keyboard;
            }
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (JSException)
        {
            // The module could not be loaded: the component works without it.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
        }
    }

    private async Task DetachJsAsync()
    {
        var keyboard = _keyboard;
        _keyboard = null;
        if (keyboard is not null)
        {
            await DisposeKeyboardAsync(keyboard);
        }
    }

    private static async Task DisposeKeyboardAsync(IJSObjectReference keyboard)
    {
        try
        {
            await keyboard.InvokeVoidAsync(DisposeFunction);
            await keyboard.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is closed: there is no page left to talk to.
        }
        catch (JSException)
        {
            // The browser side is already gone: nothing to release.
        }
        catch (OperationCanceledException)
        {
            // The call was canceled (closing circuit or timeout): nothing else to do.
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

        CancelSearch();
        await DetachJsAsync();
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // The circuit is closed: there is no page left to talk to.
            }
            _module = null;
        }
        GC.SuppressFinalize(this);
    }
}
