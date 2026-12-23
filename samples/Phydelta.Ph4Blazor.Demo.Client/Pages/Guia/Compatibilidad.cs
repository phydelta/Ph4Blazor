namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Guia;

/// <summary>Support of a component without interactivity (Static SSR).</summary>
public enum Soporte
{
    /// <summary>Works the same as in interactive mode (only markup, links, forms or the theme script).</summary>
    Completo,

    /// <summary>Works with a fallback without events or with limitations (disabled controls, native ones…).</summary>
    Degrada,

    /// <summary>Needs interactivity for its main function: without it, it only shows a substitute.</summary>
    RequiereInteractividad,
}

/// <summary>
/// One row of the render-mode compatibility table: components that behave the same, their support in
/// Static SSR and the demo page with its example.
/// </summary>
/// <param name="Id">Suffix of the note's key in the page's resources (<c>Nota{Id}</c>).</param>
/// <param name="Componentes">Names of the components or services (without generic parameters).</param>
/// <param name="StaticSsr">Support in Static SSR. In Server, WebAssembly and Auto they all work.</param>
/// <param name="Pagina">Relative route of the demo page with the example.</param>
/// <param name="Prerender">
/// Support in the prerender of an interactive mode: the markup is the interactive one, except for the services that need their
/// interactive host (<c>ModalHost</c>, <c>ToastHost</c>…), which are not yet available.
/// </param>
public sealed record FilaDeCompatibilidad(
    string Id, IReadOnlyList<string> Componentes, Soporte StaticSsr, string Pagina, Soporte Prerender = Soporte.Completo);

/// <summary>Group of rows with its title (key <c>Grupo{Id}</c> of the page's resources).</summary>
public sealed record GrupoDeCompatibilidad(string Id, IReadOnlyList<FilaDeCompatibilidad> Filas);

