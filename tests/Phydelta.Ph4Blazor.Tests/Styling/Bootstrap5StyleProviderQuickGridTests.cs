using Phydelta.Ph4Blazor.Integrations.QuickGrid;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of QuickGrid (#88): IQuickGridStyleProvider (package Integrations.QuickGrid) with both providers, which do not
// implement it and receive the default values computed with their Table and DataTable classes.
public class Bootstrap5StyleProviderQuickGridTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void QuickGrid_ByDefault_TablePlusP4bQuickGrid()
    {
        Assert.Equal("table p4b-quickgrid mb-0", _bootstrap.QuickGrid());
        Assert.Equal("table p4b-quickgrid fs-9 mb-0", _phoenix.QuickGrid());
    }

    [Fact]
    public void QuickGrid_AllOptions_TableOnesAndOwn()
    {
        Assert.Equal(
            "table table-dark table-striped table-striped-columns table-hover table-bordered table-borderless table-sm p4b-quickgrid mb-0 p4b-quickgrid-resizable p4b-quickgrid-empty",
            _bootstrap.QuickGrid(Color.Dark, true, true, true, true, true, true, resizableColumns: true, empty: true));
    }

    [Fact]
    public void QuickGrid_Pager_LikeDataTableFooter()
    {
        Assert.Equal(_bootstrap.DataTableFooter(), _bootstrap.QuickGridPaginator());
        Assert.Equal("mb-0 small", _bootstrap.QuickGridPaginatorSummary());
        Assert.Equal("mb-0 fs-9", _phoenix.QuickGridPaginatorSummary());
        Assert.Equal("mb-0", _bootstrap.QuickGridPaginatorPagination());
        Assert.Equal("p4b-quickgrid-paginator", _phoenix.QuickGridNativePaginator());
    }

    [Fact]
    public void QuickGridEmpty_LikeDataTableState()
    {
        Assert.Equal("text-center text-body-secondary py-4", _bootstrap.QuickGridEmpty());
        Assert.Equal("text-center text-body-tertiary py-5", _phoenix.QuickGridEmpty());
    }

    [Fact]
    public void IQuickGridStyleProvider_DefaultImplementations_SameAsNotImplementingIt()
    {
        IQuickGridStyleProvider propio = new TemaConQuickGrid();

        Assert.Equal(_phoenix.QuickGrid(Color.Dark, hover: true, small: true, empty: true),
            propio.QuickGrid(Color.Dark, hover: true, small: true, empty: true));
        Assert.Equal(_phoenix.QuickGridEmpty(), propio.QuickGridEmpty());
        Assert.Equal(_phoenix.QuickGridPaginator(), propio.QuickGridPaginator());
        Assert.Equal(_phoenix.QuickGridPaginatorSummary(), propio.QuickGridPaginatorSummary());
        Assert.Equal(_phoenix.QuickGridPaginatorPagination(), propio.QuickGridPaginatorPagination());
        Assert.Equal(_phoenix.QuickGridNativePaginator(), propio.QuickGridNativePaginator());
    }

    [Fact]
    public void Extensions_ProviderWithIQuickGridStyleProvider_UseItsMethods()
    {
        IStyleProvider propio = new TemaConPaginadorPropio();

        Assert.Equal("p4b-paginador-propio", propio.QuickGridPaginator());
        Assert.Equal(_bootstrap.QuickGridEmpty(), propio.QuickGridEmpty());
    }

    private sealed class TemaConQuickGrid : PhoenixStyleProvider, IQuickGridStyleProvider;

    private sealed class TemaConPaginadorPropio : Bootstrap5StyleProvider, IQuickGridStyleProvider
    {
        public string QuickGridPaginator() => "p4b-paginador-propio";
    }
}
