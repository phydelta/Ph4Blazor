using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

// The shared logic (delays, Open, methods, disposal) lives in TooltipBase and is tested by TooltipTests; here, what is specific to the
// popover: markup, click, outside click and aria-expanded.
public class PopoverTests : Ph4BlazorTestContext
{
    private TooltipTests.ModuloDePrueba ConfigurarModulo() => TooltipTests.ConfigurarModulo(JSInterop);

    private IRenderedComponent<Popover> RenderPopover(Action<ComponentParameterCollectionBuilder<Popover>>? parametros = null) =>
        Render<Popover>(p =>
        {
            p.Add(c => c.Title, "Título").Add(c => c.Text, "Cuerpo").AddChildContent("<button type=\"button\">Abrir</button>");
            parametros?.Invoke(p);
        });

    private static IElement Envoltorio(IRenderedComponent<Popover> cut) => cut.Find("span");

    private static IElement? Flotante(IRenderedComponent<Popover> cut) => cut.FindAll("div.popover").SingleOrDefault();

    private static Task ClicAsync(IRenderedComponent<Popover> cut) => Envoltorio(cut).ClickAsync(new MouseEventArgs());

    [Fact]
    public void Render_Default_ClosedOnlyWithClickAndNoJavaScript()
    {
        var cut = RenderPopover();

        var envoltorio = Envoltorio(cut);
        Assert.Equal("d-inline-block", envoltorio.GetAttribute("class"));
        Assert.True(envoltorio.HasAttribute("blazor:onclick"));
        Assert.False(envoltorio.HasAttribute("blazor:onmouseenter"));
        Assert.False(envoltorio.HasAttribute("blazor:onfocusin"));
        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_WithClassAndAttributes_AppliesToWrapperCombining()
    {
        var cut = RenderPopover(p => p.Add(c => c.Class, "ms-1").AddUnmatched("data-prueba", "popover"));

        Envoltorio(cut).ShouldHaveClasses("d-inline-block", "ms-1");
        Envoltorio(cut).ShouldHaveNoDuplicateClasses();
        Assert.Equal("popover", Envoltorio(cut).GetAttribute("data-prueba"));
    }

    [Fact]
    public async Task Click_OpensWithTitleBodyAndArrowAtEnd()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();

        await ClicAsync(cut);

        var popover = Flotante(cut)!;
        Assert.Equal("popover bs-popover-auto p4b-floating fade show", popover.GetAttribute("class"));
        popover.ShouldHaveRole("tooltip");
        Assert.StartsWith("p4b-popover-", popover.Id, StringComparison.Ordinal);
        popover.MarkupMatches($"""
            <div id="{popover.Id}" class="popover bs-popover-auto p4b-floating fade show" role="tooltip">
              <div class="popover-arrow"></div>
              <h3 class="popover-header">Título</h3>
              <div class="popover-body">Cuerpo</div>
            </div>
            """);
        var opciones = js.OpcionesDePosicion();
        Assert.Equal("end", opciones["side"]);
        Assert.Equal(8d, opciones["offset"]);
        Assert.Equal(8d, opciones["arrowPadding"]);
        Assert.Equal(4, js.UltimaPosicion().Arguments.Count);
    }

    [Fact]
    public async Task Click_OutsideClickAndEscapeCloseButtonStaysExpandedAndDescribed()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();

        await ClicAsync(cut);

