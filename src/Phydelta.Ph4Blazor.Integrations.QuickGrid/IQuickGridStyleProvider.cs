using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// Classes of QuickGrid and its paginator (#88) with the theme's look: an extension of <see cref="IStyleProvider"/> that
/// lives in this package so that the core contract does not depend on it.
/// </summary>
/// <remarks>
/// <para>All methods have a default implementation, built with the classes of <see cref="IStyleProvider"/>
/// (<see cref="IStyleProvider.Table"/> and those of <c>DataTable*</c>): a theme that already adapts <c>DataTable</c> does not
/// have to do anything. To change only the QuickGrid ones, the theme's provider also implements this interface and defines
/// the methods it changes (for example, <c>class MyTheme : Bootstrap5StyleProvider, IQuickGridStyleProvider</c>).</para>
/// <para>The package's components (and the extensions of <see cref="QuickGridStyleProviderExtensions"/>, for a
/// <c>QuickGrid</c> that is not wrapped) use this interface if the registered <see cref="IStyleProvider"/> implements it and,
/// if not, the default values computed with it. The <c>p4b-quickgrid*</c> classes (and QuickGrid's own ones under them:
/// <c>col-title</c>, <c>sort-indicator</c>, <c>col-options</c>…) are defined by each theme's stylesheet (<c>ph4blazor-compat.css</c>
/// in Bootstrap).</para>
/// <para>As with <see cref="IStyleProvider"/>, new members are added with a default implementation.</para>
/// </remarks>
public interface IQuickGridStyleProvider : IStyleProvider
{
    /// <summary>
    /// Classes of a QuickGrid's <c>&lt;table class="quickgrid"&gt;</c>: those of <see cref="IStyleProvider.Table"/> plus
    /// <c>p4b-quickgrid</c> and those of <see cref="IStyleProvider.DataTableTable"/> (<c>mb-0</c>; a theme can add <c>fs-9</c>),
    /// <c>p4b-quickgrid-resizable</c> (columns resizable with the native CSS handle, without JS) and <c>p4b-quickgrid-empty</c>
    /// (no rows: hides the filler rows of the last page).
    /// </summary>
    /// <param name="color">Color variant of the whole table, or <see langword="null"/> for the normal one.</param>
    /// <param name="striped">Striped rows.</param>
    /// <param name="stripedColumns">Striped columns.</param>
    /// <param name="hover">Highlights the row under the pointer.</param>
    /// <param name="bordered">Borders on all sides of the cells.</param>
    /// <param name="borderless">Without borders.</param>
    /// <param name="small">Compact (half the padding).</param>
    /// <param name="resizableColumns">Headers resizable horizontally.</param>
    /// <param name="empty">Whether the table has no rows.</param>
    string QuickGrid(Color? color = null, bool striped = false, bool stripedColumns = false, bool hover = false,
        bool bordered = false, bool borderless = false, bool small = false, bool resizableColumns = false, bool empty = false) =>
        QuickGridStyleDefaults.QuickGrid(this, color, striped, stripedColumns, hover, bordered, borderless, small,
            resizableColumns, empty);

    /// <summary>
    /// Empty state below a QuickGrid with no rows: that of <see cref="IStyleProvider.DataTableStatus"/>
    /// (<c>text-center text-body-secondary py-4</c> in Bootstrap).
    /// </summary>
    string QuickGridEmpty() => DataTableStatus();

    /// <summary>
    /// Footer with the summary and the pagination of a QuickGrid (<see cref="ThemedPaginator"/>): that of
    /// <see cref="IStyleProvider.DataTableFooter"/> (<c>d-flex flex-wrap align-items-center justify-content-between gap-2 pt-3</c>).
    /// </summary>
    string QuickGridPaginator() => DataTableFooter();

    /// <summary>
    /// Summary "1 to 10 of 93 items" (es: "1 a 10 de 93 elementos") of the paginator: that of
    /// <see cref="IStyleProvider.DataTableInfo"/> (<c>mb-0 small</c> in Bootstrap).
    /// </summary>
    string QuickGridPaginatorSummary() => DataTableInfo();

    /// <summary>
    /// Classes of the <see cref="Pagination"/> list of the paginator: those of <see cref="IStyleProvider.DataTablePagination"/>
    /// (<c>mb-0</c>).
    /// </summary>
    string QuickGridPaginatorPagination() => DataTablePagination();

