using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of Table and DataTable (#31). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of the other
// components.
public class Bootstrap5StyleProviderTablesTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void Table_ByDefault_OnlyTable()
    {
        Assert.Equal("table", _proveedor.Table());
        Assert.Equal("table", _phoenix.Table());
    }

    [Fact]
    public void Table_AllOptions_InBootstrapOrder()
    {
        Assert.Equal("table table-dark table-striped table-striped-columns table-hover table-bordered table-borderless table-sm",
            _proveedor.Table(Color.Dark, striped: true, stripedColumns: true, hover: true, bordered: true, borderless: true, small: true));
    }

    [Theory]
    [InlineData(Color.Primary, "table-primary")]
    [InlineData(Color.Secondary, "table-secondary")]
    [InlineData(Color.Light, "table-light")]
    [InlineData(Color.Dark, "table-dark")]
    public void TableVariant_ByColor_TableColor(Color color, string esperado)
    {
        Assert.Equal(esperado, _proveedor.TableVariant(color));
        Assert.Equal(esperado, _proveedor.Table(color).Split(' ')[1]);
    }

    [Theory]
    [InlineData(Breakpoint.ExtraSmall, "table-responsive")]
    [InlineData(Breakpoint.Small, "table-responsive-sm")]
    [InlineData(Breakpoint.ExtraLarge2, "table-responsive-xxl")]
    public void TableResponsive_ByBreakpoint_WithSuffixAndScrollbarInPhoenix(Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.TableResponsive(punto));
        Assert.Equal($"{esperado} scrollbar", _phoenix.TableResponsive(punto));
    }

    [Fact]
    public void TableActiveAndCaptionTop_BootstrapClasses()
    {
        Assert.Equal("table-active", _proveedor.TableActive());
        Assert.Equal("caption-top", _proveedor.TableCaptionTop());
    }

    [Theory]
    [InlineData(null, "p4b-data-table-sort")]
    [InlineData(DataTableSortDirection.Ascending, "p4b-data-table-sort p4b-data-table-sort-asc")]
    [InlineData(DataTableSortDirection.Descending, "p4b-data-table-sort p4b-data-table-sort-desc")]
    public void DataTableSortButton_ByDirection_OwnClasses(DataTableSortDirection? direccion, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DataTableSortButton(direccion));
        Assert.Equal(esperado, _phoenix.DataTableSortButton(direccion));
    }

    [Theory]
    [InlineData(Alignment.Start, "align-middle")]
    [InlineData(Alignment.Center, "align-middle text-center")]
    [InlineData(Alignment.End, "align-middle text-end")]
    public void DataTableCellAndHeader_ByAlignment(Alignment alineacion, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DataTableCell(alineacion));
        Assert.Equal(esperado.Replace("align-middle", "align-middle text-nowrap", StringComparison.Ordinal), _proveedor.DataTableHeaderCell(alineacion));
        Assert.Equal(esperado.Replace("align-middle", "align-middle white-space-nowrap", StringComparison.Ordinal), _phoenix.DataTableHeaderCell(alineacion));
    }

    [Fact]
    public void DataTable_Loading_AddsLoadingClass()
    {
        Assert.Equal("p4b-data-table", _proveedor.DataTable());
        Assert.Equal("p4b-data-table p4b-data-table-loading", _proveedor.DataTable(loading: true));
    }

    [Fact]
    public void DataTable_PhoenixTheme_PugUtilities()
    {
        Assert.Equal("mb-0", _proveedor.DataTableTable());
        Assert.Equal("fs-9 mb-0", _phoenix.DataTableTable());
        Assert.Equal("p4b-data-table-check fs-9 align-middle ps-0", _phoenix.DataTableCheckCell());
        Assert.Equal("form-check mb-0 fs-8", _phoenix.DataTableCheck());
        Assert.Equal("mb-0 fs-9", _phoenix.DataTableInfo());
        Assert.Equal("text-center text-body-tertiary py-5", _phoenix.DataTableStatus());
    }

    [Fact]
    public void Tables_MethodsWithoutParameters_ReturnClassesWithoutRepeating()
    {
        var metodos = typeof(IStyleProvider).GetMethods()
            .Where(m => m.GetParameters().All(p => p.IsOptional) && (m.Name.StartsWith("Table", StringComparison.Ordinal) || m.Name.StartsWith("DataTable", StringComparison.Ordinal)))
            .Where(m => !m.Name.StartsWith("TableOfContents", StringComparison.Ordinal)) // TableOfContents (#106) is not a table.
            .ToArray();

        Assert.Equal(19, metodos.Length);
        Assert.All(metodos, m =>
        {
            foreach (var proveedor in new IStyleProvider[] { _proveedor, _phoenix })
            {
                var argumentos = m.GetParameters().Select(p => p.DefaultValue).ToArray();
                var clases = ((string)m.Invoke(proveedor, argumentos)!).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Assert.NotEmpty(clases);
                Assert.Equal(clases.Length, clases.Distinct(StringComparer.Ordinal).Count());
            }
        });
    }
}
