using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Themes.Phoenix;

/// <summary>
/// <see cref="IStyleProvider"/> of the Phoenix theme: the Bootstrap 5.3 vocabulary of
/// <see cref="Bootstrap5StyleProvider"/> with the classes of the Phoenix theme (<c>phoenix.css</c>, ADR-019). It is registered by
/// <c>AddPhoenixTheme()</c>.
/// </summary>
/// <remarks>
/// <para>Differences from <see cref="Bootstrap5StyleProvider"/> (defined by <c>phoenix.css</c>; the contract is
/// checked by <c>PhoenixThemeContractTests</c>):</para>
/// <list type="bullet">
///   <item><see cref="ButtonVariant.Neutral"/> → <c>btn-phoenix-*</c> (in Bootstrap it falls back to
///   <c>btn-outline-*</c>).</item>
///   <item>The theme only defines <c>btn-subtle-*</c> and <c>btn-phoenix-*</c> for <c>primary</c>…<c>danger</c>: with <see cref="Color.Light"/> and
///   <see cref="Color.Dark"/>, <see cref="ButtonVariant.Subtle"/> falls back to <c>btn-light</c>/<c>btn-dark</c> and
///   <see cref="ButtonVariant.Neutral"/> to <c>btn-outline-light</c>/<c>btn-outline-dark</c>.</item>
///   <item>Alerts (<see cref="Alert"/>): in the Phoenix theme <c>alert-primary</c> is <b>solid</b> (white text on the
///   color), while in Bootstrap it is subtle. So that each <see cref="AlertVariant"/> looks the same with
///   both themes, <see cref="AlertVariant.Subtle"/> (the default) uses <c>alert-subtle-*</c>,
///   <see cref="AlertVariant.Solid"/> <c>alert-*</c>, and <see cref="AlertVariant.Outline"/>/<see
///   cref="AlertVariant.Neutral"/> <c>alert-outline-*</c>/<c>alert-phoenix-*</c>.</item>
///   <item>Alert icon (<see cref="AlertIcon"/>): <c>fs-5</c>, which in the theme's scale is equivalent to the
///   <c>fs-3</c> of Bootstrap.</item>
/// </list>
/// <para>Unchanged: button groups and toolbars, close button, spinners, progress bars,
/// placeholders, <c>Solid</c> and <c>Subtle</c> badges (<see cref="BadgeVariant.Soft"/> does change: <c>badge-phoenix</c>),
/// text and background utilities (<c>text-body-highlight</c>…), checkboxes and the
/// theme switch (<c>theme-control-toggle</c> / <c>theme-control-toggle-label</c>).</para>
/// <para>Stateless and thread-safe (singleton). To tweak it, inherit from this class and register it with
/// <c>UseStyleProvider&lt;T&gt;()</c> after <c>AddPhoenixTheme()</c>.</para>
/// </remarks>
public class PhoenixStyleProvider : Bootstrap5StyleProvider
{
    /// <inheritdoc />
    public override string Button(ButtonVariant variant, Color color, Size size = Size.Medium)
    {
        if (variant == ButtonVariant.Subtle && !HasPhoenixButtonVariants(color))
        {
            return base.Button(ButtonVariant.Solid, color, size);
        }

        return base.Button(variant, color, size);
    }

    /// <summary>
    /// <c>btn-phoenix-*</c> (neutral background, colored text). Colors without that variant in Phoenix
    /// (<c>light</c>, <c>dark</c>) fall back to <c>btn-outline-*</c>.
    /// </summary>
    protected override string ButtonNeutralVariant(Color color) =>
        HasPhoenixButtonVariants(color) ? $"btn-phoenix-{color.ToCssName()}" : base.ButtonNeutralVariant(color);

    /// <summary>
    /// Alert variant classes with the Phoenix ones: <see cref="AlertVariant.Subtle"/> →
    /// <c>alert-subtle-*</c> (the look of <c>alert-*</c> in Bootstrap), <see cref="AlertVariant.Solid"/> →
    /// <c>alert-*</c> (solid in Phoenix), <see cref="AlertVariant.Outline"/> → <c>alert-outline-*</c> and
    /// <see cref="AlertVariant.Neutral"/> → <c>alert-phoenix-*</c>.
    /// </summary>
    protected override string AlertVariantClass(AlertVariant variant, Color color)
    {
        var nombre = color.ToCssName();
        return variant switch
        {
            AlertVariant.Subtle => $"alert-subtle-{nombre}",
            AlertVariant.Solid => $"alert-{nombre}",
            AlertVariant.Outline => $"alert-outline-{nombre}",
            AlertVariant.Neutral => $"alert-phoenix-{nombre}",
            _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
        };
    }

