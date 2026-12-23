using System.Globalization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Tests.Components;

namespace Phydelta.Ph4Blazor.Tests.Localization;

/// <summary>
/// <see cref="Ph4Culture"/> (#74, ADR-007 "Local culture"): the components inside it use its culture for
/// texts, formats and validation; outside it they follow the current culture.
/// </summary>
public class Ph4CultureTests : Ph4BlazorTestContext
{
    private static string Spinner(IRenderedComponent<CulturaLocalDePrueba> cut, string contenedor) =>
        cut.Find($"#{contenedor} > [role=status] > .visually-hidden").TextContent;

    [Theory]
    [InlineData("es-ES", "en", "Loading...")]
    [InlineData("en-US", "es", "Cargando...")]
    [InlineData("es-ES", "en-GB", "Loading...")]
    public void Spinner_InsidePhoenixCulture_UsesItsCulture(string actual, string local, string esperado)
    {
        using var _ = new CulturaDePrueba(actual);

        var cut = Render<Ph4Culture>(p => p.Add(x => x.Culture, local).AddChildContent<Spinner>());

        Assert.Equal(esperado, cut.Find(".visually-hidden").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "Cargando...")]
    [InlineData("en-US", "Loading...")]
    public void Outside_KeepsCurrentCulture(string actual, string fuera)
    {
        using var _ = new CulturaDePrueba(actual);

        var cut = Render<CulturaLocalDePrueba>(p => p.Add(x => x.Cultura, "en"));

        Assert.Equal(fuera, Spinner(cut, "fuera"));
        Assert.Equal("Loading...", Spinner(cut, "dentro"));
    }

    [Fact]
    public void WithoutCulture_ChangesNothing()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<CulturaLocalDePrueba>();

