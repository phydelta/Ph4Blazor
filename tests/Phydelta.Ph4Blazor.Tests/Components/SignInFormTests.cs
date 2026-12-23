using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class SignInFormTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_HeaderFieldsOptionsAndButton()
    {
        var cut = Render<SignInForm>();

        var cabecera = cut.Find("div.text-center.mb-7");
        Assert.Equal("Iniciar sesión", cabecera.QuerySelector("h1.h3.text-body-highlight")!.TextContent);
        Assert.Equal("Accede a tu cuenta", cabecera.QuerySelector("p.text-body-tertiary")!.TextContent);

        var email = cut.Find("input#signin-email");
        Assert.Equal("Input.Email", email.GetAttribute("name"));
        Assert.Equal("email", email.GetAttribute("type"));
        Assert.Equal("username", email.GetAttribute("autocomplete"));
        email.ShouldHaveClasses("form-control", "form-icon-input").ShouldHaveNoDuplicateClasses();
        Assert.Equal("Email", cut.Find("label[for=signin-email]").TextContent);
        Assert.NotNull(cut.Find(".form-icon-container > span.form-icon[aria-hidden=true] svg"));

        var clave = cut.Find("input#signin-password");
        Assert.Equal("Input.Password", clave.GetAttribute("name"));
        Assert.Equal("password", clave.GetAttribute("type"));
        Assert.Equal("current-password", clave.GetAttribute("autocomplete"));
        clave.ShouldHaveClasses("form-control", "form-icon-input", "pe-6");

        var recordar = cut.Find("input#signin-rememberme");
        Assert.Equal("Input.RememberMe", recordar.GetAttribute("name"));
        Assert.Equal("checkbox", recordar.GetAttribute("type"));
        Assert.Equal("Recordarme", cut.Find("label[for=signin-rememberme]").TextContent);

        var enviar = cut.Find("button[type=submit]");
        enviar.ShouldHaveClasses("btn", "btn-primary", "w-100", "mb-3");
        Assert.Equal("Iniciar sesión", enviar.TextContent);
        Assert.Empty(cut.FindAll("a"));
    }

    [Fact]
    public void Render_WithLinks_ForgotAndCreateAccount()
    {
        var cut = Render<SignInForm>(p => p
            .Add(x => x.ForgotPasswordHref, "cuenta/olvido")
            .Add(x => x.SignUpHref, "cuenta/registro"));

        var olvido = cut.Find("a[href='cuenta/olvido']");
        olvido.ShouldHaveClasses("fs-9", "fw-semibold");
        Assert.Equal("¿Has olvidado tu contraseña?", olvido.TextContent);
        var registro = cut.Find("div.text-center > a[href='cuenta/registro']");
        registro.ShouldHaveClasses("fs-9", "fw-bold");
        Assert.Equal("Crear una cuenta", registro.TextContent);
    }

    [Fact]
    public void Render_WithoutRememberOrForgot_NoOptionsRow()
    {
        var cut = Render<SignInForm>(p => p.Add(x => x.ShowRememberMe, false));

        Assert.Empty(cut.FindAll(".flex-between-center"));
        Assert.Empty(cut.FindAll("input[type=checkbox]"));
    }

    [Fact]
    public void Render_WithOwnTexts_UsesThem()
    {
        var cut = Render<SignInForm>(p => p
            .Add(x => x.Title, "Entrar")
            .Add(x => x.Subtitle, "")
            .Add(x => x.SubmitText, "Acceder")
            .Add(x => x.EmailLabel, "Usuario")
            .Add(x => x.EmailPlaceholder, ""));

        Assert.Equal("Entrar", cut.Find("h1").TextContent);
        Assert.Empty(cut.FindAll("p.text-body-tertiary"));
        Assert.Equal("Acceder", cut.Find("button[type=submit]").TextContent);
        Assert.Equal("Usuario", cut.Find("label[for=signin-email]").TextContent);
        Assert.False(cut.Find("#signin-email").HasAttribute("placeholder"));
    }

    [Fact]
    public void Render_WithHeaderAndFooter_ReplaceDefaults()
    {
        var cut = Render<SignInForm>(p => p
            .Add(x => x.HeaderContent, "<h1 id=\"propio\">Hola</h1>")
            .Add(x => x.SignUpHref, "registro")
            .Add(x => x.FooterContent, "<p id=\"pie\">pie</p>"));

        Assert.Single(cut.FindAll("h1"));
        Assert.NotNull(cut.Find("#propio"));
        Assert.NotNull(cut.Find("form #pie"));
        Assert.Empty(cut.FindAll("a[href=registro]"));
    }

    [Fact]
    public void Render_WithProviders_RendersThemWithSeparator()
    {
        var cut = Render<SignInForm>(p => p.Add(x => x.Providers, "<a id=\"google\" href=\"#\">Google</a>"));

        Assert.NotNull(cut.Find("div.d-grid.gap-3 > #google"));
        Assert.NotNull(cut.Find("div.position-relative > hr.bg-body-secondary.mt-5.mb-4"));
        var texto = cut.Find(".divider-content-center");
        Assert.Equal("o usa tu email", texto.TextContent);
        texto.ShouldNotHaveClasses("bg-body-emphasis");
    }

    [Fact]
    public void Render_WithProvidersInCard_SeparatorBackgroundLikeCard()
    {
        var cut = Render<AuthLayout>(p => p
            .Add(x => x.Variant, AuthLayoutVariant.Card)
            .AddChildContent<SignInForm>(f => f.Add(x => x.Providers, "<a href=\"#\">Google</a>")));

        cut.Find(".divider-content-center").ShouldHaveClasses("bg-body-emphasis");
    }

    [Fact]
    public void Render_WithoutProviders_NoSeparator()
    {
        var cut = Render<SignInForm>();

        Assert.Empty(cut.FindAll(".divider-content-center"));
        Assert.Empty(cut.FindAll("hr"));
    }

    [Fact]
    public void Render_WithMessage_AlertWithAlertRole()
    {
        var cut = Render<SignInForm>(p => p.Add(x => x.Message, "Credenciales no válidas."));

        var alerta = cut.Find("form div[role=alert]");
        alerta.ShouldHaveClasses("alert");
        Assert.Contains("danger", alerta.GetAttribute("class"), StringComparison.Ordinal);
        Assert.Equal("Credenciales no válidas.", alerta.TextContent.Trim());
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_GoToForm()
    {
        var cut = Render<SignInForm>(p => p
            .Add(x => x.Id, "acceso")
            .Add(x => x.Class, "mi-form")
            .Add(x => x.Style, "max-width: 20rem")
            .AddUnmatched("data-prueba", "1"));

        var form = cut.Find("form");
        Assert.Equal("acceso", form.Id);
        form.ShouldHaveClasses("mi-form");
        Assert.Equal("max-width: 20rem", form.GetAttribute("style"));
        Assert.Equal("1", form.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_WithModelNameAndFormName_FieldNamesAndIds()
    {
        var cut = Render<SignInForm>(p => p.Add(x => x.ModelName, "Login").Add(x => x.FormName, "acceso"));

        Assert.Equal("Login.Email", cut.Find("#acceso-email").GetAttribute("name"));
        Assert.Equal("Login.Password", cut.Find("#acceso-password").GetAttribute("name"));
    }

    [Fact]
    public void Submit_ValidData_CallsOnValidSubmitWithModel()
    {
        var modelo = new SignInModel();
        SignInModel? recibido = null;
        var cut = Render<SignInForm>(p => p
            .Add(x => x.Model, modelo)
            .Add(x => x.OnValidSubmit, (SignInModel m) => recibido = m));

        cut.Find("#signin-email").Change("ana@ejemplo.com");
        cut.Find("#signin-password").Change("secreta");
        cut.Find("#signin-rememberme").Change(true);
        cut.Find("form").Submit();

        Assert.Same(modelo, recibido);
        Assert.Equal("ana@ejemplo.com", modelo.Email);
        Assert.Equal("secreta", modelo.Password);
        Assert.True(modelo.RememberMe);
    }

    [Fact]
    public void Submit_WithoutModel_UsesOwnOne()
    {
        SignInModel? recibido = null;
        var cut = Render<SignInForm>(p => p.Add(x => x.OnValidSubmit, (SignInModel m) => recibido = m));

        cut.Find("#signin-email").Change("ana@ejemplo.com");
        cut.Find("#signin-password").Change("secreta");
        cut.Find("form").Submit();

        Assert.NotNull(recibido);
        Assert.Equal("ana@ejemplo.com", recibido.Email);
    }

    [Fact]
    public void Submit_Empty_MarksErrorsWithAriaAndDoesNotSend()
    {
        var enviado = false;
        var cut = Render<SignInForm>(p => p.Add(x => x.OnValidSubmit, (SignInModel _) => enviado = true));

        cut.Find("form").Submit();

        Assert.False(enviado);
        var email = cut.Find("#signin-email");
        email.ShouldHaveClasses("is-invalid");
        Assert.Equal("true", email.GetAttribute("aria-invalid"));
        Assert.Equal("signin-email-error", email.GetAttribute("aria-describedby"));
        var error = cut.Find("#signin-email-error");
        error.ShouldHaveClasses("invalid-feedback", "d-block");
        Assert.Equal("Escribe tu email.", error.TextContent);
        cut.Find("#signin-password").ShouldHaveClasses("is-invalid");
        Assert.Equal("signin-password-error", cut.Find("#signin-password").GetAttribute("aria-describedby"));
        Assert.Equal("Escribe tu contraseña.", cut.Find("#signin-password-error").TextContent);
    }

    [Fact]
    public void Change_FixesField_RemovesError()
    {
        var cut = Render<SignInForm>();
        cut.Find("form").Submit();

        cut.Find("#signin-email").Change("ana@ejemplo.com");

        cut.Find("#signin-email").ShouldNotHaveClasses("is-invalid");
        Assert.False(cut.Find("#signin-email").HasAttribute("aria-invalid"));
        Assert.Empty(cut.FindAll("#signin-email-error"));
    }

    [Fact]
    public void Render_NewModel_RenewsContextAndItsErrors()
    {
        var cut = Render<SignInForm>(p => p.Add(x => x.Model, new SignInModel()));
        cut.Find("form").Submit();
        Assert.NotEmpty(cut.FindAll(".invalid-feedback"));

        cut.Render(p => p.Add(x => x.Model, new SignInModel { Email = "x@y.z" }));

        Assert.Empty(cut.FindAll(".invalid-feedback"));
        Assert.Equal("x@y.z", cut.Find("#signin-email").GetAttribute("value"));
    }

    [Fact]
    public void Render_StaticSsr_PlainFormWithoutShowButton()
    {
        UsarStaticSsr();

        var cut = Render<SignInForm>();

        Assert.Single(cut.FindAll("button"));
        Assert.Equal("submit", cut.Find("button").GetAttribute("type"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Prerender_SameMarkupAsInteractive()
    {
        UsarPrerender();

        var cut = Render<SignInForm>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal(2, cut.FindAll("button").Count);
        Assert.Empty(JSInterop.Invocations);
    }
}
