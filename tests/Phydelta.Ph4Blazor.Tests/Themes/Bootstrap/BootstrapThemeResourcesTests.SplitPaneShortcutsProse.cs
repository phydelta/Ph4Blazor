using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the SplitPane classes (#70), keyboard shortcuts (#71) and prose (#73). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_SplitPaneShortcutsAndProseClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeSplitPaneAtajosYProsa(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_Prose_CoversMarkdownElementsAndMobileMode()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("SplitPane (#70), keyboard shortcuts (#71) and prose (#73)", compat, StringComparison.Ordinal);
        foreach (var selector in new[]
        {
            ".p4b-prose :where(h1)", ".p4b-prose :where(blockquote)", ".p4b-prose :where(table)", ".p4b-prose :where(pre code)",
            ".p4b-prose :where(hr)", ".p4b-prose :where(img, video)", "a.header-anchor", "ul.contains-task-list", ".footnotes",
            ".p4b-split-pane[data-p4b-dragging]", "@media (max-width: 1399.98px)",
        })
        {
            Assert.Contains(selector, compat, StringComparison.Ordinal);
        }

        // Low specificity so that the code highlighter wins (language-* or .hljs classes).
        Assert.DoesNotContain(".p4b-prose pre", compat, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDeSplitPaneAtajosYProsa(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.SplitPanePanel(), p.SplitPanePanel(collapsed: true), p.SplitPaneSeparator(), p.SplitPaneSeparator(interactive: false),
            p.HotkeyScope(), p.KeyboardShortcut(), p.KeyboardShortcutKey(), p.KeyboardShortcutSeparator(),
            p.HotkeysHelpTable(), p.HotkeysHelpGroup(), p.HotkeysHelpKeys(),
            p.Prose(Size.Small, fullWidth: true), p.Prose(Size.Large),
        };

        foreach (var orientacion in Enum.GetValues<Orientation>())
        {
            cadenas.AddRange(Enum.GetValues<Breakpoint>().Select(b => p.SplitPane(orientacion, b)));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}
