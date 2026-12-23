namespace Phydelta.Ph4Blazor.Tests.Components;

public class ForgotPasswordFormTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_FieldAndButtonInlineWithHiddenLabel()
    {
        var cut = Render<ForgotPasswordForm>();

        Assert.Equal("¿Has olvidado tu contraseña?", cut.Find("h1").TextContent);
        var label = cut.Find("label[for=forgot-password-email]");
        label.ShouldHaveClasses("visually-hidden");
        var fila = cut.Find("div.d-flex.align-items-center.mb-5");
        var campo = fila.QuerySelector("input")!;
        Assert.Equal("Input.Email", campo.GetAttribute("name"));
        campo.ShouldHaveClasses("form-control", "flex-1");
        var boton = fila.QuerySelector("button[type=submit]")!;
        boton.ShouldHaveClasses("btn", "btn-primary", "ms-2");
        Assert.Equal("Enviar", boton.TextContent);
        Assert.NotNull(boton.QuerySelector("svg[aria-hidden=true]"));
    }

    [Fact]
    public void Render_WithHelpHref_HelpLink()
    {
        var cut = Render<ForgotPasswordForm>(p => p.Add(x => x.HelpHref, "ayuda"));

        Assert.Equal("¿Sigues teniendo problemas?", cut.Find("a[href=ayuda]").TextContent);
    }

    [Fact]
    public void Submit_InvalidEmail_ErrorBelowRow()
    {
        var cut = Render<ForgotPasswordForm>();

        cut.Find("input").Change("no-es-un-email");
        cut.Find("form").Submit();

        Assert.Equal("El email no es válido.", cut.Find("#forgot-password-email-error").TextContent);
        cut.Find("input").ShouldHaveClasses("is-invalid");
    }

    [Fact]
    public void Submit_ValidEmail_CallsOnValidSubmit()
    {
        ForgotPasswordModel? recibido = null;
        var cut = Render<ForgotPasswordForm>(p => p.Add(x => x.OnValidSubmit, (ForgotPasswordModel m) => recibido = m));

        cut.Find("input").Change("ana@ejemplo.com");
        cut.Find("form").Submit();

        Assert.Equal("ana@ejemplo.com", recibido?.Email);
    }
}
