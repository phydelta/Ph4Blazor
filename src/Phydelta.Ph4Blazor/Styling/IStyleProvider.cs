
namespace Phydelta.Ph4Blazor.Styling;

/// <summary>
/// Contract between the components and the theme (ADR-001): components request their classes here through
/// semantic methods instead of writing class literals. The default implementation is
/// <see cref="Bootstrap5StyleProvider"/>; a theme replaces it by registering its own in DI.
/// </summary>
/// <remarks>
/// <para>The methods return only the component's own classes; the classes from the consumer's <c>Class</c> parameter
/// are combined by the component (<see cref="Ph4ComponentBase.CombineClass(string?)"/>).</para>
/// <para><b>Evolution (since 1.0).</b> The interface grows with the components without breaking its implementers:
/// every new member is added as an interface method with a default implementation (<i>default interface
/// method</i>) that returns the same classes as <see cref="Bootstrap5StyleProvider"/> or builds them from other
/// members. Removing a member or changing its signature is only done in a major version. Even so, the recommended
/// approach for a theme is to inherit from <see cref="Bootstrap5StyleProvider"/> and override only what changes.</para>
/// <para>An optional package can extend the contract with its own interface, derived from this one and with default
/// implementations, instead of adding members here (for example, <c>IQuickGridStyleProvider</c> in
/// <c>Phydelta.Ph4Blazor.Integrations.QuickGrid</c>).</para>
/// <para>Implementations must be stateless and thread-safe: they are registered as singletons.</para>
/// </remarks>
public interface IStyleProvider
{
    /// <summary>Classes for a button: <c>btn btn-primary btn-sm</c>.</summary>
    /// <param name="variant">Visual variant.</param>
    /// <param name="color">Color (from the theme).</param>
    /// <param name="size">Size.</param>
    string Button(ButtonVariant variant, Color color, Size size = Size.Medium);

    /// <summary>Pill shape of a button (<i>capsule</i>): <c>rounded-pill</c>.</summary>
    string ButtonPill();

    /// <summary>Button that fills the full width of its container: <c>w-100</c>.</summary>
    string ButtonBlock();

    /// <summary>
    /// Spacing of a button's icon from the text: <c>me-1</c> if it goes at the start, <c>ms-1</c> if it goes at the end.
    /// </summary>
    /// <param name="end">Whether the icon goes after the text.</param>
    string ButtonIcon(bool end = false);

    /// <summary>Classes for a button group: <c>btn-group btn-group-sm</c> or <c>btn-group-vertical</c>.</summary>
    string ButtonGroup(Size size = Size.Medium, bool vertical = false);

    /// <summary>Toolbar with button groups: <c>btn-toolbar</c>.</summary>
    string ButtonToolbar();

    /// <summary>Close button (cross): <c>btn-close</c>.</summary>
    string CloseButton();

    /// <summary>Classes for a badge: <c>badge text-bg-primary rounded-pill</c>.</summary>
    string Badge(BadgeVariant variant, Color color, bool pill = false);

    /// <summary>
    /// Text of a badge that has an icon: <c>badge-label</c> (Ph4Blazor extension that aligns the text in uppercase
    /// of <see cref="BadgeVariant.Soft"/> with the icon).
    /// </summary>
    string BadgeLabel();

    /// <summary>Icon of a badge, after the text: <c>ms-1</c>.</summary>
    string BadgeIcon();

    /// <summary>
    /// Classes for an alert: <c>alert alert-primary alert-dismissible</c>. Each theme translates
    /// <paramref name="variant"/> into its own classes so the look is the same (in Bootstrap <c>alert-primary</c> is
    /// subtle; in other themes it may be solid).
    /// </summary>
    /// <param name="variant">Visual variant (default <see cref="AlertVariant.Subtle"/>).</param>
    /// <param name="color">Theme color.</param>
    /// <param name="dismissible">Whether it makes room for the close button in the corner (<c>alert-dismissible</c>).</param>
    string Alert(AlertVariant variant, Color color, bool dismissible = false);

    /// <summary>Alert with icon: the icon, the content and the close button in a row (<c>d-flex align-items-center</c>).</summary>
    string AlertWithIcon();

    /// <summary>Icon of an alert with icon: <c>fs-3 me-3 flex-shrink-0</c> (a theme with another scale may use <c>fs-5</c>).</summary>
    string AlertIcon();

    /// <summary>Content of an alert with icon, which takes the free space: <c>flex-grow-1</c>.</summary>
    string AlertBody();

    /// <summary>Title of an alert: <c>alert-heading</c>.</summary>
    string AlertHeading();

    /// <summary>Loading indicator: <c>spinner-border spinner-border-sm text-primary</c>.</summary>
    /// <param name="type">Ring (<see cref="SpinnerType.Border"/>) or growing (<see cref="SpinnerType.Grow"/>).</param>
    /// <param name="color">Text color; without a value it uses the current color (<c>currentColor</c>).</param>
    /// <param name="size">Only <see cref="Size.Small"/> has a class (<c>-sm</c>); the rest use the default size.</param>
    string Spinner(SpinnerType type, Color? color = null, Size size = Size.Medium);

    /// <summary>
    /// Container of a progress bar: <c>progress</c>. In Bootstrap 5.3 it is the element with
    /// <c>role="progressbar"</c>.
    /// </summary>
    string Progress();

    /// <summary>Container of several stacked progress bars: <c>progress-stacked</c>.</summary>
    string ProgressStacked();

    /// <summary>Progress bar: <c>progress-bar bg-success progress-bar-striped progress-bar-animated</c>.</summary>
    /// <param name="color">Background color; without a value, the theme's (<c>primary</c>).</param>
    /// <param name="striped">Whether it has stripes.</param>
    /// <param name="animated">Whether the stripes move (implies <paramref name="striped"/>).</param>
    string ProgressBar(Color? color = null, bool striped = false, bool animated = false);

    /// <summary>Placeholder: <c>placeholder col-6 bg-primary placeholder-lg</c>.</summary>
    /// <param name="columns">Width in grid columns (1–12, <c>col-*</c>); without a value, the one given by
    /// <c>Class</c>/<c>Style</c>.</param>
    /// <param name="color">Background color; without a value it uses the current color (<c>currentColor</c>).</param>
    /// <param name="size">Size.</param>
    string Placeholder(int? columns = null, Color? color = null, PlaceholderSize size = PlaceholderSize.Medium);

    /// <summary>Container that animates the placeholders: <c>placeholder-glow</c> or <c>placeholder-wave</c>.</summary>
    string PlaceholderGroup(PlaceholderAnimation animation);

    /// <summary>
    /// Hides an element visually but not from screen readers: <c>visually-hidden</c>.
    /// </summary>
    string VisuallyHidden();

    /// <summary>Text color utility: <c>text-primary</c>, <c>text-body-tertiary</c>…</summary>
    string TextColor(Color color);

    /// <summary>Background color utility: <c>bg-primary</c>, <c>bg-body-highlight</c>…</summary>
    string BackgroundColor(Color color);

    /// <summary>Container of a checkbox or radio: <c>form-check</c> or <c>form-check form-check-inline</c>.</summary>
    string FormCheck(bool inline = false);

    /// <summary>Checkbox or radio inside <see cref="FormCheck"/>: <c>form-check-input</c>.</summary>
    string FormCheckInput();

    /// <summary>Label of a checkbox or radio: <c>form-check-label</c>.</summary>
    string FormCheckLabel();

    /// <summary>
    /// Container of the theme toggle: <c>theme-control-toggle</c> (Ph4Blazor extension, required as the
    /// ancestor of <see cref="ThemeToggleButton"/>).
    /// </summary>
    string ThemeToggle();

    /// <summary>
    /// Theme toggle button: <c>theme-control-toggle-label</c> (Ph4Blazor extension: a circle with the icon) and
    /// <c>border-0</c> to remove the button's native border.
    /// </summary>
    string ThemeToggleButton();

    // ---------------------------------------------------------------------------------------------------
    // Content components (M2, issue #13): cards, lists, breadcrumbs, pagination, avatars and indicators.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Classes for a card: <c>card</c>, with <c>text-bg-*</c> (or <c>bg-*</c> if it is not a theme color) and optional
    /// <c>border-*</c>.
    /// </summary>
    /// <param name="background">Background color; <see langword="null"/> for the card's own.</param>
    /// <param name="border">Border color; <see langword="null"/> for the card's own.</param>
    string Card(Color? background = null, Color? border = null);

    /// <summary>Card header: <c>card-header</c>.</summary>
    string CardHeader();

    /// <summary>Card body: <c>card-body</c>.</summary>
    string CardBody();

    /// <summary>Card footer: <c>card-footer</c>.</summary>
    string CardFooter();

    /// <summary>
    /// Card title: <c>card-title</c>. In a card with a colored background it adds <c>text-reset</c> to inherit the
    /// card's text color (in some themes <c>card-title</c> has its own color).
    /// </summary>
    /// <param name="cardBackground">Background of the card that contains it, if any.</param>
    string CardTitle(Color? cardBackground = null);

    /// <summary>Paragraph of a card: <c>card-text</c>.</summary>
    string CardText();

    /// <summary>Image of a card: <c>card-img-top</c>, <c>card-img-bottom</c> or <c>card-img</c> (background).</summary>
    string CardImage(CardImagePosition position);

    /// <summary>Content overlaid on a card's background image: <c>card-img-overlay</c>.</summary>
    string CardImageOverlay();

    /// <summary>Group of joined cards: <c>card-group</c>.</summary>
    string CardGroup();

    /// <summary>
    /// Classes for a list: <c>list-group</c> with <c>list-group-flush</c>, <c>list-group-numbered</c> and optional
    /// <c>list-group-horizontal[-md]</c>.
    /// </summary>
    /// <param name="flush">No outer borders or rounded corners.</param>
    /// <param name="numbered">Numbered with CSS counters.</param>
    /// <param name="horizontal">
    /// Breakpoint from which it is horizontal (<see cref="Breakpoint.ExtraSmall"/>: always);
    /// <see langword="null"/> for vertical.
    /// </param>
    string ListGroup(bool flush = false, bool numbered = false, Breakpoint? horizontal = null);

    /// <summary>
    /// Classes for a list item: <c>list-group-item</c> with optional <c>list-group-item-action</c>,
    /// <c>list-group-item-primary</c>, <c>active</c> and <c>disabled</c>.
    /// </summary>
    /// <param name="color">Contextual color; <see langword="null"/> for the normal one.</param>
    /// <param name="action">It is a link or button (hover and focus styles).</param>
    /// <param name="active">Active item.</param>
    /// <param name="disabled">Disabled item.</param>
    string ListGroupItem(Color? color = null, bool action = false, bool active = false, bool disabled = false);

    /// <summary>Navigation trail list: <c>breadcrumb</c>.</summary>
    string Breadcrumb();

    /// <summary>Item of a breadcrumb: <c>breadcrumb-item</c> and <c>active</c> on the current one.</summary>
    string BreadcrumbItem(bool active = false);

    /// <summary>
    /// Custom CSS property with the breadcrumb divider: <c>--bs-breadcrumb-divider</c>
    /// (depends on the theme's variable prefix).
    /// </summary>
    string BreadcrumbDividerProperty();

    /// <summary>
    /// Classes for a pagination: <c>pagination</c> with optional <c>pagination-sm</c>/<c>-lg</c> and
    /// <c>justify-content-center</c>/<c>-end</c>.
    /// </summary>
    string Pagination(Size size = Size.Medium, Alignment alignment = Alignment.Start);

    /// <summary>Item of a pagination: <c>page-item</c> with optional <c>active</c> and <c>disabled</c>.</summary>
    string PageItem(bool active = false, bool disabled = false);

    /// <summary>Link or button of a pagination: <c>page-link</c>.</summary>
    string PageLink();

    /// <summary>
    /// Container of an avatar: <c>avatar avatar-xl</c> with optional <c>status-*</c> and <c>avatar-bordered</c>
    /// (Ph4Blazor extension).
    /// </summary>
    /// <param name="size">Size.</param>
    /// <param name="status">Presence status.</param>
    /// <param name="bordered">With a border around the image or initials.</param>
    string Avatar(AvatarSize size, AvatarStatus status = AvatarStatus.None, bool bordered = false);

    /// <summary>Image of an avatar: the shape (<c>rounded-circle</c>, <c>rounded-soft</c>, <c>rounded-none</c>).</summary>
    string AvatarImage(AvatarShape shape);

    /// <summary>Initials or text of an avatar: <c>avatar-name</c> and the shape.</summary>
    string AvatarName(AvatarShape shape);

    /// <summary>Emoji of an avatar: <c>avatar-emoji</c> and the shape.</summary>
    string AvatarEmoji(AvatarShape shape);

    /// <summary>Group of overlapping avatars: <c>avatar-group</c> and <c>avatar-group-dense</c> (closer together).</summary>
    string AvatarGroup(bool dense = false);

    /// <summary>
    /// Element with an indicator (dot) in the top corner: <c>icon-indicator icon-indicator-danger</c> and
    /// <c>icon-indicator-sm</c> for the small dot (Ph4Blazor extension).
    /// </summary>
    /// <param name="color">Color of the dot.</param>
    /// <param name="small">Small dot, without a number.</param>
    string Indicator(Color color, bool small = false);

    /// <summary>Number inside the indicator: <c>icon-indicator-number</c> (Ph4Blazor extension).</summary>
    string IndicatorNumber();

    // ---------------------------------------------------------------------------------------------------
    // Collapse, Accordion and Nav/Tabs (#14).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Collapsible content at rest: <c>collapse</c>, and <c>collapse-horizontal</c> if it collapses horizontally. The open
    /// state (<c>show</c>) is added by the component.
    /// </summary>
    /// <param name="horizontal">Collapses horizontally instead of vertically.</param>
    string Collapse(bool horizontal = false);

    /// <summary>
    /// Collapsible content during the open or close animation: <c>collapsing</c> (height or width 0 with a
    /// transition) and <c>collapse-horizontal</c> if it collapses horizontally.
    /// </summary>
    /// <param name="horizontal">Collapses horizontally instead of vertically.</param>
    string Collapsing(bool horizontal = false);

    /// <summary>
    /// Accordion container: <c>accordion</c>, with optional <c>accordion-flush</c> and the button icon
    /// (<c>accordion-button-arrow-icon</c> in themes whose default icon is different).
    /// </summary>
    /// <param name="flush">No outer borders or background, to go inside another container.</param>
    /// <param name="icon">Button icon of each item.</param>
    string Accordion(bool flush = false, AccordionIcon icon = AccordionIcon.Default);

    /// <summary>Item of an accordion: <c>accordion-item</c>.</summary>
    string AccordionItem();

    /// <summary>Header (title) of an accordion item: <c>accordion-header</c>.</summary>
    string AccordionHeader();

    /// <summary>
    /// Header of an accordion item downgraded to a <c>&lt;details&gt;</c> in Static SSR (the <c>&lt;summary&gt;</c>):
    /// <c>accordion-header p4b-accordion-summary</c>. The <c>p4b-accordion-summary</c> extension is covered by the theme's CSS
    /// (<c>ph4blazor-compat.css</c> in Bootstrap; each theme, in its own sheet): it removes the native marker and gives the
    /// button the open look when the <c>&lt;details&gt;</c> is open (<c>[open]</c>).
    /// </summary>
    string AccordionSummary();

    /// <summary>
    /// Button of an accordion item: <c>accordion-button</c>, and <c>collapsed</c> if it is closed (rotates the icon
    /// and removes the active background).
    /// </summary>
    /// <param name="collapsed">The item is closed.</param>
    string AccordionButton(bool collapsed);

    /// <summary>
    /// Collapsible content of an accordion item: <c>accordion-collapse</c> (together with <see cref="Collapse"/>).
    /// </summary>
    string AccordionCollapse();

    /// <summary>Body of an accordion item: <c>accordion-body</c> (a theme may use <c>accordion-body pt-0</c>).</summary>
    string AccordionBody();

    /// <summary>
    /// Navigation or tab list: <c>nav</c> with the variant (<c>nav-tabs</c>, <c>nav-pills</c>,
    /// <c>nav-underline</c>, <c>p4b-nav-segmented</c>), and optional <c>flex-column</c> and <c>nav-fill</c>/<c>nav-justified</c>.
    /// opcionales.
    /// </summary>
    /// <param name="variant">Style.</param>
    /// <param name="vertical">Items in a column (<c>flex-column</c>).</param>
    /// <param name="fill">Width distribution.</param>
    string Nav(NavVariant variant = NavVariant.Default, bool vertical = false, NavFill fill = NavFill.None);

    /// <summary>Item of a navigation: <c>nav-item</c>.</summary>
    string NavItem();

    /// <summary>Link or button of a navigation: <c>nav-link</c> with optional <c>active</c> and <c>disabled</c>.</summary>
    /// <param name="active">Current item or selected tab.</param>
    /// <param name="disabled">Disabled item.</param>
    string NavLink(bool active = false, bool disabled = false);

    /// <summary>Container of the panels of a tab set: <c>tab-content</c>.</summary>
    string TabContent();

    /// <summary>
    /// Tab panel: <c>tab-pane</c>. The state (<c>active</c>, <c>show</c>) and the fade (<c>fade</c>) are
    /// added by the component.
    /// </summary>
    string TabPane();

    /// <summary>Container of vertical tabs (list and panels in a row): <c>d-flex align-items-start</c>.</summary>
    string TabsVertical();

    /// <summary>Separation of the list of vertical tabs from the panels: <c>me-3</c>.</summary>
    string TabsVerticalNav();

    // ---------------------------------------------------------------------------------------------------
    // Dropdown (#15): dropdown menus.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Dropdown menu container: <c>dropdown</c>, <c>dropup</c>, <c>dropstart</c> or <c>dropend</c> depending on the
    /// direction; inside a button group, <c>btn-group</c> (plus the direction if it is not downward).
    /// </summary>
    /// <param name="direction">Side of the button on which the menu opens.</param>
    /// <param name="group">Whether the container is a button group (split button, several buttons).</param>
    string Dropdown(Placement direction = Placement.Bottom, bool group = false);

    /// <summary>
    /// Own classes of the button that opens a menu (added to those of <see cref="Button"/>): <c>dropdown-toggle</c>,
    /// <c>dropdown-toggle-split</c> on a split button, and <c>dropdown-caret-none</c> without a caret (Ph4Blazor
    /// extension).
    /// </summary>
    /// <param name="split">Split button: only the caret, next to an action button.</param>
    /// <param name="caret">Whether it shows the caret.</param>
    string DropdownToggle(bool split = false, bool caret = true);

    /// <summary>
    /// Dropdown menu classes: <c>dropdown-menu</c> with <c>dropdown-menu-end</c> and optional responsive alignment
    /// <c>dropdown-menu-lg-start</c>/<c>-end</c>.
    /// </summary>
    /// <param name="alignment">Alignment with the button.</param>
    /// <param name="responsiveAlignment">Alignment from <paramref name="responsiveBreakpoint"/> on, or none.</param>
    /// <param name="responsiveBreakpoint">Breakpoint of <paramref name="responsiveAlignment"/>.</param>
    string DropdownMenu(
        Alignment alignment = Alignment.Start,
        Alignment? responsiveAlignment = null,
        Breakpoint responsiveBreakpoint = Breakpoint.Large);

    /// <summary>
    /// Custom CSS property with which the menu's alignment classes state their alignment
    /// (<c>--bs-position: end</c>); positioning reads it to respect the responsive alignment. It depends on the
    /// theme's variable prefix.
    /// </summary>
    string DropdownPositionProperty();

    /// <summary>Item of a dropdown menu: <c>dropdown-item</c> with optional <c>active</c> and <c>disabled</c>.</summary>
    string DropdownItem(bool active = false, bool disabled = false);

