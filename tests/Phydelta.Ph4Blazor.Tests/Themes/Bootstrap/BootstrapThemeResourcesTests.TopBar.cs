using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the top bar widget and customization panel classes (#28, #29).
public partial class BootstrapThemeResourcesTests
{
    // Phoenix theme classes that only mark the element (its JS or SCSS uses them for something else): they need no rules.
    private static readonly string[] Marcadores = ["navbar-dropdown-caret", "read", "unread", "list"];

    [Fact]
    public void Bootstrap5StyleProvider_TopBarClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeLaBarraSuperior(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c) && !Marcadores.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_TopBarDropdowns_HaveMaxHeightAndScroll()
    {
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");
        var clase = new Bootstrap5StyleProvider().NavbarDropdownScroll().Split(' ').Single(c => c.StartsWith("p4b-", StringComparison.Ordinal));

        Assert.Contains($".{clase} {{", css, StringComparison.Ordinal);
        Assert.Contains("overflow-y: auto;", css, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDeLaBarraSuperior(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.NavbarIcons(), p.NavbarIconsItem(dropdown: true), p.NavbarUserToggle(slim: true),
            p.NotificationDropdownMenu(), p.UserDropdownMenu(), p.AppLauncherMenu(),
            p.NavbarDropdownCard(emphasis: true), p.NavbarDropdownScroll(), p.NotificationHeader(),
            p.NotificationHeaderContent(), p.NotificationTitle(), p.NotificationMarkAllButton(), p.NotificationBody(),
            p.NotificationItem(read: true, last: true), p.NotificationItem(read: false), p.NotificationItemContent(),
            p.NotificationItemMain(), p.NotificationItemAvatar(), p.NotificationItemText(), p.NotificationItemTitle(),
            p.NotificationItemMessage(), p.NotificationItemAgo(), p.NotificationItemTime(),
            p.NotificationItemActions(), p.NotificationItemActionsToggle(), p.NotificationFooter(),
            p.NotificationFooterContent(), p.NotificationFooterLink(), p.NotificationEmpty(), p.UserDropdownHeader(),
            p.UserDropdownName(), p.UserDropdownContent(), p.UserDropdownLinks(), p.UserDropdownLinks(footer: true),
            p.UserDropdownLink(), p.UserDropdownLinkIcon(), p.UserDropdownFooter(), p.UserDropdownSignOut(),
            p.UserDropdownSignOutButton(), p.UserDropdownLegal(), p.AppLauncherBody(), p.AppLauncherGrid(),
            p.AppLauncherColumn(), p.AppLauncherItem(), p.AppLauncherItemTitle(), p.AppLauncherItemTitle(media: false),
            p.SearchBox(), p.SearchBox(navbar: true), p.SearchBoxForm(), p.SearchBoxInput(),
            p.SearchBoxInput(pill: false, Size.Small), p.SearchBoxInput(pill: true, Size.Large), p.SearchBoxIcon(),
            p.SearchBoxDismiss(), p.SearchBoxMenu(), p.SearchBoxList(), p.SearchBoxCount(), p.SearchBoxGroupTitle(),
            p.SearchBoxGroup(), p.SearchBoxItem(active: true), p.SearchBoxDivider(), p.SearchBoxStatus(),
            p.ThemeToggleSlim(), p.ThemeToggleSlimIcon(), p.ThemeToggleSlimText(), p.SettingsPanel(),
            p.SettingsPanelHeader(), p.SettingsPanelHeaderTop(), p.SettingsPanelTitle(), p.SettingsPanelTitleIcon(),
            p.SettingsPanelSubtitle(), p.SettingsPanelCloseButton(), p.SettingsPanelResetButton(),
            p.SettingsPanelResetIcon(), p.SettingsPanelBody(), p.SettingsPanelItem(first: true), p.SettingsPanelItem(),
            p.SettingsPanelSwitchItem(), p.SettingsPanelItemTitle(), p.SettingsPanelItemTitle(compact: true),
            p.SettingsPanelItemDescription(), p.SettingsPanelOptions(), p.SettingsPanelOptionColumn(2),
            p.SettingsPanelOptionColumn(3), p.SettingsPanelOptionColumn(4), p.SettingsPanelOptionInput(),
            p.SettingsPanelOptionLabel(), p.SettingsPanelOptionPreview(), p.SettingsPanelOptionImage(),
            p.SettingsPanelOptionText(), p.SettingsPanelSwitchRow(), p.SettingsPanelSwitch(),
            p.SettingsPanelSwitchInput(), p.SettingsPanelHint(), p.SettingsToggle(), p.SettingsToggleBody(),
            p.SettingsToggleIcon(), p.SettingsToggleText(),
        };

        foreach (var apariencia in Enum.GetValues<DropdownToggleAppearance>())
        {
            cadenas.Add(p.DropdownToggleButton(apariencia, ButtonVariant.Solid, Color.Primary));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
