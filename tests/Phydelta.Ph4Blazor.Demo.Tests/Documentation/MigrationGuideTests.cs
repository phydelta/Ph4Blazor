using System.Reflection;
using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// Migration guide from the HTML of the Phoenix theme (#122, <c>docs/migrating-from-phoenix.md</c>): the tables walk through
/// all the reusable <em>mixins</em>, the layouts and the scripts of <c>src/js/theme/</c> of the v1.23.0 Phoenix theme template,
/// each component and each cited <c>Tipo.Miembro</c> exist in the packages and each cited demo route exists.
/// The inventory below was extracted from the v1.23.0 Phoenix theme template (<c>vendor/phoenix-v1.23.0/</c>, removed in #97 and in the
/// git history) and is not regenerated: the example page folders (<c>chat/</c>, <c>crm/</c>…) are only
/// cited in one paragraph of the guide.
/// </summary>
public partial class MigrationGuideTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    // Mixins from src/pug/mixins/ of the reusable folders, per file.
    private static readonly string[] Mixins =
    [
        "authentication/SocialButtons",
        "calendar/CalendarEventDetailsModal", "calendar/CalendarAddEventModal", "calendar/CalendarAddEventModalForm",
        "common/Avatar", "common/AvatarDropdownMenu",
        "common/CardNotification", "common/ComponentCard", "common/ComponentCardLib",
        "common/CopyNotificationToast",
        "common/Footer",
        "common/Checkbox",
        "common/Logo",
        "common/PageHeader",
        "common/Rating",
        "common/RevealBtn",
        "common/NavbarStyle", "common/NavbarTopStyle", "common/SettingsPanel",
        "common/SupportContent", "common/ReceivedSupport", "common/SentSupport", "common/SupportChat",
        "core/Background",
        "core/escape", "core/cleanText", "core/getFirstLetter", "core/hash", "core/NavLinkTitle", "core/FlatArray",
        "core/componentCode",
        "core/Section",
        "core/ThemeStyle",
        "icons/IconExampleCard", "icons/IconExampleWithIndicatorCard", "icons/IconListHeader", "icons/IconCard",
        "icons/IconSearchFallback",
        "layouts/LayoutContent",
        "layouts/LayoutContentProd",
        "navbars/LinkLooper", "navbars/NewTopNav", "navbars/NavbarSearch", "navbars/NavSearch", "navbars/NavbarBrand",
        "navbars/NavbarToggleIcon", "navbars/NavbarIcons", "navbars/NavbarIconsSlim", "navbars/NavbarLogo",
        "navbars/NavbarLogoSlim", "navbars/ProfileDropdown", "navbars/NineDotsMenuItem", "navbars/NineDotsDropdown",
        "navbars/navbarTopMenus", "navbars/TopNavItem", "navbars/TopNavLooper", "navbars/TopNavDropdownItem",
        "navbars/TopNavDropdownLink", "navbars/DropdownIcon", "navbars/TopNavMegaMenu",
        "navbars/TopNavMegaMenuItemsLooper", "navbars/TopNavMegaMenuItems",
        "navbars/NavbarBottom",
        "navbars/NavbarCombo", "navbars/NavbarComboSlim",
        "navbars/Navbar",
        "navbars/NavbarStandard",
        "navbars/NavbarTop", "navbars/NavbarTopSlim", "navbars/DualNav",
        "navbars/LinkTopParent", "navbars/PageLooper", "navbars/Looper", "navbars/NavbarVertical",
        "navbars/NotificationItems", "navbars/NotificationDropdown",
        "navbars/SearchTotalResult", "navbars/SearchResultTitle", "navbars/SearchedItems", "navbars/SearchSuggestion",
        "navbars/SuggestedFilter", "navbars/Search",
        "navbars/ToggleThemeBtn", "navbars/ToggleThemeBtnSlim",
        "navbars/TopNav", "navbars/TopNavSlim",
        "tables/TableOverview", "tables/TableVariants", "tables/Table", "tables/TableActive",
        "widgets/ECommerce", "widgets/Forms", "widgets/Others", "widgets/Stats", "widgets/Tables", "widgets/Users",
        "widgets/WidgetNavbar", "widgets/WidgetSectionTitle",
        "wizard/WizardContent", "wizard/ErrorModalContent",
        "wizard/AccountForm", "wizard/PersonalForm", "wizard/BillingForm",
        "wizard/WizardHeader", "wizard/FormWizardHeader",
        "wizard/WizardPager",
        "wizard/WizardVerticalHeader",
    ];

    // Files of src/pug/mixins/ that only have examples from the template's documentation (one row per file).
    private static readonly string[] FicherosDeEjemplos =
    [
        .. new[]
        {
            "Badge", "Button", "Card", "Carousel", "Collapse", "Dropdown", "ListGroup", "OffCanvas", "Pagination",
            "Placeholder", "Popovers", "Scrollspy", "Spinners", "Toast", "Tooltips",
        }.Select(f => $"components/{f}.pug"),
        "forms/basic/FormsLayout.pug",
        .. new[]
        {
            "Backgrounds", "Borders", "Clearfix", "ColoredLinks", "Colors", "Display", "Embed", "Flex", "Float", "Grid",
            "Interactions", "Opacity", "Overflow", "Position", "Shadows", "Sizing", "Spacing", "Stacks", "StretchedLink",
            "Text", "TextTrunCation", "Typography", "VerticalAlign", "Visibility",
        }.Select(f => $"utilities/{f}.pug"),
    ];

    // src/pug/layouts/.
    private static readonly string[] Layouts =
    [
        "Layout.pug", "LayoutCardAuth.pug", "LayoutComponent.pug", "LayoutEcommerce.pug", "LayoutEmail.pug",
        "LayoutFileManager.pug", "LayoutFlight.pug", "LayoutHotel.pug", "LayoutShowcase.pug", "LayoutSimpleAuth.pug",
        "LayoutSplitAuth.pug", "LayoutTheme.pug", "LayoutTrip.pug",
    ];

    // src/js/theme/: one file per script and the script folders split across several files.
    private static readonly string[] Scripts =
    [
        "2fa-verification.js", "advance-ajax-table.js", "anchor.js", "bigPicture.js", "bulk-select.js", "calendar/",
        "charts/", "chat.js", "choices.js", "collapse-all.js", "copyLink.js", "countUp.js", "create-board.js",
        "detector.js", "dropdown-on-hover.js", "dropzone.js", "faq-tab.js", "featherIcons.js", "file-manager/",
        "flatpickr.js", "flight-map.js", "form-validation.js", "fullcalendar.js", "ganttchart/", "glightbox.js",
        "googleMap.js", "icons.js", "isotope.js", "kanban.js", "leaflet.js", "list.js", "lottie.js", "mapbox-cluster.js",
        "mapbox.js", "modal.js", "navbar-combo.js", "navbar-shadow-on-scroll.js", "navbar-soft-on-scroll.js",
        "navbar-vertical.js", "node.js", "nouislider.js", "password-toggle.js", "phoenix-offcanvas.js", "picmo.js",
        "play-on-hover.js", "popover.js", "price-tier-form.js", "product-details.js", "quantity.js", "randomColor.js",
        "rater.js", "responsiveNavItems.js", "revenue-map.js", "search.js", "showcase-parallax.js", "simplabar.js",
        "sortable.js", "stop-propagation.js", "support-chat.js", "swiper.js", "theme-control.js", "tinymce.js",
        "toast.js", "todoOffCanvas.js", "tooltip.js", "treeview.js", "typed.js", "wizard.js",
    ];

    // Assemblies of the packages (the components cited in the "Ph4Blazor" column).
    private static readonly string[] Paquetes =
    [
        "Phydelta.Ph4Blazor", "Phydelta.Ph4Blazor.Icons", "Phydelta.Ph4Blazor.Charts",
        "Phydelta.Ph4Blazor.Integrations.Calendar", "Phydelta.Ph4Blazor.Integrations.CodeEditor",
        "Phydelta.Ph4Blazor.Integrations.Diagrams", "Phydelta.Ph4Blazor.Integrations.Editor",
        "Phydelta.Ph4Blazor.Integrations.Gantt",
        "Phydelta.Ph4Blazor.Integrations.Maps", "Phydelta.Ph4Blazor.Integrations.QuickGrid",
        "Phydelta.Ph4Blazor.Themes.Phoenix", "Phydelta.Ph4Blazor.Themes.Bootstrap",
    ];

    [Fact]
    public void Tables_WalkMixinsLayoutsAndScripts()
    {
        var esperadas = Mixins.Concat(FicherosDeEjemplos).Concat(Layouts).Concat(Scripts).ToList();
        var claves = Filas().Select(f => f.Clave).ToList();

        Assert.Equal(esperadas.Count, esperadas.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(esperadas.Order(StringComparer.Ordinal), claves.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Tables_EachRowHasComponentOrReason()
    {
        var sinMotivo = Filas()
            .Where(f => f.Componentes.Count == 0 && string.IsNullOrWhiteSpace(f.Notas))
            .Select(f => f.Clave)
            .ToList();

        Assert.True(sinMotivo.Count == 0, "Sin componente ni nota: " + string.Join(", ", sinMotivo));
    }

    [Fact]
    public void Tables_CitedComponentsExist()
    {
        var tipos = Paquetes
            .SelectMany(p => Assembly.Load(new AssemblyName(p)).GetExportedTypes())
            .Select(t => t.Name.Split('`')[0])
            .ToHashSet(StringComparer.Ordinal);

        var faltan = Filas()
            .SelectMany(f => f.Componentes.Select(c => (f.Clave, Componente: c)))
            .Where(c => !tipos.Contains(c.Componente))
            .Select(c => $"{c.Clave} → {c.Componente}")
            .ToList();

        Assert.True(faltan.Count == 0, string.Join('\n', faltan));
    }

    [Fact]
    public void Guide_CitedMembersExist()
    {
        var tipos = Paquetes
            .SelectMany(p => Assembly.Load(new AssemblyName(p)).GetExportedTypes())
            .GroupBy(t => t.Name.Split('`')[0], StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);
        string[] noSonTipos = ["pug", "razor", "cs"];

        var faltan = MiembroCitado().Matches(File.ReadAllText(RutaDeLaGuia()))
            .Select(m => (Tipo: m.Groups["tipo"].Value, Miembro: m.Groups["miembro"].Value))
            .Where(c => !noSonTipos.Contains(c.Miembro) && c.Tipo != "Phydelta")
            .Distinct()
            .Where(c => !tipos.TryGetValue(c.Tipo, out var candidatos)
                || !candidatos.Any(t => t.GetMember(c.Miembro, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static).Length > 0))
            .Select(c => $"{c.Tipo}.{c.Miembro}")
            .ToList();

        Assert.True(faltan.Count == 0, "Miembros que no existen: " + string.Join(", ", faltan));
    }

    [Fact]
    public void Guide_CitedDemoRoutesExist()
    {
        var rutas = Http.PaginasDeLaDemo.Rutas.Select(r => "/" + r).ToHashSet(StringComparer.Ordinal);

        var faltan = RutaCitada().Matches(File.ReadAllText(RutaDeLaGuia()))
            .Select(m => m.Groups[1].Value)
            .Where(r => !rutas.Contains(r))
            .Distinct()
            .ToList();

        Assert.True(faltan.Count == 0, "Rutas que no existen en la demo: " + string.Join(", ", faltan));
    }

    // Rows of the tables of sections 3 to 5 (from "## 3."): key, components of the second column and notes.
    private static IEnumerable<(string Clave, IReadOnlyList<string> Componentes, string Notas)> Filas() =>
        File.ReadAllLines(RutaDeLaGuia())
            .SkipWhile(l => !l.StartsWith("## 3.", StringComparison.Ordinal))
            .Select(l => Fila().Match(l))
            .Where(m => m.Success)
            .Select<Match, (string, IReadOnlyList<string>, string)>(m => (
                m.Groups["clave"].Value,
                [.. Componente().Matches(m.Groups["ph4"].Value).Select(c => c.Groups[1].Value)],
                m.Groups["notas"].Value.Trim()));

    private static string RutaDeLaGuia() => Path.Join(Raiz, "docs", "migrating-from-phoenix.md");

    [GeneratedRegex(@"^\| `(?<clave>[^`]+)` \| (?<ph4>[^|]*)\|(?<notas>.*)\|$")]
    private static partial Regex Fila();

    [GeneratedRegex(@"`([A-Z][A-Za-z0-9]*)`")]
    private static partial Regex Componente();

    [GeneratedRegex(@"`(?<tipo>[A-Z][A-Za-z0-9]*)\.(?<miembro>[A-Za-z0-9]+)`")]
    private static partial Regex MiembroCitado();

    // In the guide, everything between backticks that starts with "/" is a demo route.
    [GeneratedRegex(@"`(/[\w/-]*)`")]
    private static partial Regex RutaCitada();

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }
        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