    /// <summary>Non-interactive text of a dropdown menu: <c>dropdown-item-text</c>.</summary>
    string DropdownItemText();

    /// <summary>Header of a section of a dropdown menu: <c>dropdown-header</c>.</summary>
    string DropdownHeader();

    /// <summary>Divider of a dropdown menu: <c>dropdown-divider</c>.</summary>
    string DropdownDivider();

    /// <summary>
    /// Minimum window width in px from which a breakpoint applies (<c>$grid-breakpoints</c>
    /// of the theme; 0 for <see cref="Breakpoint.ExtraSmall"/>). It is used by the JavaScript that depends on the width, such as opening
    /// a menu on hover.
    /// </summary>
    int BreakpointMinWidth(Breakpoint breakpoint);

    // ---------------------------------------------------------------------------------------------------
    // Tooltip and Popover (#16).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wrapper of the element that opens a tooltip or a popover (the positioning reference):
    /// <c>d-inline-block</c>, so that it measures the same as the button or link it contains.
    /// </summary>
    string TooltipTrigger();

    /// <summary>
    /// Tooltip: <c>tooltip bs-tooltip-auto</c> (the side is given by the attribute of <see cref="TooltipPlacementAttribute"/>)
    /// and <c>tooltip-light</c> for the light background (Ph4Blazor extension).
    /// </summary>
    /// <param name="light">Light background instead of the default dark one.</param>
    string Tooltip(bool light = false);

    /// <summary>Arrow of a tooltip: <c>tooltip-arrow</c>.</summary>
    string TooltipArrow();

    /// <summary>Content of a tooltip: <c>tooltip-inner</c>.</summary>
    string TooltipInner();

    /// <summary>Popover: <c>popover bs-popover-auto</c> (the side is given by the attribute of <see cref="TooltipPlacementAttribute"/>).</summary>
    string Popover();

    /// <summary>Arrow of a popover: <c>popover-arrow</c>.</summary>
    string PopoverArrow();

    /// <summary>Title of a popover: <c>popover-header</c>.</summary>
    string PopoverHeader();

    /// <summary>Body of a popover: <c>popover-body</c>.</summary>
    string PopoverBody();

    /// <summary>
    /// Attribute of the tooltip or popover with its final side (after switching sides if it does not fit), which the theme's CSS
    /// reads to place the arrow: <c>data-popper-placement</c> in Bootstrap (<c>.bs-tooltip-auto[data-popper-placement^=top]</c>).
    /// </summary>
    string TooltipPlacementAttribute();

    // ---------------------------------------------------------------------------------------------------
    // Modal, Offcanvas and Toast (#17): overlays. The state and animation classes (fade, show, showing,
    // hiding, modal-static) are set by the component.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>Root element of a modal (the one that covers the window): <c>modal</c>.</summary>
    string Modal();

    /// <summary>
    /// Modal dialog: <c>modal-dialog</c> with optional <c>modal-lg</c>, <c>modal-dialog-centered</c>,
    /// <c>modal-dialog-scrollable</c> and <c>modal-fullscreen-md-down</c>.
    /// </summary>
    /// <param name="size">Dialog width.</param>
    /// <param name="centered">Vertically centered.</param>
    /// <param name="scrollable">The body scrolls inside the dialog instead of the page.</param>
    /// <param name="fullscreen">When it takes up the whole window.</param>
    string ModalDialog(
        ModalSize size = ModalSize.Medium,
        bool centered = false,
        bool scrollable = false,
        ModalFullscreen fullscreen = ModalFullscreen.None);

    /// <summary>Content (the box) of a modal: <c>modal-content</c>.</summary>
    string ModalContent();

    /// <summary>Header of a modal: <c>modal-header</c>.</summary>
    string ModalHeader();

    /// <summary>Title of a modal: <c>modal-title</c>.</summary>
    string ModalTitle();

    /// <summary>Body of a modal: <c>modal-body</c>.</summary>
    string ModalBody();

    /// <summary>Footer of a modal: <c>modal-footer</c>.</summary>
    string ModalFooter();

    /// <summary>
    /// Classes added to those of <see cref="CloseButton"/> in the header of a modal: none in Bootstrap;
    /// a theme may add, for example, <c>btn p-1</c>.
    /// </summary>
    string ModalCloseButton();

    /// <summary>Darkened backdrop of a modal: <c>modal-backdrop</c>.</summary>
    string ModalBackdrop();

    /// <summary>
    /// Bootstrap side panel: <c>offcanvas offcanvas-start</c>, or <c>offcanvas-lg offcanvas-start</c> if it is
    /// responsive (a panel below <paramref name="responsive"/>, normal content from there on).
    /// </summary>
    /// <param name="placement">Edge of the window it slides in from.</param>
    /// <param name="responsive">Breakpoint from which it stops being a panel; <see cref="Breakpoint.ExtraSmall"/>, a panel at all widths.</param>
    string Offcanvas(Placement placement = Placement.Start, Breakpoint responsive = Breakpoint.ExtraSmall);

    /// <summary>Header of a side panel: <c>offcanvas-header</c>.</summary>
    string OffcanvasHeader();

    /// <summary>Title of a side panel: <c>offcanvas-title</c>.</summary>
    string OffcanvasTitle();

    /// <summary>Body of a side panel: <c>offcanvas-body</c>.</summary>
    string OffcanvasBody();

    /// <summary>Darkened backdrop of a side panel: <c>offcanvas-backdrop</c>.</summary>
    string OffcanvasBackdrop();

    /// <summary>
    /// Contained side panel (<see cref="OffcanvasVariant.Contained"/>): <c>p4b-offcanvas
    /// p4b-offcanvas-start</c> and optional <c>p4b-offcanvas-fixed</c> (Ph4Blazor extension).
    /// </summary>
    /// <param name="placement">Edge of the container it slides out from.</param>
    /// <param name="fixed">Fixed relative to the window instead of absolute within its container.</param>
    string ContainedOffcanvas(Placement placement = Placement.Start, bool @fixed = false);

    /// <summary>
    /// Backdrop of a contained side panel: <c>p4b-offcanvas-backdrop</c>, plus <c>d-lg-none</c> if the panel
    /// stops being one from a breakpoint on (Ph4Blazor extension).
    /// </summary>
    /// <param name="responsive">Breakpoint from which there is no backdrop; <see cref="Breakpoint.ExtraSmall"/>, always a backdrop.</param>
    string ContainedOffcanvasBackdrop(Breakpoint responsive = Breakpoint.ExtraSmall);

    /// <summary>
    /// Positioned container of a contained, non-fixed side panel: <c>p4b-offcanvas-container</c> (Ph4Blazor
    /// extension). The consumer puts it on the element that wraps the panel.
    /// </summary>
    string ContainedOffcanvasContainer();

    /// <summary>
    /// Notification: <c>toast</c>, with a colored background (<c>text-bg-primary border-0</c> in Bootstrap) if
    /// <paramref name="color"/> is given.
    /// </summary>
    /// <param name="color">Background color, or none (the theme's translucent background).</param>
    string Toast(Color? color = null);

    /// <summary>Header of a notification: <c>toast-header</c>.</summary>
    string ToastHeader();

    /// <summary>Title of a notification's header, which pushes the rest to the end: <c>me-auto</c>.</summary>
    string ToastTitle();

    /// <summary>Secondary text of a notification's header (the time): <c>text-body-secondary</c>.</summary>
    string ToastSubtitle();

    /// <summary>Body of a notification: <c>toast-body</c>.</summary>
    string ToastBody();

    /// <summary>Row with the body and the close button of a notification without a header: <c>d-flex</c>.</summary>
    string ToastBodyRow();

    /// <summary>
    /// Classes added to those of <see cref="CloseButton"/> in a notification: in the header, none in Bootstrap
    /// (a theme may add <c>ms-2</c>); next to the body, <c>me-2 m-auto</c>; and <c>btn-close-white</c> on a dark
    /// background.
    /// </summary>
    /// <param name="header">Whether the button is in the header.</param>
    /// <param name="color">Background color of the notification, or none.</param>
    string ToastCloseButton(bool header, Color? color = null);

    /// <summary>
    /// Container that stacks notifications: <c>toast-container</c>, with <c>position-fixed top-0 end-0 p-3</c> (or
    /// <c>position-absolute</c>) if <paramref name="position"/> is given.
    /// </summary>
    /// <param name="position">Position, or none (the container follows the page flow).</param>
    /// <param name="fixed">Fixed relative to the window (default) or absolute within its positioned container.</param>
    string ToastContainer(ToastPosition? position = null, bool @fixed = true);

    // ---------------------------------------------------------------------------------------------------
    // Carousel, Scrollspy and Lightbox (#18). The state and animation classes of the slides (active,
    // carousel-item-next/prev/start/end, pointer-event) are set by the component. Scrollspy has no classes of its own:
    // it marks the links with NavLink and ListGroupItem.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Carousel: <c>carousel</c>, with <c>slide</c> if it animates, <c>carousel-fade</c> (crossfade), <c>carousel-dark</c>
    /// (controls, indicators and dark texts) and <c>theme-slider</c> (<see cref="CarouselVariant.Styled"/>).
    /// </summary>
    /// <param name="slide">With animation between slides.</param>
    /// <param name="fade">Crossfade instead of sliding.</param>
    /// <param name="dark">Dark variant.</param>
    /// <param name="variant">Look of the controls.</param>
    string Carousel(bool slide = true, bool fade = false, bool dark = false, CarouselVariant variant = CarouselVariant.Default);

    /// <summary>Container of a carousel's indicators: <c>carousel-indicators</c>.</summary>
    string CarouselIndicators();

    /// <summary>Container of a carousel's slides: <c>carousel-inner</c>.</summary>
    string CarouselInner();

    /// <summary>Slide of a carousel: <c>carousel-item</c>.</summary>
    string CarouselItem();

    /// <summary>Text over a slide: <c>carousel-caption</c>.</summary>
    string CarouselCaption();

    /// <summary>Previous or next control of a carousel: <c>carousel-control-prev</c> or <c>carousel-control-next</c>.</summary>
    /// <param name="direction">Direction of the control.</param>
    string CarouselControl(CarouselDirection direction);

    /// <summary>Icon of a carousel control: <c>carousel-control-prev-icon</c> or <c>carousel-control-next-icon</c>.</summary>
    /// <param name="direction">Direction of the control.</param>
    string CarouselControlIcon(CarouselDirection direction);

    /// <summary>
    /// Button to pause or resume a carousel that advances on its own (WCAG 2.2.2): <c>p4b-carousel-pause</c>, a custom
    /// extension defined by both themes.
    /// </summary>
    string CarouselPauseButton();

    /// <summary>Thumbnail that opens a <see cref="Lightbox"/>: <c>img-fluid rounded</c>.</summary>
    string LightboxThumbnail();

    /// <summary>Box of a <see cref="Lightbox"/> modal (full screen): <c>bg-black</c>.</summary>
    string LightboxContent();

    /// <summary>Header of a <see cref="Lightbox"/> modal, with the counter: <c>border-0 text-white</c>.</summary>
    string LightboxHeader();

    /// <summary>Body of a <see cref="Lightbox"/> modal, with the carousel vertically centered: <c>d-flex flex-column justify-content-center</c>.</summary>
    string LightboxBody();

    /// <summary>
    /// Enlarged image or video of a <see cref="Lightbox"/>: <c>d-block mx-auto mw-100 p4b-lightbox-media</c> (the
    /// custom extension limits the height to the window; both themes define it).
    /// </summary>
    string LightboxMedia();

    /// <summary>Caption of the enlarged image of a <see cref="Lightbox"/>: <c>text-white text-center mt-2 mb-0</c>.</summary>
    string LightboxCaption();

    // ---------------------------------------------------------------------------------------------------
    // Layout (#25): application shell (Ph4Layout), footer (Ph4Footer) and page header (PageHeader).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of the shell (<c>&lt;main&gt;</c> of <see cref="Ph4Layout"/>, with the navbars and the content):
    /// <c>main</c>.
    /// </summary>
    string LayoutMain();

    /// <summary>
    /// Content area of the shell, behind the navbars: <c>content</c> (the theme shifts it according to the position of the
    /// sidebar).
    /// </summary>
    string LayoutContent();

    /// <summary>Footer of the content area (<see cref="Ph4Footer"/>): <c>footer position-absolute</c>.</summary>
    string Footer();

    /// <summary>Footer row: <c>row g-0 justify-content-between align-items-center h-100</c>.</summary>
    string FooterRow();

    /// <summary>Footer column (start or end): <c>col-12 col-sm-auto text-center</c>.</summary>
    string FooterColumn();

    /// <summary>Footer text: <c>mb-0 mt-2 mt-sm-0 text-body</c> at the start and <c>mb-0 text-body-tertiary</c> at the end.</summary>
    /// <param name="end">Whether it is the end column (version, secondary links).</param>
    string FooterText(bool end = false);

    /// <summary>Header of a page (<see cref="PageHeader"/>): <c>mb-5</c>.</summary>
    string PageHeader();

    /// <summary>Breadcrumb of the page header: <c>mb-3</c>.</summary>
    string PageHeaderBreadcrumb();

    /// <summary>Row with the title and the actions of the header: <c>row g-3 justify-content-between align-items-end</c>.</summary>
    string PageHeaderRow();

    /// <summary>Page title: <c>text-bold text-body-emphasis</c>, with <c>mb-2</c> if it has a subtitle or <c>mb-0</c>.</summary>
    /// <param name="hasSubtitle">Whether a subtitle goes below it.</param>
    string PageHeaderTitle(bool hasSubtitle);

    /// <summary>Page subtitle: <c>text-body-tertiary mb-0</c>.</summary>
    string PageHeaderSubtitle();

    /// <summary>Column of the header's actions: <c>col-auto d-flex flex-wrap gap-2</c>.</summary>
    string PageHeaderActions();

    // ---------------------------------------------------------------------------------------------------
    // Vertical navbar (#26) and hamburger button of the top bar.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sidebar (<see cref="NavbarVertical"/>): <c>navbar navbar-vertical</c> with <c>navbar-expand{-bp}</c> (from that breakpoint on it stays fixed at the side; below it is a dropdown panel).
    /// </summary>
    /// <param name="breakpoint">Breakpoint from which the sidebar is shown fixed.</param>
    string NavbarVertical(Breakpoint breakpoint = Breakpoint.Large);

    /// <summary>
    /// Dropdown panel of the sidebar: <c>collapse navbar-collapse</c> (the component adds <c>show</c>).
    /// </summary>
    string NavbarVerticalCollapse();

    /// <summary>
    /// Scrollable area of the sidebar: <c>navbar-vertical-content</c>.
    /// </summary>
    string NavbarVerticalContent();

    /// <summary>
    /// Main list of the sidebar: <c>navbar-nav flex-column</c>.
    /// </summary>
    string NavbarVerticalNav();

    /// <summary>
    /// Label of a sidebar section: <c>navbar-vertical-label</c>.
    /// </summary>
    string NavbarVerticalLabel();

    /// <summary>
    /// Section separator (visible with the sidebar collapsed): <c>navbar-vertical-line</c>.
    /// </summary>
    string NavbarVerticalLine();

    /// <summary>
    /// Wrapper of each top-level item: <c>nav-item-wrapper</c>.
    /// </summary>
    string NavbarVerticalItemWrapper();

    /// <summary>
    /// Link or button of a sidebar item: <c>nav-link</c>, with <c>label-1</c> at the top level,
    /// <c>dropdown-indicator text-start</c> if it is a group (a button), <c>active</c> and <c>nav-link-disable</c>.
    /// </summary>
    /// <param name="depth">Level (0 = top level).</param>
    /// <param name="group">Whether it expands a group.</param>
    /// <param name="active">Whether it is the current page.</param>
    /// <param name="disabled">Whether it is disabled.</param>
    string NavbarVerticalLink(int depth, bool group, bool active = false, bool disabled = false);

    /// <summary>
    /// Content of a sidebar link: <c>d-flex align-items-center</c>.
    /// </summary>
    string NavbarVerticalLinkContent();

    /// <summary>
    /// Container of a group's arrow: <c>dropdown-indicator-icon-wrapper</c>.
    /// </summary>
    string NavbarVerticalIndicatorWrapper();

    /// <summary>
    /// Arrow of a group (rotates when it expands): <c>dropdown-indicator-icon</c>.
    /// </summary>
    string NavbarVerticalIndicator();

    /// <summary>
    /// Icon of a sidebar item: <c>nav-link-icon</c>.
    /// </summary>
    string NavbarVerticalLinkIcon();

    /// <summary>
    /// Text of a sidebar item: <c>nav-link-text</c>.
    /// </summary>
    string NavbarVerticalLinkText();

    /// <summary>
    /// Text wrapper of a top-level link (with the sidebar collapsed it appears on hover): <c>nav-link-text-wrapper</c>.
    /// </summary>
    string NavbarVerticalLinkTextWrapper();

    /// <summary>
    /// Badge of a sidebar item: the <see cref="BadgeVariant.Soft"/> badge of the color, with <c>ms-2</c> (and <c>nav-link-badge</c> at the top level).
    /// </summary>
    /// <param name="color">Badge color.</param>
    /// <param name="topLevel">Whether the item is top-level.</param>
    string NavbarVerticalBadge(Color color, bool topLevel);

    /// <summary>
    /// Wrapper of a group's children: <c>parent-wrapper</c>, with <c>label-1</c> at the top level (with the sidebar collapsed, the floating dropdown).
    /// </summary>
    /// <param name="depth">Level of the group (0 = top level).</param>
    string NavbarVerticalParentWrapper(int depth);

    /// <summary>
    /// List of a group's children: <c>nav collapse parent</c> (the component adds <c>show</c>).
    /// </summary>
    string NavbarVerticalSubnav();

    /// <summary>
    /// Group title in the floating dropdown of the collapsed sidebar: <c>collapsed-nav-item-title d-none</c>.
    /// </summary>
    string NavbarVerticalCollapsedTitle();

    /// <summary>
    /// Footer of the sidebar, with the collapse button: <c>navbar-vertical-footer</c>.
    /// </summary>
    string NavbarVerticalFooter();

    /// <summary>
    /// Button to collapse or expand the sidebar: <c>btn navbar-vertical-toggle border-0 fw-semibold w-100 white-space-nowrap d-flex align-items-center</c>.
    /// </summary>
    string NavbarVerticalToggle();

    /// <summary>
    /// Text of the collapse button (hidden when the sidebar is collapsed): <c>navbar-vertical-footer-text ms-2</c>.
    /// </summary>
    string NavbarVerticalToggleText();

    /// <summary>
    /// Hamburger button that expands the menu on small screens (<see cref="NavbarToggler"/>): <c>btn navbar-toggler navbar-toggler-humburger-icon hover-bg-transparent</c>.
    /// </summary>
    string NavbarToggler();

    /// <summary>
    /// Icon of the hamburger button: <c>navbar-toggle-icon</c>.
    /// </summary>
    string NavbarToggleIcon();

    /// <summary>
    /// Each line of the hamburger icon: <c>toggle-line</c>.
    /// </summary>
    string NavbarToggleLine();

    // Top navbar (#27): NavbarTop, NavbarTopMenu and the horizontal, combo and dual positions.

    /// <summary>
    /// Top navbar (<see cref="NavbarTop"/>): <c>navbar navbar-top fixed-top</c> with <c>navbar-expand</c> in the vertical position (always expanded) or <c>navbar-expand{-bp}</c> in the others, and <c>navbar-slim</c> (plus <c>justify-content-between</c> in horizontal and combo) if it is slim.
    /// </summary>
    string NavbarTop(NavbarPosition position, bool slim = false, Breakpoint breakpoint = Breakpoint.Large);