    /// <summary>
    /// Container of QuickGrid's original <c>Paginator</c> (it does not accept a <c>class</c>): <c>p4b-quickgrid-paginator</c>,
    /// which gives its buttons and icons the theme's colors.
    /// </summary>
    string QuickGridNativePaginator() => QuickGridStyleDefaults.NativePaginator;
}

/// <summary>
/// Classes of QuickGrid from any <see cref="IStyleProvider"/>: those of <see cref="IQuickGridStyleProvider"/> if the provider
/// implements it and, if not, its default values. For a <c>QuickGrid</c> that is not wrapped:
/// <c>Class="@Styles.QuickGrid(hover: true)"</c>.
/// </summary>
public static class QuickGridStyleProviderExtensions
{
    /// <summary>Classes of the <c>&lt;table class="quickgrid"&gt;</c> (<see cref="IQuickGridStyleProvider.QuickGrid"/>).</summary>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="color">Color variant of the whole table, or <see langword="null"/> for the normal one.</param>
    /// <param name="striped">Striped rows.</param>
    /// <param name="stripedColumns">Striped columns.</param>
    /// <param name="hover">Highlights the row under the pointer.</param>
    /// <param name="bordered">Borders on all sides of the cells.</param>
    /// <param name="borderless">Without borders.</param>
    /// <param name="small">Compact (half the padding).</param>
    /// <param name="resizableColumns">Headers resizable horizontally.</param>
    /// <param name="empty">Whether the table has no rows.</param>
    public static string QuickGrid(this IStyleProvider styles, Color? color = null, bool striped = false,
        bool stripedColumns = false, bool hover = false, bool bordered = false, bool borderless = false, bool small = false,
        bool resizableColumns = false, bool empty = false)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IQuickGridStyleProvider quickGrid
            ? quickGrid.QuickGrid(color, striped, stripedColumns, hover, bordered, borderless, small, resizableColumns, empty)
            : QuickGridStyleDefaults.QuickGrid(styles, color, striped, stripedColumns, hover, bordered, borderless, small,
                resizableColumns, empty);
    }

    /// <inheritdoc cref="IQuickGridStyleProvider.QuickGridEmpty"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string QuickGridEmpty(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IQuickGridStyleProvider quickGrid ? quickGrid.QuickGridEmpty() : styles.DataTableStatus();
    }

    /// <inheritdoc cref="IQuickGridStyleProvider.QuickGridPaginator"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string QuickGridPaginator(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IQuickGridStyleProvider quickGrid ? quickGrid.QuickGridPaginator() : styles.DataTableFooter();
    }

    /// <inheritdoc cref="IQuickGridStyleProvider.QuickGridPaginatorSummary"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string QuickGridPaginatorSummary(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IQuickGridStyleProvider quickGrid ? quickGrid.QuickGridPaginatorSummary() : styles.DataTableInfo();
    }

    /// <inheritdoc cref="IQuickGridStyleProvider.QuickGridPaginatorPagination"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string QuickGridPaginatorPagination(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IQuickGridStyleProvider quickGrid
            ? quickGrid.QuickGridPaginatorPagination()
            : styles.DataTablePagination();
    }

    /// <inheritdoc cref="IQuickGridStyleProvider.QuickGridNativePaginator"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string QuickGridNativePaginator(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IQuickGridStyleProvider quickGrid
            ? quickGrid.QuickGridNativePaginator()
            : QuickGridStyleDefaults.NativePaginator;
    }
}

// Default values (those Bootstrap5StyleProvider had up to 0.6), computed with the theme's classes.
internal static class QuickGridStyleDefaults
{
    internal const string NativePaginator = "p4b-quickgrid-paginator";

    internal static string QuickGrid(IStyleProvider styles, Color? color, bool striped, bool stripedColumns, bool hover,
        bool bordered, bool borderless, bool small, bool resizableColumns, bool empty) =>
        new CssBuilder(styles.Table(color, striped, stripedColumns, hover, bordered, borderless, small))
            .AddClass("p4b-quickgrid")
            .AddClass(styles.DataTableTable())
            .AddClass("p4b-quickgrid-resizable", resizableColumns)
            .AddClass("p4b-quickgrid-empty", empty)
            .Build()!;
}
