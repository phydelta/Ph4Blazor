using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the Wizard (#24). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of the other components.
public class Bootstrap5StyleProviderWizardTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void SimpleClasses_AreWizardPug()
    {
        Assert.Equal("card theme-wizard", _proveedor.Wizard());
        Assert.Equal("card-header bg-body-highlight pt-3 pb-2 border-bottom-0", _proveedor.WizardHeader());
        Assert.Equal("card-body pt-4 pb-0", _proveedor.WizardBody());
        Assert.Equal("card-footer border-top-0", _proveedor.WizardFooter());
        Assert.Equal("row justify-content-between", _proveedor.WizardVerticalLayout());
        Assert.Equal("scrollbar mb-4", _proveedor.WizardVerticalNavScroll());
        Assert.Equal("nav-item", _proveedor.WizardNavItem());
        Assert.Equal("nav-item-circle-parent", _proveedor.WizardStepCircleParent());
        Assert.Equal("nav-item-circle", _proveedor.WizardStepCircle());
        Assert.Equal("nav-item-icon", _proveedor.WizardStepIcon());
        Assert.Equal("check-icon", _proveedor.WizardStepCheck());
        Assert.Equal("d-block fw-normal fs-10", _proveedor.WizardStepOptional());
        Assert.Equal("flex-1 text-end", _proveedor.WizardPagerEnd());
        Assert.Equal("btn btn-link ps-0", _proveedor.WizardPreviousButton());
        Assert.Equal("btn btn-link me-2", _proveedor.WizardSkipButton());
        Assert.Equal("me-1", _proveedor.WizardButtonIcon(end: false));
        Assert.Equal("ms-1", _proveedor.WizardButtonIcon(end: true));
    }

    [Theory]
    [InlineData(false, Breakpoint.Medium, true, "nav justify-content-between nav-wizard nav-wizard-success")]
    [InlineData(false, Breakpoint.Medium, false, "nav justify-content-between nav-wizard")]
    [InlineData(true, Breakpoint.Medium, false, "nav justify-content-between flex-nowrap nav-wizard nav-wizard-vertical-md")]
    [InlineData(true, Breakpoint.ExtraLarge2, true, "nav justify-content-between flex-nowrap nav-wizard nav-wizard-vertical-xxl nav-wizard-success")]
    [InlineData(true, Breakpoint.ExtraSmall, false, "nav justify-content-between flex-nowrap nav-wizard nav-wizard-vertical-xs")]
    public void WizardNav_ByOrientationBreakpointAndColor(bool vertical, Breakpoint punto, bool exito, string esperado)
    {
        Assert.Equal(esperado, _proveedor.WizardNav(vertical, punto, exito));
    }

    [Theory]
    [InlineData(false, Breakpoint.Medium, false, false, "nav-link text-start fw-semibold")]
    [InlineData(false, Breakpoint.Medium, true, false, "nav-link text-start fw-semibold done")]
    [InlineData(false, Breakpoint.Medium, true, true, "nav-link text-start fw-semibold done complete")]
    [InlineData(true, Breakpoint.Medium, false, false, "nav-link text-start py-0 py-md-3")]
    [InlineData(true, Breakpoint.Large, true, false, "nav-link text-start py-0 py-lg-3 done")]
    [InlineData(true, Breakpoint.ExtraSmall, false, false, "nav-link text-start py-0 py-3")]
    public void WizardNavLink_ByOrientationAndState(bool vertical, Breakpoint punto, bool hecho, bool completo, string esperado)
    {
        Assert.Equal(esperado, _proveedor.WizardNavLink(vertical, punto, hecho, completo));
    }

    [Theory]
    [InlineData(Breakpoint.Medium, "col-md-3 order-md-1", "col-md-8")]
    [InlineData(Breakpoint.Large, "col-lg-3 order-lg-1", "col-lg-8")]
    [InlineData(Breakpoint.ExtraSmall, "col-3 order-1", "col-8")]
    public void VerticalColumns_WithBreakpoint(Breakpoint punto, string indicador, string pasos)
    {
        Assert.Equal(indicador, _proveedor.WizardVerticalNavColumn(punto));
        Assert.Equal(pasos, _proveedor.WizardVerticalContentColumn(punto));
    }

    [Fact]
    public void ContentAndTitle_ByOrientation()
    {
        Assert.Equal("text-center d-inline-block", _proveedor.WizardNavLinkContent(vertical: false, Breakpoint.Medium));
        Assert.Equal("text-center d-inline-block d-md-flex align-items-center gap-3", _proveedor.WizardNavLinkContent(vertical: true, Breakpoint.Medium));
        Assert.Equal("d-none d-md-block mt-1 fs-9", _proveedor.WizardStepTitle(vertical: false, Breakpoint.Medium));
        Assert.Equal("d-none d-lg-block mt-1 fs-9", _proveedor.WizardStepTitle(vertical: false, Breakpoint.Large));
        Assert.Equal("d-block mt-1 fs-9", _proveedor.WizardStepTitle(vertical: false, Breakpoint.ExtraSmall));
        Assert.Equal("nav-item-title fs-9", _proveedor.WizardStepTitle(vertical: true, Breakpoint.Medium));
    }

    [Fact]
    public void BootstrapWithoutPhoenixUtilities_PhoenixWithWizardPugOnes()
    {
        Assert.Equal("d-flex list-inline mb-0", _proveedor.WizardPager());
        Assert.Equal("btn btn-primary px-5", _proveedor.WizardNextButton());

        Assert.Equal("d-flex pager wizard list-inline mb-0", _phoenix.WizardPager());
        Assert.Equal("btn btn-primary px-6 px-sm-6", _phoenix.WizardNextButton());
        Assert.Equal("nav-item-title fs-9 fs-xl-8", _phoenix.WizardStepTitle(vertical: true, Breakpoint.Medium));
        Assert.Equal("d-none d-md-block mt-1 fs-9", _phoenix.WizardStepTitle(vertical: false, Breakpoint.Medium));
        Assert.Equal(_proveedor.WizardNav(true, Breakpoint.Medium, true), _phoenix.WizardNav(true, Breakpoint.Medium, true));
    }
}
