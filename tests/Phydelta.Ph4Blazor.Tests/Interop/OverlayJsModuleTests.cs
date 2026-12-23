// BL0016 (.NET 11): the doubles of IJSRuntime/IJSObjectReference are forwarded between their own overloads.
#pragma warning disable BL0016
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Interop;

/// <summary>
/// Tests of the access to the JS support module (<see cref="OverlayJsModule"/>, <see cref="OverlayJsHandle"/>,
/// <see cref="FloatingOptions"/> and <see cref="OverlayCallbacks"/>). Deferred loading, the release of the module and
/// the browser failures are tested with a test <see cref="IJSRuntime"/>; the calls, with the strict JS interop
/// of bUnit.
/// </summary>
public class OverlayJsModuleTests : Ph4BlazorTestContext
{
    private static readonly ElementReference Referencia = new("referencia");
    private static readonly ElementReference Flotante = new("flotante");

    [Fact]
    public void Constructor_WithoutCalls_DoesNotImportModule()
    {
        var js = new RuntimeDePrueba();

        _ = new OverlayJsModule(js);

        Assert.Equal(0, js.Importaciones);
    }

    [Fact]
    public async Task PositionAsync_SeveralCalls_ImportsModuleOnlyOnce()
    {
        var js = new RuntimeDePrueba();
        var modulo = new OverlayJsModule(js);

        var primero = await modulo.PositionAsync(Referencia, Flotante, new FloatingOptions());
        var segundo = await modulo.LockScrollAsync();

        Assert.NotNull(primero);
        Assert.NotNull(segundo);
        Assert.Equal(1, js.Importaciones);
        Assert.Equal([OverlayJsModule.PositionFunction, OverlayJsModule.LockScrollFunction], js.Modulo.Llamadas);
    }

    [Fact]
    public async Task DisposeAsync_AfterUse_ReleasesModule()
    {
        var js = new RuntimeDePrueba();
        var modulo = new OverlayJsModule(js);
        await modulo.LockScrollAsync();

        await modulo.DisposeAsync();
        await modulo.DisposeAsync();

        Assert.Equal(1, js.Modulo.Liberaciones);
    }

    [Fact]
    public async Task DisposeAsync_WithoutUse_ImportsNothing()
    {
        var js = new RuntimeDePrueba();

        await new OverlayJsModule(js).DisposeAsync();

        Assert.Equal(0, js.Importaciones);
    }

    [Fact]
    public async Task DisposeAsync_DisconnectedCircuit_DoesNotThrow()
    {
        var js = new RuntimeDePrueba();
        js.Modulo.ErrorAlLiberar = new JSDisconnectedException("Circuito cerrado");
        var modulo = new OverlayJsModule(js);
        await modulo.LockScrollAsync();

        var error = await Record.ExceptionAsync(async () => await modulo.DisposeAsync());

        Assert.Null(error);
    }

    [Fact]
    public async Task PositionAsync_NoJavaScriptInPrerender_ReturnsNullAndRetriesLater()
    {
        var js = new RuntimeDePrueba
        {
            ErrorAlImportar = new InvalidOperationException("JavaScript interop calls cannot be issued at this time."),
        };
        var modulo = new OverlayJsModule(js);

        var handle = await modulo.PositionAsync(Referencia, Flotante, new FloatingOptions());
        js.ErrorAlImportar = null;
        var reintento = await modulo.PositionAsync(Referencia, Flotante, new FloatingOptions());

        Assert.Null(handle);
        Assert.NotNull(reintento);
        Assert.Equal(2, js.Importaciones);
    }

    [Fact]
    public async Task PositionAsync_DisconnectedCircuit_ReturnsNull()
    {
        var js = new RuntimeDePrueba { ErrorAlImportar = new JSDisconnectedException("Circuito cerrado") };

        var handle = await new OverlayJsModule(js).PositionAsync(Referencia, Flotante, new FloatingOptions());

        Assert.Null(handle);
    }

