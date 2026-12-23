namespace Phydelta.Ph4Blazor.Tests.Components;

public class HotkeyCombinationTests
{
    [Theory]
    [InlineData("Mod+K", "k", false, false, false, false, true)]
    [InlineData("ctrl+shift+s", "s", true, false, true, false, false)]
    [InlineData("Control+Alt+Delete", "delete", true, true, false, false, false)]
    [InlineData("Cmd+Option+P", "p", false, true, false, true, false)]
    [InlineData("?", "?", false, false, false, false, false)]
    [InlineData("Esc", "escape", false, false, false, false, false)]
    [InlineData(" Shift + Up ", "arrowup", false, false, true, false, false)]
    [InlineData("Ctrl+Space", " ", true, false, false, false, false)]
    [InlineData("F2", "f2", false, false, false, false, false)]
    public void Parse_Combinations_NormalizesModifiersAndKey(
        string texto, string tecla, bool ctrl, bool alt, bool shift, bool meta, bool mod)
    {
        var c = HotkeyCombination.Parse(texto);

        Assert.Equal(new HotkeyCombination(tecla, ctrl, alt, shift, meta, mod), c);
    }

    [Theory]
    [InlineData("+")]
    [InlineData("Ctrl++")]
    [InlineData("Ctrl+Plus")]
    public void Parse_PlusKey_ReadsAsPlus(string texto)
    {
        Assert.Equal("+", HotkeyCombination.Parse(texto).Key);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Ctrl+")]
    [InlineData("Hyper+K")]
    [InlineData("Ctrl++K")]
    public void Parse_Invalid_ThrowsFormatException(string texto)
    {
        Assert.Throws<FormatException>(() => HotkeyCombination.Parse(texto));
        Assert.False(HotkeyCombination.TryParse(texto, out _));
    }

    [Theory]
    [InlineData("mod+shift+k", "Mod+Shift+K")]
    [InlineData("ctrl+space", "Ctrl+Space")]
    [InlineData("ctrl++", "Ctrl+Plus")]
    [InlineData("arrowup", "Arrowup")]
    [InlineData("?", "?")]
    public void ToString_CanonicalForm_ReadsBackEqual(string texto, string esperado)
    {
        var c = HotkeyCombination.Parse(texto);

        Assert.Equal(esperado, c.ToString());
        Assert.Equal(c, HotkeyCombination.Parse(c.ToString()));
    }

    [Theory]
    [InlineData("Mod+K", false, "Ctrl+K")]
    [InlineData("Mod+K", true, "⌘K")]
    [InlineData("Ctrl+Alt+Shift+Meta+S", false, "Ctrl+Alt+Shift+Win+S")]
    [InlineData("Ctrl+Alt+Shift+Meta+S", true, "⌃⌥⇧⌘S")]
    [InlineData("Escape", false, "Esc")]
    [InlineData("Shift+Enter", true, "⇧↩")]
    [InlineData("Up", false, "↑")]
    [InlineData("Mod+Ctrl+K", false, "Ctrl+K")]
    public void ToDisplayString_PerSystem_UsesEachSystemsLabels(string texto, bool mac, string esperado)
    {
        Assert.Equal(esperado, HotkeyCombination.Parse(texto).ToDisplayString(mac));
    }

    [Fact]
    public void ToJs_NoCaseSign_DoesNotRequireStrictShift()
    {
        Assert.Equal(false, HotkeyCombination.Parse("?").ToJs()["strictShift"]);
        Assert.Equal(true, HotkeyCombination.Parse("k").ToJs()["strictShift"]);
        Assert.Equal(true, HotkeyCombination.Parse("Shift+?").ToJs()["strictShift"]);
        Assert.Equal(true, HotkeyCombination.Parse("Escape").ToJs()["strictShift"]);
    }
}
