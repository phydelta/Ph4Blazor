using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class CarouselTests : Ph4BlazorTestContext
{
    private readonly TiempoDePrueba _tiempo = new();

    public CarouselTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private static IElement Raiz(IRenderedComponent<CarruselDePrueba> cut) => cut.Find("[data-prueba=carrusel]");

    private static IReadOnlyList<IElement> Diapositivas(IRenderedComponent<CarruselDePrueba> cut) =>
        cut.FindAll(".carousel-item");

    private static int Activa(IRenderedComponent<CarruselDePrueba> cut)
    {
        var activas = cut.FindAll(".carousel-item").Select((d, i) => (d, i)).Where(x => x.d.ClassList.Contains("active")).ToList();
        Assert.Single(activas);
        return activas[0].i;
    }

    private IRenderedComponent<CarruselDePrueba> Renderizar(
        Action<ComponentParameterCollectionBuilder<CarruselDePrueba>>? parametros = null) =>
        Render<CarruselDePrueba>(p => parametros?.Invoke(p));

    // -----------------------------------------------------------------------------------------------------
    // Rendering and accessibility
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersRegionSlidesControlsAndIndicators()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar();

        var raiz = Raiz(cut);
        Assert.Equal("carousel slide pointer-event", raiz.GetAttribute("class"));
        Assert.Equal("carrusel", raiz.Id);
        raiz.ShouldHaveRole("region").ShouldHaveAria("roledescription", "carrusel").ShouldHaveAria("label", "Carrusel");
        var interior = cut.Find(".carousel-inner");
        Assert.Equal("carrusel-inner", interior.Id);
        interior.ShouldHaveAria("live", "polite");
        Assert.Equal(3, Diapositivas(cut).Count);
        Assert.Equal("carousel-item active", Diapositivas(cut)[0].GetAttribute("class"));
        Assert.Equal("carousel-item", Diapositivas(cut)[1].GetAttribute("class"));
        Diapositivas(cut)[1].ShouldHaveRole("group").ShouldHaveAria("roledescription", "diapositiva").ShouldHaveAria("label", "2 de 3");

        var indicadores = cut.FindAll(".carousel-indicators > button");
        Assert.Equal(3, indicadores.Count);
        Assert.All(indicadores, b => Assert.Equal("#carrusel", b.GetAttribute("data-bs-target")));
        indicadores[0].ShouldHaveClasses("active").ShouldHaveAria("current", "true").ShouldHaveAria("label", "Diapositiva 1");
        indicadores[1].ShouldNotHaveAria("current").ShouldHaveAria("controls", "carrusel-inner");
        Assert.All(indicadores, b => Assert.False(b.HasAttribute("disabled")));

        var anterior = cut.Find("button.carousel-control-prev");
        Assert.Equal("carousel-control-prev-icon", anterior.QuerySelector("span[aria-hidden=true]")!.GetAttribute("class"));
        Assert.Equal("Anterior", anterior.QuerySelector(".visually-hidden")!.TextContent);
        anterior.ShouldHaveAria("controls", "carrusel-inner");
        Assert.Equal("Siguiente", cut.Find("button.carousel-control-next .visually-hidden").TextContent);
        Assert.Empty(cut.FindAll(".p4b-carousel-pause"));
    }

    [Fact]
    public void Render_WithClassAndAttributes_MergesWithCarouselOnes()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar(p => p.Add(c => c.Class, "mi-clase carousel").Add(c => c.InnerClass, "rounded").Add(c => c.AriaLabel, "Novedades"));

        Raiz(cut).ShouldHaveClasses("carousel", "slide", "mi-clase").ShouldHaveNoDuplicateClasses().ShouldHaveAria("label", "Novedades");
        Assert.Equal("carousel-inner rounded", cut.Find(".carousel-inner").GetAttribute("class"));
    }

    [Fact]
    public void Render_FadeDarkAndPhoenixVariant_AddsTheirClasses()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar(p => p.Add(c => c.Fade, true).Add(c => c.Dark, true).Add(c => c.Variant, CarouselVariant.Styled));

        Raiz(cut).ShouldHaveClasses("carousel", "slide", "carousel-fade", "carousel-dark", "theme-slider");
    }

    [Fact]
    public void Render_ActiveIndex_MarksThatSlideAndItsIndicator()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar(p => p.Add(c => c.ActiveIndex, 2));

        Assert.Equal(2, Activa(cut));
        cut.FindAll(".carousel-indicators > button")[2].ShouldHaveAria("current", "true");
        Assert.Equal(2, cut.Instance.Carousel.CurrentIndex);
        Assert.Equal(3, cut.Instance.Carousel.Count);
    }

    [Fact]
    public void Render_SingleSlide_WithoutControlsOrIndicators()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar(p => p.Add(c => c.Diapositivas, 1).Add(c => c.Ride, CarouselRide.OnLoad));

        Assert.Empty(cut.FindAll(".carousel-indicators"));
        Assert.Empty(cut.FindAll(".carousel-control-prev"));
        Assert.Empty(cut.FindAll(".p4b-carousel-pause"));
        Assert.Equal(0, _tiempo.Activos);
    }

    [Fact]
    public void Render_WithoutControlsOrIndicators_DoesNotRenderThem()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar(p => p.Add(c => c.Controls, false).Add(c => c.Indicators, false));

        Assert.Empty(cut.FindAll(".carousel-indicators"));
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void Render_OwnIcons_ReplaceBootstrapIcon()
    {
        CarruselJs.Configurar(JSInterop);
        RenderFragment izquierda = b => b.AddMarkupContent(0, "<span class=\"fas fa-angle-left\"></span>");
        RenderFragment derecha = b => b.AddMarkupContent(0, "<span class=\"fas fa-angle-right\"></span>");

        var cut = Renderizar(p => p.Add(c => c.PreviousIcon, izquierda).Add(c => c.NextIcon, derecha));

        Assert.NotNull(cut.Find(".carousel-control-prev .fa-angle-left"));
        Assert.NotNull(cut.Find(".carousel-control-next .fa-angle-right"));
        Assert.Empty(cut.FindAll(".carousel-control-prev-icon"));
        Assert.Equal("Anterior", cut.Find(".carousel-control-prev .visually-hidden").TextContent);
    }

    [Fact]
    public void Render_Caption_RendersTextWithClasses()
    {
        CarruselJs.Configurar(JSInterop);
        RenderFragment texto = b => b.AddMarkupContent(0, "<h5>Título</h5>");

        var cut = Renderizar(p => p.Add(c => c.Caption, texto).Add(c => c.CaptionClass, "d-none d-md-block"));

        var caption = Diapositivas(cut)[0].QuerySelector(".carousel-caption")!;
        Assert.Equal("carousel-caption d-none d-md-block", caption.GetAttribute("class"));
        Assert.Equal("Título", caption.TextContent);
    }

    [Fact]
    public void Render_ItemWithAriaLabel_ReplacesNumber()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Render(b =>
        {
            b.OpenComponent<Carousel>(0);
            b.AddAttribute(1, nameof(Carousel.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<CarouselItem>(0);
                c.AddAttribute(1, nameof(CarouselItem.AriaLabel), "Portada");
                c.CloseComponent();
                c.OpenComponent<CarouselItem>(2);
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        cut.FindAll(".carousel-item")[0].ShouldHaveAria("label", "Portada");
        cut.FindAll(".carousel-item")[1].ShouldHaveAria("label", "2 de 2");
    }

    [Fact]
    public void Render_ItemOutsideCarousel_Throws()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Render<CarouselItem>());

        Assert.Contains(nameof(Carousel), error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_NegativeInterval_Throws()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Renderizar(p => p.Add(c => c.Interval, TimeSpan.FromMilliseconds(-1))));

        Assert.Contains("Interval", error.Message, StringComparison.Ordinal);
    }

    // -----------------------------------------------------------------------------------------------------
    // Navigation and animation
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Next_Click_AnimatesAndEndsOnNextNotifyingOnStartAndEnd()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        cut.Find(".carousel-control-next").Click();

        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
        Assert.Equal([1], cut.Instance.Cambios);
        Assert.Equal([1], cut.Instance.Pasos);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.ReflowFunction));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.WaitForTransitionFunction));
        Assert.Equal("carousel-item", Diapositivas(cut)[0].GetAttribute("class"));
        cut.FindAll(".carousel-indicators > button")[1].ShouldHaveAria("current", "true");
    }

    [Fact]
    public void Next_DuringAnimation_SetsBootstrapClassesAndIgnoresOtherSteps()
    {
        var js = CarruselJs.Configurar(JSInterop, transicionManual: true);
        var cut = Renderizar();

        cut.Find(".carousel-control-next").Click();

        cut.WaitForAssertion(() =>
            Assert.Equal("carousel-item active carousel-item-start", Diapositivas(cut)[0].GetAttribute("class")));
        Assert.Equal("carousel-item carousel-item-next carousel-item-start", Diapositivas(cut)[1].GetAttribute("class"));
        Assert.True(cut.Instance.Carousel.IsSliding);
        // The indicator already marks the arrival slide, as carousel.js does.
        cut.FindAll(".carousel-indicators > button")[1].ShouldHaveAria("current", "true");

        cut.Find(".carousel-control-next").Click();
        Assert.Equal([1], cut.Instance.Cambios);
        Assert.Empty(cut.Instance.Pasos);

        cut.InvokeAsync(() => js.Transicion!.SetVoidResult());
        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
        Assert.Equal([1], cut.Instance.Pasos);
        Assert.False(cut.Instance.Carousel.IsSliding);
    }

    [Fact]
    public void Previous_DuringAnimation_UsesClassesTowardEnd()
    {
        CarruselJs.Configurar(JSInterop, transicionManual: true);
        var cut = Renderizar(p => p.Add(c => c.ActiveIndex, 1));

        cut.Find(".carousel-control-prev").Click();

        cut.WaitForAssertion(() =>
            Assert.Equal("carousel-item active carousel-item-end", Diapositivas(cut)[1].GetAttribute("class")));
        Assert.Equal("carousel-item carousel-item-prev carousel-item-end", Diapositivas(cut)[0].GetAttribute("class"));
    }

    [Fact]
    public void Previous_OnFirst_WrapsToLast()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        cut.Find(".carousel-control-prev").Click();

        cut.WaitForAssertion(() => Assert.Equal(2, Activa(cut)));
        Assert.Equal([2], cut.Instance.Cambios);
    }

    [Fact]
    public void Next_OnLastWithoutWrap_DoesNothing()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.ActiveIndex, 2).Add(c => c.Wrap, false));

        cut.Find(".carousel-control-next").Click();

        Assert.Equal(2, Activa(cut));
        Assert.Empty(cut.Instance.Cambios);
        Assert.Equal(0, js.Llamadas(OverlayJsModule.ReflowFunction));
    }

    [Fact]
    public void Indicator_Click_GoesToThatSlide()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        cut.FindAll(".carousel-indicators > button")[2].Click();

        cut.WaitForAssertion(() => Assert.Equal(2, Activa(cut)));
        Assert.Equal([2], cut.Instance.Cambios);
        cut.FindAll(".carousel-indicators > button")[2].ShouldHaveClasses("active").ShouldHaveAria("current", "true");
        cut.FindAll(".carousel-indicators > button")[0].ShouldNotHaveClasses("active").ShouldNotHaveAria("current");
    }

    [Fact]
    public void Indicator_Current_DoesNothing()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        cut.FindAll(".carousel-indicators > button")[0].Click();

        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public void Next_WithoutAnimation_ChangesImmediatelyWithoutWaitingForBrowser()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Animation, false));

        cut.Find(".carousel-control-next").Click();

        Assert.Equal(1, Activa(cut));
        Assert.Equal("carousel pointer-event", Raiz(cut).GetAttribute("class"));
        Assert.Equal([1], cut.Instance.Cambios);
        Assert.Equal([1], cut.Instance.Pasos);
        Assert.Equal(0, js.Llamadas(OverlayJsModule.ReflowFunction));
    }

    [Fact]
    public void ActiveIndex_ChangedFromParent_AnimatesToItWithoutNotifyingBack()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.ActiveIndex, 2));

        cut.WaitForAssertion(() => Assert.Equal(2, Activa(cut)));
        Assert.Empty(cut.Instance.Cambios);
        Assert.Equal([2], cut.Instance.Pasos);
    }

    [Fact]
    public void ActiveIndex_Unbound_DoesNotRevertWhenParentRenders()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.BindActiveIndex, false));

        cut.Find(".carousel-control-next").Click();
        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
        cut.Render(p => p.Add(c => c.Fade, true));

        Assert.Equal(1, Activa(cut));
    }

    [Fact]
    public async Task PublicMethods_NextPreviousAndSlideTo_ChangeSlide()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        await cut.InvokeAsync(cut.Instance.Carousel.NextAsync);
        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
        await cut.InvokeAsync(() => cut.Instance.Carousel.SlideToAsync(0));
        cut.WaitForAssertion(() => Assert.Equal(0, Activa(cut)));
        await cut.InvokeAsync(cut.Instance.Carousel.PreviousAsync);

        cut.WaitForAssertion(() => Assert.Equal(2, Activa(cut)));
        Assert.Equal([1, 0, 2], cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard and gesture (support module)
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Interactive_ConnectsKeyboardAndGestureWithTheirOptions()
    {
        var js = CarruselJs.Configurar(JSInterop);

        var cut = Renderizar();

        Assert.Equal(1, js.Llamadas(OverlayJsModule.CarouselFunction));
        var invocacion = js.Modulo.Invocations[OverlayJsModule.CarouselFunction][^1];
        Assert.IsType<ElementReference>(invocacion.Arguments[0]);
        var opciones = js.OpcionesDelCarrusel();
        Assert.Equal(true, opciones["keyboard"]);
        Assert.Equal(true, opciones["touch"]);
        Assert.Equal(false, opciones["autoplay"]);
        Assert.Equal(true, opciones["pauseOnHover"]);
        Assert.NotNull(cut);
    }

    [Fact]
    public void Interactive_WithoutKeyboardGestureOrAutoPlay_DoesNotLoadModule()
    {
        var cut = Renderizar(p => p.Add(c => c.Keyboard, false).Add(c => c.Touch, false).Add(c => c.Animation, false));

        Assert.Empty(JSInterop.Invocations);
        Raiz(cut).ShouldNotHaveClasses("pointer-event");
    }

    [Theory]
    [InlineData("next", 1)]
    [InlineData("prev", 2)]
    public async Task ArrowOrGesture_FromBrowser_ChangesSlide(string sentido, int esperado)
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        await cut.InvokeAsync(() => js.CallbacksDelCarrusel().OnCarouselNavigate(sentido));

        cut.WaitForAssertion(() => Assert.Equal(esperado, Activa(cut)));
        Assert.Equal([esperado], cut.Instance.Cambios);
    }

    [Fact]
    public async Task Options_ChangedAfterConnect_ReconnectBehavior()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.Keyboard, false));
        await cut.InvokeAsync(() => Task.CompletedTask);

        Assert.Equal(2, js.Llamadas(OverlayJsModule.CarouselFunction));
        Assert.Equal(1, CarruselJs.Liberaciones(js.Carrusel));
        Assert.Equal(false, js.OpcionesDelCarrusel()["keyboard"]);
    }

    // -----------------------------------------------------------------------------------------------------
    // Automatic step (controllable TimeProvider) and pause
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Ride_OnLoad_AdvancesEachInterval()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.Interval, TimeSpan.FromMilliseconds(1000)));
        Assert.Equal(1, _tiempo.Activos);
        Assert.Equal(true, js.OpcionesDelCarrusel()["autoplay"]);

        cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(999)));
        Assert.Equal(0, Activa(cut));
        cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(1)));

        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
        Assert.Equal([1], cut.Instance.Cambios);
        Assert.True(cut.Instance.Carousel.IsPlaying);
        cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(1000)));
        cut.WaitForAssertion(() => Assert.Equal(2, Activa(cut)));
    }

    [Fact]
    public void Ride_SlideInterval_OverridesCarouselInterval()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.Interval, TimeSpan.FromMilliseconds(5000))
            .Add(c => c.Intervalos, new TimeSpan?[] { TimeSpan.FromMilliseconds(300) }));

        cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(300)));

        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
    }

    [Fact]
    public void Ride_WithoutWrapOnLast_Stops()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.Wrap, false).Add(c => c.ActiveIndex, 2));

        Assert.Equal(0, _tiempo.Activos);
        Assert.False(cut.Instance.Carousel.IsPlaying);
    }

    [Fact]
    public void Ride_AfterInteraction_StartsAfterFirstControl()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.AfterInteraction).Add(c => c.Interval, TimeSpan.FromMilliseconds(1000)));
        Assert.Equal(0, _tiempo.Activos);
        // There is a pause button because it can advance on its own, and it still says "Reanudar" (Resume).
        cut.Find(".p4b-carousel-pause").ShouldHaveAria("label", "Reanudar el carrusel");

        cut.Find(".carousel-control-next").Click();
        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));

        Assert.Equal(1, _tiempo.Activos);
        cut.Find(".p4b-carousel-pause").ShouldHaveAria("label", "Pausar el carrusel");
    }

    [Theory]
    [InlineData("hover")]
    [InlineData("focus")]
    public async Task Ride_PointerOrFocusInside_PausesAndRestartsOnLeave(string motivo)
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.Interval, TimeSpan.FromMilliseconds(1000)));
        var callbacks = js.CallbacksDelCarrusel();

        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(600)));
        await cut.InvokeAsync(() => callbacks.OnCarouselInteraction(motivo, true));
        Assert.Equal(0, _tiempo.Activos);
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(5000)));
        Assert.Equal(0, Activa(cut));

        await cut.InvokeAsync(() => callbacks.OnCarouselInteraction(motivo, false));
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(999)));
        Assert.Equal(0, Activa(cut));
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(1)));

        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
    }

    [Fact]
    public async Task Ride_ReducedMotion_DoesNotAutoAdvance()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.Interval, TimeSpan.FromMilliseconds(1000)));

        await cut.InvokeAsync(() => js.CallbacksDelCarrusel().OnCarouselInteraction("reducedMotion", true));
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(5000)));

        Assert.Equal(0, Activa(cut));
        Assert.Equal(0, _tiempo.Activos);
        Assert.False(cut.Instance.Carousel.IsPlaying);
        // The controls keep working.
        cut.Find(".carousel-control-next").Click();
        cut.WaitForAssertion(() => Assert.Equal(1, Activa(cut)));
        Assert.Equal(0, _tiempo.Activos);
    }

    [Fact]
    public void Ride_WithoutPauseOnPointer_DoesNotRequestPointerNotices()
    {
        var js = CarruselJs.Configurar(JSInterop);

        Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.PauseOnHover, false));

        Assert.Equal(false, js.OpcionesDelCarrusel()["pauseOnHover"]);
        Assert.Equal(true, js.OpcionesDelCarrusel()["autoplay"]);
    }

    [Fact]
    public void PauseButton_Click_PausesAndResumesWithNameAndAriaLive()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.Interval, TimeSpan.FromMilliseconds(1000)));
        var boton = cut.Find("button.p4b-carousel-pause");
        boton.ShouldHaveAria("label", "Pausar el carrusel").ShouldHaveAria("controls", "carrusel-inner");
        cut.Find(".carousel-inner").ShouldHaveAria("live", "off");
        // First in focus order.
        Assert.True(Raiz(cut).QuerySelector("button")!.ClassList.Contains("p4b-carousel-pause"));

        boton.Click();

        cut.Find("button.p4b-carousel-pause").ShouldHaveAria("label", "Reanudar el carrusel");
        cut.Find(".carousel-inner").ShouldHaveAria("live", "polite");
        Assert.Equal(0, _tiempo.Activos);

        cut.Find("button.p4b-carousel-pause").Click();
        cut.Find("button.p4b-carousel-pause").ShouldHaveAria("label", "Pausar el carrusel");
        Assert.Equal(1, _tiempo.Activos);
    }

    [Fact]
    public async Task PauseAsyncAndPlayAsync_PauseAndResumeAdvance()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad));

        await cut.InvokeAsync(cut.Instance.Carousel.PauseAsync);
        Assert.False(cut.Instance.Carousel.IsPlaying);
        await cut.InvokeAsync(cut.Instance.Carousel.PlayAsync);

        Assert.True(cut.Instance.Carousel.IsPlaying);
    }

    [Fact]
    public void PauseButton_Disabled_IsNotRendered()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.PauseButton, false));

        Assert.Empty(cut.FindAll(".p4b-carousel-pause"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Lifecycle
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Dispose_ReleasesBehaviorAndTimer()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad));
        Assert.Equal(1, _tiempo.Activos);

        await cut.InvokeAsync(cut.Instance.Carousel.DisposeAsync().AsTask);

        Assert.Equal(1, CarruselJs.Liberaciones(js.Carrusel));
        Assert.Equal(0, _tiempo.Activos);
        await cut.InvokeAsync(cut.Instance.Carousel.DisposeAsync().AsTask);
        Assert.Equal(1, CarruselJs.Liberaciones(js.Carrusel));
    }

    [Fact]
    public void Slides_OneRemoved_RenumbersAndKeepsCurrent()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Renderizar(p => p.Add(c => c.ActiveIndex, 2).Add(c => c.BindActiveIndex, false));

        cut.Render(p => p.Add(c => c.Diapositivas, 2));

        Assert.Equal(2, Diapositivas(cut).Count);
        Assert.Equal(1, Activa(cut));
        Diapositivas(cut)[1].ShouldHaveAria("label", "2 de 2");
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_WithoutControlsPauseIndicatorsDisabledAndWithoutJs()
    {
        UsarStaticSsr();

        var cut = Renderizar(p => p.Add(c => c.Ride, CarouselRide.OnLoad).Add(c => c.ActiveIndex, 1));

        Assert.Equal(1, Activa(cut));
        Assert.Equal("carousel slide", Raiz(cut).GetAttribute("class"));
        Assert.Empty(cut.FindAll(".carousel-control-prev"));
        Assert.Empty(cut.FindAll(".carousel-control-next"));
        Assert.Empty(cut.FindAll(".p4b-carousel-pause"));
        var indicadores = cut.FindAll(".carousel-indicators > button");
        Assert.Equal(3, indicadores.Count);
        Assert.All(indicadores, b => Assert.True(b.HasAttribute("disabled")));
        indicadores[1].ShouldHaveAria("current", "true");
        cut.Find(".carousel-inner").ShouldHaveAria("live", "polite");
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveWithoutJsOrTimer()
    {
        UsarPrerender();

        var cut = Renderizar(p =>
        {
            p.Add(c => c.Ride, CarouselRide.OnLoad);
            p.SetAssignedRenderMode(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer);
        });

        Assert.Equal("carousel slide pointer-event", Raiz(cut).GetAttribute("class"));
        Assert.NotNull(cut.Find(".carousel-control-next"));
        cut.Find(".p4b-carousel-pause").ShouldHaveAria("label", "Pausar el carrusel");
        cut.Find(".carousel-inner").ShouldHaveAria("live", "off");
        Assert.All(cut.FindAll(".carousel-indicators > button"), b => Assert.False(b.HasAttribute("disabled")));
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }
}
