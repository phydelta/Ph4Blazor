namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatConversationListTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithoutName_RendersNavWithDefaultLocalizedName()
    {
        var cut = Render<ChatConversationList>(p => p.AddChildContent("<li>uno</li>"));

        var nav = cut.Find("nav");
        nav.ShouldHaveAria("label", "Conversaciones").ShouldHaveClasses("p4b-chat-conversations");
        Assert.Equal("uno", nav.QuerySelector("ul > li")!.TextContent);
    }

    [Fact]
    public void Render_WithEnglishUs_DefaultNameIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<ChatConversationList>();

        cut.Find("nav").ShouldHaveAria("label", "Conversations");
    }

    [Fact]
    public void Render_WithAriaLabel_ReplacesDefaultName()
    {
        var cut = Render<ChatConversationList>(p => p.Add(c => c.AriaLabel, "Chats"));

        cut.Find("nav").ShouldHaveAria("label", "Chats");
    }

    [Fact]
    public void Render_WithAriaLabelInAdditionalAttributes_UsesItAsName()
    {
        var cut = Render<ChatConversationList>(p => p.AddUnmatched("aria-label", "Equipo"));

        cut.Find("nav").ShouldHaveAria("label", "Equipo");
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<ChatConversationList>(p => p
            .Add(c => c.Class, "mia p4b-chat-conversations")
            .AddUnmatched("data-prueba", "l"));

        cut.Find("[data-prueba=l]").ShouldHaveClasses("mia", "p4b-chat-conversations").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void StaticSsr_RendersSameNav()
    {
        UsarStaticSsr();

        var cut = Render<ChatConversationList>();

        cut.Find("nav").ShouldHaveAria("label", "Conversaciones");
    }
}
