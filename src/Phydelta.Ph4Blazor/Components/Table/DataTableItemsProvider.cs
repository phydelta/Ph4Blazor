using System.Globalization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Remote data source of <see cref="DataTable{TItem}"/>: it receives the
/// page, the sort, the search and the filters requested, and returns those rows and the total that matches the search.
/// </summary>
/// <typeparam name="TItem">Type of the rows.</typeparam>
/// <param name="request">What the table asks for, with a <see cref="CancellationToken"/> that is canceled if something else is requested before it finishes.</param>
public delegate ValueTask<DataTableItemsProviderResult<TItem>> DataTableItemsProvider<TItem>(DataTableItemsProviderRequest<TItem> request);

/// <summary>Result of a <see cref="DataTableItemsProvider{TItem}"/>.</summary>
/// <typeparam name="TItem">Type of the rows.</typeparam>
/// <param name="Items">Requested rows (at most <see cref="DataTableItemsProviderRequest{TItem}.Count"/>), already sorted.</param>
/// <param name="TotalItemCount">Total rows that match the search and filters (for the paging and the summary).</param>
public readonly record struct DataTableItemsProviderResult<TItem>(IReadOnlyList<TItem> Items, int TotalItemCount);

/// <summary>A column to sort by, in the request to a <see cref="DataTableItemsProvider{TItem}"/>.</summary>
/// <param name="Key">Key of the column (<see cref="DataTableColumn{TItem}.Key"/>; in <see cref="PropertyColumn{TItem, TProp}"/>, the property path: <c>Cliente.Nombre</c>).</param>
/// <param name="Direction">Direction.</param>
public readonly record struct DataTableSortColumn(string Key, DataTableSortDirection Direction);

/// <summary>Request from <see cref="DataTable{TItem}"/> to a <see cref="DataTableItemsProvider{TItem}"/>.</summary>
/// <typeparam name="TItem">Type of the rows.</typeparam>
/// <remarks>
/// With Entity Framework, it applies the sort with <see cref="ApplySorting(IQueryable{TItem})"/> and the page with
/// <c>Skip(StartIndex)</c>/<c>Take(Count)</c>, and reads with EF's asynchronous methods passing the
/// <see cref="CancellationToken"/>.
/// </remarks>
public sealed class DataTableItemsProviderRequest<TItem>
{
    private readonly IReadOnlyList<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)> _sort;
    private readonly CultureInfo _culture;

    internal DataTableItemsProviderRequest(int startIndex, int? count,
        IReadOnlyList<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)> sort, string searchText,
        IReadOnlyDictionary<string, string> filters, CultureInfo culture, CancellationToken cancellationToken)
    {
        StartIndex = startIndex;
        Count = count;
        _sort = sort;
        SearchText = searchText;
        Filters = filters;
        _culture = culture;
        CancellationToken = cancellationToken;
        SortBy = [.. sort.Select(s => new DataTableSortColumn(s.Column.EffectiveKey, s.Direction))];
    }

    /// <summary>Index (from 0) of the first row requested.</summary>
    public int StartIndex { get; }

    /// <summary>Number of rows requested; <see langword="null"/>, all from <see cref="StartIndex"/> ("Show all" or no paging).</summary>
    public int? Count { get; }

    /// <summary>Columns to sort by, the first one the main one. Empty means no sort.</summary>
    public IReadOnlyList<DataTableSortColumn> SortBy { get; }

    /// <summary>Text of the global search (without leading or trailing spaces); empty if not searching.</summary>
    public string SearchText { get; }

    /// <summary>Per-column text filters, by <see cref="DataTableColumn{TItem}.Key"/>.</summary>
    public IReadOnlyDictionary<string, string> Filters { get; }

    /// <summary>Canceled if the table requests something else (another page, another sort, more text) or is disposed.</summary>
    public CancellationToken CancellationToken { get; }

    /// <summary>Applies the column order to a query (<c>OrderBy</c>/<c>ThenBy</c> with their expressions).</summary>
    /// <param name="source">Unsorted query.</param>
    /// <returns>The sorted query, or <paramref name="source"/> if there is no sort.</returns>
    public IQueryable<TItem> ApplySorting(IQueryable<TItem> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        IQueryable<TItem> result = source;
        var first = true;
        foreach (var (column, direction) in _sort)
        {
            if (column.SortDefinition is { } sort)
            {
                result = sort.Apply(result, direction == DataTableSortDirection.Descending, first);
                first = false;
            }
        }

        return result;
    }

    /// <summary>Sorts rows in memory as the table would with local data (texts with the culture, case-insensitive).</summary>
    /// <param name="source">Unsorted rows.</param>
    /// <returns>The sorted rows (stable sort).</returns>
    public IEnumerable<TItem> ApplySorting(IEnumerable<TItem> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return _sort.Count == 0 ? source : source.Order(new DataTableComparer<TItem>(_sort, _culture));
    }
}

// Composite comparer with the order of several columns (in memory).
internal sealed class DataTableComparer<TItem>(
    IReadOnlyList<(DataTableColumn<TItem> Column, DataTableSortDirection Direction)> sort, CultureInfo culture) : IComparer<TItem>
{
    public int Compare(TItem? x, TItem? y)
    {
        foreach (var (column, direction) in sort)
        {
            if (column.SortDefinition is not { } definition)
            {
                continue;
            }

            var result = definition.Compare(x!, y!, culture);
            if (result != 0)
            {
                return direction == DataTableSortDirection.Descending ? -result : result;
            }
        }

        return 0;
    }
}