    [Fact]
    public async Task PositionAsync_AfterDisposeAsync_ReturnsNullWithoutCallingJavaScript()
    {
        var js = new RuntimeDePrueba();
        var modulo = new OverlayJsModule(js);
        await modulo.DisposeAsync();

        var handle = await modulo.PositionAsync(Referencia, Flotante, new FloatingOptions());

        Assert.Null(handle);
        Assert.Equal(0, js.Importaciones);
    }

    [Fact]
    public async Task OverlayJsHandle_DisposeAsync_CallsDisposeAndReleasesReferenceOnce()
    {
        var objeto = new ObjetoDePrueba();
        var handle = new OverlayJsHandle(objeto);

        await handle.DisposeAsync();
        await handle.DisposeAsync();
        await handle.UpdateAsync(new FloatingOptions());

        Assert.Equal([OverlayJsHandle.DisposeFunction], objeto.Llamadas);
        Assert.Equal(1, objeto.Liberaciones);
    }

    [Fact]
    public async Task OverlayJsHandle_DisposeAsyncDisconnected_DoesNotThrow()
    {
        var objeto = new ObjetoDePrueba { ErrorAlInvocar = new JSDisconnectedException("Circuito cerrado") };

        var error = await Record.ExceptionAsync(async () => await new OverlayJsHandle(objeto).DisposeAsync());

        Assert.Null(error);
    }

    [Fact]
    public async Task OverlayJsHandle_UpdateAsync_PassesNewOptions()
    {
        var objeto = new ObjetoDePrueba();

        await new OverlayJsHandle(objeto).UpdateAsync(new FloatingOptions { Side = Placement.Top });

        Assert.Equal([OverlayJsHandle.UpdateFunction], objeto.Llamadas);
        Assert.Equal("top", Assert.IsType<Dictionary<string, object?>>(objeto.Argumentos[0]![0])["side"]);
    }

    [Fact]
    public async Task Functions_WithBunitJsInterop_PassExpectedArguments()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        foreach (var funcion in new[]
        {
            OverlayJsModule.DismissFunction, OverlayJsModule.NavigateFunction, OverlayJsModule.HoverFunction,
            OverlayJsModule.TrapFocusFunction, OverlayJsModule.ObserveResizeFunction,
        })
        {
            modulo.SetupModule(funcion, _ => true);
        }
        await using var overlay = new OverlayJsModule(JSInterop.JSRuntime);
        using var callbacks = DotNetObjectReference.Create(new OverlayCallbacks());

        Assert.NotNull(await overlay.DismissAsync(Referencia, Flotante, callbacks, click: false));
        Assert.NotNull(await overlay.NavigateAsync(Referencia, Flotante, "[role=menuitem]", OverlayInitialFocus.Last));
        Assert.NotNull(await overlay.HoverAsync(Referencia, callbacks, 992));
        Assert.NotNull(await overlay.TrapFocusAsync(Flotante, restoreFocus: false));
        Assert.NotNull(await overlay.ObserveResizeAsync(Flotante, callbacks));

