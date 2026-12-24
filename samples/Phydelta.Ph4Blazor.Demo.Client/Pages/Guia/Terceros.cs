namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Guia;

/// <summary>
/// Third-party projects behind Ph4Blazor (page <c>/guia/terceros</c>). A test checks that the ones the packages include
/// match the <c>THIRD-PARTY-NOTICES.md</c> files, version included.
/// </summary>
public static class Terceros
{
    private const string Prefijo = "Phydelta.Ph4Blazor";

    /// <summary>Their files are distributed inside a package.</summary>
    public static IReadOnlyList<Tercero> Incluidos { get; } =
    [
        new("Bootstrap", "Bootstrap", "5.3.8", "MIT", "https://getbootstrap.com", "https://github.com/twbs/bootstrap",
            [Prefijo + ".Themes.Bootstrap"], "utilidades"),
        new("Inter", "Inter", "5.3.2", "SIL OFL 1.1", "https://rsms.me/inter/", "https://github.com/rsms/inter",
            [Prefijo + ".Themes.Bootstrap"], "tema"),
        new("Literata", "Literata", "5.3.1", "SIL OFL 1.1", "https://fonts.google.com/specimen/Literata",
            "https://github.com/googlefonts/literata", [Prefijo + ".Themes.Bootstrap"], "tema"),
        new("FloatingUi", "Floating UI", "1.8.0", "MIT", "https://floating-ui.com", "https://github.com/floating-ui/floating-ui",
            [Prefijo], "componentes/popovers"),
        new("Feather", "Feather", "4.29.2", "MIT", "https://feathericons.com", "https://github.com/feathericons/feather",
            [Prefijo + ".Icons", Prefijo, Prefijo + ".Themes.Bootstrap"], "iconos"),
        new("FontAwesome", "Font Awesome Free", "7.3.1", "CC BY 4.0 · SIL OFL 1.1 · MIT", "https://fontawesome.com",
            "https://github.com/FortAwesome/Font-Awesome", [Prefijo + ".Icons"], "iconos"),
        new("ECharts", "Apache ECharts", "6.1.0", "Apache-2.0", "https://echarts.apache.org", "https://github.com/apache/echarts",
            [Prefijo + ".Charts"], "graficos"),
        new("FullCalendar", "FullCalendar", "6.1.22", "MIT", "https://fullcalendar.io", "https://github.com/fullcalendar/fullcalendar",
            [Prefijo + ".Integrations.Calendar"], "apps/calendario"),
        new("CodeMirror", "CodeMirror", "6", "MIT", "https://codemirror.net", "https://github.com/codemirror",
            [Prefijo + ".Integrations.CodeEditor"], "integraciones/editor-de-codigo"),
        new("Mermaid", "Mermaid", "12.4.1", "MIT", "https://mermaid.js.org", "https://github.com/mermaid-js/mermaid",
            [Prefijo + ".Integrations.Diagrams"], "integraciones/diagramas"),
        new("DhtmlxGantt", "DHTMLX Gantt", "10.1.2", "MIT", "https://dhtmlx.com/docs/products/dhtmlxGantt/",
            "https://github.com/DHTMLX/gantt", [Prefijo + ".Integrations.Gantt"], "apps/gantt"),
        new("Leaflet", "Leaflet", "1.9.4", "BSD-2-Clause", "https://leafletjs.com", "https://github.com/Leaflet/Leaflet",
            [Prefijo + ".Integrations.Maps"], "mapas"),
        new("MarkerCluster", "Leaflet.markercluster", "1.5.3", "MIT", "https://github.com/Leaflet/Leaflet.markercluster",
            "https://github.com/Leaflet/Leaflet.markercluster", [Prefijo + ".Integrations.Maps"], "mapas"),
        new("ColorFilter", "Leaflet.TileLayer.ColorFilter", "2.0.0", "MIT", "https://github.com/xtk93x/Leaflet.TileLayer.ColorFilter",
            "https://github.com/xtk93x/Leaflet.TileLayer.ColorFilter", [Prefijo + ".Integrations.Maps"], "mapas"),
    ];

    /// <summary>The packages work with them but do not include them: dependencies, or files that the application provides.</summary>
    public static IReadOnlyList<Tercero> NoIncluidos { get; } =
    [
        new("Blazor", "ASP.NET Core Blazor", null, "MIT", "https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor",
            "https://github.com/dotnet/aspnetcore", [Prefijo], "guia/modos-de-render"),
        new("QuickGrid", "QuickGrid", null, "MIT", "https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid",
            "https://github.com/dotnet/aspnetcore", [Prefijo + ".Integrations.QuickGrid"], "tablas/quickgrid"),
        new("TinyMce", "TinyMCE", null, "GPL-2.0-or-later", "https://www.tiny.cloud", "https://github.com/tinymce/tinymce",
            [Prefijo + ".Integrations.Editor"], "formularios/editor"),
        new("Elk", "ELK (elkjs)", null, "EPL-2.0 · GPL-3.0", "https://eclipse.dev/elk/", "https://github.com/kieler/elkjs",
            [Prefijo + ".Integrations.Diagrams"], "integraciones/diagramas"),
        new("Unicons", "Unicons", null, "Iconscout", "https://iconscout.com/unicons", "https://github.com/Iconscout/unicons",
            [Prefijo + ".Icons"], "iconos"),
        new("OpenStreetMap", "OpenStreetMap", null, "ODbL", "https://www.openstreetmap.org/copyright",
            "https://github.com/openstreetmap", [Prefijo + ".Integrations.Maps"], "mapas"),
        new("Carto", "CARTO", null, "CC BY", "https://carto.com/attributions", "https://github.com/CartoDB/basemap-styles",
            [Prefijo + ".Integrations.Maps"], "mapas"),
    ];
}

/// <summary>A third-party project.</summary>
/// <param name="Id">Key of its description (<c>Uso{Id}</c>).</param>
/// <param name="Nombre">Its name.</param>
/// <param name="Version">Included version; <see langword="null"/> if it is not included.</param>
/// <param name="Licencia">License.</param>
/// <param name="Web">Official site.</param>
/// <param name="Repositorio">Source code.</param>
/// <param name="Paquetes">Ph4Blazor packages that use it.</param>
/// <param name="Pagina">Page of the demo where it can be seen.</param>
public sealed record Tercero(string Id, string Nombre, string? Version, string Licencia, string Web, string Repositorio,
    IReadOnlyList<string> Paquetes, string Pagina);
