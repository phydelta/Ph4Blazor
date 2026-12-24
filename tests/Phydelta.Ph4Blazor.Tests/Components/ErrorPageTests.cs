namespace Phydelta.Ph4Blazor.Tests.Components;

public class ErrorPageTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_404WithImages_ExpectedStructure()
    {
        var cut = Render<ErrorPage>(p => p
            .Add(x => x.StatusCode, 404)
            .Add(x => x.ImageSrc, "404-illustration.png")
            .Add(x => x.DarkImageSrc, "dark_404-illustration.png")
            .Add(x => x.CodeImageSrc, "404.png")
            .Add(x => x.CodeImageDarkSrc, "dark_404.png"));

        cut.MarkupMatches("""
            <div class="px-3">
              <div class="row min-vh-100 flex-center p-5">
                <div class="col-12 col-xl-10 col-xxl-8">
                  <div class="row justify-content-center align-items-center g-5">
                    <div class="col-12 col-lg-6 text-center order-lg-1">
                      <img src="404-illustration.png" alt="" width="400" class="img-fluid w-lg-100 d-dark-none" />
                      <img src="dark_404-illustration.png" alt="" width="540" class="img-fluid w-md-50 w-lg-100 d-light-none" />
                    </div>
                    <div class="col-12 col-lg-6 text-center text-lg-start">
                      <img src="404.png" alt="Error 404" class="img-fluid mb-6 w-50 w-lg-75 d-dark-none" />
                      <img src="dark_404.png" alt="Error 404" class="img-fluid mb-6 w-50 w-lg-75 d-light-none" />
                      <h1 class="h2 text-body-secondary fw-bolder mb-3">¡Página no encontrada!</h1>
                      <p class="text-body mb-5">La página que buscas no existe o se ha movido.</p>
                      <a class="btn btn-primary btn-lg" href="">Ir al inicio</a>
                    </div>
                  </div>
                </div>
              </div>
            </div>
            """);
    }

    [Theory]
    [InlineData(403, "¡Acceso prohibido!")]
    [InlineData(404, "¡Página no encontrada!")]
    [InlineData(500, "¡Error inesperado!")]
    [InlineData(418, "¡Algo ha ido mal!")]
    public void Render_ByCode_DefaultTitle(int codigo, string titulo)
    {
        var cut = Render<ErrorPage>(p => p.Add(x => x.StatusCode, codigo));

        Assert.Equal(titulo, cut.Find("h1").TextContent);
        Assert.NotEmpty(cut.Find("p.text-body.mb-5").TextContent);
    }

    [Fact]
    public void Render_WithoutImages_CodeAsTextAndNoIllustration()
    {
        var cut = Render<ErrorPage>(p => p.Add(x => x.StatusCode, 500));

        Assert.Equal("500", cut.Find("p.display-1").TextContent);
        Assert.Empty(cut.FindAll("img"));
        Assert.Empty(cut.FindAll(".order-lg-1"));
    }

    [Fact]
    public void Render_WithTextsAndActions_ReplaceDefaults()
    {
        var cut = Render<ErrorPage>(p => p
            .Add(x => x.StatusCode, 403)
            .Add(x => x.Title, "Sin permiso")
            .Add(x => x.Actions, "<a id=\"volver\" href=\"atras\">Volver</a>")
            .AddChildContent("Pide <b>acceso</b>."));

        Assert.Equal("Sin permiso", cut.Find("h1").TextContent);
        Assert.NotNull(cut.Find("p.mb-5 b"));
        Assert.NotNull(cut.Find("#volver"));
        Assert.Empty(cut.FindAll("a.btn"));
    }

    [Fact]
    public void Render_WithOwnMessageAndIllustration_UsesThem()
    {
        var cut = Render<ErrorPage>(p => p
            .Add(x => x.Message, "Mensaje propio")
            .Add(x => x.Illustration, "<svg id=\"dibujo\"></svg>"));

        Assert.Equal("Mensaje propio", cut.Find("p.mb-5").TextContent.Trim());
        Assert.NotNull(cut.Find(".order-lg-1 #dibujo"));
        Assert.Empty(cut.FindAll("p.display-1"));
    }

    [Fact]
    public void Render_NoHomeHrefAndNoFullHeight_NoButtonOrWindowHeight()
    {
        var cut = Render<ErrorPage>(p => p.Add(x => x.HomeHref, null).Add(x => x.FullHeight, false));

        Assert.Empty(cut.FindAll("a"));
        cut.Find(".row").ShouldNotHaveClasses("min-vh-100").ShouldHaveClasses("flex-center", "p-5");
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_CombinesInContainer()
    {
        var cut = Render<ErrorPage>(p => p
            .Add(x => x.Id, "error")
            .Add(x => x.Class, "px-3 bg-body")
            .Add(x => x.Style, "color: red")
            .AddUnmatched("role", "region"));

        var raiz = cut.Find("div");
        Assert.Equal("error", raiz.Id);
        raiz.ShouldHaveClasses("px-3", "bg-body").ShouldHaveNoDuplicateClasses().ShouldHaveRole("region");
        Assert.Equal("color: red", raiz.GetAttribute("style"));
    }
}
