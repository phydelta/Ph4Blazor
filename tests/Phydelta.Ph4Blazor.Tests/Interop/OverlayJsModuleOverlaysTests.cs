using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Interop;

/// <summary>
/// Tests of the <see cref="OverlayJsModule"/> functions for <c>Modal</c>, <c>Offcanvas</c> and <c>Toast</c> (#17):
/// <c>layer</c>, the dialog <em>focus trap</em>, <c>reflow</c> and <c>waitForTransition</c>.
/// </summary>
public class OverlayJsModuleOverlaysTests : Ph4BlazorTestContext
{
    private static readonly ElementReference Elemento = new("elemento");
    private static readonly ElementReference Fondo = new("fondo");

    [Fact]
    public async Task LayerAsync_PassesElementBackdropCallbacksAndOptions()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        var handle = await modulo.LayerAsync(Elemento, Fondo, callbacks, backdropClick: false, hideFrom: 992);

        Assert.NotNull(handle);
        var argumentos = js.Modulo.Invocations[OverlayJsModule.LayerFunction][^1].Arguments;
        Assert.Equal(Elemento, argumentos[0]);
        Assert.Equal(Fondo, argumentos[1]);
        Assert.Same(callbacks, argumentos[2]);
        Assert.Equal(false, js.OpcionesDeCapa()["backdrop"]);
        Assert.Equal(992, js.OpcionesDeCapa()["hideFrom"]);
    }

    [Fact]
    public async Task LayerAsync_ByDefault_BackdropIsElementItselfWithoutBreakpoint()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        await modulo.LayerAsync(Elemento, null, callbacks);

        Assert.Null(js.Modulo.Invocations[OverlayJsModule.LayerFunction][^1].Arguments[1]);
        Assert.Equal(true, js.OpcionesDeCapa()["backdrop"]);
        Assert.Equal(0, js.OpcionesDeCapa()["hideFrom"]);
    }

    [Fact]
    public async Task TrapDialogFocusAsync_FocusesAutofocusAndReturnsFocus()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        var handle = await modulo.TrapDialogFocusAsync(Elemento);

        Assert.NotNull(handle);
        Assert.Equal(Elemento, js.Modulo.Invocations[OverlayJsModule.TrapFocusFunction][^1].Arguments[0]);
        Assert.Equal("autofocus", js.OpcionesDeFoco()["initialFocus"]);
        Assert.Equal(true, js.OpcionesDeFoco()["restoreFocus"]);
    }

    [Fact]
    public async Task ReflowAndWaitForTransition_WithJavaScript_ReturnTrue()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        await using var modulo = new OverlayJsModule(JSInterop.JSRuntime);

        Assert.True(await modulo.ReflowAsync(Elemento));
        Assert.True(await modulo.WaitForTransitionAsync(Elemento));
        Assert.Equal(Elemento, js.Modulo.Invocations[OverlayJsModule.WaitForTransitionFunction][^1].Arguments[0]);
    }

    public static TheoryData<Exception> ErroresDelNavegador =>
    [
        new JSException("El elemento ya no está en el DOM"),
        new JSDisconnectedException("Circuito cerrado"),
        new TaskCanceledException(),
        new InvalidOperationException("JavaScript interop calls cannot be issued at this time."),
    ];

    [Theory]
    [MemberData(nameof(ErroresDelNavegador))]
    public async Task WaitForTransitionAsync_BrowserFailure_ReturnsFalseWithoutThrowing(Exception error)
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        modulo.SetupVoid(OverlayJsModule.WaitForTransitionFunction, _ => true).SetException(error);
        await using var overlay = new OverlayJsModule(JSInterop.JSRuntime);

        Assert.False(await overlay.WaitForTransitionAsync(Elemento));
    }

    [Fact]
    public async Task ReflowAsync_AfterDisposeAsync_ReturnsFalseWithoutCallingJavaScript()
    {
        var overlay = new OverlayJsModule(JSInterop.JSRuntime);
        await overlay.DisposeAsync();

        Assert.False(await overlay.ReflowAsync(Elemento));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task OverlayCallbacks_Breakpoint_TranslatesToReason()
    {
        OverlayDismissReason? recibido = null;
        var callbacks = new OverlayCallbacks { Dismissed = r => { recibido = r; return Task.CompletedTask; } };

        await callbacks.OnOverlayDismiss("breakpoint");

        Assert.Equal(OverlayDismissReason.Breakpoint, recibido);
    }

    [Fact]
    public void JsModule_InRepository_ExportsOverlayFunctions()
    {
        var modulo = File.ReadAllText(Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor", "wwwroot", "js", "overlay.js"));

        foreach (var funcion in new[]
        {
            OverlayJsModule.LayerFunction, OverlayJsModule.ReflowFunction, OverlayJsModule.WaitForTransitionFunction,
        })
        {
            Assert.Contains($"export function {funcion}(", modulo, StringComparison.Ordinal);
        }
        Assert.Contains("'breakpoint'", modulo, StringComparison.Ordinal);
        Assert.Contains("initialFocus === 'autofocus'", modulo, StringComparison.Ordinal);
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
