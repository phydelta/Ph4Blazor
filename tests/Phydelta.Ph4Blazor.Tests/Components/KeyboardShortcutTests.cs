namespace Phydelta.Ph4Blazor.Tests.Components;

public class KeyboardShortcutTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_NoMod_RendersKeysWithSeparatorAndNoJs()
    {
        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "Ctrl+Shift+P"));

        cut.MarkupMatches("""
            <kbd class="p4b-kbd"><kbd class="p4b-kbd-key">Ctrl</kbd><span class="p4b-kbd-separator">+</span><kbd class="p4b-kbd-key">Shift</kbd><span class="p4b-kbd-separator">+</span><kbd class="p4b-kbd-key">P</kbd></kbd>
            """);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_SingleKey_WithoutSeparator()
    {
        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "?"));

        cut.MarkupMatches("""<kbd class="p4b-kbd"><kbd class="p4b-kbd-key">?</kbd></kbd>""");
    }

    [Fact]
    public void Render_ForcedMac_SymbolsWithoutSeparatorAndNoJs()
    {
        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "Mod+Shift+K").Add(x => x.Mac, true));

        Assert.Equal(["⇧", "⌘", "K"], cut.FindAll(".p4b-kbd-key").Select(k => k.TextContent));
        Assert.Empty(cut.FindAll(".p4b-kbd-separator"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_CustomSeparator_UsesIt()
    {
        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "Ctrl+K").Add(x => x.Mac, false).Add(x => x.Separator, " "));

        Assert.Equal(" ", cut.Find(".p4b-kbd-separator").TextContent);
    }

    [Fact]
    public void Render_WithCombination_TakesPriorityOverKeys()
    {
        var cut = Render<KeyboardShortcut>(p => p
            .Add(x => x.Keys, "A")
            .Add(x => x.Combination, HotkeyCombination.Parse("B")));

        Assert.Equal("B", cut.Find(".p4b-kbd-key").TextContent);
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesThem()
    {
        var cut = Render<KeyboardShortcut>(p => p
            .Add(x => x.Keys, "G")
            .Add(x => x.Class, "ms-1 p4b-kbd")
            .Add(x => x.Style, "opacity: .8")
            .AddUnmatched("title", "Siguiente"));

        var kbd = cut.Find("kbd");
        kbd.ShouldHaveClasses("p4b-kbd", "ms-1");
        kbd.ShouldHaveNoDuplicateClasses();
        Assert.Equal("opacity: .8", kbd.GetAttribute("style"));
        Assert.Equal("Siguiente", kbd.GetAttribute("title"));
    }

    [Fact]
    public void Render_WithoutKeysOrCombination_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<KeyboardShortcut>());
    }

    [Fact]
    public void Render_WithModOnMac_AsksSystemAndChangesLabels()
    {
        var js = AtajosJs.Configurar(JSInterop, mac: true);

        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "Mod+K"));

        cut.WaitForAssertion(() => Assert.Equal(["⌘", "K"], cut.FindAll(".p4b-kbd-key").Select(k => k.TextContent)));
        Assert.Single(js.Modulo.Invocations[HotkeyService.IsMacFunction]);
    }

    [Fact]
    public void Render_WithModOnPc_StillUsesCtrl()
    {
        AtajosJs.Configurar(JSInterop, mac: false);

        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "Mod+K"));

        Assert.Equal(["Ctrl", "K"], cut.FindAll(".p4b-kbd-key").Select(k => k.TextContent));
    }

    [Fact]
    public void Render_StaticSsrWithMod_PcLabelsWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<KeyboardShortcut>(p => p.Add(x => x.Keys, "Mod+K"));

        Assert.Equal(["Ctrl", "K"], cut.FindAll(".p4b-kbd-key").Select(k => k.TextContent));
        Assert.Empty(JSInterop.Invocations);
    }
}
