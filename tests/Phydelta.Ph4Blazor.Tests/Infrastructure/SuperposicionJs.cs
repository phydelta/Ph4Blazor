using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Expected JS calls (strict mode) of <c>Modal</c>, <c>Offcanvas</c> and <c>Toast</c>: the support module, its
/// behaviors with <c>dispose</c> (<c>layer</c>, <c>lockScroll</c>, <c>trapFocus</c>) and the waits of the transition
/// (<c>reflow</c>, <c>waitForTransition</c>), which finish immediately.
/// </summary>
internal sealed class SuperposicionJs
{
    private SuperposicionJs(BunitJSModuleInterop modulo)
    {
        Modulo = modulo;
        Capa = Objeto(OverlayJsModule.LayerFunction);
        Scroll = Objeto(OverlayJsModule.LockScrollFunction);
        Foco = Objeto(OverlayJsModule.TrapFocusFunction);
        modulo.SetupVoid(OverlayJsModule.ReflowFunction, _ => true).SetVoidResult();
        modulo.SetupVoid(OverlayJsModule.WaitForTransitionFunction, _ => true).SetVoidResult();
    }

    /// <summary>The <c>overlay.js</c> module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>layer</c> (Escape, click on the backdrop and breakpoint).</summary>
    public BunitJSModuleInterop Capa { get; }

    /// <summary>The object returned by <c>lockScroll</c>.</summary>
    public BunitJSModuleInterop Scroll { get; }

    /// <summary>The object returned by <c>trapFocus</c>.</summary>
    public BunitJSModuleInterop Foco { get; }

    /// <summary>Configures the context's JS interop for the overlays.</summary>
    public static SuperposicionJs Configurar(BunitJSInterop js)
    {
        ArgumentNullException.ThrowIfNull(js);
        return new SuperposicionJs(js.SetupModule(OverlayJsModule.ModulePath));
    }

    /// <summary>Number of calls to a function of the module.</summary>
    public int Llamadas(string funcion) =>
        Modulo.Invocations[funcion].Count;

    /// <summary>Number of <c>dispose</c> calls of a behavior.</summary>
    public static int Liberaciones(BunitJSModuleInterop objeto)
    {
        ArgumentNullException.ThrowIfNull(objeto);
        return objeto.Invocations[OverlayJsHandle.DisposeFunction].Count;
    }

    /// <summary>The callbacks of the last layer (<c>layer</c>), to simulate Escape or a click on the backdrop.</summary>
    public OverlayCallbacks Callbacks() =>
        Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            Modulo.Invocations[OverlayJsModule.LayerFunction][^1].Arguments[2]).Value;

    /// <summary>The options of the last layer (<c>backdrop</c>, <c>hideFrom</c>).</summary>
    public Dictionary<string, object?> OpcionesDeCapa() =>
        Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.LayerFunction][^1].Arguments[3]);

    /// <summary>The options of the last <c>trapFocus</c>.</summary>
    public Dictionary<string, object?> OpcionesDeFoco() =>
        Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.TrapFocusFunction][^1].Arguments[1]);

    private BunitJSModuleInterop Objeto(string funcion)
    {
        var objeto = Modulo.SetupModule(funcion, _ => true);
        objeto.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
        return objeto;
    }
}
