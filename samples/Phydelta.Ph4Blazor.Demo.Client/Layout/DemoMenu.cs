using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Localization;
using Phydelta.Ph4Blazor.Icons;

namespace Phydelta.Ph4Blazor.Demo.Client.Layout;

/// <summary>
/// The demo's menus (#25, #27): both <c>Program.cs</c> files register the main one with
/// <c>UseNavMenu&lt;DemoMenuProvider&gt;()</c> and the side menu paints it; the top one (<see cref="TopMenu"/>) is passed by the
/// <c>MainLayout</c> to the <c>Ph4Layout</c>, and the top navbar paints it in the horizontal, combo and dual positions.
/// Both share the same items, so the active route is marked in both.
/// </summary>
/// <remarks>
/// The titles of the items and sections are <b>keys</b> of <see cref="TextosDelMenu"/> (#81, ADR-018): the
/// menus that are painted are the ones from <see cref="Traducir"/>, in the current language (<see cref="DemoMenuProvider"/> and
/// <c>MainLayout</c>).
/// </remarks>
public static class DemoMenu
{
    private static readonly NavMenuItem Inicio =
        new() { Title = "Inicio", Href = "", Match = NavLinkMatch.All, Icon = Icono(FeatherIcons.Home) };

    // Sample dashboards (#39): full pages made only with the library's components.
    private static readonly NavMenuItem DashboardComercio =
        new() { Title = "DashboardComercio", Href = "dashboards/comercio", Icon = Icono(FeatherIcons.ShoppingCart) };

    private static readonly NavMenuItem DashboardCrm =
        new() { Title = "DashboardCrm", Href = "dashboards/crm", Icon = Icono(FeatherIcons.Users) };

    private static readonly NavMenuItem DashboardProyectos =
        new() { Title = "DashboardProyectos", Href = "dashboards/proyectos", Icon = Icono(FeatherIcons.Clipboard) };

    private static readonly NavMenuItem Dashboards = new()
    {
        Title = "Dashboards",
        Icon = Icono(FeatherIcons.Monitor),
        Children = [DashboardComercio, DashboardCrm, DashboardProyectos],
    };

    // Guide (#38): installation, first steps, compatibility with the render modes, styles, themes and localization.
    // Localization (#74): internal texts in Spanish and English; the language switch is local to that page (Ph4Culture).
    private static readonly NavMenuItem Guia = new()
    {
        Title = "Guia",
        Icon = Icono(FeatherIcons.Book),
        Children =
        [
            new() { Title = "Instalacion", Href = "guia/instalacion" },
            new() { Title = "PrimerosPasos", Href = "guia/primeros-pasos" },
            new() { Title = "ModosDeRender", Href = "guia/modos-de-render" },
            new() { Title = "PersonalizarEstilos", Href = "guia/personalizar-estilos" },
            new() { Title = "CrearUnTema", Href = "guia/crear-un-tema" },
            new() { Title = "Localizacion", Href = "localizacion" },
            new() { Title = "Terceros", Href = "guia/terceros" },
        ],
    };

    private static readonly NavMenuItem IndiceDeComponentes =
        new() { Title = "Indice", Href = "componentes", Match = NavLinkMatch.All };

    private static readonly NavMenuItem Basicos = new()
    {
        Title = "Basicos",
        Children =
        [
            new() { Title = "Botones", Href = "componentes/botones" },
            new() { Title = "Insignias", Href = "componentes/insignias" },
            new() { Title = "Alertas", Href = "componentes/alertas" },
            new() { Title = "Spinners", Href = "componentes/spinners" },
            new() { Title = "Progreso", Href = "componentes/progreso" },
            new() { Title = "Placeholders", Href = "componentes/placeholders" },
            new() { Title = "Avatares", Href = "componentes/avatares" },
        ],
    };

    private static readonly NavMenuItem Contenido = new()
    {
        Title = "Contenido",
        Children =
        [
            new() { Title = "Tarjetas", Href = "componentes/tarjetas" },
            new() { Title = "Listas", Href = "componentes/listas" },
            new() { Title = "MigasDePan", Href = "componentes/migas" },
            new() { Title = "Paginacion", Href = "componentes/paginacion" },
        ],
    };

