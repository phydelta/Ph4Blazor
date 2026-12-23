using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

// Classes of SplitPane (#70), keyboard shortcuts (#71) and prose (#73) in ph4blazor.css. Kept apart from the main file.
public partial class PhoenixThemeResourcesTests
{
    [Fact]
    public void ComponentSheet_SplitPaneShortcutsAndProseClasses_AreDefined()
    {
        var p = new PhoenixStyleProvider();
        var propias = new[]
            {
                p.SplitPane(Orientation.Horizontal, Breakpoint.Small), p.SplitPane(Orientation.Vertical, Breakpoint.Medium),
                p.SplitPane(Orientation.Horizontal, Breakpoint.Large), p.SplitPane(Orientation.Horizontal, Breakpoint.ExtraLarge),
                p.SplitPane(Orientation.Horizontal, Breakpoint.ExtraLarge2), p.SplitPane(Orientation.Vertical, Breakpoint.ExtraSmall),
                p.SplitPanePanel(collapsed: true), p.SplitPaneSeparator(interactive: false),
                p.HotkeyScope(), p.KeyboardShortcut(), p.KeyboardShortcutKey(), p.KeyboardShortcutSeparator(),
                p.Prose(Size.Small, fullWidth: true), p.Prose(Size.Large),
            }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct()
            .ToArray();
        var definidas = SelectorDeClase().Matches(Css()).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(21, propias.Length);
        Assert.All(propias, c => Assert.Contains(c, definidas));
    }

    [Fact]
    public void ComponentSheet_Prose_UsesPhoenixVariablesAndBreakpoints()
    {
        var css = Css();

        Assert.Contains("var(--phoenix-heading-color)", css, StringComparison.Ordinal);
        Assert.Contains("var(--phoenix-font-monospace)", css, StringComparison.Ordinal);
        Assert.Contains(".p4b-prose :where(pre code)", css, StringComparison.Ordinal);
        // xxl of the Phoenix theme: 1540px.
        Assert.Contains("@media (max-width: 1539.98px)", css, StringComparison.Ordinal);
    }

    // Dart Sass 2 loses the combinators inside :where() next to something that Bootstrap extends (h2 → .h2): "h2 + *"
    // became "h2 *" and removed the margin of everything inside a heading.
    [Fact]
    public void CompiledSheet_ProseElementAfterHeading_KeepsTheSiblingCombinator()
    {
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");

        Assert.Matches(@"\.p4b-prose :where\(h2, [^)]*\bh6\b[^)]*\) \+ \*", File.ReadAllText(HojaCompilada));
    }
}
