using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class LightboxTests : Ph4BlazorTestContext
{
    public LightboxTests() => Services.AddSingleton<TimeProvider>(new TiempoDePrueba());

    private static IReadOnlyList<IElement> Miniaturas(IRenderedComponent<LightboxDePrueba> cut) =>
        cut.FindAll("[data-prueba=galeria] > a");

    private static IElement Modal(IRenderedComponent<LightboxDePrueba> cut) => cut.Find("#galeria-modal");

    private (SuperposicionJs Modal, CarruselJs Carrusel) ConfigurarJs()
    {
        var modal = SuperposicionJs.Configurar(JSInterop);
        return (modal, CarruselJs.Configurar(modal));
    }

    // -----------------------------------------------------------------------------------------------------
    // Thumbnails
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Thumbnails_AreLinksToImageWithItsThumbnail()
    {
        var cut = Render<LightboxDePrueba>();

        var raiz = cut.Find("[data-prueba=galeria]");
        Assert.Equal("row", raiz.GetAttribute("class"));
        Assert.Equal("galeria", raiz.Id);
        var miniaturas = Miniaturas(cut);
        Assert.Equal(3, miniaturas.Count);
        Assert.Equal("1.png", miniaturas[0].GetAttribute("href"));
        Assert.Equal("col-4", miniaturas[0].GetAttribute("class"));
        miniaturas[0].ShouldHaveAria("haspopup", "dialog");
        var imagen = miniaturas[0].QuerySelector("img")!;
        Assert.Equal("1-mini.png", imagen.GetAttribute("src"));
        Assert.Equal("Uno", imagen.GetAttribute("alt"));
        Assert.Equal("img-fluid rounded", imagen.GetAttribute("class"));
        // Without a thumbnail, the image itself; with its own content, that content.
        Assert.Equal("2.png", miniaturas[1].QuerySelector("img")!.GetAttribute("src"));
        Assert.Equal("Ver la tercera", miniaturas[2].QuerySelector(".propia")!.TextContent);
        Assert.Null(miniaturas[2].QuerySelector("img"));
        // Closed, there is no modal or JavaScript.
        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(3, cut.Instance.Lightbox.Count);
    }

    [Fact]
    public void Render_VideoWithoutThumbnail_ShowsItsText()
    {
        var cut = Render<LightboxDePrueba>(p => p.Add(c => c.ConVideo, true));

        var video = Miniaturas(cut)[3];
        Assert.Equal("paseo.mp4", video.GetAttribute("href"));
        Assert.Null(video.QuerySelector("img"));
        Assert.Equal("Paseo", video.TextContent.Trim());
    }

    [Fact]
    public void Render_ItemOutsideLightbox_Throws()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Render<LightboxItem>(p => p.Add(c => c.Src, "1.png")));

        Assert.Contains(nameof(Lightbox), error.Message, StringComparison.Ordinal);
    }

    // -----------------------------------------------------------------------------------------------------
    // Open, navigate and close
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Thumbnail_Click_OpensGalleryAtThatImage()
    {
        var (modal, _) = ConfigurarJs();
        var cut = Render<LightboxDePrueba>();

        Miniaturas(cut)[1].Click();

        var dialogo = Modal(cut);
        dialogo.ShouldHaveRole("dialog").ShouldHaveAria("modal", "true");
        Assert.Contains("modal-fullscreen", cut.Find(".modal-dialog").GetAttribute("class"), StringComparison.Ordinal);
        Assert.Equal("modal-content bg-black", cut.Find(".modal-content").GetAttribute("class"));
        Assert.Equal("Galería: 2 / 3", cut.Find(".modal-title").TextContent);
        dialogo.ShouldHaveAria("labelledby", cut.Find(".modal-title").Id!);
        cut.Find(".modal-header").ShouldHaveClasses("border-0", "text-white");
        var carrusel = cut.Find(".modal .carousel");
        carrusel.ShouldHaveAria("label", "Galería");
        Assert.True(carrusel.HasAttribute("autofocus"));
        Assert.Equal("-1", carrusel.GetAttribute("tabindex"));
        Assert.Empty(cut.FindAll(".modal .carousel-indicators"));
        var activa = cut.Find(".modal .carousel-item.active img");
        Assert.Equal("2.png", activa.GetAttribute("src"));
        Assert.Equal("Dos", activa.GetAttribute("alt"));
        Assert.Equal("d-block mx-auto mw-100 p4b-lightbox-media", activa.GetAttribute("class"));
        Assert.True(cut.Instance.Lightbox.IsVisible);
        Assert.Equal(1, cut.Instance.Lightbox.ActiveIndex);
        Assert.Equal(1, modal.Llamadas(OverlayJsModule.TrapFocusFunction));
    }

    [Fact]
    public void Gallery_ImageFooter_RendersBelow()
    {
        ConfigurarJs();
        var cut = Render<LightboxDePrueba>();

        Miniaturas(cut)[0].Click();

        var pie = cut.Find(".modal .carousel-item.active p");
        Assert.Equal("Primera", pie.TextContent);
        Assert.Equal("text-white text-center mt-2 mb-0", pie.GetAttribute("class"));
    }

    [Fact]
    public async Task Gallery_BrowserArrows_ChangeImageAndUpdateCounter()
    {
        var (_, carrusel) = ConfigurarJs();
        var cut = Render<LightboxDePrueba>();
        Miniaturas(cut)[2].Click();

        await cut.InvokeAsync(() => carrusel.CallbacksDelCarrusel().OnCarouselNavigate("next"));

        cut.WaitForAssertion(() => Assert.Equal("Galería: 1 / 3", cut.Find(".modal-title").TextContent));
        Assert.Equal("1.png", cut.Find(".modal .carousel-item.active img").GetAttribute("src"));
        Assert.Equal(0, cut.Instance.Lightbox.ActiveIndex);
    }

    [Fact]
    public void Gallery_NextControlWithoutWrap_DoesNotPassLast()
    {
        ConfigurarJs();
        var cut = Render<LightboxDePrueba>(p => p.Add(c => c.Wrap, false));
        Miniaturas(cut)[2].Click();

        cut.Find(".modal .carousel-control-next").Click();

        Assert.Equal("Galería: 3 / 3", cut.Find(".modal-title").TextContent);
    }

    [Fact]
    public void Gallery_Video_OnlyCurrentSlideHasVideo()
    {
        ConfigurarJs();
        var cut = Render<LightboxDePrueba>(p => p.Add(c => c.ConVideo, true));

        Miniaturas(cut)[3].Click();

        var video = cut.Find(".modal .carousel-item.active video");
        Assert.Equal("paseo.mp4", video.GetAttribute("src"));
        Assert.True(video.HasAttribute("controls"));
        video.ShouldHaveAria("label", "Paseo");
        Assert.Single(cut.FindAll(".modal video"));

        cut.Find(".modal .carousel-control-next").Click();
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal video")));
    }

    [Fact]
    public async Task Gallery_Escape_ClosesAndRemovesModal()
    {
        var (modal, _) = ConfigurarJs();
        var cut = Render<LightboxDePrueba>();
        Miniaturas(cut)[0].Click();

        await cut.InvokeAsync(() => modal.Callbacks().OnOverlayDismiss("escape"));

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal")));
        Assert.False(cut.Instance.Lightbox.IsVisible);
    }

    [Fact]
    public async Task OpenAsyncAndCloseAsync_OpenAndCloseFromCode()
    {
        ConfigurarJs();
        var cut = Render<LightboxDePrueba>(p => p.Add(c => c.Title, "Viaje"));

        await cut.InvokeAsync(() => cut.Instance.Lightbox.ShowAsync(9));
        Assert.Equal("Viaje: 3 / 3", cut.Find(".modal-title").TextContent);

        await cut.InvokeAsync(cut.Instance.Lightbox.HideAsync);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal")));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task StaticSsr_LinksToImagesWithoutModalOrJs()
    {
        UsarStaticSsr();

        var cut = Render<LightboxDePrueba>();

        Assert.Equal("2.png", Miniaturas(cut)[1].GetAttribute("href"));
        Miniaturas(cut)[1].ShouldNotHaveAria("haspopup");
        await cut.InvokeAsync(() => cut.Instance.Lightbox.ShowAsync(1));
        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameThumbnailsAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Render<LightboxDePrueba>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Miniaturas(cut)[0].ShouldHaveAria("haspopup", "dialog");
        Assert.Equal("1.png", Miniaturas(cut)[0].GetAttribute("href"));
        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(JSInterop.Invocations);
    }
}
