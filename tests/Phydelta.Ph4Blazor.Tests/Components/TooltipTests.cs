using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class TooltipTests : Ph4BlazorTestContext
{
    /// <summary>Expected JS calls (strict mode): the module, the position, closing with Escape and the ARIA annotations.</summary>
    internal sealed record ModuloDePrueba(
        BunitJSModuleInterop Modulo,
        BunitJSModuleInterop Posicion,
        BunitJSModuleInterop Cierre,
        BunitJSModuleInterop Anotacion)
    {
        public DotNetObjectReference<OverlayCallbacks> Callbacks() =>
            Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(Modulo.Invocations[OverlayJsModule.DismissFunction][^1].Arguments[2]);

        public JSRuntimeInvocation UltimaPosicion() => Modulo.Invocations[OverlayJsModule.PositionFunction][^1];

        public Dictionary<string, object?> OpcionesDePosicion() =>
            Assert.IsType<Dictionary<string, object?>>(UltimaPosicion().Arguments[2]);

        public Dictionary<string, object?> OpcionesDeCierre() =>
            Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.DismissFunction][^1].Arguments[3]);

        public IReadOnlyDictionary<string, string?> Anotaciones() =>
            Assert.IsAssignableFrom<IReadOnlyDictionary<string, string?>>(Modulo.Invocations[OverlayJsModule.AnnotateFunction][^1].Arguments[1]);
    }

    internal static ModuloDePrueba ConfigurarModulo(BunitJSInterop interop)
    {
        var modulo = interop.SetupModule(OverlayJsModule.ModulePath);
        BunitJSModuleInterop Objeto(string funcion)
        {
            var objeto = modulo.SetupModule(funcion, _ => true);
            objeto.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
            objeto.SetupVoid(OverlayJsHandle.UpdateFunction, _ => true).SetVoidResult();
            objeto.SetupVoid(OverlayJsHandle.SetFunction, _ => true).SetVoidResult();
            return objeto;
        }

        return new ModuloDePrueba(
            modulo,
            Objeto(OverlayJsModule.PositionFunction),
            Objeto(OverlayJsModule.DismissFunction),
            Objeto(OverlayJsModule.AnnotateFunction));
    }

    private ModuloDePrueba ConfigurarModulo() => ConfigurarModulo(JSInterop);

    private IRenderedComponent<Tooltip> RenderTooltip(Action<ComponentParameterCollectionBuilder<Tooltip>>? parametros = null) =>
        Render<Tooltip>(p =>
        {
            p.Add(c => c.Text, "Texto de ayuda").AddChildContent("<button type=\"button\">Botón</button>");
            parametros?.Invoke(p);
        });

    private static IElement Envoltorio(IRenderedComponent<Tooltip> cut) => cut.Find("span");

    private static IElement? Flotante(IRenderedComponent<Tooltip> cut) => cut.FindAll("div.tooltip").SingleOrDefault();

    private static Task EntrarAsync(IRenderedComponent<Tooltip> cut) => Envoltorio(cut).TriggerEventAsync("onmouseenter", new MouseEventArgs());

    private static Task SalirAsync(IRenderedComponent<Tooltip> cut) => Envoltorio(cut).TriggerEventAsync("onmouseleave", new MouseEventArgs());

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_WrapsClosedContentWithoutJavaScript()
    {
        var cut = RenderTooltip();

        var envoltorio = Envoltorio(cut);
        Assert.Equal("d-inline-block", envoltorio.GetAttribute("class"));
        Assert.Equal("Botón", envoltorio.QuerySelector("button")!.TextContent);
        Assert.False(envoltorio.HasAttribute("title"));
        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Default_ListensToPointerAndFocusButNotClick()
    {
        var cut = RenderTooltip();

        var envoltorio = Envoltorio(cut);
        Assert.True(envoltorio.HasAttribute("blazor:onmouseenter"));
        Assert.True(envoltorio.HasAttribute("blazor:onmouseleave"));
        Assert.True(envoltorio.HasAttribute("blazor:onfocusin"));
        Assert.True(envoltorio.HasAttribute("blazor:onfocusout"));
        Assert.False(envoltorio.HasAttribute("blazor:onclick"));
    }

    [Theory]
    [InlineData(TooltipTrigger.Click, "blazor:onclick", "blazor:onmouseenter")]
    [InlineData(TooltipTrigger.Focus, "blazor:onfocusin", "blazor:onmouseenter")]
    [InlineData(TooltipTrigger.Hover, "blazor:onmouseenter", "blazor:onfocusin")]
    public void Render_WithTrigger_ListensOnlyToChosenEvents(TooltipTrigger disparador, string escucha, string noEscucha)
    {
        var cut = RenderTooltip(p => p.Add(c => c.Trigger, disparador));

        Assert.True(Envoltorio(cut).HasAttribute(escucha));
        Assert.False(Envoltorio(cut).HasAttribute(noEscucha));
    }

    [Fact]
    public void Render_Manual_ListensToNoEvents()
    {
        var cut = RenderTooltip(p => p.Add(c => c.Trigger, TooltipTrigger.Manual));

        Assert.DoesNotContain(Envoltorio(cut).Attributes, a => a.Name.StartsWith("blazor:on", StringComparison.Ordinal));
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_AppliesMergedToWrapper()
    {
        var cut = RenderTooltip(p => p
            .Add(c => c.Id, "ayuda")
            .Add(c => c.Class, "me-2 d-inline-block")
            .Add(c => c.Style, "color: red")
            .AddUnmatched("data-prueba", "tooltip"));

        var envoltorio = Envoltorio(cut);
        Assert.Equal("ayuda", envoltorio.Id);
        envoltorio.ShouldHaveClasses("d-inline-block", "me-2");
        envoltorio.ShouldHaveNoDuplicateClasses();
        Assert.Equal("color: red", envoltorio.GetAttribute("style"));
        Assert.Equal("tooltip", envoltorio.GetAttribute("data-prueba"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Opening and position
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task MouseEnter_OpensPlacesWithArrowAndShowsAfterFirstPlacement()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();

        await EntrarAsync(cut);

        var tooltip = Flotante(cut)!;
        // Initial position with a class, no style attribute (strict CSP, #75): overlay.js places it through CSSOM.
        Assert.Equal("tooltip bs-tooltip-auto p4b-floating fade show", tooltip.GetAttribute("class"));
        tooltip.ShouldHaveRole("tooltip");
        Assert.StartsWith("p4b-tooltip-", tooltip.Id, StringComparison.Ordinal);
        Assert.Null(tooltip.GetAttribute("style"));
        Assert.Equal("tooltip-arrow", tooltip.Children[0].GetAttribute("class"));
        Assert.Equal("tooltip-inner", tooltip.Children[1].GetAttribute("class"));
        Assert.Equal("Texto de ayuda", tooltip.Children[1].TextContent);
        Assert.True(cut.Instance.IsOpen);

        var posicion = js.UltimaPosicion();
        Assert.Equal(4, posicion.Arguments.Count); // reference, floating, options and arrow
        var opciones = js.OpcionesDePosicion();
        Assert.Equal("top", opciones["side"]);
        Assert.Null(opciones["align"]);
        Assert.Equal(6d, opciones["offset"]);
        Assert.Equal("fixed", opciones["strategy"]);
        Assert.Equal(4d, opciones["arrowPadding"]);
        Assert.Equal("data-popper-placement", opciones["placementAttribute"]);
        Assert.Equal(true, opciones["awaitFirst"]);
    }

    [Fact]
    public async Task MouseEnter_OnlyEscapeClosesAndButtonIsDescribedByTooltip()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();

        await EntrarAsync(cut);

        var cierre = js.OpcionesDeCierre();
        Assert.Equal(true, cierre["escape"]);
        Assert.Equal(false, cierre["click"]);
        Assert.Equal(false, cierre["focusOut"]);
        Assert.Equal(Flotante(cut)!.Id, js.Anotaciones()["aria-describedby"]);
    }

    [Fact]
    public async Task MouseLeave_ClosesAndReleasesBrowserBehaviors()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();
        await EntrarAsync(cut);

        await SalirAsync(cut);

        Assert.Null(Flotante(cut));
        Assert.False(cut.Instance.IsOpen);
        Assert.Single(js.Posicion.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Cierre.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Anotacion.Invocations[OverlayJsHandle.DisposeFunction]);
    }

    [Fact]
    public async Task FocusInAndFocusOut_OpenAndClose()
    {
        ConfigurarModulo();
        var cut = RenderTooltip();

        await Envoltorio(cut).TriggerEventAsync("onfocusin", new FocusEventArgs());
        Assert.NotNull(Flotante(cut));

        await Envoltorio(cut).TriggerEventAsync("onfocusout", new FocusEventArgs());
        Assert.Null(Flotante(cut));
    }

    [Fact]
    public async Task MouseLeave_WithFocusInside_StaysOpen()
    {
        ConfigurarModulo();
        var cut = RenderTooltip();
        await Envoltorio(cut).TriggerEventAsync("onfocusin", new FocusEventArgs());
        await EntrarAsync(cut);

        await SalirAsync(cut);

        Assert.NotNull(Flotante(cut));
    }

    [Fact]
    public async Task Click_WithClickTrigger_OpensAndClosesAlternately()
    {
        ConfigurarModulo();
        var cut = RenderTooltip(p => p.Add(c => c.Trigger, TooltipTrigger.Click));

        await Envoltorio(cut).ClickAsync(new MouseEventArgs());
        Assert.NotNull(Flotante(cut));

        await Envoltorio(cut).ClickAsync(new MouseEventArgs());
        Assert.Null(Flotante(cut));
    }

    [Fact]
    public async Task MouseEnter_Twice_ReusesModuleAndDoesNotDuplicateBehaviors()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();

        await EntrarAsync(cut);
        await EntrarAsync(cut);
        await SalirAsync(cut);
        await EntrarAsync(cut);

        Assert.Single(JSInterop.Invocations, i => i.Identifier == "import");
        Assert.Equal(2, js.Modulo.Invocations[OverlayJsModule.PositionFunction].Count);
    }

    [Theory]
    [InlineData(Placement.Bottom, "bottom")]
    [InlineData(Placement.Start, "start")]
    [InlineData(Placement.End, "end")]
    public async Task MouseEnter_WithPlacement_PassesLogicalSide(Placement lado, string esperado)
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip(p => p.Add(c => c.Placement, lado).Add(c => c.Offset, 10));

        await EntrarAsync(cut);

        Assert.Equal(esperado, js.OpcionesDePosicion()["side"]);
        Assert.Equal(10d, js.OpcionesDePosicion()["offset"]);
    }

    [Fact]
    public async Task Placement_ChangesWhileOpen_UpdatesPosition()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();
        await EntrarAsync(cut);

        cut.Render(p => p.Add(c => c.Placement, Placement.Bottom));

        var actualizacion = Assert.Single(js.Posicion.Invocations[OverlayJsHandle.UpdateFunction]);
        Assert.Equal("bottom", Assert.IsType<Dictionary<string, object?>>(actualizacion.Arguments[0])["side"]);
    }

    [Fact]
    public async Task MouseEnter_WithContent_UsesMarkupInsteadOfText()
    {
        ConfigurarModulo();
        var cut = RenderTooltip(p => p.Add(c => c.Content, "<em>Tooltip</em> <b>HTML</b>"));

        await EntrarAsync(cut);

        cut.Find("div.tooltip-inner").MarkupMatches("<div class=\"tooltip-inner\"><em>Tooltip</em> <b>HTML</b></div>");
    }

    [Fact]
    public async Task MouseEnter_WithoutTextOrContent_DoesNotOpenOrLoadJavaScript()
    {
        var cut = Render<Tooltip>(p => p.AddChildContent("Botón"));

        await EntrarAsync(cut);

        Assert.Null(Flotante(cut));
        Assert.False(cut.Instance.IsOpen);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task MouseEnter_Disabled_DoesNotOpen()
    {
        var cut = RenderTooltip(p => p.Add(c => c.Disabled, true));

        await EntrarAsync(cut);

        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task MouseEnter_LightAndTooltipClass_AddsClasses()
    {
        ConfigurarModulo();
        var cut = RenderTooltip(p => p.Add(c => c.Light, true).Add(c => c.TooltipClass, "mi-tooltip"));

        await EntrarAsync(cut);

        Flotante(cut)!.ShouldHaveClasses("tooltip", "bs-tooltip-auto", "tooltip-light", "fade", "show", "mi-tooltip");
    }

    [Fact]
    public void Id_TwoTooltips_GenerateDistinctAndStableIds()
    {
        ConfigurarModulo();
        var cut = Render(b =>
        {
            b.OpenComponent<Tooltip>(0);
            b.AddComponentParameter(1, nameof(Tooltip.Text), "Uno");
            b.AddComponentParameter(2, nameof(Tooltip.Open), true);
            b.CloseComponent();
            b.OpenComponent<Tooltip>(3);
            b.AddComponentParameter(4, nameof(Tooltip.Text), "Dos");
            b.AddComponentParameter(5, nameof(Tooltip.Open), true);
            b.CloseComponent();
        });

        var ids = cut.FindAll("div.tooltip").Select(t => t.Id).ToArray();
        cut.Render();

        Assert.Equal(2, ids.Distinct().Count());
        Assert.Equal(ids, cut.FindAll("div.tooltip").Select(t => t.Id));
    }

    // -----------------------------------------------------------------------------------------------------
    // Delay
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Delay_OnEnter_OpensAfterDelay()
    {
        ConfigurarModulo();
        var cut = RenderTooltip(p => p.Add(c => c.Delay, TimeSpan.FromMilliseconds(50)));

        var entrada = EntrarAsync(cut);
        Assert.Null(Flotante(cut));
        await entrada;

        cut.WaitForAssertion(() => Assert.NotNull(Flotante(cut)));
    }

    [Fact]
    public async Task Delay_LeavingEarly_CancelsOpening()
    {
        var cut = RenderTooltip(p => p.Add(c => c.Delay, TimeSpan.FromMilliseconds(200)));

        var entrada = EntrarAsync(cut);
        await SalirAsync(cut);
        await entrada;

        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task HideDelay_OnLeave_ClosesAfterDelayAndReEnterCancelsIt()
    {
        ConfigurarModulo();
        var cut = RenderTooltip(p => p.Add(c => c.HideDelay, TimeSpan.FromMilliseconds(100)));
        await EntrarAsync(cut);

        var salida = SalirAsync(cut);
        await EntrarAsync(cut);
        await salida;
        Assert.NotNull(Flotante(cut));

        await SalirAsync(cut);
        cut.WaitForAssertion(() => Assert.Null(Flotante(cut)));
    }

    // -----------------------------------------------------------------------------------------------------
    // Escape, Open and methods
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OnOverlayDismiss_Escape_ClosesAndNotifies()
    {
        var js = ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = RenderTooltip(p => p.Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));
        await EntrarAsync(cut);

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("escape"));

        Assert.Null(Flotante(cut));
        Assert.Equal([true, false], cambios);
    }

    [Fact]
    public async Task OnOverlayDismiss_ClickOutside_DoesNotCloseTooltip()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();
        await EntrarAsync(cut);

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("outside"));

        Assert.NotNull(Flotante(cut));
    }

    [Fact]
    public async Task Escape_WithFocusInside_ResetsTriggers()
    {
        // After Escape, leaving focus does not reopen or close anything odd; re-entering opens it.
        var js = ConfigurarModulo();
        var cut = RenderTooltip();
        await Envoltorio(cut).TriggerEventAsync("onfocusin", new FocusEventArgs());
        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("escape"));

        await EntrarAsync(cut);

        Assert.NotNull(Flotante(cut));
    }

    [Fact]
    public void Open_True_RendersOpen()
    {
        ConfigurarModulo();

        var cut = RenderTooltip(p => p.Add(c => c.Trigger, TooltipTrigger.Manual).Add(c => c.Open, true));

        Assert.True(Flotante(cut)!.ClassList.Contains("show"));
        Assert.True(cut.Instance.IsOpen);
    }

    [Fact]
    public void Open_ChangedFromOutside_OpensAndClosesWithoutNotifying()
    {
        var js = ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = RenderTooltip(p => p.Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));

        cut.Render(p => p.Add(c => c.Open, true));
        Assert.NotNull(Flotante(cut));
        cut.Render(p => p.Add(c => c.Open, false));

        Assert.Null(Flotante(cut));
        Assert.Empty(cambios);
        Assert.Single(js.Posicion.Invocations[OverlayJsHandle.DisposeFunction]);
    }

    [Fact]
    public async Task ShowAsyncHideAsyncAndToggleAsync_FromCode_OpenAndCloseNotifying()
    {
        ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = RenderTooltip(p => p.Add(c => c.Trigger, TooltipTrigger.Manual).Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));

        await cut.InvokeAsync(cut.Instance.OpenAsync);
        await cut.InvokeAsync(cut.Instance.OpenAsync);
        await cut.InvokeAsync(cut.Instance.CloseAsync);
        await cut.InvokeAsync(cut.Instance.ToggleAsync);

        Assert.Equal([true, false, true], cambios);
        Assert.NotNull(Flotante(cut));
    }

    // -----------------------------------------------------------------------------------------------------
    // Disposal
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task DisposeAsync_WhenOpen_ReleasesBehaviorsAndDotNetObjectReference()
    {
        var js = ConfigurarModulo();
        var cut = RenderTooltip();
        await EntrarAsync(cut);
        var callbacks = js.Callbacks();

        await cut.Instance.DisposeAsync();
        await cut.Instance.DisposeAsync();

        Assert.Single(js.Posicion.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Cierre.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Anotacion.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Throws<ObjectDisposedException>(() => callbacks.Value);
    }

    [Fact]
    public async Task DisposeAsync_WhenClosed_DoesNotCallJavaScript()
    {
        var cut = RenderTooltip();

        await cut.Instance.DisposeAsync();

        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task DisposeAsync_WithPendingDelay_DoesNotOpenLater()
    {
        var cut = RenderTooltip(p => p.Add(c => c.Delay, TimeSpan.FromMilliseconds(50)));
        var entrada = EntrarAsync(cut);

        await cut.Instance.DisposeAsync();
        await entrada;

        Assert.False(cut.Instance.IsOpen);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task DisposeAsync_DisconnectedCircuit_DoesNotThrow()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        foreach (var funcion in new[] { OverlayJsModule.PositionFunction, OverlayJsModule.DismissFunction, OverlayJsModule.AnnotateFunction })
        {
            modulo.SetupModule(funcion, _ => true).SetupVoid(OverlayJsHandle.DisposeFunction)
                .SetException(new JSDisconnectedException("Circuito cerrado"));
        }
        var cut = RenderTooltip();
        await EntrarAsync(cut);

        var error = await Record.ExceptionAsync(async () => await cut.Instance.DisposeAsync());

        Assert.Null(error);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes (docs/render-modes.md)
    // -----------------------------------------------------------------------------------------------------

    public static TheoryData<string> ModosInteractivos => ["server", "wasm", "auto"];

    internal static IComponentRenderMode Modo(string modo) => modo switch
    {
        "server" => RenderMode.InteractiveServer,
        "wasm" => RenderMode.InteractiveWebAssembly,
        _ => RenderMode.InteractiveAuto,
    };

    [Fact]
    public void StaticSsr_WithText_UsesNativeTitleWithoutListenersOrJavaScript()
    {
        UsarStaticSsr();

        var cut = RenderTooltip();

        var envoltorio = Envoltorio(cut);
        Assert.Equal("Texto de ayuda", envoltorio.GetAttribute("title"));
        Assert.DoesNotContain(envoltorio.Attributes, a => a.Name.StartsWith("blazor:on", StringComparison.Ordinal));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithConsumerTitle_RespectsIt()
    {
        UsarStaticSsr();

        var cut = RenderTooltip(p => p.AddUnmatched("title", "Propio"));

        Assert.Equal("Propio", Envoltorio(cut).GetAttribute("title"));
    }

    [Fact]
    public void StaticSsr_OnlyWithContent_DoesNotSetTitle()
    {
        UsarStaticSsr();

        var cut = Render<Tooltip>(p => p.Add(c => c.Content, "<b>HTML</b>").AddChildContent("Botón"));

        Assert.False(Envoltorio(cut).HasAttribute("title"));
    }

    [Fact]
    public void StaticSsr_Open_DoesNotRenderTooltipOrCallJavaScript()
    {
        UsarStaticSsr();

        var cut = RenderTooltip(p => p.Add(c => c.Open, true));

        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public void Prerender_MarkupAsInteractive_WithoutTitleOrJavaScript(string modo)
    {
        UsarPrerender();

        var cut = RenderTooltip(p => p.SetAssignedRenderMode(Modo(modo)));

        Assert.False(Envoltorio(cut).HasAttribute("title"));
        Assert.True(Envoltorio(cut).HasAttribute("blazor:onmouseenter"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractive()
    {
        string interactivo;
        using (var otro = new ContextoInteractivo())
        {
            interactivo = otro.Render<Tooltip>(p => p.Add(c => c.Text, "Ayuda").AddChildContent("Botón")).Markup;
        }
        UsarPrerender();

        var prerender = Render<Tooltip>(p => p.Add(c => c.Text, "Ayuda").AddChildContent("Botón")
            .SetAssignedRenderMode(RenderMode.InteractiveAuto));

        prerender.MarkupMatches(interactivo);
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public void Prerender_Open_RendersWithoutShowingOrJavaScript(string modo)
    {
        UsarPrerender();

        var cut = RenderTooltip(p => p.Add(c => c.Open, true).SetAssignedRenderMode(Modo(modo)));

        var tooltip = Flotante(cut)!;
        Assert.True(tooltip.ClassList.Contains("fade"));
        Assert.False(tooltip.ClassList.Contains("show"));
        Assert.Empty(JSInterop.Invocations);
    }

    private sealed class ContextoInteractivo : Ph4BlazorTestContext;
}
