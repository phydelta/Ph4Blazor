using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// <see cref="QuickGrid{TGridItem}"/> of <c>Microsoft.AspNetCore.Components.QuickGrid</c> with the theme's look: the classes
/// of <see cref="IQuickGridStyleProvider.QuickGrid"/> (those of <c>Table</c> plus <c>p4b-quickgrid</c>), the
/// <c>table-responsive</c> container and an empty state. It accepts the same columns (<c>PropertyColumn</c>,
/// <c>TemplateColumn</c>, your own that inherit from <c>ColumnBase</c> and, preferably,
/// <see cref="ThemedPropertyColumn{TGridItem, TProp}"/> and <see cref="ThemedTemplateColumn{TGridItem}"/>),
/// <see cref="Items"/> (also from EF Core), <see cref="ItemsProvider"/>, <see cref="Virtualize"/>,
/// <see cref="Pagination"/> and <c>ColumnOptions</c>.
/// </summary>
/// <remarks>
/// <para><b>What it does</b>: it paints a <see cref="QuickGrid{TGridItem}"/> (accessible through <see cref="Grid"/>) with
/// <c>Theme</c> unset, so that the <c>.quickgrid[theme=default]</c> rules do not apply, and passes it an <c>ItemsProvider</c>
/// of its own that delegates to <see cref="Items"/> or <see cref="ItemsProvider"/> just as QuickGrid does (sorting with
/// <c>ApplySorting</c>, <c>Skip</c>/<c>Take</c> and, with the EF Core adapter registered, asynchronous queries) in order to
/// know the total number of rows: with it, it shows <see cref="EmptyContent"/> and hides the filler rows of the last page.</para>
/// <para><b>Render modes.</b> QuickGrid 11 keeps the order and the page in the URL (<see cref="QueryParameterNameOptions"/>):
/// the sortable headers of the <c>Themed*</c> columns and the pages of <see cref="ThemedPaginator"/> are links, so sorting
/// and paging <b>also work in Static SSR</b> (each click is a request). The column options, <see cref="OnRowClick"/> and
/// <see cref="Virtualize"/> <b>require interactivity</b>; in Static SSR the <c>Themed*</c> columns do not show the options
/// button, so as not to leave buttons that do nothing.</para>
/// <para><b>JS and CSP.</b> QuickGrid loads its module (<c>_content/Microsoft.AspNetCore.Components.QuickGrid/QuickGrid.razor.js</c>,
/// a same-origin file) after the first interactive render, to close the column options with Escape or with a click outside
/// and to position them via CSSOM. <see cref="Virtualize"/> puts <c>style="height: …px"</c> on its spacers (it requires
/// <c>style-src-attr 'unsafe-inline'</c>, see <c>docs/csp.md</c>).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, <see cref="Ph4ComponentBase.Id"/> and
/// the additional attributes go to the <c>&lt;table&gt;</c>; <see cref="WrapperClass"/> goes to the responsive container.
/// Do not apply <c>@rendermode</c> to this component (it receives <c>RenderFragment</c> and delegates): put it on the page
/// or in a component of your own.</para>
/// </remarks>
/// <typeparam name="TGridItem">Type of each row.</typeparam>
public partial class ThemedQuickGrid<TGridItem>
{
    private QuickGrid<TGridItem>? _grid;
    private GridItemsProvider<TGridItem>? _provider;
    private IQueryable<TGridItem>? _lastItems;
    private GridItemsProvider<TGridItem>? _lastItemsProvider;
    private bool _hasSource;
    private int? _totalItemCount;

    [Inject] private IServiceProvider Services { get; set; } = default!;

    /// <summary>
    /// Data as an <see cref="IQueryable{T}"/>: in memory (<c>list.AsQueryable()</c>) or from EF Core (with
    /// <c>AddQuickGridEntityFrameworkAdapter()</c> the queries are asynchronous). It provides either <see cref="Items"/> or
    /// <see cref="ItemsProvider"/>, not both. A new <see cref="IQueryable{T}"/> (for example, with another filter) requests the
    /// data again.
    /// </summary>
    [Parameter] public IQueryable<TGridItem>? Items { get; set; }

    /// <summary>
    /// Remote data provider: it receives a <see cref="GridItemsProviderRequest{TGridItem}"/> (<c>StartIndex</c>, <c>Count</c>,
    /// sorting with <c>GetSortByProperties()</c> or <c>ApplySorting</c>, <c>CancellationToken</c>) and returns a
    /// <see cref="GridItemsProviderResult{TGridItem}"/> with the rows and the total.
    /// </summary>
    [Parameter] public GridItemsProvider<TGridItem>? ItemsProvider { get; set; }

    /// <summary>Columns: <c>ThemedPropertyColumn</c>, <c>ThemedTemplateColumn</c>, or any <c>ColumnBase</c>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Theme of QuickGrid (<c>theme</c> attribute of the <c>&lt;table&gt;</c>). By default none, so that QuickGrid's
    /// <c>.quickgrid[theme=default]</c> rules do not apply over the Ph4Blazor theme's.
    /// </summary>
    [Parameter] public string? Theme { get; set; }

