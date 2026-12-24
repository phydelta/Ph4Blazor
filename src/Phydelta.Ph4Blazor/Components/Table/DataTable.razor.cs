using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using System.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Data table with declarative columns (<see cref="PropertyColumn{TItem, TProp}"/>, <see cref="TemplateColumn{TItem}"/>),
/// sorting by one or several columns, global and per-column search, paging with <see cref="Pagination"/>, bulk selection
/// with actions, virtualization, and loading and empty states. It replaces list.js and the bulk selection
/// and remote loading done with JavaScript.
/// </summary>
/// <typeparam name="TItem">Type of the rows.</typeparam>
/// <remarks>
/// <para><b>Data.</b> Local with <see cref="Items"/> (in memory; if it is an <see cref="IQueryable{T}"/> from a provider
/// such as Entity Framework, sorting, text-column search and the page are translated into the query, which runs
/// synchronously) or remote with <see cref="ItemsProvider"/> (asynchronous and cancelable: it receives the page, the sort,
/// the search and the filters). The table asks for data again when <see cref="Items"/> changes (another reference) or
/// <see cref="ItemsProvider"/>, when sorting, searching or paging, and with <see cref="RefreshDataAsync"/>; if you modify the same
/// collection, call <see cref="RefreshDataAsync"/>.</para>
/// <para><b>Search.</b> In memory, case- and accent-insensitive (with the table's culture) on the text of the
/// <see cref="DataTableColumn{TItem}.Searchable"/> columns (that of <see cref="PropertyColumn{TItem, TProp}"/> or the
/// <c>SearchValue</c> of <see cref="TemplateColumn{TItem}"/>). <see cref="Debounce"/> is applied after the last
/// keystroke; Enter applies it immediately and Escape clears it.</para>
/// <para><b>Selection.</b> With <see cref="Selectable"/>, one checkbox per row and another in the header for the rows of the
/// page (indeterminate if only some are; with <see cref="Virtualize"/> and local data, all the filtered rows).
/// The selection is bound with <c>@bind-SelectedItems</c> and is kept when changing page, sorting or searching; rows are
/// compared with <see cref="ItemKey"/>. With selected rows, <see cref="BulkActions"/> replaces
/// <see cref="ToolbarContent"/>.</para>
/// <para><b>Render modes.</b> In Static SSR the table is painted with the initial order and the given page. Without
/// <see cref="UseQueryString"/>, the headers stay as text, and the search, filters, paging, "Show all" and the
/// checkboxes come out <b>disabled</b>. With <see cref="UseQueryString"/> the state lives in the URL: the headers and
/// pages are links, and the search and filters are a GET form, so everything also works without interactivity
/// (except selection). <see cref="Virtualize"/> requires interactivity: in Static SSR rows are paged with
/// <see cref="PageSize"/> (or all are painted). In prerendering the markup is the interactive one. With interactivity, JavaScript
/// is only used for the indeterminate state of the header checkbox (module <c>DataTable.razor.js</c>, loaded the
/// first time it is needed).</para>
/// <para><b>Accessibility.</b> <c>&lt;th scope="col"&gt;</c> headers with sort buttons (Enter/Space) and
/// <c>aria-sort</c> on the main column; <c>aria-busy</c> while loading; <c>aria-rowcount</c>/<c>aria-rowindex</c>
/// when paging; checkboxes with an accessible name (<see cref="ItemLabel"/>); summary with <c>role="status"</c>.</para>
/// <para><b>CSP.</b> No own <c>style</c> attributes; with <see cref="Virtualize"/>, the spacers of Blazor's
/// <c>Virtualize</c> carry <c>style="height: …px"</c> (see <c>docs/csp.md</c>).</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container;
/// the classes of the <c>&lt;table&gt;</c> go in <see cref="TableClass"/>. Delegates and templates cannot be serialized: do not
/// apply <c>@rendermode</c> directly to the table (see <c>docs/render-modes.md</c>). Guide and comparison with
/// QuickGrid in <c>docs/tables.md</c>.</para>
/// </remarks>
[CascadingTypeParameter(nameof(TItem))]
[SuppressMessage("Usage", "BL0011", Justification = "ItemComparer is set through VirtualizeParameters (only .NET 11 has it).")]
public partial class DataTable<TItem> : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Phydelta.Ph4Blazor/Components/Table/DataTable.razor.js";
    internal const string CheckStateFunction = "setCheckState";

    private const string QuerySort = "sort";
    private const string QueryPage = "page";
    private const string QuerySearch = "q";
    private const string QueryFilterPrefix = "f.";
    private const string QueryAll = "all";

    private readonly List<DataTableColumn<TItem>> _columns = [];
    private readonly List<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)> _sort = [];
    private readonly Dictionary<DataTableColumn<TItem>, string> _filters = [];
    private readonly string _baseId = ElementIds.Next("data-table");
    private readonly ItemsProviderDelegate<TItem> _virtualProvider;

    private List<TItem> _selected = [];
    private HashSet<object> _selectedKeys = [];
    private IReadOnlyList<TItem> _rows = [];
    private List<TItem>? _localView;
    private bool _viewDirty = true;
    private int _total;
    private int _page = 1;
    private bool _showAll;
    private string _search = string.Empty;
    private string _searchInput = string.Empty;
    private bool _collected;
    private bool _loading;
    private bool _loaded;

    private IEnumerable<TItem>? _lastItems;
    private DataTableItemsProvider<TItem>? _lastProvider;
    private IReadOnlyList<TItem>? _lastSelectedParameter;
    private int _lastCurrentPage = int.MinValue;
    private string? _lastSearchText;
    private bool _lastSearchTextSet;

    private CancellationTokenSource? _loadCts;
    private CancellationTokenSource? _inputCts;
    private Virtualize<TItem>? _virtualize;
    private ElementReference _selectAllInput;
    private IJSObjectReference? _module;
    private bool _indeterminate;
    private bool _indeterminateApplied;
    private bool _listening;
    private volatile bool _disposed;

    /// <summary>Creates the table.</summary>
    public DataTable() => _virtualProvider = ProvideVirtualItemsAsync;

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    // -----------------------------------------------------------------------------------------------------
    // Data and columns
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Columns (<see cref="PropertyColumn{TItem, TProp}"/>, <see cref="TemplateColumn{TItem}"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Local rows (in-memory list or <see cref="IQueryable{T}"/>). Not combined with <see cref="ItemsProvider"/>.</summary>
    [Parameter] public IEnumerable<TItem>? Items { get; set; }

    /// <summary>Remote data source (paged, sorted and filtered by whoever implements it). Not combined with <see cref="Items"/>.</summary>
    [Parameter] public DataTableItemsProvider<TItem>? ItemsProvider { get; set; }

    /// <summary>
    /// Identity of a row for selection (for example, <c>p =&gt; p.Id</c>). Essential with
    /// <see cref="ItemsProvider"/>, which creates new objects on each request. Without it, the row itself.
    /// </summary>
    [Parameter] public Func<TItem, object>? ItemKey { get; set; }

    /// <summary>Classes of each <c>&lt;tr&gt;</c> depending on the row (for example, <c>StyleProvider.TableVariant(Color.Danger)</c>).</summary>
    [Parameter] public Func<TItem, string?>? RowClass { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // Appearance
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Color variant of the whole table (<c>table-dark</c>…).</summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>Striped rows (<c>table-striped</c>).</summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>Highlights the row under the pointer (<c>table-hover</c>).</summary>
    [Parameter] public bool Hover { get; set; }

    /// <summary>Borders on all cells (<c>table-bordered</c>).</summary>
    [Parameter] public bool Bordered { get; set; }

    /// <summary>No borders (<c>table-borderless</c>).</summary>
    [Parameter] public bool Borderless { get; set; }

    /// <summary>Compact (<c>table-sm</c>); default, yes.</summary>
    [Parameter] public bool Small { get; set; } = true;

    /// <summary>
    /// Wraps the table in a container with horizontal scrolling: the width up to which it scrolls
    /// (<c>table-responsive-md</c>…). By default, <see cref="Breakpoint.ExtraSmall"/>: at all widths;
    /// <see langword="null"/>, no container.
    /// </summary>
    [Parameter] public Breakpoint? Responsive { get; set; } = Breakpoint.ExtraSmall;

    /// <summary>
    /// Additional classes of the responsive wrapper. With <see cref="Virtualize"/>, give it a height (and vertical
    /// scrolling): it is the container that scrolls.
    /// </summary>
    [Parameter] public string? WrapperClass { get; set; }

    /// <summary>Additional classes of the <c>&lt;table&gt;</c>.</summary>
    [Parameter] public string? TableClass { get; set; }

    /// <summary>Classes of the <c>&lt;thead&gt;</c> (for example, <c>sticky-top</c> with <see cref="Virtualize"/>).</summary>
    [Parameter] public string? HeadClass { get; set; }

    /// <summary>Table title (<c>&lt;caption&gt;</c>).</summary>
    [Parameter] public RenderFragment? Caption { get; set; }

    /// <summary>Accessible name of the <c>&lt;table&gt;</c> if there is no <see cref="Caption"/>.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // Sorting and search
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Sorting by one column (default) or by several.</summary>
    [Parameter] public DataTableSortMode SortMode { get; set; }

    /// <summary>Shows the global search field above the table.</summary>
    [Parameter] public bool ShowSearch { get; set; }

    /// <summary>
    /// Search text. For <c>@bind-SearchText</c> (for example, with a custom field outside the table). With
    /// <see cref="UseQueryString"/> the URL takes precedence.
    /// </summary>
    [Parameter] public string? SearchText { get; set; }

    /// <summary>Invoked when the applied search changes.</summary>
    [Parameter] public EventCallback<string> SearchTextChanged { get; set; }

    /// <summary>Waits after the last keystroke before searching or filtering (default 300 ms).</summary>
    [Parameter] public TimeSpan Debounce { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>Example text of the search field. Without a value, the localized one (<see cref="Ph4TextKeys.SearchBoxPlaceholder"/>).</summary>
    [Parameter] public string? SearchPlaceholder { get; set; }

    /// <summary>Accessible name of the search field. Without a value, the localized one (<see cref="Ph4TextKeys.DataTableSearchLabel"/>).</summary>
    [Parameter] public string? SearchLabel { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // Paging
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Rows per page (default 10); 0, no paging.</summary>
    [Parameter] public int PageSize { get; set; } = 10;

    /// <summary>Current page, from 1. For <c>@bind-CurrentPage</c>. With <see cref="UseQueryString"/> the URL takes precedence.</summary>
    [Parameter] public int CurrentPage { get; set; } = 1;

    /// <summary>Invoked when the page changes (also when going back to the first one by sorting or searching).</summary>
    [Parameter] public EventCallback<int> CurrentPageChanged { get; set; }

    /// <summary>Shows the summary "1 to 5 of 43 items" (es: "1 a 5 de 43 elementos") (default, yes).</summary>
    [Parameter] public bool ShowInfo { get; set; } = true;

    /// <summary>Adds "Show all"/"Show less" (es: "Ver todo"/"Ver menos") to the summary (all rows on one page).</summary>
    [Parameter] public bool ShowViewAll { get; set; }

    /// <summary>Size of the <see cref="Pagination"/>.</summary>
    [Parameter] public Size PaginationSize { get; set; }

    /// <summary>Alignment of the <see cref="Pagination"/> within the footer.</summary>
    [Parameter] public Alignment Alignment { get; set; }

    /// <summary>Footer template instead of the summary and the <see cref="Pagination"/> (buttons "Previous"/"Next" (es: "Anterior"/"Siguiente")…).</summary>
    [Parameter] public RenderFragment<DataTablePagerContext>? PagerContent { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // Virtualization
    // -----------------------------------------------------------------------------------------------------

    /// <summary>
    /// Paints only the visible rows with <see cref="Virtualize{TItem}"/> (without paging). Requires interactivity and a
    /// container with a height (<see cref="WrapperClass"/>).
    /// </summary>
    [Parameter] public bool Virtualize { get; set; }

    /// <summary>Height of each row in px with <see cref="Virtualize"/> (default 37, a one-line row of <c>table-sm</c>).</summary>
    [Parameter] public float ItemSize { get; set; } = 37;

    /// <summary>Extra rows painted outside the view with <see cref="Virtualize"/> (default 3).</summary>
    [Parameter] public int OverscanCount { get; set; } = 3;

    // -----------------------------------------------------------------------------------------------------
    // Selection
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Adds the checkbox column to select rows.</summary>
    [Parameter] public bool Selectable { get; set; }

    /// <summary>Selected rows. For <c>@bind-SelectedItems</c>.</summary>
    [Parameter] public IReadOnlyList<TItem>? SelectedItems { get; set; }

    /// <summary>Invoked with the new selection when rows are checked or unchecked.</summary>
    [Parameter] public EventCallback<IReadOnlyList<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Text that identifies a row in the accessible name of its checkbox ("Select row Anna" (es: "Seleccionar la fila Anna")). Without it, its number.</summary>
    [Parameter] public Func<TItem, string>? ItemLabel { get; set; }

    /// <summary>Accessible name of the header checkbox. Without a value, the localized one (<see cref="Ph4TextKeys.DataTableSelectAll"/>).</summary>
    [Parameter] public string? SelectAllLabel { get; set; }

    /// <summary>Content of the top bar when no rows are selected ("New" button…).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Bulk actions, instead of <see cref="ToolbarContent"/>, when rows are selected (they receive the selection).</summary>
    [Parameter] public RenderFragment<IReadOnlyList<TItem>>? BulkActions { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // States
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Content while the first data loads. Without it, a <see cref="Spinner"/>.</summary>
    [Parameter] public RenderFragment? LoadingContent { get; set; }

    /// <summary>Content if there are no rows (without search or filters).</summary>
    [Parameter] public RenderFragment? EmptyContent { get; set; }

    /// <summary>Text if there are no rows. Without a value, the localized one (<see cref="Ph4TextKeys.DataTableEmpty"/>).</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>Content if the search or filters find nothing.</summary>
    [Parameter] public RenderFragment? NoMatchesContent { get; set; }

    /// <summary>Text if the search or filters find nothing. Without a value, the localized one (<see cref="Ph4TextKeys.DataTableNoMatches"/>).</summary>
    [Parameter] public string? NoMatchesText { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // State in the URL
    // -----------------------------------------------------------------------------------------------------

    /// <summary>
    /// Saves the sort, page, search and filters in the URL (<c>?sort=name,-age&amp;page=2&amp;q=…&amp;f.email=…</c>):
    /// the headers and pages are links and the search is a GET form, so it works in Static SSR
    /// can be linked and survives page reloads.
    /// </summary>
    [Parameter] public bool UseQueryString { get; set; }

    /// <summary>Prefix of the URL parameters with <see cref="UseQueryString"/> (for several tables on one page: <c>orders-</c>).</summary>
    [Parameter] public string? QueryPrefix { get; set; }

    // -----------------------------------------------------------------------------------------------------
    // Public API
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Rows that match the search and filters (after the last load).</summary>
    public int TotalItemCount => _total;

    /// <summary>Requests the data again (for example, after modifying the collection in <see cref="Items"/>).</summary>
    public Task RefreshDataAsync()
    {
        _viewDirty = true;
        return _collected ? RefreshCoreAsync() : Task.CompletedTask;
    }

    /// <summary>Deselects all rows.</summary>
    public Task ClearSelectionAsync() => SetSelectionAsync([]);

    /// <summary>Goes to the given page (from 1); out of range does nothing.</summary>
    public async Task GoToPageAsync(int page)
    {
        var total = TotalPages;
        if (page < 1 || page > Math.Max(total, 1) || (page == _page && !_showAll))
        {
            return;
        }

        if (UseQueryString)
        {
            Navigation.NavigateTo(PageHref(page));
            return;
        }

        _page = page;
        _showAll = false;
        await RefreshCoreAsync();
        await CurrentPageChanged.InvokeAsync(_page);
    }

    // -----------------------------------------------------------------------------------------------------
    // Columns
    // -----------------------------------------------------------------------------------------------------

    /// <summary>Culture of the column formats (that of a <see cref="Ph4Culture"/> or the current one).</summary>
    internal CultureInfo FormatCulture => Culture;

    internal void AddColumn(DataTableColumn<TItem> column)
    {
        if (!_columns.Contains(column))
        {
            _columns.Add(column);
            if (_collected)
            {
                _viewDirty = true;
                StateHasChanged();
            }
        }
    }

    internal void RemoveColumn(DataTableColumn<TItem> column)
    {
        if (_columns.Remove(column))
        {
            _sort.RemoveAll(s => s.Column == column);
            _filters.Remove(column);
            if (_collected && !_disposed)
            {
                _viewDirty = true;
                StateHasChanged();
            }
        }
    }

    // DataTableDefer and DataTableColumnsCollected are internal: they are opened by hand (Razor only finds public components).
    private static RenderFragment Deferred(RenderFragment content) => builder =>
    {
        builder.OpenComponent<DataTableDefer>(0);
        builder.AddComponentParameter(1, nameof(DataTableDefer.ChildContent), content);
        builder.CloseComponent();
    };

    private RenderFragment ColumnsCollectedNotifier => builder =>
    {
        builder.OpenComponent<DataTableColumnsCollected>(0);
        builder.AddComponentParameter(1, nameof(DataTableColumnsCollected.OnCollected), (Func<Task>)OnColumnsCollectedAsync);
        builder.CloseComponent();
    };

    private Task OnColumnsCollectedAsync()
    {
        _collected = true;
        foreach (var columna in _columns)
        {
            if (columna.InitialSort is { } direccion && columna.IsSortable)
            {
                _sort.Add((columna, direccion));
            }
        }

        if (UseQueryString)
        {
            ReadQueryState();
        }

        _viewDirty = true;
        return RefreshCoreAsync();
    }

    // -----------------------------------------------------------------------------------------------------
    // Lifecycle
    // -----------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (UseQueryString)
        {
            Navigation.LocationChanged += OnLocationChanged;
            _listening = true;
        }
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (Items is not null && ItemsProvider is not null)
        {
            throw new InvalidOperationException($"{nameof(DataTable<TItem>)}: use {nameof(Items)} or {nameof(ItemsProvider)}, not both.");
        }

        var cambio = false;

        if (!ReferenceEquals(SelectedItems, _lastSelectedParameter))
        {
            _lastSelectedParameter = SelectedItems;
            ReplaceSelection(SelectedItems ?? []);
        }

        if (!UseQueryString)
        {
            if (CurrentPage != _lastCurrentPage)
            {
                var anterior = _lastCurrentPage;
                _lastCurrentPage = CurrentPage;
                if (CurrentPage != _page || anterior == int.MinValue)
                {
                    _page = Math.Max(1, CurrentPage);
                    _showAll = false;
                    cambio = true;
                }
            }

            if (!_lastSearchTextSet || !string.Equals(SearchText, _lastSearchText, StringComparison.Ordinal))
            {
                _lastSearchTextSet = true;
                _lastSearchText = SearchText;
                var texto = SearchText?.Trim() ?? string.Empty;
                if (!string.Equals(texto, _search, StringComparison.Ordinal))
                {
                    _search = texto;
                    _searchInput = SearchText ?? string.Empty;
                    _viewDirty = true;
                    cambio = true;
                }
            }
        }

        if (!ReferenceEquals(Items, _lastItems) || !Equals(ItemsProvider, _lastProvider))
        {
            _lastItems = Items;
            _lastProvider = ItemsProvider;
            _viewDirty = true;
            cambio = true;
        }

        if (_collected && cambio)
        {
            await RefreshCoreAsync();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!RendererInfo.IsInteractive || _disposed || !Selectable)
        {
            return;
        }

        // The header checkbox: "indeterminate" is a DOM property, with no HTML attribute. When leaving that state
        // "checked" is also set (the user click may have checked it in the DOM even though the table leaves it unchecked, and the
        // attribute does not change between renders, so Blazor would not touch it).
        var indeterminada = _indeterminate;
        if (indeterminada == _indeterminateApplied || (!indeterminada && _module is null))
        {
            return;
        }

        try
        {
            _module ??= await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            if (_disposed)
            {
                return;
            }

            _indeterminateApplied = indeterminada;
            await _module.InvokeVoidAsync(CheckStateFunction, _selectAllInput, indeterminada, AllRowsSelected);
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
            // Without the module the checkbox looks unchecked; selection keeps working.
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
        if (_listening)
        {
            Navigation.LocationChanged -= OnLocationChanged;
        }

        Cancel(ref _loadCts);
        Cancel(ref _inputCts);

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
            catch (OperationCanceledException)
            {
                // The call was canceled (closing circuit or timeout): nothing else to do.
            }
            catch (JSException)
            {
                // The browser side is already gone: nothing to release.
            }
        }

        GC.SuppressFinalize(this);
    }

    // -----------------------------------------------------------------------------------------------------
    // Data loading
    // -----------------------------------------------------------------------------------------------------

    private bool UsesVirtualize => Virtualize && !IsStaticRendering;

    private bool IsPaging => !UsesVirtualize && PageSize > 0 && !_showAll;

    private int PageStart => IsPaging ? (_page - 1) * PageSize : 0;

    private int TotalPages => IsPaging ? (int)Math.Ceiling(_total / (double)PageSize) : (_total > 0 ? 1 : 0);

    private bool HasRows => _rows.Count > 0;

    private bool HasCriteria => _search.Length > 0 || _filters.Count > 0;

    private bool HasFilters => _columns.Exists(c => c.Filterable);

    private int HeaderRowCount => HasFilters ? 2 : 1;

    private int ColumnCount => _columns.Count + (Selectable ? 1 : 0);

    private bool ControlsDisabled => IsStaticRendering && !UseQueryString;

    private string TableId => $"{_baseId}-table";

    private string FormId => $"{_baseId}-search";

    private async Task RefreshCoreAsync()
    {
        var cts = Replace(ref _loadCts);

        if (UsesVirtualize)
        {
            _rows = _viewDirty || _localView is null ? [] : _localView;
            if (_virtualize is not null)
            {
                await _virtualize.RefreshDataAsync();
            }

            StateHasChanged();
            return;
        }

        var inicio = PageStart;
        var tarea = FetchAsync(inicio, IsPaging ? PageSize : null, cts.Token);
        if (!tarea.IsCompleted)
        {
            _loading = true;
            StateHasChanged();
        }

        try
        {
            var resultado = await tarea;
            if (cts.IsCancellationRequested)
            {
                return;
            }

            // The search left fewer pages: go to the last one.
            if (IsPaging && resultado.TotalItemCount > 0 && inicio >= resultado.TotalItemCount)
            {
                _page = (int)Math.Ceiling(resultado.TotalItemCount / (double)PageSize);
                resultado = await FetchAsync(PageStart, PageSize, cts.Token);
                if (cts.IsCancellationRequested)
                {
                    return;
                }

                await CurrentPageChanged.InvokeAsync(_page);
            }

            _rows = resultado.Items;
            _total = resultado.TotalItemCount;
            _loaded = true;
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            return;
        }
        finally
        {
            if (ReferenceEquals(_loadCts, cts))
            {
                _loading = false;
            }
        }

        UpdateIndeterminate();
        StateHasChanged();
    }

    private async ValueTask<ItemsProviderResult<TItem>> ProvideVirtualItemsAsync(ItemsProviderRequest request)
    {
        var resultado = await FetchAsync(request.StartIndex, request.Count, request.CancellationToken);

        // With in-memory data, the header checkbox acts on all the filtered rows.
        var filas = ItemsProvider is null && _localView is not null ? _localView : _rows;
        if (resultado.TotalItemCount != _total || !_loaded || !ReferenceEquals(filas, _rows))
        {
            _total = resultado.TotalItemCount;
            _loaded = true;
            _rows = filas;
            UpdateIndeterminate();
            StateHasChanged();
        }

        return new ItemsProviderResult<TItem>(resultado.Items, resultado.TotalItemCount);
    }

    private ValueTask<DataTableItemsProviderResult<TItem>> FetchAsync(int start, int? count, CancellationToken cancellationToken)
    {
        if (ItemsProvider is not null)
        {
            var filtros = _filters.ToDictionary(f => f.Key.EffectiveKey, f => f.Value, StringComparer.OrdinalIgnoreCase);
            var peticion = new DataTableItemsProviderRequest<TItem>(start, count, [.. _sort], _search, filtros, Culture, cancellationToken);
            return ItemsProvider(peticion);
        }

        if (Items is null)
        {
            return ValueTask.FromResult(new DataTableItemsProviderResult<TItem>([], 0));
        }

        if (Items is IQueryable<TItem> consulta && consulta is not EnumerableQuery<TItem>)
        {
            return ValueTask.FromResult(FetchFromQuery(consulta, start, count));
        }

        if (_viewDirty || _localView is null)
        {
            _localView = ComputeLocalView(Items);
            _viewDirty = false;
        }

        var vista = _localView;
        var inicio = Math.Clamp(start, 0, vista.Count);
        var cuantas = count is { } c ? Math.Min(c, vista.Count - inicio) : vista.Count - inicio;
        IReadOnlyList<TItem> pagina = inicio == 0 && cuantas == vista.Count ? vista : vista.GetRange(inicio, cuantas);
        return ValueTask.FromResult(new DataTableItemsProviderResult<TItem>(pagina, vista.Count));
    }

    private List<TItem> ComputeLocalView(IEnumerable<TItem> items)
    {
        var culture = Culture;
        IEnumerable<TItem> resultado = items;

        if (_search.Length > 0)
        {
            var columnas = _columns.Where(c => c.IsSearchable).ToArray();
            var termino = _search;
            resultado = resultado.Where(item => columnas.Any(c => Contains(c.GetSearchText(item), termino, culture)));
        }

        foreach (var (columna, texto) in _filters)
        {
            var termino = texto;
            resultado = resultado.Where(item => Contains(columna.GetSearchText(item), termino, culture));
        }

        if (_sort.Count > 0)
        {
            resultado = resultado.Order(new DataTableComparer<TItem>([.. _sort], culture));
        }

        return [.. resultado];
    }

    private DataTableItemsProviderResult<TItem> FetchFromQuery(IQueryable<TItem> consulta, int start, int? count)
    {
        if (_search.Length > 0)
        {
            var condiciones = _columns.Where(c => c.IsSearchable).Select(c => c.ContainsExpression(_search)).OfType<Expression<Func<TItem, bool>>>().ToList();
            if (condiciones.Count > 0)
            {
                consulta = consulta.Where(AnyOf(condiciones));
            }
        }

        foreach (var (columna, texto) in _filters)
        {
            if (columna.ContainsExpression(texto) is { } condicion)
            {
                consulta = consulta.Where(condicion);
            }
        }

        var total = consulta.Count();
        var first = true;
        foreach (var (columna, direccion) in _sort)
        {
            if (columna.SortDefinition is { } orden)
            {
                consulta = orden.Apply(consulta, direccion == DataTableSortDirection.Descending, first);
                first = false;
            }
        }

        if (start > 0)
        {
            consulta = consulta.Skip(start);
        }

        if (count is { } c)
        {
            consulta = consulta.Take(c);
        }

        return new DataTableItemsProviderResult<TItem>([.. consulta], total);
    }

    // x => cond1(x) || cond2(x) || …, with a single parameter.
    private static Expression<Func<TItem, bool>> AnyOf(List<Expression<Func<TItem, bool>>> condiciones)
    {
        var parametro = condiciones[0].Parameters[0];
        Expression cuerpo = condiciones[0].Body;
        for (var i = 1; i < condiciones.Count; i++)
        {
            var otra = new ParameterReplacer(condiciones[i].Parameters[0], parametro).Visit(condiciones[i].Body);
            cuerpo = Expression.OrElse(cuerpo, otra);
        }

        return Expression.Lambda<Func<TItem, bool>>(cuerpo, parametro);
    }

    private static bool Contains(string? text, string term, CultureInfo culture) =>
        text is not null && culture.CompareInfo.IndexOf(text, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    // -----------------------------------------------------------------------------------------------------
    // Sorting
    // -----------------------------------------------------------------------------------------------------

    private int SortIndex(DataTableColumn<TItem> column) => _sort.FindIndex(s => s.Column == column);

    private async Task ToggleSortAsync(DataTableColumn<TItem> column)
    {
        ApplySortToggle(_sort, column, SortMode);
        _viewDirty = true;
        await ResetPageAndRefreshAsync();
    }

    private static void ApplySortToggle(List<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)> sort,
        DataTableColumn<TItem> column, DataTableSortMode mode)
    {
        var indice = sort.FindIndex(s => s.Column == column);
        if (mode == DataTableSortMode.Single)
        {
            var direccion = indice >= 0 && sort[indice].Direction == DataTableSortDirection.Ascending
                ? DataTableSortDirection.Descending
                : DataTableSortDirection.Ascending;
            sort.Clear();
            sort.Add((column, direccion));
        }
        else if (indice < 0)
        {
            sort.Add((column, DataTableSortDirection.Ascending));
        }
        else if (sort[indice].Direction == DataTableSortDirection.Ascending)
        {
            sort[indice] = (column, DataTableSortDirection.Descending);
        }
        else
        {
            sort.RemoveAt(indice);
        }
    }

    private async Task ResetPageAndRefreshAsync()
    {
        var cambiaPagina = _page != 1;
        _page = 1;
        await RefreshCoreAsync();
        if (cambiaPagina)
        {
            await CurrentPageChanged.InvokeAsync(_page);
        }
    }

    private async Task ToggleShowAllAsync()
    {
        if (UseQueryString)
        {
            Navigation.NavigateTo(ShowAllHref());
            return;
        }

        _showAll = !_showAll;
        var cambiaPagina = _page != 1;
        _page = 1;
        await RefreshCoreAsync();
        if (cambiaPagina)
        {
            await CurrentPageChanged.InvokeAsync(_page);
        }
    }

    // -----------------------------------------------------------------------------------------------------
    // Search and filters
    // -----------------------------------------------------------------------------------------------------

    private Task OnSearchInputAsync(ChangeEventArgs e)
    {
        _searchInput = e.Value?.ToString() ?? string.Empty;
        return DebounceAsync(ApplySearchInputAsync);
    }

    private Task OnSearchSubmitAsync()
    {
        Cancel(ref _inputCts);
        return ApplySearchInputAsync();
    }

    private Task OnSearchKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Escape" && _searchInput.Length > 0)
        {
            Cancel(ref _inputCts);
            _searchInput = string.Empty;
            return ApplySearchInputAsync();
        }

        return Task.CompletedTask;
    }

    private async Task ApplySearchInputAsync()
    {
        var texto = _searchInput.Trim();
        if (string.Equals(texto, _search, StringComparison.Ordinal))
        {
            return;
        }

        if (UseQueryString)
        {
            NavigateReplacing(new() { [QueryName(QuerySearch)] = texto.Length == 0 ? null : texto, [QueryName(QueryPage)] = null });
            return;
        }

        _search = texto;
        _lastSearchText = texto;
        _viewDirty = true;
        await ResetPageAndRefreshAsync();
        await SearchTextChanged.InvokeAsync(texto);
    }

    private Task OnFilterInputAsync(DataTableColumn<TItem> column, ChangeEventArgs e)
    {
        var texto = e.Value?.ToString() ?? string.Empty;
        return DebounceAsync(() => ApplyFilterAsync(column, texto));
    }

    private Task OnFilterKeyDownAsync(DataTableColumn<TItem> column, KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            Cancel(ref _inputCts);
            return Task.CompletedTask;
        }

        if (e.Key == "Escape" && _filters.ContainsKey(column))
        {
            Cancel(ref _inputCts);
            return ApplyFilterAsync(column, string.Empty);
        }

        return Task.CompletedTask;
    }

    private async Task ApplyFilterAsync(DataTableColumn<TItem> column, string text)
    {
        var texto = text.Trim();
        var actual = _filters.TryGetValue(column, out var valor) ? valor : string.Empty;
        if (string.Equals(texto, actual, StringComparison.Ordinal))
        {
            return;
        }

        if (UseQueryString)
        {
            NavigateReplacing(new() { [QueryName(QueryFilterPrefix + column.EffectiveKey)] = texto.Length == 0 ? null : texto, [QueryName(QueryPage)] = null });
            return;
        }

        if (texto.Length == 0)
        {
            _filters.Remove(column);
        }
        else
        {
            _filters[column] = texto;
        }

        _viewDirty = true;
        await ResetPageAndRefreshAsync();
    }

    // Waits Debounce after the last keystroke (cancelable) and applies the action.
    private async Task DebounceAsync(Func<Task> action)
    {
        var cts = Replace(ref _inputCts);
        if (Debounce > TimeSpan.Zero)
        {
            try
            {
                await Task.Delay(Debounce, TimeProvider, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }

        if (!cts.IsCancellationRequested && !_disposed)
        {
            await action();
        }
    }

    // -----------------------------------------------------------------------------------------------------
    // Selection
    // -----------------------------------------------------------------------------------------------------

    private object? KeyOf(TItem item) => item is null ? null : ItemKey is null ? item : ItemKey(item);

    // Parameters of Virtualize that not every target framework has: Razor does not check that a parameter exists, so in
    // the markup it would compile in .NET 10 and fail at run time (#12).
#if NET11_0_OR_GREATER
    // ItemComparer (.NET 11, BL0011) identifies the rows with the same key as the selection (ItemKey or the row).
    private Dictionary<string, object> VirtualizeParameters => _virtualizeParameters ??= new()
    {
        [nameof(Virtualize<TItem>.ItemComparer)] = new RowKeyComparer(this),
    };

    private Dictionary<string, object>? _virtualizeParameters;

    private sealed class RowKeyComparer(DataTable<TItem> table) : IEqualityComparer<TItem>
    {
        public bool Equals(TItem? x, TItem? y) => Object.Equals(Key(x), Key(y));

        public int GetHashCode(TItem obj) => Key(obj)?.GetHashCode() ?? 0;

        private object? Key(TItem? item) => item is null ? null : table.KeyOf(item);
    }
#else
    private static Dictionary<string, object>? VirtualizeParameters => null;
#endif

    private bool IsSelected(TItem item) => KeyOf(item) is { } clave && _selectedKeys.Contains(clave);

    private bool AllRowsSelected => _rows.Count > 0 && _rows.All(IsSelected);

    private string RowCheckLabel(TItem item, int? rowIndex)
    {
        var nombre = ItemLabel?.Invoke(item)
            ?? (rowIndex is { } fila ? (fila - HeaderRowCount).ToString(Culture) : null)
            ?? (ItemKey is not null ? KeyOf(item)?.ToString() : null)
            ?? string.Empty;
        return FormatText(Ph4TextKeys.DataTableSelectRow, nombre);
    }

    private void ReplaceSelection(IEnumerable<TItem> items)
    {
        _selected = [];
        _selectedKeys = [];
        foreach (var item in items)
        {
            if (KeyOf(item) is { } clave && _selectedKeys.Add(clave))
            {
                _selected.Add(item);
            }
        }

        UpdateIndeterminate();
    }

    private void UpdateIndeterminate()
    {
        var marcadas = _rows.Count(IsSelected);
        _indeterminate = marcadas > 0 && marcadas < _rows.Count;
    }

    private Task OnRowSelectedChangedAsync(TItem item, ChangeEventArgs e)
    {
        var marcar = e.Value is true || (e.Value is string s && bool.TryParse(s, out var b) && b);
        var nueva = new List<TItem>(_selected);
        if (marcar && !IsSelected(item))
        {
            nueva.Add(item);
        }
        else if (!marcar && KeyOf(item) is { } clave)
        {
            nueva.RemoveAll(s => Equals(KeyOf(s), clave));
        }

        return SetSelectionAsync(nueva);
    }

    private Task OnSelectAllChangedAsync(ChangeEventArgs e)
    {
        // With the indeterminate checkbox, a click deselects all those on the page.
        var marcar = !_indeterminate && (e.Value is true || (e.Value is string s && bool.TryParse(s, out var b) && b));
        var nueva = new List<TItem>(_selected);
        if (marcar)
        {
            nueva.AddRange(_rows.Where(r => !IsSelected(r)));
        }
        else
        {
            var claves = _rows.Select(KeyOf).OfType<object>().ToHashSet();
            nueva.RemoveAll(s => KeyOf(s) is { } clave && claves.Contains(clave));
        }

        return SetSelectionAsync(nueva);
    }

    private async Task SetSelectionAsync(List<TItem> items)
    {
        ReplaceSelection(items);
        var lista = _selected.AsReadOnly();
        _lastSelectedParameter = SelectedItems;
        StateHasChanged();
        await SelectedItemsChanged.InvokeAsync(lista);
    }

    // -----------------------------------------------------------------------------------------------------
    // Paging
    // -----------------------------------------------------------------------------------------------------

    private DataTablePagerContext PagerContext()
    {
        var inicio = PageStart;
        var primera = _total == 0 ? 0 : inicio + 1;
        var ultima = _total == 0 ? 0 : inicio + _rows.Count;
        var info = FormatText(Ph4TextKeys.DataTableInfo, primera, ultima, _total);
        return new DataTablePagerContext(_total == 0 ? 0 : (IsPaging ? _page : 1), TotalPages, _total, primera, ultima, _showAll, info,
            GoToPageAsync, ToggleShowAllAsync, UseQueryString ? PageHref : null, UseQueryString ? ShowAllHref() : null, !IsStaticRendering);
    }

    // -----------------------------------------------------------------------------------------------------
    // State in the URL (UseQueryString)
    // -----------------------------------------------------------------------------------------------------

    private string QueryName(string name) => (QueryPrefix ?? string.Empty) + name;

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        if (_disposed || !_collected)
        {
            return;
        }

        _ = InvokeAsync(async () =>
        {
            if (!_disposed && ReadQueryState())
            {
                await RefreshCoreAsync();
            }
        });
    }

    // Reads the state from the URL. Returns whether anything changed.
    private bool ReadQueryState()
    {
        var consulta = Query();
        var cambio = false;

        // Sort: "key" ascending, "-key" descending, separated by commas.
        var orden = new List<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)>();
        if (consulta[QueryName(QuerySort)] is { Length: > 0 } textoOrden)
        {
            foreach (var parte in textoOrden.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var descendente = parte.StartsWith('-');
                var clave = descendente ? parte[1..] : parte;
                var columna = _columns.Find(c => c.IsSortable && string.Equals(c.EffectiveKey, clave, StringComparison.OrdinalIgnoreCase));
                if (columna is not null && !orden.Exists(o => o.Column == columna))
                {
                    orden.Add((columna, descendente ? DataTableSortDirection.Descending : DataTableSortDirection.Ascending));
                }
            }
        }
        else
        {
            orden.AddRange(_columns.Where(c => c.InitialSort is not null && c.IsSortable).Select(c => (c, c.InitialSort!.Value)));
        }

        if (!orden.SequenceEqual(_sort))
        {
            _sort.Clear();
            _sort.AddRange(orden);
            _viewDirty = true;
            cambio = true;
        }

        var busqueda = consulta[QueryName(QuerySearch)]?.Trim() ?? string.Empty;
        if (!string.Equals(busqueda, _search, StringComparison.Ordinal))
        {
            _search = busqueda;
            _searchInput = busqueda;
            _viewDirty = true;
            cambio = true;
        }

        foreach (var columna in _columns.Where(c => c.Filterable))
        {
            var valor = consulta[QueryName(QueryFilterPrefix + columna.EffectiveKey)]?.Trim() ?? string.Empty;
            var actual = _filters.TryGetValue(columna, out var f) ? f : string.Empty;
            if (!string.Equals(valor, actual, StringComparison.Ordinal))
            {
                if (valor.Length == 0)
                {
                    _filters.Remove(columna);
                }
                else
                {
                    _filters[columna] = valor;
                }

                _viewDirty = true;
                cambio = true;
            }
        }

        var textoPagina = consulta[QueryName(QueryPage)];
        var todas = string.Equals(textoPagina, QueryAll, StringComparison.OrdinalIgnoreCase);
        var pagina = int.TryParse(textoPagina, NumberStyles.Integer, CultureInfo.InvariantCulture, out var p) && p > 0 ? p : 1;
        if (todas != _showAll || (!todas && pagina != _page))
        {
            _showAll = todas;
            _page = todas ? 1 : pagina;
            cambio = true;
        }

        return cambio;
    }

    private System.Collections.Specialized.NameValueCollection Query()
    {
        var uri = new Uri(Navigation.Uri);
        return HttpUtility.ParseQueryString(uri.Query);
    }

    private string SortHref(DataTableColumn<TItem> column)
    {
        var orden = new List<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)>(_sort);
        ApplySortToggle(orden, column, SortMode);
        var valor = string.Join(',', orden.Select(o => (o.Direction == DataTableSortDirection.Descending ? "-" : "") + o.Column.EffectiveKey));
        return Href(new() { [QueryName(QuerySort)] = valor.Length == 0 ? null : valor, [QueryName(QueryPage)] = null });
    }

    private string PageHref(int page) =>
        Href(new() { [QueryName(QueryPage)] = page <= 1 ? null : page.ToString(CultureInfo.InvariantCulture) });

    private string ShowAllHref() => Href(new() { [QueryName(QueryPage)] = _showAll ? null : QueryAll });

    private string Href(Dictionary<string, object?> cambios) =>
        Navigation.ToBaseRelativePath(Navigation.GetUriWithQueryParameters(cambios));

    private void NavigateReplacing(Dictionary<string, object?> cambios) =>
        Navigation.NavigateTo(Navigation.GetUriWithQueryParameters(cambios), new NavigationOptions { ReplaceHistoryEntry = true });

    // Action of the search GET form: the current page without query.
    private string FormAction
    {
        get
        {
            var relativa = Navigation.ToBaseRelativePath(Navigation.Uri);
            var corte = relativa.IndexOfAny(['?', '#']);
            var ruta = corte < 0 ? relativa : relativa[..corte];
            return ruta.Length == 0 ? "./" : ruta;
        }
    }

    // URL parameters that the search GET form must keep (those not belonging to the table and its sort).
    private IEnumerable<(string Name, string Value)> PreservedQuery()
    {
        var consulta = Query();
        var propios = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { QueryName(QuerySearch), QueryName(QueryPage) };
        foreach (var columna in _columns.Where(c => c.Filterable))
        {
            propios.Add(QueryName(QueryFilterPrefix + columna.EffectiveKey));
        }

        foreach (var nombre in consulta.AllKeys)
        {
            if (nombre is null || propios.Contains(nombre))
            {
                continue;
            }

            foreach (var valor in consulta.GetValues(nombre) ?? [])
            {
                yield return (nombre, valor);
            }
        }
    }

    // -----------------------------------------------------------------------------------------------------
    // Utilities
    // -----------------------------------------------------------------------------------------------------

    private static CancellationTokenSource Replace(ref CancellationTokenSource? field)
    {
        // It is only canceled (without Dispose): whoever awaited it can keep using its token.
        field?.Cancel();
        field = new CancellationTokenSource();
        return field;
    }

    private static void Cancel(ref CancellationTokenSource? field)
    {
        field?.Cancel();
        field = null;
    }
}
