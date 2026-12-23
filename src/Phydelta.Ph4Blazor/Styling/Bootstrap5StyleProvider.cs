
namespace Phydelta.Ph4Blazor.Styling;

/// <summary>
/// <see cref="IStyleProvider"/> by default: the Bootstrap 5.3 class vocabulary plus the Ph4Blazor extensions covered by
/// <c>ph4blazor-compat.css</c> (<c>btn-subtle-*</c>, <c>p4b-badge-soft</c>…). Extensions without an equivalent degrade to
/// the closest Bootstrap class (<see cref="ButtonVariant.Neutral"/> → <c>btn-outline-*</c>).
/// </summary>
/// <remarks>
/// All methods are virtual: a theme inherits from this class and overrides only what changes.
/// </remarks>
public class Bootstrap5StyleProvider : IStyleProvider
{
    /// <inheritdoc />
    public virtual string Button(ButtonVariant variant, Color color, Size size = Size.Medium)
    {
        var nombre = color.ToCssName();
        var clases = new CssBuilder("btn").AddClass(variant switch
        {
            ButtonVariant.Solid => $"btn-{nombre}",
            ButtonVariant.Outline => $"btn-outline-{nombre}",
            ButtonVariant.Subtle => $"btn-subtle-{nombre}",
            ButtonVariant.Neutral => ButtonNeutralVariant(color),
            ButtonVariant.Link => $"btn-link {TextColor(color)}",
            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
        });
        return clases.AddClass(size.ToCssName() is { } s ? $"btn-{s}" : null).Build()!;
    }

    /// <summary>
    /// Class of the <see cref="ButtonVariant.Neutral"/> variant. Bootstrap does not have it: it degrades to
    /// <c>btn-outline-*</c>. A theme may override it with its own neutral variant.
    /// </summary>
    protected virtual string ButtonNeutralVariant(Color color) => $"btn-outline-{color.ToCssName()}";

    /// <inheritdoc />
    public virtual string ButtonPill() => "rounded-pill";

    /// <inheritdoc />
    public virtual string ButtonBlock() => "w-100";

    /// <inheritdoc />
    public virtual string ButtonIcon(bool end = false) => end ? "ms-1" : "me-1";

    /// <inheritdoc />
    public virtual string ButtonGroup(Size size = Size.Medium, bool vertical = false) =>
        new CssBuilder(vertical ? "btn-group-vertical" : "btn-group")
            .AddClass(size.ToCssName() is { } s ? $"btn-group-{s}" : null)
            .Build()!;

    /// <inheritdoc />
    public virtual string ButtonToolbar() => "btn-toolbar";

    /// <inheritdoc />
    public virtual string CloseButton() => "btn-close";

    /// <inheritdoc />
    public virtual string Badge(BadgeVariant variant, Color color, bool pill = false)
    {
        var nombre = color.ToCssName();
        return new CssBuilder("badge")
            .AddClass(variant switch
            {
                BadgeVariant.Solid => $"text-bg-{nombre}",
                BadgeVariant.Subtle => $"bg-{nombre}-subtle text-{nombre}-emphasis",
                BadgeVariant.Soft => BadgeSoftClass(color),
                _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
            })
            .AddClass("rounded-pill", pill)
            .Build()!;
    }

    /// <summary>
    /// Classes of <see cref="BadgeVariant.Soft"/>: <c>p4b-badge-soft p4b-badge-soft-*</c>, covered by the compatibility sheet
    /// of the Bootstrap theme. Each theme may override them with its own.
    /// </summary>
    protected virtual string BadgeSoftClass(Color color) => $"p4b-badge-soft p4b-badge-soft-{color.ToCssName()}";

    /// <inheritdoc />
    public virtual string BadgeLabel() => "badge-label";

    /// <inheritdoc />
    public virtual string BadgeIcon() => "ms-1";

    /// <inheritdoc />
    public virtual string Alert(AlertVariant variant, Color color, bool dismissible = false) =>
        new CssBuilder("alert")
            .AddClass(AlertVariantClass(variant, color))
            .AddClass("alert-dismissible", dismissible)
            .Build()!;

    /// <summary>
    /// Classes of an alert variant. In Bootstrap <c>alert-*</c> is already soft, so
    /// <see cref="AlertVariant.Subtle"/> → <c>alert-*</c>; <see cref="AlertVariant.Solid"/> → <c>alert-* text-bg-*</c>
    /// (solid fill with contrasting text); <see cref="AlertVariant.Outline"/> → <c>alert-outline-*</c> and
    /// <see cref="AlertVariant.Neutral"/> → <c>p4b-alert-neutral-*</c>, Ph4Blazor extensions covered by
    /// <c>ph4blazor-compat.css</c>.
    /// </summary>
    protected virtual string AlertVariantClass(AlertVariant variant, Color color)
    {
        var nombre = color.ToCssName();
        return variant switch
        {
            AlertVariant.Subtle => $"alert-{nombre}",
            AlertVariant.Solid => $"alert-{nombre} text-bg-{nombre}",
            AlertVariant.Outline => $"alert-outline-{nombre}",
            AlertVariant.Neutral => $"p4b-alert-neutral-{nombre}",
            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
        };
    }

    /// <inheritdoc />
    public virtual string AlertWithIcon() => "d-flex align-items-center";

    /// <inheritdoc />
    /// <remarks><c>fs-3</c> (1.75rem) in Bootstrap: the card title size that the Phoenix theme uses with its own scale.</remarks>
    public virtual string AlertIcon() => "fs-3 me-3 flex-shrink-0";

    /// <inheritdoc />
    public virtual string AlertBody() => "flex-grow-1";

    /// <inheritdoc />
    public virtual string AlertHeading() => "alert-heading";

    /// <inheritdoc />
    public virtual string Spinner(SpinnerType type, Color? color = null, Size size = Size.Medium)
    {
        var nombre = $"spinner-{type.ToCssName()}";
        return new CssBuilder(nombre)
            .AddClass($"{nombre}-sm", size == Size.Small)
            .AddClass(color is { } c ? TextColor(c) : null)
            .Build()!;
    }

    /// <inheritdoc />
    public virtual string Progress() => "progress";

    /// <inheritdoc />
    public virtual string ProgressStacked() => "progress-stacked";

    /// <inheritdoc />
    public virtual string ProgressBar(Color? color = null, bool striped = false, bool animated = false) =>
        new CssBuilder("progress-bar")
            .AddClass(color is { } c ? BackgroundColor(c) : null)
            .AddClass("progress-bar-striped", striped || animated)
            .AddClass("progress-bar-animated", animated)
            .Build()!;

