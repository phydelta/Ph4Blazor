using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the forms (#19, #20). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of the
// other components.
public class Bootstrap5StyleProviderFormsTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Theory]
    [InlineData(Size.Medium, false, "form-control")]
    [InlineData(Size.Small, false, "form-control form-control-sm")]
    [InlineData(Size.Large, false, "form-control form-control-lg")]
    [InlineData(Size.Large, true, "form-control-plaintext")]
    public void FormInput_BySizeAndReadOnly_ReturnsClasses(Size tamano, bool plano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.FormInput(tamano, plano));
    }

    [Fact]
    public void FormInput_FlatInPhoenix_WithoutOutline()
    {
        Assert.Equal("form-control-plaintext outline-none", _phoenix.FormInput(plaintext: true));
        Assert.Equal("form-control form-control-sm", _phoenix.FormInput(Size.Small));
    }

    [Theory]
    [InlineData(Size.Medium, "form-select")]
    [InlineData(Size.Small, "form-select form-select-sm")]
    [InlineData(Size.Large, "form-select form-select-lg")]
    public void FormSelect_BySize_ReturnsClasses(Size tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.FormSelect(tamano));
    }

    [Fact]
    public void SimpleClasses_AreBootstrap()
    {
        Assert.Equal("is-valid", _proveedor.FieldValidation(valid: true));
        Assert.Equal("is-invalid", _proveedor.FieldValidation(valid: false));
        Assert.Equal("form-range", _proveedor.FormRange());
        Assert.Equal("form-check form-switch", _proveedor.FormSwitch());
        Assert.Equal("form-check form-switch form-check-inline", _proveedor.FormSwitch(inline: true));
        Assert.Equal("form-check-input mt-0", _proveedor.FormCheckInputStandalone());
        Assert.Equal("form-text", _proveedor.FormHelp());
        Assert.Equal("position-relative", _proveedor.FormFieldTooltip());
        Assert.Equal("form-floating", _proveedor.FloatingLabel());
        Assert.Equal("form-icon-label", _proveedor.FormIconLabel());
        Assert.Equal("mb-0 ps-3", _proveedor.ValidationSummaryList());
        Assert.Equal("input-group-text", _proveedor.InputGroupText());
        Assert.Equal("input-spin-none", _proveedor.InputSpinNone());
    }

    [Theory]
    [InlineData(false, true, "mb-3")]
    [InlineData(false, false, "")]
    [InlineData(true, true, "row mb-3")]
    [InlineData(true, false, "row")]
    public void FormField_ByLayoutAndMargin_ReturnsClasses(bool horizontal, bool margen, string esperado)
    {
        Assert.Equal(esperado, _proveedor.FormField(horizontal, margen));
    }

    [Theory]
    [InlineData(Breakpoint.Small, 2, Size.Medium, false, "col-sm-2 col-form-label")]
    [InlineData(Breakpoint.ExtraSmall, 3, Size.Small, false, "col-3 col-form-label col-form-label-sm")]
    [InlineData(Breakpoint.Large, 4, Size.Large, true, "col-lg-4 col-form-label col-form-label-lg pt-0")]
    [InlineData(Breakpoint.Medium, 0, Size.Medium, false, "col-md-1 col-form-label")]
    [InlineData(Breakpoint.Medium, 12, Size.Medium, false, "col-md-11 col-form-label")]
    public void FormLabelHorizontal_ByBreakpointColumnsSizeAndLegend_ReturnsClasses(
        Breakpoint punto, int columnas, Size tamano, bool leyenda, string esperado)
    {
        Assert.Equal(esperado, _proveedor.FormLabelHorizontal(punto, columnas, tamano, leyenda));
    }

    [Theory]
    [InlineData(Breakpoint.Small, 10, "col-sm-10")]
    [InlineData(Breakpoint.ExtraSmall, 9, "col-9")]
    [InlineData(Breakpoint.ExtraLarge, 20, "col-xl-11")]
    public void FormControlColumn_ByBreakpointAndColumns_ReturnsClasses(Breakpoint punto, int columnas, string esperado)
    {
        Assert.Equal(esperado, _proveedor.FormControlColumn(punto, columnas));
    }

    [Theory]
    [InlineData(true, false, "valid-feedback d-block")]
    [InlineData(false, false, "invalid-feedback d-block")]
    [InlineData(true, true, "valid-tooltip d-block")]
    [InlineData(false, true, "invalid-tooltip d-block")]
    public void ValidationFeedback_ByStateAndShape_ReturnsClasses(bool valido, bool tooltip, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ValidationFeedback(valido, tooltip));
    }

    [Theory]
    [InlineData(Size.Medium, true, false, "input-group")]
    [InlineData(Size.Small, false, false, "input-group input-group-sm flex-nowrap")]
    [InlineData(Size.Large, true, true, "input-group input-group-lg has-validation")]
    public void InputGroup_BySizeWrapAndValidation_ReturnsClasses(Size tamano, bool partir, bool validacion, string esperado)
    {
        Assert.Equal(esperado, _proveedor.InputGroup(tamano, partir, validacion));
    }

    [Fact]
    public void Quantity_ButtonGroupAndField_ReturnsClasses()
    {
        Assert.Equal("input-group input-group-sm flex-nowrap", _proveedor.QuantityGroup(Size.Small));
        Assert.Equal("form-control text-center", _proveedor.QuantityInput(Size.Medium));
        Assert.Equal("form-control form-control-lg text-center", _proveedor.QuantityInput(Size.Large));

        var boton = _proveedor.QuantityButton(Size.Small).Split(' ');
        Assert.Contains("btn", boton);
        Assert.Contains("btn-sm", boton);
        Assert.Contains("px-3", boton);
    }

    [Fact]
    public void Quantity_ButtonInPhoenix_IsSecondaryPhoenixButton()
    {
        Assert.Equal("btn btn-phoenix-secondary px-3", _phoenix.QuantityButton(Size.Medium));
    }
}
