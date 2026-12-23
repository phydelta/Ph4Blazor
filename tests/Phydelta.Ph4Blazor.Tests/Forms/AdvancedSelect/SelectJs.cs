using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Forms.AdvancedSelect;

/// <summary>
/// Expected JS calls (strict mode) of <c>Select</c>/<c>MultiSelect</c> (#21): the support module of the popups
/// (<c>dismiss</c>, while the list is open) and the own module <c>SelectBase.razor.js</c> (<c>attach</c> on
/// focus, <c>scrollToOption</c> when moving the active option).
/// </summary>
internal sealed class SelectJs
{
    private SelectJs(BunitJSInterop js)
    {
        Overlay = js.SetupModule(OverlayJsModule.ModulePath);
        Cierre = Overlay.SetupModule(OverlayJsModule.DismissFunction, _ => true);
        Cierre.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();

        Modulo = js.SetupModule(SelectBase<string, string, string>.ModulePath);
        Teclado = Modulo.SetupModule(SelectBase<string, string, string>.AttachFunction, _ => true);
        Teclado.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
        Modulo.SetupVoid(SelectBase<string, string, string>.ScrollFunction, _ => true).SetVoidResult();
    }

    /// <summary>The <c>overlay.js</c> module.</summary>
    public BunitJSModuleInterop Overlay { get; }

    /// <summary>The object returned by <c>dismiss</c>.</summary>
    public BunitJSModuleInterop Cierre { get; }

    /// <summary>The <c>SelectBase.razor.js</c> module.</summary>
    public BunitJSModuleInterop Modulo { get; }

    /// <summary>The object returned by <c>attach</c>.</summary>
    public BunitJSModuleInterop Teclado { get; }

    /// <summary>Configures the context's JS interop.</summary>
    public static SelectJs Configurar(BunitJSInterop js)
    {
        ArgumentNullException.ThrowIfNull(js);
        return new SelectJs(js);
    }

    /// <summary>Number of calls to <c>dismiss</c>.</summary>
    public int Cierres => Overlay.Invocations[OverlayJsModule.DismissFunction].Count;

    /// <summary>Number of <c>dispose</c> calls of a behavior.</summary>
    public static int Liberaciones(BunitJSModuleInterop objeto)
    {
        ArgumentNullException.ThrowIfNull(objeto);
        return objeto.Invocations[OverlayJsHandle.DisposeFunction].Count;
    }

    /// <summary>The callbacks of the last <c>dismiss</c>, to simulate the outside click or focus leaving.</summary>
    public OverlayCallbacks CallbacksDelCierre() =>
        Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            Overlay.Invocations[OverlayJsModule.DismissFunction][^1].Arguments[2]).Value;
}