    private static readonly NavMenuItem Interactivos = new()
    {
        Title = "Interactivos",
        Children =
        [
            new() { Title = "Collapse", Href = "componentes/collapse" },
            new() { Title = "Acordeon", Href = "componentes/acordeon" },
            new() { Title = "NavsYTabs", Href = "componentes/navs-y-tabs" },
            new() { Title = "MenusDesplegables", Href = "componentes/dropdowns" },
            new() { Title = "Tooltips", Href = "componentes/tooltips" },
            new() { Title = "Popovers", Href = "componentes/popovers" },
            new() { Title = "Modales", Href = "componentes/modales" },
            new() { Title = "Confirmacion", Href = "componentes/confirmacion" },
            new() { Title = "Offcanvas", Href = "componentes/offcanvas" },
            new() { Title = "Toasts", Href = "componentes/toasts" },
            new() { Title = "Carrusel", Href = "componentes/carrusel" },
            new() { Title = "Scrollspy", Href = "componentes/scrollspy" },
            new() { Title = "Lightbox", Href = "componentes/lightbox" },
        ],
    };

    // SplitPane, keyboard shortcuts and prose (#70, #71, #73).
    private static readonly NavMenuItem Avanzados = new()
    {
        Title = "Avanzados",
        Children =
        [
            new() { Title = "SplitPane", Href = "componentes/split-pane" },
            new() { Title = "AtajosDeTeclado", Href = "componentes/atajos-de-teclado" },
            new() { Title = "Prosa", Href = "componentes/prosa" },
            new() { Title = "Diferencias", Href = "componentes/diferencias" },

            new() { Title = "Sortable", Href = "componentes/sortable" },

            // TableOfContents (#106).
            new() { Title = "IndiceDeContenidos", Href = "componentes/indice-de-contenidos" },
            // CommandPalette (#105).
            new() { Title = "PaletaDeOrdenes", Href = "componentes/paleta-de-ordenes" },
            // LinkPreview (#107).
            new() { Title = "VistaPreviaDeEnlaces", Href = "componentes/vista-previa-de-enlaces" },
            // ZoomPanViewer (#108).
            new() { Title = "VisorAmpliable", Href = "componentes/visor-ampliable" },
        ],
    };

    // Form controls and validation (#19, #20).
    private static readonly NavMenuItem Formularios = new()
    {
        Title = "Formularios",
        Icon = Icono(FeatherIcons.CheckSquare),
        Children =
        [
            new() { Title = "Indice", Href = "formularios", Match = NavLinkMatch.All },
            new() { Title = "Controles", Href = "formularios/controles" },
            new() { Title = "CasillasYRadios", Href = "formularios/casillas" },
            new() { Title = "EtiquetasFlotantes", Href = "formularios/etiquetas-flotantes" },
            new() { Title = "GruposDeEntrada", Href = "formularios/grupos-de-entrada" },
            new() { Title = "Disposicion", Href = "formularios/disposicion" },
            new() { Title = "Validacion", Href = "formularios/validacion" },
            new() { Title = "Asistente", Href = "formularios/asistente" },
            new() { Title = "SelectorDeFechas", Href = "formularios/selector-de-fechas" },
            new() { Title = "SubidaDeFicheros", Href = "formularios/subida-de-ficheros" },
            new() { Title = "Valoracion", Href = "formularios/valoracion" },
            new() { Title = "Deslizador", Href = "formularios/deslizador" },
            new() { Title = "SelectAvanzado", Href = "formularios/select-avanzado" },
            new() { Title = "Editor", Href = "formularios/editor" },
        ],
    };

    // Timeline, TreeView, KPI widgets and effects (#32).
    private static readonly NavMenuItem Visualizacion = new()
    {
        Title = "Visualizacion",
        Children =
        [
            new() { Title = "LineaDeTiempo", Href = "componentes/linea-de-tiempo" },
            new() { Title = "Arbol", Href = "componentes/arbol" },
            new() { Title = "Widgets", Href = "componentes/widgets" },
            new() { Title = "Efectos", Href = "componentes/efectos" },
        ],
    };

    private static readonly NavMenuItem Iconos =
        new() { Title = "Iconos", Href = "iconos", Icon = Icono(FeatherIcons.Feather) };

    // Bootstrap 5.3 utility classes and the Phoenix theme, on a single page (#38).
    private static readonly NavMenuItem Utilidades =
        new() { Title = "Utilidades", Href = "utilidades", Icon = Icono(FeatherIcons.Tool) };

    private static readonly NavMenuItem Shell =
        new() { Title = "ShellYNavegacion", Href = "layout", Icon = Icono(FeatherIcons.Layout) };

    private static readonly NavMenuItem BarraSuperior =
        new() { Title = "BarraSuperior", Href = "layout/barra-superior", Icon = Icono(FeatherIcons.Bell) };