    /// <summary>Virtualizes the rows (only with interactivity); <see cref="ItemSize"/> gives the fixed height of each row.</summary>
    [Parameter] public bool Virtualize { get; set; }

    /// <summary>Rows rendered outside the view with <see cref="Virtualize"/> (by default 3).</summary>
    [Parameter] public int OverscanCount { get; set; } = 3;

    /// <summary>Height of each row in pixels with <see cref="Virtualize"/> (by default 50).</summary>
    [Parameter] public float ItemSize { get; set; } = 50;

    /// <summary>Key of each row (<c>@key</c>); by default the row itself.</summary>
    [Parameter] public Func<TGridItem, object> ItemKey { get; set; } = x => x!;

    /// <summary>Pagination state, shared with a <see cref="ThemedPaginator"/> (or QuickGrid's original <c>Paginator</c>).</summary>
    [Parameter] public PaginationState? Pagination { get; set; }

    /// <summary>Class of each row (for example, <c>StyleProvider.TableVariant(Color.Warning)</c>).</summary>
    [Parameter] public Func<TGridItem, string?>? RowClass { get; set; }

    /// <summary>
    /// Called when a row is clicked, with the row (QuickGrid adds <c>row-clickable</c>, which the theme shows with a
    /// pointer cursor). It requires interactivity; for keyboard users, also put a link or a button in the row.
    /// </summary>
    [Parameter] public EventCallback<TGridItem> OnRowClick { get; set; }

    /// <summary>
    /// Names of the query parameters with the page, the sort column and the direction (<c>page</c>, <c>sort</c> and
    /// <c>direction</c> by default). Give each grid its own prefix when there are several on the same page, and the
    /// <see cref="ThemedPaginator"/> takes the page name from here.
    /// </summary>
    [Parameter] public QueryParameterNameOptions QueryParameterNameOptions { get; set; } = new();

    /// <summary>With <see cref="Virtualize"/>, index of the row shown first in the first interactive render.</summary>
    [Parameter] public int InitialItemIndex { get; set; }

    /// <summary>With <see cref="Virtualize"/>, how the view behaves at the edges when rows arrive (QuickGrid's <c>AnchorMode</c>).</summary>
    [Parameter] public VirtualizeAnchorMode AnchorMode { get; set; } = VirtualizeAnchorMode.Start;

    /// <summary>With <see cref="Virtualize"/>, comparer that detects rows added at the start or at the end (QuickGrid's <c>ItemComparer</c>).</summary>
    [Parameter] public IEqualityComparer<TGridItem>? ItemComparer { get; set; }

    /// <summary>Color variant of the whole table.</summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>Striped rows.</summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>Striped columns.</summary>
    [Parameter] public bool StripedColumns { get; set; }

    /// <summary>Highlights the row under the pointer.</summary>
    [Parameter] public bool Hover { get; set; }

    /// <summary>Borders on all sides of the cells.</summary>
    [Parameter] public bool Bordered { get; set; }

    /// <summary>Without borders.</summary>
    [Parameter] public bool Borderless { get; set; }

    /// <summary>Compact (half the padding).</summary>
    [Parameter] public bool Small { get; set; }

    /// <summary>
    /// Headers resizable with the browser's native handle (<c>resize: horizontal</c>, without JS): the column widens when
    /// dragged and narrows down to the content of its cells.
    /// </summary>
    [Parameter] public bool ResizableColumns { get; set; }

    /// <summary>
    /// Wraps the table in a container with horizontal scrolling: the width up to which it scrolls
    /// (<c>table-responsive-md</c>…), or <see cref="Breakpoint.ExtraSmall"/> to scroll at all widths
    /// (<c>table-responsive</c>). By default, <see langword="null"/>: no container.
    /// </summary>
    [Parameter] public Breakpoint? Responsive { get; set; }

    /// <summary>Additional classes of the responsive container.</summary>
    [Parameter] public string? WrapperClass { get; set; }

    /// <summary>Content of the empty state (no rows). Without a value, <see cref="EmptyText"/>.</summary>
    [Parameter] public RenderFragment? EmptyContent { get; set; }

    /// <summary>Text of the empty state. Without a value, the localized one ("No items to show." (es: "No hay elementos.")); <c>""</c> paints no text.</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>The <see cref="QuickGrid{TGridItem}"/> that is painted (after the first render).</summary>
    public QuickGrid<TGridItem>? Grid => _grid;

    /// <summary>Total rows of the last query, or <see langword="null"/> if they have not been loaded yet.</summary>
    public int? TotalItemCount => _totalItemCount;

    /// <summary>Whether the last query returned no rows.</summary>
    protected bool IsEmpty => _totalItemCount == 0;

    private string TableClass =>
        new CssBuilder(StyleProvider.QuickGrid(Color, Striped, StripedColumns, Hover, Bordered, Borderless, Small, ResizableColumns, IsEmpty))
            .AddClass(Class)
            .Build()!;

