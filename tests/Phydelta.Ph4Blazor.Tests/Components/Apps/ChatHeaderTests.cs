namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatHeaderTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithTitleAndSubtitle_RendersH2AndParagraph()
    {
        var cut = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura Ortega").Add(c => c.Subtitle, "En línea"));

        Assert.Equal("Laura Ortega", cut.Find("h2").TextContent);
        Assert.Equal("En línea", cut.Find("p").TextContent);
        cut.Find(".p4b-chat-header").ShouldHaveClasses("p4b-chat-header");
    }

    [Fact]
    public void Render_WithoutSubtitle_NoParagraph()
    {
        var cut = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura"));

        Assert.Empty(cut.FindAll("p"));
    }

    [Fact]
    public void Render_WithTitleContent_ReplacesTitle()
    {
        var cut = Render<ChatHeader>(p => p
            .Add(c => c.Title, "Texto")
            .Add(c => c.TitleContent, "<em>Rico</em>"));

        Assert.Equal("Rico", cut.Find("h2 em").TextContent);
        Assert.DoesNotContain("Texto", cut.Find("h2").TextContent);
    }

    [Fact]
    public void Render_WithAvatar_RendersAvatarAndHidesWhenMissing()
    {
        var con = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura Ortega"));
        Assert.NotNull(con.Find(".avatar"));

        var sin = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura Ortega").Add(c => c.ShowAvatar, false));
        Assert.Empty(sin.FindAll(".avatar"));
    }

    [Theory]
    [InlineData(AvatarStatus.None, true)]
    [InlineData(AvatarStatus.Online, false)]
    public void Render_Avatar_IsDecorativeOnlyWithoutStatus(AvatarStatus estado, bool oculto)
    {
        var cut = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura Ortega").Add(c => c.Status, estado));

        Assert.Equal(oculto, cut.Find(".avatar").HasAttribute("aria-hidden"));
        if (oculto)
        {
            cut.Find(".avatar").ShouldHaveAria("hidden", "true");
        }
    }

    [Fact]
    public void Render_WithChildContent_RendersActions()
    {
        var cut = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura").AddChildContent("<button>Llamar</button>"));

        Assert.Equal("Llamar", cut.Find(".ms-auto button").TextContent);
    }

    [Fact]
    public void Render_WithoutChildContent_NoActions()
    {
        var cut = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura"));

        Assert.Empty(cut.FindAll(".ms-auto"));
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<ChatHeader>(p => p
            .Add(c => c.Title, "Laura").Add(c => c.Class, "mia p4b-chat-header").AddUnmatched("data-prueba", "h"));

        cut.Find("[data-prueba=h]").ShouldHaveClasses("p4b-chat-header", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void StaticSsr_RendersSameMarkup()
    {
        UsarStaticSsr();

        var cut = Render<ChatHeader>(p => p.Add(c => c.Title, "Laura"));

        Assert.Equal("Laura", cut.Find("h2").TextContent);
    }
}
