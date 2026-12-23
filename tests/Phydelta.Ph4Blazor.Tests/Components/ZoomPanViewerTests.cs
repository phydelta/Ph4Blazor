using System.Globalization;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ZoomPanViewerTests : Ph4BlazorTestContext
{
    private const string Svg = "<svg viewBox=\"0 0 1600 900\" width=\"1600\" height=\"900\"><rect width=\"1600\" height=\"900\"></rect></svg>";

    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _handle = default!;

    // ZoomPanViewer module: create returns an object with zoom/fit/actualSize/pan/fullscreen/update/dispose; the
    // zoom commands return the resulting scale.
    private void ConfigurarJs(double ajuste = 0.5, double ampliado = 0.75, double reducido = 0.4)
    {
        _modulo = JSInterop.SetupModule(ZoomPanViewer.ModulePath);
        _handle = _modulo.SetupModule(ZoomPanViewer.CreateFunction, _ => true);
        _handle.Setup<double>(ZoomPanViewer.FitFunction).SetResult(ajuste);
        _handle.Setup<double>(ZoomPanViewer.ActualSizeFunction).SetResult(1);
        _handle.Setup<double>(ZoomPanViewer.ZoomFunction, i => (double)i.Arguments[0]! > 1).SetResult(ampliado);
        _handle.Setup<double>(ZoomPanViewer.ZoomFunction, i => (double)i.Arguments[0]! < 1).SetResult(reducido);
        _handle.SetupVoid(ZoomPanViewer.PanFunction, _ => true).SetVoidResult();
        _handle.SetupVoid(ZoomPanViewer.FullscreenFunction, _ => true).SetVoidResult();
        _handle.Setup<double>(ZoomPanViewer.UpdateFunction, _ => true).SetResult(ajuste);
        _handle.SetupVoid(ZoomPanViewer.DisposeFunction).SetVoidResult();
    }

    private IRenderedComponent<ZoomPanViewer> Renderizar(
        Action<ComponentParameterCollectionBuilder<ZoomPanViewer>>? parametros = null,
        double ajuste = 0.5)
    {
        ConfigurarJs(ajuste);
        return Render<ZoomPanViewer>(p =>
        {
            p.AddChildContent(Svg);
            parametros?.Invoke(p);
        });
    }

    private static IElement Raiz(IRenderedComponent<ZoomPanViewer> cut) => cut.Find("[data-p4b-zoom-pan]");

    private static IElement Visor(IRenderedComponent<ZoomPanViewer> cut) => cut.Find("[data-p4b-zoom-pan-viewport]");

    private static IElement Boton(IRenderedComponent<ZoomPanViewer> cut, string comando) =>
        cut.Find($"[data-p4b-zoom-pan-command=\"{comando}\"]");

    private static string Nivel(IRenderedComponent<ZoomPanViewer> cut) => cut.Find("[data-p4b-zoom-pan-level]").TextContent;

    private static string Porcentaje(double escala, string cultura = "es-ES") =>
        escala.ToString("P0", CultureInfo.GetCultureInfo(cultura));

    private int Llamadas(string funcion) => _handle.Invocations[funcion].Count;

    private Dictionary<string, object?> OpcionesDeCreate() =>
        Assert.IsType<Dictionary<string, object?>>(Assert.Single(_modulo.Invocations[ZoomPanViewer.CreateFunction]).Arguments[4]);

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_PaintsToolbarViewerAndContent()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Renderizar();

        Assert.Equal("p4b-zoom-pan", Raiz(cut).GetAttribute("class"));
        var barra = cut.Find(".p4b-zoom-pan-toolbar");
        barra.ShouldHaveRole("toolbar");
        barra.ShouldHaveAria("label", "Controles del visor");
        var visor = Visor(cut);
        barra.ShouldHaveAria("controls", visor.Id!);
        Assert.Equal("p4b-zoom-pan-viewport", visor.GetAttribute("class"));
        visor.ShouldHaveRole("group");
        visor.ShouldHaveAria("label", "Visor ampliable");
        Assert.Equal("0", visor.GetAttribute("tabindex"));
        var ayuda = cut.Find($"#{visor.GetAttribute("aria-describedby")}");
        Assert.Contains("flechas", ayuda.TextContent, StringComparison.Ordinal);
        Assert.Equal("visually-hidden", ayuda.GetAttribute("class"));
        var contenido = cut.Find("[data-p4b-zoom-pan-content]");
        Assert.Equal("p4b-zoom-pan-content", contenido.GetAttribute("class"));
        Assert.NotNull(contenido.QuerySelector("svg"));
    }

    [Theory]
    [InlineData("es-ES", "Reducir", "Ampliar", "Ajustar a la vista", "Tamaño real", "Pantalla completa", "Visor ampliable")]
    [InlineData("en-US", "Zoom out", "Zoom in", "Fit to view", "Actual size", "Full screen", "Zoomable viewer")]
    public void Render_Buttons_HaveCultureAccessibleName(string cultura, string reducir, string ampliar, string ajustar,
        string real, string completa, string visor)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Renderizar();

        var botones = cut.FindAll(".p4b-zoom-pan-toolbar button");
        Assert.Equal(5, botones.Count);
        Assert.All(botones, b => Assert.Equal("button", b.GetAttribute("type")));
        Assert.Equal(
            new[] { reducir, ampliar, ajustar, real, completa },
            botones.Select(b => b.GetAttribute("aria-label")));
        Assert.All(botones, b => Assert.Equal(b.GetAttribute("aria-label"), b.GetAttribute("title")));
        Assert.All(botones, b => Assert.Equal("true", b.QuerySelector("svg")!.GetAttribute("aria-hidden")));
        Boton(cut, "fullscreen").ShouldHaveAria("pressed", "false");
        Visor(cut).ShouldHaveAria("label", visor);
    }

    [Fact]
    public void Render_OwnLabels_ReplaceLocalizedOnes()
    {
        var cut = Renderizar(p => p
            .Add(c => c.AriaLabel, "Organigrama")
            .Add(c => c.ToolbarLabel, "Zoom")
            .Add(c => c.ZoomInLabel, "Más")
            .Add(c => c.ZoomOutLabel, "Menos")
            .Add(c => c.FitLabel, "Encajar")
            .Add(c => c.ActualSizeLabel, "100 %")
            .Add(c => c.FullscreenLabel, "Grande"));

        Visor(cut).ShouldHaveAria("label", "Organigrama");
        cut.Find("[role=toolbar]").ShouldHaveAria("label", "Zoom");
        Boton(cut, "zoom-in").ShouldHaveAria("label", "Más");
        Boton(cut, "zoom-out").ShouldHaveAria("label", "Menos");
        Boton(cut, "fit").ShouldHaveAria("label", "Encajar");
        Boton(cut, "actual-size").ShouldHaveAria("label", "100 %");
        Boton(cut, "fullscreen").ShouldHaveAria("label", "Grande");
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_MergesIntoContainer()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Id, "visor")
            .Add(c => c.Class, "mb-3 p4b-zoom-pan")
            .Add(c => c.Style, "max-width: 40rem")
            .AddUnmatched("data-prueba", "1"));

        var raiz = Raiz(cut);
        Assert.Equal("visor", raiz.Id);
        raiz.ShouldHaveClasses("p4b-zoom-pan", "mb-3");
        raiz.ShouldHaveNoDuplicateClasses();
        Assert.Equal("max-width: 40rem", raiz.GetAttribute("style"));
        Assert.Equal("1", raiz.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_WithoutToolbar_NoBarButViewerStaysFocusable()
    {
        var cut = Renderizar(p => p.Add(c => c.Toolbar, false));

        Assert.Empty(cut.FindAll("[role=toolbar]"));
        Assert.Equal("0", Visor(cut).GetAttribute("tabindex"));
    }

    [Fact]
    public void Render_WithoutAllowFullscreen_NoFullscreenButton()
    {
        var cut = Renderizar(p => p.Add(c => c.AllowFullscreen, false));

        Assert.Empty(cut.FindAll("[data-p4b-zoom-pan-command=fullscreen]"));
        Assert.Equal(4, cut.FindAll(".p4b-zoom-pan-toolbar button").Count);
    }

    [Fact]
    public void Render_Buttons_UseProviderClass()
    {
        var cut = Renderizar();

        Assert.All(cut.FindAll(".p4b-zoom-pan-toolbar button"),
            b => b.ShouldHaveClasses("btn", "btn-sm", "btn-outline-secondary", "p4b-zoom-pan-button"));
        cut.Find("[data-p4b-zoom-pan-level]").ShouldHaveClasses("p4b-zoom-pan-level", "small", "text-body-secondary");
    }

    [Theory]
    [InlineData(0d, 8d, 1.25d, 50d)]
    [InlineData(-1d, 8d, 1.25d, 50d)]
    [InlineData(2d, 1d, 1.25d, 50d)]
    [InlineData(0.1d, 8d, 1d, 50d)]
    [InlineData(0.1d, 8d, 1.25d, 0d)]
    [InlineData(double.NaN, 8d, 1.25d, 50d)]
    public void Render_InvalidParameters_Throws(double minimo, double maximo, double paso, double desplazamiento)
    {
        ConfigurarJs();

        Assert.Throws<ArgumentOutOfRangeException>(() => Render<ZoomPanViewer>(p => p
            .Add(c => c.MinScale, minimo)
            .Add(c => c.MaxScale, maximo)
            .Add(c => c.ZoomStep, paso)
            .Add(c => c.PanStep, desplazamiento)));
    }

    // -----------------------------------------------------------------------------------------------------
    // JS module and initial view
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Interactive_CreatesModuleAndFitsContentWithoutStyleAttributes()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var escalas = new List<double>();

        var cut = Renderizar(p => p.Add(c => c.ScaleChanged, e => escalas.Add(e)), ajuste: 0.5);

        var opciones = OpcionesDeCreate();
        Assert.Equal(0.1, opciones["minScale"]);
        Assert.Equal(8d, opciones["maxScale"]);
        Assert.Null(opciones["height"]);
        Assert.Equal(1, Llamadas(ZoomPanViewer.FitFunction));
        Assert.Equal(0, Llamadas(ZoomPanViewer.ActualSizeFunction));
        Assert.Equal(0.5, cut.Instance.Scale);
        Assert.Equal(Porcentaje(0.5), Nivel(cut));
        Assert.Equal([0.5], escalas);
        Assert.Null(Visor(cut).GetAttribute("style"));
        Assert.Null(cut.Find("[data-p4b-zoom-pan-content]").GetAttribute("style"));
    }

    [Fact]
    public void Render_InitialViewActualSize_StartsAtRealSize()
    {
        var escalas = new List<double>();

        var cut = Renderizar(p => p
            .Add(c => c.InitialView, ZoomPanInitialView.ActualSize)
            .Add(c => c.ScaleChanged, e => escalas.Add(e)));

        Assert.Equal(1, Llamadas(ZoomPanViewer.ActualSizeFunction));
        Assert.Equal(0, Llamadas(ZoomPanViewer.FitFunction));
        Assert.Equal(1, cut.Instance.Scale);
        // The scale does not change (it was already 1): no notice is raised.
        Assert.Empty(escalas);
    }

    [Fact]
    public void Render_Height_IsSentToModuleAndUpdatedOnChange()
    {
        var cut = Renderizar(p => p.Add(c => c.Height, " 28rem "));

        Assert.Equal("28rem", OpcionesDeCreate()["height"]);
        Assert.Null(Raiz(cut).GetAttribute("style"));

        cut.Render(p => p.Add(c => c.Height, "40vh").Add(c => c.MaxScale, 4d));

        var update = Assert.Single(_handle.Invocations[ZoomPanViewer.UpdateFunction]);
        var opciones = Assert.IsType<Dictionary<string, object?>>(update.Arguments[0]);
        Assert.Equal("40vh", opciones["height"]);
        Assert.Equal(4d, opciones["maxScale"]);
    }

    [Fact]
    public void Render_WithoutOptionChanges_DoesNotUpdateModule()
    {
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.AriaLabel, "Otro"));

        Assert.Equal(0, Llamadas(ZoomPanViewer.UpdateFunction));
    }

    // -----------------------------------------------------------------------------------------------------
    // Buttons
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Click_ZoomIn_ZoomsByStepAndUpdatesLevel()
    {
        using var _ = new CulturaDePrueba("es-ES");
        var escalas = new List<double>();
        var cut = Renderizar(p => p.Add(c => c.ScaleChanged, e => escalas.Add(e)));

        await Boton(cut, "zoom-in").ClickAsync(new MouseEventArgs());

        Assert.Equal(1.25, (double)_handle.Invocations[ZoomPanViewer.ZoomFunction][0].Arguments[0]!);
        Assert.Equal(0.75, cut.Instance.Scale);
        Assert.Equal(Porcentaje(0.75), Nivel(cut));
        Assert.Equal([0.5, 0.75], escalas);
    }

    [Fact]
    public async Task Click_ZoomOut_ZoomsByInverseOfStep()
    {
        var cut = Renderizar(p => p.Add(c => c.ZoomStep, 2d));

        await Boton(cut, "zoom-out").ClickAsync(new MouseEventArgs());

        Assert.Equal(0.5, (double)_handle.Invocations[ZoomPanViewer.ZoomFunction][0].Arguments[0]!);
        Assert.Equal(0.4, cut.Instance.Scale);
    }

    [Fact]
    public async Task Click_FitAndActualSize_CallModule()
    {
        var cut = Renderizar();

        await Boton(cut, "actual-size").ClickAsync(new MouseEventArgs());
        Assert.Equal(1, cut.Instance.Scale);

        await Boton(cut, "fit").ClickAsync(new MouseEventArgs());
        Assert.Equal(0.5, cut.Instance.Scale);
        Assert.Equal(2, Llamadas(ZoomPanViewer.FitFunction));
        Assert.Equal(1, Llamadas(ZoomPanViewer.ActualSizeFunction));
    }

    [Fact]
    public void Render_AtMaxScale_DisablesZoomIn()
    {
        var cut = Renderizar(p => p.Add(c => c.MaxScale, 0.5d));

        Assert.True(Boton(cut, "zoom-in").HasAttribute("disabled"));
        Assert.False(Boton(cut, "zoom-out").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_AtMinScale_DisablesZoomOut()
    {
        var cut = Renderizar(p => p.Add(c => c.MinScale, 0.5d));

        Assert.True(Boton(cut, "zoom-out").HasAttribute("disabled"));
        Assert.False(Boton(cut, "zoom-in").HasAttribute("disabled"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("+", 1.25)]
    [InlineData("=", 1.25)]
    [InlineData("-", 0.8)]
    [InlineData("_", 0.8)]
    public async Task KeyDown_PlusAndMinus_ZoomIn(string tecla, double factor)
    {
        var cut = Renderizar();

        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = tecla });

        Assert.Equal(factor, (double)_handle.Invocations[ZoomPanViewer.ZoomFunction][0].Arguments[0]!, 6);
    }

    [Fact]
    public async Task KeyDown_ZeroAndOne_FitAndShowActualSize()
    {
        var cut = Renderizar();

        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "1" });
        Assert.Equal(1, cut.Instance.Scale);

        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "0" });
        Assert.Equal(0.5, cut.Instance.Scale);
        Assert.Equal(2, Llamadas(ZoomPanViewer.FitFunction));
    }

    [Theory]
    [InlineData("ArrowLeft", 30d, 0d)]
    [InlineData("ArrowRight", -30d, 0d)]
    [InlineData("ArrowUp", 0d, 30d)]
    [InlineData("ArrowDown", 0d, -30d)]
    public async Task KeyDown_Arrows_PanByStep(string tecla, double dx, double dy)
    {
        var cut = Renderizar(p => p.Add(c => c.PanStep, 30d));

        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = tecla });

        var pan = Assert.Single(_handle.Invocations[ZoomPanViewer.PanFunction]);
        Assert.Equal(dx, (double)pan.Arguments[0]!);
        Assert.Equal(dy, (double)pan.Arguments[1]!);
    }

    [Fact]
    public async Task KeyDown_OnToolbarButton_AlsoWorks()
    {
        var cut = Renderizar();

        await Boton(cut, "fit").KeyDownAsync(new KeyboardEventArgs { Key = "+" });

        Assert.Equal(1, Llamadas(ZoomPanViewer.ZoomFunction));
    }

    [Fact]
    public async Task KeyDown_WithModifiersOrOtherKey_DoesNothing()
    {
        var cut = Renderizar();

        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "+", CtrlKey = true });
        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "ArrowLeft", AltKey = true });
        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "0", MetaKey = true });
        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "a" });
        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        Assert.Equal(0, Llamadas(ZoomPanViewer.ZoomFunction));
        Assert.Equal(0, Llamadas(ZoomPanViewer.PanFunction));
        Assert.Equal(1, Llamadas(ZoomPanViewer.FitFunction));
        Assert.Equal(0, Llamadas(ZoomPanViewer.FullscreenFunction));
    }

    // -----------------------------------------------------------------------------------------------------
    // Full screen
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Click_Fullscreen_AddsLayerAndNotifies_EscapeRemovesIt()
    {
        var cambios = new List<bool>();
        var cut = Renderizar(p => p.Add(c => c.FullscreenChanged, v => cambios.Add(v)));

        await Boton(cut, "fullscreen").ClickAsync(new MouseEventArgs());

        Raiz(cut).ShouldHaveClasses("p4b-zoom-pan", "p4b-zoom-pan-fullscreen");
        Boton(cut, "fullscreen").ShouldHaveAria("pressed", "true");
        Assert.True(cut.Instance.IsFullscreen);
        Assert.True((bool)_handle.Invocations[ZoomPanViewer.FullscreenFunction][0].Arguments[0]!);

        await Visor(cut).KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        Raiz(cut).ShouldNotHaveClasses("p4b-zoom-pan-fullscreen");
        Boton(cut, "fullscreen").ShouldHaveAria("pressed", "false");
        Assert.False((bool)_handle.Invocations[ZoomPanViewer.FullscreenFunction][1].Arguments[0]!);
        Assert.Equal([true, false], cambios);
    }

    [Fact]
    public async Task OnFullscreenExited_FromJs_RemovesLayerAndNotifies()
    {
        var cambios = new List<bool>();
        var cut = Renderizar(p => p.Add(c => c.FullscreenChanged, v => cambios.Add(v)));
        await cut.InvokeAsync(() => cut.Instance.SetFullscreenAsync(true));

        await cut.Instance.OnFullscreenExited();

        Assert.False(cut.Instance.IsFullscreen);
        Raiz(cut).ShouldNotHaveClasses("p4b-zoom-pan-fullscreen");
        Assert.Equal([true, false], cambios);
        // The browser has already exited: it is not asked again.
        Assert.Single(_handle.Invocations[ZoomPanViewer.FullscreenFunction]);
    }

    [Fact]
    public async Task SetFullscreenAsync_WithoutAllowFullscreen_DoesNotEnter()
    {
        var cut = Renderizar(p => p.Add(c => c.AllowFullscreen, false));

        await cut.InvokeAsync(() => cut.Instance.SetFullscreenAsync(true));

        Assert.False(cut.Instance.IsFullscreen);
        Assert.Equal(0, Llamadas(ZoomPanViewer.FullscreenFunction));
    }

    [Fact]
    public async Task AllowFullscreen_TurnedOff_ExitsFullscreen()
    {
        var cut = Renderizar();
        await cut.InvokeAsync(() => cut.Instance.SetFullscreenAsync(true));

        cut.Render(p => p.Add(c => c.AllowFullscreen, false));

        Assert.False(cut.Instance.IsFullscreen);
        Raiz(cut).ShouldNotHaveClasses("p4b-zoom-pan-fullscreen");
    }

    // -----------------------------------------------------------------------------------------------------
    // Notices from JS
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OnScaleChanged_FromJs_UpdatesLevelAndNotifies()
    {
        using var _ = new CulturaDePrueba("en-US");
        var escalas = new List<double>();
        var cut = Renderizar(p => p.Add(c => c.ScaleChanged, e => escalas.Add(e)));

        await cut.Instance.OnScaleChanged(2);

        Assert.Equal(2, cut.Instance.Scale);
        Assert.Equal(Porcentaje(2, "en-US"), Nivel(cut));
        Assert.Equal("200%", Nivel(cut));
        Assert.Equal([0.5, 2], escalas);
    }

    [Fact]
    public async Task OnScaleChanged_SameScaleOrInvalidValue_DoesNotNotify()
    {
        var escalas = new List<double>();
        var cut = Renderizar(p => p.Add(c => c.ScaleChanged, e => escalas.Add(e)));

        await cut.Instance.OnScaleChanged(0.5);
        await cut.Instance.OnScaleChanged(0);
        await cut.Instance.OnScaleChanged(double.NaN);

        Assert.Equal([0.5], escalas);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes and lifecycle
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_StaticSsr_ContentWithoutToolbarFocusOrJs()
    {
        UsarStaticSsr();

        var cut = Render<ZoomPanViewer>(p => p.AddChildContent(Svg));

        Assert.Equal("p4b-zoom-pan p4b-zoom-pan-static", Raiz(cut).GetAttribute("class"));
        Assert.Empty(cut.FindAll("[role=toolbar]"));
        Assert.Empty(cut.FindAll(".visually-hidden"));
        var visor = Visor(cut);
        Assert.False(visor.HasAttribute("tabindex"));
        Assert.False(visor.HasAttribute("aria-describedby"));
        Assert.NotNull(cut.Find("[data-p4b-zoom-pan-content] svg"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Prerender_SameMarkupAsInteractiveAndNoJs()
    {
        UsarPrerender();

        var cut = Render<ZoomPanViewer>(p => p.AddChildContent(Svg)
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal("p4b-zoom-pan", Raiz(cut).GetAttribute("class"));
        Assert.Equal(5, cut.FindAll(".p4b-zoom-pan-toolbar button").Count);
        Assert.False(Boton(cut, "zoom-in").HasAttribute("disabled"));
        Assert.Equal("0", Visor(cut).GetAttribute("tabindex"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task DisposeAsync_Connected_ReleasesBrowserObject()
    {
        var cut = Renderizar();
        Assert.NotNull(cut);

        await DisposeComponentsAsync();

        Assert.Single(_handle.Invocations[ZoomPanViewer.DisposeFunction]);
    }

    [Fact]
    public async Task DisposeAsync_StaticSsr_DoesNotCallJs()
    {
        UsarStaticSsr();
        Render<ZoomPanViewer>(p => p.AddChildContent(Svg));

        await DisposeComponentsAsync();

        Assert.Empty(JSInterop.Invocations);
    }
}
