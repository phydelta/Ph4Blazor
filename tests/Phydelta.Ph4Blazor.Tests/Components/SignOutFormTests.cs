namespace Phydelta.Ph4Blazor.Tests.Components;

public class SignOutFormTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_TitleMessageAndNoAction()
    {
        var cut = Render<SignOutForm>();

        cut.Find("div").ShouldHaveClasses("text-center");
        Assert.Equal("¡Vuelve pronto!", cut.Find("h1.h3").TextContent);
        Assert.Equal("Gracias por tu visita. Has cerrado la sesión correctamente.", cut.Find("p.text-body-tertiary").TextContent.Trim());
        Assert.Empty(cut.FindAll("a"));
        Assert.Empty(cut.FindAll("form"));
        Assert.Empty(cut.FindAll("img"));
    }

    [Fact]
    public void Render_WithImagesAndSignInHref_IllustrationBySchemeAndLink()
    {
        var cut = Render<SignOutForm>(p => p
            .Add(x => x.ImageSrc, "1.png")
            .Add(x => x.DarkImageSrc, "dark_1.png")
            .Add(x => x.SignInHref, "login"));

        var imagenes = cut.FindAll("img");
        imagenes[0].ShouldHaveClasses("mb-7", "d-dark-none");
        imagenes[1].ShouldHaveClasses("mb-7", "d-light-none");
        Assert.All(imagenes, i => Assert.Equal("", i.GetAttribute("alt")));
        var enlace = cut.Find("a[href=login]");
        enlace.ShouldHaveClasses("btn", "btn-primary", "w-100");
        Assert.Equal("Ir a iniciar sesión", enlace.TextContent);
        Assert.NotNull(enlace.QuerySelector("svg[aria-hidden=true]"));
    }

    [Fact]
    public void Render_LightImageOnly_NoSchemeClass()
    {
        var cut = Render<SignOutForm>(p => p.Add(x => x.ImageSrc, "1.png"));

        cut.Find("img").ShouldNotHaveClasses("d-dark-none");
    }

    [Fact]
    public void Render_WithAction_PostFormWithAntiforgeryAndReturnUrl()
    {
        var cut = Render<SignOutForm>(p => p
            .Add(x => x.Action, "Account/Logout")
            .Add(x => x.ReturnUrl, "/")
            .Add(x => x.SignInHref, "login"));

        var form = cut.Find("form");
        Assert.Equal("post", form.GetAttribute("method"));
        Assert.Equal("Account/Logout", form.GetAttribute("action"));
        Assert.Equal("/", form.QuerySelector("input[type=hidden][name=ReturnUrl]")!.GetAttribute("value"));
        Assert.Equal("Cerrar sesión", form.QuerySelector("button[type=submit]")!.TextContent);
        Assert.Empty(cut.FindAll("a[href=login]"));
    }

    [Fact]
    public void Render_WithContentAndAttributes_UsesThem()
    {
        var cut = Render<SignOutForm>(p => p
            .Add(x => x.Illustration, "<svg id=\"ilustracion\"></svg>")
            .AddChildContent("Hasta <b>pronto</b>")
            .Add(x => x.FooterContent, "<p id=\"pie\"></p>")
            .Add(x => x.Class, "salida")
            .AddUnmatched("data-prueba", "1"));

        var raiz = cut.Find("div");
        raiz.ShouldHaveClasses("text-center", "salida");
        Assert.Equal("1", raiz.GetAttribute("data-prueba"));
        Assert.NotNull(cut.Find("#ilustracion"));
        Assert.NotNull(cut.Find("p.text-body-tertiary b"));
        Assert.NotNull(cut.Find("#pie"));
    }
}
