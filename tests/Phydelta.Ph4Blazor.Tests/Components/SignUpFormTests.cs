namespace Phydelta.Ph4Blazor.Tests.Components;

public class SignUpFormTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_FieldsWithPasswordsInTwoColumnsAndTerms()
    {
        var cut = Render<SignUpForm>();

        Assert.Equal("Crear cuenta", cut.Find("h1").TextContent);
        Assert.Equal("Input.Name", cut.Find("#signup-name").GetAttribute("name"));
        Assert.Equal("Input.Email", cut.Find("#signup-email").GetAttribute("name"));
        var columnas = cut.FindAll(".row.g-3.mb-3 > .col-sm-6");
        Assert.Equal(2, columnas.Count);
        Assert.Equal("Input.Password", columnas[0].QuerySelector("input")!.GetAttribute("name"));
        Assert.Equal("new-password", columnas[0].QuerySelector("input")!.GetAttribute("autocomplete"));
        Assert.Equal("Input.ConfirmPassword", columnas[1].QuerySelector("input")!.GetAttribute("name"));
        Assert.Equal("Input.AcceptTerms", cut.Find("#signup-acceptterms").GetAttribute("name"));
        Assert.Equal("Acepto los términos y la política de privacidad", cut.Find("label[for=signup-acceptterms]").TextContent.Trim());
        Assert.Equal("Crear cuenta", cut.Find("button[type=submit]").TextContent);
    }

    [Fact]
    public void Render_WithTermsAndSignInHref_OwnLabelAndLink()
    {
        var cut = Render<SignUpForm>(p => p
            .Add(x => x.Terms, "Acepto las <a href=\"condiciones\">condiciones</a>")
            .Add(x => x.SignInHref, "login"));

        Assert.NotNull(cut.Find("label[for=signup-acceptterms] a[href=condiciones]"));
        Assert.Equal("Iniciar sesión con una cuenta existente", cut.Find("a[href=login]").TextContent);
    }

    [Fact]
    public void Render_WithoutTerms_NoCheckbox()
    {
        var cut = Render<SignUpForm>(p => p.Add(x => x.ShowTerms, false));

        Assert.Empty(cut.FindAll("input[type=checkbox]"));
    }

    [Fact]
    public void Submit_DifferentPasswordsAndNoTerms_ErrorsAndDoesNotSend()
    {
        var enviado = false;
        var cut = Render<SignUpForm>(p => p.Add(x => x.OnValidSubmit, (SignUpModel _) => enviado = true));

        cut.Find("#signup-name").Change("Ana");
        cut.Find("#signup-email").Change("ana@ejemplo.com");
        cut.Find("#signup-password").Change("uno");
        cut.Find("#signup-confirmpassword").Change("dos");
        cut.Find("form").Submit();

        Assert.False(enviado);
        Assert.Equal("Las contraseñas no coinciden.", cut.Find("#signup-confirmpassword-error").TextContent);
        Assert.Equal("Tienes que aceptar los términos.", cut.Find("#signup-acceptterms-error").TextContent);
        Assert.Equal("true", cut.Find("#signup-acceptterms").GetAttribute("aria-invalid"));
    }

    [Fact]
    public void Submit_ValidData_CallsOnValidSubmit()
    {
        SignUpModel? recibido = null;
        var cut = Render<SignUpForm>(p => p.Add(x => x.OnValidSubmit, (SignUpModel m) => recibido = m));

        cut.Find("#signup-name").Change("Ana");
        cut.Find("#signup-email").Change("ana@ejemplo.com");
        cut.Find("#signup-password").Change("clave");
        cut.Find("#signup-confirmpassword").Change("clave");
        cut.Find("#signup-acceptterms").Change(true);
        cut.Find("form").Submit();

        Assert.NotNull(recibido);
        Assert.Equal("Ana", recibido.Name);
        Assert.True(recibido.AcceptTerms);
    }

    [Fact]
    public void Render_WithClass_AddsToForm()
    {
        var cut = Render<SignUpForm>(p => p.Add(x => x.Class, "registro"));

        cut.Find("form").ShouldHaveClasses("registro");
    }
}
