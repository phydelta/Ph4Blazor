namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatMessageTests : Ph4BlazorTestContext
{
    private static readonly DateTimeOffset Momento = new(2026, 3, 5, 14, 30, 0, TimeSpan.Zero);

    [Fact]
    public void Render_OthersMessage_RendersAvatarAndVisibleAuthor()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Author, "Laura").AddChildContent("Hola"));

        Assert.NotNull(cut.Find(".avatar"));
        var autor = cut.Find(".p4b-chat-message-body > span");
        Assert.Equal("Laura", autor.TextContent);
        autor.ShouldNotHaveClasses("visually-hidden");
        Assert.Equal("Hola", cut.Find(".p4b-chat-bubble").TextContent);
        cut.Find(".p4b-chat-bubble").ShouldNotHaveClasses("p4b-chat-bubble-own");
    }

    [Fact]
    public void Render_OwnMessage_NoAvatarAndAuthorForScreenReadersOnly()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Own, true).Add(c => c.Author, "Yo").AddChildContent("Hola"));

        Assert.Empty(cut.FindAll(".avatar"));
        cut.Find(".p4b-chat-message-body > span").ShouldHaveClasses("visually-hidden");
        cut.Find(".p4b-chat-bubble").ShouldHaveClasses("p4b-chat-bubble-own");
        cut.Find(".p4b-chat-message-body").ShouldHaveClasses("align-items-end");
    }

    [Fact]
    public void Render_WithShowAvatarFalse_HidesOthersAvatar()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Author, "Laura").Add(c => c.ShowAvatar, false));

        Assert.Empty(cut.FindAll(".avatar"));
    }

    [Fact]
    public void Render_WithShowAvatarFalseAndOthers_RendersHiddenSpacerForScreenReaders()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Author, "Laura").Add(c => c.ShowAvatar, false));

        Assert.Empty(cut.FindAll(".avatar"));
        cut.Find("span.p4b-chat-avatar-spacer").ShouldHaveAria("hidden", "true");
    }

    [Fact]
    public void Render_WithOthersAvatar_AvatarIsDecorative()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Author, "Laura"));

        cut.Find(".avatar").ShouldHaveAria("hidden", "true");
        Assert.Empty(cut.FindAll(".p4b-chat-avatar-spacer"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Render_OwnMessage_NoAvatarOrSpacer(bool mostrarAvatar)
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Own, true).Add(c => c.ShowAvatar, mostrarAvatar));

        Assert.Empty(cut.FindAll(".avatar"));
        Assert.Empty(cut.FindAll(".p4b-chat-avatar-spacer"));
    }

    [Fact]
    public void Render_WithoutAuthor_NoAuthor()
    {
        var cut = Render<ChatMessage>(p => p.AddChildContent("Hola"));

        Assert.Empty(cut.FindAll(".p4b-chat-message-body > span"));
    }

    [Fact]
    public void Render_WithTimestamp_RendersTimeWithIsoDatetimeAndCultureTime()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<ChatMessage>(p => p.Add(c => c.Timestamp, Momento));

        var hora = cut.Find("time");
        Assert.Equal("2026-03-05T14:30:00.0000000+00:00", hora.GetAttribute("datetime"));
        Assert.Equal("14:30", hora.TextContent);
    }

    [Fact]
    public void Render_WithTimestampInEnglishUs_UsesCultureFormat()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<ChatMessage>(p => p.Add(c => c.Timestamp, Momento));

        Assert.Equal("2:30 PM", cut.Find("time").TextContent.Replace('\u202f', ' '));
    }

    [Fact]
    public void Render_WithTimeAndTimestamp_TimeTextWinsInsideTime()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Time, "Ayer").Add(c => c.Timestamp, Momento));

        Assert.Equal("Ayer", cut.Find("time").TextContent);
    }

    [Fact]
    public void Render_OnlyTime_RendersTextWithoutTimeTag()
    {
        var cut = Render<ChatMessage>(p => p.Add(c => c.Time, "10:41"));

        Assert.Empty(cut.FindAll("time"));
        Assert.Contains("10:41", cut.Find(".p4b-chat-message-body").TextContent);
    }

    [Fact]
    public void Render_WithStatusContent_RendersStatusInMeta()
    {
        var cut = Render<ChatMessage>(p => p
            .Add(c => c.Own, true).Add(c => c.StatusContent, "<span id=\"leido\">Leído</span>"));

        Assert.Equal("Leído", cut.Find(".mt-1 #leido").TextContent);
    }

    [Fact]
    public void Render_WithoutTimeOrStatus_NoMeta()
    {
        var cut = Render<ChatMessage>(p => p.AddChildContent("Hola"));

        Assert.Empty(cut.FindAll(".mt-1"));
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<ChatMessage>(p => p
            .Add(c => c.Class, "mia d-flex").AddUnmatched("data-prueba", "m"));

        cut.Find("[data-prueba=m]").ShouldHaveClasses("mia", "d-flex").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void StaticSsr_RendersSameMarkup()
    {
        UsarStaticSsr();

        var cut = Render<ChatMessage>(p => p.Add(c => c.Author, "Laura").AddChildContent("Hola"));

        Assert.Equal("Hola", cut.Find(".p4b-chat-bubble").TextContent);
    }
}
