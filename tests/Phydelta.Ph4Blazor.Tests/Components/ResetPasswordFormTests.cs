namespace Phydelta.Ph4Blazor.Tests.Components;

public class ResetPasswordFormTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_TwoPasswordsWithoutEmailOrCode()
    {
        var cut = Render<ResetPasswordForm>();

        Assert.Equal("Nueva contraseña", cut.Find("h1").TextContent);
        Assert.Empty(cut.FindAll("input[type=email]"));
        Assert.Empty(cut.FindAll("input[type=hidden]"));
        Assert.Equal("Input.Password", cut.Find("#reset-password-password").GetAttribute("name"));
        Assert.Equal("Input.ConfirmPassword", cut.Find("#reset-password-confirmpassword").GetAttribute("name"));
        cut.Find("label[for=reset-password-password]").ShouldHaveClasses("visually-hidden");
        Assert.Equal("Guardar contraseña", cut.Find("button[type=submit]").TextContent);
    }

    [Fact]
    public void Render_WithCodeAndShowEmail_HiddenFieldAndEmail()
    {
        var cut = Render<ResetPasswordForm>(p => p
            .Add(x => x.Model, new ResetPasswordModel { Code = "abc" })
            .Add(x => x.ShowEmail, true));

        var oculto = cut.Find("input[type=hidden][name='Input.Code']");
        Assert.Equal("abc", oculto.GetAttribute("value"));
        Assert.Equal("Input.Email", cut.Find("#reset-password-email").GetAttribute("name"));
    }

    [Fact]
    public void Submit_Different_ErrorOnConfirmation()
    {
        var cut = Render<ResetPasswordForm>();

        cut.Find("#reset-password-password").Change("uno");
        cut.Find("#reset-password-confirmpassword").Change("dos");
        cut.Find("form").Submit();

        Assert.Equal("Las contraseñas no coinciden.", cut.Find("#reset-password-confirmpassword-error").TextContent);
        Assert.Equal("reset-password-confirmpassword-error", cut.Find("#reset-password-confirmpassword").GetAttribute("aria-describedby"));
    }

    [Fact]
    public void Submit_Equal_CallsOnValidSubmitWithCode()
    {
        ResetPasswordModel? recibido = null;
        var cut = Render<ResetPasswordForm>(p => p
            .Add(x => x.Model, new ResetPasswordModel { Code = "abc" })
            .Add(x => x.OnValidSubmit, (ResetPasswordModel m) => recibido = m));

        cut.Find("#reset-password-password").Change("clave");
        cut.Find("#reset-password-confirmpassword").Change("clave");
        cut.Find("form").Submit();

        Assert.Equal("abc", recibido?.Code);
    }
}