    /// <inheritdoc />
    public virtual string Placeholder(int? columns = null, Color? color = null, PlaceholderSize size = PlaceholderSize.Medium)
    {
        if (columns is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), columns, "El ancho en columnas va de 1 a 12.");
        }

        return new CssBuilder("placeholder")
            .AddClass(columns is { } n ? $"col-{n}" : null)
            .AddClass(color is { } c ? BackgroundColor(c) : null)
            .AddClass(size.ToCssName() is { } s ? $"placeholder-{s}" : null)
            .Build()!;
    }

    /// <inheritdoc />
    public virtual string PlaceholderGroup(PlaceholderAnimation animation) => $"placeholder-{animation.ToCssName()}";

    /// <inheritdoc />
    public virtual string VisuallyHidden() => "visually-hidden";

    /// <inheritdoc />
    public virtual string TextColor(Color color) => $"text-{color.ToCssName()}";

    /// <inheritdoc />
    public virtual string BackgroundColor(Color color) => $"bg-{color.ToCssName()}";

    /// <inheritdoc />
    public virtual string FormCheck(bool inline = false) =>
        new CssBuilder("form-check").AddClass("form-check-inline", inline).Build()!;

    /// <inheritdoc />
    public virtual string FormCheckInput() => "form-check-input";

    /// <inheritdoc />
    public virtual string FormCheckLabel() => "form-check-label";

    /// <inheritdoc />
    public virtual string ThemeToggle() => "theme-control-toggle";

    /// <inheritdoc />
    public virtual string ThemeToggleButton() => "theme-control-toggle-label border-0";

    // ---------------------------------------------------------------------------------------------------
    // Content components (M2, issue #13).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Card(Color? background = null, Color? border = null) =>
        new CssBuilder("card")
            .AddClass(() => background!.Value.IsThemeColor()
                ? $"text-bg-{background.Value.ToCssName()}"
                : BackgroundColor(background.Value), background.HasValue)
            .AddClass(() => $"border-{border!.Value.ToCssName()}", border.HasValue)
            .Build()!;

    /// <inheritdoc />
    public virtual string CardHeader() => "card-header";

    /// <inheritdoc />
    public virtual string CardBody() => "card-body";

    /// <inheritdoc />
    public virtual string CardFooter() => "card-footer";

    /// <inheritdoc />
    public virtual string CardTitle(Color? cardBackground = null) =>
        new CssBuilder("card-title").AddClass("text-reset", cardBackground.HasValue).Build()!;

    /// <inheritdoc />
    public virtual string CardText() => "card-text";

    /// <inheritdoc />
    public virtual string CardImage(CardImagePosition position) => position switch
    {
        CardImagePosition.Top => "card-img-top",
        CardImagePosition.Bottom => "card-img-bottom",
        CardImagePosition.Overlay => "card-img",
        _ => throw new ArgumentOutOfRangeException(nameof(position), position, null),
    };

    /// <inheritdoc />
    public virtual string CardImageOverlay() => "card-img-overlay";

    /// <inheritdoc />
    public virtual string CardGroup() => "card-group";

    /// <inheritdoc />
    public virtual string ListGroup(bool flush = false, bool numbered = false, Breakpoint? horizontal = null) =>
        new CssBuilder("list-group")
            .AddClass("list-group-flush", flush)
            .AddClass("list-group-numbered", numbered)
            .AddClass(() => "list-group-horizontal" + horizontal!.Value.ToInfix(), horizontal.HasValue)
            .Build()!;

    /// <inheritdoc />
    public virtual string ListGroupItem(Color? color = null, bool action = false, bool active = false, bool disabled = false) =>
        new CssBuilder("list-group-item")
            .AddClass("list-group-item-action", action)
            .AddClass(() => $"list-group-item-{color!.Value.ToCssName()}", color.HasValue)
            .AddClass("active", active)
            .AddClass("disabled", disabled)
            .Build()!;

    /// <inheritdoc />
    public virtual string Breadcrumb() => "breadcrumb";

    /// <inheritdoc />
    public virtual string BreadcrumbItem(bool active = false) =>
        new CssBuilder("breadcrumb-item").AddClass("active", active).Build()!;

    /// <inheritdoc />
    public virtual string BreadcrumbDividerProperty() => "--bs-breadcrumb-divider";

    /// <inheritdoc />
    public virtual string Pagination(Size size = Size.Medium, Alignment alignment = Alignment.Start) =>
        new CssBuilder("pagination")
            .AddClass(size.ToCssName() is { } s ? $"pagination-{s}" : null)
            .AddClass(alignment switch
            {
                Alignment.Start => null,
                Alignment.Center => "justify-content-center",
                Alignment.End => "justify-content-end",
                _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, null),
            })
            .Build()!;

    /// <inheritdoc />
    public virtual string PageItem(bool active = false, bool disabled = false) =>
        new CssBuilder("page-item").AddClass("active", active).AddClass("disabled", disabled).Build()!;

    /// <inheritdoc />
    public virtual string PageLink() => "page-link";

    /// <inheritdoc />
    /// <remarks>Avatar classes are covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string Avatar(AvatarSize size, AvatarStatus status = AvatarStatus.None, bool bordered = false) =>
        new CssBuilder("avatar")
            .AddClass($"avatar-{size.ToCssName()}")
            .AddClass(status.ToCssName() is { } estado ? $"status-{estado}" : null)
            .AddClass("avatar-bordered", bordered)
            .Build()!;

    /// <inheritdoc />
    public virtual string AvatarImage(AvatarShape shape) => $"rounded-{shape.ToCssName()}";

    /// <inheritdoc />
    public virtual string AvatarName(AvatarShape shape) => $"avatar-name {AvatarImage(shape)}";

    /// <inheritdoc />
    public virtual string AvatarEmoji(AvatarShape shape) => $"avatar-emoji {AvatarImage(shape)}";

    /// <inheritdoc />
    public virtual string AvatarGroup(bool dense = false) =>
        new CssBuilder("avatar-group").AddClass("avatar-group-dense", dense).Build()!;

    /// <inheritdoc />
    /// <remarks>The <c>icon-indicator*</c> classes are covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string Indicator(Color color, bool small = false) =>
        new CssBuilder("icon-indicator")
            .AddClass($"icon-indicator-{color.ToCssName()}")
            .AddClass("icon-indicator-sm", small)
            .Build()!;

    /// <inheritdoc />
    public virtual string IndicatorNumber() => "icon-indicator-number";

    // ---------------------------------------------------------------------------------------------------
    // Collapse, Accordion and Nav/Tabs (#14).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Collapse(bool horizontal = false) =>
        new CssBuilder("collapse").AddClass("collapse-horizontal", horizontal).Build()!;

    /// <inheritdoc />
    public virtual string Collapsing(bool horizontal = false) =>
        new CssBuilder("collapsing").AddClass("collapse-horizontal", horizontal).Build()!;

    /// <inheritdoc />
    /// <remarks>
    /// Bootstrap's default icon is already an arrow: <see cref="AccordionIcon.Arrow"/> adds no class (see
    /// <see cref="AccordionIconClass"/>).
    /// </remarks>
    public virtual string Accordion(bool flush = false, AccordionIcon icon = AccordionIcon.Default) =>
        new CssBuilder("accordion")
            .AddClass("accordion-flush", flush)
            .AddClass(AccordionIconClass(icon))
            .Build()!;

    /// <summary>
    /// Class of the accordion icon. In Bootstrap the default icon is an arrow, so there is none; a theme
    /// whose default icon is another one (for example "+") may override it with <c>accordion-button-arrow-icon</c>.
    /// </summary>
    protected virtual string? AccordionIconClass(AccordionIcon icon) => icon switch
    {
        AccordionIcon.Default or AccordionIcon.Arrow => null,
        _ => throw new ArgumentOutOfRangeException(nameof(icon), icon, null),
    };

    /// <inheritdoc />
    public virtual string AccordionItem() => "accordion-item";

    /// <inheritdoc />
    public virtual string AccordionHeader() => "accordion-header";

    /// <inheritdoc />
    public virtual string AccordionSummary() => new CssBuilder(AccordionHeader()).AddClass("p4b-accordion-summary").Build()!;

    /// <inheritdoc />
    public virtual string AccordionButton(bool collapsed) =>
        new CssBuilder("accordion-button").AddClass("collapsed", collapsed).Build()!;

    /// <inheritdoc />
    public virtual string AccordionCollapse() => "accordion-collapse";

    /// <inheritdoc />
    public virtual string AccordionBody() => "accordion-body";

    /// <summary>
    /// Class of <see cref="NavVariant.Segmented"/>: <c>p4b-nav-segmented</c>, covered by the compatibility sheet of the
    /// Bootstrap theme. Each theme may override it with its own.
    /// </summary>
    protected virtual string NavSegmentedClass() => "p4b-nav-segmented";

    /// <inheritdoc />
    /// <remarks><c>p4b-nav-segmented</c> is covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string Nav(NavVariant variant = NavVariant.Default, bool vertical = false, NavFill fill = NavFill.None) =>
        new CssBuilder("nav")
            .AddClass(variant switch
            {
                NavVariant.Default => null,
                NavVariant.Tabs => "nav-tabs",
                NavVariant.Pills => "nav-pills",
                NavVariant.Underline => "nav-underline",
                NavVariant.Segmented => NavSegmentedClass(),
                _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
            })
            .AddClass("flex-column", vertical)
            .AddClass(fill switch
            {
                NavFill.None => null,
                NavFill.Fill => "nav-fill",
                NavFill.Justified => "nav-justified",
                _ => throw new ArgumentOutOfRangeException(nameof(fill), fill, null),
            })
            .Build()!;

    /// <inheritdoc />
    public virtual string NavItem() => "nav-item";

    /// <inheritdoc />
    public virtual string NavLink(bool active = false, bool disabled = false) =>
        new CssBuilder("nav-link").AddClass("active", active).AddClass("disabled", disabled).Build()!;

    /// <inheritdoc />
    public virtual string TabContent() => "tab-content";

    /// <inheritdoc />
    public virtual string TabPane() => "tab-pane";

    /// <inheritdoc />
    public virtual string TabsVertical() => "d-flex align-items-start";

    /// <inheritdoc />
    public virtual string TabsVerticalNav() => "me-3";

    // ---------------------------------------------------------------------------------------------------
    // Dropdown (#15): dropdown menus.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Dropdown(Placement direction = Placement.Bottom, bool group = false)
    {
        var direccion = direction switch
        {
            Placement.Bottom => group ? null : "dropdown",
            Placement.Top => "dropup",
            Placement.Start => "dropstart",
            Placement.End => "dropend",
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
        };
        return new CssBuilder(group ? "btn-group" : null).AddClass(direccion).Build()!;
    }

    /// <inheritdoc />
    /// <remarks><c>dropdown-caret-none</c> is covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string DropdownToggle(bool split = false, bool caret = true) =>
        new CssBuilder("dropdown-toggle")
            .AddClass("dropdown-toggle-split", split)
            .AddClass("dropdown-caret-none", !caret)
            .Build()!;

    /// <inheritdoc />
    public virtual string DropdownMenu(
        Alignment alignment = Alignment.Start,
        Alignment? responsiveAlignment = null,
        Breakpoint responsiveBreakpoint = Breakpoint.Large) =>
        new CssBuilder("dropdown-menu")
            // Start is the default alignment: the class is only needed to override a responsive one.
            .AddClass("dropdown-menu-end", AlignmentName(alignment) == "end")
            .AddClass(() => $"dropdown-menu{responsiveBreakpoint.ToInfix()}-{AlignmentName(responsiveAlignment!.Value)}",
                responsiveAlignment.HasValue)
            .Build()!;

    private static string AlignmentName(Alignment alignment) => alignment switch
    {
        Alignment.Start => "start",
        Alignment.End => "end",
        _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, null),
    };

    /// <inheritdoc />
    public virtual string DropdownPositionProperty() => "--bs-position";

    /// <inheritdoc />
    public virtual string DropdownItem(bool active = false, bool disabled = false) =>
        new CssBuilder("dropdown-item").AddClass("active", active).AddClass("disabled", disabled).Build()!;

    /// <inheritdoc />
    public virtual string DropdownItemText() => "dropdown-item-text";

    /// <inheritdoc />
    public virtual string DropdownHeader() => "dropdown-header";

    /// <inheritdoc />
    public virtual string DropdownDivider() => "dropdown-divider";

    /// <inheritdoc />
    /// <remarks>Bootstrap 5.3's: 576, 768, 992, 1200 and 1400 px.</remarks>
    public virtual int BreakpointMinWidth(Breakpoint breakpoint) => breakpoint switch
    {
        Breakpoint.ExtraSmall => 0,
        Breakpoint.Small => 576,
        Breakpoint.Medium => 768,
        Breakpoint.Large => 992,
        Breakpoint.ExtraLarge => 1200,
        Breakpoint.ExtraLarge2 => 1400,
        _ => throw new ArgumentOutOfRangeException(nameof(breakpoint), breakpoint, null),
    };

    // ---------------------------------------------------------------------------------------------------
    // Tooltip and Popover (#16).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string TooltipTrigger() => "d-inline-block";

    /// <inheritdoc />
    /// <remarks><c>tooltip-light</c> is covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string Tooltip(bool light = false) =>
        new CssBuilder("tooltip bs-tooltip-auto").AddClass("tooltip-light", light).Build()!;

    /// <inheritdoc />
    public virtual string TooltipArrow() => "tooltip-arrow";

    /// <inheritdoc />
    public virtual string TooltipInner() => "tooltip-inner";

    /// <inheritdoc />
    public virtual string Popover() => "popover bs-popover-auto";

    /// <inheritdoc />
    public virtual string PopoverArrow() => "popover-arrow";

    /// <inheritdoc />
    public virtual string PopoverHeader() => "popover-header";

    /// <inheritdoc />
    public virtual string PopoverBody() => "popover-body";

    /// <inheritdoc />
    public virtual string TooltipPlacementAttribute() => "data-popper-placement";

    // ---------------------------------------------------------------------------------------------------
    // Modal, Offcanvas and Toast (#17): overlays.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Modal() => "modal";

    /// <inheritdoc />
    public virtual string ModalDialog(
        ModalSize size = ModalSize.Medium,
        bool centered = false,
        bool scrollable = false,
        ModalFullscreen fullscreen = ModalFullscreen.None) =>
        new CssBuilder("modal-dialog")
            .AddClass(size switch
            {
                ModalSize.Medium => null,
                ModalSize.Small => "modal-sm",
                ModalSize.Large => "modal-lg",
                ModalSize.ExtraLarge => "modal-xl",
                _ => throw new ArgumentOutOfRangeException(nameof(size), size, null),
            })
            .AddClass("modal-dialog-centered", centered)
            .AddClass("modal-dialog-scrollable", scrollable)
            .AddClass(fullscreen switch
            {
                ModalFullscreen.None => null,
                ModalFullscreen.Always => "modal-fullscreen",
                ModalFullscreen.SmallDown => "modal-fullscreen-sm-down",
                ModalFullscreen.MediumDown => "modal-fullscreen-md-down",
                ModalFullscreen.LargeDown => "modal-fullscreen-lg-down",
                ModalFullscreen.ExtraLargeDown => "modal-fullscreen-xl-down",
                ModalFullscreen.ExtraLarge2Down => "modal-fullscreen-xxl-down",
                _ => throw new ArgumentOutOfRangeException(nameof(fullscreen), fullscreen, null),
            })
            .Build()!;

    /// <inheritdoc />
    public virtual string ModalContent() => "modal-content";

    /// <inheritdoc />
    public virtual string ModalHeader() => "modal-header";

    /// <inheritdoc />
    public virtual string ModalTitle() => "modal-title";

    /// <inheritdoc />
    public virtual string ModalBody() => "modal-body";

    /// <inheritdoc />
    public virtual string ModalFooter() => "modal-footer";

    /// <inheritdoc />
    public virtual string ModalCloseButton() => string.Empty;

    /// <inheritdoc />
    public virtual string ModalBackdrop() => "modal-backdrop";

    /// <inheritdoc />
    public virtual string Offcanvas(Placement placement = Placement.Start, Breakpoint responsive = Breakpoint.ExtraSmall) =>
        $"offcanvas{responsive.ToInfix()} offcanvas-{placement.ToCssName()}";

    /// <inheritdoc />
    public virtual string OffcanvasHeader() => "offcanvas-header";

    /// <inheritdoc />
    public virtual string OffcanvasTitle() => "offcanvas-title";

    /// <inheritdoc />
    public virtual string OffcanvasBody() => "offcanvas-body";

    /// <inheritdoc />
    public virtual string OffcanvasBackdrop() => "offcanvas-backdrop";

    /// <inheritdoc />
    /// <remarks>The <c>p4b-offcanvas*</c> classes are covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string ContainedOffcanvas(Placement placement = Placement.Start, bool @fixed = false) =>
        new CssBuilder("p4b-offcanvas")
            .AddClass($"p4b-offcanvas-{placement.ToCssName()}")
            .AddClass("p4b-offcanvas-fixed", @fixed)
            .Build()!;

    /// <inheritdoc />
    public virtual string ContainedOffcanvasBackdrop(Breakpoint responsive = Breakpoint.ExtraSmall) =>
        new CssBuilder("p4b-offcanvas-backdrop")
            .AddClass(() => $"d{responsive.ToInfix()}-none", responsive != Breakpoint.ExtraSmall)
            .Build()!;

    /// <inheritdoc />
    public virtual string ContainedOffcanvasContainer() => "p4b-offcanvas-container";

    /// <inheritdoc />
    public virtual string Toast(Color? color = null) =>
        new CssBuilder("toast")
            .AddClass(() => color!.Value.IsThemeColor()
                ? $"text-bg-{color.Value.ToCssName()} border-0"
                : $"{BackgroundColor(color.Value)} border-0", color.HasValue)
            .Build()!;

    /// <inheritdoc />
    public virtual string ToastHeader() => "toast-header";

    /// <inheritdoc />
    public virtual string ToastTitle() => "me-auto";

    /// <inheritdoc />
    public virtual string ToastSubtitle() => "text-body-secondary";

    /// <inheritdoc />
    public virtual string ToastBody() => "toast-body";

    /// <inheritdoc />
    public virtual string ToastBodyRow() => "d-flex";

    /// <inheritdoc />
    public virtual string ToastCloseButton(bool header, Color? color = null) =>
        new CssBuilder().AddClass("btn-close-white", color is { } c && HasLightToastText(c))
            .AddClass("me-2 m-auto", !header)
            .Build() ?? string.Empty;

    /// <summary>
    /// Whether the text of a notification with the <paramref name="color"/> background is light (and the cross must be white). In
    /// Bootstrap 5.3, that of <c>text-bg-*</c> for <c>primary</c>, <c>secondary</c>, <c>success</c>, <c>danger</c> and
    /// <c>dark</c>.
    /// </summary>
    protected virtual bool HasLightToastText(Color color) =>
        color is Color.Primary or Color.Secondary or Color.Success or Color.Danger or Color.Dark or Color.Black;

    /// <inheritdoc />
    public virtual string ToastContainer(ToastPosition? position = null, bool @fixed = true)
    {
        var clases = new CssBuilder("toast-container");
        if (position is not { } p)
        {
            return clases.Build()!;
        }

        return clases
            .AddClass(@fixed ? "position-fixed" : "position-absolute")
            .AddClass(p switch
            {
                ToastPosition.TopStart => "top-0 start-0",
                ToastPosition.TopCenter => "top-0 start-50 translate-middle-x",
                ToastPosition.TopEnd => "top-0 end-0",
                ToastPosition.MiddleStart => "top-50 start-0 translate-middle-y",
                ToastPosition.MiddleCenter => "top-50 start-50 translate-middle",
                ToastPosition.MiddleEnd => "top-50 end-0 translate-middle-y",
                ToastPosition.BottomStart => "bottom-0 start-0",
                ToastPosition.BottomCenter => "bottom-0 start-50 translate-middle-x",
                ToastPosition.BottomEnd => "bottom-0 end-0",
                _ => throw new ArgumentOutOfRangeException(nameof(position), position, null),
            })
            .AddClass("p-3")
            .Build()!;
    }

    // ---------------------------------------------------------------------------------------------------
    // Carousel, Scrollspy and Lightbox (#18).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    /// <remarks><c>theme-slider</c> (<see cref="CarouselVariant.Styled"/>) is covered by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string Carousel(bool slide = true, bool fade = false, bool dark = false, CarouselVariant variant = CarouselVariant.Default) =>
        new CssBuilder("carousel")
            .AddClass("slide", slide)
            .AddClass("carousel-fade", fade)
            .AddClass("carousel-dark", dark)
            .AddClass(variant switch
            {
                CarouselVariant.Default => null,
                CarouselVariant.Styled => "theme-slider",
                _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
            })
            .Build()!;

    /// <inheritdoc />
    public virtual string CarouselIndicators() => "carousel-indicators";

    /// <inheritdoc />
    public virtual string CarouselInner() => "carousel-inner";

    /// <inheritdoc />
    public virtual string CarouselItem() => "carousel-item";

    /// <inheritdoc />
    public virtual string CarouselCaption() => "carousel-caption";

    /// <inheritdoc />
    public virtual string CarouselControl(CarouselDirection direction) => $"carousel-control-{DirectionName(direction)}";

    /// <inheritdoc />
    public virtual string CarouselControlIcon(CarouselDirection direction) => $"carousel-control-{DirectionName(direction)}-icon";

    /// <inheritdoc />
    /// <remarks>It is defined by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string CarouselPauseButton() => "p4b-carousel-pause";

    /// <inheritdoc />
    public virtual string LightboxThumbnail() => "img-fluid rounded";

    /// <inheritdoc />
    public virtual string LightboxContent() => "bg-black";

    /// <inheritdoc />
    public virtual string LightboxHeader() => "border-0 text-white";

    /// <inheritdoc />
    public virtual string LightboxBody() => "d-flex flex-column justify-content-center";

    /// <inheritdoc />
    /// <remarks><c>p4b-lightbox-media</c> is defined by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string LightboxMedia() => "d-block mx-auto mw-100 p4b-lightbox-media";

    /// <inheritdoc />
    public virtual string LightboxCaption() => "text-white text-center mt-2 mb-0";

    /// <inheritdoc />
    /// <remarks>The layout of <c>main</c>, <c>content</c> and <c>footer</c> is defined by <c>ph4blazor-compat.css</c> in the Bootstrap theme.</remarks>
    public virtual string LayoutMain() => "main";

    /// <inheritdoc />
    public virtual string LayoutContent() => "content";

    /// <inheritdoc />
    public virtual string Footer() => "footer position-absolute";

    /// <inheritdoc />
    public virtual string FooterRow() => "row g-0 justify-content-between align-items-center h-100";

    /// <inheritdoc />
    public virtual string FooterColumn() => "col-12 col-sm-auto text-center";

    /// <inheritdoc />
    public virtual string FooterText(bool end = false) => end ? "mb-0 text-body-tertiary" : "mb-0 mt-2 mt-sm-0 text-body";

    /// <inheritdoc />
    public virtual string PageHeader() => "mb-5";

    /// <inheritdoc />
    public virtual string PageHeaderBreadcrumb() => "mb-3";

    /// <inheritdoc />
    public virtual string PageHeaderRow() => "row g-3 justify-content-between align-items-end";

    /// <inheritdoc />
    public virtual string PageHeaderTitle(bool hasSubtitle) => hasSubtitle ? "text-bold text-body-emphasis mb-2" : "text-bold text-body-emphasis mb-0";

    /// <inheritdoc />
    public virtual string PageHeaderSubtitle() => "text-body-tertiary mb-0";

    /// <inheritdoc />
    public virtual string PageHeaderActions() => "col-auto d-flex flex-wrap gap-2";

    /// <inheritdoc />
    public virtual string NavbarVertical(Breakpoint breakpoint = Breakpoint.Large) => $"navbar navbar-vertical navbar-expand{breakpoint.ToInfix()}";

    /// <inheritdoc />
    public virtual string NavbarVerticalCollapse() => "collapse navbar-collapse";

    /// <inheritdoc />
    public virtual string NavbarVerticalContent() => "navbar-vertical-content";

    /// <inheritdoc />
    public virtual string NavbarVerticalNav() => "navbar-nav flex-column";

    /// <inheritdoc />
    public virtual string NavbarVerticalLabel() => "navbar-vertical-label";

    /// <inheritdoc />
    public virtual string NavbarVerticalLine() => "navbar-vertical-line";

    /// <inheritdoc />
    public virtual string NavbarVerticalItemWrapper() => "nav-item-wrapper";

    /// <inheritdoc />
    public virtual string NavbarVerticalLink(int depth, bool group, bool active = false, bool disabled = false) => new CssBuilder("nav-link").AddClass("dropdown-indicator text-start", group).AddClass("label-1", depth == 0).AddClass("active", active).AddClass("nav-link-disable", disabled).Build()!;

    /// <inheritdoc />
    public virtual string NavbarVerticalLinkContent() => "d-flex align-items-center";

    /// <inheritdoc />
    public virtual string NavbarVerticalIndicatorWrapper() => "dropdown-indicator-icon-wrapper";

    /// <inheritdoc />
    public virtual string NavbarVerticalIndicator() => "dropdown-indicator-icon";

    /// <inheritdoc />
    public virtual string NavbarVerticalLinkIcon() => "nav-link-icon";

    /// <inheritdoc />
    public virtual string NavbarVerticalLinkText() => "nav-link-text";

    /// <inheritdoc />
    public virtual string NavbarVerticalLinkTextWrapper() => "nav-link-text-wrapper";

    /// <inheritdoc />
    public virtual string NavbarVerticalBadge(Color color, bool topLevel) => new CssBuilder(Badge(BadgeVariant.Soft, color)).AddClass("ms-2").AddClass("nav-link-badge", topLevel).Build()!;

    /// <inheritdoc />
    public virtual string NavbarVerticalParentWrapper(int depth) => depth == 0 ? "parent-wrapper label-1" : "parent-wrapper";

    /// <inheritdoc />
    public virtual string NavbarVerticalSubnav() => "nav collapse parent";

    /// <inheritdoc />
    public virtual string NavbarVerticalCollapsedTitle() => "collapsed-nav-item-title d-none";

    /// <inheritdoc />
    public virtual string NavbarVerticalFooter() => "navbar-vertical-footer";

    /// <inheritdoc />
    public virtual string NavbarVerticalToggle() => "btn navbar-vertical-toggle border-0 fw-semibold w-100 white-space-nowrap d-flex align-items-center";

    /// <inheritdoc />
    public virtual string NavbarVerticalToggleText() => "navbar-vertical-footer-text ms-2";

    /// <inheritdoc />
    public virtual string NavbarToggler() => "btn navbar-toggler navbar-toggler-humburger-icon hover-bg-transparent";

    /// <inheritdoc />
    public virtual string NavbarToggleIcon() => "navbar-toggle-icon";

    /// <inheritdoc />
    public virtual string NavbarToggleLine() => "toggle-line";

    /// <inheritdoc />
    public virtual string NavbarTop(NavbarPosition position, bool slim = false, Breakpoint breakpoint = Breakpoint.Large) =>
        new CssBuilder("navbar navbar-top fixed-top")
            .AddClass(position == NavbarPosition.Vertical ? "navbar-expand" : "navbar-expand" + breakpoint.ToInfix())
            .AddClass("navbar-slim", slim)
            .AddClass("justify-content-between", slim && position is NavbarPosition.Horizontal or NavbarPosition.Combo)
            .Build()!;

    /// <inheritdoc />
    public virtual string NavbarTopBar() =>
        "collapse navbar-collapse justify-content-between";

    /// <inheritdoc />
    public virtual string NavbarLogo() =>
        "navbar-logo";

    /// <inheritdoc />
    public virtual string NavbarBrand(bool slim = false) =>
        slim ? "navbar-brand" : "navbar-brand me-1 me-sm-3";

    /// <inheritdoc />
    public virtual string NavbarTopSearch() =>
        "d-none d-lg-block";

    /// <inheritdoc />
    public virtual string NavbarTopCollapse(bool dual = false) =>
        dual ? "collapse navbar-collapse navbar-top-collapse justify-content-center" : "collapse navbar-collapse navbar-top-collapse order-1 order-lg-0 justify-content-center";

    /// <inheritdoc />
    public virtual string NavbarDualContainer() =>
        "w-100";

    /// <inheritdoc />
    public virtual string NavbarDualFirstLayer() =>
        "d-flex flex-between-center dual-nav-first-layer";

    /// <inheritdoc />
    public virtual string NavbarScrollShadow() =>
        "navbar-shadow";

    /// <inheritdoc />
    public virtual string NavbarSoftOnScroll() =>
        "navbar-soft";

    /// <inheritdoc />
    public virtual string NavbarTopNav() =>
        "navbar-nav navbar-nav-top";

    /// <inheritdoc />
    public virtual string NavbarTopNavItem(bool dropdown) =>
        dropdown ? "nav-item dropdown" : "nav-item";

    /// <inheritdoc />
    public virtual string NavbarTopNavLink(bool toggle, bool active = false, bool disabled = false) =>
        new CssBuilder("nav-link lh-1").AddClass("dropdown-toggle", toggle).AddClass("active", active).AddClass("disabled", disabled).Build()!;

    /// <inheritdoc />
    public virtual string NavbarTopNavIcon() =>
        "fs-8 me-2";

    /// <inheritdoc />
    public virtual string NavbarTopDropdownMenu(bool caret = true) =>
        caret ? "dropdown-menu navbar-dropdown-caret" : "dropdown-menu";

    /// <inheritdoc />
    public virtual string NavbarTopSubmenu(bool inside = false) =>
        inside ? "dropdown dropdown-inside" : "dropdown";

    /// <inheritdoc />
    public virtual string NavbarTopDropdownItem(bool toggle, bool active = false, bool disabled = false) =>
        new CssBuilder("dropdown-item").AddClass("dropdown-toggle", toggle).AddClass("active", active).AddClass("disabled", disabled).Build()!;

    /// <inheritdoc />
    public virtual string NavbarTopDropdownItemWrapper() =>
        "dropdown-item-wrapper";

    /// <inheritdoc />
    public virtual string NavbarTopDropdownIndicator() =>
        "dropdown-indicator-icon fs-8 lh-1";

    /// <inheritdoc />
    public virtual string NavbarTopDropdownItemIcon() =>
        "me-2";

    /// <inheritdoc />
    public virtual string NavbarTopBadge(Color color) =>
        new CssBuilder(Badge(BadgeVariant.Soft, color)).AddClass("ms-2").Build()!;

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenu() =>
        "dropdown-menu navbar-dropdown-caret dropdown-menu-card py-0";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuScroll() =>
        "border-0 scrollbar p4b-navbar-mega-menu-scroll";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuBody() =>
        "px-3 pt-4 pb-3 img-dropdown";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuRow() =>
        "row gx-4 gy-5";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuColumn() =>
        "col-12 col-sm-6 col-md-4";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuGroup(bool first = true) =>
        first ? "dropdown-item-group" : "dropdown-item-group mt-5";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuTitle() =>
        "dropdown-item-title";

    /// <inheritdoc />
    public virtual string NavbarTopMegaMenuLink(bool active = false, bool disabled = false) =>
        new CssBuilder("dropdown-link").AddClass("active", active).AddClass("disabled", disabled).Build()!;

    /// <inheritdoc />
    public virtual string NavbarComboMoveContainer(Breakpoint breakpoint = Breakpoint.Large) =>
        $"move-container d{breakpoint.ToInfix()}-none";

    /// <inheritdoc />
    public virtual string NavbarComboDivider() =>
        "navbar-vertical-divider";

    /// <inheritdoc />
    public virtual string NavbarComboLine() =>
        "navbar-vertical-hr";

    // ---------------------------------------------------------------------------------------------------
    // SplitPane (#70), keyboard shortcuts (#71) and prose (#73): p4b-* classes of the theme style sheets.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string SplitPane(Orientation orientation, Breakpoint? stackBelow = null) =>
        new CssBuilder("p4b-split-pane")
            .AddClass(orientation == Orientation.Vertical ? "p4b-split-pane-vertical" : "p4b-split-pane-horizontal")
            .AddClass(() => $"p4b-split-pane-stack-{stackBelow!.Value.ToCssName() ?? "xs"}", stackBelow.HasValue)
            .Build()!;

    /// <inheritdoc />
    public virtual string SplitPanePanel(bool collapsed = false) =>
        collapsed ? "p4b-split-pane-panel p4b-split-pane-panel-collapsed" : "p4b-split-pane-panel";

    /// <inheritdoc />
    public virtual string SplitPaneSeparator(bool interactive = true) =>
        interactive ? "p4b-split-pane-separator" : "p4b-split-pane-separator p4b-split-pane-separator-static";

    /// <inheritdoc />
    public virtual string HotkeyScope() =>
        "p4b-hotkey-scope";

    /// <inheritdoc />
    public virtual string KeyboardShortcut() =>
        "p4b-kbd";

    /// <inheritdoc />
    public virtual string KeyboardShortcutKey() =>
        "p4b-kbd-key";

    /// <inheritdoc />
    public virtual string KeyboardShortcutSeparator() =>
        "p4b-kbd-separator";

    /// <inheritdoc />
    public virtual string HotkeysHelpTable() =>
        "table table-sm align-middle mb-0";

    /// <inheritdoc />
    public virtual string HotkeysHelpGroup() =>
        "h6 text-body-tertiary mt-3 mb-2";

    /// <inheritdoc />
    public virtual string HotkeysHelpKeys() =>
        "text-nowrap text-end";

    /// <inheritdoc />
    public virtual string Prose(Size size = Size.Medium, bool fullWidth = false) =>
        new CssBuilder("p4b-prose")
            .AddClass("p4b-prose-sm", size == Size.Small)
            .AddClass("p4b-prose-lg", size == Size.Large)
            .AddClass("p4b-prose-full", fullWidth)
            .Build()!;

    // Authentication and error pages (#30). Ph4Blazor vocabulary (simple layouts, with card and split; pages
    // of authentication and error); the classes Bootstrap does not have (auth-card, bg-holder, flex-center,
    // divider-content-center, form-icon-*, verification-form, d-dark-none…) and the utilities of the extended scale
    // (mb-7, fs-9…) are defined by ph4blazor-compat.css in the Bootstrap theme.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string AuthContainer(AuthLayoutVariant variant) => variant switch
    {
        AuthLayoutVariant.Simple => "container",
        AuthLayoutVariant.Card => "container-fluid bg-body-tertiary dark__bg-gray-1200",
        AuthLayoutVariant.Split => "container-fluid px-0",
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
    };

    /// <inheritdoc />
    public virtual string AuthRow(AuthLayoutVariant variant) => variant switch
    {
        AuthLayoutVariant.Simple => "row flex-center min-vh-100 py-5",
        AuthLayoutVariant.Card => "row flex-center position-relative min-vh-100 g-0 py-5",
        AuthLayoutVariant.Split => "row vh-100 g-0",
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
    };

    /// <inheritdoc />
    public virtual string AuthColumn(AuthLayoutVariant variant, bool wide = false) => variant switch
    {
        AuthLayoutVariant.Simple => wide ? "col-sm-10 col-md-8 col-lg-5 col-xxl-4" : "col-sm-10 col-md-8 col-lg-5 col-xl-5 col-xxl-3",
        AuthLayoutVariant.Card => "col-11 col-sm-10 col-xl-8",
        AuthLayoutVariant.Split => "col-lg-6",
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
    };

    /// <inheritdoc />
    public virtual string AuthBackground(bool overlay = false) =>
        overlay ? "bg-holder bg-auth-card-overlay" : "bg-holder";

    /// <inheritdoc />
    public virtual string AuthCard() => "card border border-translucent auth-card";

    /// <inheritdoc />
    public virtual string AuthCardBody() => "card-body pe-md-0";

    /// <inheritdoc />
    public virtual string AuthCardRow() => "row align-items-center gx-0 gy-7";

    /// <inheritdoc />
    public virtual string AuthAside(AuthLayoutVariant variant) => variant == AuthLayoutVariant.Card
        ? "col-auto bg-body-highlight dark__bg-gray-1100 rounded-3 position-relative overflow-hidden auth-title-box"
        : "col-lg-6 position-relative d-none d-lg-block";

    /// <inheritdoc />
    public virtual string AuthAsideContent() =>
        "position-relative px-4 px-lg-7 pt-7 pb-7 pb-sm-5 text-center text-md-start pb-lg-7";

    /// <inheritdoc />
    public virtual string AuthAsideFooter() => "position-relative z-n1 mb-6 d-none d-md-block text-center mt-md-15";

    /// <inheritdoc />
    public virtual string AuthFormColumn() => "col mx-auto";

    /// <inheritdoc />
    public virtual string AuthFormRow() => "row flex-center h-100 g-0 px-4 px-sm-0";

    /// <inheritdoc />
    public virtual string AuthFormBox(AuthLayoutVariant variant) => variant switch
    {
        AuthLayoutVariant.Simple => "",
        AuthLayoutVariant.Card => "auth-form-box",
        AuthLayoutVariant.Split => "col col-sm-6 col-lg-7 col-xl-6",
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
    };

    /// <inheritdoc />
    public virtual string AuthLogo() => "d-flex flex-center text-decoration-none mb-4";

    /// <inheritdoc />
    public virtual string AuthHeader() => "text-center mb-7";

    /// <inheritdoc />
    public virtual string AuthTitle() => "h3 text-body-highlight";

    /// <inheritdoc />
    public virtual string AuthSubtitle() => "text-body-tertiary";

    /// <inheritdoc />
    public virtual string AuthProviders() => "d-grid gap-3";

    /// <inheritdoc />
    public virtual string AuthDivider() => "position-relative";

    /// <inheritdoc />
    public virtual string AuthDividerLine() => "bg-body-secondary mt-5 mb-4";

    /// <inheritdoc />
    public virtual string AuthDividerText(bool card = false) =>
        card ? "divider-content-center bg-body-emphasis" : "divider-content-center";

    /// <inheritdoc />
    public virtual string AuthField() => "mb-3 text-start";

    /// <inheritdoc />
    public virtual string AuthFieldRow() => "row g-3 mb-3";

    /// <inheritdoc />
    public virtual string AuthFieldColumn() => "col-sm-6";

    /// <inheritdoc />
    public virtual string FormLabel() => "form-label";

    /// <inheritdoc />
    public virtual string FormControl(bool invalid = false) => invalid ? "form-control is-invalid" : "form-control";

    /// <inheritdoc />
    public virtual string FormFeedback() => "invalid-feedback d-block";

    /// <inheritdoc />
    public virtual string FormIconContainer() => "form-icon-container";

    /// <inheritdoc />
    public virtual string FormIconInput() => "form-icon-input";

    /// <inheritdoc />
    public virtual string FormIcon() => "text-body fs-9 form-icon";

    /// <inheritdoc />
    public virtual string PasswordField() => "position-relative";

    /// <inheritdoc />
    public virtual string PasswordInput() => "pe-6";

    /// <inheritdoc />
    public virtual string PasswordToggle() => "btn px-3 py-0 h-100 position-absolute top-0 end-0 fs-7 text-body-tertiary";

    /// <inheritdoc />
    public virtual string AuthOptions() => "row flex-between-center mb-7";

    /// <inheritdoc />
    public virtual string AuthOptionsItem() => "col-auto";

    /// <inheritdoc />
    public virtual string AuthLink(bool bold = false) => bold ? "fs-9 fw-bold" : "fs-9 fw-semibold";

    /// <inheritdoc />
    public virtual string AuthFooter() => "text-center";

    /// <inheritdoc />
    public virtual string AuthSubmit() =>
        new CssBuilder(Button(ButtonVariant.Solid, Color.Primary)).AddClass("w-100 mb-3").Build()!;

    /// <inheritdoc />
    public virtual string AuthInlineForm() => "d-flex align-items-center mb-5";

    /// <inheritdoc />
    public virtual string AuthInlineInput() => "flex-1";

    /// <inheritdoc />
    public virtual string AuthInlineSubmit() =>
        new CssBuilder(Button(ButtonVariant.Solid, Color.Primary)).AddClass("ms-2").Build()!;

    /// <inheritdoc />
    public virtual string TwoFactorForm() => "verification-form";

    /// <inheritdoc />
    public virtual string TwoFactorDigits() => "d-flex align-items-center gap-2 mb-3";

    /// <inheritdoc />
    public virtual string TwoFactorDigit(bool invalid = false) =>
        invalid ? "form-control px-2 text-center is-invalid" : "form-control px-2 text-center";

    /// <inheritdoc />
    public virtual string TwoFactorRemember() => "form-check text-start mb-4";

    /// <inheritdoc />
    public virtual string AuthGreeting() => "fw-normal";

    /// <inheritdoc />
    public virtual string AuthAvatar() => "mb-4";

    /// <inheritdoc />
    public virtual string AuthIllustration() => "mb-7";

    /// <inheritdoc />
    public virtual string ColorSchemeImage(bool dark) => dark ? "d-light-none" : "d-dark-none";

    /// <inheritdoc />
    public virtual string ErrorPage() => "px-3";

    /// <inheritdoc />
    public virtual string ErrorPageRow(bool fullHeight = true) =>
        fullHeight ? "row min-vh-100 flex-center p-5" : "row flex-center p-5";

    /// <inheritdoc />
    public virtual string ErrorPageColumn() => "col-12 col-xl-10 col-xxl-8";

    /// <inheritdoc />
    public virtual string ErrorPageContent() => "row justify-content-center align-items-center g-5";

    /// <inheritdoc />
    public virtual string ErrorPageIllustration() => "col-12 col-lg-6 text-center order-lg-1";

    /// <inheritdoc />
    public virtual string ErrorPageIllustrationImage(bool dark = false) =>
        dark ? $"img-fluid w-md-50 w-lg-100 {ColorSchemeImage(true)}" : $"img-fluid w-lg-100 {ColorSchemeImage(false)}";

    /// <inheritdoc />
    public virtual string ErrorPageBody() => "col-12 col-lg-6 text-center text-lg-start";

    /// <inheritdoc />
    public virtual string ErrorPageCodeImage(bool dark = false) => $"img-fluid mb-6 w-50 w-lg-75 {ColorSchemeImage(dark)}";

    /// <inheritdoc />
    public virtual string ErrorPageCode() => "display-1 fw-bolder text-primary mb-4";

    /// <inheritdoc />
    public virtual string ErrorPageTitle() => "h2 text-body-secondary fw-bolder mb-3";

    /// <inheritdoc />
    public virtual string ErrorPageMessage() => "text-body mb-5";

    /// <inheritdoc />
    public virtual string ErrorPageAction() => Button(ButtonVariant.Solid, Color.Primary, Size.Large);

    // Top bar widgets (#28). Ph4Blazor vocabulary; the classes Bootstrap does not have are covered by
    // ph4blazor-compat.css in the Bootstrap theme.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string NavbarIcons() =>
        "navbar-nav navbar-nav-icons flex-row";

    /// <inheritdoc />
    public virtual string NavbarIconsItem(bool dropdown = false) =>
        dropdown ? "nav-item dropdown" : "nav-item";

    /// <inheritdoc />
    public virtual string DropdownToggleButton(DropdownToggleAppearance appearance, ButtonVariant variant, Color color, Size size = Size.Medium) =>
        appearance switch
        {
            DropdownToggleAppearance.Button => Button(variant, color, size),
            DropdownToggleAppearance.NavLink => "nav-link",
            DropdownToggleAppearance.Bare => new CssBuilder("btn").AddClass(size.ToCssName() is { } s ? $"btn-{s}" : null).Build()!,
            _ => throw new ArgumentOutOfRangeException(nameof(appearance), appearance, null),
        };

    /// <inheritdoc />
    public virtual string NavbarUserToggle(bool slim = false) =>
        slim ? "lh-1 pe-0 text-nowrap" : "lh-1 pe-0";

    /// <inheritdoc />
    public virtual string NotificationDropdownMenu() =>
        "notification-dropdown-menu py-0 shadow border navbar-dropdown-caret";

    /// <inheritdoc />
    public virtual string UserDropdownMenu() =>
        "navbar-dropdown-caret py-0 dropdown-profile shadow border";

    /// <inheritdoc />
    public virtual string AppLauncherMenu() =>
        "navbar-dropdown-caret py-0 dropdown-nine-dots shadow border";

    /// <inheritdoc />
    public virtual string NavbarDropdownCard(bool emphasis = false) =>
        emphasis ? "card bg-body-emphasis position-relative border-0" : "card position-relative border-0";

    /// <inheritdoc />
    public virtual string NavbarDropdownScroll() =>
        "scrollbar p4b-dropdown-scroll";

    /// <inheritdoc />
    public virtual string NotificationHeader() =>
        "card-header p-2";

    /// <inheritdoc />
    public virtual string NotificationHeaderContent() =>
        "d-flex justify-content-between align-items-center";

    /// <inheritdoc />
    public virtual string NotificationTitle() =>
        "text-body-emphasis mb-0";

    /// <inheritdoc />
    public virtual string NotificationMarkAllButton() =>
        "btn btn-link p-0 fs-9 fw-normal";

    /// <inheritdoc />
    public virtual string NotificationBody() =>
        "card-body p-0";

    /// <inheritdoc />
    public virtual string NotificationItem(bool read, bool last = false) =>
        new CssBuilder("px-2 px-sm-3 py-3 notification-card position-relative")
            .AddClass(read ? "read" : "unread")
            .AddClass("border-bottom", !last)
            .Build()!;

    /// <inheritdoc />
    public virtual string NotificationItemContent() =>
        "d-flex align-items-center justify-content-between position-relative";

    /// <inheritdoc />
    public virtual string NotificationItemMain() =>
        "d-flex";

    /// <inheritdoc />
    public virtual string NotificationItemAvatar() =>
        "me-3";

    /// <inheritdoc />
    public virtual string NotificationItemText() =>
        "flex-1 me-sm-3";

    /// <inheritdoc />
    public virtual string NotificationItemTitle() =>
        "fs-9 text-body-emphasis";

    /// <inheritdoc />
    public virtual string NotificationItemMessage() =>
        "fs-9 text-body-highlight mb-2 mb-sm-3 fw-normal";

    /// <inheritdoc />
    public virtual string NotificationItemAgo() =>
        "ms-2 text-body-quaternary text-opacity-75 fw-bold fs-10";

    /// <inheritdoc />
    public virtual string NotificationItemTime() =>
        "text-body-secondary fs-9 mb-0";

    /// <inheritdoc />
    public virtual string NotificationItemActions() =>
        "notification-dropdown";

    /// <inheritdoc />
    public virtual string NotificationItemActionsToggle() =>
        "fs-10 transition-none";

    /// <inheritdoc />
    public virtual string NotificationFooter() =>
        "card-footer p-0 border-top border-translucent border-0";

    /// <inheritdoc />
    public virtual string NotificationFooterContent() =>
        "my-2 text-center fw-bold fs-10 text-body-tertiary text-opacity-75";

    /// <inheritdoc />
    public virtual string NotificationFooterLink() =>
        "fw-bolder";

    /// <inheritdoc />
    public virtual string NotificationEmpty() =>
        "px-3 py-4 text-center text-body-tertiary fs-9 mb-0";

    /// <inheritdoc />
    public virtual string UserDropdownHeader() =>
        "text-center pt-4 pb-3";

    /// <inheritdoc />
    public virtual string UserDropdownName() =>
        "mt-2 text-body-emphasis";

    /// <inheritdoc />
    public virtual string UserDropdownContent() =>
        "mb-3 mx-3";

    /// <inheritdoc />
    public virtual string UserDropdownLinks(bool footer = false) =>
        footer ? "nav d-flex flex-column my-3" : "nav d-flex flex-column mb-2 pb-1";

    /// <inheritdoc />
    public virtual string UserDropdownLink() =>
        "nav-link px-3 d-block";

    /// <inheritdoc />
    public virtual string UserDropdownLinkIcon() =>
        "me-2 text-body align-bottom";

    /// <inheritdoc />
    public virtual string UserDropdownFooter() =>
        "card-footer p-0 border-top border-translucent";

    /// <inheritdoc />
    public virtual string UserDropdownSignOut() =>
        "px-3";

    /// <inheritdoc />
    public virtual string UserDropdownSignOutButton() =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Secondary)).AddClass("d-flex align-items-center justify-content-center w-100").Build()!;

    /// <inheritdoc />
    public virtual string UserDropdownLegal() =>
        "my-2 text-center fw-bold fs-10 text-body-quaternary";

    /// <inheritdoc />
    public virtual string AppLauncherBody() =>
        "card-body pt-3 px-3 pb-0 overflow-auto scrollbar p4b-dropdown-scroll";

    /// <inheritdoc />
    public virtual string AppLauncherGrid() =>
        "row text-center align-items-center gx-0 gy-0";

    /// <inheritdoc />
    public virtual string AppLauncherColumn() =>
        "col-4";

    /// <inheritdoc />
    public virtual string AppLauncherItem() =>
        "d-block bg-body-secondary-hover p-2 rounded-3 text-center text-decoration-none mb-3";

    /// <inheritdoc />
    public virtual string AppLauncherItemTitle(bool media = true) =>
        media ? "mb-0 text-body-emphasis text-truncate fs-10 mt-1 pt-1" : "mb-0 text-body-emphasis text-truncate fs-10 mt-1";

    /// <inheritdoc />
    public virtual string SearchBox(bool navbar = false) =>
        navbar ? "search-box navbar-top-search-box" : "search-box";

    /// <inheritdoc />
    public virtual string SearchBoxForm() =>
        "position-relative";

    /// <inheritdoc />
    public virtual string SearchBoxInput(bool pill = true, Size size = Size.Medium) =>
        new CssBuilder("form-control search-input")
            .AddClass("rounded-pill", pill)
            .AddClass(size.ToCssName() is { } s ? $"form-control-{s}" : null)
            .Build()!;

    /// <inheritdoc />
    public virtual string SearchBoxIcon() =>
        "search-box-icon";

    /// <inheritdoc />
    public virtual string SearchBoxDismiss() =>
        "btn-close position-absolute end-0 top-50 translate-middle shadow-none";

    /// <inheritdoc />
    public virtual string SearchBoxMenu() =>
        "dropdown-menu border start-0 py-0 overflow-hidden w-100";

    /// <inheritdoc />
    public virtual string SearchBoxList() =>
        "list pb-3";

    /// <inheritdoc />
    public virtual string SearchBoxCount() =>
        "dropdown-header text-body-highlight fs-10 py-2";

    /// <inheritdoc />
    public virtual string SearchBoxGroupTitle() =>
        "dropdown-header text-body-highlight fs-9 border-bottom border-translucent py-2 lh-sm";

    /// <inheritdoc />
    public virtual string SearchBoxGroup() =>
        "py-2";

    /// <inheritdoc />
    public virtual string SearchBoxItem(bool active = false) =>
        active ? "dropdown-item active" : "dropdown-item";

    /// <inheritdoc />
    public virtual string SearchBoxDivider() =>
        "my-0";

    /// <inheritdoc />
    public virtual string SearchBoxStatus() =>
        "text-center fw-bold fs-7 py-3 mb-0";

    /// <inheritdoc />
    public virtual string ThemeToggleSlim() =>
        "theme-control-toggle-slim pe-2";

    /// <inheritdoc />
    public virtual string ThemeToggleSlimIcon() =>
        "d-none d-sm-flex align-items-center justify-content-center me-1";

    /// <inheritdoc />
    public virtual string ThemeToggleSlimText() =>
        "fs-9 fw-bold";

    // ---------------------------------------------------------------------------------------------------
    // Customization panel (#29).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string SettingsPanel() =>
        "settings-panel border-0";

    /// <inheritdoc />
    public virtual string SettingsPanelHeader() =>
        "align-items-start border-bottom flex-column border-translucent";

    /// <inheritdoc />
    public virtual string SettingsPanelHeaderTop() =>
        "pt-1 w-100 mb-4 d-flex justify-content-between align-items-start";

    /// <inheritdoc />
    public virtual string SettingsPanelTitle() =>
        "mb-2 me-2 lh-sm";

    /// <inheritdoc />
    public virtual string SettingsPanelTitleIcon() =>
        "me-2";

    /// <inheritdoc />
    public virtual string SettingsPanelSubtitle() =>
        "mb-0 fs-9";

    /// <inheritdoc />
    public virtual string SettingsPanelCloseButton() =>
        "btn p-1 fw-bolder";

    /// <inheritdoc />
    public virtual string SettingsPanelResetButton() =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Secondary)).AddClass("w-100").Build()!;

    /// <inheritdoc />
    public virtual string SettingsPanelResetIcon() =>
        "me-2";

    /// <inheritdoc />
    public virtual string SettingsPanelBody() =>
        "scrollbar px-card";

    /// <inheritdoc />
    public virtual string SettingsPanelItem(bool first = false) =>
        first ? "setting-panel-item mt-0" : "setting-panel-item";

    /// <inheritdoc />
    public virtual string SettingsPanelSwitchItem() =>
        "border border-translucent rounded-3 p-4 setting-panel-item bg-body-emphasis";

    /// <inheritdoc />
    public virtual string SettingsPanelItemTitle(bool compact = false) =>
        compact ? "setting-panel-item-title mb-1" : "setting-panel-item-title";

    /// <inheritdoc />
    public virtual string SettingsPanelItemDescription() =>
        "mb-0 text-body-tertiary";

    /// <inheritdoc />
    public virtual string SettingsPanelOptions() =>
        "row gx-2";

    /// <inheritdoc />
    public virtual string SettingsPanelOptionColumn(int perRow) =>
        perRow switch
        {
            1 => "col-12",
            2 => "col-6",
            3 => "col-4",
            4 => "col-3",
            6 => "col-2",
            _ => throw new ArgumentOutOfRangeException(nameof(perRow), perRow, "Must divide 12: 1, 2, 3, 4 or 6."),
        };

    /// <inheritdoc />
    public virtual string SettingsPanelOptionInput() =>
        "btn-check";

    /// <inheritdoc />
    public virtual string SettingsPanelOptionLabel() =>
        "btn d-inline-block btn-navbar-style fs-9";

    /// <inheritdoc />
    public virtual string SettingsPanelOptionPreview() =>
        "mb-2 rounded d-block";

    /// <inheritdoc />
    public virtual string SettingsPanelOptionImage() =>
        "img-fluid img-prototype mb-0";

    /// <inheritdoc />
    public virtual string SettingsPanelOptionText() =>
        "label-text";

    /// <inheritdoc />
    public virtual string SettingsPanelSwitchRow() =>
        "d-flex justify-content-between align-items-center";

    /// <inheritdoc />
    public virtual string SettingsPanelSwitch() =>
        "form-check form-switch mb-0";

    /// <inheritdoc />
    public virtual string SettingsPanelSwitchInput() =>
        "form-check-input ms-auto";

    /// <inheritdoc />
    public virtual string SettingsPanelHint() =>
        "text-warning-emphasis fs-9";

    /// <inheritdoc />
    public virtual string SettingsToggle() =>
        "card setting-toggle p-0";

    /// <inheritdoc />
    public virtual string SettingsToggleBody() =>
        "card-body d-flex align-items-center px-2 py-1";

    /// <inheritdoc />
    public virtual string SettingsToggleIcon() =>
        "d-flex align-items-center justify-content-center text-primary";

    /// <inheritdoc />
    public virtual string SettingsToggleText() =>
        "text-uppercase text-body-tertiary fw-bold py-2 pe-2 ps-1 rounded-end";

    /// <inheritdoc />
    public virtual string ModalOpen() => "d-block";

    /// <inheritdoc />
    public virtual string? ModalLevel(int level) =>
        level >= 1 && level <= ModalLevels ? $"p4b-modal-level-{level.ToString(System.Globalization.CultureInfo.InvariantCulture)}" : null;

    /// <inheritdoc />
    public virtual int ModalLevels => 5;

    /// <inheritdoc />
    public virtual string FloatingInitial() => "p4b-floating";

    // ---------------------------------------------------------------------------------------------------
    // Forms (#19, #20): Bootstrap 5.3 vocabulary (forms); input-spin-none and form-icon-label are extensions
    // of Ph4Blazor and are defined by ph4blazor-compat.css in the Bootstrap theme.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string FieldValidation(bool valid) => valid ? "is-valid" : "is-invalid";

    /// <inheritdoc />
    public virtual string FormInput(Size size = Size.Medium, bool plaintext = false) =>
        plaintext ? "form-control-plaintext" : WithSize("form-control", size);

    /// <inheritdoc />
    public virtual string FormSelect(Size size = Size.Medium) => WithSize("form-select", size);

    /// <inheritdoc />
    public virtual string FormRange() => "form-range";

    /// <inheritdoc />
    public virtual string FormSwitch(bool inline = false) =>
        inline ? "form-check form-switch form-check-inline" : "form-check form-switch";

    /// <inheritdoc />
    public virtual string FormCheckInputStandalone() => "form-check-input mt-0";

    /// <inheritdoc />
    public virtual string FormHelp() => "form-text";

    /// <inheritdoc />
    public virtual string FormField(bool horizontal = false, bool margin = true) =>
        new CssBuilder().AddClass("row", horizontal).AddClass("mb-3", margin).Build() ?? "";

    /// <inheritdoc />
    public virtual string FormFieldTooltip() => "position-relative";

    /// <inheritdoc />
    public virtual string FormLabelHorizontal(Breakpoint breakpoint, int columns, Size size = Size.Medium, bool legend = false) =>
        new CssBuilder(Column(breakpoint, columns))
            .AddClass(WithSize("col-form-label", size))
            .AddClass("pt-0", legend)
            .Build()!;

    /// <inheritdoc />
    public virtual string FormControlColumn(Breakpoint breakpoint, int columns) => Column(breakpoint, columns);

    /// <inheritdoc />
    public virtual string FloatingLabel() => "form-floating";

    /// <inheritdoc />
    public virtual string FormIconLabel() => "form-icon-label";

    /// <inheritdoc />
    public virtual string ValidationFeedback(bool valid, bool tooltip = false) =>
        $"{(valid ? "valid" : "invalid")}-{(tooltip ? "tooltip" : "feedback")} d-block";

    /// <inheritdoc />
    public virtual string ValidationSummaryList() => "mb-0 ps-3";

    /// <inheritdoc />
    public virtual string InputGroup(Size size = Size.Medium, bool wrap = true, bool hasValidation = false) =>
        new CssBuilder(WithSize("input-group", size))
            .AddClass("flex-nowrap", !wrap)
            .AddClass("has-validation", hasValidation)
            .Build()!;

    /// <inheritdoc />
    public virtual string InputGroupText() => "input-group-text";

    /// <inheritdoc />
    public virtual string QuantityGroup(Size size = Size.Medium) => InputGroup(size, wrap: false);

    /// <inheritdoc />
    public virtual string QuantityButton(Size size = Size.Medium) =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Secondary, size)).AddClass("px-3").Build()!;

    /// <inheritdoc />
    public virtual string QuantityInput(Size size = Size.Medium) =>
        new CssBuilder(FormInput(size)).AddClass("text-center").Build()!;

    /// <inheritdoc />
    public virtual string InputSpinNone() => "input-spin-none";

    // DatePicker (#22): own p4b-* classes (defined by each theme: ph4blazor-compat.css in the Bootstrap theme) on top of
    // the Bootstrap vocabulary (form-control, dropdown-menu, btn).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string DatePicker() => "p4b-datepicker position-relative";

    /// <inheritdoc />
    public virtual string DatePickerInput(Size size = Size.Medium) =>
        new CssBuilder(FormInput(size)).AddClass("p4b-datepicker-input").Build()!;

    /// <inheritdoc />
    public virtual string DatePickerToggle() =>
        "btn p4b-datepicker-toggle position-absolute top-0 end-0 h-100 px-3 py-0 text-body-tertiary";

    /// <inheritdoc />
    public virtual string DatePickerPopup() => "dropdown-menu p4b-datepicker-popup";

    /// <inheritdoc />
    public virtual string DatePickerInline() => "p4b-datepicker-inline";

    /// <inheritdoc />
    public virtual string DatePickerTime() => "p4b-datepicker-time";

    /// <inheritdoc />
    public virtual string DatePickerTimeInput() => "p4b-datepicker-time-input";

    /// <inheritdoc />
    public virtual string DatePickerTimeSeparator() => "p4b-datepicker-time-separator";

    /// <inheritdoc />
    public virtual string DatePickerMeridiem() => "p4b-datepicker-meridiem";

    /// <inheritdoc />
    public virtual string DatePickerFooter() => "p4b-datepicker-footer";

    /// <inheritdoc />
    public virtual string DatePickerFooterButton() => Button(ButtonVariant.Link, Color.Primary, Size.Small);

    /// <inheritdoc />
    public virtual string DateCalendar(bool inline = false) => inline ? "p4b-calendar p4b-calendar-inline" : "p4b-calendar";

    /// <inheritdoc />
    public virtual string DateCalendarHeader() => "p4b-calendar-header";

    /// <inheritdoc />
    public virtual string DateCalendarNavButton() => "p4b-calendar-nav";

    /// <inheritdoc />
    public virtual string DateCalendarTitle() => "p4b-calendar-title";

    /// <inheritdoc />
    public virtual string DateCalendarYear() => "p4b-calendar-year";

    /// <inheritdoc />
    public virtual string DateCalendarGrid() => "p4b-calendar-grid";

    /// <inheritdoc />
    public virtual string DateCalendarWeekday() => "p4b-calendar-weekday";

    /// <inheritdoc />
    public virtual string DateCalendarDay(DateCalendarDayState state) => new CssBuilder("p4b-calendar-day")
        .AddClass("p4b-calendar-day-today", state.HasFlag(DateCalendarDayState.Today))
        .AddClass("p4b-calendar-day-selected", state.HasFlag(DateCalendarDayState.Selected))
        .AddClass("p4b-calendar-day-range-start", state.HasFlag(DateCalendarDayState.RangeStart))
        .AddClass("p4b-calendar-day-range-end", state.HasFlag(DateCalendarDayState.RangeEnd))
        .AddClass("p4b-calendar-day-in-range", state.HasFlag(DateCalendarDayState.InRange))
        .AddClass("p4b-calendar-day-outside", state.HasFlag(DateCalendarDayState.OutsideMonth))
        .AddClass("p4b-calendar-day-weekend", state.HasFlag(DateCalendarDayState.Weekend))
        .AddClass("p4b-calendar-day-disabled", state.HasFlag(DateCalendarDayState.Disabled))
        .Build()!;

    // FileDropZone, Rating and RangeSlider (#23).

    /// <inheritdoc />
    public virtual string FileDropZone(FileDropZoneVariant variant, bool dragOver = false, bool disabled = false) =>
        new CssBuilder("p4b-dropzone")
            .AddClass(variant == FileDropZoneVariant.Image ? "p4b-dropzone-image" : "p4b-dropzone-list")
            .AddClass("p4b-dropzone-drag-over", dragOver)
            .AddClass("p4b-dropzone-disabled", disabled)
            .Build()!;

    /// <inheritdoc />
    public virtual string FileDropZoneInput() => "p4b-dropzone-input";

    /// <inheritdoc />
    public virtual string FileDropZoneMessage() => "p4b-dropzone-message";

    /// <inheritdoc />
    public virtual string FileDropZoneIcon() => "p4b-dropzone-icon me-2";

    /// <inheritdoc />
    public virtual string FileDropZoneFiles() => "list-unstyled m-0 d-flex flex-column";

    /// <inheritdoc />
    public virtual string FileDropZoneFile(FileUploadStatus status) =>
        new CssBuilder("p4b-dropzone-file d-flex align-items-center mt-3 pb-3 border-bottom px-2")
            .AddClass("p4b-dropzone-file-error", status is FileUploadStatus.Failed or FileUploadStatus.Rejected)
            .Build()!;

    /// <inheritdoc />
    public virtual string FileDropZoneThumbnailFrame() => "border p-2 rounded-2 me-2 flex-shrink-0";

    /// <inheritdoc />
    public virtual string FileDropZoneThumbnail() => "p4b-dropzone-thumbnail rounded-2";

    /// <inheritdoc />
    public virtual string FileDropZoneFileBody() => "flex-grow-1";

    /// <inheritdoc />
    public virtual string FileDropZoneFileMeta() => "d-flex align-items-center";

    /// <inheritdoc />
    public virtual string FileDropZoneFileName() => "d-block h6 mb-1 text-break";

    /// <inheritdoc />
    public virtual string FileDropZoneFileSize() => "mb-0 small text-body-secondary lh-1";

    /// <inheritdoc />
    public virtual string FileDropZoneProgress() => "p4b-dropzone-progress ms-3";

    /// <inheritdoc />
    public virtual string FileDropZoneError() => "d-block small text-danger";

    /// <inheritdoc />
    public virtual string FileDropZoneFileButton() => "btn btn-link btn-sm text-body-secondary";

    /// <inheritdoc />
    public virtual string FileDropZoneImageFrame() => "p4b-dropzone-image-frame position-relative rounded-2";

    /// <inheritdoc />
    public virtual string FileDropZoneImagePreview() => "rounded-2 w-100 h-100 object-fit-cover";

    /// <inheritdoc />
    public virtual string FileDropZoneImageButton(bool end) =>
        $"btn border-0 position-absolute top-0 {(end ? "end-0 me-3" : "start-0 ms-3")} z-3 bg-black bg-opacity-50 text-white mt-3 px-3";

    /// <inheritdoc />
    public virtual string Rating(Size size = Size.Medium, bool readOnly = false) =>
        new CssBuilder("p4b-rating")
            .AddClass(size.ToCssName() is { } nombre ? $"p4b-rating-{nombre}" : null)
            .AddClass("p4b-rating-readonly", readOnly)
            .Build()!;

    /// <inheritdoc />
    public virtual string RatingStar(RatingStarFill fill) => fill switch
    {
        RatingStarFill.Half => "p4b-rating-star p4b-rating-star-half",
        RatingStarFill.Full => "p4b-rating-star p4b-rating-star-full",
        _ => "p4b-rating-star",
    };

    /// <inheritdoc />
    public virtual string RatingIcon(bool filled) => filled ? "p4b-rating-icon p4b-rating-icon-filled" : "p4b-rating-icon p4b-rating-icon-empty";

    /// <inheritdoc />
    public virtual string RatingInput() => "p4b-rating-input";

    /// <inheritdoc />
    public virtual string RatingHit(bool half, bool end) =>
        half ? (end ? "p4b-rating-hit p4b-rating-hit-end" : "p4b-rating-hit p4b-rating-hit-start") : "p4b-rating-hit";

    /// <inheritdoc />
    public virtual string RatingNative() => "p4b-rating-native";

    /// <inheritdoc />
    public virtual string RangeSlider(Color color = Color.Primary, RangeSliderTrack track = RangeSliderTrack.Default,
        RangeSliderHandle handle = RangeSliderHandle.Default, bool solidHandle = false, bool dual = false) =>
        new CssBuilder("p4b-range-slider")
            .AddClass(IsThemeColor(color) ? $"p4b-range-slider-{color.ToCssName()}" : null)
            .AddClass(track switch
            {
                RangeSliderTrack.Slim => "p4b-range-slider-slim",
                RangeSliderTrack.Medium => "p4b-range-slider-medium",
                RangeSliderTrack.Large => "p4b-range-slider-large",
                _ => null,
            })
            .AddClass(handle switch
            {
                RangeSliderHandle.Circle => "p4b-range-slider-handle-circle",
                RangeSliderHandle.Square => "p4b-range-slider-handle-square",
                _ => null,
            })
            .AddClass("p4b-range-slider-handle-solid", solidHandle)
            .AddClass("p4b-range-slider-double", dual)
            .Build()!;

    /// <inheritdoc />
    public virtual string RangeSliderRail() => "p4b-range-slider-rail";

    /// <inheritdoc />
    public virtual string RangeSliderConnect() => "p4b-range-slider-connect";

    /// <inheritdoc />
    public virtual string RangeSliderInput(bool upper) =>
        upper ? "p4b-range-slider-input p4b-range-slider-input-upper" : "p4b-range-slider-input";

    /// <inheritdoc />
    public virtual string RangeSliderTooltip(bool upper) =>
        upper ? "p4b-range-slider-tooltip p4b-range-slider-tooltip-upper" : "p4b-range-slider-tooltip p4b-range-slider-tooltip-lower";

    /// <inheritdoc />
    public virtual string RangeSliderMarks() => "p4b-range-slider-marks";

    /// <inheritdoc />
    public virtual string RangeSliderMark() => "p4b-range-slider-mark";

    /// <inheritdoc />
    public virtual string RangeSliderNative() => "p4b-range-slider-native";

    // The eight theme colors (those with a slider variant in both themes).
    private static bool IsThemeColor(Color color) => color is Color.Primary or Color.Secondary or Color.Success
        or Color.Info or Color.Warning or Color.Danger or Color.Light or Color.Dark;

    // ---------------------------------------------------------------------------------------------------
    // Select and MultiSelect (#21): own p4b-select-* classes (they replace the Choices.js ones) on top of form-select; they are
    // defined by ph4blazor-compat.css in the Bootstrap theme.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Select(bool multiple = false, bool open = false, bool disabled = false) =>
        new CssBuilder("p4b-select")
            .AddClass("p4b-select-multiple", multiple)
            .AddClass("p4b-select-open", open)
            .AddClass("p4b-select-disabled", disabled)
            .Build()!;

    /// <inheritdoc />
    public virtual string SelectControl(Size size = Size.Medium) =>
        new CssBuilder(FormSelect(size)).AddClass("p4b-select-control").Build()!;

    /// <inheritdoc />
    public virtual string SelectSearch() => "p4b-select-search";

    /// <inheritdoc />
    public virtual string SelectTag() => "p4b-select-tag";

    /// <inheritdoc />
    public virtual string SelectTagRemove() => "p4b-select-tag-remove";

    /// <inheritdoc />
    public virtual string SelectClear() => "p4b-select-clear";

    /// <inheritdoc />
    public virtual string SelectMenu() => "p4b-select-menu";

    /// <inheritdoc />
    public virtual string SelectList() => "p4b-select-list";

    /// <inheritdoc />
    public virtual string SelectGroup() => "p4b-select-group";

    /// <inheritdoc />
    public virtual string SelectGroupHeader() => "p4b-select-group-header";

    /// <inheritdoc />
    public virtual string SelectOption(bool active = false, bool selected = false, bool disabled = false) =>
        new CssBuilder("p4b-select-option")
            .AddClass("p4b-select-option-active", active)
            .AddClass("p4b-select-option-selected", selected)
            .AddClass("p4b-select-option-disabled", disabled)
            .Build()!;

    /// <inheritdoc />
    public virtual string SelectStatus() => "p4b-select-status";

    // form-control + form-control-sm: the base class plus its size modifier.
    private static string WithSize(string baseClass, Size size) =>
        size.ToCssName() is { } nombre ? $"{baseClass} {baseClass}-{nombre}" : baseClass;

    // col-sm-2: columns limited to 1..11 (the rest of the 12 is for the other part of the field).
    private static string Column(Breakpoint breakpoint, int columns) =>
        $"col{breakpoint.ToInfix()}-{Math.Clamp(columns, 1, 11).ToString(System.Globalization.CultureInfo.InvariantCulture)}";

    // Confirmation dialog (#72)

    /// <inheritdoc />
    public virtual string ConfirmField() => "mt-3";

    private static string DirectionName(CarouselDirection direction) => direction switch
    {
        CarouselDirection.Previous => "prev",
        CarouselDirection.Next => "next",
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
    };

    // ---------------------------------------------------------------------------------------------------
    // Wizard (#24): Ph4Blazor class structure (theme-wizard, nav-wizard, nav-item-circle…), defined by
    // ph4blazor-compat.css in the Bootstrap theme, with Bootstrap 5.3 utilities.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Wizard() => "card theme-wizard";

    /// <inheritdoc />
    public virtual string WizardHeader() => "card-header bg-body-highlight pt-3 pb-2 border-bottom-0";

    /// <inheritdoc />
    public virtual string WizardBody() => "card-body pt-4 pb-0";

    /// <inheritdoc />
    public virtual string WizardFooter() => "card-footer border-top-0";

    /// <inheritdoc />
    public virtual string WizardVerticalLayout() => "row justify-content-between";

    /// <inheritdoc />
    public virtual string WizardVerticalNavColumn(Breakpoint breakpoint) =>
        $"col{breakpoint.ToInfix()}-3 order{breakpoint.ToInfix()}-1";

    /// <inheritdoc />
    public virtual string WizardVerticalContentColumn(Breakpoint breakpoint) => $"col{breakpoint.ToInfix()}-8";

    /// <inheritdoc />
    public virtual string WizardVerticalNavScroll() => "scrollbar mb-4";

    /// <inheritdoc />
    public virtual string WizardNav(bool vertical, Breakpoint breakpoint, bool success) =>
        new CssBuilder("nav justify-content-between")
            .AddClass("flex-nowrap", vertical)
            .AddClass("nav-wizard")
            .AddClass($"nav-wizard-vertical-{breakpoint.ToCssName() ?? "xs"}", vertical)
            .AddClass("nav-wizard-success", success)
            .Build()!;

    /// <inheritdoc />
    public virtual string WizardNavItem() => "nav-item";

    /// <inheritdoc />
    public virtual string WizardNavLink(bool vertical, Breakpoint breakpoint, bool done, bool complete) =>
        new CssBuilder("nav-link text-start")
            .AddClass(vertical ? $"py-0 py{breakpoint.ToInfix()}-3" : "fw-semibold")
            .AddClass("done", done)
            .AddClass("complete", complete)
            .Build()!;

    /// <inheritdoc />
    public virtual string WizardNavLinkContent(bool vertical, Breakpoint breakpoint) =>
        vertical
            ? $"text-center d-inline-block d{breakpoint.ToInfix()}-flex align-items-center gap-3"
            : "text-center d-inline-block";

    /// <inheritdoc />
    public virtual string WizardStepCircleParent() => "nav-item-circle-parent";

    /// <inheritdoc />
    public virtual string WizardStepCircle() => "nav-item-circle";

    /// <inheritdoc />
    public virtual string WizardStepIcon() => "nav-item-icon";

    /// <inheritdoc />
    public virtual string WizardStepCheck() => "check-icon";

    /// <inheritdoc />
    /// <remarks>Without <c>fs-xl-8</c> when vertical (Bootstrap does not have the extended <c>fs-*</c> scale per breakpoint).</remarks>
    public virtual string WizardStepTitle(bool vertical, Breakpoint breakpoint) =>
        vertical ? "nav-item-title fs-9"
        : breakpoint == Breakpoint.ExtraSmall ? "d-block mt-1 fs-9"
        : $"d-none d{breakpoint.ToInfix()}-block mt-1 fs-9";

    /// <inheritdoc />
    public virtual string WizardStepOptional() => "d-block fw-normal fs-10";

    /// <inheritdoc />
    /// <remarks>Without <c>pager wizard</c>, which Bootstrap does not define: <c>d-flex list-inline mb-0</c>.</remarks>
    public virtual string WizardPager() => "d-flex list-inline mb-0";

    /// <inheritdoc />
    public virtual string WizardPagerEnd() => "flex-1 text-end";

    /// <inheritdoc />
    public virtual string WizardPreviousButton() => "btn btn-link ps-0";

    /// <inheritdoc />
    public virtual string WizardSkipButton() => "btn btn-link me-2";

    /// <inheritdoc />
    /// <remarks>With <c>px-5</c> (Bootstrap does not have <c>px-6</c>): <c>btn btn-primary px-5</c>.</remarks>
    public virtual string WizardNextButton() => "btn btn-primary px-5";

    /// <inheritdoc />
    public virtual string WizardButtonIcon(bool end) => end ? "ms-1" : "me-1";

    // Differences (#69): DiffView and MergeView. p4b-diff-*/p4b-merge-* classes of ph4blazor-compat.css.

    /// <inheritdoc />
    public virtual string DiffView(DiffViewMode mode, bool lineNumbers = true) =>
        new CssBuilder("p4b-diff")
            .AddClass(mode == DiffViewMode.Unified ? "p4b-diff-unified" : "p4b-diff-split")
            .AddClass("p4b-diff-no-numbers", !lineNumbers)
            .Build()!;

    /// <inheritdoc />
    public virtual string MergeView(bool lineNumbers = true) =>
        lineNumbers ? "p4b-diff p4b-merge" : "p4b-diff p4b-merge p4b-diff-no-numbers";

    /// <inheritdoc />
    public virtual string DiffToolbar() => "p4b-diff-toolbar";

    /// <inheritdoc />
    public virtual string DiffStats() => "p4b-diff-stats";

    /// <inheritdoc />
    public virtual string DiffStat(bool inserted) =>
        inserted ? "p4b-diff-stat p4b-diff-stat-inserted" : "p4b-diff-stat p4b-diff-stat-deleted";

    /// <inheritdoc />
    public virtual string DiffHeader() => "p4b-diff-header";

    /// <inheritdoc />
    public virtual string DiffHeaderCell() => "p4b-diff-header-cell";

    /// <inheritdoc />
    public virtual string DiffHeaderTitle() => "p4b-diff-header-title fw-semibold";

    /// <inheritdoc />
    public virtual string DiffHeaderMeta() => "p4b-diff-header-meta small text-body-secondary";

    /// <inheritdoc />
    public virtual string DiffBody(bool scrollable = false) =>
        scrollable ? "p4b-diff-body p4b-diff-body-scroll" : "p4b-diff-body";

    /// <inheritdoc />
    public virtual string DiffRow() => "p4b-diff-row";

    /// <inheritdoc />
    public virtual string DiffLineNumber(DiffCellKind kind) => WithDiffKind("p4b-diff-num", kind);

    /// <inheritdoc />
    public virtual string DiffMarker(DiffCellKind kind) => WithDiffKind("p4b-diff-marker", kind);

    /// <inheritdoc />
    public virtual string DiffCode(DiffCellKind kind) => WithDiffKind("p4b-diff-code", kind);

    /// <inheritdoc />
    public virtual string DiffWord(bool inserted) =>
        inserted ? "p4b-diff-word p4b-diff-word-inserted" : "p4b-diff-word p4b-diff-word-deleted";

    /// <inheritdoc />
    public virtual string DiffGap() => "p4b-diff-gap";

    /// <inheritdoc />
    public virtual string DiffGapToggle() => "p4b-diff-gap-toggle";

    /// <inheritdoc />
    public virtual string DiffEmpty() => "p4b-diff-empty text-body-secondary";

    /// <inheritdoc />
    public virtual string MergeToolbar(bool resolved) =>
        resolved ? "p4b-merge-toolbar p4b-merge-toolbar-resolved" : "p4b-merge-toolbar";

    /// <inheritdoc />
    public virtual string MergeToolbarLabel() => "p4b-merge-toolbar-label";

    /// <inheritdoc />
    public virtual string MergeStatus(bool resolved) => resolved ? "p4b-merge-status text-success" : "p4b-merge-status";

    /// <inheritdoc />
    public virtual string MergeResult() => "p4b-merge-result";

    /// <inheritdoc />
    public virtual string MergeResultTitle() => "p4b-merge-result-title fw-semibold";

    /// <inheritdoc />
    public virtual string MergeResultCode() => "p4b-merge-result-code";

    /// <summary>
    /// <paramref name="baseClass"/> plus <c>{baseClass}-{state}</c> (<c>deleted</c>, <c>inserted</c>, <c>empty</c>,
    /// <c>conflict</c>, <c>discarded</c>); no suffix for <see cref="DiffCellKind.Unchanged"/>.
    /// </summary>
    protected static string WithDiffKind(string baseClass, DiffCellKind kind) => kind switch
    {
        DiffCellKind.Unchanged => baseClass,
        DiffCellKind.Deleted => $"{baseClass} {baseClass}-deleted",
        DiffCellKind.Inserted => $"{baseClass} {baseClass}-inserted",
        DiffCellKind.Empty => $"{baseClass} {baseClass}-empty",
        DiffCellKind.Conflict => $"{baseClass} {baseClass}-conflict",
        DiffCellKind.Discarded => $"{baseClass} {baseClass}-discarded",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    // Visualization (#32): Timeline, TreeView, StatCard, EmptyState, SectionTitle, CountUp and TypedText. What Bootstrap does not
    // have (the timeline bar, the tree arrow…) are p4b-* classes of ph4blazor-compat.css.

    /// <inheritdoc />
    public virtual string Timeline() => "p4b-timeline";

    /// <inheritdoc />
    public virtual string TimelineItem() => "p4b-timeline-item";

    /// <inheritdoc />
    public virtual string TimelineItemRow() => "row g-3";

    /// <inheritdoc />
    public virtual string TimelineMarkerColumn() => "col-auto";

    /// <inheritdoc />
    public virtual string TimelineMarker() => "p4b-timeline-marker position-relative";

    /// <inheritdoc />
    public virtual string TimelineIcon() => "p4b-timeline-icon";

    /// <inheritdoc />
    public virtual string TimelineIconContent(Color? color = null) =>
        new CssBuilder("fs-9").AddClass(color is { } c ? TextColor(c) : null).Build()!;

    /// <inheritdoc />
    public virtual string TimelineBar() => "p4b-timeline-bar";

    /// <inheritdoc />
    public virtual string TimelineBodyColumn() => "col";

    /// <inheritdoc />
    public virtual string TimelineHeader() => "d-flex justify-content-between";

    /// <inheritdoc />
    public virtual string TimelineTitleGroup() => "d-flex mb-2";

    /// <inheritdoc />
    public virtual string TimelineTitle() => "lh-sm mb-0 me-2 text-body-secondary p4b-timeline-title";

    /// <inheritdoc />
    public virtual string TimelineTime() => "text-body-quaternary fs-9 mb-0 text-nowrap p4b-timeline-time";

    /// <inheritdoc />
    public virtual string TimelineTimeIcon() => "me-1";

    /// <inheritdoc />
    public virtual string TimelineByline() => "h6 fs-10 fw-normal mb-3";

    /// <inheritdoc />
    public virtual string TimelineContent() => "fs-9 text-body-secondary mb-5 p4b-timeline-content";

    /// <inheritdoc />
    public virtual string TreeView() => "p4b-treeview";

    /// <inheritdoc />
    public virtual string TreeViewGroup() => "p4b-treeview-group";

    /// <inheritdoc />
    public virtual string TreeViewItem() => "p4b-treeview-item";

    /// <inheritdoc />
    public virtual string TreeViewRow(bool expandable, bool expanded = false, bool selected = false) =>
        new CssBuilder("p4b-treeview-row")
            .AddClass("p4b-treeview-toggle", expandable)
            .AddClass("p4b-treeview-expanded", expandable && expanded)
            .AddClass("p4b-treeview-selected", selected)
            .Build()!;

    /// <inheritdoc />
    public virtual string TreeViewSummary() => "p4b-treeview-summary";

    /// <inheritdoc />
    public virtual string TreeViewText() => "p4b-treeview-text";

    /// <inheritdoc />
    public virtual string TreeViewIcon() => "p4b-treeview-icon";

    /// <inheritdoc />
    public virtual string TreeViewCheckbox() => "form-check-input p4b-treeview-check";

    /// <inheritdoc />
    public virtual string TreeViewBadge() => "p4b-treeview-badge";

    /// <inheritdoc />
    public virtual string TreeViewDot(Color color) => $"p4b-treeview-dot {BackgroundColor(color)}";

    /// <inheritdoc />
    public virtual string StatCard(StatCardLayout layout) => layout switch
    {
        StatCardLayout.Card => "card h-100",
        StatCardLayout.Inline => "d-flex align-items-center",
        StatCardLayout.Centered => "text-center",
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, null),
    };

    /// <inheritdoc />
    public virtual string StatCardBody() => "card-body";

    /// <inheritdoc />
    public virtual string StatCardHeader() => "d-flex justify-content-between";

    /// <inheritdoc />
    public virtual string StatCardIcon(StatCardLayout layout, Color? color = null) =>
        new CssBuilder(layout switch
            {
                StatCardLayout.Card => "me-2",
                StatCardLayout.Inline => "flex-shrink-0 me-3",
                StatCardLayout.Centered => "d-inline-block fs-5 lh-1",
                _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, null),
            })
            .AddClass(color is { } c ? TextColor(c) : null)
            .Build()!;

    /// <inheritdoc />
    public virtual string StatCardTitle(StatCardLayout layout) => layout switch
    {
        StatCardLayout.Card => "h5 mb-1",
        StatCardLayout.Inline => "text-body-secondary fs-9 mb-0",
        StatCardLayout.Centered => "fs-9 mb-0",
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, null),
    };

    /// <inheritdoc />
    public virtual string StatCardValue(StatCardLayout layout) =>
        layout == StatCardLayout.Centered ? "h1 fs-5 pt-3" : "h4 mb-0";

    /// <inheritdoc />
    public virtual string StatCardSubtitle(StatCardLayout layout) =>
        layout == StatCardLayout.Card ? "h6 text-body-tertiary mb-0" : "text-body-tertiary fs-10 mb-0";

    /// <inheritdoc />
    public virtual string StatCardTrend(Color color) => $"{Badge(BadgeVariant.Soft, color, pill: true)} fs-10 ms-2";

    /// <inheritdoc />
    public virtual string EmptyState() => "text-center py-5";

    /// <inheritdoc />
    public virtual string EmptyStateIcon() => "d-inline-block mb-3 fs-1 lh-1 text-body-quaternary";

    /// <inheritdoc />
    public virtual string EmptyStateImage(bool? dark = null) =>
        new CssBuilder("img-fluid mb-4 p4b-empty-state-image")
            .AddClass(dark is { } d ? ColorSchemeImage(d) : null)
            .Build()!;

    /// <inheritdoc />
    public virtual string EmptyStateTitle() => "h4 mb-2";

    /// <inheritdoc />
    public virtual string EmptyStateDescription() => "text-body-tertiary mb-0 mx-auto p4b-empty-state-text";

    /// <inheritdoc />
    public virtual string EmptyStateActions() => "d-flex flex-wrap justify-content-center gap-2 mt-4";

    /// <inheritdoc />
    public virtual string SectionTitle() => "d-flex";

    /// <inheritdoc />
    /// <remarks>Without <c>ms-n1</c>: Bootstrap does not generate negative margins (<c>$enable-negative-margins</c>).</remarks>
    public virtual string SectionTitleIcon() => "me-2";

    /// <inheritdoc />
    public virtual string SectionTitleBody() => "col";

    /// <inheritdoc />
    public virtual string SectionTitleHeading(Color color) => $"mb-0 {TextColor(color)} position-relative fw-bold";

    /// <inheritdoc />
    public virtual string SectionTitleText() => "bg-body pe-2";

    /// <inheritdoc />
    public virtual string SectionTitleLine(Color color) =>
        $"border border-{color.ToCssName()} position-absolute top-50 translate-middle-y w-100 start-0 z-n1";

    /// <inheritdoc />
    public virtual string SectionTitleSubtitle() => "mb-0";

    /// <inheritdoc />
    public virtual string CountUp() => "p4b-count-up";

    /// <inheritdoc />
    public virtual string TypedText() => "p4b-typed-text";

    /// <inheritdoc />
    public virtual string TypedTextCursor() => "p4b-typed-cursor";

    // Tablas (#31).

    /// <inheritdoc />
    public virtual string Table(Color? color = null, bool striped = false, bool stripedColumns = false, bool hover = false,
        bool bordered = false, bool borderless = false, bool small = false) =>
        new CssBuilder("table")
            .AddClass(color is { } c ? $"table-{c.ToCssName()}" : null)
            .AddClass("table-striped", striped)
            .AddClass("table-striped-columns", stripedColumns)
            .AddClass("table-hover", hover)
            .AddClass("table-bordered", bordered)
            .AddClass("table-borderless", borderless)
            .AddClass("table-sm", small)
            .Build()!;

    /// <inheritdoc />
    public virtual string TableResponsive(Breakpoint breakpoint = Breakpoint.ExtraSmall) => $"table-responsive{breakpoint.ToInfix()}";

    /// <inheritdoc />
    public virtual string TableVariant(Color color) => $"table-{color.ToCssName()}";

    /// <inheritdoc />
    public virtual string TableActive() => "table-active";

    /// <inheritdoc />
    public virtual string TableCaptionTop() => "caption-top";

    /// <inheritdoc />
    public virtual string DataTable(bool loading = false) =>
        loading ? "p4b-data-table p4b-data-table-loading" : "p4b-data-table";

    /// <inheritdoc />
    public virtual string DataTableTable() => "mb-0";

    /// <inheritdoc />
    public virtual string DataTableToolbar() => "d-flex flex-wrap align-items-center gap-2 mb-3";

    /// <inheritdoc />
    public virtual string DataTableBulkActions() => "d-flex align-items-center gap-2 ms-auto";

    /// <inheritdoc />
    public virtual string DataTableHeaderCell(Alignment alignment = Alignment.Start) =>
        new CssBuilder("align-middle text-nowrap").AddClass(TableAlignment(alignment)).Build()!;

    /// <inheritdoc />
    public virtual string DataTableCell(Alignment alignment = Alignment.Start) =>
        new CssBuilder("align-middle").AddClass(TableAlignment(alignment)).Build()!;

    /// <inheritdoc />
    public virtual string DataTableSortButton(DataTableSortDirection? direction = null) => direction switch
    {
        DataTableSortDirection.Ascending => "p4b-data-table-sort p4b-data-table-sort-asc",
        DataTableSortDirection.Descending => "p4b-data-table-sort p4b-data-table-sort-desc",
        _ => "p4b-data-table-sort",
    };

    /// <inheritdoc />
    public virtual string DataTableSortOrder() => "p4b-data-table-sort-order";

    /// <inheritdoc />
    public virtual string DataTableCheckCell() => "p4b-data-table-check align-middle";

    /// <inheritdoc />
    public virtual string DataTableCheck() => "form-check mb-0";

    /// <inheritdoc />
    public virtual string DataTableStatus() => "text-center text-body-secondary py-4";

    /// <inheritdoc />
    public virtual string DataTableFooter() => "d-flex flex-wrap align-items-center justify-content-between gap-2 pt-3";

    /// <inheritdoc />
    public virtual string DataTableInfo() => "mb-0 small";

    /// <inheritdoc />
    public virtual string DataTableViewAll() => "btn btn-link p-0 align-baseline fw-semibold";

    /// <inheritdoc />
    public virtual string DataTablePagination() => "mb-0";

    /// <summary>Text alignment class of a column (<c>text-center</c>/<c>text-end</c>), or <see langword="null"/> at the start.</summary>
    protected static string? TableAlignment(Alignment alignment) => alignment switch
    {
        Alignment.Center => "text-center",
        Alignment.End => "text-end",
        _ => null,
    };

    // ---------------------------------------------------------------------------------------------------
    // Sortable (#33): p4b-sortable-* classes of the theme style sheets (ph4blazor-compat.css in Bootstrap).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string SortableList(Orientation orientation, bool empty = false) =>
        new CssBuilder("p4b-sortable")
            .AddClass(orientation == Orientation.Horizontal ? "p4b-sortable-horizontal" : "p4b-sortable-vertical")
            .AddClass("p4b-sortable-empty", empty)
            .Build()!;

    /// <inheritdoc />
    public virtual string SortableItem(SortableItemState state = SortableItemState.Normal, bool draggable = false) =>
        new CssBuilder("p4b-sortable-item")
            .AddClass("p4b-sortable-item-draggable", draggable)
            .AddClass(state switch
            {
                SortableItemState.Ghost => "p4b-sortable-ghost",
                SortableItemState.Grabbed => "p4b-sortable-grabbed",
                SortableItemState.Hidden => "p4b-sortable-hidden",
                _ => null,
            })
            .Build()!;

    /// <inheritdoc />
    public virtual string SortableHandle(bool interactive = true) =>
        interactive ? "p4b-sortable-handle text-body-tertiary" : "p4b-sortable-handle p4b-sortable-handle-static text-body-tertiary";

    /// <inheritdoc />
    public virtual string SortableMirror() => "p4b-sortable-mirror";

    /// <inheritdoc />
    public virtual string SortableDragging() => "p4b-sortable-dragging";

    // ---------------------------------------------------------------------------------------------------
    // Rich text editor (#35): p4b-editor is defined by the style sheet of the Integrations.Editor package.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string RichTextEditor() => "p4b-editor";

    // Code editor (#68): the CSS of p4b-code-editor* goes in the Phydelta.Ph4Blazor.Integrations.CodeEditor package.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string CodeEditor(bool readOnly = false) =>
        new CssBuilder("form-control p4b-code-editor").AddClass("p4b-code-editor-readonly", readOnly).Build()!;

    /// <inheritdoc />
    public virtual string CodeEditorFallback() => "form-control font-monospace p4b-code-editor-fallback";

    // Maps (#37): the p4b-leaflet-map* rules go in the isolated CSS of Phydelta.Ph4Blazor.Integrations.Maps.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string LeafletMap() => "p4b-leaflet-map";

    /// <inheritdoc />
    public virtual string LeafletMapStatic() =>
        "p4b-leaflet-map-static d-flex align-items-center justify-content-center text-center p-3 text-body-secondary";

    // Calendar (#36): p4b-calendar* classes of the style sheet of the Phydelta.Ph4Blazor.Integrations.Calendar package (css/calendar.css).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Calendar() => "p4b-calendar";

    /// <inheritdoc />
    public virtual string CalendarToolbar() =>
        "p4b-calendar-toolbar d-flex flex-wrap align-items-center justify-content-between gap-3 mb-3";

    /// <inheritdoc />
    public virtual string CalendarToolbarGroup() => "d-flex align-items-center gap-2";

    /// <inheritdoc />
    public virtual string CalendarTitle() => "p4b-calendar-title h5 mb-0 px-2 text-center";

    /// <inheritdoc />
    public virtual string CalendarNavButton() => "btn btn-sm btn-link text-body px-2";

    /// <inheritdoc />
    public virtual string CalendarTodayButton() =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Primary, Size.Small)).AddClass("px-4").Build()!;

    /// <inheritdoc />
    public virtual string CalendarViewButton(bool active = false) =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Secondary, Size.Small)).AddClass("active", active).Build()!;

    /// <inheritdoc />
    public virtual string CalendarEvent(Color? color = null) =>
        new CssBuilder("p4b-calendar-event").AddClass(color is { } c ? $"p4b-calendar-event-{c.ToCssName()}" : null).Build()!;

    /// <inheritdoc />
    public virtual string CalendarStatic() => "p4b-calendar-static border rounded p-3";

    /// <inheritdoc />
    public virtual string CalendarStaticList() => "list-unstyled mb-0";

    // Charts (#34).

    /// <inheritdoc />
    public virtual string Chart(bool staticFallback = false) => staticFallback ? "p4b-chart p4b-chart-fallback" : "p4b-chart";

    /// <inheritdoc />
    public virtual string ChartCanvas(bool placeholder = false) =>
        placeholder ? "p4b-chart-canvas bg-body-tertiary rounded" : "p4b-chart-canvas";

    // TableOfContents (#106).

    /// <inheritdoc />
    public virtual string TableOfContents(bool sticky = false) => sticky ? "p4b-toc p4b-toc-sticky" : "p4b-toc";

    /// <inheritdoc />
    public virtual string TableOfContentsTitle() => "p4b-toc-title";

    /// <inheritdoc />
    public virtual string TableOfContentsList(int depth = 0) => depth > 0 ? "p4b-toc-list p4b-toc-sublist" : "p4b-toc-list";

    /// <inheritdoc />
    public virtual string TableOfContentsItem() => "p4b-toc-item";

    /// <inheritdoc />
    public virtual string TableOfContentsLink(bool active = false) => active ? "p4b-toc-link active" : "p4b-toc-link";

    // CommandPalette (#105).

    /// <inheritdoc />
    public virtual string CommandPaletteDialog() => "p4b-command-palette-dialog";

    /// <inheritdoc />
    public virtual string CommandPaletteContent() => "p4b-command-palette overflow-hidden";

    /// <inheritdoc />
    public virtual string CommandPaletteSearch() =>
        "p4b-command-palette-search d-flex align-items-center gap-2 px-3 border-bottom";

    /// <inheritdoc />
    public virtual string CommandPaletteIcon() => "p4b-command-palette-icon flex-shrink-0";

    /// <inheritdoc />
    public virtual string CommandPaletteInput() =>
        "form-control form-control-lg border-0 shadow-none bg-transparent px-0";

    /// <inheritdoc />
    public virtual string CommandPaletteList() => "p4b-command-palette-list overflow-auto py-2";

    /// <inheritdoc />
    public virtual string CommandPaletteGroupTitle() =>
        "p4b-command-palette-group-title px-3 pt-2 pb-1 mb-0 small fw-semibold";

    /// <inheritdoc />
    public virtual string CommandPaletteItem(bool active = false) =>
        new CssBuilder("p4b-command-palette-item d-flex align-items-center gap-2 w-100 px-3 py-2 border-0 text-start text-decoration-none")
            .AddClass("active", active)
            .Build()!;

    /// <inheritdoc />
    public virtual string CommandPaletteItemText() => "flex-grow-1 text-truncate";

    /// <inheritdoc />
    public virtual string CommandPaletteItemDetail() => "p4b-command-palette-item-detail ms-auto flex-shrink-0 small";

    /// <inheritdoc />
    public virtual string CommandPaletteMark() => "p4b-command-palette-mark";

    /// <inheritdoc />
    public virtual string CommandPaletteStatus() => "text-center py-4 px-3 mb-0 p4b-command-palette-status";

    // LinkPreview (#107): p4b-link-preview* classes of the theme style sheets on top of the Bootstrap popover.

    /// <inheritdoc />
    public virtual string LinkPreview() => "p4b-link-preview-host";

    /// <inheritdoc />
    public virtual string LinkPreviewPanel() => "p4b-link-preview popover";

    /// <inheritdoc />
    public virtual string LinkPreviewBody() => "popover-body";

    /// <inheritdoc />
    public virtual string LinkPreviewLoading() =>
        "p4b-link-preview-loading d-flex align-items-center gap-2 text-body-secondary";

    // ZoomPanViewer (#108): p4b-zoom-pan* classes of the theme style sheets.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string ZoomPanViewer(bool interactive = true, bool fullscreen = false) =>
        new CssBuilder("p4b-zoom-pan")
            .AddClass("p4b-zoom-pan-static", !interactive)
            .AddClass("p4b-zoom-pan-fullscreen", fullscreen)
            .Build()!;

    /// <inheritdoc />
    public virtual string ZoomPanViewerToolbar() => "p4b-zoom-pan-toolbar";

    /// <inheritdoc />
    public virtual string ZoomPanViewerButton() =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Secondary, Size.Small)).AddClass("p4b-zoom-pan-button").Build()!;

    /// <inheritdoc />
    public virtual string ZoomPanViewerLevel() => "p4b-zoom-pan-level small text-body-secondary";

    /// <inheritdoc />
    public virtual string ZoomPanViewerViewport() => "p4b-zoom-pan-viewport";

    /// <inheritdoc />
    public virtual string ZoomPanViewerContent() => "p4b-zoom-pan-content";

    // Kanban (#42): column board on top of SortableList. p4b-kanban* classes of the shared layer (ph4blazor-compat.css).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Kanban() => "p4b-kanban";

    /// <inheritdoc />
    public virtual string KanbanColumn() => "p4b-kanban-column";

    /// <inheritdoc />
    public virtual string KanbanColumnHeader() => "p4b-kanban-column-header d-flex align-items-center gap-2";

    /// <inheritdoc />
    public virtual string KanbanColumnTitle() => "h6 mb-0 flex-grow-1 d-flex align-items-center gap-2";

    /// <inheritdoc />
    public virtual string KanbanColumnCount() => Badge(BadgeVariant.Subtle, Color.Secondary, pill: true);

    /// <inheritdoc />
    public virtual string KanbanColumnActions() => "d-flex align-items-center gap-1";

    /// <inheritdoc />
    public virtual string KanbanColumnBody() => "p4b-kanban-column-body";

    /// <inheritdoc />
    public virtual string KanbanItem() => "p4b-kanban-item";

    /// <inheritdoc />
    public virtual string KanbanColumnFooter() => "p4b-kanban-column-footer";


    // Chat (#42). p4b-chat* and p4b-emoji-picker* classes of the shared layer.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string Chat() => "p4b-chat";

    /// <inheritdoc />
    public virtual string ChatSidebar() => "p4b-chat-sidebar";

    /// <inheritdoc />
    public virtual string ChatMain() => "p4b-chat-main";

    /// <inheritdoc />
    public virtual string ChatConversationList() => "p4b-chat-conversations";

    /// <inheritdoc />
    public virtual string ChatConversationListItems() => "list-unstyled mb-0";

    /// <inheritdoc />
    public virtual string ChatConversationItem() => "mb-1";

    /// <inheritdoc />
    public virtual string ChatConversation(bool active = false) => new CssBuilder("p4b-chat-conversation d-flex align-items-center gap-2 w-100 text-start text-decoration-none border-0").AddClass("active", active).Build()!;

    /// <inheritdoc />
    public virtual string ChatConversationAvatar() => "flex-shrink-0";

    /// <inheritdoc />
    public virtual string ChatConversationText() => "p4b-chat-conversation-text d-flex flex-column flex-grow-1";

    /// <inheritdoc />
    public virtual string ChatConversationTop() => "d-flex align-items-baseline gap-2";

    /// <inheritdoc />
    public virtual string ChatConversationName(bool unread = false) => unread ? "text-truncate flex-grow-1 fw-bold" : "text-truncate flex-grow-1 fw-semibold";

    /// <inheritdoc />
    public virtual string ChatConversationTime() => "small text-body-tertiary flex-shrink-0";

    /// <inheritdoc />
    public virtual string ChatConversationBottom() => "d-flex align-items-center gap-2";

    /// <inheritdoc />
    public virtual string ChatConversationPreview(bool unread = false) => unread ? "small text-truncate flex-grow-1 fw-semibold text-body" : "small text-truncate flex-grow-1 text-body-secondary";

    /// <inheritdoc />
    public virtual string ChatConversationUnread() => Badge(BadgeVariant.Solid, Color.Primary, pill: true) + " flex-shrink-0";

    /// <inheritdoc />
    public virtual string ChatHeader() => "p4b-chat-header d-flex align-items-center gap-3";

    /// <inheritdoc />
    public virtual string ChatHeaderText() => "p4b-chat-header-text flex-grow-1";

    /// <inheritdoc />
    public virtual string ChatHeaderTitle() => "h6 mb-0 text-truncate";

    /// <inheritdoc />
    public virtual string ChatHeaderSubtitle() => "small text-body-secondary mb-0 text-truncate";

    /// <inheritdoc />
    public virtual string ChatHeaderActions() => "d-flex align-items-center gap-1 ms-auto";

    /// <inheritdoc />
    public virtual string ChatThread() => "p4b-chat-thread";

    /// <inheritdoc />
    public virtual string ChatThreadContent() => "p4b-chat-thread-content";

    /// <inheritdoc />
    public virtual string ChatMessage(bool own = false) => own ? "d-flex align-items-end gap-2 justify-content-end" : "d-flex align-items-end gap-2";

    /// <inheritdoc />
    public virtual string ChatMessageAvatar() => "flex-shrink-0";

    /// <inheritdoc />
    public virtual string ChatMessageAvatarSpacer() => "p4b-chat-avatar-spacer";

    /// <inheritdoc />
    public virtual string ChatMessageBody(bool own = false) => own ? "p4b-chat-message-body d-flex flex-column align-items-end" : "p4b-chat-message-body d-flex flex-column align-items-start";

    /// <inheritdoc />
    public virtual string ChatMessageAuthor() => "small text-body-secondary mb-1";

    /// <inheritdoc />
    public virtual string ChatMessageBubble(bool own = false) => new CssBuilder("p4b-chat-bubble").AddClass("p4b-chat-bubble-own", own).Build()!;

    /// <inheritdoc />
    public virtual string ChatMessageMeta(bool own = false) => "small text-body-tertiary mt-1 d-flex align-items-center gap-1";

    /// <inheritdoc />
    public virtual string ChatSeparator() => "p4b-chat-separator";

    /// <inheritdoc />
    public virtual string ChatSeparatorText() => "small text-body-tertiary";

    /// <inheritdoc />
    public virtual string ChatComposer() => "p4b-chat-composer d-flex align-items-center gap-2";

    /// <inheritdoc />
    public virtual string ChatComposerInput() => FormControl() + " flex-grow-1";

    /// <inheritdoc />
    public virtual string ChatComposerSend() => Button(ButtonVariant.Solid, Color.Primary) + " p4b-chat-send flex-shrink-0";

    /// <inheritdoc />
    public virtual string EmojiPickerToggle() => "p4b-emoji-picker-toggle";

    /// <inheritdoc />
    public virtual string EmojiPickerMenu() => "p4b-emoji-picker p-0";

    /// <inheritdoc />
    public virtual string EmojiPickerScroll() => "p4b-emoji-picker-scroll";

    /// <inheritdoc />
    public virtual string EmojiPickerCategory() => "p4b-emoji-picker-category";

    /// <inheritdoc />
    public virtual string EmojiPickerCategoryTitle() => "small fw-semibold text-body-secondary mb-1";

    /// <inheritdoc />
    public virtual string EmojiPickerGrid() => "p4b-emoji-picker-grid";

    /// <inheritdoc />
    public virtual string EmojiPickerItem() => "p4b-emoji-picker-item";


    // Email (#42): EmailList, EmailView and EmailAttachment. p4b-email* classes of the shared layer.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string EmailList() => "p4b-email-list";

    /// <inheritdoc />
    public virtual string EmailListToolbar() => "p4b-email-list-toolbar d-flex flex-wrap align-items-center gap-2";

    /// <inheritdoc />
    public virtual string EmailListEmpty() => "text-center text-body-secondary py-5";

    /// <inheritdoc />
    public virtual string EmailListItems() => "list-unstyled mb-0";

    /// <inheritdoc />
    public virtual string EmailListItem(bool unread = false, bool selected = false) => new CssBuilder("p4b-email-item d-flex align-items-center gap-2").AddClass("p4b-email-item-unread", unread).AddClass("p4b-email-item-selected", selected).Build()!;

    /// <inheritdoc />
    public virtual string EmailListStar(bool starred = false) => new CssBuilder("p4b-email-star").AddClass("p4b-email-star-on", starred).Build()!;

    /// <inheritdoc />
    public virtual string EmailListAvatar() => "flex-shrink-0";

    /// <inheritdoc />
    public virtual string EmailListLink() => "p4b-email-link";

    /// <inheritdoc />
    public virtual string EmailListSender() => "p4b-email-sender text-truncate";

    /// <inheritdoc />
    public virtual string EmailListSummary() => "p4b-email-summary text-truncate";

    /// <inheritdoc />
    public virtual string EmailListSubject() => "p4b-email-subject";

    /// <inheritdoc />
    public virtual string EmailListPreview() => "text-body-tertiary";

    /// <inheritdoc />
    public virtual string EmailListAttachment() => "text-body-tertiary flex-shrink-0";

    /// <inheritdoc />
    public virtual string EmailListDate() => "p4b-email-date small text-body-secondary";

    /// <inheritdoc />
    public virtual string EmailView() => "p4b-email-view";

    /// <inheritdoc />
    public virtual string EmailViewToolbar() => "d-flex flex-wrap align-items-center gap-2 mb-3";

    /// <inheritdoc />
    public virtual string EmailViewSubject() => "h4 mb-3";

    /// <inheritdoc />
    public virtual string EmailViewHeader() => "d-flex align-items-start gap-3 pb-3 mb-3 border-bottom";

    /// <inheritdoc />
    public virtual string EmailViewHeaderText() => "flex-grow-1";

    /// <inheritdoc />
    public virtual string EmailViewSender() => "fw-semibold mb-0";

    /// <inheritdoc />
    public virtual string EmailViewAddress() => "fw-normal text-body-secondary ms-1";

    /// <inheritdoc />
    public virtual string EmailViewRecipients() => "small text-body-secondary mb-0";

    /// <inheritdoc />
    public virtual string EmailViewDate() => "small text-body-secondary flex-shrink-0";

    /// <inheritdoc />
    public virtual string EmailViewBody() => "p4b-email-view-body";

    /// <inheritdoc />
    public virtual string EmailViewAttachments() => "border-top pt-3 mt-4";

    /// <inheritdoc />
    public virtual string EmailViewAttachmentsTitle() => "h6 mb-2";

    /// <inheritdoc />
    public virtual string EmailViewAttachmentList() => "list-unstyled d-flex flex-wrap gap-2 mb-0";

    /// <inheritdoc />
    public virtual string EmailViewFooter() => "d-flex flex-wrap gap-2 border-top pt-3 mt-4";

    /// <inheritdoc />
    public virtual string EmailAttachmentItem() => "mw-100";

    /// <inheritdoc />
    public virtual string EmailAttachment() => "p4b-email-attachment d-inline-flex align-items-center gap-2 mw-100 text-decoration-none";

    /// <inheritdoc />
    public virtual string EmailAttachmentIcon() => "text-body-tertiary flex-shrink-0";

    /// <inheritdoc />
    public virtual string EmailAttachmentName() => "text-truncate";

    /// <inheritdoc />
    public virtual string EmailAttachmentSize() => "small text-body-tertiary flex-shrink-0";


    // FileManager (#42). p4b-file* classes of the shared layer.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public virtual string FileManager() => "p4b-file-manager";

    /// <inheritdoc />
    public virtual string FileManagerToolbar() => "d-flex flex-wrap align-items-center gap-2 mb-3";

    /// <inheritdoc />
    public virtual string FileManagerToolbarContent() => "d-flex flex-wrap align-items-center gap-2 flex-grow-1";

    /// <inheritdoc />
    public virtual string FileManagerViewToggle() => ButtonGroup(Size.Small);

    /// <inheritdoc />
    public virtual string FileManagerViewButton(bool active = false) => new CssBuilder(Button(ButtonVariant.Outline, Color.Secondary, Size.Small)).AddClass("active", active).Build()!;

    /// <inheritdoc />
    public virtual string FileManagerEmpty() => "text-center text-body-secondary py-5";

    /// <inheritdoc />
    public virtual string FileManagerGrid() => "p4b-file-manager-grid list-unstyled mb-0";

    /// <inheritdoc />
    public virtual string FileManagerTile(bool selected = false) => new CssBuilder("p4b-file-tile").AddClass("p4b-file-tile-selected", selected).Build()!;

    /// <inheritdoc />
    public virtual string FileManagerTileCheck() => FormCheckInputStandalone() + " p4b-file-tile-check";

    /// <inheritdoc />
    public virtual string FileManagerTileIcon(bool folder = false) => folder ? "p4b-file-tile-icon text-warning" : "p4b-file-tile-icon text-body-tertiary";

    /// <inheritdoc />
    public virtual string FileManagerTileName() => "p4b-file-tile-name";

    /// <inheritdoc />
    public virtual string FileManagerTileDetail() => "small text-body-tertiary";

    /// <inheritdoc />
    public virtual string FileManagerTable() => Table(hover: true) + " align-middle mb-0 p4b-file-manager-table";

    /// <inheritdoc />
    public virtual string FileManagerRow(bool selected = false) => selected ? "table-active" : string.Empty;

    /// <inheritdoc />
    public virtual string FileManagerCheckCell() => "p4b-file-check-cell";

    /// <inheritdoc />
    public virtual string FileManagerNameCell() => "d-flex align-items-center gap-2";

    /// <inheritdoc />
    public virtual string FileManagerRowIcon(bool folder = false) => folder ? "flex-shrink-0 text-warning" : "flex-shrink-0 text-body-tertiary";

    /// <inheritdoc />
    public virtual string FileManagerRowName() => "p4b-file-name";

    /// <inheritdoc />
    public virtual string FileManagerMetaCell() => "text-body-secondary text-nowrap";

    /// <inheritdoc />
    public virtual string FileManagerSortButton(bool active = false) => new CssBuilder("p4b-file-sort").AddClass("active", active).Build()!;
}
