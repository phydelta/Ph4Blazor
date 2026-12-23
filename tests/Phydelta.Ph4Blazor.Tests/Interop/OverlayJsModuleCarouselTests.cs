using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Interop;

/// <summary>
/// Tests of the <see cref="OverlayJsModule"/> functions for <c>Carousel</c>, <c>Scrollspy</c> and <c>Lightbox</c> (#18):
/// <c>carousel</c>, <c>scrollSpy</c> with its <c>update</c> and the translation of its notifications.
/// </summary>
public class OverlayJsModuleCarouselTests : Ph4BlazorTestContext
{
    private static readonly ElementReference Elemento = new("elemento");

    [Fact]
    public async Task CarouselAsync_PassesElementCallbacksAndOptions()
    {
        var js = CarruselJs.Configurar(JSInterop);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        var handle = await modulo.CarouselAsync(Elemento, callbacks, keyboard: false, touch: true, autoplay: true, pauseOnHover: false);

        Assert.NotNull(handle);
        var argumentos = js.Modulo.Invocations[OverlayJsModule.CarouselFunction][^1].Arguments;
        Assert.Equal(Elemento, argumentos[0]);
        Assert.Same(callbacks, argumentos[1]);
        var opciones = js.OpcionesDelCarrusel();
        Assert.Equal(false, opciones["keyboard"]);
        Assert.Equal(true, opciones["touch"]);
        Assert.Equal(true, opciones["autoplay"]);
        Assert.Equal(false, opciones["pauseOnHover"]);
    }

    [Fact]
    public async Task CarouselAsync_ByDefault_KeyboardAndSwipeWithoutAutoplay()
    {
        var js = CarruselJs.Configurar(JSInterop);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        await modulo.CarouselAsync(Elemento, callbacks);

        var opciones = js.OpcionesDelCarrusel();
        Assert.Equal(true, opciones["keyboard"]);
        Assert.Equal(true, opciones["touch"]);
        Assert.Equal(false, opciones["autoplay"]);
        Assert.Equal(true, opciones["pauseOnHover"]);
    }

    [Fact]
    public async Task ScrollSpyAsync_PassesContainerSectionsAndOptions()
    {
        var js = CarruselJs.Configurar(JSInterop);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        var handle = await modulo.ScrollSpyAsync(Elemento, "caja", ["uno", "dos"], callbacks, offset: 80, smooth: true);

        Assert.NotNull(handle);
        var argumentos = js.Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments;
        Assert.Equal(Elemento, argumentos[0]);
        Assert.Equal("caja", argumentos[1]);
        Assert.Same(callbacks, argumentos[2]);
        var opciones = js.OpcionesDelScrollspy();
        Assert.Equal(["uno", "dos"], Assert.IsType<string[]>(opciones["ids"]));
        Assert.Equal(80, opciones["offset"]);
        Assert.Equal(true, opciones["smooth"]);
    }

    [Fact]
    public async Task UpdateAsync_ScrollSpy_CallsUpdateWithOptions()
    {
        var js = CarruselJs.Configurar(JSInterop);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);
        var handle = await modulo.ScrollSpyAsync(Elemento, null, ["uno"], callbacks);

        await handle!.UpdateAsync(OverlayJsModule.ScrollSpyOptions(["uno", "dos"], 10, smooth: false));

        var opciones = Assert.IsType<Dictionary<string, object?>>(
            js.Scrollspy.Invocations[OverlayJsHandle.UpdateFunction][^1].Arguments[0]);
        Assert.Equal(["uno", "dos"], Assert.IsType<string[]>(opciones["ids"]));
        Assert.Equal(10, opciones["offset"]);
        Assert.Equal(false, opciones["smooth"]);
    }

    [Fact]
    public async Task CarouselAsync_AfterDisposeAsync_ReturnsNullWithoutCallingJavaScript()
    {
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        var modulo = new OverlayJsModule(JSInterop.JSRuntime);
        await modulo.DisposeAsync();

        Assert.Null(await modulo.CarouselAsync(Elemento, callbacks));
        Assert.Null(await modulo.ScrollSpyAsync(Elemento, null, ["uno"], callbacks));
        Assert.Empty(JSInterop.Invocations);
    }

    [Theory]
    [InlineData("next", CarouselDirection.Next)]
    [InlineData("prev", CarouselDirection.Previous)]
    [InlineData("arriba", null)]
    public async Task OnCarouselNavigate_TranslatesDirection(string sentido, CarouselDirection? esperado)
    {
        CarouselDirection? recibido = null;
        var callbacks = new OverlayCallbacks { CarouselNavigated = d => { recibido = d; return Task.CompletedTask; } };

        await callbacks.OnCarouselNavigate(sentido);

        Assert.Equal(esperado, recibido);
    }

    [Theory]
    [InlineData("hover", true, nameof(CarouselPauseReason.Hover))]
    [InlineData("focus", false, nameof(CarouselPauseReason.Focus))]
    [InlineData("reducedMotion", true, nameof(CarouselPauseReason.ReducedMotion))]
    public async Task OnCarouselInteraction_TranslatesReason(string tipo, bool activo, string motivo)
    {
        var esperado = Enum.Parse<CarouselPauseReason>(motivo);
        (CarouselPauseReason Motivo, bool Activo)? recibido = null;
        var callbacks = new OverlayCallbacks
        {
            CarouselInteraction = (m, a) => { recibido = (m, a); return Task.CompletedTask; },
        };

        await callbacks.OnCarouselInteraction(tipo, activo);

        Assert.Equal((esperado, activo), recibido);
    }

    [Fact]
    public async Task OnCarouselInteraction_UnknownReason_DoesNotNotify()
    {
        var llamado = false;
        var callbacks = new OverlayCallbacks { CarouselInteraction = (_, _) => { llamado = true; return Task.CompletedTask; } };

        await callbacks.OnCarouselInteraction("otro", true);

        Assert.False(llamado);
    }

    [Fact]
    public async Task OnScrollspyActivate_WithoutCallback_DoesNotThrow()
    {
        string? recibido = "sin llamar";
        await new OverlayCallbacks().OnScrollspyActivate("uno");
        var callbacks = new OverlayCallbacks { ScrollspyActivated = id => { recibido = id; return Task.CompletedTask; } };

        await callbacks.OnScrollspyActivate(null);

        Assert.Null(recibido);
    }

    [Fact]
    public void JsModule_InRepository_ExportsCarouselAndScrollspyFunctions()
    {
        var modulo = File.ReadAllText(Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor", "wwwroot", "js", "overlay.js"));

        Assert.Contains($"export function {OverlayJsModule.CarouselFunction}(", modulo, StringComparison.Ordinal);
        Assert.Contains($"export function {OverlayJsModule.ScrollSpyFunction}(", modulo, StringComparison.Ordinal);
        Assert.Contains("IntersectionObserver", modulo, StringComparison.Ordinal);
        Assert.Contains("prefers-reduced-motion", modulo, StringComparison.Ordinal);
        Assert.Contains("'OnCarouselNavigate'", modulo, StringComparison.Ordinal);
        Assert.Contains("'OnCarouselInteraction'", modulo, StringComparison.Ordinal);
        Assert.Contains("'OnScrollspyActivate'", modulo, StringComparison.Ordinal);
    }

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}
