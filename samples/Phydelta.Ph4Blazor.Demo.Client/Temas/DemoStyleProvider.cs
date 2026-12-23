using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Demo.Client.Temas;

/// <summary>
/// <see cref="IStyleProvider"/> "switcher" of the demo: it delegates to <see cref="PhoenixStyleProvider"/> or to
/// <see cref="Bootstrap5StyleProvider"/> depending on <see cref="DemoThemeSelection.Current"/>.
/// </summary>
/// <remarks>
/// It is <b>scoped</b> (the theme providers are singletons) because the theme depends on the user. The components
/// only inject <see cref="IStyleProvider"/>, so they do not notice the difference. It lives in the demo, not in the packages:
/// a real application uses a single theme.
/// </remarks>
public sealed class DemoStyleProvider(DemoThemeSelection selection) : IStyleProvider
{
    private static readonly PhoenixStyleProvider PhoenixProvider = new();
    private static readonly Bootstrap5StyleProvider BootstrapProvider = new();

    /// <summary>Provider it currently delegates to.</summary>
    public IStyleProvider Current => selection.Current == DemoTheme.Bootstrap ? BootstrapProvider : PhoenixProvider;

    public string Button(ButtonVariant variant, Color color, Size size = Size.Medium) => Current.Button(variant, color, size);

    public string ButtonPill() => Current.ButtonPill();

    public string ButtonBlock() => Current.ButtonBlock();

    public string ButtonIcon(bool end = false) => Current.ButtonIcon(end);

    public string ButtonGroup(Size size = Size.Medium, bool vertical = false) => Current.ButtonGroup(size, vertical);

    public string ButtonToolbar() => Current.ButtonToolbar();

    public string CloseButton() => Current.CloseButton();

    public string Badge(BadgeVariant variant, Color color, bool pill = false) => Current.Badge(variant, color, pill);

    public string BadgeLabel() => Current.BadgeLabel();

    public string BadgeIcon() => Current.BadgeIcon();

    public string Alert(AlertVariant variant, Color color, bool dismissible = false) => Current.Alert(variant, color, dismissible);

    public string AlertWithIcon() => Current.AlertWithIcon();

    public string AlertIcon() => Current.AlertIcon();

    public string AlertBody() => Current.AlertBody();

    public string AlertHeading() => Current.AlertHeading();

    public string Spinner(SpinnerType type, Color? color = null, Size size = Size.Medium) => Current.Spinner(type, color, size);

    public string Progress() => Current.Progress();

    public string ProgressStacked() => Current.ProgressStacked();

    public string ProgressBar(Color? color = null, bool striped = false, bool animated = false) =>
        Current.ProgressBar(color, striped, animated);

    public string Placeholder(int? columns = null, Color? color = null, PlaceholderSize size = PlaceholderSize.Medium) =>
        Current.Placeholder(columns, color, size);

    public string PlaceholderGroup(PlaceholderAnimation animation) => Current.PlaceholderGroup(animation);

    public string VisuallyHidden() => Current.VisuallyHidden();

    public string TextColor(Color color) => Current.TextColor(color);

    public string BackgroundColor(Color color) => Current.BackgroundColor(color);

    public string FormCheck(bool inline = false) => Current.FormCheck(inline);

    public string FormCheckInput() => Current.FormCheckInput();

    public string FormCheckLabel() => Current.FormCheckLabel();

    public string ThemeToggle() => Current.ThemeToggle();

    public string ThemeToggleButton() => Current.ThemeToggleButton();

    // Content components.

    public string Card(Color? background = null, Color? border = null) => Current.Card(background, border);

    public string CardHeader() => Current.CardHeader();

    public string CardBody() => Current.CardBody();

    public string CardFooter() => Current.CardFooter();

    public string CardTitle(Color? cardBackground = null) => Current.CardTitle(cardBackground);

    public string CardText() => Current.CardText();

    public string CardImage(CardImagePosition position) => Current.CardImage(position);

    public string CardImageOverlay() => Current.CardImageOverlay();

    public string CardGroup() => Current.CardGroup();

    public string ListGroup(bool flush = false, bool numbered = false, Breakpoint? horizontal = null) =>
        Current.ListGroup(flush, numbered, horizontal);

    public string ListGroupItem(Color? color = null, bool action = false, bool active = false, bool disabled = false) =>
        Current.ListGroupItem(color, action, active, disabled);

    public string Breadcrumb() => Current.Breadcrumb();

    public string BreadcrumbItem(bool active = false) => Current.BreadcrumbItem(active);

    public string BreadcrumbDividerProperty() => Current.BreadcrumbDividerProperty();

    public string Pagination(Size size = Size.Medium, Alignment alignment = Alignment.Start) =>
        Current.Pagination(size, alignment);

    public string PageItem(bool active = false, bool disabled = false) => Current.PageItem(active, disabled);

    public string PageLink() => Current.PageLink();

    public string Avatar(AvatarSize size, AvatarStatus status = AvatarStatus.None, bool bordered = false) =>
        Current.Avatar(size, status, bordered);

    public string AvatarImage(AvatarShape shape) => Current.AvatarImage(shape);

    public string AvatarName(AvatarShape shape) => Current.AvatarName(shape);

    public string AvatarEmoji(AvatarShape shape) => Current.AvatarEmoji(shape);

    public string AvatarGroup(bool dense = false) => Current.AvatarGroup(dense);

    public string Indicator(Color color, bool small = false) => Current.Indicator(color, small);

    public string IndicatorNumber() => Current.IndicatorNumber();

    // Collapse, Accordion and Nav/Tabs (#14)

    public string Collapse(bool horizontal = false) => Current.Collapse(horizontal);

    public string Collapsing(bool horizontal = false) => Current.Collapsing(horizontal);

    public string Accordion(bool flush = false, AccordionIcon icon = AccordionIcon.Default) => Current.Accordion(flush, icon);

    public string AccordionItem() => Current.AccordionItem();

    public string AccordionHeader() => Current.AccordionHeader();

    public string AccordionSummary() => Current.AccordionSummary();

    public string AccordionButton(bool collapsed) => Current.AccordionButton(collapsed);

    public string AccordionCollapse() => Current.AccordionCollapse();

    public string AccordionBody() => Current.AccordionBody();

    public string Nav(NavVariant variant = NavVariant.Default, bool vertical = false, NavFill fill = NavFill.None) =>
        Current.Nav(variant, vertical, fill);

    public string NavItem() => Current.NavItem();

    public string NavLink(bool active = false, bool disabled = false) => Current.NavLink(active, disabled);

    public string TabContent() => Current.TabContent();

    public string TabPane() => Current.TabPane();

    public string TabsVertical() => Current.TabsVertical();

    public string TabsVerticalNav() => Current.TabsVerticalNav();

    // Dropdown (#15).

    public string Dropdown(Placement direction = Placement.Bottom, bool group = false) => Current.Dropdown(direction, group);

    public string DropdownToggle(bool split = false, bool caret = true) => Current.DropdownToggle(split, caret);

    public string DropdownMenu(
        Alignment alignment = Alignment.Start,
        Alignment? responsiveAlignment = null,
        Breakpoint responsiveBreakpoint = Breakpoint.Large) =>
        Current.DropdownMenu(alignment, responsiveAlignment, responsiveBreakpoint);