    private static readonly NavMenuItem Personalizacion =
        new() { Title = "Personalizacion", Href = "layout/personalizacion", Icon = Icono(FeatherIcons.Sliders) };

    private static readonly NavMenuItem Tema = new() { Title = "Tema", Href = "tema", Icon = Icono(FeatherIcons.Sun) };

    // Authentication and error pages (#30): index with the three variants of each screen and the error ones.
    private static readonly NavMenuItem Autenticacion =
        new() { Title = "Autenticacion", Href = "autenticacion", Icon = Icono(FeatherIcons.Lock) };

    // Tables (#31): Table and DataTable, the table example pages, and QuickGrid with the theme (#88).
    private static readonly NavMenuItem Tablas = new()
    {
        Title = "Tablas",
        Icon = Icono(FeatherIcons.Table),
        Children =
        [
            new() { Title = "Indice", Href = "tablas", Match = NavLinkMatch.All },
            new() { Title = "TablasBasicas", Href = "tablas/basicas" },
            new() { Title = "TablasAvanzadas", Href = "tablas/avanzadas" },
            new() { Title = "SeleccionMultiple", Href = "tablas/seleccion-multiple" },
            new() { Title = "QuickGrid", Href = "tablas/quickgrid" },
        ],
    };

    // Optional integrations: one page per Phydelta.Ph4Blazor.Integrations.* package with its own component.
    // Code editor (#68, CodeMirror 6), Mermaid diagrams (#126), maps (#37, Leaflet), calendar (#36, FullCalendar)
    // and Gantt (#152, DHTMLX). TinyMceEditor and ThemedQuickGrid are with the forms and the tables.
    private static readonly NavMenuItem EditorDeCodigo =
        new() { Title = "EditorDeCodigo", Href = "integraciones/editor-de-codigo", Icon = Icono(FeatherIcons.Code) };

    private static readonly NavMenuItem DiagramasMermaid =
        new() { Title = "DiagramasMermaid", Href = "integraciones/diagramas", Icon = Icono(FeatherIcons.Share2) };

    private static readonly NavMenuItem Mapas = new() { Title = "Mapas", Href = "mapas", Icon = Icono(FeatherIcons.Map) };

    private static readonly NavMenuItem Calendario =
        new() { Title = "Calendario", Href = "apps/calendario", Icon = Icono(FeatherIcons.Calendar) };

    private static readonly NavMenuItem DiagramaGantt =
        new() { Title = "Gantt", Href = "apps/gantt", Icon = Icono(FeatherIcons.BarChart2) };

    private static readonly NavMenuItem[] Integraciones = [EditorDeCodigo, DiagramasMermaid, Mapas, Calendario, DiagramaGantt];

    // Apps (#42): Kanban, Chat, EmailList/EmailView and the core FileManager.
    private static readonly NavMenuItem Apps = new()
    {
        Title = "Apps",
        Icon = Icono(FeatherIcons.Box),
        Children =
        [
            new() { Title = "Kanban", Href = "apps/kanban" },
            new() { Title = "Chat", Href = "apps/chat" },
            new() { Title = "Correo", Href = "apps/correo" },
            new() { Title = "Archivos", Href = "apps/archivos" },
        ],
    };

    // Charts (#34): Phydelta.Ph4Blazor.Charts, the ECharts example pages and the S-Brain graph.
    private static readonly NavMenuItem Graficos = new()
    {
        Title = "Graficos",
        Icon = Icono(FeatherIcons.PieChart),
        Children =
        [
            new() { Title = "ComoUsar", Href = "graficos", Match = NavLinkMatch.All },
            new() { Title = "Lineas", Href = "graficos/lineas" },
            new() { Title = "Barras", Href = "graficos/barras" },
            new() { Title = "Velas", Href = "graficos/velas" },
            new() { Title = "Indicadores", Href = "graficos/indicadores" },
            new() { Title = "Mapas", Href = "graficos/mapas" },
            new() { Title = "MapasDeCalor", Href = "graficos/mapas-de-calor" },
            new() { Title = "Tartas", Href = "graficos/tartas" },
            new() { Title = "Radar", Href = "graficos/radar" },
            new() { Title = "Dispersion", Href = "graficos/dispersion" },
            new() { Title = "Grafo", Href = "graficos/grafo" },
        ],
    };

    private static readonly NavMenuItem Componentes = new()
    {
        Title = "Componentes",
        Icon = Icono(FeatherIcons.Grid),
        Children = [IndiceDeComponentes, Basicos, Contenido, Interactivos, Avanzados, Visualizacion],
    };

