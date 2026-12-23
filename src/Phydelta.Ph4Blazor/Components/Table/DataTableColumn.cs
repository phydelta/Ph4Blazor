using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of the columns of <see cref="DataTable{TItem}"/> (<see cref="PropertyColumn{TItem, TProp}"/>,
/// <see cref="TemplateColumn{TItem}"/>): they are declared inside the table, paint nothing by themselves, and register
/// with it when created (and unregister when disposed). The column order is that of their declaration.
/// </summary>
/// <typeparam name="TItem">Type of the rows.</typeparam>
public abstract class DataTableColumn<TItem> : ComponentBase, IDisposable
{
    private DataTable<TItem>? _registeredIn;

    [CascadingParameter] private DataTable<TItem>? Table { get; set; }

    /// <summary>Header title (and accessible name of the sort button and of the filter).</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Header content instead of <see cref="Title"/> (icons, several lines…).</summary>
    [Parameter] public RenderFragment? HeaderContent { get; set; }

    /// <summary>
    /// Key of the column: the one received by <see cref="DataTableItemsProviderRequest{TItem}.SortBy"/> and
    /// <see cref="DataTableItemsProviderRequest{TItem}.Filters"/>, and the one that goes in the URL with
    /// <see cref="DataTable{TItem}.UseQueryString"/>. In <see cref="PropertyColumn{TItem, TProp}"/>, by default the path
    /// of the property (<c>Cliente.Nombre</c>); in the others, <see cref="Title"/>.
    /// </summary>
    [Parameter] public string? Key { get; set; }

    /// <summary>
    /// Whether the header sorts. By default, yes when the column can sort (<see cref="PropertyColumn{TItem, TProp}"/>,
    /// or <see cref="TemplateColumn{TItem}"/> with <c>SortBy</c>).
    /// </summary>
    [Parameter] public bool? Sortable { get; set; }

    /// <summary>Initial sort of the table by this column (if several say so, in declaration order).</summary>
    [Parameter] public DataTableSortDirection? InitialSort { get; set; }

    /// <summary>Whether the global search looks at this column (default, yes, when the column has text to search).</summary>
    [Parameter] public bool Searchable { get; set; } = true;

    /// <summary>Adds a field under the header to filter by the text of this column.</summary>
    [Parameter] public bool Filterable { get; set; }

    /// <summary>Example text of the column filter.</summary>
    [Parameter] public string? FilterPlaceholder { get; set; }

    /// <summary>Alignment of the header and cells (<see cref="Alignment.End"/> for amounts).</summary>
    [Parameter] public Alignment Alignment { get; set; }

    /// <summary>Additional classes of the header cell (<c>&lt;th&gt;</c>).</summary>
    [Parameter] public string? HeaderClass { get; set; }

    /// <summary>Additional classes of each data cell (<c>&lt;td&gt;</c>).</summary>
    [Parameter] public string? CellClass { get; set; }

    /// <summary>Effective key (<see cref="Key"/>, that of the column or <see cref="Title"/>).</summary>
    internal string EffectiveKey => Key ?? DefaultKey ?? Title ?? string.Empty;

    /// <summary>Effective title (<see cref="Title"/> or that of the column).</summary>
    internal string EffectiveTitle => Title ?? DefaultTitle ?? string.Empty;

    /// <summary>Whether the header sorts (<see cref="Sortable"/> and the column can sort).</summary>
    internal bool IsSortable => SortDefinition is not null && (Sortable ?? true);

    /// <summary>Whether this column is searched (in memory, by its text; with <see cref="IQueryable{T}"/>, by its expression).</summary>
    internal bool IsSearchable => Searchable;

    /// <summary>Default key (the property path).</summary>
    private protected virtual string? DefaultKey => null;

    /// <summary>Default title (the property name).</summary>
    private protected virtual string? DefaultTitle => null;

    /// <summary>Sort criterion, or <see langword="null"/> if the column cannot sort.</summary>
    internal abstract DataTableSort<TItem>? SortDefinition { get; }

    /// <summary>Paints the content of the cell of <paramref name="item"/>.</summary>
    internal abstract void RenderCell(RenderTreeBuilder builder, TItem item);

    /// <summary>Cell text to search and filter in memory, or <see langword="null"/> if it has none.</summary>
    internal abstract string? GetSearchText(TItem item);

    /// <summary>
    /// Expression "the column contains <paramref name="term"/>" to search in an <see cref="IQueryable{T}"/>, or
    /// <see langword="null"/> if the column cannot be translated (only text properties).
    /// </summary>
    internal virtual Expression<Func<TItem, bool>>? ContainsExpression(string term) => null;

    /// <summary>Table that contains the column.</summary>
    private protected DataTable<TItem> Owner =>
        Table ?? throw new InvalidOperationException($"{GetType().Name} must be inside a DataTable<{typeof(TItem).Name}>.");

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _registeredIn = Owner;
        _registeredIn.AddColumn(this);
    }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        // Columns paint nothing: the table paints their headers and cells.
    }

    /// <summary>Removes the column from the table.</summary>
    public void Dispose()
    {
        _registeredIn?.RemoveColumn(this);
        _registeredIn = null;
        GC.SuppressFinalize(this);
    }
}
