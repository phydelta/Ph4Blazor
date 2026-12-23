using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatThreadTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_IsLogWithLocalizedNameAndPoliteAnnouncement()
    {
        var cut = Render<ChatThread>(p => p.AddChildContent("<p>hola</p>"));

        var hilo = cut.Find("[role=log]");
        hilo.ShouldHaveAria("live", "polite").ShouldHaveAria("label", "Mensajes").ShouldHaveClasses("p4b-chat-thread");
        Assert.Equal("0", hilo.GetAttribute("tabindex"));
        Assert.Equal("hola", cut.Find(".p4b-chat-thread-content p").TextContent);
    }

    [Fact]
    public void Render_WithEnglishUs_NameIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<ChatThread>();

        cut.Find("[role=log]").ShouldHaveAria("label", "Messages");
    }

    [Fact]
    public void Render_WithAriaLabel_ReplacesDefaultName()
    {
        var cut = Render<ChatThread>(p => p.Add(c => c.AriaLabel, "Conversación con Laura"));

        cut.Find("[role=log]").ShouldHaveAria("label", "Conversación con Laura");
    }

    [Fact]
    public void Render_WithAriaLabelInAdditionalAttributes_UsesItAsName()
    {
        var cut = Render<ChatThread>(p => p.AddUnmatched("aria-label", "Hilo"));

        cut.Find("[role=log]").ShouldHaveAria("label", "Hilo");
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<ChatThread>(p => p
            .Add(c => c.Class, "mia p4b-chat-thread").AddUnmatched("data-prueba", "t"));

        cut.Find("[data-prueba=t]").ShouldHaveClasses("p4b-chat-thread", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractive()
    {
        UsarPrerender();

        var cut = Render<ChatThread>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        cut.Find("[role=log]").ShouldHaveAria("live", "polite");
    }
}
