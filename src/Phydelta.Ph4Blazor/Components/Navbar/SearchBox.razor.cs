using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Search box with dropdown results:
/// as you type, waits for <see cref="Debounce"/>, calls <see cref="Search"/> (asynchronous and cancelable) and shows the
/// results by groups (<see cref="SearchResultGroup{TItem}"/>) with the total, result template
/// (<see cref="ItemTemplate"/>) and keyboard navigation.
/// </summary>
/// <typeparam name="TItem">Type of the results.</typeparam>
/// <remarks>
/// <para><b>Behavior</b>: the results open when typing and when the field gets focus
/// (with <see cref="EmptyContent"/>, also when empty, e.g. for "recent searches") and close with a click
/// outside, when focus leaves, with Escape (a second press empties the field) or with the X, which also empties the search. A
/// new search cancels the previous one (<see cref="CancellationToken"/>) and its late results are discarded.</para>
/// <para>Keyboard (ARIA <i>combobox</i> pattern): arrow down/up moves through the results (the active one is announced with
/// <c>aria-activedescendant</c>), Enter chooses the active one (navigates to <see cref="ItemHref"/> and raises
/// <see cref="OnItemSelected"/>) or, without an active one, submits the search (<see cref="OnSubmit"/> and, with <see cref="Action"/>,
/// navigates to <c>Action?Name=text</c>).</para>
/// <para><b>Render modes</b>: live search requires interactivity. In <b>Static SSR</b> it is a normal <c>GET</c> form
/// to <see cref="Action"/> (the results page reads <c>?q=</c> with
/// <c>[SupplyParameterFromQuery]</c>); without <see cref="Action"/> the field is rendered <b>disabled</b>. In the
/// <b>prerendering</b> the markup is the interactive one. The JavaScript (click-outside close, from the popup support
/// module) is only loaded while the results are open.</para>
/// <para>Accessibility: <c>&lt;form role="search"&gt;</c>; the field is a <c>role="combobox"</c> with
/// <c>aria-expanded</c>, <c>aria-controls</c> and <c>aria-autocomplete="list"</c>; the results, a
/// <c>role="listbox"</c> with groups (<c>role="group"</c> with the title) and options (<c>role="option"</c>,
/// <c>aria-selected</c>); the total and the states ("Searching…" (es: "Buscando…"), "No results" (es: "Sin resultados")) are <c>role="status"</c>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container
/// (<c>search-box</c>). In the top bar, put <see cref="Navbar"/> (and usually <c>Size="Size.Small"</c>).</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;SearchBox TItem="Product" Search="SearchAsync" ItemHref="p =&gt; $"products/{p.Id}"" Action="search" Navbar="true" Size="Size.Small"&gt;
///   &lt;ItemTemplate&gt;&lt;strong&gt;@context.Name&lt;/strong&gt; &lt;small&gt;@context.Price&lt;/small&gt;&lt;/ItemTemplate&gt;
/// &lt;/SearchBox&gt;
///
/// @code {
///     async Task&lt;IEnumerable&lt;SearchResultGroup&lt;Product&gt;&gt;&gt; SearchAsync(string text, CancellationToken ct) =&gt;
///         [new("Products", await api.SearchAsync(text, ct))];
/// }
/// </code>
/// </example>
public partial class SearchBox<TItem> : IAsyncDisposable
{
    private readonly string _baseId = $"p4b-search-{Guid.NewGuid():N}"[..19];

    private ElementReference _form;
    private ElementReference _menu;
    private string? _query;
    private string? _valueParameter;
    private IReadOnlyList<SearchResultGroup<TItem>> _groups = [];
    private List<TItem> _flat = [];
    private int _total;
    private int _active = -1;
    private bool _open;
    private bool _searching;
    private bool _searched;
    private CancellationTokenSource? _search;

    private OverlayJsModule? _module;
    private DotNetObjectReference<OverlayCallbacks>? _callbacks;
    private OverlayJsHandle? _dismiss;
    private bool _attached;
    private bool _syncing;
    private bool _disposed;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    /// <summary>
    /// Search: receives the text and a <see cref="CancellationToken"/> (canceled if the user keeps typing) and
    /// returns the groups of results.
    /// </summary>
    [Parameter] public Func<string, CancellationToken, Task<IEnumerable<SearchResultGroup<TItem>>>>? Search { get; set; }

    /// <summary>Template for each result. Without it, <see cref="ItemText"/> or <c>ToString()</c>.</summary>
    [Parameter] public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Text of each result if there is no <see cref="ItemTemplate"/>.</summary>
    [Parameter] public Func<TItem, string?>? ItemText { get; set; }

    /// <summary>Destination of each result: with it, the result is a link; without it, a button.</summary>
    [Parameter] public Func<TItem, string?>? ItemHref { get; set; }

    /// <summary>Raised when a result is chosen (click or Enter).</summary>
    [Parameter] public EventCallback<TItem> OnItemSelected { get; set; }

