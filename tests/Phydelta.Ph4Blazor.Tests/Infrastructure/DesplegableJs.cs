using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Expected JS calls (strict mode) of an open <c>Dropdown</c>: the support module and its behaviors
/// with <c>dispose</c>/<c>update</c> (<c>position</c>, <c>dismiss</c>, <c>navigate</c>, <c>hover</c>). They are used by the
/// top-bar widgets (#28), which are dropdowns, and by <c>SearchBox</c> (only <c>dismiss</c>).
/// </summary>
internal sealed class DesplegableJs
{
    private DesplegableJs(BunitJSModuleInterop modulo)
    {
        Modulo = modulo;
        Posicion = Objeto(OverlayJsModule.PositionFunction);
        Cierre = Objeto(OverlayJsModule.DismissFunction);
        Teclado = Objeto(OverlayJsModule.NavigateFunction);
        Hover = Objeto(OverlayJsModule.HoverFunction);
    }

    /// <summary>The <c>overlay.js</c> module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>position</c>.</summary>
    public BunitJSModuleInterop Posicion { get; }

    /// <summary>The object returned by <c>dismiss</c> (outside click and Escape).</summary>
    public BunitJSModuleInterop Cierre { get; }

    /// <summary>The object returned by <c>navigate</c> (menu arrows).</summary>
    public BunitJSModuleInterop Teclado { get; }

    /// <summary>The object returned by <c>hover</c>.</summary>
    public BunitJSModuleInterop Hover { get; }

    /// <summary>Configures the context's JS interop for the dropdowns.</summary>
    public static DesplegableJs Configurar(BunitJSInterop js)
    {
        ArgumentNullException.ThrowIfNull(js);
        return new DesplegableJs(js.SetupModule(OverlayJsModule.ModulePath));
    }

    /// <summary>Number of calls to a function of the module.</summary>
    public int Llamadas(string funcion) => Modulo.Invocations[funcion].Count;

    /// <summary>Number of <c>dispose</c> calls of a behavior.</summary>
    public static int Liberaciones(BunitJSModuleInterop objeto)
    {
        ArgumentNullException.ThrowIfNull(objeto);
        return objeto.Invocations[OverlayJsHandle.DisposeFunction].Count;
    }

    /// <summary>The callbacks of the last <c>dismiss</c>, to simulate the outside click or focus leaving.</summary>
    public OverlayCallbacks CallbacksDelCierre() =>
        Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            Modulo.Invocations[OverlayJsModule.DismissFunction][^1].Arguments[2]).Value;

    private BunitJSModuleInterop Objeto(string funcion)
    {
        var objeto = Modulo.SetupModule(funcion, _ => true);
        objeto.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
        objeto.SetupVoid(OverlayJsHandle.UpdateFunction, _ => true).SetVoidResult();
        return objeto;
    }
}
