using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

public class Bootstrap5StyleProviderTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();

    [Theory]
    [InlineData(ButtonVariant.Solid, Color.Primary, Size.Medium, "btn btn-primary")]
    [InlineData(ButtonVariant.Outline, Color.Danger, Size.Small, "btn btn-outline-danger btn-sm")]
    [InlineData(ButtonVariant.Subtle, Color.Success, Size.Large, "btn btn-subtle-success btn-lg")]
    [InlineData(ButtonVariant.Neutral, Color.Secondary, Size.Medium, "btn btn-outline-secondary")]
    [InlineData(ButtonVariant.Link, Color.Info, Size.Medium, "btn btn-link text-info")]
    public void Button_ByVariantColorAndSize_ReturnsBootstrapClasses(
        ButtonVariant variante, Color color, Size tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Button(variante, color, tamano));
    }

    [Theory]
    [InlineData(Size.Medium, false, "btn-group")]
    [InlineData(Size.Small, false, "btn-group btn-group-sm")]
    [InlineData(Size.Large, true, "btn-group-vertical btn-group-lg")]
    public void ButtonGroup_BySizeAndOrientation_ReturnsClasses(Size tamano, bool vertical, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ButtonGroup(tamano, vertical));
    }

    [Theory]
    [InlineData(BadgeVariant.Solid, Color.Warning, false, "badge text-bg-warning")]
    [InlineData(BadgeVariant.Subtle, Color.Info, true, "badge bg-info-subtle text-info-emphasis rounded-pill")]
    [InlineData(BadgeVariant.Soft, Color.Primary, false, "badge p4b-badge-soft p4b-badge-soft-primary")]
    public void Badge_ByVariant_ReturnsClasses(BadgeVariant variante, Color color, bool pill, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Badge(variante, color, pill));
    }

    [Theory]
    [InlineData(AlertVariant.Subtle, Color.Danger, false, "alert alert-danger")]
    [InlineData(AlertVariant.Subtle, Color.Success, true, "alert alert-success alert-dismissible")]
    [InlineData(AlertVariant.Solid, Color.Primary, false, "alert alert-primary text-bg-primary")]
    [InlineData(AlertVariant.Outline, Color.Warning, false, "alert alert-outline-warning")]
    [InlineData(AlertVariant.Neutral, Color.Info, true, "alert p4b-alert-neutral-info alert-dismissible")]
    public void Alert_ByVariantAndColor_ReturnsBootstrapAndCompatClasses(
        AlertVariant variante, Color color, bool descartable, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Alert(variante, color, descartable));
    }

    [Fact]
    public void Alert_Parts_ReturnsBootstrapUtilities()
    {
        Assert.Equal("d-flex align-items-center", _proveedor.AlertWithIcon());
        Assert.Equal("fs-3 me-3 flex-shrink-0", _proveedor.AlertIcon());
        Assert.Equal("flex-grow-1", _proveedor.AlertBody());
        Assert.Equal("alert-heading", _proveedor.AlertHeading());
    }

    [Fact]
    public void Button_Modifiers_ReturnsUtilities()
    {
        Assert.Equal("rounded-pill", _proveedor.ButtonPill());
        Assert.Equal("w-100", _proveedor.ButtonBlock());
        Assert.Equal("me-1", _proveedor.ButtonIcon());
        Assert.Equal("ms-1", _proveedor.ButtonIcon(end: true));
        Assert.Equal("btn-toolbar", _proveedor.ButtonToolbar());
        Assert.Equal("btn-close", _proveedor.CloseButton());
    }

    [Fact]
    public void Badge_PartsWithIcon_ReturnsBadgeLabelAndSpacing()
    {
        Assert.Equal("badge-label", _proveedor.BadgeLabel());
        Assert.Equal("ms-1", _proveedor.BadgeIcon());
    }

    [Theory]
    [InlineData(SpinnerType.Border, null, Size.Medium, "spinner-border")]
    [InlineData(SpinnerType.Border, Color.Primary, Size.Small, "spinner-border spinner-border-sm text-primary")]
    [InlineData(SpinnerType.Grow, Color.Danger, Size.Medium, "spinner-grow text-danger")]
    [InlineData(SpinnerType.Grow, null, Size.Small, "spinner-grow spinner-grow-sm")]
    [InlineData(SpinnerType.Grow, null, Size.Large, "spinner-grow")]
    public void Spinner_ByTypeColorAndSize_ReturnsClasses(SpinnerType tipo, Color? color, Size tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Spinner(tipo, color, tamano));
    }

    [Theory]
    [InlineData(null, false, false, "progress-bar")]
    [InlineData(Color.Success, true, false, "progress-bar bg-success progress-bar-striped")]
    [InlineData(Color.Info, false, true, "progress-bar bg-info progress-bar-striped progress-bar-animated")]
    public void ProgressBar_ByColorAndStripes_ReturnsClasses(Color? color, bool rayas, bool animada, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ProgressBar(color, rayas, animada));
    }

    [Fact]
    public void Progress_Containers_ReturnsProgressAndProgressStacked()
    {
        Assert.Equal("progress", _proveedor.Progress());
        Assert.Equal("progress-stacked", _proveedor.ProgressStacked());
    }

    [Theory]
    [InlineData(null, null, PlaceholderSize.Medium, "placeholder")]
    [InlineData(6, null, PlaceholderSize.Medium, "placeholder col-6")]
    [InlineData(12, Color.Primary, PlaceholderSize.Large, "placeholder col-12 bg-primary placeholder-lg")]
    [InlineData(null, Color.BodyHighlight, PlaceholderSize.ExtraSmall, "placeholder bg-body-highlight placeholder-xs")]
    public void Placeholder_ByWidthColorAndSize_ReturnsClasses(int? columnas, Color? color, PlaceholderSize tamano, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Placeholder(columnas, color, tamano));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Placeholder_ColumnsOutOfRange_ThrowsException(int columnas)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.Placeholder(columnas));
    }

    [Fact]
    public void PlaceholderGroupAndVisuallyHidden_ByDefault_ReturnsBootstrapClasses()
    {
        Assert.Equal("placeholder-glow", _proveedor.PlaceholderGroup(PlaceholderAnimation.Glow));
        Assert.Equal("placeholder-wave", _proveedor.PlaceholderGroup(PlaceholderAnimation.Wave));
        Assert.Equal("visually-hidden", _proveedor.VisuallyHidden());
    }

    [Fact]
    public void TextColorAndBackgroundColor_BodyColors_UseUtilities()
    {
        Assert.Equal("text-body-tertiary", _proveedor.TextColor(Color.BodyTertiary));
        Assert.Equal("bg-body-highlight", _proveedor.BackgroundColor(Color.BodyHighlight));
    }

    [Fact]
    public void FormCheck_InlineOrStacked_ReturnsBootstrapClasses()
    {
        Assert.Equal("form-check", _proveedor.FormCheck());
        Assert.Equal("form-check form-check-inline", _proveedor.FormCheck(inline: true));
        Assert.Equal("form-check-input", _proveedor.FormCheckInput());
        Assert.Equal("form-check-label", _proveedor.FormCheckLabel());
    }

    [Fact]
    public void ThemeToggle_ByDefault_UsesOwnExtensions()
    {
        Assert.Equal("theme-control-toggle", _proveedor.ThemeToggle());
        Assert.Equal("theme-control-toggle-label border-0", _proveedor.ThemeToggleButton());
    }

    [Fact]
    public void Button_DerivedProvider_OnlyChangesOverridden()
    {
        var derivado = new ProveedorDerivadoDePrueba();

        Assert.Equal("btn btn-custom-primary btn-sm", derivado.Button(ButtonVariant.Neutral, Color.Primary, Size.Small));
        Assert.Equal("btn btn-primary", derivado.Button(ButtonVariant.Solid, Color.Primary));
    }

    [Fact]
    public void DerivedProvider_OverriddenHooks_AreUsedByPublicMethods()
    {
        IStyleProvider derivado = new ProveedorDerivadoDePrueba();

        Assert.Contains("badge-custom-primary", derivado.Badge(BadgeVariant.Soft, Color.Primary), StringComparison.Ordinal);
        Assert.Contains("nav-custom-pills", derivado.Nav(NavVariant.Segmented), StringComparison.Ordinal);
        Assert.Contains("btn-close-white", derivado.ToastCloseButton(header: false, Color.Warning), StringComparison.Ordinal);
        Assert.DoesNotContain("btn-close-white", _proveedor.ToastCloseButton(header: false, Color.Warning), StringComparison.Ordinal);
        Assert.Equal(1540, derivado.BreakpointMinWidth(Breakpoint.ExtraLarge2));
        Assert.Equal(1200, derivado.BreakpointMinWidth(Breakpoint.ExtraLarge));
    }

    private sealed class ProveedorDerivadoDePrueba : Bootstrap5StyleProvider
    {
        protected override string ButtonNeutralVariant(Color color) => $"btn-custom-{color.ToCssName()}";

        protected override string BadgeSoftClass(Color color) => $"badge-custom-{color.ToCssName()}";

        protected override string NavSegmentedClass() => "nav-custom-pills";

        protected override bool HasLightToastText(Color color) => true;

        public override int BreakpointMinWidth(Breakpoint breakpoint) =>
            breakpoint == Breakpoint.ExtraLarge2 ? 1540 : base.BreakpointMinWidth(breakpoint);
    }

    // Content components (M2, issue #13).

    [Theory]
    [InlineData(null, null, "card")]
    [InlineData(Color.Primary, null, "card text-bg-primary")]
    [InlineData(Color.BodyHighlight, null, "card bg-body-highlight")]
    [InlineData(null, Color.Danger, "card border-danger")]
    public void Card_WithBackgroundAndBorder_ReturnsBootstrapClasses(Color? fondo, Color? borde, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Card(fondo, borde));
    }

    [Fact]
    public void CardSections_ByDefault_ReturnBootstrapClasses()
    {
        Assert.Equal("card-header", _proveedor.CardHeader());
        Assert.Equal("card-body", _proveedor.CardBody());
        Assert.Equal("card-footer", _proveedor.CardFooter());
        Assert.Equal("card-title", _proveedor.CardTitle());
        Assert.Equal("card-title text-reset", _proveedor.CardTitle(Color.Dark));
        Assert.Equal("card-text", _proveedor.CardText());
        Assert.Equal("card-img-overlay", _proveedor.CardImageOverlay());
        Assert.Equal("card-group", _proveedor.CardGroup());
    }

    [Theory]
    [InlineData(CardImagePosition.Top, "card-img-top")]
    [InlineData(CardImagePosition.Bottom, "card-img-bottom")]
    [InlineData(CardImagePosition.Overlay, "card-img")]
    public void CardImage_ByPosition_ReturnsClass(CardImagePosition posicion, string esperado)
    {
        Assert.Equal(esperado, _proveedor.CardImage(posicion));
    }

    [Fact]
    public void ListGroup_WithOptions_ReturnsBootstrapClasses()
    {
        Assert.Equal("list-group", _proveedor.ListGroup());
        Assert.Equal("list-group list-group-flush list-group-numbered list-group-horizontal-lg",
            _proveedor.ListGroup(flush: true, numbered: true, horizontal: Breakpoint.Large));
        Assert.Equal("list-group list-group-horizontal", _proveedor.ListGroup(horizontal: Breakpoint.ExtraSmall));
    }

    [Fact]
    public void ListGroupItem_WithOptions_ReturnsBootstrapClasses()
    {
        Assert.Equal("list-group-item", _proveedor.ListGroupItem());
        Assert.Equal("list-group-item list-group-item-action list-group-item-info active disabled",
            _proveedor.ListGroupItem(Color.Info, action: true, active: true, disabled: true));
    }

    [Fact]
    public void Breadcrumb_ByDefault_UsesClassesAndBootstrapVariable()
    {
        Assert.Equal("breadcrumb", _proveedor.Breadcrumb());
        Assert.Equal("breadcrumb-item", _proveedor.BreadcrumbItem());
        Assert.Equal("breadcrumb-item active", _proveedor.BreadcrumbItem(active: true));
        Assert.Equal("--bs-breadcrumb-divider", _proveedor.BreadcrumbDividerProperty());
    }

    [Theory]
    [InlineData(Size.Medium, Alignment.Start, "pagination")]
    [InlineData(Size.Small, Alignment.Center, "pagination pagination-sm justify-content-center")]
    [InlineData(Size.Large, Alignment.End, "pagination pagination-lg justify-content-end")]
    public void Pagination_BySizeAndAlignment_ReturnsClasses(Size tamano, Alignment alineacion, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Pagination(tamano, alineacion));
    }

    [Fact]
    public void PageItemAndPageLink_WithStates_ReturnClasses()
    {
        Assert.Equal("page-item", _proveedor.PageItem());
        Assert.Equal("page-item active disabled", _proveedor.PageItem(active: true, disabled: true));
        Assert.Equal("page-link", _proveedor.PageLink());
    }

    [Theory]
    [InlineData(AvatarSize.Medium, AvatarStatus.None, false, "avatar avatar-m")]
    [InlineData(AvatarSize.ExtraLarge4, AvatarStatus.DoNotDisturb, true, "avatar avatar-4xl status-do-not-disturb avatar-bordered")]
    [InlineData(AvatarSize.Small, AvatarStatus.Online, false, "avatar avatar-s status-online")]
    public void Avatar_BySizeStatusAndBorder_ReturnsExpectedClasses(AvatarSize tamano, AvatarStatus estado, bool borde, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Avatar(tamano, estado, borde));
    }

    [Fact]
    public void AvatarParts_ByShape_ReturnClasses()
    {
        Assert.Equal("rounded-circle", _proveedor.AvatarImage(AvatarShape.Circle));
        Assert.Equal("avatar-name rounded-soft", _proveedor.AvatarName(AvatarShape.Rounded));
        Assert.Equal("avatar-emoji rounded-none", _proveedor.AvatarEmoji(AvatarShape.Square));
        Assert.Equal("avatar-group", _proveedor.AvatarGroup());
        Assert.Equal("avatar-group avatar-group-dense", _proveedor.AvatarGroup(dense: true));
    }

    [Fact]
    public void Indicator_ByColorAndSize_ReturnsExpectedClasses()
    {
        Assert.Equal("icon-indicator icon-indicator-primary", _proveedor.Indicator(Color.Primary));
        Assert.Equal("icon-indicator icon-indicator-danger icon-indicator-sm", _proveedor.Indicator(Color.Danger, small: true));
        Assert.Equal("icon-indicator-number", _proveedor.IndicatorNumber());
        Assert.Equal("visually-hidden", _proveedor.VisuallyHidden());
    }

    // Collapse, Accordion and Nav/Tabs (#14).

    [Theory]
    [InlineData(false, "collapse", "collapsing")]
    [InlineData(true, "collapse collapse-horizontal", "collapsing collapse-horizontal")]
    public void CollapseAndCollapsing_ByOrientation_ReturnBootstrapClasses(bool horizontal, string reposo, string animando)
    {
        Assert.Equal(reposo, _proveedor.Collapse(horizontal));
        Assert.Equal(animando, _proveedor.Collapsing(horizontal));
    }

    [Theory]
    [InlineData(false, AccordionIcon.Default, "accordion")]
    [InlineData(true, AccordionIcon.Default, "accordion accordion-flush")]
    [InlineData(false, AccordionIcon.Arrow, "accordion")]
    public void Accordion_FlushAndIcon_ReturnsBootstrapClasses(bool flush, AccordionIcon icono, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Accordion(flush, icono));
    }

    [Fact]
    public void AccordionParts_ByDefault_ReturnBootstrapClasses()
    {
        Assert.Equal("accordion-item", _proveedor.AccordionItem());
        Assert.Equal("accordion-header", _proveedor.AccordionHeader());
        Assert.Equal("accordion-header p4b-accordion-summary", _proveedor.AccordionSummary());
        Assert.Equal("accordion-button", _proveedor.AccordionButton(collapsed: false));
        Assert.Equal("accordion-button collapsed", _proveedor.AccordionButton(collapsed: true));
        Assert.Equal("accordion-collapse", _proveedor.AccordionCollapse());
        Assert.Equal("accordion-body", _proveedor.AccordionBody());
    }

    [Theory]
    [InlineData(NavVariant.Default, false, NavFill.None, "nav")]
    [InlineData(NavVariant.Tabs, false, NavFill.None, "nav nav-tabs")]
    [InlineData(NavVariant.Pills, true, NavFill.None, "nav nav-pills flex-column")]
    [InlineData(NavVariant.Underline, false, NavFill.Fill, "nav nav-underline nav-fill")]
    [InlineData(NavVariant.Segmented, false, NavFill.Justified, "nav p4b-nav-segmented nav-justified")]
    public void Nav_VariantOrientationAndDistribution_ReturnsClasses(NavVariant variante, bool vertical, NavFill reparto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Nav(variante, vertical, reparto));
    }

    [Fact]
    public void NavAndTabsParts_ByDefault_ReturnBootstrapClasses()
    {
        Assert.Equal("nav-item", _proveedor.NavItem());
        Assert.Equal("nav-link", _proveedor.NavLink());
        Assert.Equal("nav-link active disabled", _proveedor.NavLink(active: true, disabled: true));
        Assert.Equal("tab-content", _proveedor.TabContent());
        Assert.Equal("tab-pane", _proveedor.TabPane());
        Assert.Equal("d-flex align-items-start", _proveedor.TabsVertical());
        Assert.Equal("me-3", _proveedor.TabsVerticalNav());
    }

    [Fact]
    public void Navigation_ValuesOutsideEnum_ThrowArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.Nav((NavVariant)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.Nav(fill: (NavFill)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.Accordion(icon: (AccordionIcon)99));
    }

    // Dropdown (#15).

    [Theory]
    [InlineData(Placement.Bottom, false, "dropdown")]
    [InlineData(Placement.Bottom, true, "btn-group")]
    [InlineData(Placement.Top, false, "dropup")]
    [InlineData(Placement.Top, true, "btn-group dropup")]
    [InlineData(Placement.Start, false, "dropstart")]
    [InlineData(Placement.End, true, "btn-group dropend")]
    public void Dropdown_ByDirectionAndGroup_ReturnsContainerClasses(Placement direccion, bool grupo, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Dropdown(direccion, grupo));
    }

    [Theory]
    [InlineData(false, true, "dropdown-toggle")]
    [InlineData(true, true, "dropdown-toggle dropdown-toggle-split")]
    [InlineData(false, false, "dropdown-toggle dropdown-caret-none")]
    public void DropdownToggle_SplitAndArrow_ReturnsClasses(bool partido, bool flecha, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DropdownToggle(partido, flecha));
    }

    [Theory]
    [InlineData(Alignment.Start, null, Breakpoint.Large, "dropdown-menu")]
    [InlineData(Alignment.End, null, Breakpoint.Large, "dropdown-menu dropdown-menu-end")]
    [InlineData(Alignment.Start, Alignment.End, Breakpoint.Large, "dropdown-menu dropdown-menu-lg-end")]
    [InlineData(Alignment.End, Alignment.Start, Breakpoint.ExtraLarge2, "dropdown-menu dropdown-menu-end dropdown-menu-xxl-start")]
    public void DropdownMenu_AlignmentAndResponsive_ReturnsClasses(
        Alignment alineacion, Alignment? responsive, Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DropdownMenu(alineacion, responsive, punto));
    }

    [Theory]
    [InlineData(Alignment.Center, null)]
    [InlineData(Alignment.Start, Alignment.Center)]
    public void DropdownMenu_Centered_ThrowsArgumentOutOfRange(Alignment alineacion, Alignment? responsive)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.DropdownMenu(alineacion, responsive));
    }

    [Fact]
    public void DropdownParts_WithStates_ReturnClasses()
    {
        Assert.Equal("dropdown-item", _proveedor.DropdownItem());
        Assert.Equal("dropdown-item active disabled", _proveedor.DropdownItem(active: true, disabled: true));
        Assert.Equal("dropdown-item-text", _proveedor.DropdownItemText());
        Assert.Equal("dropdown-header", _proveedor.DropdownHeader());
        Assert.Equal("dropdown-divider", _proveedor.DropdownDivider());
        Assert.Equal("--bs-position", _proveedor.DropdownPositionProperty());
    }

    [Theory]
    [InlineData(Breakpoint.ExtraSmall, 0)]
    [InlineData(Breakpoint.Small, 576)]
    [InlineData(Breakpoint.Medium, 768)]
    [InlineData(Breakpoint.Large, 992)]
    [InlineData(Breakpoint.ExtraLarge, 1200)]
    [InlineData(Breakpoint.ExtraLarge2, 1400)]
    public void BreakpointMinWidth_BootstrapBreakpoints_ReturnsWidthInPx(Breakpoint punto, int esperado)
    {
        Assert.Equal(esperado, _proveedor.BreakpointMinWidth(punto));
    }

    // Tooltip and Popover (#16).

    [Fact]
    public void Tooltip_WithAndWithoutLightBackground_ReturnsClasses()
    {
        Assert.Equal("tooltip bs-tooltip-auto", _proveedor.Tooltip());
        Assert.Equal("tooltip bs-tooltip-auto tooltip-light", _proveedor.Tooltip(light: true));
        Assert.Equal("tooltip-arrow", _proveedor.TooltipArrow());
        Assert.Equal("tooltip-inner", _proveedor.TooltipInner());
        Assert.Equal("d-inline-block", _proveedor.TooltipTrigger());
    }

    [Fact]
    public void PopoverParts_ReturnClassesAndSideAttribute()
    {
        Assert.Equal("popover bs-popover-auto", _proveedor.Popover());
        Assert.Equal("popover-arrow", _proveedor.PopoverArrow());
        Assert.Equal("popover-header", _proveedor.PopoverHeader());
        Assert.Equal("popover-body", _proveedor.PopoverBody());
        Assert.Equal("data-popper-placement", _proveedor.TooltipPlacementAttribute());
    }

    // Modal, Offcanvas and Toast (#17)

    [Theory]
    [InlineData(ModalSize.Medium, false, false, ModalFullscreen.None, "modal-dialog")]
    [InlineData(ModalSize.Small, true, true, ModalFullscreen.None, "modal-dialog modal-sm modal-dialog-centered modal-dialog-scrollable")]
    [InlineData(ModalSize.Large, false, false, ModalFullscreen.SmallDown, "modal-dialog modal-lg modal-fullscreen-sm-down")]
    [InlineData(ModalSize.ExtraLarge, false, false, ModalFullscreen.LargeDown, "modal-dialog modal-xl modal-fullscreen-lg-down")]
    [InlineData(ModalSize.Medium, false, false, ModalFullscreen.ExtraLargeDown, "modal-dialog modal-fullscreen-xl-down")]
    [InlineData(ModalSize.Medium, false, false, ModalFullscreen.ExtraLarge2Down, "modal-dialog modal-fullscreen-xxl-down")]
    [InlineData(ModalSize.Medium, false, false, ModalFullscreen.Always, "modal-dialog modal-fullscreen")]
    public void ModalDialog_SizePositionAndFullscreen_ReturnsClasses(
        ModalSize tamano, bool centrado, bool desplazable, ModalFullscreen pantalla, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ModalDialog(tamano, centrado, desplazable, pantalla));
    }

    [Fact]
    public void ModalDialog_ValueOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.ModalDialog((ModalSize)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.ModalDialog(fullscreen: (ModalFullscreen)99));
    }

    [Fact]
    public void ModalParts_ReturnBootstrapClasses()
    {
        Assert.Equal("modal", _proveedor.Modal());
        Assert.Equal("modal-content", _proveedor.ModalContent());
        Assert.Equal("modal-header", _proveedor.ModalHeader());
        Assert.Equal("modal-title", _proveedor.ModalTitle());
        Assert.Equal("modal-body", _proveedor.ModalBody());
        Assert.Equal("modal-footer", _proveedor.ModalFooter());
        Assert.Equal(string.Empty, _proveedor.ModalCloseButton());
        Assert.Equal("modal-backdrop", _proveedor.ModalBackdrop());
    }

    [Theory]
    [InlineData(Placement.Start, Breakpoint.ExtraSmall, "offcanvas offcanvas-start")]
    [InlineData(Placement.End, Breakpoint.ExtraSmall, "offcanvas offcanvas-end")]
    [InlineData(Placement.Top, Breakpoint.Medium, "offcanvas-md offcanvas-top")]
    [InlineData(Placement.Bottom, Breakpoint.ExtraLarge2, "offcanvas-xxl offcanvas-bottom")]
    public void Offcanvas_PositionAndResponsive_ReturnsClasses(Placement posicion, Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Offcanvas(posicion, punto));
    }

    [Fact]
    public void OffcanvasParts_ReturnClasses()
    {
        Assert.Equal("offcanvas-header", _proveedor.OffcanvasHeader());
        Assert.Equal("offcanvas-title", _proveedor.OffcanvasTitle());
        Assert.Equal("offcanvas-body", _proveedor.OffcanvasBody());
        Assert.Equal("offcanvas-backdrop", _proveedor.OffcanvasBackdrop());
        Assert.Equal("p4b-offcanvas p4b-offcanvas-start", _proveedor.ContainedOffcanvas());
        Assert.Equal("p4b-offcanvas p4b-offcanvas-end p4b-offcanvas-fixed", _proveedor.ContainedOffcanvas(Placement.End, @fixed: true));
        Assert.Equal("p4b-offcanvas-backdrop", _proveedor.ContainedOffcanvasBackdrop());
        Assert.Equal("p4b-offcanvas-backdrop d-lg-none", _proveedor.ContainedOffcanvasBackdrop(Breakpoint.Large));
        Assert.Equal("p4b-offcanvas-container", _proveedor.ContainedOffcanvasContainer());
    }

    [Theory]
    [InlineData(null, "toast")]
    [InlineData(Color.Primary, "toast text-bg-primary border-0")]
    [InlineData(Color.Warning, "toast text-bg-warning border-0")]
    [InlineData(Color.Black, "toast bg-black border-0")]
    public void Toast_WithColor_ReturnsClasses(Color? color, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Toast(color));
    }

    [Theory]
    [InlineData(true, null, "")]
    [InlineData(false, null, "me-2 m-auto")]
    [InlineData(true, Color.Danger, "btn-close-white")]
    [InlineData(false, Color.Dark, "btn-close-white me-2 m-auto")]
    [InlineData(false, Color.Light, "me-2 m-auto")]
    [InlineData(false, Color.Info, "me-2 m-auto")]
    public void ToastCloseButton_ByHeaderAndColor_ReturnsClasses(bool cabecera, Color? color, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ToastCloseButton(cabecera, color));
    }

    [Fact]
    public void ToastParts_ReturnClasses()
    {
        Assert.Equal("toast-header", _proveedor.ToastHeader());
        Assert.Equal("me-auto", _proveedor.ToastTitle());
        Assert.Equal("text-body-secondary", _proveedor.ToastSubtitle());
        Assert.Equal("toast-body", _proveedor.ToastBody());
        Assert.Equal("d-flex", _proveedor.ToastBodyRow());
    }

    [Theory]
    [InlineData(null, true, "toast-container")]
    [InlineData(ToastPosition.TopStart, true, "toast-container position-fixed top-0 start-0 p-3")]
    [InlineData(ToastPosition.TopCenter, true, "toast-container position-fixed top-0 start-50 translate-middle-x p-3")]
    [InlineData(ToastPosition.TopEnd, false, "toast-container position-absolute top-0 end-0 p-3")]
    [InlineData(ToastPosition.MiddleStart, true, "toast-container position-fixed top-50 start-0 translate-middle-y p-3")]
    [InlineData(ToastPosition.MiddleCenter, true, "toast-container position-fixed top-50 start-50 translate-middle p-3")]
    [InlineData(ToastPosition.MiddleEnd, true, "toast-container position-fixed top-50 end-0 translate-middle-y p-3")]
    [InlineData(ToastPosition.BottomStart, true, "toast-container position-fixed bottom-0 start-0 p-3")]
    [InlineData(ToastPosition.BottomCenter, true, "toast-container position-fixed bottom-0 start-50 translate-middle-x p-3")]
    [InlineData(ToastPosition.BottomEnd, true, "toast-container position-fixed bottom-0 end-0 p-3")]
    public void ToastContainer_PositionAndFixed_ReturnsClasses(ToastPosition? posicion, bool fijo, string esperado)
    {
        Assert.Equal(esperado, _proveedor.ToastContainer(posicion, fijo));
    }

    [Fact]
    public void ToastContainer_PositionOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.ToastContainer((ToastPosition)99));
    }

    // Carousel, Scrollspy and Lightbox (#18)

    [Theory]
    [InlineData(true, false, false, CarouselVariant.Default, "carousel slide")]
    [InlineData(false, false, false, CarouselVariant.Default, "carousel")]
    [InlineData(true, true, false, CarouselVariant.Default, "carousel slide carousel-fade")]
    [InlineData(true, false, true, CarouselVariant.Default, "carousel slide carousel-dark")]
    [InlineData(true, true, true, CarouselVariant.Styled, "carousel slide carousel-fade carousel-dark theme-slider")]
    public void Carousel_ByAnimationAndVariant_ReturnsClasses(bool slide, bool fade, bool dark, CarouselVariant variante, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Carousel(slide, fade, dark, variante));
    }

    [Fact]
    public void Carousel_VariantOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.Carousel(variant: (CarouselVariant)99));
    }

    [Fact]
    public void CarouselParts_ReturnClasses()
    {
        Assert.Equal("carousel-indicators", _proveedor.CarouselIndicators());
        Assert.Equal("carousel-inner", _proveedor.CarouselInner());
        Assert.Equal("carousel-item", _proveedor.CarouselItem());
        Assert.Equal("carousel-caption", _proveedor.CarouselCaption());
        Assert.Equal("carousel-control-prev", _proveedor.CarouselControl(CarouselDirection.Previous));
        Assert.Equal("carousel-control-next", _proveedor.CarouselControl(CarouselDirection.Next));
        Assert.Equal("carousel-control-prev-icon", _proveedor.CarouselControlIcon(CarouselDirection.Previous));
        Assert.Equal("carousel-control-next-icon", _proveedor.CarouselControlIcon(CarouselDirection.Next));
        Assert.Equal("p4b-carousel-pause", _proveedor.CarouselPauseButton());
    }

    [Fact]
    public void CarouselControl_DirectionOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.CarouselControl((CarouselDirection)9));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.CarouselControlIcon((CarouselDirection)9));
    }

    [Fact]
    public void LightboxParts_ReturnClasses()
    {
        Assert.Equal("img-fluid rounded", _proveedor.LightboxThumbnail());
        Assert.Equal("bg-black", _proveedor.LightboxContent());
        Assert.Equal("border-0 text-white", _proveedor.LightboxHeader());
        Assert.Equal("d-flex flex-column justify-content-center", _proveedor.LightboxBody());
        Assert.Equal("d-block mx-auto mw-100 p4b-lightbox-media", _proveedor.LightboxMedia());
        Assert.Equal("text-white text-center mt-2 mb-0", _proveedor.LightboxCaption());
    }

    // Layout (#25)

    [Fact]
    public void ShellParts_ReturnExpectedClasses()
    {
        Assert.Equal("main", _proveedor.LayoutMain());
        Assert.Equal("content", _proveedor.LayoutContent());
        Assert.Equal("footer position-absolute", _proveedor.Footer());
        Assert.Equal("row g-0 justify-content-between align-items-center h-100", _proveedor.FooterRow());
        Assert.Equal("col-12 col-sm-auto text-center", _proveedor.FooterColumn());
        Assert.Equal("mb-0 mt-2 mt-sm-0 text-body", _proveedor.FooterText());
        Assert.Equal("mb-0 text-body-tertiary", _proveedor.FooterText(end: true));
    }

    [Fact]
    public void PageHeaderParts_ReturnClasses()
    {
        Assert.Equal("mb-5", _proveedor.PageHeader());
        Assert.Equal("mb-3", _proveedor.PageHeaderBreadcrumb());
        Assert.Equal("row g-3 justify-content-between align-items-end", _proveedor.PageHeaderRow());
        Assert.Equal("text-body-emphasis mb-0", _proveedor.PageHeaderTitle(hasSubtitle: false));
        Assert.Equal("text-body-emphasis mb-2", _proveedor.PageHeaderTitle(hasSubtitle: true));
        Assert.Equal("text-body-tertiary mb-0", _proveedor.PageHeaderSubtitle());
        Assert.Equal("col-auto d-flex flex-wrap gap-2", _proveedor.PageHeaderActions());
    }

    // Vertical navbar (#26)

    [Theory]
    [InlineData(Breakpoint.Large, "navbar navbar-vertical navbar-expand-lg")]
    [InlineData(Breakpoint.ExtraLarge, "navbar navbar-vertical navbar-expand-xl")]
    [InlineData(Breakpoint.ExtraSmall, "navbar navbar-vertical navbar-expand")]
    public void NavbarVertical_ReturnsExpandFromBreakpoint(Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.NavbarVertical(punto));
    }

    [Theory]
    [InlineData(0, false, false, false, "nav-link label-1")]
    [InlineData(0, true, false, false, "nav-link dropdown-indicator text-start label-1")]
    [InlineData(1, true, false, false, "nav-link dropdown-indicator text-start")]
    [InlineData(2, false, true, false, "nav-link active")]
    [InlineData(1, false, false, true, "nav-link nav-link-disable")]
    public void NavbarVerticalLink_CombinesLevelGroupAndState(int nivel, bool grupo, bool activo, bool deshabilitado, string esperado)
    {
        Assert.Equal(esperado, _proveedor.NavbarVerticalLink(nivel, grupo, activo, deshabilitado));
    }

    [Fact]
    public void NavbarVerticalParts_ReturnExpectedClasses()
    {
        Assert.Equal("collapse navbar-collapse", _proveedor.NavbarVerticalCollapse());
        Assert.Equal("navbar-vertical-content", _proveedor.NavbarVerticalContent());
        Assert.Equal("navbar-nav flex-column", _proveedor.NavbarVerticalNav());
        Assert.Equal("navbar-vertical-label", _proveedor.NavbarVerticalLabel());
        Assert.Equal("navbar-vertical-line", _proveedor.NavbarVerticalLine());
        Assert.Equal("nav-item-wrapper", _proveedor.NavbarVerticalItemWrapper());
        Assert.Equal("d-flex align-items-center", _proveedor.NavbarVerticalLinkContent());
        Assert.Equal("dropdown-indicator-icon-wrapper", _proveedor.NavbarVerticalIndicatorWrapper());
        Assert.Equal("dropdown-indicator-icon", _proveedor.NavbarVerticalIndicator());
        Assert.Equal("nav-link-icon", _proveedor.NavbarVerticalLinkIcon());
        Assert.Equal("nav-link-text", _proveedor.NavbarVerticalLinkText());
        Assert.Equal("nav-link-text-wrapper", _proveedor.NavbarVerticalLinkTextWrapper());
        Assert.Equal("parent-wrapper label-1", _proveedor.NavbarVerticalParentWrapper(0));
        Assert.Equal("parent-wrapper", _proveedor.NavbarVerticalParentWrapper(1));
        Assert.Equal("nav collapse parent", _proveedor.NavbarVerticalSubnav());
        Assert.Equal("collapsed-nav-item-title d-none", _proveedor.NavbarVerticalCollapsedTitle());
        Assert.Equal("navbar-vertical-footer", _proveedor.NavbarVerticalFooter());
        Assert.Equal("navbar-vertical-footer-text ms-2", _proveedor.NavbarVerticalToggleText());
        Assert.Contains("navbar-vertical-toggle", _proveedor.NavbarVerticalToggle(), StringComparison.Ordinal);
        Assert.Equal("btn navbar-toggler p4b-navbar-toggler", _proveedor.NavbarToggler());
        Assert.Equal("navbar-toggle-icon", _proveedor.NavbarToggleIcon());
        Assert.Equal("toggle-line", _proveedor.NavbarToggleLine());
    }

    [Fact]
    public void NavbarVerticalBadge_IsBadgeWithMargin()
    {
        Assert.Equal("badge p4b-badge-soft p4b-badge-soft-warning ms-2 nav-link-badge", _proveedor.NavbarVerticalBadge(Color.Warning, topLevel: true));
        Assert.Equal("badge p4b-badge-soft p4b-badge-soft-info ms-2", _proveedor.NavbarVerticalBadge(Color.Info, topLevel: false));
    }

    // Top navbar (#27)

    [Theory]
    [InlineData(NavbarPosition.Vertical, false, Breakpoint.Large, "navbar navbar-top fixed-top navbar-expand")]
    [InlineData(NavbarPosition.Vertical, true, Breakpoint.Large, "navbar navbar-top fixed-top navbar-expand navbar-slim")]
    [InlineData(NavbarPosition.Horizontal, false, Breakpoint.Large, "navbar navbar-top fixed-top navbar-expand-lg")]
    [InlineData(NavbarPosition.Horizontal, true, Breakpoint.ExtraLarge, "navbar navbar-top fixed-top navbar-expand-xl navbar-slim justify-content-between")]
    [InlineData(NavbarPosition.Combo, true, Breakpoint.Large, "navbar navbar-top fixed-top navbar-expand-lg navbar-slim justify-content-between")]
    [InlineData(NavbarPosition.Dual, false, Breakpoint.Large, "navbar navbar-top fixed-top navbar-expand-lg")]
    public void NavbarTop_CombinesPositionShapeAndBreakpoint(NavbarPosition posicion, bool estrecha, Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.NavbarTop(posicion, estrecha, punto));
    }

    [Theory]
    [InlineData(false, false, false, "nav-link lh-1")]
    [InlineData(true, false, false, "nav-link lh-1 dropdown-toggle")]
    [InlineData(false, true, false, "nav-link lh-1 active")]
    [InlineData(false, false, true, "nav-link lh-1 disabled")]
    public void NavbarTopNavLink_CombinesDropdownAndState(bool desplegable, bool activo, bool deshabilitado, string esperado)
    {
        Assert.Equal(esperado, _proveedor.NavbarTopNavLink(desplegable, activo, deshabilitado));
    }

    [Theory]
    [InlineData(false, false, false, "dropdown-item")]
    [InlineData(true, false, false, "dropdown-item dropdown-toggle")]
    [InlineData(false, true, false, "dropdown-item active")]
    [InlineData(false, false, true, "dropdown-item disabled")]
    public void NavbarTopDropdownItem_CombinesSubmenuAndState(bool submenu, bool activo, bool deshabilitado, string esperado)
    {
        Assert.Equal(esperado, _proveedor.NavbarTopDropdownItem(submenu, activo, deshabilitado));
    }

    [Fact]
    public void NavbarTopParts_ReturnExpectedClasses()
    {
        Assert.Equal("collapse navbar-collapse justify-content-between", _proveedor.NavbarTopBar());
        Assert.Equal("navbar-logo", _proveedor.NavbarLogo());
        Assert.Equal("navbar-brand me-1 me-sm-3", _proveedor.NavbarBrand());
        Assert.Equal("navbar-brand", _proveedor.NavbarBrand(slim: true));
        Assert.Equal("d-none d-lg-block", _proveedor.NavbarTopSearch());
        Assert.Equal("collapse navbar-collapse navbar-top-collapse order-1 order-lg-0 justify-content-center", _proveedor.NavbarTopCollapse());
        Assert.Equal("collapse navbar-collapse navbar-top-collapse justify-content-center", _proveedor.NavbarTopCollapse(dual: true));
        Assert.Equal("w-100", _proveedor.NavbarDualContainer());
        Assert.Equal("d-flex flex-between-center dual-nav-first-layer", _proveedor.NavbarDualFirstLayer());
        Assert.Equal("navbar-shadow", _proveedor.NavbarScrollShadow());
        Assert.Equal("navbar-soft", _proveedor.NavbarSoftOnScroll());
        Assert.Equal("navbar-nav navbar-nav-top", _proveedor.NavbarTopNav());
        Assert.Equal("nav-item", _proveedor.NavbarTopNavItem(dropdown: false));
        Assert.Equal("nav-item dropdown", _proveedor.NavbarTopNavItem(dropdown: true));
        Assert.Equal("fs-8 me-2", _proveedor.NavbarTopNavIcon());
        Assert.Equal("dropdown-menu navbar-dropdown-caret", _proveedor.NavbarTopDropdownMenu());
        Assert.Equal("dropdown-menu", _proveedor.NavbarTopDropdownMenu(caret: false));
        Assert.Equal("dropdown", _proveedor.NavbarTopSubmenu());
        Assert.Equal("dropdown dropdown-inside", _proveedor.NavbarTopSubmenu(inside: true));
        Assert.Equal("dropdown-item-wrapper", _proveedor.NavbarTopDropdownItemWrapper());
        Assert.Equal("dropdown-indicator-icon fs-8 lh-1", _proveedor.NavbarTopDropdownIndicator());
        Assert.Equal("me-2", _proveedor.NavbarTopDropdownItemIcon());
        Assert.Equal("badge p4b-badge-soft p4b-badge-soft-info ms-2", _proveedor.NavbarTopBadge(Color.Info));
        Assert.Equal("dropdown-menu navbar-dropdown-caret dropdown-menu-card py-0", _proveedor.NavbarTopMegaMenu());
        Assert.Equal("border-0 scrollbar p4b-navbar-mega-menu-scroll", _proveedor.NavbarTopMegaMenuScroll());
        Assert.Equal("px-3 pt-4 pb-3", _proveedor.NavbarTopMegaMenuBody());
        Assert.Equal("row gx-4 gy-5", _proveedor.NavbarTopMegaMenuRow());
        Assert.Equal("col-12 col-sm-6 col-md-4", _proveedor.NavbarTopMegaMenuColumn());
        Assert.Equal("dropdown-item-group", _proveedor.NavbarTopMegaMenuGroup());
        Assert.Equal("dropdown-item-group mt-5", _proveedor.NavbarTopMegaMenuGroup(first: false));
        Assert.Equal("dropdown-item-title", _proveedor.NavbarTopMegaMenuTitle());
        Assert.Equal("dropdown-link", _proveedor.NavbarTopMegaMenuLink());
        Assert.Equal("dropdown-link active", _proveedor.NavbarTopMegaMenuLink(active: true));
        Assert.Equal("dropdown-link disabled", _proveedor.NavbarTopMegaMenuLink(disabled: true));
        Assert.Equal("navbar-vertical-divider", _proveedor.NavbarComboDivider());
        Assert.Equal("navbar-vertical-hr", _proveedor.NavbarComboLine());
    }

    [Theory]
    [InlineData(Breakpoint.Large, "move-container d-lg-none")]
    [InlineData(Breakpoint.ExtraLarge, "move-container d-xl-none")]
    public void NavbarComboMoveContainer_HidesFromBreakpoint(Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, _proveedor.NavbarComboMoveContainer(punto));
    }

    // Authentication and error pages (#30).

    [Theory]
    [InlineData(AuthLayoutVariant.Simple, "container", "row flex-center min-vh-100 py-5", "col-sm-10 col-md-8 col-lg-5 col-xl-5 col-xxl-3", "")]
    [InlineData(AuthLayoutVariant.Card, "container-fluid bg-body-tertiary", "row flex-center position-relative min-vh-100 g-0 py-5", "col-11 col-sm-10 col-xl-8", "auth-form-box")]
    [InlineData(AuthLayoutVariant.Split, "container-fluid px-0", "row vh-100 g-0", "col-lg-6", "col col-sm-6 col-lg-7 col-xl-6")]
    public void AuthLayout_ByVariant_ReturnsExpectedClasses(AuthLayoutVariant variante, string contenedor, string fila, string columna, string caja)
    {
        Assert.Equal(contenedor, _proveedor.AuthContainer(variante));
        Assert.Equal(fila, _proveedor.AuthRow(variante));
        Assert.Equal(columna, _proveedor.AuthColumn(variante));
        Assert.Equal(caja, _proveedor.AuthFormBox(variante));
    }

    [Fact]
    public void AuthLayout_UnknownVariant_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.AuthContainer((AuthLayoutVariant)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.AuthRow((AuthLayoutVariant)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.AuthColumn((AuthLayoutVariant)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.AuthFormBox((AuthLayoutVariant)99));
    }

    [Fact]
    public void AuthLayoutParts_ReturnExpectedClasses()
    {
        Assert.Equal("col-sm-10 col-md-8 col-lg-5 col-xxl-4", _proveedor.AuthColumn(AuthLayoutVariant.Simple, wide: true));
        Assert.Equal("bg-holder", _proveedor.AuthBackground());
        Assert.Equal("bg-holder bg-auth-card-overlay", _proveedor.AuthBackground(overlay: true));
        Assert.Equal("card border border-translucent auth-card", _proveedor.AuthCard());
        Assert.Equal("card-body pe-md-0", _proveedor.AuthCardBody());
        Assert.Equal("row align-items-center gx-0 gy-7", _proveedor.AuthCardRow());
        Assert.Equal("col-auto bg-body-highlight rounded-3 position-relative overflow-hidden auth-title-box", _proveedor.AuthAside(AuthLayoutVariant.Card));
        Assert.Equal("col-lg-6 position-relative d-none d-lg-block", _proveedor.AuthAside(AuthLayoutVariant.Split));
        Assert.Equal("position-relative px-4 px-lg-7 pt-7 pb-7 pb-sm-5 text-center text-md-start pb-lg-7", _proveedor.AuthAsideContent());
        Assert.Equal("position-relative z-n1 mb-6 d-none d-md-block text-center mt-md-15", _proveedor.AuthAsideFooter());
        Assert.Equal("col mx-auto", _proveedor.AuthFormColumn());
        Assert.Equal("row flex-center h-100 g-0 px-4 px-sm-0", _proveedor.AuthFormRow());
        Assert.Equal("d-flex flex-center text-decoration-none mb-4", _proveedor.AuthLogo());
    }

    [Fact]
    public void AuthenticationFormsParts_ReturnExpectedClasses()
    {
        Assert.Equal("text-center mb-7", _proveedor.AuthHeader());
        Assert.Equal("h3 text-body-highlight", _proveedor.AuthTitle());
        Assert.Equal("text-body-tertiary", _proveedor.AuthSubtitle());
        Assert.Equal("d-grid gap-3", _proveedor.AuthProviders());
        Assert.Equal("position-relative", _proveedor.AuthDivider());
        Assert.Equal("bg-body-secondary mt-5 mb-4", _proveedor.AuthDividerLine());
        Assert.Equal("divider-content-center", _proveedor.AuthDividerText());
        Assert.Equal("divider-content-center bg-body-emphasis", _proveedor.AuthDividerText(card: true));
        Assert.Equal("mb-3 text-start", _proveedor.AuthField());
        Assert.Equal("row g-3 mb-3", _proveedor.AuthFieldRow());
        Assert.Equal("col-sm-6", _proveedor.AuthFieldColumn());
        Assert.Equal("form-label", _proveedor.FormLabel());
        Assert.Equal("form-control", _proveedor.FormControl());
        Assert.Equal("form-control is-invalid", _proveedor.FormControl(invalid: true));
        Assert.Equal("invalid-feedback d-block", _proveedor.FormFeedback());
        Assert.Equal("form-icon-container", _proveedor.FormIconContainer());
        Assert.Equal("form-icon-input", _proveedor.FormIconInput());
        Assert.Equal("text-body fs-9 form-icon", _proveedor.FormIcon());
        Assert.Equal("position-relative", _proveedor.PasswordField());
        Assert.Equal("pe-6", _proveedor.PasswordInput());
        Assert.Equal("btn px-3 py-0 h-100 position-absolute top-0 end-0 fs-7 text-body-tertiary", _proveedor.PasswordToggle());
        Assert.Equal("row flex-between-center mb-7", _proveedor.AuthOptions());
        Assert.Equal("col-auto", _proveedor.AuthOptionsItem());
        Assert.Equal("fs-9 fw-semibold", _proveedor.AuthLink());
        Assert.Equal("fs-9 fw-bold", _proveedor.AuthLink(bold: true));
        Assert.Equal("text-center", _proveedor.AuthFooter());
        Assert.Equal("btn btn-primary w-100 mb-3", _proveedor.AuthSubmit());
        Assert.Equal("d-flex align-items-center mb-5", _proveedor.AuthInlineForm());
        Assert.Equal("flex-1", _proveedor.AuthInlineInput());
        Assert.Equal("btn btn-primary ms-2", _proveedor.AuthInlineSubmit());
        Assert.Equal("verification-form", _proveedor.TwoFactorForm());
        Assert.Equal("d-flex align-items-center gap-2 mb-3", _proveedor.TwoFactorDigits());
        Assert.Equal("form-control px-2 text-center", _proveedor.TwoFactorDigit());
        Assert.Equal("form-control px-2 text-center is-invalid", _proveedor.TwoFactorDigit(invalid: true));
        Assert.Equal("form-check text-start mb-4", _proveedor.TwoFactorRemember());
        Assert.Equal("fw-normal", _proveedor.AuthGreeting());
        Assert.Equal("mb-4", _proveedor.AuthAvatar());
        Assert.Equal("mb-7", _proveedor.AuthIllustration());
        Assert.Equal("d-dark-none", _proveedor.ColorSchemeImage(dark: false));
        Assert.Equal("d-light-none", _proveedor.ColorSchemeImage(dark: true));
    }

    [Fact]
    public void ErrorPageParts_ReturnExpectedClasses()
    {
        Assert.Equal("px-3", _proveedor.ErrorPage());
        Assert.Equal("row min-vh-100 flex-center p-5", _proveedor.ErrorPageRow());
        Assert.Equal("row flex-center p-5", _proveedor.ErrorPageRow(fullHeight: false));
        Assert.Equal("col-12 col-xl-10 col-xxl-8", _proveedor.ErrorPageColumn());
        Assert.Equal("row justify-content-center align-items-center g-5", _proveedor.ErrorPageContent());
        Assert.Equal("col-12 col-lg-6 text-center order-lg-1", _proveedor.ErrorPageIllustration());
        Assert.Equal("img-fluid w-lg-100 d-dark-none", _proveedor.ErrorPageIllustrationImage());
        Assert.Equal("img-fluid w-md-50 w-lg-100 d-light-none", _proveedor.ErrorPageIllustrationImage(dark: true));
        Assert.Equal("col-12 col-lg-6 text-center text-lg-start", _proveedor.ErrorPageBody());
        Assert.Equal("img-fluid mb-6 w-50 w-lg-75 d-dark-none", _proveedor.ErrorPageCodeImage());
        Assert.Equal("img-fluid mb-6 w-50 w-lg-75 d-light-none", _proveedor.ErrorPageCodeImage(dark: true));
        Assert.Equal("display-1 fw-bolder text-primary mb-4", _proveedor.ErrorPageCode());
        Assert.Equal("h2 text-body-secondary fw-bolder mb-3", _proveedor.ErrorPageTitle());
        Assert.Equal("text-body mb-5", _proveedor.ErrorPageMessage());
        Assert.Equal("btn btn-primary btn-lg", _proveedor.ErrorPageAction());
    }

    // -----------------------------------------------------------------------------------------------------
    // Top bar widgets (#28) and customization panel (#29)
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(DropdownToggleAppearance.Button, "btn btn-primary")]
    [InlineData(DropdownToggleAppearance.NavLink, "nav-link")]
    [InlineData(DropdownToggleAppearance.Bare, "btn")]
    public void DropdownToggleButton_ByAppearance_ReturnsClasses(DropdownToggleAppearance apariencia, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DropdownToggleButton(apariencia, ButtonVariant.Solid, Color.Primary));
    }

    [Fact]
    public void DropdownToggleButton_BareWithSize_AddsButtonSize()
    {
        Assert.Equal("btn btn-sm", _proveedor.DropdownToggleButton(DropdownToggleAppearance.Bare, ButtonVariant.Solid, Color.Primary, Size.Small));
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.DropdownToggleButton((DropdownToggleAppearance)99, ButtonVariant.Solid, Color.Primary));
    }

    [Fact]
    public void TopBar_ClassesWithParameters_ReturnExpectedOnes()
    {
        Assert.Equal("navbar-nav navbar-nav-icons flex-row", _proveedor.NavbarIcons());
        Assert.Equal("nav-item", _proveedor.NavbarIconsItem());
        Assert.Equal("nav-item dropdown", _proveedor.NavbarIconsItem(dropdown: true));
        Assert.Equal("lh-1 pe-0", _proveedor.NavbarUserToggle());
        Assert.Equal("lh-1 pe-0 text-nowrap", _proveedor.NavbarUserToggle(slim: true));
        Assert.Equal("card position-relative border-0", _proveedor.NavbarDropdownCard());
        Assert.Equal("card bg-body-emphasis position-relative border-0", _proveedor.NavbarDropdownCard(emphasis: true));
        Assert.Equal("scrollbar p4b-dropdown-scroll", _proveedor.NavbarDropdownScroll());
        Assert.Equal("px-2 px-sm-3 py-3 notification-card position-relative read border-bottom", _proveedor.NotificationItem(read: true));
        Assert.Equal("px-2 px-sm-3 py-3 notification-card position-relative unread", _proveedor.NotificationItem(read: false, last: true));
        Assert.Equal("nav d-flex flex-column mb-2 pb-1", _proveedor.UserDropdownLinks());
        Assert.Equal("nav d-flex flex-column my-3", _proveedor.UserDropdownLinks(footer: true));
        Assert.Equal("card-body pt-3 px-3 pb-0 overflow-auto scrollbar p4b-dropdown-scroll", _proveedor.AppLauncherBody());
        Assert.Equal("search-box", _proveedor.SearchBox());
        Assert.Equal("search-box navbar-top-search-box", _proveedor.SearchBox(navbar: true));
        Assert.Equal("form-control search-input rounded-pill", _proveedor.SearchBoxInput());
        Assert.Equal("form-control search-input form-control-sm", _proveedor.SearchBoxInput(pill: false, Size.Small));
        Assert.Equal("dropdown-item", _proveedor.SearchBoxItem());
        Assert.Equal("dropdown-item active", _proveedor.SearchBoxItem(active: true));
    }

    [Fact]
    public void CustomizationPanel_ClassesWithParameters_ReturnExpectedOnes()
    {
        Assert.Equal("settings-panel border-0", _proveedor.SettingsPanel());
        Assert.Equal("setting-panel-item", _proveedor.SettingsPanelItem());
        Assert.Equal("setting-panel-item mt-0", _proveedor.SettingsPanelItem(first: true));
        Assert.Equal("setting-panel-item-title", _proveedor.SettingsPanelItemTitle());
        Assert.Equal("setting-panel-item-title mb-1", _proveedor.SettingsPanelItemTitle(compact: true));
        Assert.Equal("btn-check", _proveedor.SettingsPanelOptionInput());
        Assert.Equal("card setting-toggle p-0", _proveedor.SettingsToggle());
    }

    [Theory]
    [InlineData(1, "col-12")]
    [InlineData(2, "col-6")]
    [InlineData(3, "col-4")]
    [InlineData(4, "col-3")]
    [InlineData(6, "col-2")]
    public void SettingsPanelOptionColumn_ByOptionsPerRow_ReturnsColumn(int porFila, string esperado)
    {
        Assert.Equal(esperado, _proveedor.SettingsPanelOptionColumn(porFila));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void SettingsPanelOptionColumn_NotDividingTwelve_Throws(int porFila)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.SettingsPanelOptionColumn(porFila));
    }

    [Fact]
    public void TopBarAndPanel_MethodsWithoutParameters_ReturnClassesWithoutRepeating()
    {
        string[] prefijos = ["Navbar", "Notification", "UserDropdown", "AppLauncher", "SearchBox", "ThemeToggleSlim", "SettingsPanel", "SettingsToggle"];
        var metodos = typeof(IStyleProvider).GetMethods()
            .Where(m => m.GetParameters().Length == 0 && prefijos.Any(p => m.Name.StartsWith(p, StringComparison.Ordinal)))
            .ToArray();

        Assert.True(metodos.Length > 60, $"Solo {metodos.Length} métodos.");
        Assert.All(metodos, m =>
        {
            var clases = ((string)m.Invoke(_proveedor, null)!).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Assert.NotEmpty(clases);
            Assert.Equal(clases.Length, clases.Distinct(StringComparer.Ordinal).Count());
        });
    }
}