    /// <summary>Raised when the search is submitted (Enter without an active result) with the text.</summary>
    [Parameter] public EventCallback<string> OnSubmit { get; set; }

    /// <summary>Text of the search. Supports <c>@bind-Value</c>.</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>Raised when the text changes (also when it is emptied with the X).</summary>
    [Parameter] public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>Wait after the last keystroke before searching (default 300 ms; <see cref="TimeSpan.Zero"/>: no wait).</summary>
    [Parameter] public TimeSpan Debounce { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>Minimum number of characters to search (default 1).</summary>
    [Parameter] public int MinLength { get; set; } = 1;

    /// <summary>
    /// Results page (<c>action</c> attribute of the <c>GET</c> form): destination when submitting without an active result, and
    /// non-interactive fallback in Static SSR.
    /// </summary>
    [Parameter] public string? Action { get; set; }

    /// <summary>Name of the field in the URL of <see cref="Action"/> (default <c>q</c>).</summary>
    [Parameter] public string Name { get; set; } = "q";

    /// <summary>Placeholder text of the field. Without a value, the localized text (<see cref="Ph4TextKeys.SearchBoxPlaceholder"/>).</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Accessible name of the field and of the results list. Without a value, the localized text (<see cref="Ph4TextKeys.SearchBoxAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    private string AriaLabelOrDefault => AriaLabel ?? GetText(Ph4TextKeys.SearchBoxAriaLabel);

    /// <summary>Accessible name of the X that empties the search. Without a value, the localized text (<see cref="Ph4TextKeys.SearchBoxDismiss"/>).</summary>
    [Parameter] public string? ClearLabel { get; set; }

    /// <summary>Text while searching (if there are no results yet). Without a value, the localized text (<see cref="Ph4TextKeys.SearchBoxSearching"/>).</summary>
    [Parameter] public string? SearchingText { get; set; }

    /// <summary>Text with no results. Without a value, the localized text (<see cref="Ph4TextKeys.SearchBoxNoResults"/>).</summary>
    [Parameter] public string? NoResultsText { get; set; }

    /// <summary>
    /// Text of the total of results (by default, the localized texts <see cref="Ph4TextKeys.SearchBoxCountOne"/> and
    /// <see cref="Ph4TextKeys.SearchBoxCountMany"/>: "1 result", "24 results" (es: "1 resultado", "24 resultados")).
    /// </summary>
    [Parameter] public Func<int, string> CountText { get; set; }

    /// <summary>Creates the search box with the localized total of results.</summary>
    public SearchBox() => CountText = n => n == 1
        ? GetText(Ph4TextKeys.SearchBoxCountOne)
        : FormatText(Ph4TextKeys.SearchBoxCountMany, n);

    /// <summary>Whether it shows the total of results (default, yes).</summary>
    [Parameter] public bool ShowCount { get; set; } = true;

    /// <summary>Content with the field empty and focused (recent searches, suggestions…).</summary>
    [Parameter] public RenderFragment? EmptyContent { get; set; }

    /// <summary>Rounded field (<c>rounded-pill</c>). Default, yes.</summary>
    [Parameter] public bool Pill { get; set; } = true;

    /// <summary>Size of the field (in the top bar it is usually <see cref="Size.Small"/>).</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>Style of the top bar (<c>navbar-top-search-box</c>).</summary>
    [Parameter] public bool Navbar { get; set; }

    /// <summary>Disables the field.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Whether the results are open right now.</summary>
    public bool IsOpen => _open;

    private string InputId => $"{_baseId}-input";

    private string ListId => $"{_baseId}-list";

    private bool IsDisabled => Disabled || (IsStaticRendering && Action is null);

    private bool HasQuery => (_query?.Length ?? 0) >= Math.Max(1, MinLength);

    private bool ShowsEmptyContent => EmptyContent is not null && string.IsNullOrEmpty(_query);

    private string OptionId(int index) => $"{_baseId}-option-{index}";

    /// <summary>Closes the results.</summary>
    public Task CloseAsync() => SetOpenAsync(false);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Value != _valueParameter)
        {
            _valueParameter = Value;
            _query = Value;
        }
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender) =>
        RendererInfo.IsInteractive ? SyncJsAsync() : Task.CompletedTask;

    private async Task OnInputAsync(ChangeEventArgs args)
    {
        _query = args.Value?.ToString() ?? string.Empty;
        _active = -1;
        await ValueChanged.InvokeAsync(_query);
        await StartSearchAsync(_query);
    }

    private Task OnFocusAsync() =>
        ShowsEmptyContent || (HasQuery && (_searched || _searching)) ? SetOpenAsync(true) : Task.CompletedTask;

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        switch (args.Key)
        {
            case "ArrowDown":
                await MoveAsync(1);
                break;
            case "ArrowUp":
                await MoveAsync(-1);
                break;
            case "Escape":
                if (_open)
                {
                    await SetOpenAsync(false);
                }
                else if (!string.IsNullOrEmpty(_query))
                {
                    await ClearAsync();
                }
                break;
        }
    }

    private async Task MoveAsync(int delta)
    {
        if (_flat.Count == 0)
        {
            return;
        }

        if (!_open)
        {
            await SetOpenAsync(true);
            _active = delta > 0 ? 0 : _flat.Count - 1;
            return;
        }

        _active = _active < 0
            ? (delta > 0 ? 0 : _flat.Count - 1)
            : (_active + delta + _flat.Count) % _flat.Count;
    }

    private async Task OnSubmitAsync()
    {
        if (_open && _active >= 0 && _active < _flat.Count)
        {
            await SelectAsync(_flat[_active], navigate: true);
            return;
        }

        var query = _query ?? string.Empty;
        await SetOpenAsync(false);
        await OnSubmit.InvokeAsync(query);
        if (Action is not null)
        {
            Navigation.NavigateTo($"{Action}{(Action.Contains('?', StringComparison.Ordinal) ? '&' : '?')}{Uri.EscapeDataString(Name)}={Uri.EscapeDataString(query)}");
        }
    }

    private async Task SelectAsync(TItem item, bool navigate)
    {
        await SetOpenAsync(false);
        await OnItemSelected.InvokeAsync(item);
        // A click on a link navigates by itself; with Enter it must navigate from here.
        if (navigate && ItemHref?.Invoke(item) is { } href)
        {
            Navigation.NavigateTo(href);
        }
    }

    private async Task ClearAsync()
    {
        CancelSearch();
        _query = string.Empty;
        _groups = [];
        _flat = [];
        _total = 0;
        _active = -1;
        _searched = false;
        _searching = false;
        await ValueChanged.InvokeAsync(_query);
        await SetOpenAsync(ShowsEmptyContent && _open);
    }

    private async Task StartSearchAsync(string query)
    {
        CancelSearch();
        if (!HasQuery || Search is null)
        {
            _groups = [];
            _flat = [];
            _total = 0;
            _searched = false;
            _searching = false;
            await SetOpenAsync(ShowsEmptyContent);
            return;
        }

        var cts = new CancellationTokenSource();
        _search = cts;
        try
        {
            if (Debounce > TimeSpan.Zero)
            {
                await Task.Delay(Debounce, TimeProvider, cts.Token);
            }

            _searching = true;
            await SetOpenAsync(true);
            StateHasChanged();

            var groups = (await Search(query, cts.Token)).ToList();
            if (cts.IsCancellationRequested || _disposed)
            {
                return;
            }

            _groups = groups;
            _flat = groups.SelectMany(g => g.Items).ToList();
            _total = _flat.Count;
            _active = -1;
            _searched = true;
            _searching = false;
            StateHasChanged();
        }
        catch (OperationCanceledException)
        {
            // Another key arrived or the search was cleared: this search's results are no longer valid.
        }
        finally
        {
            if (ReferenceEquals(_search, cts))
            {
                _search = null;
            }
            cts.Dispose();
        }
    }

    private void CancelSearch()
    {
        var actual = _search;
        _search = null;
        actual?.Cancel();
    }

    private Task SetOpenAsync(bool open)
    {
        if (_open != open && !_disposed)
        {
            _open = open;
            if (!open)
            {
                _active = -1;
            }
            StateHasChanged();
        }
        return Task.CompletedTask;
    }

    private Task OnDismissedAsync(OverlayDismissReason reason) => InvokeAsync(() => reason switch
    {
        OverlayDismissReason.ClickOutside or OverlayDismissReason.FocusOutside => SetOpenAsync(false),
        _ => Task.CompletedTask,
    });

    // Close on click outside or when focus leaves: only while the results are open.
    private async Task SyncJsAsync()
    {
        if (_syncing)
        {
            return;
        }

        _syncing = true;
        try
        {
            while (!_disposed && _open != _attached)
            {
                if (_open)
                {
                    _attached = true;
                    _module ??= new OverlayJsModule(JS);
                    _callbacks ??= DotNetObjectReference.Create(new OverlayCallbacks { Dismissed = OnDismissedAsync });
                    var handle = await _module.DismissAsync(_form, _menu, _callbacks, escape: false);
                    if (handle is not null && (_disposed || !_attached))
                    {
                        await handle.DisposeAsync();
                    }
                    else
                    {
                        _dismiss = handle;
                    }
                }
                else
                {
                    _attached = false;
                    var handle = _dismiss;
                    _dismiss = null;
                    if (handle is not null)
                    {
                        await handle.DisposeAsync();
                    }
                }
            }
        }
        finally
        {
            _syncing = false;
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
        var handle = _dismiss;
        _dismiss = null;
        if (handle is not null)
        {
            await handle.DisposeAsync();
        }
        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }
        _callbacks?.Dispose();
        _callbacks = null;
        GC.SuppressFinalize(this);
    }
}
