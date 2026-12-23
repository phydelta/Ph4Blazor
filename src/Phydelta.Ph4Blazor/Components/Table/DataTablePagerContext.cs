namespace Phydelta.Ph4Blazor;

/// <summary>
/// State of the paging of <see cref="DataTable{TItem}"/> for a custom template
/// (<see cref="DataTable{TItem}.PagerContent"/>): for example, the "Previous" (es: "Anterior") and "Next" (es: "Siguiente") buttons and a
/// "Show all" link.
/// </summary>
public sealed class DataTablePagerContext
{
    private readonly Func<int, Task> _goToPage;
    private readonly Func<Task> _toggleShowAll;
    private readonly Func<int, string>? _pageHref;
    private readonly string? _showAllHref;

    internal DataTablePagerContext(int currentPage, int totalPages, int totalItemCount, int firstItem, int lastItem,
        bool showingAll, string infoText, Func<int, Task> goToPage, Func<Task> toggleShowAll, Func<int, string>? pageHref,
        string? showAllHref, bool isInteractive)
    {
        CurrentPage = currentPage;
        TotalPages = totalPages;
        TotalItemCount = totalItemCount;
        FirstItem = firstItem;
        LastItem = lastItem;
        ShowingAll = showingAll;
        InfoText = infoText;
        _goToPage = goToPage;
        _toggleShowAll = toggleShowAll;
        _pageHref = pageHref;
        _showAllHref = showAllHref;
        IsInteractive = isInteractive;
    }

    /// <summary>
    /// <see langword="true"/> if the table is interactive. In Static SSR the buttons of a custom template would not do
    /// nothing: disable them or use <see cref="PageHref"/> and <see cref="ShowAllHref"/> (with
    /// <see cref="DataTable{TItem}.UseQueryString"/>).
    /// </summary>
    public bool IsInteractive { get; }

    /// <summary>Current page, from 1 (0 if there are no rows).</summary>
    public int CurrentPage { get; }

    /// <summary>Number of pages (0 if there are no rows; 1 with "Show all").</summary>
    public int TotalPages { get; }

    /// <summary>Rows that match the search and filters.</summary>
    public int TotalItemCount { get; }

    /// <summary>Position (from 1) of the first visible row; 0 if there are no rows.</summary>
    public int FirstItem { get; }

    /// <summary>Position of the last visible row; 0 if there are no rows.</summary>
    public int LastItem { get; }

    /// <summary>Whether all rows are being shown ("Show all").</summary>
    public bool ShowingAll { get; }

    /// <summary>Localized summary: "1 to 5 of 43 items" (es: "1 a 5 de 43 elementos").</summary>
    public string InfoText { get; }

    /// <summary>Whether there is a previous page.</summary>
    public bool CanGoPrevious => !ShowingAll && CurrentPage > 1;

    /// <summary>Whether there is a next page.</summary>
    public bool CanGoNext => !ShowingAll && CurrentPage < TotalPages;

    /// <summary>
    /// With <see cref="DataTable{TItem}.UseQueryString"/>, the URL of a page (for links that work in Static SSR);
    /// without it, <see langword="null"/>.
    /// </summary>
    public string? PageHref(int page) => _pageHref?.Invoke(page);

    /// <summary>With <see cref="DataTable{TItem}.UseQueryString"/>, the URL of "Show all"/"Show less"; without it, <see langword="null"/>.</summary>
    public string? ShowAllHref => _showAllHref;

    /// <summary>Goes to the given page (from 1); out of range does nothing.</summary>
    public Task GoToPageAsync(int page) => _goToPage(page);

    /// <summary>Goes to the previous page.</summary>
    public Task PreviousAsync() => CanGoPrevious ? _goToPage(CurrentPage - 1) : Task.CompletedTask;

    /// <summary>Goes to the next page.</summary>
    public Task NextAsync() => CanGoNext ? _goToPage(CurrentPage + 1) : Task.CompletedTask;

    /// <summary>Toggles between showing all rows and going back to the first page ("Show all"/"Show less").</summary>
    public Task ToggleShowAllAsync() => _toggleShowAll();
}