    public string DropdownPositionProperty() => Current.DropdownPositionProperty();

    public string DropdownItem(bool active = false, bool disabled = false) => Current.DropdownItem(active, disabled);

    public string DropdownItemText() => Current.DropdownItemText();

    public string DropdownHeader() => Current.DropdownHeader();

    public string DropdownDivider() => Current.DropdownDivider();

    public int BreakpointMinWidth(Breakpoint breakpoint) => Current.BreakpointMinWidth(breakpoint);

    // Tooltip and Popover (#16).

    public string TooltipTrigger() => Current.TooltipTrigger();

    public string Tooltip(bool light = false) => Current.Tooltip(light);

    public string TooltipArrow() => Current.TooltipArrow();

    public string TooltipInner() => Current.TooltipInner();

    public string Popover() => Current.Popover();

    public string PopoverArrow() => Current.PopoverArrow();

    public string PopoverHeader() => Current.PopoverHeader();

    public string PopoverBody() => Current.PopoverBody();

    public string TooltipPlacementAttribute() => Current.TooltipPlacementAttribute();

    // Modal, Offcanvas and Toast (#17).

    public string Modal() => Current.Modal();

    public string ModalDialog(
        ModalSize size = ModalSize.Medium,
        bool centered = false,
        bool scrollable = false,
        ModalFullscreen fullscreen = ModalFullscreen.None) =>
        Current.ModalDialog(size, centered, scrollable, fullscreen);

    public string ModalContent() => Current.ModalContent();

    public string ModalHeader() => Current.ModalHeader();

    public string ModalTitle() => Current.ModalTitle();

    public string ModalBody() => Current.ModalBody();

    public string ModalFooter() => Current.ModalFooter();

    public string ModalCloseButton() => Current.ModalCloseButton();

    public string ModalBackdrop() => Current.ModalBackdrop();

    public string Offcanvas(Placement placement = Placement.Start, Breakpoint responsive = Breakpoint.ExtraSmall) =>
        Current.Offcanvas(placement, responsive);

    public string OffcanvasHeader() => Current.OffcanvasHeader();

    public string OffcanvasTitle() => Current.OffcanvasTitle();

    public string OffcanvasBody() => Current.OffcanvasBody();

    public string OffcanvasBackdrop() => Current.OffcanvasBackdrop();

    public string ContainedOffcanvas(Placement placement = Placement.Start, bool @fixed = false) =>
        Current.ContainedOffcanvas(placement, @fixed);

    public string ContainedOffcanvasBackdrop(Breakpoint responsive = Breakpoint.ExtraSmall) => Current.ContainedOffcanvasBackdrop(responsive);

    public string ContainedOffcanvasContainer() => Current.ContainedOffcanvasContainer();

    public string Toast(Color? color = null) => Current.Toast(color);

    public string ToastHeader() => Current.ToastHeader();

    public string ToastTitle() => Current.ToastTitle();

    public string ToastSubtitle() => Current.ToastSubtitle();

    public string ToastBody() => Current.ToastBody();

    public string ToastBodyRow() => Current.ToastBodyRow();

    public string ToastCloseButton(bool header, Color? color = null) => Current.ToastCloseButton(header, color);

    public string ToastContainer(ToastPosition? position = null, bool @fixed = true) => Current.ToastContainer(position, @fixed);

    // Carousel, Scrollspy and Lightbox (#18).

    public string Carousel(bool slide = true, bool fade = false, bool dark = false, CarouselVariant variant = CarouselVariant.Default) =>
        Current.Carousel(slide, fade, dark, variant);

    public string CarouselIndicators() => Current.CarouselIndicators();

    public string CarouselInner() => Current.CarouselInner();

    public string CarouselItem() => Current.CarouselItem();

    public string CarouselCaption() => Current.CarouselCaption();

    public string CarouselControl(CarouselDirection direction) => Current.CarouselControl(direction);

    public string CarouselControlIcon(CarouselDirection direction) => Current.CarouselControlIcon(direction);

    public string CarouselPauseButton() => Current.CarouselPauseButton();

    public string LightboxThumbnail() => Current.LightboxThumbnail();

    public string LightboxContent() => Current.LightboxContent();

    public string LightboxHeader() => Current.LightboxHeader();

    public string LightboxBody() => Current.LightboxBody();

    public string LightboxMedia() => Current.LightboxMedia();

    public string LightboxCaption() => Current.LightboxCaption();

    public string LayoutMain() => Current.LayoutMain();

    public string LayoutContent() => Current.LayoutContent();

    public string Footer() => Current.Footer();

    public string FooterRow() => Current.FooterRow();

    public string FooterColumn() => Current.FooterColumn();

    public string FooterText(bool end = false) => Current.FooterText(end);

    public string PageHeader() => Current.PageHeader();

    public string PageHeaderBreadcrumb() => Current.PageHeaderBreadcrumb();

    public string PageHeaderRow() => Current.PageHeaderRow();

    public string PageHeaderTitle(bool hasSubtitle) => Current.PageHeaderTitle(hasSubtitle);

    public string PageHeaderSubtitle() => Current.PageHeaderSubtitle();

    public string PageHeaderActions() => Current.PageHeaderActions();

    public string NavbarVertical(Breakpoint breakpoint = Breakpoint.Large) => Current.NavbarVertical(breakpoint);

    public string NavbarVerticalCollapse() => Current.NavbarVerticalCollapse();

    public string NavbarVerticalContent() => Current.NavbarVerticalContent();

    public string NavbarVerticalNav() => Current.NavbarVerticalNav();

    public string NavbarVerticalLabel() => Current.NavbarVerticalLabel();

    public string NavbarVerticalLine() => Current.NavbarVerticalLine();

    public string NavbarVerticalItemWrapper() => Current.NavbarVerticalItemWrapper();

    public string NavbarVerticalLink(int depth, bool group, bool active = false, bool disabled = false) => Current.NavbarVerticalLink(depth, group, active, disabled);

    public string NavbarVerticalLinkContent() => Current.NavbarVerticalLinkContent();

    public string NavbarVerticalIndicatorWrapper() => Current.NavbarVerticalIndicatorWrapper();

    public string NavbarVerticalIndicator() => Current.NavbarVerticalIndicator();

    public string NavbarVerticalLinkIcon() => Current.NavbarVerticalLinkIcon();

    public string NavbarVerticalLinkText() => Current.NavbarVerticalLinkText();

    public string NavbarVerticalLinkTextWrapper() => Current.NavbarVerticalLinkTextWrapper();

    public string NavbarVerticalBadge(Color color, bool topLevel) => Current.NavbarVerticalBadge(color, topLevel);

    public string NavbarVerticalParentWrapper(int depth) => Current.NavbarVerticalParentWrapper(depth);

    public string NavbarVerticalSubnav() => Current.NavbarVerticalSubnav();

    public string NavbarVerticalCollapsedTitle() => Current.NavbarVerticalCollapsedTitle();

    public string NavbarVerticalFooter() => Current.NavbarVerticalFooter();

    public string NavbarVerticalToggle() => Current.NavbarVerticalToggle();

    public string NavbarVerticalToggleText() => Current.NavbarVerticalToggleText();

