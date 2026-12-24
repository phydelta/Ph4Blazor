using Phydelta.Ph4Blazor.Integrations.QuickGrid;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of QuickGrid (#88): IQuickGridStyleProvider (package Integrations.QuickGrid) with providers that do not
// implement it and receive the default values computed with their Table and DataTable classes.
public class Bootstrap5StyleProviderQuickGridTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();

    [Fact]
    public void QuickGrid_ByDefault_TablePlusP4bQuickGrid()
    {
        Assert.Equal("table p4b-quickgrid mb-0", _bootstrap.QuickGrid());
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
        Assert.Equal("mb-0", _bootstrap.QuickGridPaginatorPagination());
    }

    [Fact]
    public void QuickGridEmpty_LikeDataTableState()
    {
        Assert.Equal("text-center text-body-secondary py-4", _bootstrap.QuickGridEmpty());
    }

    [Fact]
    public void IQuickGridStyleProvider_DefaultImplementations_SameAsNotImplementingIt()
    {
        IStyleProvider sinImplementar = new TemaDeTabla();
        IQuickGridStyleProvider propio = new TemaConQuickGrid();

        Assert.Equal("table p4b-quickgrid custom-table mb-0", sinImplementar.QuickGrid());
        Assert.Equal("mb-0 custom-summary", sinImplementar.QuickGridPaginatorSummary());
        Assert.Equal("p4b-quickgrid-paginator", sinImplementar.QuickGridNativePaginator());
        Assert.Equal("text-center custom-status", sinImplementar.QuickGridEmpty());

        Assert.Equal(sinImplementar.QuickGrid(Color.Dark, hover: true, small: true, empty: true),
            propio.QuickGrid(Color.Dark, hover: true, small: true, empty: true));
        Assert.Equal(sinImplementar.QuickGridEmpty(), propio.QuickGridEmpty());
        Assert.Equal(sinImplementar.QuickGridPaginator(), propio.QuickGridPaginator());
        Assert.Equal(sinImplementar.QuickGridPaginatorSummary(), propio.QuickGridPaginatorSummary());
        Assert.Equal(sinImplementar.QuickGridPaginatorPagination(), propio.QuickGridPaginatorPagination());
        Assert.Equal(sinImplementar.QuickGridNativePaginator(), propio.QuickGridNativePaginator());
    }

    [Fact]
    public void Extensions_ProviderWithIQuickGridStyleProvider_UseItsMethods()
    {
        IStyleProvider propio = new TemaConPaginadorPropio();

        Assert.Equal("p4b-paginador-propio", propio.QuickGridPaginator());
        Assert.Equal(_bootstrap.QuickGridEmpty(), propio.QuickGridEmpty());
    }

    private class TemaDeTabla : Bootstrap5StyleProvider
    {
        public override string DataTableTable() => "custom-table mb-0";
        public override string DataTableInfo() => "mb-0 custom-summary";
        public override string DataTableStatus() => "text-center custom-status";
    }

    private sealed class TemaConQuickGrid : TemaDeTabla, IQuickGridStyleProvider;

    private sealed class TemaConPaginadorPropio : Bootstrap5StyleProvider, IQuickGridStyleProvider
    {
        public string QuickGridPaginator() => "p4b-paginador-propio";
    }
}