    /// <summary>
    /// Container of the top navbar in the vertical position (logo, search and icons): <c>collapse navbar-collapse justify-content-between</c>.
    /// </summary>
    string NavbarTopBar();

    /// <summary>
    /// Logo and hamburger button of the top navbar: <c>navbar-logo</c>.
    /// </summary>
    string NavbarLogo();

    /// <summary>
    /// Brand link: <c>navbar-brand</c> (with <c>me-1 me-sm-3</c> except in the slim form).
    /// </summary>
    string NavbarBrand(bool slim = false);

    /// <summary>
    /// Search slot in the top navbar (vertical and dual positions): <c>d-none d-lg-block</c>.
    /// </summary>
    string NavbarTopSearch();

    /// <summary>
    /// Menu panel of the top navbar (<c>navbarTopCollapse</c>): <c>collapse navbar-collapse navbar-top-collapse justify-content-center</c>, with <c>order-1 order-lg-0</c> except in the dual's second row.
    /// </summary>
    string NavbarTopCollapse(bool dual = false);

    /// <summary>
    /// Container of the two rows of the dual navbar: <c>w-100</c>.
    /// </summary>
    string NavbarDualContainer();

    /// <summary>
    /// First row of the dual navbar (logo, search and icons): <c>d-flex flex-between-center dual-nav-first-layer</c>.
    /// </summary>
    string NavbarDualFirstLayer();

    /// <summary>
    /// Class that the theme's script sets on the navbar when scrolling (<see cref="NavbarScrollEffect.Shadow"/>): <c>navbar-shadow</c>.
    /// </summary>
    string NavbarScrollShadow();

    /// <summary>
    /// Navbar with a background that appears on scroll (<see cref="NavbarScrollEffect.Soft"/>; the script sets <c>--p4b-scroll-progress</c> from 0 to 1): <c>navbar-soft</c>.
    /// </summary>
    string NavbarSoftOnScroll();

    /// <summary>
    /// List of the top menu (<see cref="NavbarTopMenu"/>): <c>navbar-nav navbar-nav-top</c>.
    /// </summary>
    string NavbarTopNav();

    /// <summary>
    /// Top-level item of the top menu: <c>nav-item</c> (plus <c>dropdown</c> if it expands).
    /// </summary>
    string NavbarTopNavItem(bool dropdown);

    /// <summary>
    /// Top-level link or button of the top menu: <c>nav-link lh-1</c> (plus <c>dropdown-toggle</c>, <c>active</c> or <c>disabled</c>).
    /// </summary>
    string NavbarTopNavLink(bool toggle, bool active = false, bool disabled = false);

    /// <summary>
    /// Icon before the top-level text of the top menu: <c>fs-8 me-2</c>.
    /// </summary>
    string NavbarTopNavIcon();

    /// <summary>
    /// Dropdown of the top menu: <c>dropdown-menu</c> (with <c>navbar-dropdown-caret</c>, the arrow, at the top level).
    /// </summary>
    string NavbarTopDropdownMenu(bool caret = true);

    /// <summary>
    /// Item with a submenu inside a dropdown of the top menu: <c>dropdown</c> (with <c>dropdown-inside</c> it expands inside, not to the side).
    /// </summary>
    string NavbarTopSubmenu(bool inside = false);

    /// <summary>
    /// Link or button of a submenu in a dropdown of the top menu: <c>dropdown-item</c> (plus <c>dropdown-toggle</c>, <c>active</c> or <c>disabled</c>).
    /// </summary>
    string NavbarTopDropdownItem(bool toggle, bool active = false, bool disabled = false);

    /// <summary>
    /// Content of an item in a dropdown of the top menu: <c>dropdown-item-wrapper</c>.
    /// </summary>
    string NavbarTopDropdownItemWrapper();

    /// <summary>
    /// Arrow of an item with a submenu in the top menu: <c>dropdown-indicator-icon fs-8 lh-1</c>.
    /// </summary>
    string NavbarTopDropdownIndicator();

    /// <summary>
    /// Icon of an item in a dropdown of the top menu: <c>me-2</c>.
    /// </summary>
    string NavbarTopDropdownItemIcon();

    /// <summary>
    /// Badge of an item in the top menu: <see cref="BadgeVariant.Soft"/> with <c>ms-2</c>.
    /// </summary>
    string NavbarTopBadge(Color color);

    /// <summary>
    /// <i>Mega menu</i> of the top menu: <c>dropdown-menu navbar-dropdown-caret dropdown-menu-card py-0</c>.
    /// </summary>
    string NavbarTopMegaMenu();

    /// <summary>
    /// Scrollable area of the <i>mega menu</i>: <c>border-0 scrollbar p4b-navbar-mega-menu-scroll</c> (the custom
    /// class limits the height to <c>60vh</c> without an inline <c>style</c>; see <c>docs/csp.md</c>).
    /// </summary>
    string NavbarTopMegaMenuScroll();

    /// <summary>
    /// Body of the <i>mega menu</i>: <c>px-3 pt-4 pb-3 img-dropdown</c>.
    /// </summary>
    string NavbarTopMegaMenuBody();

    /// <summary>
    /// Column row of the <i>mega menu</i>: <c>row gx-4 gy-5</c>.
    /// </summary>
    string NavbarTopMegaMenuRow();

    /// <summary>
    /// Column (one group) of the <i>mega menu</i>: <c>col-12 col-sm-6 col-md-4</c>.
    /// </summary>
    string NavbarTopMegaMenuColumn();

    /// <summary>
    /// Header of a <i>mega menu</i> group (icon and title): <c>dropdown-item-group</c>, with <c>mt-5</c> if it is not the first in its column.
    /// </summary>
    string NavbarTopMegaMenuGroup(bool first = true);

    /// <summary>
    /// Title of a <i>mega menu</i> group: <c>dropdown-item-title</c>.
    /// </summary>
    string NavbarTopMegaMenuTitle();

    /// <summary>
    /// Link of the <i>mega menu</i>: <c>dropdown-link</c> (plus <c>active</c> or <c>disabled</c>).
    /// </summary>
    string NavbarTopMegaMenuLink(bool active = false, bool disabled = false);

    /// <summary>
    /// Copy of the top menu inside the sidebar in the combo position, only below the breakpoint: <c>move-container d{-bp}-none</c>.
    /// </summary>
    string NavbarComboMoveContainer(Breakpoint breakpoint = Breakpoint.Large);

    /// <summary>
    /// Separator above the copy of the top menu in the sidebar (combo): <c>navbar-vertical-divider</c>.
    /// </summary>
    string NavbarComboDivider();

    /// <summary>
    /// Line of the separator of the copy of the top menu (combo): <c>navbar-vertical-hr</c>.
    /// </summary>
    string NavbarComboLine();

    // ---------------------------------------------------------------------------------------------------
    // SplitPane (#70), keyboard shortcuts (#71) and prose (#73). Own p4b-* classes that define the two themes
    // (ph4blazor.css and ph4blazor-compat.css). The sizes of the panels are set by the component through CSSOM.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a <c>SplitPane</c>: <c>p4b-split-pane p4b-split-pane-horizontal</c> (or <c>-vertical</c>) and, if the
    /// panels stack below a breakpoint, <c>p4b-split-pane-stack-{bp}</c>.
    /// </summary>
    /// <param name="orientation">Panels side by side (<see cref="Orientation.Horizontal"/>) or one above the other.</param>
    /// <param name="stackBelow">
    /// Below this breakpoint the panels stack (<c>p4b-split-pane-stack-md</c>…); <see cref="Breakpoint.ExtraSmall"/>, at
    /// all widths (<c>p4b-split-pane-stack-xs</c>); <see langword="null"/>, never.
    /// </param>
    string SplitPane(Orientation orientation, Breakpoint? stackBelow = null);

    /// <summary>Panel of a <c>SplitPane</c>: <c>p4b-split-pane-panel</c> (plus <c>p4b-split-pane-panel-collapsed</c> if collapsed).</summary>
    string SplitPanePanel(bool collapsed = false);

    /// <summary>
    /// Separator between two panels of a <c>SplitPane</c>: <c>p4b-split-pane-separator</c> (plus
    /// <c>p4b-split-pane-separator-static</c> when it cannot be moved, in Static SSR).
    /// </summary>
    string SplitPaneSeparator(bool interactive = true);

    /// <summary>Container that scopes some keyboard shortcuts to its content (<c>HotkeyScope</c>): <c>p4b-hotkey-scope</c>.</summary>
    string HotkeyScope();

    /// <summary>Key combination (<c>KeyboardShortcut</c>, the outer <c>&lt;kbd&gt;</c>): <c>p4b-kbd</c>.</summary>
    string KeyboardShortcut();

    /// <summary>One key of a combination (inner <c>&lt;kbd&gt;</c>): <c>p4b-kbd-key</c>.</summary>
    string KeyboardShortcutKey();

    /// <summary>Separator between the keys of a combination ("+"): <c>p4b-kbd-separator</c>.</summary>
    string KeyboardShortcutSeparator();

    /// <summary>Table of the keyboard shortcuts help (<c>HotkeysHelp</c>): <c>table table-sm align-middle mb-0</c>.</summary>
    string HotkeysHelpTable();

    /// <summary>Title of a group of shortcuts in the help: <c>h6 text-body-tertiary mt-3 mb-2</c>.</summary>
    string HotkeysHelpGroup();

    /// <summary>Cell with the key combination in the help: <c>text-nowrap text-end</c>.</summary>
    string HotkeysHelpKeys();

    /// <summary>
    /// Container for long text or generated HTML (<c>Prose</c>, in the style of <i>Tailwind Typography</i>):
    /// <c>p4b-prose</c>, plus <c>p4b-prose-sm</c>/<c>p4b-prose-lg</c> depending on the size and <c>p4b-prose-full</c> without a maximum
    /// line width.
    /// </summary>
    string Prose(Size size = Size.Medium, bool fullWidth = false);

    // Authentication and error pages (#30): AuthLayout, authentication forms, InputPassword and
    // ErrorPage (simple layouts, with card and split; authentication and error pages).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of <see cref="AuthLayout"/>: <c>container</c> (simple), <c>container-fluid bg-body-tertiary dark__bg-gray-1200</c> (card) or <c>container-fluid px-0</c> (split).
    /// </summary>
    string AuthContainer(AuthLayoutVariant variant);

    /// <summary>
    /// Main row of <see cref="AuthLayout"/>: <c>row flex-center min-vh-100 py-5</c> (simple), <c>row flex-center position-relative min-vh-100 g-0 py-5</c> (card) or <c>row vh-100 g-0</c> (split).
    /// </summary>
    string AuthRow(AuthLayoutVariant variant);

    /// <summary>
    /// Main column of <see cref="AuthLayout"/>: <c>col-sm-10 col-md-8 col-lg-5 col-xl-5 col-xxl-3</c> (simple; <c>col-xxl-4</c> if wide), <c>col-11 col-sm-10 col-xl-8</c> (card) or <c>col-lg-6</c> (form half in the split layout).
    /// </summary>
    string AuthColumn(AuthLayoutVariant variant, bool wide = false);

    /// <summary>
    /// Layer with a background image: <c>bg-holder</c>, with <c>bg-auth-card-overlay</c> (<c>overlay</c> blend) behind the card.
    /// </summary>
    string AuthBackground(bool overlay = false);

    /// <summary>Card of the <see cref="AuthLayoutVariant.Card"/> variant: <c>card border border-translucent auth-card</c>.</summary>
    string AuthCard();

    /// <summary>Body of the authentication card: <c>card-body pe-md-0</c>.</summary>
    string AuthCardBody();

    /// <summary>Inner row of the card (aside and form): <c>row align-items-center gx-0 gy-7</c>.</summary>
    string AuthCardRow();

    /// <summary>
    /// Aside of <see cref="AuthLayout"/>: in the card, the title box (<c>col-auto bg-body-highlight dark__bg-gray-1100 rounded-3 position-relative overflow-hidden auth-title-box</c>); in the split, the image half (<c>col-lg-6 position-relative d-none d-lg-block</c>).
    /// </summary>
    string AuthAside(AuthLayoutVariant variant);

    /// <summary>
    /// Text of the card's title box: <c>position-relative px-4 px-lg-7 pt-7 pb-7 pb-sm-5 text-center text-md-start pb-lg-7</c>.
    /// </summary>
    string AuthAsideContent();

    /// <summary>
    /// Illustration at the foot of the card's title box (only from <c>md</c>): <c>position-relative z-n1 mb-6 d-none d-md-block text-center mt-md-15</c>.
    /// </summary>
    string AuthAsideFooter();

    /// <summary>Form column in the card: <c>col mx-auto</c>.</summary>
    string AuthFormColumn();

    /// <summary>Row that centers the form in the split: <c>row flex-center h-100 g-0 px-4 px-sm-0</c>.</summary>
    string AuthFormRow();

    /// <summary>
    /// Form box: <c>auth-form-box</c> (card) or <c>col col-sm-6 col-lg-7 col-xl-6</c> (split); in the simple one, none.
    /// </summary>
    string AuthFormBox(AuthLayoutVariant variant);

    /// <summary>Link (or box) of the logo above the form: <c>d-flex flex-center text-decoration-none mb-4</c>.</summary>
    string AuthLogo();

    /// <summary>Header of an authentication form (title and subtitle): <c>text-center mb-7</c>.</summary>
    string AuthHeader();

    /// <summary>Title of an authentication form (an <c>&lt;h1&gt;</c> styled as <c>h3</c>): <c>h3 text-body-highlight</c>.</summary>
    string AuthTitle();

    /// <summary>Subtitle or explanation of an authentication form: <c>text-body-tertiary</c>.</summary>
    string AuthSubtitle();

    /// <summary>Zone for external providers (Google, Microsoft buttons…): <c>d-grid gap-3</c>.</summary>
    string AuthProviders();

    /// <summary>Separator "or use your email" between the providers and the form: <c>position-relative</c>.</summary>
    string AuthDivider();

    /// <summary>Separator line: <c>bg-body-secondary mt-5 mb-4</c>.</summary>
    string AuthDividerLine();

    /// <summary>
    /// Text centered over the separator line: <c>divider-content-center</c>, with <c>bg-body-emphasis</c> inside the card (the text background covers the line).
    /// </summary>
    string AuthDividerText(bool card = false);

    /// <summary>Field group (label, control and error): <c>mb-3 text-start</c>.</summary>
    string AuthField();

    /// <summary>Row of fields in columns (password and confirmation in registration): <c>row g-3 mb-3</c>.</summary>
    string AuthFieldRow();

    /// <summary>Column of <see cref="AuthFieldRow"/>: <c>col-sm-6</c>.</summary>
    string AuthFieldColumn();

    /// <summary>Field label: <c>form-label</c>.</summary>
    string FormLabel();

    /// <summary>Text control: <c>form-control</c>, plus <c>is-invalid</c> if it fails validation.</summary>
    string FormControl(bool invalid = false);

    /// <summary>Validation message of a field (always visible when it exists): <c>invalid-feedback d-block</c>.</summary>
    string FormFeedback();

    /// <summary>Container of a control with a leading icon: <c>form-icon-container</c>.</summary>
    string FormIconContainer();

    /// <summary>Control with a leading icon (makes room for the icon): <c>form-icon-input</c>.</summary>
    string FormIconInput();

    /// <summary>Leading icon of a control: <c>text-body fs-9 form-icon</c>.</summary>
    string FormIcon();

    /// <summary>Container of <see cref="InputPassword"/> without a leading icon: <c>position-relative</c>.</summary>
    string PasswordField();

    /// <summary>Control of <see cref="InputPassword"/> with the show button (makes room for the button): <c>pe-6</c>.</summary>
    string PasswordInput();

    /// <summary>
    /// Button to show or hide the password: <c>btn px-3 py-0 h-100 position-absolute top-0 end-0 fs-7 text-body-tertiary</c>.
    /// </summary>
    string PasswordToggle();

    /// <summary>Row of options (remember me and "Forgot your password?"): <c>row flex-between-center mb-7</c>.</summary>
    string AuthOptions();

    /// <summary>Item of the options row: <c>col-auto</c>.</summary>
    string AuthOptionsItem();

    /// <summary>Secondary link of an authentication form: <c>fs-9 fw-semibold</c>, or <c>fs-9 fw-bold</c> if it is emphasized.</summary>
    string AuthLink(bool bold = false);

    /// <summary>Footer of an authentication form (link to create an account, help…): <c>text-center</c>.</summary>
    string AuthFooter();

    /// <summary>Submit button of an authentication form: the solid primary button with <c>w-100 mb-3</c>.</summary>
    string AuthSubmit();

    /// <summary>Inline form (field and button, in "Forgot your password?"): <c>d-flex align-items-center mb-5</c>.</summary>
    string AuthInlineForm();

    /// <summary>Field of the inline form (takes the free space): <c>flex-1</c>.</summary>
    string AuthInlineInput();

    /// <summary>Button of the inline form: the solid primary button with <c>ms-2</c>.</summary>
    string AuthInlineSubmit();

    /// <summary>Two-step verification form (<c>verification-form</c> from <c>_auth-card.scss</c>).</summary>
    string TwoFactorForm();

    /// <summary>Row of the code boxes: <c>d-flex align-items-center gap-2 mb-3</c>.</summary>
    string TwoFactorDigits();

    /// <summary>Box for one digit of the code: <c>form-control px-2 text-center</c>, plus <c>is-invalid</c> if the code is not valid.</summary>
    string TwoFactorDigit(bool invalid = false);

    /// <summary>"Don't ask again on this device" checkbox: <c>form-check text-start mb-4</c>.</summary>
    string TwoFactorRemember();

    /// <summary>Part of the greeting that is not emphasized ("Hello" in the session lock): <c>fw-normal</c>.</summary>
    string AuthGreeting();

    /// <summary>Avatar of the session lock: <c>mb-4</c> (added to the classes of <see cref="Avatar"/>).</summary>
    string AuthAvatar();

    /// <summary>Illustration of the signed-out screen: <c>mb-7</c>.</summary>
    string AuthIllustration();

    /// <summary>
    /// Image shown only with one color scheme: <c>d-dark-none</c> (the light one, hidden in dark mode) or <c>d-light-none</c> (the dark one).
    /// </summary>
    string ColorSchemeImage(bool dark);

    /// <summary>Root of <see cref="ErrorPage"/>: <c>px-3</c>.</summary>
    string ErrorPage();

    /// <summary>Row of <see cref="ErrorPage"/>: <c>row min-vh-100 flex-center p-5</c> (full screen) or <c>row flex-center p-5</c>.</summary>
    string ErrorPageRow(bool fullHeight = true);

    /// <summary>Column of <see cref="ErrorPage"/>: <c>col-12 col-xl-10 col-xxl-8</c>.</summary>
    string ErrorPageColumn();

    /// <summary>Inner row (illustration and text): <c>row justify-content-center align-items-center g-5</c>.</summary>
    string ErrorPageContent();

    /// <summary>Illustration column (on the right from <c>lg</c>): <c>col-12 col-lg-6 text-center order-lg-1</c>.</summary>
    string ErrorPageIllustration();

    /// <summary>
    /// Illustration image: <c>img-fluid w-lg-100 d-dark-none</c> (light) or <c>img-fluid w-md-50 w-lg-100 d-light-none</c> (dark).
    /// </summary>
    string ErrorPageIllustrationImage(bool dark = false);

    /// <summary>Text column: <c>col-12 col-lg-6 text-center text-lg-start</c>.</summary>
    string ErrorPageBody();

    /// <summary>
    /// Error code image: <c>img-fluid mb-6 w-50 w-lg-75</c>, with <c>d-dark-none</c> or <c>d-light-none</c>.
    /// </summary>
    string ErrorPageCodeImage(bool dark = false);

    /// <summary>Error code as text (no image): <c>display-1 fw-bolder text-primary mb-4</c>.</summary>
    string ErrorPageCode();