    /// <summary><see cref="BadgeVariant.Soft"/> with the Phoenix badges: <c>badge-phoenix badge-phoenix-*</c>.</summary>
    protected override string BadgeSoftClass(Color color) => $"badge-phoenix badge-phoenix-{color.ToCssName()}";

    /// <summary><see cref="NavVariant.Segmented"/> with the Phoenix pills: <c>nav-phoenix-pills</c>.</summary>
    protected override string NavSegmentedClass() => "nav-phoenix-pills";

    /// <inheritdoc />
    /// <remarks>The Phoenix side panel: <c>phoenix-offcanvas</c>, <c>phoenix-offcanvas-{position}</c> and
    /// <c>phoenix-offcanvas-fixed</c>.</remarks>
    public override string ContainedOffcanvas(Placement placement = Placement.Start, bool @fixed = false) =>
        new CssBuilder("phoenix-offcanvas")
            .AddClass($"phoenix-offcanvas-{placement.ToCssName()}")
            .AddClass("phoenix-offcanvas-fixed", @fixed)
            .Build()!;

    /// <inheritdoc />
    public override string ContainedOffcanvasBackdrop(Breakpoint responsive = Breakpoint.ExtraSmall) =>
        new CssBuilder("phoenix-offcanvas-backdrop")
            .AddClass(() => $"d{responsive.ToInfix()}-none", responsive != Breakpoint.ExtraSmall)
            .Build()!;

    /// <inheritdoc />
    public override string ContainedOffcanvasContainer() => "phoenix-offcanvas-container";

    /// <inheritdoc />
    /// <remarks><c>fs-5</c> of the theme's scale.</remarks>
    public override string AlertIcon() => "fs-5 me-3 flex-shrink-0";

    /// <summary>
    /// If Phoenix defines <c>btn-subtle-*</c> and <c>btn-phoenix-*</c> for the color (<c>$button-colors</c>:
    /// theme colors except <c>light</c> and <c>dark</c>).
    /// </summary>
    protected static bool HasPhoenixButtonVariants(Color color) =>
        color.IsThemeColor() && color is not (Color.Light or Color.Dark);

    // ---------------------------------------------------------------------------------------------------
    // Content components (M2, issue #13). Cards, lists, pagination, avatars and indicators use
    // the same classes as Bootstrap5StyleProvider (avatar-*, icon-indicator-* come from the Phoenix SCSS).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    /// <remarks>Phoenix compiles Bootstrap with the <c>phoenix-</c> prefix: <c>--phoenix-breadcrumb-divider</c>.</remarks>
    public override string BreadcrumbDividerProperty() => "--phoenix-breadcrumb-divider";

    // ---------------------------------------------------------------------------------------------------
    // Collapse, Accordion and Nav/Tabs (#14). Collapse, navigation and tabs use the same classes as
    // Bootstrap5StyleProvider except for the segmented navigation (nav-phoenix-pills). The theme's accordion is the Bootstrap one
    // without background or side borders, with "+"/"-" as the icon.
    // ---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Accordion icon class: <see cref="AccordionIcon.Arrow"/> → <c>accordion-button-arrow-icon</c>
    /// because the theme's default icon is "+"/"-".
    /// </summary>
    protected override string? AccordionIconClass(AccordionIcon icon) =>
        icon == AccordionIcon.Arrow ? "accordion-button-arrow-icon" : base.AccordionIconClass(icon);

    /// <inheritdoc />
    /// <remarks>
    /// <c>pt-0</c>, as in the Phoenix examples: the button already leaves the space (<c>$accordion-padding-y</c>) and the
    /// body has no background of its own.
    /// </remarks>
    public override string AccordionBody() => "accordion-body pt-0";

    // ---------------------------------------------------------------------------------------------------
    // Dropdown (#15). Same classes as Bootstrap5StyleProvider; they change the prefix of the alignment variable and
    // the xxl breakpoint.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    /// <remarks>Phoenix compiles Bootstrap with the <c>phoenix-</c> prefix: <c>--phoenix-position</c>.</remarks>
    public override string DropdownPositionProperty() => "--phoenix-position";

    /// <inheritdoc />
    /// <remarks>Phoenix's <c>$grid-breakpoints</c>: as in Bootstrap except <c>xxl</c>, which is 1540 px.</remarks>
    public override int BreakpointMinWidth(Breakpoint breakpoint) =>
        breakpoint == Breakpoint.ExtraLarge2 ? 1540 : base.BreakpointMinWidth(breakpoint);