    public string NavbarToggler() => Current.NavbarToggler();

    public string NavbarToggleIcon() => Current.NavbarToggleIcon();

    public string NavbarToggleLine() => Current.NavbarToggleLine();

    public string NavbarTop(NavbarPosition position, bool slim = false, Breakpoint breakpoint = Breakpoint.Large) => Current.NavbarTop(position, slim, breakpoint);

    public string NavbarTopBar() => Current.NavbarTopBar();

    public string NavbarLogo() => Current.NavbarLogo();

    public string NavbarBrand(bool slim = false) => Current.NavbarBrand(slim);

    public string NavbarTopSearch() => Current.NavbarTopSearch();

    public string NavbarTopCollapse(bool dual = false) => Current.NavbarTopCollapse(dual);

    public string NavbarDualContainer() => Current.NavbarDualContainer();

    public string NavbarDualFirstLayer() => Current.NavbarDualFirstLayer();

    public string NavbarScrollShadow() => Current.NavbarScrollShadow();

    public string NavbarSoftOnScroll() => Current.NavbarSoftOnScroll();

    public string NavbarTopNav() => Current.NavbarTopNav();

    public string NavbarTopNavItem(bool dropdown) => Current.NavbarTopNavItem(dropdown);

    public string NavbarTopNavLink(bool toggle, bool active = false, bool disabled = false) => Current.NavbarTopNavLink(toggle, active, disabled);

    public string NavbarTopNavIcon() => Current.NavbarTopNavIcon();

    public string NavbarTopDropdownMenu(bool caret = true) => Current.NavbarTopDropdownMenu(caret);

    public string NavbarTopSubmenu(bool inside = false) => Current.NavbarTopSubmenu(inside);

    public string NavbarTopDropdownItem(bool toggle, bool active = false, bool disabled = false) => Current.NavbarTopDropdownItem(toggle, active, disabled);

    public string NavbarTopDropdownItemWrapper() => Current.NavbarTopDropdownItemWrapper();

    public string NavbarTopDropdownIndicator() => Current.NavbarTopDropdownIndicator();

    public string NavbarTopDropdownItemIcon() => Current.NavbarTopDropdownItemIcon();

    public string NavbarTopBadge(Color color) => Current.NavbarTopBadge(color);

    public string NavbarTopMegaMenu() => Current.NavbarTopMegaMenu();

    public string NavbarTopMegaMenuScroll() => Current.NavbarTopMegaMenuScroll();

    public string NavbarTopMegaMenuBody() => Current.NavbarTopMegaMenuBody();

    public string NavbarTopMegaMenuRow() => Current.NavbarTopMegaMenuRow();

    public string NavbarTopMegaMenuColumn() => Current.NavbarTopMegaMenuColumn();

    public string NavbarTopMegaMenuGroup(bool first = true) => Current.NavbarTopMegaMenuGroup(first);

    public string NavbarTopMegaMenuTitle() => Current.NavbarTopMegaMenuTitle();

    public string NavbarTopMegaMenuLink(bool active = false, bool disabled = false) => Current.NavbarTopMegaMenuLink(active, disabled);

    public string NavbarComboMoveContainer(Breakpoint breakpoint = Breakpoint.Large) => Current.NavbarComboMoveContainer(breakpoint);

    public string NavbarComboDivider() => Current.NavbarComboDivider();

    public string NavbarComboLine() => Current.NavbarComboLine();

    // SplitPane (#70), keyboard shortcuts (#71) and prose (#73).

    public string SplitPane(Orientation orientation, Breakpoint? stackBelow = null) => Current.SplitPane(orientation, stackBelow);

    public string SplitPanePanel(bool collapsed = false) => Current.SplitPanePanel(collapsed);

    public string SplitPaneSeparator(bool interactive = true) => Current.SplitPaneSeparator(interactive);

    public string HotkeyScope() => Current.HotkeyScope();

    public string KeyboardShortcut() => Current.KeyboardShortcut();

    public string KeyboardShortcutKey() => Current.KeyboardShortcutKey();

    public string KeyboardShortcutSeparator() => Current.KeyboardShortcutSeparator();

    public string HotkeysHelpTable() => Current.HotkeysHelpTable();

    public string HotkeysHelpGroup() => Current.HotkeysHelpGroup();

    public string HotkeysHelpKeys() => Current.HotkeysHelpKeys();

    public string Prose(Size size = Size.Medium, bool fullWidth = false) => Current.Prose(size, fullWidth);

    // Authentication and error pages (#30).

    public string AuthContainer(AuthLayoutVariant variant) => Current.AuthContainer(variant);

    public string AuthRow(AuthLayoutVariant variant) => Current.AuthRow(variant);

    public string AuthColumn(AuthLayoutVariant variant, bool wide = false) => Current.AuthColumn(variant, wide);

    public string AuthBackground(bool overlay = false) => Current.AuthBackground(overlay);

    public string AuthCard() => Current.AuthCard();

    public string AuthCardBody() => Current.AuthCardBody();

    public string AuthCardRow() => Current.AuthCardRow();

    public string AuthAside(AuthLayoutVariant variant) => Current.AuthAside(variant);

    public string AuthAsideContent() => Current.AuthAsideContent();

    public string AuthAsideFooter() => Current.AuthAsideFooter();

    public string AuthFormColumn() => Current.AuthFormColumn();

    public string AuthFormRow() => Current.AuthFormRow();

    public string AuthFormBox(AuthLayoutVariant variant) => Current.AuthFormBox(variant);

    public string AuthLogo() => Current.AuthLogo();

    public string AuthHeader() => Current.AuthHeader();

    public string AuthTitle() => Current.AuthTitle();

    public string AuthSubtitle() => Current.AuthSubtitle();

    public string AuthProviders() => Current.AuthProviders();

    public string AuthDivider() => Current.AuthDivider();

    public string AuthDividerLine() => Current.AuthDividerLine();

    public string AuthDividerText(bool card = false) => Current.AuthDividerText(card);

    public string AuthField() => Current.AuthField();

    public string AuthFieldRow() => Current.AuthFieldRow();

    public string AuthFieldColumn() => Current.AuthFieldColumn();

    public string FormLabel() => Current.FormLabel();

    public string FormControl(bool invalid = false) => Current.FormControl(invalid);

    public string FormFeedback() => Current.FormFeedback();

    public string FormIconContainer() => Current.FormIconContainer();

    public string FormIconInput() => Current.FormIconInput();

    public string FormIcon() => Current.FormIcon();

    public string PasswordField() => Current.PasswordField();

    public string PasswordInput() => Current.PasswordInput();

    public string PasswordToggle() => Current.PasswordToggle();

    public string AuthOptions() => Current.AuthOptions();

    public string AuthOptionsItem() => Current.AuthOptionsItem();

    public string AuthLink(bool bold = false) => Current.AuthLink(bold);

    public string AuthFooter() => Current.AuthFooter();

    public string AuthSubmit() => Current.AuthSubmit();

    public string AuthInlineForm() => Current.AuthInlineForm();

    public string AuthInlineInput() => Current.AuthInlineInput();

    public string AuthInlineSubmit() => Current.AuthInlineSubmit();

    public string TwoFactorForm() => Current.TwoFactorForm();

