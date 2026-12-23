using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

public class PhoenixStyleProviderTests
{
    private readonly PhoenixStyleProvider _proveedor = new();

    [Theory]
    [InlineData(ButtonVariant.Solid, Color.Primary, Size.Medium, "btn btn-primary")]
    [InlineData(ButtonVariant.Outline, Color.Danger, Size.Small, "btn btn-outline-danger btn-sm")]
    [InlineData(ButtonVariant.Subtle, Color.Success, Size.Large, "btn btn-subtle-success btn-lg")]
    [InlineData(ButtonVariant.Neutral, Color.Secondary, Size.Medium, "btn btn-phoenix-secondary")]
    [InlineData(ButtonVariant.Neutral, Color.Warning, Size.Small, "btn btn-phoenix-warning btn-sm")]
    [InlineData(ButtonVariant.Link, Color.Info, Size.Medium, "btn btn-link text-info")]
    public void Button_ByVariantColorAndSize_ReturnsPhoenixClasses(
        ButtonVariant variante, Color color, Size tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Button(variante, color, tamano));
    }

    [Theory]
    [InlineData(ButtonVariant.Neutral, Color.Light, "btn btn-outline-light")]
    [InlineData(ButtonVariant.Neutral, Color.Dark, "btn btn-outline-dark")]
    [InlineData(ButtonVariant.Subtle, Color.Light, "btn btn-light")]
    [InlineData(ButtonVariant.Subtle, Color.Dark, "btn btn-dark")]
    public void Button_LightAndDarkWithoutVariantInPhoenix_Degrades(ButtonVariant variante, Color color, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Button(variante, color));
    }

    [Theory]
    [InlineData(BadgeVariant.Solid, Color.Warning, false, "badge text-bg-warning")]
    [InlineData(BadgeVariant.Subtle, Color.Info, true, "badge bg-info-subtle text-info-emphasis rounded-pill")]
    [InlineData(BadgeVariant.Soft, Color.Primary, false, "badge badge-phoenix badge-phoenix-primary")]
    public void Badge_ByVariant_ReturnsPhoenixClasses(BadgeVariant variante, Color color, bool pill, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Badge(variante, color, pill));
    }

    [Theory]
    [InlineData(AlertVariant.Subtle, Color.Danger, false, "alert alert-subtle-danger")]
    [InlineData(AlertVariant.Subtle, Color.Success, true, "alert alert-subtle-success alert-dismissible")]
    [InlineData(AlertVariant.Solid, Color.Primary, false, "alert alert-primary")]
    [InlineData(AlertVariant.Outline, Color.Warning, false, "alert alert-outline-warning")]
    [InlineData(AlertVariant.Neutral, Color.Info, true, "alert alert-phoenix-info alert-dismissible")]
    public void Alert_ByVariantAndColor_UsesPhoenixClasses(AlertVariant variante, Color color, bool descartable, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Alert(variante, color, descartable));
    }

    [Fact]
    public void AlertIcon_PhoenixScale_UsesFs5()
    {
        Assert.Equal("fs-5 me-3 flex-shrink-0", _proveedor.AlertIcon());
    }

    [Fact]
    public void UnchangedMethods_ByDefault_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.ButtonGroup(Size.Small, vertical: true), _proveedor.ButtonGroup(Size.Small, vertical: true));
        Assert.Equal(bootstrap.TextColor(Color.BodyHighlight), _proveedor.TextColor(Color.BodyHighlight));
        Assert.Equal(bootstrap.BackgroundColor(Color.BodyQuaternary), _proveedor.BackgroundColor(Color.BodyQuaternary));
        Assert.Equal(bootstrap.FormCheck(inline: true), _proveedor.FormCheck(inline: true));
        Assert.Equal(bootstrap.FormCheckInput(), _proveedor.FormCheckInput());
        Assert.Equal(bootstrap.FormCheckLabel(), _proveedor.FormCheckLabel());
        Assert.Equal(bootstrap.ButtonPill(), _proveedor.ButtonPill());
        Assert.Equal(bootstrap.ButtonBlock(), _proveedor.ButtonBlock());
        Assert.Equal(bootstrap.ButtonIcon(end: true), _proveedor.ButtonIcon(end: true));
        Assert.Equal(bootstrap.ButtonToolbar(), _proveedor.ButtonToolbar());
        Assert.Equal(bootstrap.CloseButton(), _proveedor.CloseButton());
        Assert.Equal(bootstrap.BadgeLabel(), _proveedor.BadgeLabel());
        Assert.Equal(bootstrap.BadgeIcon(), _proveedor.BadgeIcon());
        Assert.Equal(bootstrap.AlertWithIcon(), _proveedor.AlertWithIcon());
        Assert.Equal(bootstrap.AlertBody(), _proveedor.AlertBody());
        Assert.Equal(bootstrap.AlertHeading(), _proveedor.AlertHeading());
        Assert.Equal(bootstrap.Spinner(SpinnerType.Grow, Color.Info, Size.Small), _proveedor.Spinner(SpinnerType.Grow, Color.Info, Size.Small));
        Assert.Equal(bootstrap.Progress(), _proveedor.Progress());
        Assert.Equal(bootstrap.ProgressStacked(), _proveedor.ProgressStacked());
        Assert.Equal(bootstrap.ProgressBar(Color.Success, animated: true), _proveedor.ProgressBar(Color.Success, animated: true));
        Assert.Equal(bootstrap.Placeholder(6, Color.Primary, PlaceholderSize.Small), _proveedor.Placeholder(6, Color.Primary, PlaceholderSize.Small));
        Assert.Equal(bootstrap.PlaceholderGroup(PlaceholderAnimation.Wave), _proveedor.PlaceholderGroup(PlaceholderAnimation.Wave));
        Assert.Equal(bootstrap.VisuallyHidden(), _proveedor.VisuallyHidden());
    }

    [Fact]
    public void ThemeToggle_ByDefault_UsesPhoenixToggleClasses()
    {
        Assert.Equal("theme-control-toggle", _proveedor.ThemeToggle());
        Assert.Equal("theme-control-toggle-label border-0", _proveedor.ThemeToggleButton());
    }

    // Content components (M2, issue #13).

    [Fact]
    public void BreadcrumbDividerProperty_PhoenixTheme_UsesPhoenixPrefix()
    {
        Assert.Equal("--phoenix-breadcrumb-divider", _proveedor.BreadcrumbDividerProperty());
    }

    [Fact]
    public void ContentMethods_Unchanged_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.Card(Color.Primary, Color.Danger), _proveedor.Card(Color.Primary, Color.Danger));
        Assert.Equal(bootstrap.CardTitle(Color.Primary), _proveedor.CardTitle(Color.Primary));
        Assert.Equal(bootstrap.CardImage(CardImagePosition.Overlay), _proveedor.CardImage(CardImagePosition.Overlay));
        Assert.Equal(bootstrap.ListGroup(true, true, Breakpoint.Medium), _proveedor.ListGroup(true, true, Breakpoint.Medium));
        Assert.Equal(bootstrap.ListGroupItem(Color.Success, true, true, true), _proveedor.ListGroupItem(Color.Success, true, true, true));
        Assert.Equal(bootstrap.BreadcrumbItem(active: true), _proveedor.BreadcrumbItem(active: true));
        Assert.Equal(bootstrap.Pagination(Size.Small, Alignment.End), _proveedor.Pagination(Size.Small, Alignment.End));
        Assert.Equal(bootstrap.PageItem(true, true), _proveedor.PageItem(true, true));
        Assert.Equal(bootstrap.Avatar(AvatarSize.ExtraLarge5, AvatarStatus.Away, true), _proveedor.Avatar(AvatarSize.ExtraLarge5, AvatarStatus.Away, true));
        Assert.Equal(bootstrap.AvatarName(AvatarShape.Rounded), _proveedor.AvatarName(AvatarShape.Rounded));
        Assert.Equal(bootstrap.AvatarGroup(dense: true), _proveedor.AvatarGroup(dense: true));
        Assert.Equal(bootstrap.Indicator(Color.Danger, small: true), _proveedor.Indicator(Color.Danger, small: true));
        Assert.Equal(bootstrap.VisuallyHidden(), _proveedor.VisuallyHidden());
    }

    // Collapse, Accordion and Nav/Tabs (#14).

    [Theory]
    [InlineData(false, AccordionIcon.Default, "accordion")]
    [InlineData(true, AccordionIcon.Arrow, "accordion accordion-flush accordion-button-arrow-icon")]
    public void Accordion_ArrowIcon_UsesPhoenixClass(bool flush, AccordionIcon icono, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Accordion(flush, icono));
    }

    [Fact]
    public void AccordionBody_PhoenixTheme_WithoutTopPaddingLikeItsExamples()
    {
        Assert.Equal("accordion-body pt-0", _proveedor.AccordionBody());
    }

    [Fact]
    public void NavigationMethods_Unchanged_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.Collapse(horizontal: true), _proveedor.Collapse(horizontal: true));
        Assert.Equal(bootstrap.Collapsing(horizontal: true), _proveedor.Collapsing(horizontal: true));
        Assert.Equal(bootstrap.AccordionItem(), _proveedor.AccordionItem());
        Assert.Equal(bootstrap.AccordionHeader(), _proveedor.AccordionHeader());
        Assert.Equal(bootstrap.AccordionSummary(), _proveedor.AccordionSummary());
        Assert.Equal(bootstrap.AccordionButton(collapsed: true), _proveedor.AccordionButton(collapsed: true));
        Assert.Equal(bootstrap.AccordionCollapse(), _proveedor.AccordionCollapse());
        Assert.Equal(bootstrap.NavItem(), _proveedor.NavItem());
        Assert.Equal(bootstrap.NavLink(true, true), _proveedor.NavLink(true, true));
        Assert.Equal(bootstrap.TabContent(), _proveedor.TabContent());
        Assert.Equal(bootstrap.TabPane(), _proveedor.TabPane());
        Assert.Equal(bootstrap.TabsVertical(), _proveedor.TabsVertical());
        Assert.Equal(bootstrap.TabsVerticalNav(), _proveedor.TabsVerticalNav());
    }

    // Dropdown (#15).

    [Fact]
    public void DropdownPositionProperty_PhoenixTheme_UsesPhoenixPrefix()
    {
        Assert.Equal("--phoenix-position", _proveedor.DropdownPositionProperty());
    }

    [Theory]
    [InlineData(Breakpoint.Large, 992)]
    [InlineData(Breakpoint.ExtraLarge, 1200)]
    [InlineData(Breakpoint.ExtraLarge2, 1540)]
    public void BreakpointMinWidth_PhoenixTheme_UsesPhoenixBreakpoints(Breakpoint punto, int esperado)
    {
        Assert.Equal(esperado, _proveedor.BreakpointMinWidth(punto));
    }

    [Fact]
    public void DropdownMethods_Unchanged_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.Dropdown(Placement.Top, group: true), _proveedor.Dropdown(Placement.Top, group: true));
        Assert.Equal(bootstrap.DropdownToggle(split: true, caret: false), _proveedor.DropdownToggle(split: true, caret: false));
        Assert.Equal(bootstrap.DropdownMenu(Alignment.End, Alignment.Start, Breakpoint.Medium),
            _proveedor.DropdownMenu(Alignment.End, Alignment.Start, Breakpoint.Medium));
        Assert.Equal(bootstrap.DropdownItem(true, true), _proveedor.DropdownItem(true, true));
        Assert.Equal(bootstrap.DropdownItemText(), _proveedor.DropdownItemText());
        Assert.Equal(bootstrap.DropdownHeader(), _proveedor.DropdownHeader());
        Assert.Equal(bootstrap.DropdownDivider(), _proveedor.DropdownDivider());
    }

    // Tooltip and Popover (#16): tooltip-light comes from _tooltip.scss of the Phoenix theme; the rest from Bootstrap.

    [Fact]
    public void TooltipAndPopoverMethods_Unchanged_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.TooltipTrigger(), _proveedor.TooltipTrigger());
        Assert.Equal(bootstrap.Tooltip(light: true), _proveedor.Tooltip(light: true));
        Assert.Equal(bootstrap.TooltipArrow(), _proveedor.TooltipArrow());
        Assert.Equal(bootstrap.TooltipInner(), _proveedor.TooltipInner());
        Assert.Equal(bootstrap.Popover(), _proveedor.Popover());
        Assert.Equal(bootstrap.PopoverArrow(), _proveedor.PopoverArrow());
        Assert.Equal(bootstrap.PopoverHeader(), _proveedor.PopoverHeader());
        Assert.Equal(bootstrap.PopoverBody(), _proveedor.PopoverBody());
        Assert.Equal(bootstrap.TooltipPlacementAttribute(), _proveedor.TooltipPlacementAttribute());
    }

    // Modal, Offcanvas and Toast (#17)

    [Fact]
    public void ModalCloseButton_PhoenixTheme_IsCompactButton()
    {
        Assert.Equal("btn p-1", _proveedor.ModalCloseButton());
    }

    [Theory]
    [InlineData(null, "toast")]
    [InlineData(Color.Primary, "toast text-white dark__text-gray-1100 bg-primary border-0")]
    [InlineData(Color.Info, "toast text-white dark__text-gray-1100 bg-info border-0")]
    [InlineData(Color.Warning, "toast text-white dark__text-gray-1100 bg-warning border-0")]
    [InlineData(Color.Light, "toast text-bg-light border-0")]
    public void Toast_PhoenixTheme_UsesWhiteTextOnColor(Color? color, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Toast(color));
    }

    [Theory]
    [InlineData(true, null, "ms-2")]
    [InlineData(true, Color.Info, "btn-close-white ms-2")]
    [InlineData(false, Color.Warning, "btn-close-white me-2 m-auto")]
    [InlineData(false, Color.Light, "me-2 m-auto")]
    public void ToastCloseButton_PhoenixTheme_SeparatesCrossFromHeader(bool cabecera, Color? color, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ToastCloseButton(cabecera, color));
    }

    [Fact]
    public void OverlayMethods_Unchanged_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.Modal(), _proveedor.Modal());
        Assert.Equal(bootstrap.ModalDialog(ModalSize.Large, true, true, ModalFullscreen.MediumDown),
            _proveedor.ModalDialog(ModalSize.Large, true, true, ModalFullscreen.MediumDown));
        Assert.Equal(bootstrap.ModalBackdrop(), _proveedor.ModalBackdrop());
        Assert.Equal(bootstrap.Offcanvas(Placement.End, Breakpoint.Large), _proveedor.Offcanvas(Placement.End, Breakpoint.Large));
        Assert.Equal(bootstrap.ToastContainer(ToastPosition.BottomEnd), _proveedor.ToastContainer(ToastPosition.BottomEnd));
    }

    [Fact]
    public void NeutralVariants_PhoenixTheme_UsePhoenixClasses()
    {
        Assert.Equal("badge badge-phoenix badge-phoenix-success", _proveedor.Badge(BadgeVariant.Soft, Color.Success));
        Assert.Equal("nav nav-phoenix-pills flex-column nav-fill", _proveedor.Nav(NavVariant.Segmented, true, NavFill.Fill));
        Assert.Equal("phoenix-offcanvas phoenix-offcanvas-top phoenix-offcanvas-fixed",
            _proveedor.ContainedOffcanvas(Placement.Top, @fixed: true));
        Assert.Equal("phoenix-offcanvas-backdrop d-lg-none", _proveedor.ContainedOffcanvasBackdrop(Breakpoint.Large));
        Assert.Equal("phoenix-offcanvas-container", _proveedor.ContainedOffcanvasContainer());
    }

    // Carousel, Scrollspy and Lightbox (#18)

    [Fact]
    public void CarouselAndLightboxMethods_Unchanged_MatchBootstrap()
    {
        var bootstrap = new Bootstrap5StyleProvider();

        Assert.Equal(bootstrap.Carousel(fade: true, dark: true, variant: CarouselVariant.Styled),
            _proveedor.Carousel(fade: true, dark: true, variant: CarouselVariant.Styled));
        Assert.Equal(bootstrap.CarouselItem(), _proveedor.CarouselItem());
        Assert.Equal(bootstrap.CarouselControl(CarouselDirection.Next), _proveedor.CarouselControl(CarouselDirection.Next));
        Assert.Equal(bootstrap.CarouselControlIcon(CarouselDirection.Previous), _proveedor.CarouselControlIcon(CarouselDirection.Previous));
        Assert.Equal(bootstrap.CarouselPauseButton(), _proveedor.CarouselPauseButton());
        Assert.Equal(bootstrap.LightboxContent(), _proveedor.LightboxContent());
        Assert.Equal(bootstrap.LightboxMedia(), _proveedor.LightboxMedia());
    }

    [Fact]
    public void TopBarAndPanel_PhoenixUtilities_ReplaceBootstrapOnes()
    {
        Assert.Equal("lh-1 pe-0 white-space-nowrap", _proveedor.NavbarUserToggle(slim: true));
        Assert.Equal("lh-1 pe-0", _proveedor.NavbarUserToggle());
        Assert.Equal("btn btn-phoenix-secondary d-flex flex-center w-100", _proveedor.UserDropdownSignOutButton());
        Assert.Equal("d-none d-sm-flex flex-center me-1", _proveedor.ThemeToggleSlimIcon());
        Assert.Equal("pt-1 w-100 mb-6 d-flex justify-content-between align-items-start", _proveedor.SettingsPanelHeaderTop());
        Assert.Equal("me-2 fs-8", _proveedor.SettingsPanelTitleIcon());
        Assert.Equal("me-2 fs-10", _proveedor.SettingsPanelResetIcon());
        Assert.Equal("text-warning-dark font-medium fs-9", _proveedor.SettingsPanelHint());
        Assert.Equal("d-flex flex-center text-primary", _proveedor.SettingsToggleIcon());
        // The rest, as Bootstrap5StyleProvider does.
        Assert.Equal("search-box navbar-top-search-box", _proveedor.SearchBox(navbar: true));
    }
}