    /// <summary>Title of <see cref="ErrorPage"/> (an <c>&lt;h1&gt;</c> styled as <c>h2</c>): <c>h2 text-body-secondary fw-bolder mb-3</c>.</summary>
    string ErrorPageTitle();

    /// <summary>Message of <see cref="ErrorPage"/>: <c>text-body mb-5</c>.</summary>
    string ErrorPageMessage();

    /// <summary>Default action of <see cref="ErrorPage"/> ("Go to home"): the large solid primary button.</summary>
    string ErrorPageAction();

    // Top bar widgets (#28): NavbarIcons, SearchBox, NotificationDropdown, UserDropdown, AppLauncher and
    // ThemeToggle estrecho.

    /// <summary>
    /// List of icons at the end of the top navbar (<see cref="NavbarIcons"/>): <c>navbar-nav navbar-nav-icons flex-row</c>.
    /// </summary>
    string NavbarIcons();

    /// <summary>
    /// Item of the top navbar's icon list: <c>nav-item</c> (plus <c>dropdown</c> if it expands).
    /// </summary>
    string NavbarIconsItem(bool dropdown = false);

    /// <summary>
    /// Base of a <see cref="DropdownToggle"/> button depending on its appearance: that of <see cref="Button(ButtonVariant, Color, Size)"/>,
    /// <c>nav-link</c> (<see cref="DropdownToggleAppearance.NavLink"/>) or <c>btn</c> with the size (<see cref="DropdownToggleAppearance.Bare"/>).
    /// </summary>
    string DropdownToggleButton(DropdownToggleAppearance appearance, ButtonVariant variant, Color color, Size size = Size.Medium);

    /// <summary>
    /// Classes added to the user's avatar link in the top navbar: <c>lh-1 pe-0</c> (plus <c>text-nowrap</c> in the slim form, which shows the name).
    /// </summary>
    string NavbarUserToggle(bool slim = false);

    /// <summary>
    /// Classes added to the notifications menu: <c>notification-dropdown-menu py-0 shadow border navbar-dropdown-caret</c>.
    /// </summary>
    string NotificationDropdownMenu();

    /// <summary>
    /// Classes added to the user menu: <c>navbar-dropdown-caret py-0 dropdown-profile shadow border</c>.
    /// </summary>
    string UserDropdownMenu();

    /// <summary>
    /// Classes added to the app launcher menu (<i>app launcher</i>): <c>navbar-dropdown-caret py-0 dropdown-nine-dots shadow border</c>.
    /// </summary>
    string AppLauncherMenu();

    /// <summary>
    /// Card that fills a dropdown of the top navbar: <c>card position-relative border-0</c> (with <c>bg-body-emphasis</c> if requested).
    /// </summary>
    string NavbarDropdownCard(bool emphasis = false);

    /// <summary>
    /// Scrollable area of a top navbar dropdown (notification list, user links, search results): <c>scrollbar p4b-dropdown-scroll</c>.
    /// </summary>
    string NavbarDropdownScroll();

    /// <summary>
    /// Header of the notifications menu: <c>card-header p-2</c>.
    /// </summary>
    string NotificationHeader();

    /// <summary>
    /// Content of the notifications header (title and "mark all"): <c>d-flex justify-content-between align-items-center</c>.
    /// </summary>
    string NotificationHeaderContent();

    /// <summary>
    /// Title of the notifications menu: <c>text-body-emphasis mb-0</c>.
    /// </summary>
    string NotificationTitle();

    /// <summary>
    /// "Mark all as read" button: <c>btn btn-link p-0 fs-9 fw-normal</c>.
    /// </summary>
    string NotificationMarkAllButton();

    /// <summary>
    /// Body of the notifications menu: <c>card-body p-0</c>.
    /// </summary>
    string NotificationBody();

    /// <summary>
    /// One notification: <c>px-2 px-sm-3 py-3 notification-card position-relative</c> with <c>read</c> or <c>unread</c> and <c>border-bottom</c> except on the last one.
    /// </summary>
    string NotificationItem(bool read, bool last = false);

    /// <summary>
    /// Row of a notification (content and actions): <c>d-flex align-items-center justify-content-between position-relative</c>.
    /// </summary>
    string NotificationItemContent();

    /// <summary>
    /// Avatar and texts of a notification: <c>d-flex</c>.
    /// </summary>
    string NotificationItemMain();

    /// <summary>
    /// Classes added to a notification's avatar: <c>me-3</c>.
    /// </summary>
    string NotificationItemAvatar();

    /// <summary>
    /// Texts of a notification: <c>flex-1 me-sm-3</c>.
    /// </summary>
    string NotificationItemText();

    /// <summary>
    /// Author or title of a notification: <c>fs-9 text-body-emphasis</c>.
    /// </summary>
    string NotificationItemTitle();

    /// <summary>
    /// Message of a notification: <c>fs-9 text-body-highlight mb-2 mb-sm-3 fw-normal</c>.
    /// </summary>
    string NotificationItemMessage();

    /// <summary>
    /// Age next to the message ("10m"): <c>ms-2 text-body-quaternary text-opacity-75 fw-bold fs-10</c>.
    /// </summary>
    string NotificationItemAgo();

    /// <summary>
    /// Date and time of a notification: <c>text-body-secondary fs-9 mb-0</c>.
    /// </summary>
    string NotificationItemTime();

    /// <summary>
    /// Classes added to a notification's action dropdown: <c>notification-dropdown</c>.
    /// </summary>
    string NotificationItemActions();

    /// <summary>
    /// Classes added to the "…" button of a notification's actions: <c>fs-10 transition-none</c>.
    /// </summary>
    string NotificationItemActionsToggle();

    /// <summary>
    /// Footer of the notifications menu: <c>card-footer p-0 border-top border-translucent border-0</c>.
    /// </summary>
    string NotificationFooter();

    /// <summary>
    /// Content of the notifications footer: <c>my-2 text-center fw-bold fs-10 text-body-tertiary text-opactity-85</c>.
    /// </summary>
    string NotificationFooterContent();

    /// <summary>
    /// Link in the notifications footer (history): <c>fw-bolder</c>.
    /// </summary>
    string NotificationFooterLink();

    /// <summary>
    /// Text when there are no notifications: <c>px-3 py-4 text-center text-body-tertiary fs-9 mb-0</c>.
    /// </summary>
    string NotificationEmpty();

    /// <summary>
    /// Header of the user menu (avatar and name): <c>text-center pt-4 pb-3</c>.
    /// </summary>
    string UserDropdownHeader();

    /// <summary>
    /// User's name in their menu: <c>mt-2 text-body-emphasis</c>.
    /// </summary>
    string UserDropdownName();

    /// <summary>
    /// Free content below the user menu header: <c>mb-3 mx-3</c>.
    /// </summary>
    string UserDropdownContent();

    /// <summary>
    /// List of links in the user menu: <c>nav d-flex flex-column mb-2 pb-1</c> (<c>my-3</c> for the footer one).
    /// </summary>
    string UserDropdownLinks(bool footer = false);

    /// <summary>
    /// Link in the user menu: <c>nav-link px-3 d-block</c>.
    /// </summary>
    string UserDropdownLink();

    /// <summary>
    /// Icon of a user menu link: <c>me-2 text-body align-bottom</c>.
    /// </summary>
    string UserDropdownLinkIcon();

    /// <summary>
    /// Footer of the user menu: <c>card-footer p-0 border-top border-translucent</c>.
    /// </summary>
    string UserDropdownFooter();

    /// <summary>
    /// Sign-out slot in the user menu: <c>px-3</c>.
    /// </summary>
    string UserDropdownSignOut();

    /// <summary>
    /// Default sign-out button: the secondary <see cref="ButtonVariant.Neutral"/> button with <c>d-flex align-items-center justify-content-center w-100</c>.
    /// </summary>
    string UserDropdownSignOutButton();

    /// <summary>
    /// Legal links at the foot of the user menu: <c>my-2 text-center fw-bold fs-10 text-body-quaternary</c>.
    /// </summary>
    string UserDropdownLegal();

    /// <summary>
    /// Body of the app launcher menu: <c>card-body pt-3 px-3 pb-0 overflow-auto scrollbar p4b-dropdown-scroll</c>.
    /// </summary>
    string AppLauncherBody();

    /// <summary>
    /// App grid: <c>row text-center align-items-center gx-0 gy-0</c>.
    /// </summary>
    string AppLauncherGrid();

    /// <summary>
    /// Cell of an app (three per row): <c>col-4</c>.
    /// </summary>
    string AppLauncherColumn();

    /// <summary>
    /// Link of an app: <c>d-block bg-body-secondary-hover p-2 rounded-3 text-center text-decoration-none mb-3</c>.
    /// </summary>
    string AppLauncherItem();

    /// <summary>
    /// Name of an app: <c>mb-0 text-body-emphasis text-truncate fs-10 mt-1</c> (plus <c>pt-1</c> under an image or icon).
    /// </summary>
    string AppLauncherItemTitle(bool media = true);

    /// <summary>
    /// Search box (<see cref="SearchBox{TItem}"/>): <c>search-box</c> (plus <c>navbar-top-search-box</c> in the top navbar).
    /// </summary>
    string SearchBox(bool navbar = false);

    /// <summary>
    /// Form of the search box: <c>position-relative</c>.
    /// </summary>
    string SearchBoxForm();

    /// <summary>
    /// Search field: <c>form-control search-input</c> (plus <c>rounded-pill</c> and the size).
    /// </summary>
    string SearchBoxInput(bool pill = true, Size size = Size.Medium);

    /// <summary>
    /// Magnifier of the search box: <c>search-box-icon</c>.
    /// </summary>
    string SearchBoxIcon();

    /// <summary>
    /// Cross that clears the search: <c>btn-close position-absolute end-0 top-50 translate-middle shadow-none</c>.
    /// </summary>
    string SearchBoxDismiss();

    /// <summary>
    /// Results dropdown: <c>dropdown-menu border start-0 py-0 overflow-hidden w-100</c> (the component adds <c>show</c>).
    /// </summary>
    string SearchBoxMenu();

    /// <summary>
    /// List of results: <c>list pb-3</c>.
    /// </summary>
    string SearchBoxList();

    /// <summary>
    /// Total number of results: <c>dropdown-header text-body-highlight fs-10 py-2</c>.
    /// </summary>
    string SearchBoxCount();

    /// <summary>
    /// Title of a results group: <c>dropdown-header text-body-highlight fs-9 border-bottom border-translucent py-2 lh-sm</c>.
    /// </summary>
    string SearchBoxGroupTitle();

    /// <summary>
    /// Results of a group: <c>py-2</c>.
    /// </summary>
    string SearchBoxGroup();

    /// <summary>
    /// One result: <c>dropdown-item</c> (plus <c>active</c> for the one chosen with the keyboard).
    /// </summary>
    string SearchBoxItem(bool active = false);

    /// <summary>
    /// Separator between result groups: <c>my-0</c>.
    /// </summary>
    string SearchBoxDivider();

    /// <summary>
    /// Search status (searching, no results): <c>text-center fw-bold fs-7 py-3 mb-0</c>.
    /// </summary>
    string SearchBoxStatus();

    /// <summary>
    /// Classes added to the theme toggle container in the slim form of the navbar: <c>theme-control-toggle-slim pe-2</c>.
    /// </summary>
    string ThemeToggleSlim();

    /// <summary>
    /// Icon of the slim theme toggle: <c>d-none d-sm-flex align-items-center justify-content-center me-1</c>.
    /// </summary>
    string ThemeToggleSlimIcon();

    /// <summary>
    /// Text of the slim theme toggle ("Dark"/"Light"): <c>fs-9 fw-bold</c>.
    /// </summary>
    string ThemeToggleSlimText();

    // Customization panel (#29): SettingsPanel and its floating button.

    /// <summary>
    /// Classes added to the <see cref="Offcanvas"/> of the settings panel (<see cref="SettingsPanel"/>): <c>settings-panel border-0</c>.
    /// </summary>
    string SettingsPanel();

    /// <summary>
    /// Classes added to the panel header: <c>align-items-start border-bottom flex-column border-translucent</c>.
    /// </summary>
    string SettingsPanelHeader();

    /// <summary>
    /// Title and close-button row of the panel: <c>pt-1 w-100 mb-4 d-flex justify-content-between align-items-start</c> (a theme may use <c>mb-6</c>).
    /// </summary>
    string SettingsPanelHeaderTop();

    /// <summary>
    /// Classes added to the panel title: <c>mb-2 me-2 lh-sm</c>.
    /// </summary>
    string SettingsPanelTitle();

    /// <summary>
    /// Icon before the panel title: <c>me-2</c>.
    /// </summary>
    string SettingsPanelTitleIcon();

    /// <summary>
    /// Panel subtitle: <c>mb-0 fs-9</c>.
    /// </summary>
    string SettingsPanelSubtitle();

    /// <summary>
    /// Panel close button (cross): <c>btn p-1 fw-bolder</c>.
    /// </summary>
    string SettingsPanelCloseButton();

    /// <summary>
    /// "Reset" button: the secondary <see cref="ButtonVariant.Neutral"/> button with <c>w-100</c>.
    /// </summary>
    string SettingsPanelResetButton();

    /// <summary>
    /// Icon of the "Reset" button: <c>me-2</c>.
    /// </summary>
    string SettingsPanelResetIcon();

    /// <summary>
    /// Classes added to the panel body: <c>scrollbar px-card</c>.
    /// </summary>
    string SettingsPanelBody();

    /// <summary>
    /// Block of one panel option: <c>setting-panel-item</c> (plus <c>mt-0</c> for the first one).
    /// </summary>
    string SettingsPanelItem(bool first = false);

    /// <summary>
    /// Block of an option with a switch (RTL): <c>border border-translucent rounded-3 p-4 setting-panel-item bg-body-emphasis</c>.
    /// </summary>
    string SettingsPanelSwitchItem();

    /// <summary>
    /// Title of a panel block: <c>setting-panel-item-title</c> (plus <c>mb-1</c> next to a switch).
    /// </summary>
    string SettingsPanelItemTitle(bool compact = false);

    /// <summary>
    /// Description of a panel block: <c>mb-0 text-body-tertiary</c>.
    /// </summary>
    string SettingsPanelItemDescription();

    /// <summary>
    /// Options row of a block: <c>row gx-2</c>.
    /// </summary>
    string SettingsPanelOptions();

    /// <summary>
    /// Column of an option depending on how many fit per row: <c>col-4</c> (3), <c>col-6</c> (2)…
    /// </summary>
    string SettingsPanelOptionColumn(int perRow);

    /// <summary>
    /// Radio of an option (hidden; the label acts as a button): <c>btn-check</c>.
    /// </summary>
    string SettingsPanelOptionInput();

    /// <summary>
    /// Label of an option: <c>btn d-inline-block btn-navbar-style fs-9</c>.
    /// </summary>
    string SettingsPanelOptionLabel();

    /// <summary>
    /// Container of an option's preview image: <c>mb-2 rounded d-block</c>.
    /// </summary>
    string SettingsPanelOptionPreview();

    /// <summary>
    /// Preview image of an option: <c>img-fluid img-prototype mb-0</c>.
    /// </summary>
    string SettingsPanelOptionImage();

    /// <summary>
    /// Text of an option (with the radio circle): <c>label-text</c>.
    /// </summary>
    string SettingsPanelOptionText();

    /// <summary>
    /// Title and switch row of a block: <c>d-flex justify-content-between align-items-center</c>.
    /// </summary>
    string SettingsPanelSwitchRow();

    /// <summary>
    /// Switch container: <c>form-check form-switch mb-0</c>.
    /// </summary>
    string SettingsPanelSwitch();

    /// <summary>
    /// Switch checkbox: <c>form-check-input ms-auto</c>.
    /// </summary>
    string SettingsPanelSwitchInput();

    /// <summary>
    /// Notice for a block disabled by the menu position: <c>text-warning-emphasis fs-9</c>.
    /// </summary>
    string SettingsPanelHint();

    /// <summary>
    /// Floating button that opens the panel: <c>card setting-toggle p-0</c>.
    /// </summary>
    string SettingsToggle();

    /// <summary>
    /// Content of the floating button: <c>card-body d-flex align-items-center px-2 py-1</c>.
    /// </summary>
    string SettingsToggleBody();

    /// <summary>
    /// Icon of the floating button: <c>d-flex align-items-center justify-content-center text-primary</c>.
    /// </summary>
    string SettingsToggleIcon();

    /// <summary>
    /// Text of the floating button: <c>text-uppercase text-body-tertiary fw-bold py-2 pe-2 ps-1 rounded-end</c>.
    /// </summary>
    string SettingsToggleText();

    // Content Security Policy (#75): classes instead of style attributes generated by the components, so that
    // they work with style-src without 'unsafe-inline' (see docs/csp.md).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Open modal: <c>d-block</c> (what <c>bootstrap.js</c> sets with <c>style="display: block"</c>).
    /// </summary>
    string ModalOpen();

    /// <summary>
    /// Stacking level of an open modal above others and their backdrop (Bootstrap's <c>z-index</c> plus 10 per
    /// level): <c>p4b-modal-level-{level}</c> for levels 1 to <see cref="ModalLevels"/>, or
    /// <see langword="null"/> if there is no class for that level (the component then uses a <c>style</c> instead).
    /// </summary>
    /// <param name="level">Level of the modal: 0 for the first one (no class).</param>
    string? ModalLevel(int level);

    /// <summary>Number of stacking levels with their own class (<see cref="ModalLevel"/>).</summary>
    int ModalLevels { get; }

    /// <summary>
    /// Floating element of a tooltip or popover before the JavaScript positions it (out of the flow, top left, without
    /// shifting the content): <c>p4b-floating</c>.
    /// </summary>
    string FloatingInitial();

    // Forms (#19, #20): FormField, FloatingLabel, InputGroup, the theme controls on top of the Blazor Input* components,
    // InputPassword, InputQuantity, FormRange and validation.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Validation state class of a control (the one set by <see cref="ThemeFieldCssClassProvider"/>):
    /// <c>is-valid</c> or <c>is-invalid</c>.
    /// </summary>
    /// <param name="valid">Whether the field passes validation.</param>
    string FieldValidation(bool valid);

    /// <summary>
    /// Text control (<c>input</c>, <c>textarea</c>, date, number or file): <c>form-control</c> plus
    /// <c>form-control-sm</c>/<c>form-control-lg</c> depending on the size, or <c>form-control-plaintext</c> if it is
    /// read-only text without a field appearance.
    /// </summary>
    string FormInput(Size size = Size.Medium, bool plaintext = false);

    /// <summary>Native dropdown list: <c>form-select</c> plus <c>form-select-sm</c>/<c>form-select-lg</c>.</summary>
    string FormSelect(Size size = Size.Medium);

    /// <summary>Native range slider (<c>&lt;input type="range"&gt;</c>): <c>form-range</c>.</summary>
    string FormRange();

    /// <summary>Container of a switch: <c>form-check form-switch</c>, plus <c>form-check-inline</c> when inline.</summary>
    string FormSwitch(bool inline = false);

    /// <summary>
    /// Checkbox or radio without a container or label (inside an <see cref="InputGroupText"/>):
    /// <c>form-check-input mt-0</c>.
    /// </summary>
    string FormCheckInputStandalone();

    /// <summary>Help text below a control: <c>form-text</c>.</summary>
    string FormHelp();

    /// <summary>
    /// Container of <see cref="FormField"/>: <c>mb-3</c>; horizontal, <c>row mb-3</c>. Without margin
    /// (<paramref name="margin"/> <see langword="false"/>, for grids with <c>g-3</c>), only <c>row</c> or nothing.
    /// </summary>
    string FormField(bool horizontal = false, bool margin = true);

