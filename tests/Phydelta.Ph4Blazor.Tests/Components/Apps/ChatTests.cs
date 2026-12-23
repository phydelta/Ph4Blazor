namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithSidebar_RendersSideAndMainColumns()
    {
        var cut = Render<Chat>(p => p
            .Add(c => c.Sidebar, "<span id=\"lateral\">Lista</span>")
            .AddChildContent("<span id=\"principal\">Hilo</span>"));

        cut.Find(".p4b-chat").ShouldHaveClasses("p4b-chat");
        Assert.Equal("Lista", cut.Find(".p4b-chat-sidebar > #lateral").TextContent);
        Assert.Equal("Hilo", cut.Find(".p4b-chat-main > #principal").TextContent);
    }

    [Fact]
    public void Render_WithoutSidebar_NoSideColumn()
    {
        var cut = Render<Chat>(p => p.AddChildContent("<span>Hilo</span>"));

        Assert.Empty(cut.FindAll(".p4b-chat-sidebar"));
        Assert.Equal("Hilo", cut.Find(".p4b-chat-main").TextContent);
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutDuplicating()
    {
        var cut = Render<Chat>(p => p.Add(c => c.Class, "mi-chat p4b-chat"));

        cut.Find(".p4b-chat").ShouldHaveClasses("p4b-chat", "mi-chat").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithAdditionalAttributesIdAndStyle_GoToContainer()
    {
        var cut = Render<Chat>(p => p
            .AddUnmatched("data-prueba", "c")
            .Add(c => c.Id, "chat1")
            .Add(c => c.Style, "height: 400px"));

        var chat = cut.Find("[data-prueba=c]");
        Assert.Equal("chat1", chat.Id);
        Assert.Contains("height: 400px", chat.GetAttribute("style"));
    }

    [Fact]
    public void StaticSsr_RendersSameMarkupWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<Chat>(p => p.Add(c => c.Sidebar, "<b>L</b>").AddChildContent("<i>H</i>"));

        Assert.NotNull(cut.Find(".p4b-chat-sidebar b"));
        Assert.NotNull(cut.Find(".p4b-chat-main i"));
        Assert.Empty(JSInterop.Invocations);
    }
}
