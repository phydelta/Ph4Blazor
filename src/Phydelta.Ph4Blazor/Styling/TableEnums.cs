namespace Phydelta.Ph4Blazor;

// Enums of Table and DataTable<TItem> (M5, issue #31). Specific to the table components (docs/components.md,
// "Common enums").

/// <summary>Sort direction of a column of <see cref="DataTable{TItem}"/>.</summary>
public enum DataTableSortDirection
{
    /// <summary>Ascending (A → Z, 0 → 9).</summary>
    Ascending,

    /// <summary>Descending (Z → A, 9 → 0).</summary>
    Descending,
}

/// <summary>How <see cref="DataTable{TItem}"/> sorts when the headers are clicked.</summary>
public enum DataTableSortMode
{
    /// <summary>
    /// By a single column (default): clicking a header sorts by it (ascending and, when repeated, descending) and removes
    /// the sort from the others.
    /// </summary>
    Single,

    /// <summary>
    /// By several columns: each clicked header is added to the end of the sort and, when repeated, becomes descending and
    /// then is removed. The first one takes precedence; the next ones break ties.
    /// </summary>
    Multiple,
}

