using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Expected JS calls (strict mode) of <c>Carousel</c>, <c>Scrollspy</c> and <c>Lightbox</c> (#18): the support module,
/// its behaviors with <c>dispose</c> (<c>carousel</c>, <c>scrollSpy</c> with <c>update</c>) and the waits of
/// the animation (<c>reflow</c>, <c>waitForTransition</c>), which finish immediately by default.
/// </summary>
internal sealed class CarruselJs
{
    private CarruselJs(BunitJSModuleInterop modulo, bool transiciones, bool transicionManual)
    {
        Modulo = modulo;
        Carrusel = Objeto(OverlayJsModule.CarouselFunction);
        Scrollspy = Objeto(OverlayJsModule.ScrollSpyFunction);
        Scrollspy.SetupVoid(OverlayJsHandle.UpdateFunction, _ => true).SetVoidResult();
        if (transiciones)
        {
            modulo.SetupVoid(OverlayJsModule.ReflowFunction, _ => true).SetVoidResult();
            Transicion = modulo.SetupVoid(OverlayJsModule.WaitForTransitionFunction, _ => true);
            if (!transicionManual)
            {
                Transicion.SetVoidResult();
            }
        }
    }

    /// <summary>The <c>overlay.js</c> module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>carousel</c> (keyboard, gesture and pause).</summary>
    public BunitJSModuleInterop Carrusel { get; }

    /// <summary>The object returned by <c>scrollSpy</c>.</summary>
    public BunitJSModuleInterop Scrollspy { get; }

    /// <summary>The wait for the end of the transition; with <c>transicionManual</c>, it is completed with <c>SetVoidResult()</c>.</summary>
    public JSRuntimeInvocationHandler? Transicion { get; }

    /// <summary>Configures the context's JS interop for the carousel and the scrollspy.</summary>
    /// <param name="js">bUnit's JS interop.</param>
    /// <param name="transicionManual">Whether the wait for the end of the animation does not finish until <c>Transicion.SetVoidResult()</c> is called.</param>
    public static CarruselJs Configurar(BunitJSInterop js, bool transicionManual = false)
    {
        ArgumentNullException.ThrowIfNull(js);
        return new CarruselJs(js.SetupModule(OverlayJsModule.ModulePath), transiciones: true, transicionManual);
    }

    /// <summary>The same on the module already configured for a modal (Lightbox): it reuses its transition waits.</summary>
    public static CarruselJs Configurar(SuperposicionJs superposicion)
    {
        ArgumentNullException.ThrowIfNull(superposicion);
        return new CarruselJs(superposicion.Modulo, transiciones: false, transicionManual: false);
    }

    /// <summary>Number of calls to a function of the module.</summary>
    public int Llamadas(string funcion) => Modulo.Invocations[funcion].Count;

    /// <summary>Number of <c>dispose</c> calls of a behavior.</summary>
    public static int Liberaciones(BunitJSModuleInterop objeto)
    {
        ArgumentNullException.ThrowIfNull(objeto);
        return objeto.Invocations[OverlayJsHandle.DisposeFunction].Count;
    }

    /// <summary>The callbacks of the last <c>carousel</c>, to simulate arrows, gestures or the pause.</summary>
    public OverlayCallbacks CallbacksDelCarrusel() =>
        Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            Modulo.Invocations[OverlayJsModule.CarouselFunction][^1].Arguments[1]).Value;

    /// <summary>The options of the last <c>carousel</c>.</summary>
    public Dictionary<string, object?> OpcionesDelCarrusel() =>
        Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.CarouselFunction][^1].Arguments[2]);

    /// <summary>The callbacks of the last <c>scrollSpy</c>, to simulate reaching a section.</summary>
    public OverlayCallbacks CallbacksDelScrollspy() =>
        Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments[2]).Value;

    /// <summary>The options of the last <c>scrollSpy</c> (<c>ids</c>, <c>offset</c>, <c>smooth</c>).</summary>
    public Dictionary<string, object?> OpcionesDelScrollspy() =>
        Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments[3]);

    private BunitJSModuleInterop Objeto(string funcion)
    {
        var objeto = Modulo.SetupModule(funcion, _ => true);
        objeto.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
        return objeto;
    }
}
