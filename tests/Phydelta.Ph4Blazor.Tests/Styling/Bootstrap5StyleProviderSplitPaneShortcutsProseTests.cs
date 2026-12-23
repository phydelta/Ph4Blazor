using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of SplitPane (#70), keyboard shortcuts (#71) and prose (#73). Kept apart from Bootstrap5StyleProviderTests so as not
// to mix them with those of the other components.
public class Bootstrap5StyleProviderSplitPaneShortcutsProseTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();

    [Theory]
    [InlineData(Orientation.Horizontal, null, "p4b-split-pane p4b-split-pane-horizontal")]
    [InlineData(Orientation.Vertical, null, "p4b-split-pane p4b-split-pane-vertical")]
    [InlineData(Orientation.Horizontal, Breakpoint.ExtraSmall, "p4b-split-pane p4b-split-pane-horizontal p4b-split-pane-stack-xs")]
    [InlineData(Orientation.Horizontal, Breakpoint.Medium, "p4b-split-pane p4b-split-pane-horizontal p4b-split-pane-stack-md")]
    [InlineData(Orientation.Vertical, Breakpoint.ExtraLarge, "p4b-split-pane p4b-split-pane-vertical p4b-split-pane-stack-xl")]
    public void SplitPane_ByOrientationAndStacked_ReturnsClasses(Orientation orientacion, Breakpoint? apilar, string esperado)
    {
        Assert.Equal(esperado, _proveedor.SplitPane(orientacion, apilar));
    }

    [Fact]
    public void SplitPanePanelAndSeparator_ByState_ReturnClasses()
    {
        Assert.Equal("p4b-split-pane-panel", _proveedor.SplitPanePanel());
        Assert.Equal("p4b-split-pane-panel p4b-split-pane-panel-collapsed", _proveedor.SplitPanePanel(collapsed: true));
        Assert.Equal("p4b-split-pane-separator", _proveedor.SplitPaneSeparator());
        Assert.Equal("p4b-split-pane-separator p4b-split-pane-separator-static", _proveedor.SplitPaneSeparator(interactive: false));
    }

    [Fact]
    public void Shortcuts_ScopeKeysAndHelpClasses_AreExpected()
    {
        Assert.Equal("p4b-hotkey-scope", _proveedor.HotkeyScope());
        Assert.Equal("p4b-kbd", _proveedor.KeyboardShortcut());
        Assert.Equal("p4b-kbd-key", _proveedor.KeyboardShortcutKey());
        Assert.Equal("p4b-kbd-separator", _proveedor.KeyboardShortcutSeparator());
        Assert.Equal("table table-sm align-middle mb-0", _proveedor.HotkeysHelpTable());
        Assert.Equal("h6 text-body-tertiary mt-3 mb-2", _proveedor.HotkeysHelpGroup());
        Assert.Equal("text-nowrap text-end", _proveedor.HotkeysHelpKeys());
    }

    [Theory]
    [InlineData(Size.Medium, false, "p4b-prose")]
    [InlineData(Size.Small, false, "p4b-prose p4b-prose-sm")]
    [InlineData(Size.Large, false, "p4b-prose p4b-prose-lg")]
    [InlineData(Size.Medium, true, "p4b-prose p4b-prose-full")]
    public void Prose_BySizeAndWidth_ReturnsClasses(Size tamano, bool completo, string esperado)
    {
        Assert.Equal(esperado, _proveedor.Prose(tamano, completo));
    }

    [Fact]
    public void PhoenixStyleProvider_NewClasses_AreBootstrap()
    {
        IStyleProvider phoenix = new PhoenixStyleProvider();

        Assert.Equal(_proveedor.SplitPane(Orientation.Vertical, Breakpoint.Large), phoenix.SplitPane(Orientation.Vertical, Breakpoint.Large));
        Assert.Equal(_proveedor.HotkeysHelpTable(), phoenix.HotkeysHelpTable());
        Assert.Equal(_proveedor.Prose(Size.Large, true), phoenix.Prose(Size.Large, true));
    }
}
