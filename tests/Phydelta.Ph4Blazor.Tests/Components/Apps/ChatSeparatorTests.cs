namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatSeparatorTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithText_RendersItInsideSeparator()
    {
        var cut = Render<ChatSeparator>(p => p.AddChildContent("Hoy"));

        cut.Find(".p4b-chat-separator").ShouldHaveClasses("p4b-chat-separator");
        Assert.Equal("Hoy", cut.Find(".p4b-chat-separator > span").TextContent);
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<ChatSeparator>(p => p
            .Add(c => c.Class, "mia p4b-chat-separator").AddUnmatched("data-prueba", "s").Add(c => c.Id, "sep"));

        var separador = cut.Find("[data-prueba=s]");
        separador.ShouldHaveClasses("p4b-chat-separator", "mia").ShouldHaveNoDuplicateClasses();
        Assert.Equal("sep", separador.Id);
    }

    [Fact]
    public void StaticSsr_RendersSameMarkup()
    {
        UsarStaticSsr();

        var cut = Render<ChatSeparator>(p => p.AddChildContent("Ayer"));

        Assert.Equal("Ayer", cut.Find(".p4b-chat-separator").TextContent);
    }
}