        var cierre = Opciones(modulo, OverlayJsModule.DismissFunction, 3);
        Assert.Equal(true, cierre["escape"]);
        Assert.Equal(false, cierre["click"]);
        Assert.Equal(true, cierre["focusOut"]);
        var teclado = Opciones(modulo, OverlayJsModule.NavigateFunction, 2);
        Assert.Equal("[role=menuitem]", teclado["itemSelector"]);
        Assert.Equal("last", teclado["initialFocus"]);
        Assert.Equal(992, Opciones(modulo, OverlayJsModule.HoverFunction, 2)["minWidth"]);
        var trampa = Opciones(modulo, OverlayJsModule.TrapFocusFunction, 1);
        Assert.Equal(true, trampa["initialFocus"]);
        Assert.Equal(false, trampa["restoreFocus"]);
        Assert.Same(callbacks, modulo.Invocations[OverlayJsModule.ObserveResizeFunction][0].Arguments[1]);
    }

    private static Dictionary<string, object?> Opciones(BunitJSModuleInterop modulo, string funcion, int indice) =>
        Assert.IsType<Dictionary<string, object?>>(modulo.Invocations[funcion][0].Arguments[indice]);

    [Fact]
    public void FloatingOptions_ByDefault_BottomStartWithFlipAndShift()
    {
        var js = new FloatingOptions().ToJs();

        Assert.Equal("bottom", js["side"]);
        Assert.Equal("start", js["align"]);
        Assert.Null(js["alignProperty"]);
        Assert.Equal(0d, js["offset"]);
        Assert.Equal(true, js["flip"]);
        Assert.Equal(true, js["shift"]);
        Assert.Equal(0d, js["padding"]);
        Assert.Equal("absolute", js["strategy"]);
    }

    [Theory]
    [InlineData(Placement.Top, "top")]
    [InlineData(Placement.Bottom, "bottom")]
    [InlineData(Placement.Start, "start")]
    [InlineData(Placement.End, "end")]
    public void FloatingOptions_Side_TranslatesToLogicalSide(Placement lado, string esperado)
    {
        Assert.Equal(esperado, new FloatingOptions { Side = lado }.ToJs()["side"]);
    }

    [Fact]
    public void FloatingOptions_CenteredFixedAndWithoutMiddleware_AreTranslated()
    {
        var js = new FloatingOptions
        {
            Alignment = null, Fixed = true, Flip = false, Shift = false, Offset = 8, Padding = 4,
            AlignmentProperty = "--bs-position",
        }.ToJs();

        Assert.Null(js["align"]);
        Assert.Equal("fixed", js["strategy"]);
        Assert.Equal(false, js["flip"]);
        Assert.Equal(false, js["shift"]);
        Assert.Equal(8d, js["offset"]);
        Assert.Equal(4d, js["padding"]);
        Assert.Equal("--bs-position", js["alignProperty"]);
        Assert.Equal("end", new FloatingOptions { Alignment = FloatingAlignment.End }.ToJs()["align"]);
    }

    [Theory]
    [InlineData("escape", nameof(OverlayDismissReason.Escape))]
    [InlineData("outside", nameof(OverlayDismissReason.ClickOutside))]
    [InlineData("inside", nameof(OverlayDismissReason.ClickInside))]
    [InlineData("focusout", nameof(OverlayDismissReason.FocusOutside))]
    public async Task OverlayCallbacks_OnOverlayDismiss_TranslatesReason(string motivo, string esperado)
    {
        OverlayDismissReason? recibido = null;
        var callbacks = new OverlayCallbacks { Dismissed = r => { recibido = r; return Task.CompletedTask; } };

        await callbacks.OnOverlayDismiss(motivo);

        Assert.Equal(Enum.Parse<OverlayDismissReason>(esperado), recibido);
    }

    [Fact]
    public async Task OverlayCallbacks_WithoutDelegatesOrUnknownReason_DoNothing()
    {
        var recibidos = 0;
        var callbacks = new OverlayCallbacks { Dismissed = _ => { recibidos++; return Task.CompletedTask; } };

        await callbacks.OnOverlayDismiss("otro");
        await new OverlayCallbacks().OnOverlayDismiss("escape");
        await new OverlayCallbacks().OnOverlayHover(true);
        await new OverlayCallbacks().OnOverlayResize(10, 20);

        Assert.Equal(0, recibidos);
    }

    [Fact]
    public async Task OverlayCallbacks_HoverAndResize_CallTheirDelegates()
    {
        bool? entrado = null;
        (double, double)? tamano = null;
        var callbacks = new OverlayCallbacks
        {
            Hovered = e => { entrado = e; return Task.CompletedTask; },
            Resized = (w, h) => { tamano = (w, h); return Task.CompletedTask; },
        };

        await callbacks.OnOverlayHover(true);
        await callbacks.OnOverlayResize(120, 40);

        Assert.True(entrado);
        Assert.Equal((120d, 40d), tamano);
    }

    [Fact]
    public void JsModule_InRepository_ImportsFloatingUiCopyWithRelativePath()
    {
        var raiz = RaizDelRepositorio();
        var wwwroot = Path.Join(raiz, "src", "Phydelta.Ph4Blazor", "wwwroot");
        var modulo = File.ReadAllText(Path.Join(wwwroot, "js", "overlay.js"));
        var dom = File.ReadAllText(Path.Join(wwwroot, "vendor", "floating-ui", "floating-ui.dom.js"));

        Assert.EndsWith("/js/overlay.js", OverlayJsModule.ModulePath, StringComparison.Ordinal);
        Assert.Contains("from '../vendor/floating-ui/floating-ui.dom.js'", modulo, StringComparison.Ordinal);
        Assert.Contains("from\"./floating-ui.core.js\"", dom, StringComparison.Ordinal);
        Assert.DoesNotContain("@floating-ui/core\"", dom, StringComparison.Ordinal);
        Assert.StartsWith("/*! @floating-ui/dom 1.8.0", dom, StringComparison.Ordinal);
        Assert.True(File.Exists(Path.Join(wwwroot, "vendor", "floating-ui", "floating-ui.core.js")));
        Assert.Contains("MIT License", File.ReadAllText(Path.Join(wwwroot, "vendor", "floating-ui", "LICENSE.txt")), StringComparison.Ordinal);
        foreach (var funcion in new[]
        {
            OverlayJsModule.PositionFunction, OverlayJsModule.DismissFunction, OverlayJsModule.NavigateFunction,
            OverlayJsModule.HoverFunction, OverlayJsModule.TrapFocusFunction, OverlayJsModule.LockScrollFunction,
            OverlayJsModule.ObserveResizeFunction,
        })
        {
            Assert.Contains($"export function {funcion}(", modulo, StringComparison.Ordinal);
        }
    }

    // Tooltip and Popover (#16): arrow, side attribute, wait for the first placement and ARIA annotations.

    [Fact]
    public void FloatingOptions_WithoutTooltipOptions_DoesNotSendThem()
    {
        var js = new FloatingOptions().ToJs();

        Assert.False(js.ContainsKey("arrowPadding"));
        Assert.False(js.ContainsKey("placementAttribute"));
        Assert.False(js.ContainsKey("awaitFirst"));
    }

    [Fact]
    public void FloatingOptions_TooltipOptions_AreTranslated()
    {
        var js = new FloatingOptions
        {
            ArrowPadding = 4, PlacementAttribute = "data-popper-placement", WaitForFirstPosition = true,
        }.ToJs();

        Assert.Equal(4d, js["arrowPadding"]);
        Assert.Equal("data-popper-placement", js["placementAttribute"]);
        Assert.Equal(true, js["awaitFirst"]);
    }

    [Fact]
    public async Task PositionAsync_WithArrow_PassesItAsFourthArgument()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        modulo.SetupModule(OverlayJsModule.PositionFunction, _ => true);
        await using var overlay = new OverlayJsModule(JSInterop.JSRuntime);
        var flecha = new ElementReference("flecha");

        Assert.NotNull(await overlay.PositionAsync(Referencia, Flotante, new FloatingOptions()));
        Assert.NotNull(await overlay.PositionAsync(Referencia, Flotante, new FloatingOptions(), flecha));

        var llamadas = modulo.Invocations[OverlayJsModule.PositionFunction];
        Assert.Equal(3, llamadas[0].Arguments.Count);
        Assert.Equal(4, llamadas[1].Arguments.Count);
        Assert.Equal(flecha, llamadas[1].Arguments[3]);
    }

    [Fact]
    public async Task AnnotateAsync_PassesContainerAndAttributes()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        modulo.SetupModule(OverlayJsModule.AnnotateFunction, _ => true);
        await using var overlay = new OverlayJsModule(JSInterop.JSRuntime);
        var atributos = new Dictionary<string, string?> { ["aria-describedby"] = "p4b-tooltip-1" };

        Assert.NotNull(await overlay.AnnotateAsync(Referencia, atributos));

        var llamada = Assert.Single(modulo.Invocations[OverlayJsModule.AnnotateFunction]);
        Assert.Equal(Referencia, llamada.Arguments[0]);
        Assert.Same(atributos, llamada.Arguments[1]);
    }

    [Fact]
    public async Task OverlayJsHandle_SetAttributesAsync_CallsSetUntilReleased()
    {
        var objeto = new ObjetoDePrueba();
        var handle = new OverlayJsHandle(objeto);
        var atributos = new Dictionary<string, string?> { ["aria-expanded"] = "false" };

        await handle.SetAttributesAsync(atributos);
        await handle.DisposeAsync();
        await handle.SetAttributesAsync(atributos);

        Assert.Equal([OverlayJsHandle.SetFunction, OverlayJsHandle.DisposeFunction], objeto.Llamadas);
        Assert.Same(atributos, objeto.Argumentos[0]![0]);
    }

    [Fact]
    public async Task OverlayJsHandle_SetAttributesAsyncDisconnected_DoesNotThrow()
    {
        var objeto = new ObjetoDePrueba { ErrorAlInvocar = new JSDisconnectedException("Circuito cerrado") };

        var error = await Record.ExceptionAsync(async () =>
            await new OverlayJsHandle(objeto).SetAttributesAsync(new Dictionary<string, string?>()));

        Assert.Null(error);
    }

    [Fact]
    public void JsModule_InRepository_ExportsAnnotateAndUsesArrowMiddleware()
    {
        var modulo = File.ReadAllText(Path.Join(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor", "wwwroot", "js", "overlay.js"));

        Assert.Contains($"export function {OverlayJsModule.AnnotateFunction}(", modulo, StringComparison.Ordinal);
        Assert.Contains("import { arrow,", modulo, StringComparison.Ordinal);
        Assert.Contains($"  {OverlayJsHandle.SetFunction}(attributes)", modulo, StringComparison.Ordinal);
    }

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }

    /// <summary><see cref="IJSRuntime"/> that only serves <c>import</c> and returns <see cref="Modulo"/>.</summary>
    private sealed class RuntimeDePrueba : IJSRuntime
    {
        public ObjetoDePrueba Modulo { get; } = new();

        public int Importaciones { get; private set; }

        public Exception? ErrorAlImportar { get; set; }

        public ValueTask<TValue> InvokeAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.PublicProperties)] TValue>(
            string identifier, object?[]? args) => InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.PublicProperties)] TValue>(
            string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Assert.Equal("import", identifier);
            Importaciones++;
            if (ErrorAlImportar is not null)
            {
                return ValueTask.FromException<TValue>(ErrorAlImportar);
            }

            object modulo = Modulo;
            return ValueTask.FromResult((TValue)modulo);
        }
    }

    /// <summary><see cref="IJSObjectReference"/> that records the calls and returns test objects.</summary>
    private sealed class ObjetoDePrueba : IJSObjectReference
    {
        public List<string> Llamadas { get; } = [];

        public List<object?[]?> Argumentos { get; } = [];

        public int Liberaciones { get; private set; }

        public Exception? ErrorAlInvocar { get; set; }

        public Exception? ErrorAlLiberar { get; set; }

        public ValueTask<TValue> InvokeAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.PublicProperties)] TValue>(
            string identifier, object?[]? args) => InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.PublicProperties)] TValue>(
            string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Llamadas.Add(identifier);
            Argumentos.Add(args);
            if (ErrorAlInvocar is not null)
            {
                return ValueTask.FromException<TValue>(ErrorAlInvocar);
            }

            object? objeto = typeof(TValue) == typeof(IJSObjectReference) ? new ObjetoDePrueba() : null;
            return ValueTask.FromResult(objeto is TValue valor ? valor : default!);
        }

        public ValueTask DisposeAsync()
        {
            if (ErrorAlLiberar is not null)
            {
                return ValueTask.FromException(ErrorAlLiberar);
            }

            Liberaciones++;
            return ValueTask.CompletedTask;
        }
    }
}
