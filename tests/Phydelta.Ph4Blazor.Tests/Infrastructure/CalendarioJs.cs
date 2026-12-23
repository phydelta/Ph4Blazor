using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Expected JS calls (strict mode) of <c>DateCalendar</c>, <c>DatePicker</c> and <c>DateRangePicker</c> (#22): the
/// placed module <c>DateCalendar.razor.js</c> (<c>grid</c>, <c>cycleFocus</c>) and, with the dialog open, the support
/// module of the popups (<c>position</c>, <c>dismiss</c>). Each behavior returns an object with <c>dispose</c>.
/// </summary>
internal sealed class CalendarioJs
{
    private CalendarioJs(BunitJSModuleInterop calendario, BunitJSModuleInterop superposicion)
    {
        Calendario = calendario;
        Rejilla = Objeto(calendario, DatePickerJsModule.GridFunction);
        Ciclo = Objeto(calendario, DatePickerJsModule.CycleFocusFunction);
        Superposicion = superposicion;
        Posicion = Objeto(superposicion, OverlayJsModule.PositionFunction);
        Cierre = Objeto(superposicion, OverlayJsModule.DismissFunction);
    }

    /// <summary>The <c>DateCalendar.razor.js</c> module.</summary>
    public BunitJSModuleInterop Calendario { get; }

    /// <summary>The object returned by <c>grid</c> (the navigation keys do not scroll the page).</summary>
    public BunitJSModuleInterop Rejilla { get; }

    /// <summary>The object returned by <c>cycleFocus</c> (Tab wraps around in the dialog).</summary>
    public BunitJSModuleInterop Ciclo { get; }

    /// <summary>The <c>overlay.js</c> module.</summary>
    public BunitJSModuleInterop Superposicion { get; }

    /// <summary>The object returned by <c>position</c>.</summary>
    public BunitJSModuleInterop Posicion { get; }

    /// <summary>The object returned by <c>dismiss</c> (Escape, outside click and focus leaving).</summary>
    public BunitJSModuleInterop Cierre { get; }

    /// <summary>Configures the context's JS interop for the calendar and the dialog.</summary>
    public static CalendarioJs Configurar(BunitJSInterop js)
    {
        ArgumentNullException.ThrowIfNull(js);
        return new CalendarioJs(js.SetupModule(DatePickerJsModule.ModulePath), js.SetupModule(OverlayJsModule.ModulePath));
    }

    /// <summary>Number of <c>dispose</c> calls of a behavior.</summary>
    public static int Liberaciones(BunitJSModuleInterop objeto)
    {
        ArgumentNullException.ThrowIfNull(objeto);
        return objeto.Invocations[OverlayJsHandle.DisposeFunction].Count;
    }

    /// <summary>The callbacks of the last <c>dismiss</c>, to simulate Escape, the outside click or focus leaving.</summary>
    public OverlayCallbacks CallbacksDelCierre() =>
        Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            Superposicion.Invocations[OverlayJsModule.DismissFunction][^1].Arguments[2]).Value;

    private static BunitJSModuleInterop Objeto(BunitJSModuleInterop modulo, string funcion)
    {
        var objeto = modulo.SetupModule(funcion, _ => true);
        objeto.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
        objeto.SetupVoid(OverlayJsHandle.UpdateFunction, _ => true).SetVoidResult();
        return objeto;
    }
}