    // ---------------------------------------------------------------------------------------------------
    // Modal, Offcanvas and Toast (#17). Same classes as Bootstrap5StyleProvider (with phoenix-offcanvas* in the
    // contained offcanvas) except the modal's and the toast header's close icon and the colors of the
    // notifications.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    /// <remarks>Button without background, with <c>p-1</c> padding.</remarks>
    public override string ModalCloseButton() => "btn p-1";

    /// <inheritdoc />
    /// <remarks>
    /// <c>text-white dark__text-gray-1100 bg-primary border-0</c>, so that the
    /// text stays readable in dark mode; <see cref="Color.Light"/> and the non-theme colors use the classes
    /// of Bootstrap.
    /// </remarks>
    public override string Toast(Color? color = null) =>
        color is { } c && HasLightToastText(c)
            ? $"toast text-white dark__text-gray-1100 {BackgroundColor(c)} border-0"
            : base.Toast(color);

    /// <inheritdoc />
    /// <remarks>
    /// In the header, <c>ms-2</c>: Phoenix's <c>--phoenix-toast-padding-x</c> is 0 and the close icon would stick to
    /// the time.
    /// </remarks>
    public override string ToastCloseButton(bool header, Color? color = null) =>
        header ? new CssBuilder(base.ToastCloseButton(header, color)).AddClass("ms-2").Build()! : base.ToastCloseButton(header, color);

    /// <inheritdoc />
    /// <remarks>In Phoenix the text is white with all theme colors except <see cref="Color.Light"/>.</remarks>
    protected override bool HasLightToastText(Color color) =>
        (color.IsThemeColor() && color != Color.Light) || color == Color.Black;

    // ---------------------------------------------------------------------------------------------------
    // Carousel, Scrollspy and Lightbox (#18). Same classes as Bootstrap5StyleProvider: the p4b-* extensions
    // (pause button, enlarged image) are defined by ph4blazor.css. Nothing needs to be overridden.
    // ---------------------------------------------------------------------------------------------------

    // ---------------------------------------------------------------------------------------------------
    // SplitPane (#70), keyboard shortcuts (#71) and prose (#73). Same classes as Bootstrap5StyleProvider: the p4b-*
    // are defined by ph4blazor.css with the Phoenix variables and breakpoints. Nothing needs to be overridden.
    // ---------------------------------------------------------------------------------------------------

    // ---------------------------------------------------------------------------------------------------
    // Authentication and error pages (#30). Bootstrap5StyleProvider already emits the theme's vocabulary
    // (auth-card, auth-title-box, auth-form-box, bg-holder, verification-form, divider-content-center,
    // form-icon-*, d-dark-none…): nothing to override.
    // ---------------------------------------------------------------------------------------------------

    // Top bar widgets (#28) and customization panel (#29). Same classes as
    // Bootstrap5StyleProvider except the theme's own utilities (white-space-nowrap, flex-center, mb-6,
    // text-warning-dark).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string NavbarUserToggle(bool slim = false) =>
        slim ? "lh-1 pe-0 white-space-nowrap" : "lh-1 pe-0";

    /// <inheritdoc />
    public override string UserDropdownSignOutButton() =>
        new CssBuilder(Button(ButtonVariant.Neutral, Color.Secondary)).AddClass("d-flex flex-center w-100").Build()!;

    /// <inheritdoc />
    public override string ThemeToggleSlimIcon() =>
        "d-none d-sm-flex flex-center me-1";

    /// <inheritdoc />
    public override string SettingsPanelHeaderTop() =>
        "pt-1 w-100 mb-6 d-flex justify-content-between align-items-start";

    /// <inheritdoc />
    public override string SettingsPanelTitleIcon() =>
        "me-2 fs-8";

    /// <inheritdoc />
    public override string SettingsPanelResetIcon() =>
        "me-2 fs-10";

    /// <inheritdoc />
    public override string SettingsPanelHint() =>
        "text-warning-dark font-medium fs-9";

    /// <inheritdoc />
    public override string SettingsToggleIcon() =>
        "d-flex flex-center text-primary";

    // Formularios (#19, #20).

    /// <inheritdoc />
    /// <remarks>Read-only text with <c>outline-none</c>.</remarks>
    public override string FormInput(Size size = Size.Medium, bool plaintext = false) =>
        plaintext ? "form-control-plaintext outline-none" : base.FormInput(size, plaintext);

    // Wizard (#24).

    /// <inheritdoc />
    /// <remarks>Vertical, with <c>fs-xl-8</c> (larger title on wide screens).</remarks>
    public override string WizardStepTitle(bool vertical, Breakpoint breakpoint) =>
        vertical ? "nav-item-title fs-9 fs-xl-8" : base.WizardStepTitle(vertical, breakpoint);