/// <summary>
/// Compatibility of each library component with the render modes, for the page
/// <c>/guia/modos-de-render</c>. It summarizes the table of <c>docs/render-modes.md</c>; a test checks that all the
/// public components have a row.
/// </summary>
public static class Compatibilidad
{
    /// <summary>Groups of components, in the menu order.</summary>
    public static IReadOnlyList<GrupoDeCompatibilidad> Grupos { get; } =
    [
        new("TemaYLayout",
        [
            new("Tema", ["ThemeHead", "ThemeInitScript", "ThemeToggle"], Soporte.Completo, "tema"),
            new("InputColorScheme", ["InputColorScheme"], Soporte.Degrada, "tema"),
            new("Layout", ["Ph4Layout", "Ph4Footer", "PageHeader"], Soporte.Completo, "layout"),
            new("Navbars", ["NavbarVertical", "NavbarToggler", "NavbarTop", "NavbarTopMenu", "NavbarIcons"], Soporte.Completo, "layout"),
            new("BarraSuperior", ["NotificationDropdown", "UserDropdown", "AppLauncher", "SearchBox"],
                Soporte.Degrada, "layout/barra-superior"),
            new("SettingsPanel", ["SettingsPanel"], Soporte.Completo, "layout/personalizacion"),
            new("Ph4Culture", ["Ph4Culture"], Soporte.Completo, "localizacion"),
        ]),
        new("Basicos",
        [
            new("Icon", ["Icon"], Soporte.Completo, "iconos"),
            new("Button", ["Button", "ButtonGroup", "ButtonToolbar", "CloseButton"], Soporte.Degrada, "componentes/botones"),
            new("Badge", ["Badge"], Soporte.Completo, "componentes/insignias"),
            new("Alert", ["Alert"], Soporte.Degrada, "componentes/alertas"),
            new("Indicadores", ["Spinner", "Progress", "ProgressBar", "Placeholder", "PlaceholderGroup"],
                Soporte.Completo, "componentes/spinners"),
            new("Avatar", ["Avatar", "AvatarGroup", "Indicator"], Soporte.Completo, "componentes/avatares"),
        ]),
        new("Contenido",
        [
            new("Card", ["Card", "CardHeader", "CardBody", "CardFooter", "CardTitle", "CardText", "CardImage", "CardGroup"],
                Soporte.Completo, "componentes/tarjetas"),
            new("ListGroup", ["ListGroup", "ListGroupItem"], Soporte.Degrada, "componentes/listas"),
            new("Breadcrumb", ["Breadcrumb", "BreadcrumbItem"], Soporte.Completo, "componentes/migas"),
            new("Pagination", ["Pagination"], Soporte.Degrada, "componentes/paginacion"),
        ]),
        new("Interactivos",
        [
            new("Collapse", ["Collapse"], Soporte.Degrada, "componentes/collapse"),
            new("Accordion", ["Accordion", "AccordionItem"], Soporte.Degrada, "componentes/acordeon"),
            new("Nav", ["Nav", "NavItem"], Soporte.Degrada, "componentes/navs-y-tabs"),
            new("Tabs", ["Tabs", "TabPanel"], Soporte.Degrada, "componentes/navs-y-tabs"),
            new("Dropdown", ["Dropdown", "DropdownToggle", "DropdownMenu", "DropdownItem", "DropdownDivider", "DropdownHeader", "DropdownText"],
                Soporte.Degrada, "componentes/dropdowns"),
            new("Tooltip", ["Tooltip"], Soporte.Degrada, "componentes/tooltips"),
            new("Popover", ["Popover"], Soporte.Degrada, "componentes/popovers"),
            new("Modal", ["Modal", "ModalHeader", "ModalTitle", "ModalBody", "ModalFooter"], Soporte.Degrada, "componentes/modales"),
            new("Offcanvas", ["Offcanvas", "OffcanvasHeader", "OffcanvasTitle", "OffcanvasBody"], Soporte.Degrada, "componentes/offcanvas"),
            new("Toast", ["Toast", "ToastContainer"], Soporte.Degrada, "componentes/toasts"),
            new("Carousel", ["Carousel", "CarouselItem"], Soporte.Degrada, "componentes/carrusel"),
            new("Scrollspy", ["Scrollspy"], Soporte.Degrada, "componentes/scrollspy"),
            new("Lightbox", ["Lightbox", "LightboxItem"], Soporte.Degrada, "componentes/lightbox"),
        ]),
        new("Avanzados",
        [
            new("SplitPane", ["SplitPane", "SplitPanel"], Soporte.Degrada, "componentes/split-pane"),
            new("Hotkeys", ["Hotkey", "HotkeysHelp"], Soporte.RequiereInteractividad, "componentes/atajos-de-teclado"),
            new("KeyboardShortcut", ["HotkeyScope", "KeyboardShortcut"], Soporte.Completo, "componentes/atajos-de-teclado"),
            new("Prose", ["Prose"], Soporte.Completo, "componentes/prosa"),
            new("DiffView", ["DiffView"], Soporte.Degrada, "componentes/diferencias"),
            new("MergeView", ["MergeView"], Soporte.RequiereInteractividad, "componentes/diferencias"),
            new("Sortable", ["SortableList", "SortableHandle"], Soporte.RequiereInteractividad, "componentes/sortable"),
            new("TableOfContents", ["TableOfContents"], Soporte.Degrada, "componentes/indice-de-contenidos"),
            new("CommandPalette", ["CommandPalette", "CommandHighlight"], Soporte.RequiereInteractividad, "componentes/paleta-de-ordenes"),
            new("LinkPreview", ["LinkPreview"], Soporte.Degrada, "componentes/vista-previa-de-enlaces"),
            new("ZoomPanViewer", ["ZoomPanViewer"], Soporte.Degrada, "componentes/visor-ampliable"),
        ]),
        new("Visualizacion",
        [
            new("Timeline", ["Timeline", "TimelineItem"], Soporte.Completo, "componentes/linea-de-tiempo"),
            new("TreeView", ["TreeView"], Soporte.Degrada, "componentes/arbol"),
            new("Widgets", ["StatCard", "SectionTitle", "EmptyState"], Soporte.Completo, "componentes/widgets"),
            new("Efectos", ["CountUp", "TypedText"], Soporte.Degrada, "componentes/efectos"),
        ]),
        new("Formularios",
        [
            new("Controles",
                ["FormField", "FloatingLabel", "InputGroup", "InputGroupText", "FormInput", "FormTextArea", "FormNumber", "FormDate",
                 "FormSelect", "FormCheck", "FormSwitch", "FormRadioGroup", "FormRadio", "FormRange", "FormFile"],
                Soporte.Completo, "formularios/controles"),
            new("Validacion", ["FieldValidationClasses", "FormValidationMessage", "FormValidationSummary"], Soporte.Completo, "formularios/validacion"),
            new("InputPassword", ["InputPassword", "InputQuantity"], Soporte.Degrada, "formularios/controles"),
            new("Wizard", ["Wizard", "WizardStep", "WizardResetButton"], Soporte.Degrada, "formularios/asistente"),
            new("Select", ["Select", "MultiSelect"], Soporte.Degrada, "formularios/select-avanzado"),
            new("DatePicker", ["DatePicker", "DateRangePicker", "DateCalendar"], Soporte.Degrada, "formularios/selector-de-fechas"),
            new("FileDropZone", ["FileDropZone"], Soporte.Degrada, "formularios/subida-de-ficheros"),
            new("Rating", ["Rating"], Soporte.Degrada, "formularios/valoracion"),
            new("RangeSlider", ["RangeSlider"], Soporte.Degrada, "formularios/deslizador"),
            new("TinyMceEditor", ["TinyMceEditor"], Soporte.Degrada, "formularios/editor"),
            new("Autenticacion",
                ["AuthLayout", "SignInForm", "SignUpForm", "ForgotPasswordForm", "ResetPasswordForm", "LockScreenForm", "SignOutForm"],
                Soporte.Completo, "autenticacion"),
            new("TwoFactorForm", ["TwoFactorForm"], Soporte.Degrada, "autenticacion"),
            new("ErrorPage", ["ErrorPage"], Soporte.Completo, "autenticacion"),
        ]),
        new("Tablas",
        [
            new("Table", ["Table"], Soporte.Completo, "tablas/basicas"),
            new("DataTable", ["DataTable", "PropertyColumn", "TemplateColumn"], Soporte.Degrada, "tablas/avanzadas"),
            new("QuickGrid", ["ThemedQuickGrid", "ThemedPropertyColumn", "ThemedTemplateColumn", "ThemedPaginator"],
                Soporte.Degrada, "tablas/quickgrid"),
        ]),
        new("Graficos",
        [
            new("EChart", ["EChart"], Soporte.RequiereInteractividad, "graficos"),
        ]),
        new("Integraciones",
        [
            new("CodeEditor", ["CodeEditor"], Soporte.RequiereInteractividad, "integraciones/editor-de-codigo"),
            new("MermaidDiagram", ["MermaidDiagram"], Soporte.RequiereInteractividad, "integraciones/diagramas"),
            new("LeafletMap", ["LeafletMap"], Soporte.RequiereInteractividad, "mapas"),
            new("EventCalendar", ["EventCalendar"], Soporte.RequiereInteractividad, "apps/calendario"),
            new("GanttChart", ["GanttChart"], Soporte.RequiereInteractividad, "apps/gantt"),
        ]),
        new("Apps",
        [
            new("Kanban", ["Kanban"], Soporte.RequiereInteractividad, "apps/kanban"),
            new("Chat", ["Chat", "ChatConversationList", "ChatConversation", "ChatHeader", "ChatThread", "ChatMessage", "ChatSeparator"],
                Soporte.Degrada, "apps/chat"),
            new("ChatComposer", ["ChatComposer", "EmojiPicker"], Soporte.RequiereInteractividad, "apps/chat"),
            new("Email", ["EmailList", "EmailView", "EmailAttachment"], Soporte.Degrada, "apps/correo"),
            new("FileManager", ["FileManager"], Soporte.Degrada, "apps/archivos"),
        ]),
        new("Servicios",
        [
            new("ThemeState", ["ThemeState"], Soporte.Completo, "tema"),
            new("ModalService", ["ModalService", "ModalHost"], Soporte.RequiereInteractividad, "componentes/modales",
                Soporte.RequiereInteractividad),
            new("ConfirmService", ["ConfirmService", "ConfirmDialog"], Soporte.RequiereInteractividad, "componentes/confirmacion",
                Soporte.RequiereInteractividad),
            new("ToastService", ["ToastService", "ToastHost"], Soporte.RequiereInteractividad, "componentes/toasts",
                Soporte.RequiereInteractividad),
            new("HotkeyService", ["HotkeyService"], Soporte.RequiereInteractividad, "componentes/atajos-de-teclado",
                Soporte.RequiereInteractividad),
        ]),
    ];
}
