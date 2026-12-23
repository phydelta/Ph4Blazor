using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class AuthLayoutTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_Default_SimpleVariantAsSimpleAuthLayout()
    {
        var cut = Render<AuthLayout>(p => p.AddChildContent("<p>formulario</p>"));

        cut.MarkupMatches("""
            <main id="top" class="main">
              <div class="container">
                <div class="row flex-center min-vh-100 py-5">
                  <div class="col-sm-10 col-md-8 col-lg-5 col-xl-5 col-xxl-3">
                    <p>formulario</p>
                  </div>
                </div>
              </div>
            </main>
            """);
    }

    [Fact]
    public void Render_SimpleWideWithLinkedLogo_Xxl4ColumnAndLinkWithName()
    {
        var cut = Render<AuthLayout>(p => p
            .Add(x => x.Wide, true)
            .Add(x => x.LogoHref, "")
            .Add(x => x.LogoLabel, "Inicio")
            .Add(x => x.Logo, "<img src=\"logo.png\" alt=\"\" />"));

        cut.Find(".row > div").ShouldHaveClasses("col-xxl-4").ShouldNotHaveClasses("col-xxl-3");
        var enlace = cut.Find("a");
        Assert.Equal("", enlace.GetAttribute("href"));
        enlace.ShouldHaveAria("label", "Inicio").ShouldHaveClasses("d-flex", "flex-center", "text-decoration-none", "mb-4");
        Assert.NotNull(enlace.QuerySelector("img"));
    }

    [Fact]
    public void Render_LogoWithoutHref_BoxWithoutLink()
    {
        var cut = Render<AuthLayout>(p => p.Add(x => x.Logo, "L"));

        Assert.Empty(cut.FindAll("a"));
        Assert.Equal("L", cut.Find("div.flex-center.mb-4").TextContent);
    }

    [Fact]
    public void Render_Card_BackgroundBoxTitleIllustrationAndForm()
    {
        var cut = Render<AuthLayout>(p => p
            .Add(x => x.Variant, AuthLayoutVariant.Card)
            .Add(x => x.BackgroundImage, "img/fondo.jpg")
            .Add(x => x.AsideBackgroundImage, "img/lateral.jpg")
            .Add(x => x.Aside, "<p>Título</p>")
            .Add(x => x.AsideFooter, "<img src=\"auth.png\" alt=\"\" />")
            .AddChildContent("<form></form>"));

        cut.MarkupMatches("""
            <main id="top" class="main">
              <div class="container-fluid bg-body-tertiary dark__bg-gray-1200">
                <div class="bg-holder bg-auth-card-overlay" style="background-image: url('img/fondo.jpg')"></div>
                <div class="row flex-center position-relative min-vh-100 g-0 py-5">
                  <div class="col-11 col-sm-10 col-xl-8">
                    <div class="card border border-translucent auth-card">
                      <div class="card-body pe-md-0">
                        <div class="row align-items-center gx-0 gy-7">
                          <div class="col-auto bg-body-highlight dark__bg-gray-1100 rounded-3 position-relative overflow-hidden auth-title-box">
                            <div class="bg-holder" style="background-image: url('img/lateral.jpg')"></div>
                            <div class="position-relative px-4 px-lg-7 pt-7 pb-7 pb-sm-5 text-center text-md-start pb-lg-7"><p>Título</p></div>
                            <div class="position-relative z-n1 mb-6 d-none d-md-block text-center mt-md-15"><img src="auth.png" alt="" /></div>
                          </div>
                          <div class="col mx-auto">
                            <div class="auth-form-box"><form></form></div>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </main>
            """);
    }

    [Fact]
    public void Render_CardWithoutSide_OnlyFormColumn()
    {
        var cut = Render<AuthLayout>(p => p.Add(x => x.Variant, AuthLayoutVariant.Card));

        Assert.Empty(cut.FindAll(".auth-title-box"));
        Assert.Empty(cut.FindAll(".bg-holder"));
        Assert.NotNull(cut.Find(".auth-form-box"));
    }

    [Fact]
    public void Render_Split_ImageOnLeftAndFormOnRight()
    {
        var cut = Render<AuthLayout>(p => p
            .Add(x => x.Variant, AuthLayoutVariant.Split)
            .Add(x => x.BackgroundImage, "img/bg/30.png")
            .AddChildContent("<form></form>"));

        cut.MarkupMatches("""
            <main id="top" class="main">
              <div class="container-fluid px-0">
                <div class="row vh-100 g-0">
                  <div class="col-lg-6 position-relative d-none d-lg-block">
                    <div class="bg-holder" style="background-image: url('img/bg/30.png')"></div>
                  </div>
                  <div class="col-lg-6">
                    <div class="row flex-center h-100 g-0 px-4 px-sm-0">
                      <div class="col col-sm-6 col-lg-7 col-xl-6"><form></form></div>
                    </div>
                  </div>
                </div>
              </div>
            </main>
            """);
    }

    [Fact]
    public void Render_AsBlazorLayout_RendersBody()
    {
        RenderFragment cuerpo = b => b.AddMarkupContent(0, "<p id=\"cuerpo\">página</p>");

        var cut = Render<AuthLayout>(p => p.Add(x => x.Body, cuerpo));

        Assert.Equal("página", cut.Find("#cuerpo").TextContent);
    }

    [Fact]
    public void Render_WithChildContentAndBody_ChildContentWins()
    {
        RenderFragment cuerpo = b => b.AddContent(0, "body");

        var cut = Render<AuthLayout>(p => p.Add(x => x.Body, cuerpo).AddChildContent("hijo"));

        Assert.Contains("hijo", cut.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("body", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_MergesIntoMain()
    {
        var cut = Render<AuthLayout>(p => p
            .Add(x => x.Id, "acceso")
            .Add(x => x.Class, "main bg-body")
            .Add(x => x.Style, "padding-bottom: 1rem")
            .AddUnmatched("data-prueba", "1"));

        var main = cut.Find("main");
        Assert.Equal("acceso", main.Id);
        main.ShouldHaveClasses("main", "bg-body").ShouldHaveNoDuplicateClasses();
        Assert.Equal("padding-bottom: 1rem", main.GetAttribute("style"));
        Assert.Equal("1", main.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_ImageWithQuotes_EscapesThemInStyle()
    {
        var cut = Render<AuthLayout>(p => p
            .Add(x => x.Variant, AuthLayoutVariant.Split)
            .Add(x => x.BackgroundImage, "a');color:red;x('\\"));

        Assert.Equal("background-image: url('a%27);color:red;x(%27%5C')", cut.Find(".bg-holder").GetAttribute("style"));
    }

    [Fact]
    public void Render_VariantChange_UpdatesCascadingContext()
    {
        var cut = Render<AuthLayout>(p => p.AddChildContent<LectorDeContexto>());
        Assert.Equal("Simple", cut.Find("#variante").TextContent);

        cut.Render(p => p.Add(x => x.Variant, AuthLayoutVariant.Card));

        Assert.Equal("Card", cut.Find("#variante").TextContent);
    }

    private sealed class LectorDeContexto : ComponentBase
    {
        [CascadingParameter] public AuthLayoutContext? Contexto { get; set; }

        protected override void BuildRenderTree(Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "id", "variante");
            builder.AddContent(2, Contexto?.Variant.ToString());
            builder.CloseElement();
        }
    }
}