    /// <inheritdoc />
    /// <remarks><c>d-flex pager wizard list-inline mb-0</c>.</remarks>
    public override string WizardPager() => "d-flex pager wizard list-inline mb-0";

    /// <inheritdoc />
    /// <remarks>With the theme's padding (<c>px-6 px-sm-6</c>).</remarks>
    public override string WizardNextButton() => "btn btn-primary px-6 px-sm-6";

    // FileDropZone, Rating and RangeSlider (#23): theme utilities.

    /// <inheritdoc />
    /// <remarks>With <c>border-translucent</c>.</remarks>
    public override string FileDropZoneFile(FileUploadStatus status) =>
        base.FileDropZoneFile(status).Replace("border-bottom", "border-bottom border-translucent", StringComparison.Ordinal);

    /// <inheritdoc />
    public override string FileDropZoneFileSize() => "mb-0 fs-9 text-body-quaternary lh-1";

    /// <inheritdoc />
    public override string FileDropZoneError() => "d-block fs-10 text-danger";

    /// <inheritdoc />
    public override string FileDropZoneFileButton() => "btn btn-link btn-sm text-body-quaternary";

    /// <inheritdoc />
    public override string FileDropZoneImageButton(bool end) =>
        base.FileDropZoneImageButton(end).Replace(" z-3 ", " z-5 ", StringComparison.Ordinal);

    // Diff (#69): the theme's text scale in the headers and the empty message. The p4b-diff-* classes are
    // those of Bootstrap5StyleProvider and are defined by the shared compatibility layer (in phoenix.css).

    /// <inheritdoc />
    /// <remarks>With the theme's scale: <c>p4b-diff-header-meta fs-9 text-body-tertiary</c>.</remarks>
    public override string DiffHeaderMeta() => "p4b-diff-header-meta fs-9 text-body-tertiary";

    /// <inheritdoc />
    /// <remarks><c>p4b-diff-empty text-body-tertiary</c>.</remarks>
    public override string DiffEmpty() => "p4b-diff-empty text-body-tertiary";

    // Visualization (#32): timeline (timeline-*), tree (treeview-*) and section titles with an icon, classes
    // of the theme. The tree arrow without data-bs-toggle, the fallback to <details> and the TypedText cursor
    // are in ph4blazor.css.

    /// <inheritdoc />
    public override string Timeline() => "timeline-basic p4b-timeline";

    /// <inheritdoc />
    public override string TimelineItem() => "timeline-item";

    /// <inheritdoc />
    public override string TimelineMarker() => "timeline-item-bar position-relative";

    /// <inheritdoc />
    public override string TimelineIcon() => "icon-item icon-item-md border border-translucent";

    /// <inheritdoc />
    public override string TimelineBar() => "timeline-bar border-end border-dashed";

    /// <inheritdoc />
    public override string TimelineTitle() => "lh-sm mb-0 me-2 text-body-secondary timeline-item-title";

    /// <inheritdoc />
    public override string TimelineTime() => "text-body-quaternary fs-9 mb-0 text-nowrap timeline-time";

    /// <inheritdoc />
    public override string TimelineContent() => "fs-9 text-body-secondary w-sm-60 mb-5 p4b-timeline-content";

    /// <inheritdoc />
    public override string TreeView() => "treeview p4b-treeview";

    /// <inheritdoc />
    public override string TreeViewGroup() => "treeview-list treeview-border p4b-treeview-group";

    /// <inheritdoc />
    public override string TreeViewItem() => "treeview-list-item p4b-treeview-item";

    /// <inheritdoc />
    public override string TreeViewRow(bool expandable, bool expanded = false, bool selected = false) =>
        expandable ? base.TreeViewRow(expandable, expanded, selected) : $"treeview-item {base.TreeViewRow(expandable, expanded, selected)}";

    /// <inheritdoc />
    public override string TreeViewText() => "treeview-text text-nowrap";

    /// <inheritdoc />
    public override string TreeViewIcon() => "treeview-icon";

    /// <inheritdoc />
    public override string TreeViewBadge() => "treeview-badge";

    /// <inheritdoc />
    public override string TreeViewDot(Color color) => $"treeview-dot {BackgroundColor(color)}";

    /// <inheritdoc />
    public override string SectionTitleIcon() => "me-2 ms-n1";

    // Tables (#31): theme utilities.

    /// <inheritdoc />
    /// <remarks>With the theme's thin scrollbar (<c>scrollbar</c>).</remarks>
    public override string TableResponsive(Breakpoint breakpoint = Breakpoint.ExtraSmall) => base.TableResponsive(breakpoint) + " scrollbar";

