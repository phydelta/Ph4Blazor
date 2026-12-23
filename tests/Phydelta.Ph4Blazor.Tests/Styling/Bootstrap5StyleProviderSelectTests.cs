using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of Select and MultiSelect (#21). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of the
// other components.
public class Bootstrap5StyleProviderSelectTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Theory]
    [InlineData(false, false, false, "p4b-select")]
    [InlineData(true, false, false, "p4b-select p4b-select-multiple")]
    [InlineData(false, true, false, "p4b-select p4b-select-open")]
    [InlineData(true, true, true, "p4b-select p4b-select-multiple p4b-select-open p4b-select-disabled")]
    public void Select_ByState_ReturnsClasses(bool multiple, bool abierto, bool deshabilitado, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Select(multiple, abierto, deshabilitado));
        Assert.Equal(esperado, _phoenix.Select(multiple, abierto, deshabilitado));
    }

    [Theory]
    [InlineData(Size.Medium, "form-select p4b-select-control")]
    [InlineData(Size.Small, "form-select form-select-sm p4b-select-control")]
    [InlineData(Size.Large, "form-select form-select-lg p4b-select-control")]
    public void SelectControl_BySize_BoxWithFormSelectClasses(Size tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.SelectControl(tamano));
        Assert.Equal(esperado, _phoenix.SelectControl(tamano));
    }

    [Theory]
    [InlineData(false, false, false, "p4b-select-option")]
    [InlineData(true, false, false, "p4b-select-option p4b-select-option-active")]
    [InlineData(false, true, false, "p4b-select-option p4b-select-option-selected")]
    [InlineData(true, true, true, "p4b-select-option p4b-select-option-active p4b-select-option-selected p4b-select-option-disabled")]
    public void SelectOption_ByState_ReturnsClasses(bool activa, bool elegida, bool deshabilitada, string esperado)
    {
        Assert.Equal(esperado, _proveedor.SelectOption(activa, elegida, deshabilitada));
    }

    [Fact]
    public void Select_Rest_OwnClasses()
    {
        Assert.Equal("p4b-select-search", _proveedor.SelectSearch());
        Assert.Equal("p4b-select-tag", _proveedor.SelectTag());
        Assert.Equal("p4b-select-tag-remove", _proveedor.SelectTagRemove());
        Assert.Equal("p4b-select-clear", _proveedor.SelectClear());
        Assert.Equal("p4b-select-menu", _proveedor.SelectMenu());
        Assert.Equal("p4b-select-list", _proveedor.SelectList());
        Assert.Equal("p4b-select-group", _proveedor.SelectGroup());
        Assert.Equal("p4b-select-group-header", _proveedor.SelectGroupHeader());
        Assert.Equal("p4b-select-status", _proveedor.SelectStatus());
    }
}