    public string TwoFactorDigits() => Current.TwoFactorDigits();

    public string TwoFactorDigit(bool invalid = false) => Current.TwoFactorDigit(invalid);

    public string TwoFactorRemember() => Current.TwoFactorRemember();

    public string AuthGreeting() => Current.AuthGreeting();

    public string AuthAvatar() => Current.AuthAvatar();

    public string AuthIllustration() => Current.AuthIllustration();

    public string ColorSchemeImage(bool dark) => Current.ColorSchemeImage(dark);

    public string ErrorPage() => Current.ErrorPage();

    public string ErrorPageRow(bool fullHeight = true) => Current.ErrorPageRow(fullHeight);

    public string ErrorPageColumn() => Current.ErrorPageColumn();

    public string ErrorPageContent() => Current.ErrorPageContent();

    public string ErrorPageIllustration() => Current.ErrorPageIllustration();

    public string ErrorPageIllustrationImage(bool dark = false) => Current.ErrorPageIllustrationImage(dark);

    public string ErrorPageBody() => Current.ErrorPageBody();

    public string ErrorPageCodeImage(bool dark = false) => Current.ErrorPageCodeImage(dark);

    public string ErrorPageCode() => Current.ErrorPageCode();

    public string ErrorPageTitle() => Current.ErrorPageTitle();

    public string ErrorPageMessage() => Current.ErrorPageMessage();

    public string ErrorPageAction() => Current.ErrorPageAction();

    // Top bar widgets (#28) and customization panel (#29).

    public string NavbarIcons() => Current.NavbarIcons();

    public string NavbarIconsItem(bool dropdown = false) => Current.NavbarIconsItem(dropdown);

    public string DropdownToggleButton(DropdownToggleAppearance appearance, ButtonVariant variant, Color color, Size size = Size.Medium) => Current.DropdownToggleButton(appearance, variant, color, size);

    public string NavbarUserToggle(bool slim = false) => Current.NavbarUserToggle(slim);

    public string NotificationDropdownMenu() => Current.NotificationDropdownMenu();

    public string UserDropdownMenu() => Current.UserDropdownMenu();

    public string AppLauncherMenu() => Current.AppLauncherMenu();

    public string NavbarDropdownCard(bool emphasis = false) => Current.NavbarDropdownCard(emphasis);

    public string NavbarDropdownScroll() => Current.NavbarDropdownScroll();

    public string NotificationHeader() => Current.NotificationHeader();

    public string NotificationHeaderContent() => Current.NotificationHeaderContent();

    public string NotificationTitle() => Current.NotificationTitle();

    public string NotificationMarkAllButton() => Current.NotificationMarkAllButton();

    public string NotificationBody() => Current.NotificationBody();

    public string NotificationItem(bool read, bool last = false) => Current.NotificationItem(read, last);

    public string NotificationItemContent() => Current.NotificationItemContent();

    public string NotificationItemMain() => Current.NotificationItemMain();

    public string NotificationItemAvatar() => Current.NotificationItemAvatar();

    public string NotificationItemText() => Current.NotificationItemText();

    public string NotificationItemTitle() => Current.NotificationItemTitle();

    public string NotificationItemMessage() => Current.NotificationItemMessage();

    public string NotificationItemAgo() => Current.NotificationItemAgo();

    public string NotificationItemTime() => Current.NotificationItemTime();

    public string NotificationItemActions() => Current.NotificationItemActions();

    public string NotificationItemActionsToggle() => Current.NotificationItemActionsToggle();

    public string NotificationFooter() => Current.NotificationFooter();

    public string NotificationFooterContent() => Current.NotificationFooterContent();

    public string NotificationFooterLink() => Current.NotificationFooterLink();

    public string NotificationEmpty() => Current.NotificationEmpty();

    public string UserDropdownHeader() => Current.UserDropdownHeader();

    public string UserDropdownName() => Current.UserDropdownName();

    public string UserDropdownContent() => Current.UserDropdownContent();

    public string UserDropdownLinks(bool footer = false) => Current.UserDropdownLinks(footer);

    public string UserDropdownLink() => Current.UserDropdownLink();

    public string UserDropdownLinkIcon() => Current.UserDropdownLinkIcon();

    public string UserDropdownFooter() => Current.UserDropdownFooter();

    public string UserDropdownSignOut() => Current.UserDropdownSignOut();

    public string UserDropdownSignOutButton() => Current.UserDropdownSignOutButton();

    public string UserDropdownLegal() => Current.UserDropdownLegal();

    public string AppLauncherBody() => Current.AppLauncherBody();

    public string AppLauncherGrid() => Current.AppLauncherGrid();

    public string AppLauncherColumn() => Current.AppLauncherColumn();

    public string AppLauncherItem() => Current.AppLauncherItem();

    public string AppLauncherItemTitle(bool media = true) => Current.AppLauncherItemTitle(media);

    public string SearchBox(bool navbar = false) => Current.SearchBox(navbar);

    public string SearchBoxForm() => Current.SearchBoxForm();

    public string SearchBoxInput(bool pill = true, Size size = Size.Medium) => Current.SearchBoxInput(pill, size);

    public string SearchBoxIcon() => Current.SearchBoxIcon();

    public string SearchBoxDismiss() => Current.SearchBoxDismiss();

    public string SearchBoxMenu() => Current.SearchBoxMenu();

    public string SearchBoxList() => Current.SearchBoxList();

    public string SearchBoxCount() => Current.SearchBoxCount();

    public string SearchBoxGroupTitle() => Current.SearchBoxGroupTitle();

    public string SearchBoxGroup() => Current.SearchBoxGroup();

    public string SearchBoxItem(bool active = false) => Current.SearchBoxItem(active);

    public string SearchBoxDivider() => Current.SearchBoxDivider();

    public string SearchBoxStatus() => Current.SearchBoxStatus();

    public string ThemeToggleSlim() => Current.ThemeToggleSlim();

    public string ThemeToggleSlimIcon() => Current.ThemeToggleSlimIcon();

    public string ThemeToggleSlimText() => Current.ThemeToggleSlimText();

    public string SettingsPanel() => Current.SettingsPanel();

    public string SettingsPanelHeader() => Current.SettingsPanelHeader();

    public string SettingsPanelHeaderTop() => Current.SettingsPanelHeaderTop();

    public string SettingsPanelTitle() => Current.SettingsPanelTitle();

    public string SettingsPanelTitleIcon() => Current.SettingsPanelTitleIcon();

    public string SettingsPanelSubtitle() => Current.SettingsPanelSubtitle();

    public string SettingsPanelCloseButton() => Current.SettingsPanelCloseButton();

    public string SettingsPanelResetButton() => Current.SettingsPanelResetButton();

    public string SettingsPanelResetIcon() => Current.SettingsPanelResetIcon();

    public string SettingsPanelBody() => Current.SettingsPanelBody();

    public string SettingsPanelItem(bool first = false) => Current.SettingsPanelItem(first);

    public string SettingsPanelSwitchItem() => Current.SettingsPanelSwitchItem();

    public string SettingsPanelItemTitle(bool compact = false) => Current.SettingsPanelItemTitle(compact);

    public string SettingsPanelItemDescription() => Current.SettingsPanelItemDescription();

