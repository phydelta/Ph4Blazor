using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatConversationTests : Ph4BlazorTestContext
{
    private static readonly DateTimeOffset Momento = new(2026, 3, 5, 14, 30, 0, TimeSpan.Zero);

    [Fact]
    public void Render_WithHref_RendersLinkAndNotActiveDoesNotMarkPage()
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.Href, "/chat/1"));

        var enlace = cut.Find("li > a");
        Assert.Equal("/chat/1", enlace.GetAttribute("href"));
        enlace.ShouldNotHaveAria("current");
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void Render_WithHrefAndActive_MarksAriaCurrentPage()
    {
        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.Href, "/chat/1").Add(c => c.Active, true));

        var enlace = cut.Find("a");
        enlace.ShouldHaveAria("current", "page").ShouldHaveClasses("active");
    }

    [Fact]
    public void Render_WithoutHref_RendersButtonOfTypeButton()
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.Active, true));

        var boton = cut.Find("li > button");
        Assert.Equal("button", boton.GetAttribute("type"));
        boton.ShouldHaveAria("current", "true");
        Assert.Empty(cut.FindAll("a"));
    }

    [Fact]
    public void Click_OnButton_InvokesOnClick()
    {
        MouseEventArgs? recibido = null;
        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.OnClick, (MouseEventArgs e) => recibido = e));

        cut.Find("button").Click();

        Assert.NotNull(recibido);
    }

    [Fact]
    public void Render_WithNamePreviewAndTimeText_RendersThem()
    {
        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura Ortega").Add(c => c.Preview, "Nos vemos").Add(c => c.Time, "10:41"));

        Assert.Equal("Laura Ortega", cut.Find(".fw-semibold").TextContent);
        Assert.Equal("Nos vemos", cut.Find(".small.text-truncate").TextContent);
        Assert.Equal("10:41", cut.Find(".text-body-tertiary").TextContent);
    }

    [Fact]
    public void Render_WithTimestamp_FormatsTimeWithCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.Timestamp, Momento));

        Assert.Equal("14:30", cut.Find(".small.text-body-tertiary").TextContent);
    }

    [Fact]
    public void Render_WithTimestampInEnglishUs_UsesCultureFormat()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.Timestamp, Momento));

        Assert.Equal("2:30 PM", cut.Find(".small.text-body-tertiary").TextContent.Replace('\u202f', ' '));
    }

    [Fact]
    public void Render_WithTimeAndTimestamp_TimeTextWins()
    {
        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.Time, "Ayer").Add(c => c.Timestamp, Momento));

        Assert.Equal("Ayer", cut.Find(".small.text-body-tertiary").TextContent);
    }

    [Fact]
    public void Render_WithoutTime_DoesNotRenderTimeContainer()
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura"));

        Assert.Empty(cut.FindAll(".text-body-tertiary"));
    }

    [Fact]
    public void Render_WithUnread_RendersVisibleCounterAndLocalizedHiddenText()
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.UnreadCount, 3));

        var contador = cut.Find("[aria-hidden=true].badge");
        Assert.Equal("3", contador.TextContent);
        Assert.Contains("Mensajes sin leer: 3", cut.Markup);
        cut.Find(".fw-bold");
    }

    [Fact]
    public void Render_WithoutUnread_NoCounterOrHiddenText()
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura"));

        Assert.Empty(cut.FindAll(".badge"));
        Assert.DoesNotContain("sin leer", cut.Markup);
        Assert.Empty(cut.FindAll(".fw-bold"));
    }

    [Fact]
    public void Render_UnreadInEnglishUs_HiddenTextIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.UnreadCount, 2));

        Assert.Contains("Unread messages: 2", cut.Markup);
    }

    [Theory]
    [InlineData(AvatarStatus.None, true)]
    [InlineData(AvatarStatus.Online, false)]
    public void Render_Avatar_IsDecorativeOnlyWithoutStatus(AvatarStatus estado, bool oculto)
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.Status, estado));

        Assert.Equal(oculto, cut.Find(".avatar").HasAttribute("aria-hidden"));
        if (oculto)
        {
            cut.Find(".avatar").ShouldHaveAria("hidden", "true");
        }
    }

    [Fact]
    public void Render_WithAvatarSrc_RendersDecorativeImage()
    {
        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.AvatarSrc, "/img/l.png"));

        var imagen = cut.Find("img");
        Assert.Equal("/img/l.png", imagen.GetAttribute("src"));
        Assert.Equal(string.Empty, imagen.GetAttribute("alt"));
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_GoToLinkWithoutDuplicatingClasses()
    {
        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.Href, "/x").Add(c => c.Class, "mia p4b-chat-conversation")
            .AddUnmatched("data-prueba", "c"));

        cut.Find("a[data-prueba=c]").ShouldHaveClasses("p4b-chat-conversation", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_GoToButtonWithoutDuplicatingClasses()
    {
        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.Class, "mia p4b-chat-conversation")
            .AddUnmatched("data-prueba", "c"));

        cut.Find("button[data-prueba=c]").ShouldHaveClasses("p4b-chat-conversation", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void StaticSsr_ButtonWithOnClick_IsDisabled()
    {
        UsarStaticSsr();

        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura").Add(c => c.OnClick, (MouseEventArgs _) => { }));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void StaticSsr_ButtonWithoutOnClick_IsNotDisabled()
    {
        UsarStaticSsr();

        var cut = Render<ChatConversation>(p => p.Add(c => c.Name, "Laura"));

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void StaticSsr_Link_StillWorks()
    {
        UsarStaticSsr();

        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.Href, "/chat/1").Add(c => c.OnClick, (MouseEventArgs _) => { }));

        var enlace = cut.Find("a");
        Assert.Equal("/chat/1", enlace.GetAttribute("href"));
        Assert.False(enlace.HasAttribute("disabled"));
    }

    [Fact]
    public void Prerender_ButtonWithOnClick_IsNotDisabled()
    {
        UsarPrerender();

        var cut = Render<ChatConversation>(p => p
            .Add(c => c.Name, "Laura").Add(c => c.OnClick, (MouseEventArgs _) => { })
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }
}