    private IReadOnlyDictionary<string, object>? TableAttributes
    {
        get
        {
            if (Id is null && Style is null)
            {
                return AdditionalAttributes;
            }

            var atributos = AdditionalAttributes is null
                ? new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, object>(AdditionalAttributes, StringComparer.OrdinalIgnoreCase);
            if (Id is not null)
            {
                atributos["id"] = Id;
            }

            if (CombineStyle((string?)null) is { } estilo)
            {
                atributos["style"] = estilo;
            }

            return atributos;
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Pagination is not null)
        {
            QuickGridUrls.RegisterPageName(Pagination, QueryParameterNameOptions.Page);
        }

        if (Items is not null && ItemsProvider is not null)
        {
            throw new InvalidOperationException(
                $"{nameof(ThemedQuickGrid<TGridItem>)} requires {nameof(Items)} or {nameof(ItemsProvider)}, but not both.");
        }

        // A new provider only if the source changes: QuickGrid queries again when the reference changes. The
        // delegates are compared by value (a method group creates a new delegate on each render of the parent).
        if (_provider is null || !ReferenceEquals(Items, _lastItems) || !Equals(ItemsProvider, _lastItemsProvider))
        {
            _lastItems = Items;
            _lastItemsProvider = ItemsProvider;
            _hasSource = Items is not null || ItemsProvider is not null;
            _provider = CrearProveedor(Items, ItemsProvider);
        }
    }

    /// <summary>Requests the data again and repaints the table (<see cref="QuickGrid{TGridItem}.RefreshDataAsync"/>).</summary>
    public Task RefreshDataAsync() => _grid?.RefreshDataAsync() ?? Task.CompletedTask;

    /// <summary>Sorts by <paramref name="column"/> (<see cref="QuickGrid{TGridItem}.SortByColumnAsync"/>).</summary>
    /// <param name="column">Column to sort by.</param>
    /// <param name="direction">Direction; <see cref="SortDirection.Auto"/> toggles on each call.</param>
    public Task SortByColumnAsync(ColumnBase<TGridItem> column, SortDirection direction = SortDirection.Auto) =>
        _grid?.SortByColumnAsync(column, direction) ?? Task.CompletedTask;

    /// <summary>Shows the options of <paramref name="column"/> (<see cref="QuickGrid{TGridItem}.ShowColumnOptionsAsync"/>).</summary>
    /// <param name="column">Column with <c>ColumnOptions</c>.</param>
    public Task ShowColumnOptionsAsync(ColumnBase<TGridItem> column) =>
        _grid?.ShowColumnOptionsAsync(column) ?? Task.CompletedTask;

    /// <summary>
    /// With <see cref="Virtualize"/>, scrolls so that the row <paramref name="itemIndex"/> is at the top
    /// (<see cref="QuickGrid{TGridItem}.ScrollToItemAsync"/>).
    /// </summary>
    /// <param name="itemIndex">Zero-based index of the row.</param>
    /// <param name="cancellationToken">Cancels the scroll.</param>
    public Task ScrollToItemAsync(int itemIndex, CancellationToken cancellationToken = default) =>
        _grid?.ScrollToItemAsync(itemIndex, cancellationToken) ?? Task.CompletedTask;

    /// <summary>Closes the open column options (<see cref="QuickGrid{TGridItem}.HideColumnOptionsAsync"/>).</summary>
    public Task HideColumnOptionsAsync() => _grid?.HideColumnOptionsAsync() ?? Task.CompletedTask;

    private GridItemsProvider<TGridItem> CrearProveedor(IQueryable<TGridItem>? items, GridItemsProvider<TGridItem>? proveedor)
    {
        var ejecutor = items is null ? null : Services.GetService<IAsyncQueryExecutor>();
        if (ejecutor is not null && !ejecutor.IsSupported(items!))
        {
            ejecutor = null;
        }

        return async request =>
        {
            var resultado = proveedor is not null
                ? await proveedor(request)
                : items is not null
                    ? await ConsultarAsync(items, ejecutor, request)
                    : GridItemsProviderResult.From(Array.Empty<TGridItem>(), 0);

            if (!request.CancellationToken.IsCancellationRequested && _hasSource)
            {
                ActualizarTotal(resultado.TotalItemCount);
            }

            return resultado;
        };
    }

    // The same as QuickGrid does with Items (QuickGrid.ResolveItemsRequestAsync).
    private static async ValueTask<GridItemsProviderResult<TGridItem>> ConsultarAsync(
        IQueryable<TGridItem> items, IAsyncQueryExecutor? ejecutor, GridItemsProviderRequest<TGridItem> request)
    {
        var total = ejecutor is null ? items.Count() : await ejecutor.CountAsync(items);
        var consulta = request.ApplySorting(items).Skip(request.StartIndex);
        if (request.Count is { } cuantos)
        {
            consulta = consulta.Take(cuantos);
        }

        var filas = ejecutor is null ? consulta.ToArray() : await ejecutor.ToArrayAsync(consulta);
        return GridItemsProviderResult.From(filas, total);
    }

    private void ActualizarTotal(int total)
    {
        var estabaVacia = IsEmpty;
        _totalItemCount = total;

        // It is only repainted if the empty state changes: each render passes new parameters to QuickGrid.
        if (IsEmpty != estabaVacia)
        {
            _ = InvokeAsync(StateHasChanged);
        }
    }
}