    /// <summary>
    /// Main menu of the demo (immutable: one for the whole application): the guide, the library (components and resources),
    /// the layout, the optional integrations and the full examples (dashboards, apps and authentication).
    /// </summary>
    public static NavMenu Menu { get; } = new(
        new NavMenuSection([Inicio, Guia]),
        new NavMenuSection("Biblioteca", [Componentes, Formularios, Tablas, Graficos, Iconos, Utilidades]),
        new NavMenuSection("Layout", [Shell, BarraSuperior, Personalizacion, Tema]),
        new NavMenuSection("Integraciones", Integraciones),
        new NavMenuSection("Ejemplos", [Dashboards, Apps, Autenticacion]));

    /// <summary>
    /// Top navbar menu: the components in a <i>mega menu</i>, the rest of the library in a dropdown with
    /// submenus, like the <c>sitemap</c> of the reference template, and the examples in another one.
    /// </summary>
    public static NavMenu TopMenu { get; } = new(
        new NavMenuSection([Inicio, Guia]),
        new NavMenuSection("Componentes", [IndiceDeComponentes, Basicos, Contenido, Interactivos, Avanzados, Visualizacion])
        {
            Icon = Icono(FeatherIcons.Grid),
            MegaMenu = true,
        },
        new NavMenuSection("Recursos",
        [
            Formularios,
            Tablas,
            Graficos,
            Iconos,
            Utilidades,
            new() { Title = "Layout", Icon = Icono(FeatherIcons.Layers), Children = [Shell, BarraSuperior, Personalizacion, Tema] },
            new() { Title = "Integraciones", Icon = Icono(FeatherIcons.Package), Children = Integraciones },
        ])
        {
            Icon = Icono(FeatherIcons.BookOpen),
        },
        new NavMenuSection("Ejemplos", [Dashboards, Apps, Autenticacion]) { Icon = Icono(FeatherIcons.Briefcase) });

    /// <summary>
    /// Whether the page of <paramref name="ruta"/> (relative to the base, with or without query) shows the render mode
    /// selector: all of them except the home page and the guide, which are read rather than tested.
    /// </summary>
    public static bool ConSelectorDeModo(string ruta)
    {
        ArgumentNullException.ThrowIfNull(ruta);
        var pagina = ruta.Split('?', '#')[0].Trim('/');
        return !Guia.Children.Prepend(Inicio).Any(i => string.Equals(i.Href, pagina, StringComparison.OrdinalIgnoreCase));
    }

    // Menus translated per language: the culture does not change without a reload and the menus are immutable.
    private static readonly ConcurrentDictionary<(NavMenu, string), NavMenu> Traducidos = new();

    /// <summary>
    /// <paramref name="menu"/> with the titles (keys of <see cref="TextosDelMenu"/>) translated with
    /// <paramref name="textos"/> in the current culture. An item that appears several times (in both navbars) remains
    /// a single instance in the copy.
    /// </summary>
    public static NavMenu Traducir(NavMenu menu, IStringLocalizer<TextosDelMenu> textos)
    {
        ArgumentNullException.ThrowIfNull(menu);
        ArgumentNullException.ThrowIfNull(textos);
        return Traducidos.GetOrAdd((menu, CultureInfo.CurrentUICulture.Name), _ =>
        {
            var copias = new Dictionary<NavMenuItem, NavMenuItem>(ReferenceEqualityComparer.Instance);
            return new NavMenu(menu.Sections.Select(s => s with
            {
                Label = s.Label is null ? null : textos[s.Label].Value,
                Items = s.Items.Select(i => TraducirElemento(i, textos, copias)).ToList(),
            }));
        });
    }

    private static NavMenuItem TraducirElemento(NavMenuItem item, IStringLocalizer textos, Dictionary<NavMenuItem, NavMenuItem> copias)
    {
        if (!copias.TryGetValue(item, out var copia))
        {
            copia = new NavMenuItem
            {
                Title = textos[item.Title].Value,
                Href = item.Href,
                Match = item.Match,
                Icon = item.Icon,
                Badge = item.Badge,
                BadgeColor = item.BadgeColor,
                Target = item.Target,
                Disabled = item.Disabled,
                MegaMenu = item.MegaMenu,
                Children = item.Children.Select(c => TraducirElemento(c, textos, copias)).ToList(),
            };
            copias[item] = copia;
        }
        return copia;
    }

    private static RenderFragment Icono(IconSource source) => builder =>
    {
        builder.OpenComponent<Icon>(0);
        builder.AddComponentParameter(1, nameof(Icon.Source), source);
        builder.CloseComponent();
    };
}