    /// <inheritdoc />
    /// <remarks>With the theme's table font: <c>fs-9 mb-0</c>.</remarks>
    public override string DataTableTable() => "fs-9 mb-0";

    /// <inheritdoc />
    /// <remarks>With <c>white-space-nowrap</c> (theme utility).</remarks>
    public override string DataTableHeaderCell(Alignment alignment = Alignment.Start) =>
        new CssBuilder("align-middle white-space-nowrap").AddClass(TableAlignment(alignment)).Build()!;

    /// <inheritdoc />
    public override string DataTableCheckCell() => "p4b-data-table-check fs-9 align-middle ps-0";

    /// <inheritdoc />
    public override string DataTableCheck() => "form-check mb-0 fs-8";

    /// <inheritdoc />
    public override string DataTableStatus() => "text-center text-body-tertiary py-5";

    /// <inheritdoc />
    public override string DataTableInfo() => "mb-0 fs-9";

    /// <inheritdoc />
    public override string DataTableViewAll() => "btn btn-link p-0 align-baseline fs-9 fw-semibold";

    // ---------------------------------------------------------------------------------------------------
    // Sortable (#33). The p4b-sortable-* classes are defined by the shared compatibility layer (in phoenix.css); the
    // handle uses the theme's softer gray (text-body-quaternary).
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string SortableHandle(bool interactive = true) =>
        base.SortableHandle(interactive).Replace("text-body-tertiary", "text-body-quaternary", StringComparison.Ordinal);

    // ---------------------------------------------------------------------------------------------------
    // QuickGrid (#88). The p4b-quickgrid* classes are defined by the shared compatibility layer (in phoenix.css). Its
    // methods (IQuickGridStyleProvider) live in the Integrations.QuickGrid package, which the theme does not reference:
    // their default values come from the DataTable classes, already adapted to the theme above (fs-9 in the table and the
    // summary, text-body-tertiary py-5 in the empty state and mb-0 fs-9 in the pager summary), so there is nothing
    // to override.
    // ---------------------------------------------------------------------------------------------------

    // ---------------------------------------------------------------------------------------------------
    // Maps (#37): the background of the #map of the Phoenix dashboards (bg-body-emphasis) and its softer gray.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string LeafletMap() => base.LeafletMap() + " bg-body-emphasis";

    /// <inheritdoc />
    public override string LeafletMapStatic() =>
        base.LeafletMapStatic().Replace("text-body-secondary", "text-body-tertiary", StringComparison.Ordinal);

    // Calendar (#36). Header with a bar between borders, h3 title and icon-item buttons. The rest
    // (today and views with btn-phoenix-*) comes from Button.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string CalendarToolbar() =>
        "p4b-calendar-toolbar d-flex flex-wrap align-items-center justify-content-between gap-3 py-3 mb-4 border-y border-translucent";

    /// <inheritdoc />
    public override string CalendarTitle() => "p4b-calendar-title h3 px-3 text-body-emphasis fw-semibold mb-0 text-center";

    /// <inheritdoc />
    public override string CalendarNavButton() => "btn icon-item icon-item-sm shadow-none text-body-emphasis p-0";

    /// <inheritdoc />
    public override string CalendarStatic() => "p4b-calendar-static border border-translucent rounded-3 p-3";

    // Charts (#34). The p4b-chart* rules are in the Charts package CSS; here only the Static SSR placeholder changes,
    // with the background and rounding of the Phoenix cards.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string ChartCanvas(bool placeholder = false) =>
        placeholder ? "p4b-chart-canvas bg-body-highlight rounded-3" : base.ChartCanvas(placeholder);

    // CommandPalette (#105). Separator with border-translucent, like the rest of the Phoenix theme borders.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string CommandPaletteSearch() => base.CommandPaletteSearch() + " border-translucent";

    // ---------------------------------------------------------------------------------------------------
    // LinkPreview (#107). Same classes as Bootstrap5StyleProvider: Phoenix styles the popover and the rules
    // p4b-link-preview* are in ph4blazor.css. Nothing needs to be overridden.
    // ---------------------------------------------------------------------------------------------------

    // ZoomPanViewer (#108). The p4b-zoom-pan* rules are in ph4blazor.css (with the Phoenix variables); the buttons
    // come from Button (btn-phoenix-secondary). Only the zoom level tone changes, like the secondary texts of
    // Phoenix.
    // ---------------------------------------------------------------------------------------------------

    /// <inheritdoc />
    public override string ZoomPanViewerLevel() => "p4b-zoom-pan-level small text-body-tertiary";
}
