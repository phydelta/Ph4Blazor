namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class EmailAttachmentTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_WithHref_RendersDownloadLinkWithFileName()
    {
        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "informe.pdf").Add(c => c.Href, "/files/informe.pdf"));

        var enlace = cut.Find("li > a");
        Assert.Equal("/files/informe.pdf", enlace.GetAttribute("href"));
        Assert.Equal("informe.pdf", enlace.GetAttribute("download"));
        enlace.ShouldHaveClasses("p4b-email-attachment");
        Assert.Equal("informe.pdf", cut.Find(".text-truncate").TextContent);
    }

    [Fact]
    public void Render_WithDownloadFalse_NoDownloadAttribute()
    {
        var cut = Render<EmailAttachment>(p => p
            .Add(c => c.Name, "informe.pdf").Add(c => c.Href, "/x").Add(c => c.Download, false));

        Assert.False(cut.Find("a").HasAttribute("download"));
    }

    [Fact]
    public void Render_WithoutHref_RendersSpanWithoutLink()
    {
        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "informe.pdf"));

        Assert.Empty(cut.FindAll("a"));
        cut.Find("li > span").ShouldHaveClasses("p4b-email-attachment");
    }

    [Theory]
    [InlineData(820L, "820 B")]
    [InlineData(0L, "0 B")]
    [InlineData(1024L, "1 KB")]
    [InlineData(1536L, "1,5 KB")]
    [InlineData(2_516_582L, "2,4 MB")]
    [InlineData(15_728_640L, "15 MB")]
    [InlineData(3_221_225_472L, "3 GB")]
    public void Render_WithSize_FormatsWithCultureEs(long bytes, string esperado)
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "a").Add(c => c.Size, bytes));

        Assert.Equal(esperado, cut.Find(".small").TextContent);
    }

    [Fact]
    public void Render_WithSizeInEnglishUs_UsesCultureDecimalSeparator()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "a").Add(c => c.Size, 2_516_582L));

        Assert.Equal("2.4 MB", cut.Find(".small").TextContent);
    }

    [Fact]
    public void Render_WithoutSize_NoSize()
    {
        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "a"));

        Assert.Empty(cut.FindAll(".small"));
    }

    [Fact]
    public void Render_WithIcon_ReplacesClip()
    {
        var porDefecto = Render<EmailAttachment>(p => p.Add(c => c.Name, "a"));
        Assert.NotNull(porDefecto.Find("svg[aria-hidden=true]"));

        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "a").Add(c => c.Icon, "<i id=\"mio\"></i>"));

        Assert.NotNull(cut.Find("#mio"));
        Assert.Empty(cut.FindAll("svg"));
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_GoToLinkWithoutDuplicating()
    {
        var cut = Render<EmailAttachment>(p => p
            .Add(c => c.Name, "a").Add(c => c.Href, "/x").Add(c => c.Class, "mia p4b-email-attachment")
            .AddUnmatched("data-prueba", "a"));

        cut.Find("a[data-prueba=a]").ShouldHaveClasses("p4b-email-attachment", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributesWithoutHref_GoToSpan()
    {
        var cut = Render<EmailAttachment>(p => p
            .Add(c => c.Name, "a").Add(c => c.Class, "mia").AddUnmatched("data-prueba", "a"));

        cut.Find("span[data-prueba=a]").ShouldHaveClasses("p4b-email-attachment", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void StaticSsr_LinkStillWorks()
    {
        UsarStaticSsr();

        var cut = Render<EmailAttachment>(p => p.Add(c => c.Name, "a").Add(c => c.Href, "/x"));

        var enlace = cut.Find("a");
        Assert.Equal("/x", enlace.GetAttribute("href"));
        Assert.False(enlace.HasAttribute("disabled"));
    }
}