    /// <summary>
    /// Container of a field with the messages as tooltip (<see cref="ValidationFeedback"/> with
    /// <c>tooltip</c>): <c>position-relative</c>.
    /// </summary>
    string FormFieldTooltip();

    /// <summary>
    /// Label of a horizontal field: <c>col-sm-2 col-form-label</c>, plus <c>col-form-label-sm</c>/<c>-lg</c> depending on the
    /// size, and <c>pt-0</c> if it is the legend of a group of checkboxes or radios.
    /// </summary>
    /// <param name="breakpoint">Breakpoint from which the label goes beside the control.</param>
    /// <param name="columns">Columns of the label (1 to 11; the control takes the rest of the 12).</param>
    /// <param name="size">Size of the control.</param>
    /// <param name="legend">Whether it is the <c>&lt;legend&gt;</c> of a <c>&lt;fieldset&gt;</c>.</param>
    string FormLabelHorizontal(Breakpoint breakpoint, int columns, Size size = Size.Medium, bool legend = false);

    /// <summary>Column of the control in a horizontal field: <c>col-sm-10</c>.</summary>
    /// <param name="breakpoint">Breakpoint (the label's).</param>
    /// <param name="columns">Columns of the control (1 to 11).</param>
    string FormControlColumn(Breakpoint breakpoint, int columns);

    /// <summary>Container of a floating label (<see cref="FloatingLabel"/>): <c>form-floating</c>.</summary>
    string FloatingLabel();

    /// <summary>Floating label of a control with a leading icon: <c>form-icon-label</c>.</summary>
    string FormIconLabel();

    /// <summary>
    /// Validation message (always visible when it exists: the component decides): <c>invalid-feedback d-block</c> or
    /// <c>valid-feedback d-block</c>; as tooltip, <c>invalid-tooltip d-block</c> or <c>valid-tooltip d-block</c>.
    /// </summary>
    /// <param name="valid">Whether it is the message of a valid field ("Good!").</param>
    /// <param name="tooltip">Whether it is shown as a tooltip over the next field.</param>
    string ValidationFeedback(bool valid, bool tooltip = false);

    /// <summary>List of errors of <see cref="FormValidationSummary"/>: <c>mb-0 ps-3</c>.</summary>
    string ValidationSummaryList();

    /// <summary>
    /// Input group (<see cref="InputGroup"/>): <c>input-group</c>, plus <c>input-group-sm</c>/<c>-lg</c>,
    /// <c>flex-nowrap</c> if it must not wrap onto several lines, and <c>has-validation</c> if it holds the message inside.
    /// </summary>
    string InputGroup(Size size = Size.Medium, bool wrap = true, bool hasValidation = false);

    /// <summary>Text or icon attached to a control in an <see cref="InputGroup"/>: <c>input-group-text</c>.</summary>
    string InputGroupText();

    /// <summary>Container of <see cref="InputQuantity{TValue}"/>: <c>input-group flex-nowrap</c> plus the size.</summary>
    string QuantityGroup(Size size = Size.Medium);

    /// <summary>Minus and plus buttons of <see cref="InputQuantity{TValue}"/>: the secondary <see cref="ButtonVariant.Neutral"/> button with <c>px-3</c>.</summary>
    string QuantityButton(Size size = Size.Medium);

    /// <summary>Number field of <see cref="InputQuantity{TValue}"/>: <c>form-control text-center</c> plus the size.</summary>
    string QuantityInput(Size size = Size.Medium);

    /// <summary>Removes the browser's arrows from an <c>&lt;input type="number"&gt;</c>: <c>input-spin-none</c>.</summary>
    string InputSpinNone();

    // Confirmation dialog (#72)
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Group of the typed confirmation field of <see cref="ConfirmDialog"/> (label and control, separate from the message):
    /// <c>mt-3</c>. The label and control use <see cref="FormLabel"/> and <see cref="FormControl"/>.
    /// </summary>
    string ConfirmField();

    // Wizard (#24): Wizard and WizardStep, the step-by-step form.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>Container of <see cref="Wizard"/> (the <c>&lt;form&gt;</c>): a card, <c>card theme-wizard</c>.</summary>
    string Wizard();

    /// <summary>Header with the horizontal progress indicator: <c>card-header bg-body-highlight pt-3 pb-2 border-bottom-0</c>.</summary>
    string WizardHeader();

    /// <summary>Body with the steps: <c>card-body pt-4 pb-0</c>.</summary>
    string WizardBody();

    /// <summary>Footer with the navigation buttons: <c>card-footer border-top-0</c>.</summary>
    string WizardFooter();

    /// <summary>Row of the vertical wizard (indicator and steps): <c>row justify-content-between</c>.</summary>
    string WizardVerticalLayout();

    /// <summary>Column of the vertical indicator, on the right from the breakpoint: <c>col-md-3 order-md-1</c>.</summary>
    /// <param name="breakpoint">Breakpoint from which the indicator goes beside the steps.</param>
    string WizardVerticalNavColumn(Breakpoint breakpoint);

    /// <summary>Column of the steps in the vertical wizard: <c>col-md-8</c>.</summary>
    /// <param name="breakpoint">Breakpoint (the indicator's).</param>
    string WizardVerticalContentColumn(Breakpoint breakpoint);

    /// <summary>Scrollable container of the vertical indicator (on narrow screens it goes horizontal): <c>scrollbar mb-4</c>.</summary>
    string WizardVerticalNavScroll();

    /// <summary>
    /// List of steps (progress indicator): <c>nav justify-content-between nav-wizard</c>; vertical, also
    /// <c>flex-nowrap nav-wizard-vertical-md</c> (column from the breakpoint) and, with <paramref name="success"/>,
    /// <c>nav-wizard-success</c> (completed steps in green).
    /// </summary>
    /// <param name="vertical">Whether the indicator is in a column, beside the steps.</param>
    /// <param name="breakpoint">Breakpoint from which the vertical indicator is in a column.</param>
    /// <param name="success">Whether completed steps use the success color instead of the primary one.</param>
    string WizardNav(bool vertical, Breakpoint breakpoint, bool success);

    /// <summary>List item of the steps: <c>nav-item</c>.</summary>
    string WizardNavItem();

    /// <summary>
    /// Button of a step: <c>nav-link text-start fw-semibold</c> (vertical: <c>nav-link text-start py-0 py-md-3</c>;
    /// <c>text-start</c> because it is a <c>&lt;button&gt;</c> and not a link), plus <c>done</c> if the step is completed and <c>complete</c> if the next one is too (the line joining them). The state class
    /// <c>active</c> is set by the component.
    /// </summary>
    /// <param name="vertical">Whether the indicator is vertical.</param>
    /// <param name="breakpoint">Breakpoint of the vertical indicator.</param>
    /// <param name="done">Whether the step is completed.</param>
    /// <param name="complete">Whether the next step is completed too.</param>
    string WizardNavLink(bool vertical, Breakpoint breakpoint, bool done, bool complete);

    /// <summary>
    /// Content of a step's button (circle and title): <c>text-center d-inline-block</c>; vertical, also
    /// <c>d-md-flex align-items-center gap-3</c> (title beside the circle).
    /// </summary>
    string WizardNavLinkContent(bool vertical, Breakpoint breakpoint);

    /// <summary>Container of a step's circle (the line joining it to the next one): <c>nav-item-circle-parent</c>.</summary>
    string WizardStepCircleParent();

    /// <summary>Circle of a step with its icon or number: <c>nav-item-circle</c>.</summary>
    string WizardStepCircle();

    /// <summary>Icon (or number) of the step, hidden when completed if there is a check mark: <c>nav-item-icon</c>.</summary>
    string WizardStepIcon();

    /// <summary>Completed-step check mark (replaces the icon): <c>check-icon</c>.</summary>
    string WizardStepCheck();

    /// <summary>
    /// Title of a step: <c>d-none d-md-block mt-1 fs-9</c> (below the circle, hidden on narrow screens); in
    /// vertical, <c>nav-item-title fs-9 fs-xl-8</c>.
    /// </summary>
    string WizardStepTitle(bool vertical, Breakpoint breakpoint);

    /// <summary>"Optional" text below the title of an optional step: <c>d-block fw-normal fs-10</c>.</summary>
    string WizardStepOptional();

    /// <summary>Row of the navigation buttons: <c>d-flex pager wizard list-inline mb-0</c>.</summary>
    string WizardPager();

    /// <summary>Group of the buttons at the end of the row (skip and next): <c>flex-1 text-end</c>.</summary>
    string WizardPagerEnd();

    /// <summary>"Previous" button: <c>btn btn-link ps-0</c>.</summary>
    string WizardPreviousButton();

    /// <summary>"Skip" button of an optional step: <c>btn btn-link me-2</c>.</summary>
    string WizardSkipButton();

    /// <summary>"Next"/"Finish" button: <c>btn btn-primary px-6 px-sm-6</c>.</summary>
    string WizardNextButton();

    /// <summary>Icon of a navigation button: <c>me-1</c> at the start (previous) or <c>ms-1</c> at the end (next).</summary>
    /// <param name="end">Whether the icon goes after the text.</param>
    string WizardButtonIcon(bool end);

    // DatePicker (#22): DatePicker, DateRangePicker and DateCalendar, which replace flatpickr. The p4b-* classes are
    // defined by each theme (ph4blazor-compat.css in the Bootstrap theme).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>Container of <see cref="DatePicker{TValue}"/> and <see cref="DateRangePicker"/> (field, button and dialog): <c>p4b-datepicker position-relative</c>.</summary>
    string DatePicker();

    /// <summary>
    /// Text field of the picker, with room for the calendar button: the one of <see cref="FormInput"/> plus
    /// <c>p4b-datepicker-input</c>.
    /// </summary>
    string DatePickerInput(Size size = Size.Medium);

    /// <summary>
    /// Button that opens the calendar, inside the field at the end: <c>btn p4b-datepicker-toggle position-absolute top-0 end-0 h-100 px-3 py-0 text-body-tertiary</c>.
    /// </summary>
    string DatePickerToggle();

    /// <summary>Popup dialog with the calendar (<c>flatpickr-calendar</c>): <c>dropdown-menu p4b-datepicker-popup</c>.</summary>
    string DatePickerPopup();

    /// <summary>
    /// Inline picker (<c>inline</c> of flatpickr: calendar, time and footer always visible, with border and background):
    /// <c>p4b-datepicker-inline</c>.
    /// </summary>
    string DatePickerInline();

    /// <summary>Time row (<c>flatpickr-time</c>): <c>p4b-datepicker-time</c>.</summary>
    string DatePickerTime();

    /// <summary>Hours or minutes field: <c>p4b-datepicker-time-input</c>.</summary>
    string DatePickerTimeInput();

    /// <summary>Separator between hours and minutes (":"): <c>p4b-datepicker-time-separator</c>.</summary>
    string DatePickerTimeSeparator();

    /// <summary>AM/PM button (12-hour clocks, <c>flatpickr-am-pm</c>): <c>p4b-datepicker-meridiem</c>.</summary>
    string DatePickerMeridiem();

    /// <summary>Footer of the dialog with "Today" and "Clear": <c>p4b-datepicker-footer</c>.</summary>
    string DatePickerFooter();

    /// <summary>Footer buttons: the small primary <see cref="ButtonVariant.Link"/> button.</summary>
    string DatePickerFooterButton();

    /// <summary>
    /// Calendar (<see cref="DateCalendar"/>): <c>p4b-calendar</c>; loose on the page (not inside the dialog), with
    /// its own border and background: plus <c>p4b-calendar-inline</c>.
    /// </summary>
    /// <param name="inline">Whether it is on the page and not inside the popup dialog.</param>
    string DateCalendar(bool inline = false);

    /// <summary>Calendar header with the month and the arrows (<c>flatpickr-months</c>): <c>p4b-calendar-header</c>.</summary>
    string DateCalendarHeader();

    /// <summary>Previous and next month buttons (<c>flatpickr-prev-month</c>/<c>-next-month</c>): <c>p4b-calendar-nav</c>.</summary>
    string DateCalendarNavButton();

    /// <summary>Month and year shown (<c>flatpickr-current-month</c>): <c>p4b-calendar-title</c>.</summary>
    string DateCalendarTitle();

    /// <summary>Year field (<c>cur-year</c>): <c>p4b-calendar-year</c>.</summary>
    string DateCalendarYear();

    /// <summary>Table of the days (<c>flatpickr-days</c>): <c>p4b-calendar-grid</c>.</summary>
    string DateCalendarGrid();

    /// <summary>Header of each weekday (<c>flatpickr-weekday</c>): <c>p4b-calendar-weekday</c>.</summary>
    string DateCalendarWeekday();

    /// <summary>
    /// Calendar day (<c>flatpickr-day</c>): <c>p4b-calendar-day</c> plus one class per state
    /// (<c>p4b-calendar-day-today</c>, <c>-selected</c>, <c>-range-start</c>, <c>-range-end</c>, <c>-in-range</c>,
    /// <c>-outside</c>, <c>-weekend</c>, <c>-disabled</c>).
    /// </summary>
    string DateCalendarDay(DateCalendarDayState state);

    // ---------------------------------------------------------------------------------------------------
    // FileDropZone, Rating and RangeSlider (#23): they replace dropzone, rater-js and nouislider. p4b-* classes defined
    // by each theme.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a <see cref="FileDropZone"/>: <c>p4b-dropzone</c> plus <c>p4b-dropzone-list</c> or
    /// <c>p4b-dropzone-image</c>, <c>p4b-dropzone-drag-over</c> while files are dragged over it, and
    /// <c>p4b-dropzone-disabled</c>.
    /// </summary>
    string FileDropZone(FileDropZoneVariant variant, bool dragOver = false, bool disabled = false);

    /// <summary>
    /// The <c>&lt;input type="file"&gt;</c> of <see cref="FileDropZone"/>, transparent and stretched over the zone to
    /// receive the click and the dropped files: <c>p4b-dropzone-input</c>.
    /// </summary>
    string FileDropZoneInput();

    /// <summary>Dashed box with the message ("Drop your files here"): <c>p4b-dropzone-message</c>.</summary>
    string FileDropZoneMessage();

    /// <summary>Icon of the message (the cloud): <c>p4b-dropzone-icon me-2</c>.</summary>
    string FileDropZoneIcon();

    /// <summary>List of files (<c>&lt;ul&gt;</c>): <c>list-unstyled m-0 d-flex flex-column</c>.</summary>
    string FileDropZoneFiles();

    /// <summary>
    /// One file in the list: <c>p4b-dropzone-file d-flex align-items-center mt-3 pb-3 border-bottom px-2</c> (a theme
    /// may add <c>border-translucent</c>) and <c>p4b-dropzone-file-error</c> if it failed or was rejected.
    /// </summary>
    string FileDropZoneFile(FileUploadStatus status);

    /// <summary>Thumbnail frame: <c>border p-2 rounded-2 me-2 flex-shrink-0</c>.</summary>
    string FileDropZoneThumbnailFrame();

    /// <summary>Thumbnail (2 rem image or file icon): <c>p4b-dropzone-thumbnail rounded-2</c>.</summary>
    string FileDropZoneThumbnail();

    /// <summary>Column with the name, size, progress and error of a file: <c>flex-grow-1</c>.</summary>
    string FileDropZoneFileBody();

    /// <summary>Row with the size and the progress bar: <c>d-flex align-items-center</c>.</summary>
    string FileDropZoneFileMeta();

    /// <summary>File name: <c>d-block h6 mb-1 text-break</c>.</summary>
    string FileDropZoneFileName();

    /// <summary>File size: <c>mb-0 small text-body-secondary lh-1</c> (a theme may use <c>fs-9 text-body-quaternary</c>).</summary>
    string FileDropZoneFileSize();

    /// <summary>Native progress bar (<c>&lt;progress&gt;</c>, without <c>style</c> attributes): <c>p4b-dropzone-progress ms-3</c>.</summary>
    string FileDropZoneProgress();

    /// <summary>File error message: <c>d-block small text-danger</c> (a theme may use <c>fs-10</c>).</summary>
    string FileDropZoneError();

    /// <summary>Button to remove or cancel a file: <c>btn btn-link btn-sm text-body-secondary</c> (a theme may use <c>text-body-quaternary</c>).</summary>
    string FileDropZoneFileButton();

    /// <summary>Frame of the image chosen in the <see cref="FileDropZoneVariant.Image"/> variant: <c>p4b-dropzone-image-frame position-relative rounded-2</c>.</summary>
    string FileDropZoneImageFrame();

    /// <summary>Image chosen in the <see cref="FileDropZoneVariant.Image"/> variant: <c>rounded-2 w-100 h-100 object-fit-cover</c>.</summary>
    string FileDropZoneImagePreview();

    /// <summary>
    /// Buttons over the chosen image (change, at the start; remove, at the end):
    /// <c>btn border-0 position-absolute top-0 bg-black bg-opacity-50 text-white mt-3 px-3</c> plus <c>start-0 ms-3</c> or
    /// <c>end-0 me-3</c> and the <c>z-index</c> (<c>z-3</c>; a theme may use <c>z-5</c>).
    /// </summary>
    /// <param name="end">Whether it goes at the end (remove) or at the start (change).</param>
    string FileDropZoneImageButton(bool end);

    /// <summary>
    /// Container of a <see cref="Rating{TValue}"/>: <c>p4b-rating</c> plus <c>p4b-rating-sm</c>/<c>p4b-rating-lg</c> and
    /// <c>p4b-rating-readonly</c>.
    /// </summary>
    string Rating(Size size = Size.Medium, bool readOnly = false);

    /// <summary>One star: <c>p4b-rating-star</c> plus <c>p4b-rating-star-half</c> or <c>p4b-rating-star-full</c>.</summary>
    string RatingStar(RatingStarFill fill);

    /// <summary>
    /// Icon of a star: <c>p4b-rating-icon</c> plus <c>p4b-rating-icon-empty</c> (the background one) or
    /// <c>p4b-rating-icon-filled</c> (the filled one, clipped in half for a half star).
    /// </summary>
    string RatingIcon(bool filled);

    /// <summary>Hidden radio of each value (accessible and with the native radio keyboard support): <c>p4b-rating-input</c>.</summary>
    string RatingInput();

    /// <summary>
    /// Label of the radio, the area that is clicked: <c>p4b-rating-hit</c> (the whole star) or, with half stars,
    /// <c>p4b-rating-hit p4b-rating-hit-start</c>/<c>p4b-rating-hit-end</c>.
    /// </summary>
    /// <param name="half">Whether it covers half a star.</param>
    /// <param name="end">With <paramref name="half"/>, whether it is the second half.</param>
    string RatingHit(bool half, bool end);

    /// <summary>Container of the native radios of <see cref="Rating{TValue}"/> in Static SSR: <c>p4b-rating-native</c>.</summary>
    string RatingNative();

    /// <summary>
    /// Container of a <see cref="RangeSlider{TValue}"/>: <c>p4b-range-slider</c> plus the color
    /// (<c>p4b-range-slider-primary</c>…, theme colors only), the track (<c>p4b-range-slider-slim</c>,
    /// <c>-medium</c>, <c>-large</c>), the shape of the handles (<c>p4b-range-slider-handle-circle</c>,
    /// <c>-square</c>), <c>p4b-range-slider-handle-solid</c> and <c>p4b-range-slider-double</c>.
    /// </summary>
    string RangeSlider(Color color = Color.Primary, RangeSliderTrack track = RangeSliderTrack.Default,
        RangeSliderHandle handle = RangeSliderHandle.Default, bool solidHandle = false, bool dual = false);

    /// <summary>Slider track (background): <c>p4b-range-slider-rail</c>.</summary>
    string RangeSliderRail();