        Assert.Equal("Cargando...", Spinner(cut, "dentro"));
        Assert.Equal("Cargando...", Spinner(cut, "anidada"));
    }

    [Fact]
    public void Nested_InnerWins()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<CulturaLocalDePrueba>(p => p.Add(x => x.Cultura, "en").Add(x => x.Anidada, "es"));

        Assert.Equal("Loading...", Spinner(cut, "fuera"));
        Assert.Equal("Loading...", Spinner(cut, "dentro"));
        Assert.Equal("Cargando...", Spinner(cut, "anidada"));
    }

    [Fact]
    public void NestedWithoutCulture_InheritsOuter()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<CulturaLocalDePrueba>(p => p.Add(x => x.Cultura, "en"));

        Assert.Equal("Loading...", Spinner(cut, "anidada"));
    }

    [Fact]
    public void ChangeCulture_RerendersInner()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var cut = Render<CulturaLocalDePrueba>(p => p.Add(x => x.Cultura, "en"));

        cut.Render(p => p.Add(x => x.Cultura, "es"));
        Assert.Equal("Cargando...", Spinner(cut, "dentro"));

        cut.Render(p => p.Add(x => x.Cultura, "en"));
        Assert.Equal("Loading...", Spinner(cut, "dentro"));
        Assert.Equal("Cargando...", Spinner(cut, "fuera"));
    }

    [Fact]
    public void CultureInfo_TakesPriorityOverCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Render<Ph4Culture>(p => p
            .Add(x => x.Culture, "es")
            .Add(x => x.CultureInfo, CultureInfo.GetCultureInfo("en-US"))
            .AddChildContent<Spinner>());

        Assert.Equal("Loading...", cut.Find(".visually-hidden").TextContent);
    }

    [Theory]
    [InlineData("es-ES", "en", "Previous page", "Page 2", "2 more")]
    [InlineData("en-US", "es", "Página anterior", "Página 2", "2 más")]
    public void ComputedTexts_PaginationAndAvatarGroup_UseLocalCulture(
        string actual, string local, string anterior, string pagina, string mas)
    {
        using var _ = new CulturaDePrueba(actual);

        var cut = Render<CulturaLocalDePrueba>(p => p.Add(x => x.Cultura, local));

        var etiquetas = cut.FindAll("#dentro .page-link").Select(b => b.GetAttribute("aria-label")).ToArray();
        Assert.Equal(anterior, etiquetas[0]);
        Assert.Equal(pagina, etiquetas[2]);
        Assert.Contains($"\"{mas}\"", cut.Find("#dentro").InnerHtml, StringComparison.Ordinal);
    }

    [Fact]
    public void Carousel_LocalCultureFormats()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarPrerender();

        var cut = Render<Ph4Culture>(p => p
            .Add(x => x.Culture, "en")
            .AddChildContent<CarruselDePrueba>(c => c.SetAssignedRenderMode(RenderMode.InteractiveServer).Add(x => x.AriaLabel, null)));

        cut.Find(".carousel").ShouldHaveAria("label", "Carousel").ShouldHaveAria("roledescription", "carousel");
        cut.Find(".carousel-item").ShouldHaveAria("label", "1 of 3");
    }

    [Theory]
    [InlineData("es-ES", "en-US", "Notifications", "Notifications (1 unread)")]
    [InlineData("en-US", "es-ES", "Notificaciones", "Notificaciones (1 sin leer)")]
    public void NotificationDropdown_DatesAndTexts_WithLocalCulture(string actual, string local, string titulo, string campana)
    {
        using var _ = new CulturaDePrueba(actual);
        UsarPrerender();
        var momento = new DateTimeOffset(2021, 8, 7, 10, 41, 0, TimeSpan.FromHours(2));
        NotificationItem[] avisos = [new() { Id = "1", Title = "Elena Castro", Message = "Hola", Timestamp = momento }];

        var cut = Render<Ph4Culture>(p => p
            .Add(x => x.Culture, local)
            .AddChildContent<NotificationDropdown>(n => n.SetAssignedRenderMode(RenderMode.InteractiveServer).Add(x => x.Items, avisos)));

        var cultura = CultureInfo.GetCultureInfo(local);
        Assert.Equal(titulo, cut.Find("h5").TextContent);
        cut.Find(".dropdown > .nav-link").ShouldHaveAria("label", campana);
        Assert.Equal(momento.ToString("t", cultura), cut.Find("strong").TextContent);
        Assert.Contains(momento.ToString("D", cultura), cut.Find("strong").ParentElement!.TextContent, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("es-ES", "en", "Sign in", "Enter your email.", "Show password")]
    [InlineData("en-US", "es", "Iniciar sesión", "Escribe tu email.", "Mostrar contraseña")]
    public void SignInForm_TextsAndValidation_WithLocalCulture(string actual, string local, string titulo, string error, string mostrar)
    {
        using var _ = new CulturaDePrueba(actual);
        var cut = Render<Ph4Culture>(p => p.Add(x => x.Culture, local).AddChildContent<SignInForm>());

        cut.Find("form").Submit();

        Assert.Equal(titulo, cut.Find("h1").TextContent);
        Assert.Equal(error, cut.Find("#signin-email-error").TextContent);
        Assert.Equal(mostrar, cut.Find("button[aria-pressed]").GetAttribute("aria-label"));
    }

    [Fact]
    public void SignInForm_ValidationWhileTyping_WithLocalCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var cut = Render<Ph4Culture>(p => p.Add(x => x.Culture, "en").AddChildContent<SignInForm>());

        cut.Find("#signin-email").Change("no-es-un-email");

        Assert.Equal("The email is not valid.", cut.Find("#signin-email-error").TextContent);
    }

    [Fact]
    public void SignInForm_OutsidePhoenixCulture_ValidatesInCurrentCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var dentro = Render<Ph4Culture>(p => p.Add(x => x.Culture, "en").AddChildContent<SignInForm>());
        var fuera = Render<SignInForm>();

        dentro.Find("form").Submit();
        fuera.Find("form").Submit();

        Assert.Equal("Enter your email.", dentro.Find("#signin-email-error").TextContent);
        Assert.Equal("Escribe tu email.", fuera.Find("#signin-email-error").TextContent);
        // When validation finishes, no culture is left applied: the model validates in the current one.
        Assert.Equal("Escribe tu email.", ValidarSignInModel());
    }

    [Fact]
    public void SignInForm_InStaticSsr_ValidatesWithLocalCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();

        var cut = Render<Ph4Culture>(p => p.Add(x => x.Culture, "en").AddChildContent<SignInForm>());
        cut.Find("form").Submit();

        Assert.Equal("Sign in", cut.Find("h1").TextContent);
        Assert.Equal("Enter your email.", cut.Find("#signin-email-error").TextContent);
    }

    [Fact]
    public void InStaticSsr_LocalCultureTexts()
    {
        using var _ = new CulturaDePrueba("es-ES");
        UsarStaticSsr();

        var cut = Render<CulturaLocalDePrueba>(p => p.Add(x => x.Cultura, "en"));

        Assert.Equal("Cargando...", Spinner(cut, "fuera"));
        Assert.Equal("Loading...", Spinner(cut, "dentro"));
    }

    [Fact]
    public void OwnImplementationWithoutCulture_ReceivesLocalCultureInCurrentUICulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        Services.AddSingleton<IPh4Texts>(new TextosQueLeenLaCulturaActual());

        var cut = Render<Ph4Culture>(p => p.Add(x => x.Culture, "en").AddChildContent<Spinner>());

        Assert.Equal("Loading:en", cut.Find(".visually-hidden").TextContent);
        Assert.Equal("es-ES", CultureInfo.CurrentUICulture.Name);
    }

    [Fact]
    public void Get_ByDefaultFromInterface_ChangesAndRestoresCulture()
    {
        using var _ = new CulturaDePrueba("es-ES");
        IPh4Texts textos = new TextosQueLeenLaCulturaActual();

        Assert.Equal("Loading:fr", textos.Get(Ph4TextKeys.Loading, CultureInfo.GetCultureInfo("fr-FR")));
        Assert.Equal("Loading:es", textos.Get(Ph4TextKeys.Loading, CultureInfo.GetCultureInfo("es-ES")));
        Assert.Equal("es-ES", CultureInfo.CurrentUICulture.Name);
    }

    [Fact]
    public void Ph4Texts_GetAndFormatWithCulture()
    {
        IPh4Texts textos = Ph4Texts.Default;

        Assert.Equal("Loading...", textos.Get(Ph4TextKeys.Loading, CultureInfo.GetCultureInfo("en")));
        Assert.Equal("Cargando...", textos.Get(Ph4TextKeys.Loading, CultureInfo.GetCultureInfo("es")));
        Assert.Equal("Page 3", textos.Format(CultureInfo.GetCultureInfo("en"), Ph4TextKeys.PaginationPage, 3));
    }

    private static string? ValidarSignInModel()
    {
        var model = new SignInModel();
        var resultados = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
            model, new System.ComponentModel.DataAnnotations.ValidationContext(model), resultados, true);
        return resultados.FirstOrDefault(r => r.MemberNames.Contains(nameof(SignInModel.Email)))?.ErrorMessage;
    }

    private sealed class TextosQueLeenLaCulturaActual : IPh4Texts
    {
        public string Get(string key) => $"{key}:{CultureInfo.CurrentUICulture.TwoLetterISOLanguageName}";
    }
}