    public string SettingsPanelOptions() => Current.SettingsPanelOptions();

    public string SettingsPanelOptionColumn(int perRow) => Current.SettingsPanelOptionColumn(perRow);

    public string SettingsPanelOptionInput() => Current.SettingsPanelOptionInput();

    public string SettingsPanelOptionLabel() => Current.SettingsPanelOptionLabel();

    public string SettingsPanelOptionPreview() => Current.SettingsPanelOptionPreview();

    public string SettingsPanelOptionImage() => Current.SettingsPanelOptionImage();

    public string SettingsPanelOptionText() => Current.SettingsPanelOptionText();

    public string SettingsPanelSwitchRow() => Current.SettingsPanelSwitchRow();

    public string SettingsPanelSwitch() => Current.SettingsPanelSwitch();

    public string SettingsPanelSwitchInput() => Current.SettingsPanelSwitchInput();

    public string SettingsPanelHint() => Current.SettingsPanelHint();

    public string SettingsToggle() => Current.SettingsToggle();

    public string SettingsToggleBody() => Current.SettingsToggleBody();

    public string SettingsToggleIcon() => Current.SettingsToggleIcon();

    public string SettingsToggleText() => Current.SettingsToggleText();

    public string ModalOpen() => Current.ModalOpen();

    public string? ModalLevel(int level) => Current.ModalLevel(level);

    public int ModalLevels => Current.ModalLevels;

    public string FloatingInitial() => Current.FloatingInitial();

    // Forms (#19, #20).

    public string FieldValidation(bool valid) => Current.FieldValidation(valid);

    public string FormInput(Size size = Size.Medium, bool plaintext = false) => Current.FormInput(size, plaintext);

    public string FormSelect(Size size = Size.Medium) => Current.FormSelect(size);

    public string FormRange() => Current.FormRange();

    public string FormSwitch(bool inline = false) => Current.FormSwitch(inline);

    public string FormCheckInputStandalone() => Current.FormCheckInputStandalone();

    public string FormHelp() => Current.FormHelp();

    public string FormField(bool horizontal = false, bool margin = true) => Current.FormField(horizontal, margin);

    public string FormFieldTooltip() => Current.FormFieldTooltip();

    public string FormLabelHorizontal(Breakpoint breakpoint, int columns, Size size = Size.Medium, bool legend = false) =>
        Current.FormLabelHorizontal(breakpoint, columns, size, legend);

    public string FormControlColumn(Breakpoint breakpoint, int columns) => Current.FormControlColumn(breakpoint, columns);

    public string FloatingLabel() => Current.FloatingLabel();

    public string FormIconLabel() => Current.FormIconLabel();

    public string ValidationFeedback(bool valid, bool tooltip = false) => Current.ValidationFeedback(valid, tooltip);

    public string ValidationSummaryList() => Current.ValidationSummaryList();

    public string InputGroup(Size size = Size.Medium, bool wrap = true, bool hasValidation = false) =>
        Current.InputGroup(size, wrap, hasValidation);

    public string InputGroupText() => Current.InputGroupText();

    public string QuantityGroup(Size size = Size.Medium) => Current.QuantityGroup(size);

    public string QuantityButton(Size size = Size.Medium) => Current.QuantityButton(size);

    public string QuantityInput(Size size = Size.Medium) => Current.QuantityInput(size);

    public string InputSpinNone() => Current.InputSpinNone();

    // Confirmation dialog (#72)

    public string ConfirmField() => Current.ConfirmField();

    // Wizard (#24).

    public string Wizard() => Current.Wizard();

    public string WizardHeader() => Current.WizardHeader();

    public string WizardBody() => Current.WizardBody();

    public string WizardFooter() => Current.WizardFooter();

    public string WizardVerticalLayout() => Current.WizardVerticalLayout();

    public string WizardVerticalNavColumn(Breakpoint breakpoint) => Current.WizardVerticalNavColumn(breakpoint);

    public string WizardVerticalContentColumn(Breakpoint breakpoint) => Current.WizardVerticalContentColumn(breakpoint);

    public string WizardVerticalNavScroll() => Current.WizardVerticalNavScroll();

    public string WizardNav(bool vertical, Breakpoint breakpoint, bool success) => Current.WizardNav(vertical, breakpoint, success);

    public string WizardNavItem() => Current.WizardNavItem();

    public string WizardNavLink(bool vertical, Breakpoint breakpoint, bool done, bool complete) =>
        Current.WizardNavLink(vertical, breakpoint, done, complete);

    public string WizardNavLinkContent(bool vertical, Breakpoint breakpoint) => Current.WizardNavLinkContent(vertical, breakpoint);

    public string WizardStepCircleParent() => Current.WizardStepCircleParent();

    public string WizardStepCircle() => Current.WizardStepCircle();

    public string WizardStepIcon() => Current.WizardStepIcon();

    public string WizardStepCheck() => Current.WizardStepCheck();

    public string WizardStepTitle(bool vertical, Breakpoint breakpoint) => Current.WizardStepTitle(vertical, breakpoint);

    public string WizardStepOptional() => Current.WizardStepOptional();

    public string WizardPager() => Current.WizardPager();

    public string WizardPagerEnd() => Current.WizardPagerEnd();

    public string WizardPreviousButton() => Current.WizardPreviousButton();

    public string WizardSkipButton() => Current.WizardSkipButton();

    public string WizardNextButton() => Current.WizardNextButton();

    public string WizardButtonIcon(bool end) => Current.WizardButtonIcon(end);

    // DatePicker (#22)

    public string DatePicker() => Current.DatePicker();

    public string DatePickerInput(Size size = Size.Medium) => Current.DatePickerInput(size);

    public string DatePickerToggle() => Current.DatePickerToggle();

    public string DatePickerPopup() => Current.DatePickerPopup();

    public string DatePickerInline() => Current.DatePickerInline();

    public string DatePickerTime() => Current.DatePickerTime();

    public string DatePickerTimeInput() => Current.DatePickerTimeInput();

    public string DatePickerTimeSeparator() => Current.DatePickerTimeSeparator();

    public string DatePickerMeridiem() => Current.DatePickerMeridiem();

    public string DatePickerFooter() => Current.DatePickerFooter();

    public string DatePickerFooterButton() => Current.DatePickerFooterButton();

    public string DateCalendar(bool inline = false) => Current.DateCalendar(inline);

    public string DateCalendarHeader() => Current.DateCalendarHeader();

    public string DateCalendarNavButton() => Current.DateCalendarNavButton();

    public string DateCalendarTitle() => Current.DateCalendarTitle();

    public string DateCalendarYear() => Current.DateCalendarYear();

    public string DateCalendarGrid() => Current.DateCalendarGrid();

    public string DateCalendarWeekday() => Current.DateCalendarWeekday();

    public string DateCalendarDay(DateCalendarDayState state) => Current.DateCalendarDay(state);

    // FileDropZone, Rating and RangeSlider (#23).

    public string FileDropZone(FileDropZoneVariant variant, bool dragOver = false, bool disabled = false) =>
        Current.FileDropZone(variant, dragOver, disabled);

    public string FileDropZoneInput() => Current.FileDropZoneInput();

    public string FileDropZoneMessage() => Current.FileDropZoneMessage();

