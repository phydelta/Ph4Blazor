using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class ChatComposerTests : Ph4BlazorTestContext
{
    private static IElement Campo(IRenderedComponent<ChatComposer> cut) => cut.Find("input[type=text]");

    private static IElement Enviar(IRenderedComponent<ChatComposer> cut) => cut.Find("button[type=submit]");

    [Fact]
    public void Render_Default_RendersFormFieldAndButtonWithLocalizedNames()
    {
        var cut = Render<ChatComposer>();

        cut.Find("form").ShouldHaveClasses("p4b-chat-composer");
        var campo = Campo(cut);
        campo.ShouldHaveAria("label", "Mensaje");
        Assert.Equal("Escribe un mensaje…", campo.GetAttribute("placeholder"));
        Assert.Equal("off", campo.GetAttribute("autocomplete"));
        Assert.False(campo.HasAttribute("maxlength"));
        var enviar = Enviar(cut);
        enviar.ShouldHaveAria("label", "Enviar");
        Assert.Equal("Enviar", enviar.GetAttribute("title"));
        Assert.NotNull(enviar.QuerySelector("svg[aria-hidden=true]"));
        Assert.True(enviar.HasAttribute("disabled"));
    }

    [Fact]
    public void Render_WithEnglishUs_TextsAreTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<ChatComposer>();

        Campo(cut).ShouldHaveAria("label", "Message");
        Assert.Equal("Write a message…", Campo(cut).GetAttribute("placeholder"));
        Enviar(cut).ShouldHaveAria("label", "Send");
    }

    [Fact]
    public void Render_WithCustomTexts_ReplaceDefaults()
    {
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.Placeholder, "Dime algo")
            .Add(c => c.AriaLabel, "Redactar")
            .Add(c => c.SendLabel, "Mandar"));

        Assert.Equal("Dime algo", Campo(cut).GetAttribute("placeholder"));
        Campo(cut).ShouldHaveAria("label", "Redactar");
        Enviar(cut).ShouldHaveAria("label", "Mandar");
    }

    [Fact]
    public void Render_WithSendIconAndActions_RendersThem()
    {
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.SendIcon, "<i id=\"avion\"></i>")
            .Add(c => c.ActionsContent, "<button type=\"button\" id=\"adjuntar\">Adjuntar</button>"));

        Assert.NotNull(Enviar(cut).QuerySelector("#avion"));
        Assert.Null(Enviar(cut).QuerySelector("svg"));
        Assert.Equal("Adjuntar", cut.Find("#adjuntar").TextContent);
    }

    [Fact]
    public void Render_WithMaxLength_RendersAttribute()
    {
        var cut = Render<ChatComposer>(p => p.Add(c => c.MaxLength, 20));

        Assert.Equal("20", Campo(cut).GetAttribute("maxlength"));
    }

    [Fact]
    public void Render_WithShowEmojiPickerFalse_DoesNotRenderEmojiPicker()
    {
        var cut = Render<ChatComposer>(p => p.Add(c => c.ShowEmojiPicker, false));

        Assert.Empty(cut.FindAll(".p4b-emoji-picker-toggle"));
    }

    [Fact]
    public void Render_WithShowEmojiPicker_RendersPickerWithEmojiName()
    {
        DesplegableJs.Configurar(JSInterop);

        var cut = Render<ChatComposer>(p => p.Add(c => c.EmojiLabel, "Emoji"));

        cut.Find(".p4b-emoji-picker-toggle").ShouldHaveAria("label", "Emoji");
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.Class, "mia p4b-chat-composer").AddUnmatched("data-prueba", "c"));

        cut.Find("[data-prueba=c]").ShouldHaveClasses("p4b-chat-composer", "mia").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Input_WithText_EnablesSendButton()
    {
        var cut = Render<ChatComposer>();

        Campo(cut).Input("hola");

        Assert.False(Enviar(cut).HasAttribute("disabled"));
        Assert.Equal("hola", Campo(cut).GetAttribute("value"));
    }

    [Fact]
    public void Submit_WithTextAndSpaces_RaisesOnSendTrimmedAndClearsField()
    {
        var enviados = new List<string>();
        var cut = Render<ChatComposer>(p => p.Add(c => c.OnSend, (string t) => enviados.Add(t)));
        Campo(cut).Input("  hola mundo  ");

        cut.Find("form").Submit();

        Assert.Equal(["hola mundo"], enviados);
        Assert.Equal(string.Empty, Campo(cut).GetAttribute("value") ?? string.Empty);
        Assert.True(Enviar(cut).HasAttribute("disabled"));
    }

    [Fact]
    public void Submit_Empty_DoesNotRaiseOnSend()
    {
        var veces = 0;
        var cut = Render<ChatComposer>(p => p.Add(c => c.OnSend, (string _) => veces++));

        cut.Find("form").Submit();

        Assert.Equal(0, veces);
    }

    [Fact]
    public void Submit_OnlySpaces_DoesNotRaiseOnSend()
    {
        var veces = 0;
        var cut = Render<ChatComposer>(p => p.Add(c => c.OnSend, (string _) => veces++));
        Campo(cut).Input("    ");

        cut.Find("form").Submit();

        Assert.Equal(0, veces);
        Assert.True(Enviar(cut).HasAttribute("disabled"));
    }

    [Fact]
    public void Click_OnSend_WithTextRaisesOnSend()
    {
        var enviados = new List<string>();
        var cut = Render<ChatComposer>(p => p.Add(c => c.OnSend, (string t) => enviados.Add(t)));
        Campo(cut).Input("hola");

        Enviar(cut).Click();

        Assert.Equal(["hola"], enviados);
    }

    [Fact]
    public void Bind_Value_NotifiesEachChangeAndSyncsWithParent()
    {
        var valor = string.Empty;
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.Value, valor)
            .Add(c => c.ValueChanged, (string v) => valor = v));

        Campo(cut).Input("abc");
        Assert.Equal("abc", valor);

        cut.Render(p => p.Add(c => c.Value, "desde el padre").Add(c => c.ValueChanged, (string v) => valor = v));
        Assert.Equal("desde el padre", Campo(cut).GetAttribute("value"));
    }

    [Fact]
    public void Submit_WithBoundValue_ClearsParentValue()
    {
        var valor = "listo";
        var enviados = new List<string>();
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.Value, valor)
            .Add(c => c.ValueChanged, (string v) => valor = v)
            .Add(c => c.OnSend, (string t) => enviados.Add(t)));

        cut.Find("form").Submit();

        Assert.Equal(["listo"], enviados);
        Assert.Equal(string.Empty, valor);
    }

    [Fact]
    public void Input_ExceedingMaxLength_TrimsText()
    {
        var valor = string.Empty;
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.MaxLength, 5)
            .Add(c => c.Value, valor)
            .Add(c => c.ValueChanged, (string v) => valor = v));

        Campo(cut).Input("1234567890");

        Assert.Equal("12345", valor);
    }

    [Fact]
    public void Emoji_WithMaxLengthNotFittingWhole_NotInsertedOrHalfEmojiNotified()
    {
        DesplegableJs.Configurar(JSInterop);
        var notificados = new List<string>();
        var valor = string.Empty;
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.MaxLength, 10)
            .Add(c => c.Value, valor)
            .Add(c => c.ValueChanged, (string v) => { valor = v; notificados.Add(v); }));
        Campo(cut).Input("123456789");
        notificados.Clear();

        cut.Find(".p4b-emoji-picker-toggle").Click();
        cut.Find(".p4b-emoji-picker-item").Click();

        Assert.Equal("123456789", valor);
        Assert.Equal("123456789", Campo(cut).GetAttribute("value"));
        Assert.Empty(notificados);
    }

    [Fact]
    public void Emoji_WithMaxLengthFittingWhole_IsInserted()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Render<ChatComposer>(p => p.Add(c => c.MaxLength, 10));
        Campo(cut).Input("12345678");

        cut.Find(".p4b-emoji-picker-toggle").Click();
        cut.Find(".p4b-emoji-picker-item").Click();

        Assert.Equal("12345678😀", Campo(cut).GetAttribute("value"));
    }

    [Fact]
    public void Input_ExceedingMaxLengthWithEmojiAtCut_TrimsBeforeEmojiWithoutOrphanSurrogate()
    {
        var valor = string.Empty;
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.MaxLength, 5)
            .Add(c => c.Value, valor)
            .Add(c => c.ValueChanged, (string v) => valor = v));

        Campo(cut).Input("abcd😀😀");

        Assert.Equal("abcd", valor);
        Assert.False(char.IsHighSurrogate(valor[^1]));
    }

    [Fact]
    public void Emoji_OnPick_AppendsToText()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Render<ChatComposer>();
        Campo(cut).Input("hola ");

        cut.Find(".p4b-emoji-picker-toggle").Click();
        cut.Find(".p4b-emoji-picker-item").Click();

        Assert.Equal("hola 😀", Campo(cut).GetAttribute("value"));
        Assert.False(Enviar(cut).HasAttribute("disabled"));
    }

    [Fact]
    public void Disabled_DisablesFieldButtonsAndDoesNotSend()
    {
        DesplegableJs.Configurar(JSInterop);
        var veces = 0;
        var cut = Render<ChatComposer>(p => p
            .Add(c => c.Disabled, true).Add(c => c.Value, "x").Add(c => c.ValueChanged, (string _) => { })
            .Add(c => c.OnSend, (string _) => veces++));

        Assert.True(Campo(cut).HasAttribute("disabled"));
        Assert.True(Enviar(cut).HasAttribute("disabled"));
        Assert.True(cut.Find(".p4b-emoji-picker-toggle").HasAttribute("disabled"));
        cut.Find("form").Submit();
        Assert.Equal(0, veces);
    }

    [Fact]
    public void StaticSsr_DisablesFieldAndButtonsWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<ChatComposer>();

        Assert.True(Campo(cut).HasAttribute("disabled"));
        Assert.True(Enviar(cut).HasAttribute("disabled"));
        Assert.True(cut.Find(".p4b-emoji-picker-toggle").HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveAndNothingDisabledExceptEmptySend()
    {
        UsarPrerender();

        var cut = Render<ChatComposer>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.False(Campo(cut).HasAttribute("disabled"));
        Assert.False(cut.Find(".p4b-emoji-picker-toggle").HasAttribute("disabled"));
        Assert.True(Enviar(cut).HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }
}