    /// <summary>Selected span (from the start, or from the lower handle to the upper one): <c>p4b-range-slider-connect</c>.</summary>
    string RangeSliderConnect();

    /// <summary>
    /// <c>&lt;input type="range"&gt;</c> native to each handle, overlaid on the track: <c>p4b-range-slider-input</c> plus
    /// <c>p4b-range-slider-input-upper</c> on the upper one.
    /// </summary>
    string RangeSliderInput(bool upper);

    /// <summary>
    /// Value over a handle (on hover, drag or focus): <c>p4b-range-slider-tooltip</c> plus
    /// <c>p4b-range-slider-tooltip-lower</c>/<c>-upper</c>.
    /// </summary>
    string RangeSliderTooltip(bool upper);

    /// <summary>Row of marks below the track: <c>p4b-range-slider-marks</c>.</summary>
    string RangeSliderMarks();

    /// <summary>One mark with its text: <c>p4b-range-slider-mark</c>.</summary>
    string RangeSliderMark();

    /// <summary>
    /// Container of the native <c>&lt;input type="range"&gt;</c> elements of <see cref="RangeSlider{TValue}"/> in Static SSR:
    /// <c>p4b-range-slider-native</c> (each one with <see cref="FormRange"/>).
    /// </summary>
    string RangeSliderNative();

    // Select and MultiSelect (#21): Select<TItem, TValue> and MultiSelect<TItem, TValue>, the searchable list that replaces
    // choices.js. p4b-select-* classes: defined by each theme (ph4blazor-compat.css in the Bootstrap).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of <see cref="Select{TItem, TValue}"/> and <see cref="MultiSelect{TItem, TValue}"/> (the <c>.choices</c> of
    /// Choices.js): <c>p4b-select</c>, plus <c>p4b-select-multiple</c>, <c>p4b-select-open</c> with the list open and
    /// <c>p4b-select-disabled</c> if it is disabled.
    /// </summary>
    /// <param name="multiple">Whether it is multiple selection (tags).</param>
    /// <param name="open">Whether the options list is open.</param>
    /// <param name="disabled">Whether the control is disabled.</param>
    string Select(bool multiple = false, bool open = false, bool disabled = false);

    /// <summary>
    /// Box of the control with the value or the tags and the search field (the <c>.choices__inner</c> of Choices.js,
    /// here with the <c>form-select</c> classes): <c>form-select p4b-select-control</c> plus <c>form-select-sm</c>/<c>-lg</c>.
    /// </summary>
    string SelectControl(Size size = Size.Medium);

    /// <summary>Search field inside the box (<c>role="combobox"</c>, <c>.choices__input</c>): <c>p4b-select-search</c>.</summary>
    string SelectSearch();

    /// <summary>Tag of a value chosen in <see cref="MultiSelect{TItem, TValue}"/> (<c>.choices__item</c> of the multiple list): <c>p4b-select-tag</c>.</summary>
    string SelectTag();

    /// <summary>Button to remove a tag (<c>.choices__button</c>): <c>p4b-select-tag-remove</c>.</summary>
    string SelectTagRemove();

    /// <summary>Button to clear the value of <see cref="Select{TItem, TValue}"/> with <c>Clearable</c>: <c>p4b-select-clear</c>.</summary>
    string SelectClear();

    /// <summary>Dropdown with the options and their states (<c>.choices__list--dropdown</c>): <c>p4b-select-menu</c> (visible inside an open <see cref="Select(bool, bool, bool)"/>).</summary>
    string SelectMenu();

    /// <summary>Scrollable list of options (<c>role="listbox"</c>): <c>p4b-select-list</c>.</summary>
    string SelectList();

    /// <summary>Group of options (<c>role="group"</c>, <c>.choices__group</c>): <c>p4b-select-group</c>.</summary>
    string SelectGroup();

    /// <summary>Title of an options group (<c>.choices__heading</c>): <c>p4b-select-group-header</c>.</summary>
    string SelectGroupHeader();

    /// <summary>
    /// Option in the list (<c>role="option"</c>, <c>.choices__item--choice</c>): <c>p4b-select-option</c>, plus
    /// <c>p4b-select-option-active</c> on the active option with the keyboard or pointer (<c>is-highlighted</c>),
    /// <c>p4b-select-option-selected</c> if it is chosen and <c>p4b-select-option-disabled</c> if it cannot be chosen.
    /// </summary>
    string SelectOption(bool active = false, bool selected = false, bool disabled = false);

    /// <summary>Status text of the dropdown ("Searching…", "No results", <c>.has-no-results</c>): <c>p4b-select-status</c>.</summary>
    string SelectStatus();

    // Differences (#69): DiffView and MergeView. Own p4b-diff-*/p4b-merge-* classes defined by each theme
    // (ph4blazor-compat.css in the Bootstrap)
    // with colors from the theme variables (light and dark).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a <see cref="DiffView"/>: <c>p4b-diff</c> plus <c>p4b-diff-split</c> (side by side) or
    /// <c>p4b-diff-unified</c>, and <c>p4b-diff-no-numbers</c> without line numbers.
    /// </summary>
    string DiffView(DiffViewMode mode, bool lineNumbers = true);

    /// <summary>Container of a <see cref="MergeView"/>: <c>p4b-diff p4b-merge</c> (and <c>p4b-diff-no-numbers</c> without line numbers).</summary>
    string MergeView(bool lineNumbers = true);

    /// <summary>Top bar with the summary, the view switch and the custom content: <c>p4b-diff-toolbar</c>.</summary>
    string DiffToolbar();

    /// <summary>Summary of added and removed lines: <c>p4b-diff-stats</c>.</summary>
    string DiffStats();

    /// <summary>Counter of the summary: <c>p4b-diff-stat</c> plus <c>p4b-diff-stat-inserted</c> or <c>p4b-diff-stat-deleted</c>.</summary>
    string DiffStat(bool inserted);

    /// <summary>Row of column headers: <c>p4b-diff-header</c>.</summary>
    string DiffHeader();

    /// <summary>Header of a column (title, author and date): <c>p4b-diff-header-cell</c>.</summary>
    string DiffHeaderCell();

    /// <summary>Title of a column's header: <c>p4b-diff-header-title fw-semibold</c>.</summary>
    string DiffHeaderTitle();

    /// <summary>Author and date in a column's header: <c>p4b-diff-header-meta small text-body-secondary</c>.</summary>
    string DiffHeaderMeta();

    /// <summary>
    /// Body with the lines: <c>p4b-diff-body</c>, plus <c>p4b-diff-body-scroll</c> with a maximum height and its own scrolling
    /// (for <c>Virtualize</c>; height in the CSS variable <c>--p4b-diff-max-height</c>).
    /// </summary>
    string DiffBody(bool scrollable = false);

    /// <summary>One row of lines (grid with number, marker and code per column): <c>p4b-diff-row</c>.</summary>
    string DiffRow();

    /// <summary>Line number: <c>p4b-diff-num</c> plus <c>p4b-diff-num-{state}</c> (except <see cref="DiffCellKind.Unchanged"/>).</summary>
    string DiffLineNumber(DiffCellKind kind);

    /// <summary>
    /// Line marker (<c>+</c>, <c>-</c>, <c>!</c>…; the state is not shown by color alone): <c>p4b-diff-marker</c>
    /// plus <c>p4b-diff-marker-{state}</c>.
    /// </summary>
    string DiffMarker(DiffCellKind kind);

    /// <summary>
    /// Line code: <c>p4b-diff-code</c> plus <c>p4b-diff-code-deleted</c>, <c>-inserted</c>, <c>-empty</c>,
    /// <c>-conflict</c> or <c>-discarded</c>.
    /// </summary>
    string DiffCode(DiffCellKind kind);

    /// <summary>
    /// Changed words inside a line (<c>&lt;del&gt;</c>/<c>&lt;ins&gt;</c>): <c>p4b-diff-word</c> plus
    /// <c>p4b-diff-word-inserted</c> or <c>p4b-diff-word-deleted</c>.
    /// </summary>
    string DiffWord(bool inserted);

    /// <summary>Collapsed span of equal lines (context): <c>p4b-diff-gap</c>.</summary>
    string DiffGap();

    /// <summary>Button (or <c>&lt;summary&gt;</c> in Static SSR) that expands a collapsed span: <c>p4b-diff-gap-toggle</c>.</summary>
    string DiffGapToggle();

    /// <summary>Message when there are no differences: <c>p4b-diff-empty text-body-secondary</c>.</summary>
    string DiffEmpty();

    /// <summary>
    /// Bar of a <see cref="MergeView"/> conflict with its name and the buttons to choose: <c>p4b-merge-toolbar</c>
    /// plus <c>p4b-merge-toolbar-resolved</c> when it is resolved.
    /// </summary>
    string MergeToolbar(bool resolved);

    /// <summary>Name of the conflict in its bar ("Conflict 1 of 3"): <c>p4b-merge-toolbar-label</c>.</summary>
    string MergeToolbarLabel();

    /// <summary>Merge status (conflicts left to resolve): <c>p4b-merge-status</c> plus <c>text-success</c> if all are resolved.</summary>
    string MergeStatus(bool resolved);

    /// <summary>Panel with the merged text: <c>p4b-merge-result</c>.</summary>
    string MergeResult();

    /// <summary>Title of the result panel: <c>p4b-merge-result-title fw-semibold</c>.</summary>
    string MergeResultTitle();

    /// <summary>Merged text (<c>&lt;pre&gt;</c>): <c>p4b-merge-result-code</c>.</summary>
    string MergeResultCode();

    // Visualization (#32)
    // Timeline, TreeView, StatCard, EmptyState, SectionTitle, CountUp and TypedText. The p4b-* classes are defined by each
    // theme (ph4blazor-compat.css in the Bootstrap).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Vertical timeline (<see cref="Timeline"/>): <c>p4b-timeline</c> (a theme may use <c>timeline-basic p4b-timeline</c>).
    /// <c>p4b-timeline</c> hides the bar of the last item and removes its bottom margin.
    /// </summary>
    string Timeline();

    /// <summary>Timeline item (<see cref="TimelineItem"/>): <c>p4b-timeline-item</c> (a theme may use <c>timeline-item</c>).</summary>
    string TimelineItem();

    /// <summary>Row of the item with the marker and the body: <c>row g-3</c>.</summary>
    string TimelineItemRow();

    /// <summary>Marker column (icon and bar): <c>col-auto</c>.</summary>
    string TimelineMarkerColumn();

    /// <summary>
    /// Marker with the icon and the bar that joins it to the next one: <c>p4b-timeline-marker position-relative</c> (a theme may use
    /// <c>timeline-item-bar position-relative</c>).
    /// </summary>
    string TimelineMarker();

    /// <summary>
    /// Icon box: <c>p4b-timeline-icon</c> (a theme may use <c>icon-item icon-item-md border border-translucent</c>).
    /// </summary>
    string TimelineIcon();

    /// <summary>Icon inside the box: <c>fs-9</c> plus the text color (<c>text-success</c>…) if given.</summary>
    string TimelineIconContent(Color? color = null);

    /// <summary>
    /// Dashed bar to the next item: <c>p4b-timeline-bar</c> (a theme may use
    /// <c>timeline-bar border-end border-dashed</c>).
    /// </summary>
    string TimelineBar();

    /// <summary>Body column (title, time, author and content): <c>col</c>.</summary>
    string TimelineBodyColumn();

    /// <summary>Body header, with the title on one side and the time on the other: <c>d-flex justify-content-between</c>.</summary>
    string TimelineHeader();

    /// <summary>Group of the title and what goes beside it (an attached file…): <c>d-flex mb-2</c>.</summary>
    string TimelineTitleGroup();

    /// <summary>
    /// Item title: <c>lh-sm mb-0 me-2 text-body-secondary p4b-timeline-title</c> (a theme may use
    /// <c>timeline-item-title</c> instead of <c>p4b-timeline-title</c>).
    /// </summary>
    string TimelineTitle();

    /// <summary>
    /// Item time: <c>text-body-quaternary fs-9 mb-0 text-nowrap p4b-timeline-time</c> (a theme may add
    /// <c>timeline-time</c>).
    /// </summary>
    string TimelineTime();

    /// <summary>Icon before the time: <c>me-1</c>.</summary>
    string TimelineTimeIcon();

    /// <summary>Secondary line below the title (author, "by …"): <c>h6 fs-10 fw-normal mb-3</c>.</summary>
    string TimelineByline();

    /// <summary>
    /// Item content: <c>fs-9 text-body-secondary mb-5 p4b-timeline-content</c> (a theme may add
    /// <c>w-sm-60</c>; in Bootstrap the width is limited by <c>p4b-timeline-content</c>).
    /// </summary>
    string TimelineContent();

    /// <summary>
    /// Tree (<see cref="TreeView{TItem}"/>, the root list): <c>p4b-treeview</c> (a theme may use <c>treeview p4b-treeview</c>).
    /// </summary>
    string TreeView();

    /// <summary>
    /// List of a node's children (<c>role="group"</c>): <c>p4b-treeview-group</c> (a theme may use
    /// <c>treeview-list treeview-border p4b-treeview-group</c>, with the dashed line on the left).
    /// </summary>
    string TreeViewGroup();

    /// <summary>Tree node (<c>role="treeitem"</c>): <c>p4b-treeview-item</c> (a theme may use <c>treeview-list-item p4b-treeview-item</c>).</summary>
    string TreeViewItem();

    /// <summary>
    /// Row of a node (what is clicked): <c>p4b-treeview-row</c>, plus <c>p4b-treeview-toggle</c> if it has children (with the
    /// arrow), <c>p4b-treeview-expanded</c> if it is expanded and <c>p4b-treeview-selected</c> if it is chosen. A theme
    /// may also add <c>treeview-item</c> to the leaves.
    /// </summary>
    /// <param name="expandable">Whether the node has children.</param>
    /// <param name="expanded">Whether it is expanded.</param>
    /// <param name="selected">Whether it is selected.</param>
    string TreeViewRow(bool expandable, bool expanded = false, bool selected = false);

    /// <summary>
    /// <c>&lt;summary&gt;</c> of a node with children in Static SSR (the tree falls back to <c>&lt;details&gt;</c>):
    /// <c>p4b-treeview-summary</c> (without the native marker; the arrow rotates with <c>[open]</c>).
    /// </summary>
    string TreeViewSummary();

    /// <summary>Text of the node (icon, name and whatever goes at the end): <c>p4b-treeview-text</c> (a theme may use <c>treeview-text text-nowrap</c>).</summary>
    string TreeViewText();

    /// <summary>Icon of the node: <c>p4b-treeview-icon</c> (a theme may use <c>treeview-icon</c>).</summary>
    string TreeViewIcon();

    /// <summary>Checkbox of a node with <see cref="TreeViewSelectionMode.Multiple"/>: <c>form-check-input p4b-treeview-check</c>.</summary>
    string TreeViewCheckbox();

    /// <summary>Round counter at the end of the node (for the template): <c>p4b-treeview-badge</c> (a theme may use <c>treeview-badge</c>).</summary>
    string TreeViewBadge();

    /// <summary>Color dot at the end of the node (for the template): <c>p4b-treeview-dot bg-danger</c> (a theme may use <c>treeview-dot bg-danger</c>).</summary>
    string TreeViewDot(Color color);

    /// <summary>
    /// Root of a <see cref="StatCard"/>: <c>card h-100</c> (<see cref="StatCardLayout.Card"/>),
    /// <c>d-flex align-items-center</c> (<see cref="StatCardLayout.Inline"/>) or <c>text-center</c>
    /// (<see cref="StatCardLayout.Centered"/>).
    /// </summary>
    string StatCard(StatCardLayout layout);

    /// <summary>Card body (only <see cref="StatCardLayout.Card"/>): <c>card-body</c>.</summary>
    string StatCardBody();

    /// <summary>
    /// Card header, with the title and the period on one side and the value on the other (only
    /// <see cref="StatCardLayout.Card"/>): <c>d-flex justify-content-between</c>.
    /// </summary>
    string StatCardHeader();

    /// <summary>
    /// Icon: <c>me-2</c> (before the title in the card), <c>flex-shrink-0 me-3</c> (inline) or <c>d-inline-block fs-5
    /// lh-1</c> (centered), plus the text color if given.
    /// </summary>
    string StatCardIcon(StatCardLayout layout, Color? color = null);

    /// <summary>
    /// Title (what it measures): <c>h5 mb-1</c> (card), <c>text-body-secondary fs-9 mb-0</c> (inline) or <c>fs-9 mb-0</c>
    /// (centered).
    /// </summary>
    string StatCardTitle(StatCardLayout layout);

    /// <summary>Value (the figure): <c>h4 mb-0</c> (card and inline) or <c>h1 fs-5 pt-3</c> (centered).</summary>
    string StatCardValue(StatCardLayout layout);

    /// <summary>Period or comparison ("Last 7 days"): <c>h6 text-body-tertiary mb-0</c> (card) or <c>text-body-tertiary fs-10 mb-0</c>.</summary>
    string StatCardSubtitle(StatCardLayout layout);

    /// <summary>
    /// Trend next to the title ("+26.5 %"): the <see cref="BadgeVariant.Soft"/> pill badge of the color
    /// (<see cref="Badge(BadgeVariant, Color, bool)"/>) plus <c>fs-10 ms-2</c>.
    /// </summary>
    string StatCardTrend(Color color);

    /// <summary>Container of an <see cref="EmptyState"/>: <c>text-center py-5</c>.</summary>
    string EmptyState();

    /// <summary>Icon of the empty state: <c>d-inline-block mb-3 fs-1 lh-1 text-body-quaternary</c>.</summary>
    string EmptyStateIcon();

    /// <summary>
    /// Illustration of the empty state: <c>img-fluid mb-4 p4b-empty-state-image</c> plus <see cref="ColorSchemeImage(bool)"/>
    /// if there is a version for each scheme.
    /// </summary>
    /// <param name="dark">Whether it is the dark version; <see langword="null"/> if it is the only one.</param>
    string EmptyStateImage(bool? dark = null);

    /// <summary>Title of the empty state: <c>h4 mb-2</c>.</summary>
    string EmptyStateTitle();

    /// <summary>Description of the empty state: <c>text-body-tertiary mb-0 mx-auto p4b-empty-state-text</c> (limited line width).</summary>
    string EmptyStateDescription();

    /// <summary>Actions of the empty state (buttons, links): <c>d-flex flex-wrap justify-content-center gap-2 mt-4</c>.</summary>
    string EmptyStateActions();

    /// <summary>Section title (<see cref="SectionTitle"/>): <c>d-flex</c>.</summary>
    string SectionTitle();

    /// <summary>Icon of the section title: <c>me-2</c> (a theme may use <c>me-2 ms-n1</c>, like a <c>fa-stack</c>).</summary>
    string SectionTitleIcon();

    /// <summary>Column with the heading and the subtitle: <c>col</c>.</summary>
    string SectionTitleBody();

    /// <summary>Heading: <c>mb-0 text-primary position-relative fw-bold</c> (with the given color).</summary>
    string SectionTitleHeading(Color color);

    /// <summary>Heading text, with a background to cover the line: <c>bg-body pe-2</c>.</summary>
    string SectionTitleText();

    /// <summary>
    /// Line that crosses the header behind the text:
    /// <c>border border-primary position-absolute top-50 translate-middle-y w-100 start-0 z-n1</c> (with the given color).
    /// </summary>
    string SectionTitleLine(Color color);

    /// <summary>Subtitle of the section title: <c>mb-0</c>.</summary>
    string SectionTitleSubtitle();

    /// <summary>Figure of <see cref="CountUp"/>: <c>p4b-count-up</c> (fixed-width digits so it does not jump while counting).</summary>
    string CountUp();

    /// <summary>Text of <see cref="TypedText"/>: <c>p4b-typed-text</c>.</summary>
    string TypedText();