    public string FileDropZoneIcon() => Current.FileDropZoneIcon();

    public string FileDropZoneFiles() => Current.FileDropZoneFiles();

    public string FileDropZoneFile(FileUploadStatus status) => Current.FileDropZoneFile(status);

    public string FileDropZoneThumbnailFrame() => Current.FileDropZoneThumbnailFrame();

    public string FileDropZoneThumbnail() => Current.FileDropZoneThumbnail();

    public string FileDropZoneFileBody() => Current.FileDropZoneFileBody();

    public string FileDropZoneFileMeta() => Current.FileDropZoneFileMeta();

    public string FileDropZoneFileName() => Current.FileDropZoneFileName();

    public string FileDropZoneFileSize() => Current.FileDropZoneFileSize();

    public string FileDropZoneProgress() => Current.FileDropZoneProgress();

    public string FileDropZoneError() => Current.FileDropZoneError();

    public string FileDropZoneFileButton() => Current.FileDropZoneFileButton();

    public string FileDropZoneImageFrame() => Current.FileDropZoneImageFrame();

    public string FileDropZoneImagePreview() => Current.FileDropZoneImagePreview();

    public string FileDropZoneImageButton(bool end) => Current.FileDropZoneImageButton(end);

    public string Rating(Size size = Size.Medium, bool readOnly = false) => Current.Rating(size, readOnly);

    public string RatingStar(RatingStarFill fill) => Current.RatingStar(fill);

    public string RatingIcon(bool filled) => Current.RatingIcon(filled);

    public string RatingInput() => Current.RatingInput();

    public string RatingHit(bool half, bool end) => Current.RatingHit(half, end);

    public string RatingNative() => Current.RatingNative();

    public string RangeSlider(Color color = Color.Primary, RangeSliderTrack track = RangeSliderTrack.Default,
        RangeSliderHandle handle = RangeSliderHandle.Default, bool solidHandle = false, bool dual = false) =>
        Current.RangeSlider(color, track, handle, solidHandle, dual);

    public string RangeSliderRail() => Current.RangeSliderRail();

    public string RangeSliderConnect() => Current.RangeSliderConnect();

    public string RangeSliderInput(bool upper) => Current.RangeSliderInput(upper);

    public string RangeSliderTooltip(bool upper) => Current.RangeSliderTooltip(upper);

    public string RangeSliderMarks() => Current.RangeSliderMarks();

    public string RangeSliderMark() => Current.RangeSliderMark();

    public string RangeSliderNative() => Current.RangeSliderNative();

    // Select and MultiSelect (#21).

    public string Select(bool multiple = false, bool open = false, bool disabled = false) => Current.Select(multiple, open, disabled);

    public string SelectControl(Size size = Size.Medium) => Current.SelectControl(size);

    public string SelectSearch() => Current.SelectSearch();

    public string SelectTag() => Current.SelectTag();

    public string SelectTagRemove() => Current.SelectTagRemove();

    public string SelectClear() => Current.SelectClear();

    public string SelectMenu() => Current.SelectMenu();

    public string SelectList() => Current.SelectList();

    public string SelectGroup() => Current.SelectGroup();

    public string SelectGroupHeader() => Current.SelectGroupHeader();

    public string SelectOption(bool active = false, bool selected = false, bool disabled = false) => Current.SelectOption(active, selected, disabled);

    public string SelectStatus() => Current.SelectStatus();

    // Diferencias (#69)

    public string DiffView(DiffViewMode mode, bool lineNumbers = true) => Current.DiffView(mode, lineNumbers);

    public string MergeView(bool lineNumbers = true) => Current.MergeView(lineNumbers);

    public string DiffToolbar() => Current.DiffToolbar();

    public string DiffStats() => Current.DiffStats();

    public string DiffStat(bool inserted) => Current.DiffStat(inserted);

    public string DiffHeader() => Current.DiffHeader();

    public string DiffHeaderCell() => Current.DiffHeaderCell();

    public string DiffHeaderTitle() => Current.DiffHeaderTitle();

    public string DiffHeaderMeta() => Current.DiffHeaderMeta();

    public string DiffBody(bool scrollable = false) => Current.DiffBody(scrollable);

    public string DiffRow() => Current.DiffRow();

    public string DiffLineNumber(DiffCellKind kind) => Current.DiffLineNumber(kind);

    public string DiffMarker(DiffCellKind kind) => Current.DiffMarker(kind);

    public string DiffCode(DiffCellKind kind) => Current.DiffCode(kind);

    public string DiffWord(bool inserted) => Current.DiffWord(inserted);

    public string DiffGap() => Current.DiffGap();

    public string DiffGapToggle() => Current.DiffGapToggle();

    public string DiffEmpty() => Current.DiffEmpty();

    public string MergeToolbar(bool resolved) => Current.MergeToolbar(resolved);

    public string MergeToolbarLabel() => Current.MergeToolbarLabel();

    public string MergeStatus(bool resolved) => Current.MergeStatus(resolved);

    public string MergeResult() => Current.MergeResult();

    public string MergeResultTitle() => Current.MergeResultTitle();

    public string MergeResultCode() => Current.MergeResultCode();

    // Visualization (#32)

    public string Timeline() => Current.Timeline();

    public string TimelineItem() => Current.TimelineItem();

    public string TimelineItemRow() => Current.TimelineItemRow();

    public string TimelineMarkerColumn() => Current.TimelineMarkerColumn();

    public string TimelineMarker() => Current.TimelineMarker();

    public string TimelineIcon() => Current.TimelineIcon();

    public string TimelineIconContent(Color? color = null) => Current.TimelineIconContent(color);

    public string TimelineBar() => Current.TimelineBar();

    public string TimelineBodyColumn() => Current.TimelineBodyColumn();

    public string TimelineHeader() => Current.TimelineHeader();

    public string TimelineTitleGroup() => Current.TimelineTitleGroup();

    public string TimelineTitle() => Current.TimelineTitle();

    public string TimelineTime() => Current.TimelineTime();

    public string TimelineTimeIcon() => Current.TimelineTimeIcon();

    public string TimelineByline() => Current.TimelineByline();

    public string TimelineContent() => Current.TimelineContent();

    public string TreeView() => Current.TreeView();

    public string TreeViewGroup() => Current.TreeViewGroup();

    public string TreeViewItem() => Current.TreeViewItem();

    public string TreeViewRow(bool expandable, bool expanded = false, bool selected = false) => Current.TreeViewRow(expandable, expanded, selected);

    public string TreeViewSummary() => Current.TreeViewSummary();

    public string TreeViewText() => Current.TreeViewText();

    public string TreeViewIcon() => Current.TreeViewIcon();

    public string TreeViewCheckbox() => Current.TreeViewCheckbox();

    public string TreeViewBadge() => Current.TreeViewBadge();

    public string TreeViewDot(Color color) => Current.TreeViewDot(color);

    public string StatCard(StatCardLayout layout) => Current.StatCard(layout);

    public string StatCardBody() => Current.StatCardBody();

    public string StatCardHeader() => Current.StatCardHeader();

    public string StatCardIcon(StatCardLayout layout, Color? color = null) => Current.StatCardIcon(layout, color);

