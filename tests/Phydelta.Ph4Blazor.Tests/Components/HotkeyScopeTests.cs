namespace Phydelta.Ph4Blazor.Tests.Components;

public class HotkeyScopeTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_RendersContainerWithContent()
    {
        var cut = Render<HotkeyScope>(p => p.AddChildContent("<textarea></textarea>"));

        var div = cut.Find("div");
        Assert.Equal("p4b-hotkey-scope", div.GetAttribute("class"));
        Assert.NotNull(div.QuerySelector("textarea"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesThem()
    {
        var cut = Render<HotkeyScope>(p => p
            .Add(x => x.Id, "editor")
            .Add(x => x.Class, "border p4b-hotkey-scope")
            .Add(x => x.Style, "padding: 1rem")
            .AddUnmatched("tabindex", "-1")
            .AddUnmatched("aria-label", "Editor"));

        var div = cut.Find("div");
        Assert.Equal("editor", div.Id);
        div.ShouldHaveClasses("p4b-hotkey-scope", "border");
        div.ShouldHaveNoDuplicateClasses();
        Assert.Equal("padding: 1rem", div.GetAttribute("style"));
        Assert.Equal("-1", div.GetAttribute("tabindex"));
        div.ShouldHaveAria("label", "Editor");
    }

    [Fact]
    public void Render_StaticSsr_SameMarkup()
    {
        UsarStaticSsr();

        var cut = Render<HotkeyScope>(p => p.AddChildContent("Contenido"));

        cut.MarkupMatches("<div class=\"p4b-hotkey-scope\">Contenido</div>");
    }
}