    /// <summary>Cursor of <see cref="TypedText"/>: <c>p4b-typed-cursor</c> (blinks unless <c>prefers-reduced-motion</c> is set).</summary>
    string TypedTextCursor();

    // Tables (#31): Table (Bootstrap HTML tables) and DataTable<TItem>, which replaces list.js, bulk-select.js and
    // advance-ajax-table.js. The p4b-data-table-* classes are defined by each theme (ph4blazor-compat.css in the
    // Bootstrap.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// <c>&lt;table&gt;</c> classes (<see cref="Phydelta.Ph4Blazor.Table"/> and <see cref="DataTable{TItem}"/>):
    /// <c>table</c> plus the color variant (<c>table-dark</c>, <c>table-primary</c>…), <c>table-striped</c>,
    /// <c>table-striped-columns</c>, <c>table-hover</c>, <c>table-bordered</c>, <c>table-borderless</c> and
    /// <c>table-sm</c>.
    /// </summary>
    /// <param name="color">Color variant of the whole table, or <see langword="null"/> for the normal one.</param>
    /// <param name="striped">Striped rows.</param>
    /// <param name="stripedColumns">Striped columns.</param>
    /// <param name="hover">Highlights the row under the pointer.</param>
    /// <param name="bordered">Borders on all sides of the cells.</param>
    /// <param name="borderless">No borders.</param>
    /// <param name="small">Compact (half the padding).</param>
    string Table(Color? color = null, bool striped = false, bool stripedColumns = false, bool hover = false,
        bool bordered = false, bool borderless = false, bool small = false);

    /// <summary>
    /// Wrapper with horizontal scrolling: <c>table-responsive</c> or, up to a breakpoint,
    /// <c>table-responsive-md</c>… (a theme may add <c>scrollbar</c>).
    /// </summary>
    /// <param name="breakpoint">Up to which width it scrolls; <see cref="Breakpoint.ExtraSmall"/>, always.</param>
    string TableResponsive(Breakpoint breakpoint = Breakpoint.ExtraSmall);

    /// <summary>Color variant of a row or cell: <c>table-primary</c>, <c>table-dark</c>…</summary>
    string TableVariant(Color color);

    /// <summary>Highlighted row or cell: <c>table-active</c>.</summary>
    string TableActive();

    /// <summary>Table title above it (the <c>&lt;caption&gt;</c> goes below by default): <c>caption-top</c>.</summary>
    string TableCaptionTop();

    /// <summary>
    /// Container of <see cref="DataTable{TItem}"/> (the <c>[data-list]</c> of list.js): <c>p4b-data-table</c>, plus
    /// <c>p4b-data-table-loading</c> while data is loaded with rows already painted (dims them).
    /// </summary>
    /// <param name="loading">Whether it is loading data.</param>
    string DataTable(bool loading = false);

    /// <summary>
    /// Classes that <see cref="DataTable{TItem}"/> adds to those of <see cref="Table"/> on its <c>&lt;table&gt;</c>: <c>mb-0</c>
    /// (a theme may use <c>fs-9 mb-0</c>).
    /// </summary>
    string DataTableTable();

    /// <summary>Bar above the table (search, actions and bulk actions): <c>d-flex flex-wrap align-items-center gap-2 mb-3</c>.</summary>
    string DataTableToolbar();

    /// <summary>Bulk actions, visible with rows selected (the <c>#bulk-select-actions</c> of bulk-select.js): <c>d-flex align-items-center gap-2 ms-auto</c>.</summary>
    string DataTableBulkActions();

    /// <summary>
    /// Header cell of a column: <c>align-middle text-nowrap</c> (a theme may use <c>white-space-nowrap</c>) plus
    /// <c>text-center</c>/<c>text-end</c>.
    /// </summary>
    string DataTableHeaderCell(Alignment alignment = Alignment.Start);

    /// <summary>Data cell (also the column filter's): <c>align-middle</c> plus <c>text-center</c>/<c>text-end</c>.</summary>
    string DataTableCell(Alignment alignment = Alignment.Start);

    /// <summary>
    /// Sort button (or link) of a header (the <c>.sort[data-sort]</c> of list.js, with arrows):
    /// <c>p4b-data-table-sort</c> plus <c>p4b-data-table-sort-asc</c>/<c>p4b-data-table-sort-desc</c> on the sorted column.
    /// ordenada.
    /// </summary>
    /// <param name="direction">Direction of the column, or <see langword="null"/> if it is not sorted.</param>
    string DataTableSortButton(DataTableSortDirection? direction = null);

    /// <summary>Sort order number of a column when sorting by several: <c>p4b-data-table-sort-order</c>.</summary>
    string DataTableSortOrder();

    /// <summary>
    /// Cell of the selection checkbox (header and rows): <c>p4b-data-table-check align-middle</c> (a theme may add
    /// <c>fs-9 ps-0</c>).
    /// </summary>
    string DataTableCheckCell();

    /// <summary>Wrapper of the selection checkbox: <c>form-check mb-0</c> (a theme may add <c>fs-8</c>).</summary>
    string DataTableCheck();

    /// <summary>
    /// Cell that spans the whole row for the loading and empty states (the <c>.fallback</c> of list.js):
    /// <c>text-center text-body-secondary py-4</c> (a theme may use <c>text-body-tertiary py-5</c>).
    /// </summary>
    string DataTableStatus();

    /// <summary>Footer with the summary and the pagination: <c>d-flex flex-wrap align-items-center justify-content-between gap-2 pt-3</c>.</summary>
    string DataTableFooter();

    /// <summary>Summary "1 to 5 of 43 items" (<c>[data-list-info]</c>): <c>mb-0 small</c> (a theme may use <c>mb-0 fs-9</c>).</summary>
    string DataTableInfo();

    /// <summary>
    /// "View all"/"View less" link of the summary (<c>[data-list-view]</c>): <c>btn btn-link p-0 align-baseline fw-semibold</c>
    /// (a theme may add <c>fs-9</c>).
    /// </summary>
    string DataTableViewAll();

    /// <summary>Classes of the <see cref="Pagination"/> list in the footer: <c>mb-0</c>.</summary>
    string DataTablePagination();

    // ---------------------------------------------------------------------------------------------------
    // Sortable (#33): SortableList<TItem> and SortableHandle, the drag and drop that replaces SortableJS
    // (lists and kanban boards). p4b-sortable-* classes: defined by each theme (ph4blazor-compat.css in the
    // Bootstrap).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a <see cref="SortableList{TItem}"/>: <c>p4b-sortable p4b-sortable-vertical</c> (or
    /// <c>-horizontal</c>), plus <c>p4b-sortable-empty</c> with no items (a minimum height to be able to drop into it).
    /// </summary>
    /// <param name="orientation">Layout of the items.</param>
    /// <param name="empty">Whether the list has no items.</param>
    string SortableList(Orientation orientation, bool empty = false);

    /// <summary>
    /// Item of a <see cref="SortableList{TItem}"/> (the <c>.sortable-item-wrapper</c> of a board): <c>p4b-sortable-item</c>,
    /// plus <c>p4b-sortable-item-draggable</c> if it is dragged from any point (hand cursor, no text selection) and the state class:
    /// <c>p4b-sortable-ghost</c> (<see cref="SortableItemState.Ghost"/>),
    /// <c>p4b-sortable-grabbed</c> (<see cref="SortableItemState.Grabbed"/>) or <c>p4b-sortable-hidden</c>
    /// (<see cref="SortableItemState.Hidden"/>).
    /// </summary>
    /// <param name="state">State of the item during a drag.</param>
    /// <param name="draggable">Whether the whole item is the drag area (no handle, with interactivity and enabled).</param>
    string SortableItem(SortableItemState state = SortableItemState.Normal, bool draggable = false);

    /// <summary>
    /// Drag handle of an item (<see cref="SortableHandle"/>): <c>p4b-sortable-handle</c> with the secondary text color,
    /// plus <c>p4b-sortable-handle-static</c> when it cannot be dragged (Static SSR, item or list
    /// disabled).
    /// </summary>
    /// <param name="interactive">Whether the handle can be used.</param>
    string SortableHandle(bool interactive = true);

    /// <summary>
    /// Copy of the item that follows the pointer while dragging (the <c>.sortable-drag</c> of SortableJS), which is
    /// added to the <c>body</c>: <c>p4b-sortable-mirror</c> (fixed, on top of everything, slightly rotated).
    /// </summary>
    string SortableMirror();

    /// <summary>
    /// Class of the <c>body</c> during a pointer drag (<c>.sortable-dragging</c>: closed hand cursor
    /// across the whole page): <c>p4b-sortable-dragging</c>.
    /// </summary>
    string SortableDragging();

    // ---------------------------------------------------------------------------------------------------
    // Rich text editor (#35): TinyMceEditor of the optional package Phydelta.Ph4Blazor.Integrations.Editor. The
    // p4b-editor class (and what hangs from it: the TinyMCE box, focus and validation) is defined by the style sheet of the own
    // package (_content/Phydelta.Ph4Blazor.Integrations.Editor/css/tinymce-skin.css), with the variables of the active theme.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of the rich text editor (the <c>&lt;textarea&gt;</c> and, with interactivity, the TinyMCE box):
    /// <c>p4b-editor</c>. With validation errors, <see cref="FieldValidation"/> is added to it; the <c>&lt;textarea&gt;</c>
    /// carries the classes of <see cref="FormInput"/>.
    /// </summary>
    string RichTextEditor();

    // Code editor (#68): CodeEditor of the optional package Phydelta.Ph4Blazor.Integrations.CodeEditor (CodeMirror 6). The
    // p4b-code-editor rules (and those for what CodeMirror paints inside) go in the package's own CSS, with the
    // active theme variables (--p4b-theme-*, declared by the theme, with --bs-* as fallback).
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a code editor with interactivity (CodeMirror is mounted inside): <c>form-control
    /// p4b-code-editor</c>, with <c>p4b-code-editor-readonly</c> if it is read-only. The validation class
    /// (<see cref="FieldValidation"/>) is added by the component.
    /// </summary>
    /// <param name="readOnly">Whether the editor is read-only.</param>
    string CodeEditor(bool readOnly = false);

    /// <summary>
    /// <c>&lt;textarea&gt;</c> that replaces the code editor in Static SSR (it is sent with the form):
    /// <c>form-control font-monospace p4b-code-editor-fallback</c>.
    /// </summary>
    string CodeEditorFallback();

    // Maps (#37): LeafletMap of the optional package Phydelta.Ph4Blazor.Integrations.Maps. The p4b-leaflet-map* rules (height
    // minimum, stacking context) and those for the Leaflet controls, popups and clusters are carried by the isolated CSS of the
    // package with the active theme variables, not the theme style sheets.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a map (the element Leaflet manages): <c>p4b-leaflet-map</c> (a theme may add
    /// <c>bg-body-emphasis</c>).
    /// </summary>
    string LeafletMap();

    /// <summary>
    /// Added to <see cref="LeafletMap"/> in Static SSR, where there is no map and only the fallback content is painted:
    /// <c>p4b-leaflet-map-static d-flex align-items-center justify-content-center text-center p-3 text-body-secondary</c>
    /// (a theme may use <c>text-body-tertiary</c>).
    /// </summary>
    string LeafletMapStatic();

    // Calendar (#36): EventCalendar of the optional package Phydelta.Ph4Blazor.Integrations.Calendar (FullCalendar 6). The toolbar
    // is painted by Blazor with these classes; the calendar is painted by FullCalendar with its classes (fc-*), to which
    // the package style sheet (css/calendar.css, with the theme variables) gives the look of the active theme. The classes
    // p4b-calendar* are also in that sheet.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>Container of an <c>EventCalendar</c> (toolbar and calendar): <c>p4b-calendar</c>.</summary>
    string Calendar();

    /// <summary>
    /// Calendar toolbar (today, previous/next with the title, and the views):
    /// <c>p4b-calendar-toolbar d-flex flex-wrap align-items-center justify-content-between gap-3 mb-3</c> (a theme may
    /// place it between borders: <c>border-y border-translucent py-3 mb-4</c>).
    /// </summary>
    string CalendarToolbar();

    /// <summary>Each group of the toolbar: <c>d-flex align-items-center gap-2</c>.</summary>
    string CalendarToolbarGroup();

    /// <summary>
    /// Title of the visible period: <c>p4b-calendar-title h5 mb-0 px-2 text-center</c> (a theme may
    /// use <c>h3 px-3 text-body-emphasis fw-semibold mb-0</c>).
    /// </summary>
    string CalendarTitle();

    /// <summary>
    /// Icon buttons "previous" and "next": <c>btn btn-sm btn-link text-body px-2</c> (a theme may use
    /// <c>btn icon-item icon-item-sm shadow-none text-body-emphasis p-0</c>).
    /// </summary>
    string CalendarNavButton();

    /// <summary>
    /// "Today" button: the small primary <see cref="ButtonVariant.Neutral"/> button with <c>px-4</c> (in Bootstrap,
    /// <c>btn-outline-primary</c>).
    /// </summary>
    string CalendarTodayButton();

    /// <summary>
    /// View button (month, week…): the small secondary <see cref="ButtonVariant.Neutral"/> button, with
    /// <c>active</c> on the current view.
    /// </summary>
    /// <param name="active">Whether it is the current view.</param>
    string CalendarViewButton(bool active = false);

    /// <summary>
    /// Classes of a calendar event (the <c>classNames</c> of FullCalendar): <c>p4b-calendar-event</c> and, with a color,
    /// <c>p4b-calendar-event-{color}</c> (the event's dot and text in that color, like a <c>text-{color}</c>).
    /// </summary>
    /// <param name="color">Event color, or <see langword="null"/> for the theme's primary.</param>
    string CalendarEvent(Color? color = null);

    /// <summary>
    /// Calendar fallback in Static SSR (without FullCalendar): <c>p4b-calendar-static border rounded p-3</c> (a
    /// theme may use <c>border border-translucent rounded-3</c>).
    /// </summary>
    string CalendarStatic();

    /// <summary>Event list of the Static SSR fallback: <c>list-unstyled mb-0</c>.</summary>
    string CalendarStaticList();