    public string StatCardTitle(StatCardLayout layout) => Current.StatCardTitle(layout);

    public string StatCardValue(StatCardLayout layout) => Current.StatCardValue(layout);

    public string StatCardSubtitle(StatCardLayout layout) => Current.StatCardSubtitle(layout);

    public string StatCardTrend(Color color) => Current.StatCardTrend(color);

    public string EmptyState() => Current.EmptyState();

    public string EmptyStateIcon() => Current.EmptyStateIcon();

    public string EmptyStateImage(bool? dark = null) => Current.EmptyStateImage(dark);

    public string EmptyStateTitle() => Current.EmptyStateTitle();

    public string EmptyStateDescription() => Current.EmptyStateDescription();

    public string EmptyStateActions() => Current.EmptyStateActions();

    public string SectionTitle() => Current.SectionTitle();

    public string SectionTitleIcon() => Current.SectionTitleIcon();

    public string SectionTitleBody() => Current.SectionTitleBody();

    public string SectionTitleHeading(Color color) => Current.SectionTitleHeading(color);

    public string SectionTitleText() => Current.SectionTitleText();

    public string SectionTitleLine(Color color) => Current.SectionTitleLine(color);

    public string SectionTitleSubtitle() => Current.SectionTitleSubtitle();

    public string CountUp() => Current.CountUp();

    public string TypedText() => Current.TypedText();

    public string TypedTextCursor() => Current.TypedTextCursor();

    // Tables (#31).

    public string Table(Color? color = null, bool striped = false, bool stripedColumns = false, bool hover = false,
        bool bordered = false, bool borderless = false, bool small = false) =>
        Current.Table(color, striped, stripedColumns, hover, bordered, borderless, small);

    public string TableResponsive(Breakpoint breakpoint = Breakpoint.ExtraSmall) => Current.TableResponsive(breakpoint);

    public string TableVariant(Color color) => Current.TableVariant(color);

    public string TableActive() => Current.TableActive();

    public string TableCaptionTop() => Current.TableCaptionTop();

    public string DataTable(bool loading = false) => Current.DataTable(loading);

    public string DataTableTable() => Current.DataTableTable();

    public string DataTableToolbar() => Current.DataTableToolbar();

    public string DataTableBulkActions() => Current.DataTableBulkActions();

    public string DataTableHeaderCell(Alignment alignment = Alignment.Start) => Current.DataTableHeaderCell(alignment);

    public string DataTableCell(Alignment alignment = Alignment.Start) => Current.DataTableCell(alignment);

    public string DataTableSortButton(DataTableSortDirection? direction = null) => Current.DataTableSortButton(direction);

    public string DataTableSortOrder() => Current.DataTableSortOrder();

    public string DataTableCheckCell() => Current.DataTableCheckCell();

    public string DataTableCheck() => Current.DataTableCheck();

    public string DataTableStatus() => Current.DataTableStatus();

    public string DataTableFooter() => Current.DataTableFooter();

    public string DataTableInfo() => Current.DataTableInfo();

    public string DataTableViewAll() => Current.DataTableViewAll();

    public string DataTablePagination() => Current.DataTablePagination();

    // Sortable (#33).

    public string SortableList(Orientation orientation, bool empty = false) => Current.SortableList(orientation, empty);

    public string SortableItem(SortableItemState state = SortableItemState.Normal, bool draggable = false) => Current.SortableItem(state, draggable);

    public string SortableHandle(bool interactive = true) => Current.SortableHandle(interactive);

    public string SortableMirror() => Current.SortableMirror();

    public string SortableDragging() => Current.SortableDragging();

    // Rich text editor (#35).

    public string RichTextEditor() => Current.RichTextEditor();

    // Code editor (#68).

    public string CodeEditor(bool readOnly = false) => Current.CodeEditor(readOnly);

    public string CodeEditorFallback() => Current.CodeEditorFallback();

    // Maps (#37).

    public string LeafletMap() => Current.LeafletMap();

    public string LeafletMapStatic() => Current.LeafletMapStatic();

    // Calendar (#36).

    public string Calendar() => Current.Calendar();

    public string CalendarToolbar() => Current.CalendarToolbar();

    public string CalendarToolbarGroup() => Current.CalendarToolbarGroup();

    public string CalendarTitle() => Current.CalendarTitle();

    public string CalendarNavButton() => Current.CalendarNavButton();

    public string CalendarTodayButton() => Current.CalendarTodayButton();

    public string CalendarViewButton(bool active = false) => Current.CalendarViewButton(active);

    public string CalendarEvent(Color? color = null) => Current.CalendarEvent(color);

    public string CalendarStatic() => Current.CalendarStatic();

    public string CalendarStaticList() => Current.CalendarStaticList();

    // Charts (#34).

    public string Chart(bool staticFallback = false) => Current.Chart(staticFallback);

    public string ChartCanvas(bool placeholder = false) => Current.ChartCanvas(placeholder);

    // TableOfContents (#106).

    public string TableOfContents(bool sticky = false) => Current.TableOfContents(sticky);

    public string TableOfContentsTitle() => Current.TableOfContentsTitle();

    public string TableOfContentsList(int depth = 0) => Current.TableOfContentsList(depth);

    public string TableOfContentsItem() => Current.TableOfContentsItem();

    public string TableOfContentsLink(bool active = false) => Current.TableOfContentsLink(active);

    // CommandPalette (#105).

    public string CommandPaletteDialog() => Current.CommandPaletteDialog();

    public string CommandPaletteContent() => Current.CommandPaletteContent();

    public string CommandPaletteSearch() => Current.CommandPaletteSearch();

    public string CommandPaletteIcon() => Current.CommandPaletteIcon();

    public string CommandPaletteInput() => Current.CommandPaletteInput();

    public string CommandPaletteList() => Current.CommandPaletteList();

    public string CommandPaletteGroupTitle() => Current.CommandPaletteGroupTitle();

    public string CommandPaletteItem(bool active = false) => Current.CommandPaletteItem(active);

    public string CommandPaletteItemText() => Current.CommandPaletteItemText();

    public string CommandPaletteItemDetail() => Current.CommandPaletteItemDetail();

    public string CommandPaletteMark() => Current.CommandPaletteMark();

    public string CommandPaletteStatus() => Current.CommandPaletteStatus();

    // LinkPreview (#107).

    public string LinkPreview() => Current.LinkPreview();

    public string LinkPreviewPanel() => Current.LinkPreviewPanel();

    public string LinkPreviewBody() => Current.LinkPreviewBody();

    public string LinkPreviewLoading() => Current.LinkPreviewLoading();

    // ZoomPanViewer (#108).

    public string ZoomPanViewer(bool interactive = true, bool fullscreen = false) => Current.ZoomPanViewer(interactive, fullscreen);

    public string ZoomPanViewerToolbar() => Current.ZoomPanViewerToolbar();

    public string ZoomPanViewerButton() => Current.ZoomPanViewerButton();

    public string ZoomPanViewerLevel() => Current.ZoomPanViewerLevel();

    public string ZoomPanViewerViewport() => Current.ZoomPanViewerViewport();

    public string ZoomPanViewerContent() => Current.ZoomPanViewerContent();

    // Apps (#42): Kanban, Chat, EmojiPicker, Email and FileManager.

