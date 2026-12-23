using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class EmailViewTests : Ph4BlazorTestContext
{
    private static readonly DateTimeOffset Momento = new(2026, 3, 5, 14, 30, 0, TimeSpan.Zero);

    [Fact]
    public void Render_WithHeader_RendersSubjectSenderAddressAndRecipients()
    {
        var cut = Render<EmailView>(p => p
            .Add(c => c.Subject, "Reunión")
            .Add(c => c.Sender, "Laura Ortega")
            .Add(c => c.SenderAddress, "laura@example.com")
            .Add(c => c.Recipients, "yo@example.com")
            .AddChildContent("<p id=\"cuerpo\">Hola</p>"));

        var articulo = cut.Find("article");
        articulo.ShouldHaveClasses("p4b-email-view");
        var asunto = cut.Find("h2");
        Assert.Equal("Reunión", asunto.TextContent);
        Assert.Equal(asunto.Id, articulo.GetAttribute("aria-labelledby"));
        Assert.Contains("Laura Ortega", cut.Find(".fw-semibold").TextContent);
        Assert.Contains("<laura@example.com>", cut.Find(".fw-semibold").TextContent);
        Assert.Equal("Para: yo@example.com", cut.Find(".small.mb-0").TextContent);
        Assert.Equal("Hola", cut.Find(".p4b-email-view-body #cuerpo").TextContent);
        Assert.NotNull(cut.Find(".avatar"));
    }

    [Fact]
    public void Render_Avatar_IsDecorative()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Sender, "Laura"));

        cut.Find(".avatar").ShouldHaveAria("hidden", "true");
    }

    [Fact]
    public void Render_WithEnglishUs_RecipientsPrefixIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<EmailView>(p => p.Add(c => c.Recipients, "yo@example.com"));

        Assert.Equal("To: yo@example.com", cut.Find(".small.mb-0").TextContent);
    }

    [Fact]
    public void Render_WithToText_UsesCustomPrefix()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Recipients, "a").Add(c => c.ToText, "Dest.:"));

        Assert.Equal("Dest.: a", cut.Find(".small.mb-0").TextContent);
    }

    [Fact]
    public void Render_WithoutAddressOrRecipients_NoSuchElements()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Sender, "Laura"));

        Assert.Empty(cut.FindAll(".ms-1"));
        Assert.Empty(cut.FindAll(".small.mb-0"));
    }

    [Fact]
    public void Render_WithSubjectContent_ReplacesSubject()
    {
        var cut = Render<EmailView>(p => p
            .Add(c => c.Subject, "Texto").Add(c => c.SubjectContent, "<em>Rico</em>"));

        Assert.Equal("Rico", cut.Find("h2 em").TextContent);
    }

    [Fact]
    public void Render_WithTimestamp_RendersTimeWithIsoDatetimeAndCultureDate()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<EmailView>(p => p.Add(c => c.Timestamp, Momento));

        var tiempo = cut.Find("time");
        Assert.Equal("2026-03-05T14:30:00.0000000+00:00", tiempo.GetAttribute("datetime"));
        Assert.Equal("5/3/2026 14:30", tiempo.TextContent);
    }

    [Fact]
    public void Render_WithTimestampAndDate_DateTextWinsInsideTime()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Timestamp, Momento).Add(c => c.Date, "hace 2 horas"));

        Assert.Equal("hace 2 horas", cut.Find("time").TextContent);
    }

    [Fact]
    public void Render_OnlyDate_RendersTextWithoutTimeTag()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Date, "ayer"));

        Assert.Empty(cut.FindAll("time"));
        Assert.Equal("ayer", cut.Find(".flex-shrink-0.small").TextContent);
    }

    [Fact]
    public void Render_WithoutDate_NoDate()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Sender, "Laura"));

        Assert.Empty(cut.FindAll("time"));
    }

    [Fact]
    public void Render_WithAttachments_RendersSectionWithLocalizedTitleAndList()
    {
        var cut = Render<EmailView>(p => p
            .Add(c => c.Subject, "Con adjuntos")
            .Add(c => c.Attachments, "<li id=\"a1\">uno</li>"));

        var seccion = cut.Find("section");
        var titulo = seccion.QuerySelector("h3")!;
        Assert.Equal("Adjuntos", titulo.TextContent);
        Assert.Equal(titulo.Id, seccion.GetAttribute("aria-labelledby"));
        Assert.Equal("uno", seccion.QuerySelector("ul #a1")!.TextContent);
    }

    [Fact]
    public void Render_WithAttachmentsInEnglishUs_TitleIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<EmailView>(p => p.Add(c => c.Attachments, "<li>x</li>"));

        Assert.Equal("Attachments", cut.Find("section h3").TextContent);
    }

    [Fact]
    public void Render_WithAttachmentsText_UsesCustomTitle()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Attachments, "<li>x</li>").Add(c => c.AttachmentsText, "Ficheros"));

        Assert.Equal("Ficheros", cut.Find("section h3").TextContent);
    }

    [Fact]
    public void Render_WithoutAttachments_NoSection()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Subject, "Sin adjuntos"));

        Assert.Empty(cut.FindAll("section"));
    }

    [Fact]
    public void Render_WithEmailAttachment_SizeRendersFormatted()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<EmailView>(p => p.Add(c => c.Attachments, b =>
        {
            b.OpenComponent<EmailAttachment>(0);
            b.AddAttribute(1, nameof(EmailAttachment.Name), "informe.pdf");
            b.AddAttribute(2, nameof(EmailAttachment.Size), (long?)2_516_582L);
            b.CloseComponent();
        }));

        Assert.Equal("2,4 MB", cut.Find("section li .small").TextContent);
    }

    [Fact]
    public void Render_WithToolbarAndFooter_RendersThem()
    {
        var cut = Render<EmailView>(p => p
            .Add(c => c.ToolbarContent, "<button id=\"responder\">Responder</button>")
            .Add(c => c.FooterContent, "<button id=\"reenviar\">Reenviar</button>"));

        Assert.Equal("Responder", cut.Find("article > .mb-3 #responder").TextContent);
        Assert.Equal("Reenviar", cut.Find("article > .border-top #reenviar").TextContent);
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<EmailView>(p => p
            .Add(c => c.Class, "mia p4b-email-view").AddUnmatched("data-prueba", "v"));

        cut.Find("[data-prueba=v]").ShouldHaveClasses("p4b-email-view", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithAvatarSrc_RendersDecorativeImage()
    {
        var cut = Render<EmailView>(p => p.Add(c => c.Sender, "Laura").Add(c => c.AvatarSrc, "/img/l.png"));

        var imagen = cut.Find(".avatar img");
        Assert.Equal("/img/l.png", imagen.GetAttribute("src"));
        Assert.Equal(string.Empty, imagen.GetAttribute("alt"));
    }

    [Fact]
    public void StaticSsr_RendersSameMarkupWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<EmailView>(p => p.Add(c => c.Subject, "Asunto"));

        Assert.Equal("Asunto", cut.Find("h2").TextContent);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractive()
    {
        UsarPrerender();

        var cut = Render<EmailView>(p => p.Add(c => c.Subject, "Asunto").SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal("Asunto", cut.Find("h2").TextContent);
    }
}