        var cierre = js.OpcionesDeCierre();
        Assert.Equal(true, cierre["escape"]);
        Assert.Equal(true, cierre["click"]);
        Assert.Equal(false, cierre["focusOut"]);
        var anotaciones = js.Anotaciones();
        Assert.Equal(Flotante(cut)!.Id, anotaciones["aria-describedby"]);
        Assert.Equal("true", anotaciones["aria-expanded"]);
    }

    [Fact]
    public async Task Click_Open_ClosesAndMarksButtonCollapsedWithoutRemovingAnnotation()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();
        await ClicAsync(cut);

        await ClicAsync(cut);

        Assert.Null(Flotante(cut));
        Assert.Single(js.Posicion.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Cierre.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Empty(js.Anotacion.Invocations[OverlayJsHandle.DisposeFunction]);
        var cambio = Assert.IsAssignableFrom<IReadOnlyDictionary<string, string?>>(
            Assert.Single(js.Anotacion.Invocations[OverlayJsHandle.SetFunction]).Arguments[0]);
        Assert.Null(cambio["aria-describedby"]);
        Assert.Equal("false", cambio["aria-expanded"]);
    }

    [Fact]
    public async Task Click_Reopened_ReusesAnnotation()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();

        await ClicAsync(cut);
        await ClicAsync(cut);
        await ClicAsync(cut);

        Assert.Single(js.Modulo.Invocations[OverlayJsModule.AnnotateFunction]);
        var abierto = Assert.IsAssignableFrom<IReadOnlyDictionary<string, string?>>(
            js.Anotacion.Invocations[OverlayJsHandle.SetFunction][^1].Arguments[0]);
        Assert.Equal("true", abierto["aria-expanded"]);
    }

    [Fact]
    public async Task OnOverlayDismiss_ClickOutside_ClosesAndNotifies()
    {
        var js = ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = RenderPopover(p => p.Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));
        await ClicAsync(cut);

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("outside"));

        Assert.Null(Flotante(cut));
        Assert.Equal([true, false], cambios);
    }

    [Fact]
    public async Task OnOverlayDismiss_ClickInside_StaysOpen()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();
        await ClicAsync(cut);

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("inside"));

        Assert.NotNull(Flotante(cut));
    }

    [Fact]
    public async Task OnOverlayDismiss_Escape_ClosesAndNextClickReopens()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();
        await ClicAsync(cut);

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("escape"));
        Assert.Null(Flotante(cut));

        await ClicAsync(cut);
        Assert.NotNull(Flotante(cut));
    }

    [Fact]
    public async Task Focus_WithFocusTrigger_OpensOnFocusAndClosesOnBlurWithoutClickClose()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover(p => p.Add(c => c.Trigger, TooltipTrigger.Focus));

        await Envoltorio(cut).TriggerEventAsync("onfocusin", new FocusEventArgs());
        Assert.NotNull(Flotante(cut));
        Assert.Equal(false, js.OpcionesDeCierre()["click"]);

        await Envoltorio(cut).TriggerEventAsync("onfocusout", new FocusEventArgs());
        Assert.Null(Flotante(cut));
    }

    [Fact]
    public async Task Click_WithoutTitle_DoesNotRenderHeader()
    {
        ConfigurarModulo();
        var cut = Render<Popover>(p => p.Add(c => c.Text, "Cuerpo").AddChildContent("Abrir"));

        await ClicAsync(cut);

        Assert.Empty(cut.FindAll(".popover-header"));
        Assert.Equal("Cuerpo", cut.Find(".popover-body").TextContent);
    }

    [Fact]
    public async Task Click_OnlyTitle_DoesNotRenderBody()
    {
        ConfigurarModulo();
        var cut = Render<Popover>(p => p.Add(c => c.Title, "Título").AddChildContent("Abrir"));

        await ClicAsync(cut);

        Assert.Equal("Título", cut.Find(".popover-header").TextContent);
        Assert.Empty(cut.FindAll(".popover-body"));
    }

    [Fact]
    public async Task Click_WithTitleContentAndContent_UsesMarkupAndPopoverClass()
    {
        ConfigurarModulo();
        var cut = RenderPopover(p => p
            .Add(c => c.TitleContent, "<i>Título</i>")
            .Add(c => c.Content, "<b>Cuerpo</b>")
            .Add(c => c.PopoverClass, "mi-popover"));

        await ClicAsync(cut);

        cut.Find(".popover-header").MarkupMatches("<h3 class=\"popover-header\"><i>Título</i></h3>");
        cut.Find(".popover-body").MarkupMatches("<div class=\"popover-body\"><b>Cuerpo</b></div>");
        Flotante(cut)!.ShouldHaveClasses("popover", "mi-popover");
    }

    [Fact]
    public async Task Click_WithoutTitleOrBody_DoesNotOpenOrLoadJavaScript()
    {
        var cut = Render<Popover>(p => p.AddChildContent("Abrir"));

        await ClicAsync(cut);

        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task DisposeAsync_AfterOpenAndClose_ReleasesAnnotation()
    {
        var js = ConfigurarModulo();
        var cut = RenderPopover();
        await ClicAsync(cut);
        await ClicAsync(cut);

        await cut.Instance.DisposeAsync();

        Assert.Single(js.Anotacion.Invocations[OverlayJsHandle.DisposeFunction]);
    }

    // Render modes (docs/render-modes.md).

    [Fact]
    public void StaticSsr_WithTitleAndText_SetsTitleWithoutListenersOrJs()
    {
        UsarStaticSsr();

        var cut = RenderPopover(p => p.Add(c => c.Open, true));

        var envoltorio = Envoltorio(cut);
        Assert.Equal("Título\nCuerpo", envoltorio.GetAttribute("title"));
        Assert.DoesNotContain(envoltorio.Attributes, a => a.Name.StartsWith("blazor:on", StringComparison.Ordinal));
        Assert.Null(Flotante(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_TextOnly_UsesTextAsTitle()
    {
        UsarStaticSsr();

        var cut = Render<Popover>(p => p.Add(c => c.Text, "Cuerpo").AddChildContent("Abrir"));

        Assert.Equal("Cuerpo", Envoltorio(cut).GetAttribute("title"));
    }

    [Fact]
    public void StaticSsr_MarkupOnly_DoesNotSetTitle()
    {
        UsarStaticSsr();

        var cut = Render<Popover>(p => p.Add(c => c.Content, "<b>Cuerpo</b>").AddChildContent("Abrir"));

        Assert.False(Envoltorio(cut).HasAttribute("title"));
    }

    [Theory]
    [MemberData(nameof(TooltipTests.ModosInteractivos), MemberType = typeof(TooltipTests))]
    public void Prerender_MarkupAsInteractive_WithoutTitleOrJs(string modo)
    {
        UsarPrerender();

        var cut = RenderPopover(p => p.SetAssignedRenderMode(TooltipTests.Modo(modo)));

        Assert.False(Envoltorio(cut).HasAttribute("title"));
        Assert.True(Envoltorio(cut).HasAttribute("blazor:onclick"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractive()
    {
        string interactivo;
        using (var otro = new ContextoInteractivo())
        {
            interactivo = otro.Render<Popover>(p => p.Add(c => c.Title, "T").Add(c => c.Text, "C").AddChildContent("Abrir")).Markup;
        }
        UsarPrerender();

        var prerender = Render<Popover>(p => p.Add(c => c.Title, "T").Add(c => c.Text, "C").AddChildContent("Abrir")
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        prerender.MarkupMatches(interactivo);
    }

    private sealed class ContextoInteractivo : Ph4BlazorTestContext;
}