    public string Kanban() => Current.Kanban();

    public string KanbanColumn() => Current.KanbanColumn();

    public string KanbanColumnHeader() => Current.KanbanColumnHeader();

    public string KanbanColumnTitle() => Current.KanbanColumnTitle();

    public string KanbanColumnCount() => Current.KanbanColumnCount();

    public string KanbanColumnActions() => Current.KanbanColumnActions();

    public string KanbanColumnBody() => Current.KanbanColumnBody();

    public string KanbanItem() => Current.KanbanItem();

    public string KanbanColumnFooter() => Current.KanbanColumnFooter();

    public string Chat() => Current.Chat();

    public string ChatSidebar() => Current.ChatSidebar();

    public string ChatMain() => Current.ChatMain();

    public string ChatConversationList() => Current.ChatConversationList();

    public string ChatConversationListItems() => Current.ChatConversationListItems();

    public string ChatConversationItem() => Current.ChatConversationItem();

    public string ChatConversation(bool active = false) => Current.ChatConversation(active);

    public string ChatConversationAvatar() => Current.ChatConversationAvatar();

    public string ChatConversationText() => Current.ChatConversationText();

    public string ChatConversationTop() => Current.ChatConversationTop();

    public string ChatConversationName(bool unread = false) => Current.ChatConversationName(unread);

    public string ChatConversationTime() => Current.ChatConversationTime();

    public string ChatConversationBottom() => Current.ChatConversationBottom();

    public string ChatConversationPreview(bool unread = false) => Current.ChatConversationPreview(unread);

    public string ChatConversationUnread() => Current.ChatConversationUnread();

    public string ChatHeader() => Current.ChatHeader();

    public string ChatHeaderText() => Current.ChatHeaderText();

    public string ChatHeaderTitle() => Current.ChatHeaderTitle();

    public string ChatHeaderSubtitle() => Current.ChatHeaderSubtitle();

    public string ChatHeaderActions() => Current.ChatHeaderActions();

    public string ChatThread() => Current.ChatThread();

    public string ChatThreadContent() => Current.ChatThreadContent();

    public string ChatMessage(bool own = false) => Current.ChatMessage(own);

    public string ChatMessageAvatar() => Current.ChatMessageAvatar();

    public string ChatMessageAvatarSpacer() => Current.ChatMessageAvatarSpacer();

    public string ChatMessageBody(bool own = false) => Current.ChatMessageBody(own);

    public string ChatMessageAuthor() => Current.ChatMessageAuthor();

    public string ChatMessageBubble(bool own = false) => Current.ChatMessageBubble(own);

    public string ChatMessageMeta(bool own = false) => Current.ChatMessageMeta(own);

    public string ChatSeparator() => Current.ChatSeparator();

    public string ChatSeparatorText() => Current.ChatSeparatorText();

    public string ChatComposer() => Current.ChatComposer();

    public string ChatComposerInput() => Current.ChatComposerInput();

    public string ChatComposerSend() => Current.ChatComposerSend();

    public string EmojiPickerToggle() => Current.EmojiPickerToggle();

    public string EmojiPickerMenu() => Current.EmojiPickerMenu();

    public string EmojiPickerScroll() => Current.EmojiPickerScroll();

    public string EmojiPickerCategory() => Current.EmojiPickerCategory();

    public string EmojiPickerCategoryTitle() => Current.EmojiPickerCategoryTitle();

    public string EmojiPickerGrid() => Current.EmojiPickerGrid();

    public string EmojiPickerItem() => Current.EmojiPickerItem();

    public string EmailList() => Current.EmailList();

    public string EmailListToolbar() => Current.EmailListToolbar();

    public string EmailListEmpty() => Current.EmailListEmpty();

    public string EmailListItems() => Current.EmailListItems();

    public string EmailListItem(bool unread = false, bool selected = false) => Current.EmailListItem(unread, selected);

    public string EmailListStar(bool starred = false) => Current.EmailListStar(starred);

    public string EmailListAvatar() => Current.EmailListAvatar();

    public string EmailListLink() => Current.EmailListLink();

    public string EmailListSender() => Current.EmailListSender();

    public string EmailListSummary() => Current.EmailListSummary();

    public string EmailListSubject() => Current.EmailListSubject();

    public string EmailListPreview() => Current.EmailListPreview();

    public string EmailListAttachment() => Current.EmailListAttachment();

    public string EmailListDate() => Current.EmailListDate();

    public string EmailView() => Current.EmailView();

    public string EmailViewToolbar() => Current.EmailViewToolbar();

    public string EmailViewSubject() => Current.EmailViewSubject();

    public string EmailViewHeader() => Current.EmailViewHeader();

    public string EmailViewHeaderText() => Current.EmailViewHeaderText();

    public string EmailViewSender() => Current.EmailViewSender();

    public string EmailViewAddress() => Current.EmailViewAddress();

    public string EmailViewRecipients() => Current.EmailViewRecipients();

    public string EmailViewDate() => Current.EmailViewDate();

    public string EmailViewBody() => Current.EmailViewBody();

    public string EmailViewAttachments() => Current.EmailViewAttachments();

    public string EmailViewAttachmentsTitle() => Current.EmailViewAttachmentsTitle();

    public string EmailViewAttachmentList() => Current.EmailViewAttachmentList();

    public string EmailViewFooter() => Current.EmailViewFooter();

    public string EmailAttachmentItem() => Current.EmailAttachmentItem();

    public string EmailAttachment() => Current.EmailAttachment();

    public string EmailAttachmentIcon() => Current.EmailAttachmentIcon();

    public string EmailAttachmentName() => Current.EmailAttachmentName();

    public string EmailAttachmentSize() => Current.EmailAttachmentSize();

    public string FileManager() => Current.FileManager();

    public string FileManagerToolbar() => Current.FileManagerToolbar();

    public string FileManagerToolbarContent() => Current.FileManagerToolbarContent();

    public string FileManagerViewToggle() => Current.FileManagerViewToggle();

    public string FileManagerViewButton(bool active = false) => Current.FileManagerViewButton(active);

    public string FileManagerEmpty() => Current.FileManagerEmpty();

    public string FileManagerGrid() => Current.FileManagerGrid();

    public string FileManagerTile(bool selected = false) => Current.FileManagerTile(selected);

    public string FileManagerTileCheck() => Current.FileManagerTileCheck();

    public string FileManagerTileIcon(bool folder = false) => Current.FileManagerTileIcon(folder);

    public string FileManagerTileName() => Current.FileManagerTileName();

    public string FileManagerTileDetail() => Current.FileManagerTileDetail();

    public string FileManagerTable() => Current.FileManagerTable();

    public string FileManagerRow(bool selected = false) => Current.FileManagerRow(selected);

    public string FileManagerCheckCell() => Current.FileManagerCheckCell();

    public string FileManagerNameCell() => Current.FileManagerNameCell();

    public string FileManagerRowIcon(bool folder = false) => Current.FileManagerRowIcon(folder);

    public string FileManagerRowName() => Current.FileManagerRowName();

    public string FileManagerMetaCell() => Current.FileManagerMetaCell();

    public string FileManagerSortButton(bool active = false) => Current.FileManagerSortButton(active);
}