    // -------------------------------------------------------------------------------------------------------
    // Charts (#34, Phydelta.Ph4Blazor.Charts). The p4b-chart* rules go in the package's own CSS (EChart.razor.css).
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a chart (<c>EChart</c>): <c>p4b-chart</c> (relative position and default height of
    /// 300 px). In Static SSR with fallback content,
    /// <c>p4b-chart p4b-chart-fallback</c> (automatic height).
    /// </summary>
    /// <param name="staticFallback">Whether it shows the fallback content instead of the chart (Static SSR).</param>
    string Chart(bool staticFallback = false);

    /// <summary>
    /// Element where ECharts draws: <c>p4b-chart-canvas</c> (fills the whole container). In Static SSR, without
    /// fallback content, it is an empty slot of the same size: <c>p4b-chart-canvas bg-body-tertiary rounded</c> (a theme may use
    /// <c>bg-body-highlight rounded-3</c>).
    /// </summary>
    /// <param name="placeholder">Whether it is the Static SSR slot (there will never be a chart).</param>
    string ChartCanvas(bool placeholder = false);

    // -------------------------------------------------------------------------------------------------------
    // TableOfContents (#106): heading index with Scrollspy. p4b-toc* rules in the theme style sheets.
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a table of contents (<c>TableOfContents</c>, a <c>&lt;nav&gt;</c>): <c>p4b-toc</c> and, in the
    /// fixed variant for side panels, <c>p4b-toc-sticky</c> (<c>position: sticky</c> at
    /// <c>--p4b-toc-sticky-top</c> from the top edge, with its own scrolling if it does not fit).
    /// </summary>
    /// <param name="sticky">Whether it is the fixed variant.</param>
    string TableOfContents(bool sticky = false);

    /// <summary>Visible title of the table of contents: <c>p4b-toc-title</c>.</summary>
    string TableOfContentsTitle();

    /// <summary>
    /// List of one level of the table of contents: <c>p4b-toc-list</c> and, in nested lists (<paramref name="depth"/> &gt; 0),
    /// <c>p4b-toc-sublist</c>.
    /// </summary>
    /// <param name="depth">Depth of the list: 0 the main one, 1 the list of an entry's children…</param>
    string TableOfContentsList(int depth = 0);

    /// <summary>Item of the table of contents list: <c>p4b-toc-item</c>.</summary>
    string TableOfContentsItem();

    /// <summary>Link to a section of the table of contents: <c>p4b-toc-link</c> and, for the active section, <c>active</c>.</summary>
    /// <param name="active">Whether its section is the one being viewed.</param>
    string TableOfContentsLink(bool active = false);

    // CommandPalette (#105): modal command palette. The p4b-command-palette* rules go in the theme style sheets
    // (ph4blazor.css and ph4blazor-compat.css).
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Palette dialog (<c>DialogClass</c> of the <see cref="Modal"/>): <c>p4b-command-palette-dialog</c> (40 rem wide and
    /// closer to the top edge than a normal modal).
    /// </summary>
    string CommandPaletteDialog();

    /// <summary>Palette box (<c>ContentClass</c> of the <see cref="Modal"/>): <c>p4b-command-palette overflow-hidden</c>.</summary>
    string CommandPaletteContent();

    /// <summary>
    /// Row of the search field: <c>p4b-command-palette-search d-flex align-items-center gap-2 px-3 border-bottom</c>.
    /// </summary>
    string CommandPaletteSearch();

    /// <summary>Magnifier in front of the field: <c>p4b-command-palette-icon flex-shrink-0</c>.</summary>
    string CommandPaletteIcon();

    /// <summary>
    /// Search field (<c>role="combobox"</c>): <c>form-control form-control-lg border-0 shadow-none bg-transparent px-0</c>.
    /// </summary>
    string CommandPaletteInput();

    /// <summary>
    /// List of results (<c>role="listbox"</c>): <c>p4b-command-palette-list overflow-auto py-2</c> (maximum height in
    /// CSS; the list scrolls and the active option is kept in view).
    /// </summary>
    string CommandPaletteList();

    /// <summary>Title of a group ("Pages", "Actions", "Recent"): <c>p4b-command-palette-group-title px-3 pt-2 pb-1 mb-0 small fw-semibold</c>.</summary>
    string CommandPaletteGroupTitle();

    /// <summary>
    /// Item of the list (<c>role="option"</c>, link or button):
    /// <c>p4b-command-palette-item d-flex align-items-center gap-2 w-100 px-3 py-2 border-0 text-start text-decoration-none</c>,
    /// plus <c>active</c> on the active one (the one pointed to by <c>aria-activedescendant</c>).
    /// </summary>
    /// <param name="active">Whether it is the active item.</param>
    string CommandPaletteItem(bool active = false);

    /// <summary>Main text of an item: <c>flex-grow-1 text-truncate</c>.</summary>
    string CommandPaletteItemText();

    /// <summary>Detail or shortcut on the right of an item: <c>p4b-command-palette-item-detail ms-auto flex-shrink-0 small</c>.</summary>
    string CommandPaletteItemDetail();

    /// <summary>
    /// Highlighted match (<c>&lt;mark&gt;</c> of <see cref="CommandHighlight"/>): <c>p4b-command-palette-mark</c>
    /// (no background, bold and in the primary color).
    /// </summary>
    string CommandPaletteMark();

    /// <summary>Status ("Searching…", "No results"): <c>text-center py-4 px-3 mb-0 p4b-command-palette-status</c>.</summary>
    string CommandPaletteStatus();

    // LinkPreview (#107): preview of links in generated HTML. The panel is a popover without an arrow with its own class
    // (p4b-link-preview) defined by the style sheets of both themes.
    // -------------------------------------------------------------------------------------------------------

    /// <summary>Container of a <c>LinkPreview</c> (the one that listens to the links): <c>p4b-link-preview-host</c>.</summary>
    string LinkPreview();

    /// <summary>
    /// Floating preview panel: <c>p4b-link-preview popover</c> (the theme's popover look, without an arrow and
    /// wider). The component adds <see cref="FloatingInitial"/>, <c>fade</c> and <c>show</c>.
    /// </summary>
    string LinkPreviewPanel();

    /// <summary>Body of the preview panel: <c>popover-body</c>.</summary>
    string LinkPreviewBody();

    /// <summary>
    /// Loading indicator of the panel (with <c>ShowLoading</c>):
    /// <c>p4b-link-preview-loading d-flex align-items-center gap-2 text-body-secondary</c>.
    /// </summary>
    string LinkPreviewLoading();

    // -------------------------------------------------------------------------------------------------------
    // ZoomPanViewer (#108). Own p4b-zoom-pan* classes defined by both themes (ph4blazor.css and
    // ph4blazor-compat.css). The transform and the height are set by the component through CSSOM.
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Container of a <c>ZoomPanViewer</c>: <c>p4b-zoom-pan</c> (frame with a border and default height of 24rem,
    /// <c>--p4b-zoom-pan-height</c>), plus <c>p4b-zoom-pan-static</c> without interactivity (native scrolling) and
    /// <c>p4b-zoom-pan-fullscreen</c> for full screen (fixed layer that fills the window).
    /// </summary>
    /// <param name="interactive">Whether there is interactivity (in Static SSR, <see langword="false"/>).</param>
    /// <param name="fullscreen">Whether it is full screen.</param>
    string ZoomPanViewer(bool interactive = true, bool fullscreen = false);

    /// <summary>Floating button bar of the viewer (<c>role="toolbar"</c>): <c>p4b-zoom-pan-toolbar</c>.</summary>
    string ZoomPanViewerToolbar();

    /// <summary>
    /// Icon button of the bar: the small secondary <see cref="ButtonVariant.Neutral"/> button with
    /// <c>p4b-zoom-pan-button</c>.
    /// </summary>
    string ZoomPanViewerButton();

    /// <summary>Zoom level of the bar ("100 %"): <c>p4b-zoom-pan-level small text-body-secondary</c>.</summary>
    string ZoomPanViewerLevel();

    /// <summary>Visible area that clips the content and receives the wheel, drag and focus: <c>p4b-zoom-pan-viewport</c>.</summary>
    string ZoomPanViewerViewport();

    /// <summary>Content that is transformed (scale and position): <c>p4b-zoom-pan-content</c>.</summary>
    string ZoomPanViewerContent();

    // Kanban (#42): column board on top of SortableList. p4b-kanban* classes of the shared layer (ph4blazor-compat.css).
    // -------------------------------------------------------------------------------------------------------

    /// <summary>Board of a <c>Kanban</c>: <c>p4b-kanban</c> (columns side by side with horizontal scrolling).</summary>
    string Kanban();

    /// <summary>Column of the board: <c>p4b-kanban-column</c> (fixed width, subtle background, rounded).</summary>
    string KanbanColumn();

    /// <summary>Header of a column: <c>p4b-kanban-column-header d-flex align-items-center gap-2</c>.</summary>
    string KanbanColumnHeader();

    /// <summary>Title of a column: <c>h6 mb-0 flex-grow-1 d-flex align-items-center gap-2</c>.</summary>
    string KanbanColumnTitle();

    /// <summary>Number of cards next to the title: the subtle secondary pill <see cref="Badge"/>.</summary>
    string KanbanColumnCount();

    /// <summary>Actions of the header of a column: <c>d-flex align-items-center gap-1</c>.</summary>
    string KanbanColumnActions();

    /// <summary>List of cards of a column (the <c>SortableList</c>): <c>p4b-kanban-column-body</c> (vertical gap and scrolling; a minimum height so an empty column accepts cards).</summary>
    string KanbanColumnBody();

    /// <summary>Frame of a card (<c>ItemClass</c> of the <c>SortableList</c>): <c>p4b-kanban-item</c> (card look).</summary>
    string KanbanItem();

    /// <summary>Footer of a column: <c>p4b-kanban-column-footer</c>.</summary>
    string KanbanColumnFooter();


    // Chat (#42). p4b-chat* and p4b-emoji-picker* classes of the shared layer.
    // -------------------------------------------------------------------------------------------------------

    /// <summary>Frame of a <c>Chat</c>: <c>p4b-chat</c> (two panes from <c>md</c>; default height 36rem, <c>--p4b-chat-height</c>).</summary>
    string Chat();

    /// <summary>Side pane of the frame: <c>p4b-chat-sidebar</c>.</summary>
    string ChatSidebar();

    /// <summary>Pane of the open conversation: <c>p4b-chat-main</c> (column: header, messages and composer).</summary>
    string ChatMain();

    /// <summary>List of conversations (<c>&lt;nav&gt;</c>): <c>p4b-chat-conversations</c>.</summary>
    string ChatConversationList();

    /// <summary><c>&lt;ul&gt;</c> of the list of conversations: <c>list-unstyled mb-0</c>.</summary>
    string ChatConversationListItems();

    /// <summary><c>&lt;li&gt;</c> of a conversation: <c>mb-1</c>.</summary>
    string ChatConversationItem();

    /// <summary>Link or button of a conversation: <c>p4b-chat-conversation d-flex align-items-center gap-2 w-100 text-start text-decoration-none border-0</c>, plus <c>active</c> on the open one.</summary>
    /// <param name="active">Whether it is the active (current) one.</param>
    string ChatConversation(bool active = false);

    /// <summary>Avatar of a conversation: <c>flex-shrink-0</c>.</summary>
    string ChatConversationAvatar();

    /// <summary>Texts of a conversation: <c>p4b-chat-conversation-text d-flex flex-column flex-grow-1</c> (can shrink so the lines are truncated).</summary>
    string ChatConversationText();

    /// <summary>Line with the name and the time: <c>d-flex align-items-baseline gap-2</c>.</summary>
    string ChatConversationTop();

    /// <summary>Name of a conversation: <c>text-truncate flex-grow-1</c> with <c>fw-semibold</c>, or <c>fw-bold</c> with unread messages.</summary>
    /// <param name="unread">Whether there are unread messages (or the message is unread).</param>
    string ChatConversationName(bool unread = false);

    /// <summary>Time of the last message: <c>small text-body-tertiary flex-shrink-0</c>.</summary>
    string ChatConversationTime();

    /// <summary>Line with the last message and the unread count: <c>d-flex align-items-center gap-2</c>.</summary>
    string ChatConversationBottom();

    /// <summary>Last message: <c>small text-truncate flex-grow-1</c> with <c>text-body-secondary</c>, or <c>fw-semibold text-body</c> with unread messages.</summary>
    /// <param name="unread">Whether there are unread messages (or the message is unread).</param>
    string ChatConversationPreview(bool unread = false);

    /// <summary>Number of unread messages: the solid primary pill <see cref="Badge"/> with <c>flex-shrink-0</c>.</summary>
    string ChatConversationUnread();

    /// <summary>Header of the conversation: <c>p4b-chat-header d-flex align-items-center gap-3</c>.</summary>
    string ChatHeader();

    /// <summary>Texts of the header: <c>p4b-chat-header-text flex-grow-1</c>.</summary>
    string ChatHeaderText();

    /// <summary>Title of the header: <c>h6 mb-0 text-truncate</c>.</summary>
    string ChatHeaderTitle();

    /// <summary>Subtitle of the header: <c>small text-body-secondary mb-0 text-truncate</c>.</summary>
    string ChatHeaderSubtitle();

    /// <summary>Actions of the header: <c>d-flex align-items-center gap-1 ms-auto</c>.</summary>
    string ChatHeaderActions();

    /// <summary>Scrolling area of the messages: <c>p4b-chat-thread</c> (reversed column, so the scroll stays at the end).</summary>
    string ChatThread();

    /// <summary>Messages inside the area: <c>p4b-chat-thread-content</c> (column with a gap).</summary>
    string ChatThreadContent();

    /// <summary>Row of a message: <c>d-flex align-items-end gap-2</c>, plus <c>justify-content-end</c> for the user's own.</summary>
    /// <param name="own">Whether it is a message of the user.</param>
    string ChatMessage(bool own = false);

    /// <summary>Avatar of the author: <c>flex-shrink-0</c>.</summary>
    string ChatMessageAvatar();

    /// <summary>
    /// Empty space in place of the avatar (<c>ShowAvatar="false"</c>), so that consecutive bubbles stay aligned:
    /// <c>p4b-chat-avatar-spacer</c> (the width of a small avatar).
    /// </summary>
    string ChatMessageAvatarSpacer();

    /// <summary>Author, bubble and time: <c>p4b-chat-message-body d-flex flex-column</c> with <c>align-items-start</c>, or <c>align-items-end</c> for the user's own.</summary>
    /// <param name="own">Whether it is a message of the user.</param>
    string ChatMessageBody(bool own = false);

    /// <summary>Name of the author: <c>small text-body-secondary mb-1</c>.</summary>
    string ChatMessageAuthor();

    /// <summary>Bubble: <c>p4b-chat-bubble</c> (subtle background), plus <c>p4b-chat-bubble-own</c> (primary color) for the user's own.</summary>
    /// <param name="own">Whether it is a message of the user.</param>
    string ChatMessageBubble(bool own = false);

    /// <summary>Time and status under the bubble: <c>small text-body-tertiary mt-1 d-flex align-items-center gap-1</c>.</summary>
    /// <param name="own">Whether it is a message of the user.</param>
    string ChatMessageMeta(bool own = false);

    /// <summary>Separator between messages: <c>p4b-chat-separator</c> (text centered on a line).</summary>
    string ChatSeparator();

    /// <summary>Text of the separator: <c>small text-body-tertiary</c>.</summary>
    string ChatSeparatorText();

    /// <summary>Box to write a message (<c>&lt;form&gt;</c>): <c>p4b-chat-composer d-flex align-items-center gap-2</c>.</summary>
    string ChatComposer();

    /// <summary>Text field of the composer: the <see cref="FormControl"/> with <c>flex-grow-1</c>.</summary>
    string ChatComposerInput();

    /// <summary>Send button: the solid primary <see cref="Button"/> with <c>p4b-chat-send flex-shrink-0</c>.</summary>
    string ChatComposerSend();

    /// <summary>Button of an <c>EmojiPicker</c>: <c>p4b-emoji-picker-toggle</c> (icon button).</summary>
    string EmojiPickerToggle();

    /// <summary>Panel of the picker (<c>DropdownMenu</c>): <c>p4b-emoji-picker p-0</c>.</summary>
    string EmojiPickerMenu();

    /// <summary>Scrolling area of the panel: <c>p4b-emoji-picker-scroll</c>.</summary>
    string EmojiPickerScroll();

    /// <summary>Category of the panel: <c>p4b-emoji-picker-category</c>.</summary>
    string EmojiPickerCategory();

    /// <summary>Title of a category: <c>small fw-semibold text-body-secondary mb-1</c>.</summary>
    string EmojiPickerCategoryTitle();

    /// <summary>Grid of emojis: <c>p4b-emoji-picker-grid</c>.</summary>
    string EmojiPickerGrid();

    /// <summary>Button of an emoji: <c>p4b-emoji-picker-item</c>.</summary>
    string EmojiPickerItem();


    // Email (#42): EmailList, EmailView and EmailAttachment. p4b-email* classes of the shared layer.
    // -------------------------------------------------------------------------------------------------------

    /// <summary>Container of an <c>EmailList</c>: <c>p4b-email-list</c>.</summary>
    string EmailList();

    /// <summary>Toolbar of the list: <c>p4b-email-list-toolbar d-flex flex-wrap align-items-center gap-2</c>.</summary>
    string EmailListToolbar();

    /// <summary>Text without messages: <c>text-center text-body-secondary py-5</c>.</summary>
    string EmailListEmpty();

    /// <summary><c>&lt;ul&gt;</c> of the messages: <c>list-unstyled mb-0</c>.</summary>
    string EmailListItems();

    /// <summary>Row of a message: <c>p4b-email-item d-flex align-items-center gap-2</c>, plus <c>p4b-email-item-unread</c> and <c>p4b-email-item-selected</c>.</summary>
    /// <param name="unread">Whether there are unread messages (or the message is unread).</param>
    /// <param name="selected">Whether it is selected.</param>
    string EmailListItem(bool unread = false, bool selected = false);

    /// <summary>Star button: <c>p4b-email-star</c>, plus <c>p4b-email-star-on</c> when it is starred.</summary>
    /// <param name="starred">Whether it is starred.</param>
    string EmailListStar(bool starred = false);

    /// <summary>Avatar of the sender: <c>flex-shrink-0</c>.</summary>
    string EmailListAvatar();

    /// <summary>Link, button or box with the texts of a row: <c>p4b-email-link</c> (sender, summary and date in a line).</summary>
    string EmailListLink();

    /// <summary>Sender: <c>p4b-email-sender text-truncate</c>.</summary>
    string EmailListSender();

    /// <summary>Subject and start of the text: <c>p4b-email-summary text-truncate</c>.</summary>
    string EmailListSummary();

    /// <summary>Subject: <c>p4b-email-subject</c>.</summary>
    string EmailListSubject();

    /// <summary>Start of the text: <c>text-body-tertiary</c>.</summary>
    string EmailListPreview();

    /// <summary>Attachment mark: <c>text-body-tertiary flex-shrink-0</c>.</summary>
    string EmailListAttachment();

    /// <summary>Date of a row: <c>p4b-email-date small text-body-secondary</c>.</summary>
    string EmailListDate();

    /// <summary>Container of an <c>EmailView</c> (<c>&lt;article&gt;</c>): <c>p4b-email-view</c>.</summary>
    string EmailView();

    /// <summary>Actions of the message: <c>d-flex flex-wrap align-items-center gap-2 mb-3</c>.</summary>
    string EmailViewToolbar();

    /// <summary>Subject: <c>h4 mb-3</c>.</summary>
    string EmailViewSubject();

    /// <summary>Sender, recipients and date: <c>d-flex align-items-start gap-3 pb-3 mb-3 border-bottom</c>.</summary>
    string EmailViewHeader();

    /// <summary>Texts of the header: <c>flex-grow-1</c>.</summary>
    string EmailViewHeaderText();

    /// <summary>Sender: <c>fw-semibold mb-0</c>.</summary>
    string EmailViewSender();

    /// <summary>Address of the sender: <c>fw-normal text-body-secondary ms-1</c>.</summary>
    string EmailViewAddress();

    /// <summary>Recipients: <c>small text-body-secondary mb-0</c>.</summary>
    string EmailViewRecipients();

    /// <summary>Date: <c>small text-body-secondary flex-shrink-0</c>.</summary>
    string EmailViewDate();

    /// <summary>Body: <c>p4b-email-view-body</c> (breaks long words).</summary>
    string EmailViewBody();

    /// <summary>Attachments section: <c>border-top pt-3 mt-4</c>.</summary>
    string EmailViewAttachments();

    /// <summary>Title of the attachments: <c>h6 mb-2</c>.</summary>
    string EmailViewAttachmentsTitle();

    /// <summary>List of attachments: <c>list-unstyled d-flex flex-wrap gap-2 mb-0</c>.</summary>
    string EmailViewAttachmentList();

    /// <summary>Footer: <c>d-flex flex-wrap gap-2 border-top pt-3 mt-4</c>.</summary>
    string EmailViewFooter();

    /// <summary><c>&lt;li&gt;</c> of an attachment: <c>mw-100</c>.</summary>
    string EmailAttachmentItem();

    /// <summary>Link or box of an attachment: <c>p4b-email-attachment d-inline-flex align-items-center gap-2 mw-100 text-decoration-none</c> (bordered).</summary>
    string EmailAttachment();

    /// <summary>Icon of an attachment: <c>text-body-tertiary flex-shrink-0</c>.</summary>
    string EmailAttachmentIcon();

    /// <summary>Name of an attachment: <c>text-truncate</c>.</summary>
    string EmailAttachmentName();

    /// <summary>Size of an attachment: <c>small text-body-tertiary flex-shrink-0</c>.</summary>
    string EmailAttachmentSize();


    // FileManager (#42). p4b-file* classes of the shared layer.
    // -------------------------------------------------------------------------------------------------------

    /// <summary>Container of a <c>FileManager</c>: <c>p4b-file-manager</c>.</summary>
    string FileManager();

    /// <summary>Toolbar: <c>d-flex flex-wrap align-items-center gap-2 mb-3</c>.</summary>
    string FileManagerToolbar();

    /// <summary>Consumer part of the toolbar: <c>d-flex flex-wrap align-items-center gap-2 flex-grow-1</c>.</summary>
    string FileManagerToolbarContent();

    /// <summary>Group of view buttons: the small <see cref="ButtonGroup"/>.</summary>
    string FileManagerViewToggle();

    /// <summary>View button: the small outline secondary <see cref="Button"/>, plus <c>active</c> on the current view.</summary>
    /// <param name="active">Whether it is the active (current) one.</param>
    string FileManagerViewButton(bool active = false);

    /// <summary>Text of an empty folder: <c>text-center text-body-secondary py-5</c>.</summary>
    string FileManagerEmpty();

    /// <summary>Tiles (<c>&lt;ul&gt;</c>): <c>p4b-file-manager-grid list-unstyled mb-0</c> (responsive grid).</summary>
    string FileManagerGrid();

    /// <summary>Tile of an item: <c>p4b-file-tile</c>, plus <c>p4b-file-tile-selected</c>.</summary>
    /// <param name="selected">Whether it is selected.</param>
    string FileManagerTile(bool selected = false);

    /// <summary>Check box of a tile: the standalone <see cref="FormCheckInputStandalone"/> with <c>p4b-file-tile-check</c> (top corner).</summary>
    string FileManagerTileCheck();

    /// <summary>Large icon of a tile: <c>p4b-file-tile-icon</c> with <c>text-warning</c> for folders and <c>text-body-tertiary</c> for files.</summary>
    /// <param name="folder">Whether the item is a folder.</param>
    string FileManagerTileIcon(bool folder = false);

    /// <summary>Name of a tile (link, button or text): <c>p4b-file-tile-name</c> (two lines at most).</summary>
    string FileManagerTileName();

    /// <summary>Size or "Folder" under the name: <c>small text-body-tertiary</c>.</summary>
    string FileManagerTileDetail();

    /// <summary>Table of the list view: the hover <see cref="Table"/> with <c>align-middle mb-0 p4b-file-manager-table</c>.</summary>
    string FileManagerTable();

    /// <summary>Row of an item: <c>table-active</c> when it is selected.</summary>
    /// <param name="selected">Whether it is selected.</param>
    string FileManagerRow(bool selected = false);

    /// <summary>Cell of the check boxes: <c>p4b-file-check-cell</c> (narrow).</summary>
    string FileManagerCheckCell();

    /// <summary>Icon and name in a row: <c>d-flex align-items-center gap-2</c>.</summary>
    string FileManagerNameCell();

    /// <summary>Icon of a row: <c>flex-shrink-0</c> with <c>text-warning</c> for folders and <c>text-body-tertiary</c> for files.</summary>
    /// <param name="folder">Whether the item is a folder.</param>
    string FileManagerRowIcon(bool folder = false);

    /// <summary>Name of a row (link, button or text): <c>p4b-file-name</c>.</summary>
    string FileManagerRowName();

    /// <summary>Cells of size and date: <c>text-body-secondary text-nowrap</c>.</summary>
    string FileManagerMetaCell();

    /// <summary>Sorting button of a header: <c>p4b-file-sort</c>, plus <c>active</c> on the current column.</summary>
    /// <param name="active">Whether it is the active (current) one.</param>
    string FileManagerSortButton(bool active = false);
}
