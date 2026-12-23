using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class SplitPaneTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _handle = default!;

    // SplitPane module: load (saved state), create (object with measure/apply/dispose).
    private void ConfigurarJs(double disponible = 1000, bool rtl = false, string? guardado = null)
    {
        _modulo = JSInterop.SetupModule(SplitPane.ModulePath);
        _modulo.Setup<string?>(SplitPane.LoadFunction, _ => true).SetResult(guardado);
        _handle = _modulo.SetupModule(SplitPane.CreateFunction, _ => true);
        _handle.Setup<double[]>(SplitPane.MeasureFunction).SetResult([disponible, rtl ? 1 : 0]);
        _handle.SetupVoid(SplitPane.ApplyFunction, _ => true).SetVoidResult();
        _handle.SetupVoid(SplitPane.DisposeFunction).SetVoidResult();
    }

    private IRenderedComponent<SplitPaneDePrueba> Renderizar(
        Action<ComponentParameterCollectionBuilder<SplitPaneDePrueba>>? parametros = null,
        double disponible = 1000,
        bool rtl = false,
        string? guardado = null)
    {
        ConfigurarJs(disponible, rtl, guardado);
        return Render<SplitPaneDePrueba>(p => parametros?.Invoke(p));
    }

    private static IElement Separador(IRenderedComponent<SplitPaneDePrueba> cut, int indice = 0) =>
        cut.Find($"[data-p4b-split-separator=\"{indice}\"]");

    private static IElement Contenedor(IRenderedComponent<SplitPaneDePrueba> cut) => cut.Find("[data-prueba=pane]");

    // Last apply: (sizes, limits, saved state).
    private (double[] Tamanos, double[] Limites, string? Estado) UltimoApply()
    {
        var args = _handle.Invocations[SplitPane.ApplyFunction][^1].Arguments;
        return (Assert.IsType<double[]>(args[0]), Assert.IsType<double[]>(args[1]), (string?)args[2]);
    }

    private static Task Tecla(IRenderedComponent<SplitPaneDePrueba> cut, string tecla, int separador = 0) =>
        Separador(cut, separador).KeyDownAsync(new KeyboardEventArgs { Key = tecla });

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersContainerPanelsAndAccessibleSeparator()
    {
        var cut = Renderizar();

        var contenedor = Contenedor(cut);
        Assert.Equal("p4b-split-pane p4b-split-pane-horizontal", contenedor.GetAttribute("class"));
        var hijos = contenedor.Children;
        Assert.Equal(3, hijos.Length);
        Assert.Equal("uno", hijos[0].Id);
        Assert.Equal("p4b-split-pane-panel", hijos[0].GetAttribute("class"));
        Assert.Equal("Uno", hijos[0].TextContent);
        Assert.Equal("dos", hijos[2].Id);

        var separador = hijos[1];
        Assert.Equal("p4b-split-pane-separator", separador.GetAttribute("class"));
        separador.ShouldHaveRole("separator");
        Assert.Equal("0", separador.GetAttribute("tabindex"));
        separador.ShouldHaveAria("orientation", "vertical");
        separador.ShouldHaveAria("valuenow", "50");
        separador.ShouldHaveAria("valuemin", "0");
        separador.ShouldHaveAria("valuemax", "100");
        separador.ShouldHaveAria("controls", "uno");
        separador.ShouldHaveAria("label", "Cambiar el tamaño de los paneles");
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesWithGeneratedClasses()
    {
        var cut = Renderizar(p => p
            .Add(c => c.PaneClass, "border p4b-split-pane")
            .Add(c => c.PaneStyle, "height: 20rem"));

        var contenedor = Contenedor(cut);
        contenedor.ShouldHaveClasses("p4b-split-pane", "p4b-split-pane-horizontal", "border");
        contenedor.ShouldHaveNoDuplicateClasses();
        Assert.Equal("height: 20rem", contenedor.GetAttribute("style"));
        Assert.Equal("pane", contenedor.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_PanelClassAndAttributes_GoToPanel()
    {
        ConfigurarJs();

        var cut = Render<SplitPane>(p => p.AddChildContent<SplitPanel>(panel => panel
            .Add(x => x.Class, "p-3")
            .Add(x => x.Style, "color: red")
            .AddUnmatched("data-x", "1")));

        var panel = cut.Find("[data-p4b-split-panel]");
        panel.ShouldHaveClasses("p4b-split-pane-panel", "p-3");
        Assert.Equal("color: red", panel.GetAttribute("style"));
        Assert.Equal("1", panel.GetAttribute("data-x"));
        Assert.False(string.IsNullOrEmpty(panel.Id));
        Assert.Empty(cut.FindAll("[data-p4b-split-separator]"));
    }

    [Fact]
    public void Render_Vertical_ChangesSeparatorClassAndOrientation()
    {
        var cut = Renderizar(p => p.Add(c => c.Orientation, Orientation.Vertical));

        Contenedor(cut).ShouldHaveClasses("p4b-split-pane-vertical");
        Separador(cut).ShouldHaveAria("orientation", "horizontal");
    }

    [Theory]
    [InlineData(Breakpoint.ExtraSmall, "p4b-split-pane-stack-xs")]
    [InlineData(Breakpoint.Small, "p4b-split-pane-stack-sm")]
    [InlineData(Breakpoint.Medium, "p4b-split-pane-stack-md")]
    [InlineData(Breakpoint.ExtraLarge2, "p4b-split-pane-stack-xxl")]
    public void Render_StackBelow_AddsStackClass(Breakpoint punto, string clase)
    {
        var cut = Renderizar(p => p.Add(c => c.StackBelow, punto));

        Contenedor(cut).ShouldHaveClasses(clase);
    }

    [Fact]
    public void Render_ThreePanels_OneSeparatorBetweenEachPair()
    {
        var cut = Renderizar(p => p.Add(c => c.Tres, true));

        Assert.Equal(2, cut.FindAll("[role=separator]").Count);
        Separador(cut, 0).ShouldHaveAria("controls", "uno");
        Separador(cut, 1).ShouldHaveAria("controls", "dos");
        Assert.Equal(new double[] { 33.333, 33.333, 33.333 }, UltimoApply().Tamanos.Select(t => Math.Round(t, 3)));
    }

    [Fact]
    public void Render_PanelSeparatorLabel_ReplacesContainerOne()
    {
        var cut = Renderizar(p => p.Add(c => c.SeparatorLabel2, "Ancho de la vista previa"));

        Separador(cut).ShouldHaveAria("label", "Ancho de la vista previa");
    }

    [Fact]
    public void Render_SplitPanelWithoutSplitPane_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<SplitPanel>());
    }

    [Fact]
    public void Render_InvalidSize_ThrowsFormatException()
    {
        ConfigurarJs();

        Assert.Throws<FormatException>(() => Render<SplitPaneDePrueba>(p => p.Add(c => c.Size1, "10em")));
    }

    // -----------------------------------------------------------------------------------------------------
    // Sizes (applied through CSSOM from JS)
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Interactive_ConnectsModuleAndAppliesSizesWithoutStyleAttributes()
    {
        var cut = Renderizar(p => p.Add(c => c.Size1, "30%"));

        Assert.Single(_modulo.Invocations[SplitPane.CreateFunction]);
        var create = _modulo.Invocations[SplitPane.CreateFunction][0].Arguments;
        var opciones = Assert.IsType<Dictionary<string, object?>>(create[2]);
        Assert.Equal(false, opciones["vertical"]);
        Assert.Null(opciones["storageKey"]);
        Assert.Empty(_modulo.Invocations[SplitPane.LoadFunction]);

        var (tamanos, limites, estado) = UltimoApply();
        Assert.Equal(new double[] { 30, 70 }, tamanos);
        Assert.Equal(new double[] { 0, 100 }, limites);
        Assert.Null(estado);
        Separador(cut).ShouldHaveAria("valuenow", "30");
        Assert.All(cut.FindAll("[data-p4b-split-panel]"), panel => Assert.False(panel.HasAttribute("style")));
    }

    [Fact]
    public void Render_SizeInPixels_CalculatedWithMeasuredSpace()
    {
        var cut = Renderizar(p => p.Add(c => c.Size1, "250px"), disponible: 1000);

        Assert.Equal(new double[] { 25, 75 }, UltimoApply().Tamanos);
        Separador(cut).ShouldHaveAria("valuenow", "25");
    }

    [Fact]
    public void Render_MinimumAndMaximum_LimitSizeAndAriaValues()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Size1, "90%")
            .Add(c => c.Max1, "70%")
            .Add(c => c.Min2, "200px"));

        var separador = Separador(cut);
        separador.ShouldHaveAria("valuenow", "70");
        separador.ShouldHaveAria("valuemin", "0");
        separador.ShouldHaveAria("valuemax", "70");
        Assert.Equal(new double[] { 70, 30 }, UltimoApply().Tamanos);
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard (window splitter pattern)
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("ArrowRight", "55")]
    [InlineData("ArrowLeft", "45")]
    [InlineData("ArrowUp", "50")]
    [InlineData("ArrowDown", "50")]
    public async Task KeyDown_ArrowsInHorizontal_MoveSeparatorOnItsAxis(string tecla, string esperado)
    {
        var cut = Renderizar();

        await Tecla(cut, tecla);

        Separador(cut).ShouldHaveAria("valuenow", esperado);
    }

    [Theory]
    [InlineData("ArrowDown", "55")]
    [InlineData("ArrowUp", "45")]
    [InlineData("ArrowRight", "50")]
    public async Task KeyDown_ArrowsInVertical_MoveSeparatorUpAndDown(string tecla, string esperado)
    {
        var cut = Renderizar(p => p.Add(c => c.Orientation, Orientation.Vertical));

        await Tecla(cut, tecla);

        Separador(cut).ShouldHaveAria("valuenow", esperado);
    }

    [Fact]
    public async Task KeyDown_InRtl_RightArrowShrinksFirstPanel()
    {
        var cut = Renderizar(rtl: true);

        await Tecla(cut, "ArrowRight");

        Separador(cut).ShouldHaveAria("valuenow", "45");
    }

    [Fact]
    public async Task KeyDown_HomeAndEnd_MoveSeparatorToMinimumAndMaximum()
    {
        var cut = Renderizar(p => p.Add(c => c.Min1, "10%").Add(c => c.Min2, "300px"));

        await Tecla(cut, "Home");
        Separador(cut).ShouldHaveAria("valuenow", "10");

        await Tecla(cut, "End");
        Separador(cut).ShouldHaveAria("valuenow", "70");
    }

    [Fact]
    public async Task KeyDown_Arrow_AppliesSizesAndNotifiesSizesChanged()
    {
        var cut = Renderizar();

        await Tecla(cut, "ArrowRight");

        Assert.Equal(new double[] { 55, 45 }, UltimoApply().Tamanos);
        var cambio = Assert.Single(cut.Instance.Cambios);
        Assert.Equal(new double[] { 55, 45 }, cambio);
        Assert.Equal(new double[] { 55, 45 }, cut.Instance.Pane.Sizes);
    }

    [Fact]
    public async Task KeyDown_KeyboardStepInPixels_ConvertsWithAvailableSpace()
    {
        var cut = Renderizar(p => p.Add(c => c.KeyboardStep, "100px"), disponible: 1000);

        await Tecla(cut, "ArrowRight");

        Separador(cut).ShouldHaveAria("valuenow", "60");
    }

    [Fact]
    public async Task KeyDown_AtLimit_NotifiesNothing()
    {
        var cut = Renderizar(p => p.Add(c => c.Max1, "50%"));

        await Tecla(cut, "ArrowRight");

        Assert.Empty(cut.Instance.Cambios);
        Separador(cut).ShouldHaveAria("valuenow", "50");
    }

    [Fact]
    public async Task KeyDown_WithModifiersOrOtherKey_DoesNothing()
    {
        var cut = Renderizar();

        await Separador(cut).KeyDownAsync(new KeyboardEventArgs { Key = "ArrowRight", CtrlKey = true });
        await Tecla(cut, "a");

        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public async Task KeyDown_EnterWithSecondCollapsible_CollapsesAndExpandsIt()
    {
        var cut = Renderizar(p => p.Add(c => c.Collapsible2, true).Add(c => c.Size1, "40%"));

        await Tecla(cut, "Enter");

        Assert.True(cut.Instance.Plegado2);
        Assert.True(cut.Instance.Segundo.IsCollapsed);
        cut.Find("#dos").ShouldHaveClasses("p4b-split-pane-panel", "p4b-split-pane-panel-collapsed");
        Separador(cut).ShouldHaveAria("valuenow", "100");
        Assert.Equal(new double[] { 100, 0 }, UltimoApply().Tamanos);

        await Tecla(cut, "Enter");

        Assert.False(cut.Instance.Plegado2);
        cut.Find("#dos").ShouldNotHaveClasses("p4b-split-pane-panel-collapsed");
        Separador(cut).ShouldHaveAria("valuenow", "40");
    }

    [Fact]
    public async Task KeyDown_EnterWithFirstCollapsible_CollapsesFirst()
    {
        var cut = Renderizar(p => p.Add(c => c.Collapsible1, true).Add(c => c.Collapsible2, true));

        await Tecla(cut, "Enter");

        Assert.True(cut.Instance.Plegado1);
        Assert.False(cut.Instance.Plegado2);
        Separador(cut).ShouldHaveAria("valuenow", "0");
    }

    [Fact]
    public async Task KeyDown_EnterWithoutCollapsiblePanels_DoesNothing()
    {
        var cut = Renderizar();

        await Tecla(cut, "Enter");

        Assert.False(cut.Instance.Plegado2);
        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public async Task KeyDown_WithCollapsedPanel_ArrowsDoNotMoveSeparator()
    {
        var cut = Renderizar(p => p.Add(c => c.InicialPlegado2, true));

        await Tecla(cut, "ArrowLeft");

        Separador(cut).ShouldHaveAria("valuenow", "100");
        Separador(cut).ShouldHaveAria("valuemin", "100");
        Separador(cut).ShouldHaveAria("valuemax", "100");
        Assert.Empty(cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Collapsing by parameter and by methods
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Collapsed_ParameterChanges_CollapsesWithoutNotifyingCollapsedChanged()
    {
        var cut = Renderizar();

        cut.InvokeAsync(() => cut.Instance.PlegarSegundo(true));

        cut.Find("#dos").ShouldHaveClasses("p4b-split-pane-panel-collapsed");
        Assert.Equal(new double[] { 100, 0 }, UltimoApply().Tamanos);
        Assert.Single(cut.Instance.Cambios);
    }

    [Fact]
    public async Task ToggleAsync_OfPanel_CollapsesAndNotifies()
    {
        var cut = Renderizar();

        await cut.InvokeAsync(() => cut.Instance.Segundo.ToggleAsync());

        Assert.True(cut.Instance.Plegado2);
        await cut.InvokeAsync(() => cut.Instance.Segundo.ExpandAsync());
        Assert.False(cut.Instance.Plegado2);
        await cut.InvokeAsync(() => cut.Instance.Segundo.CollapseAsync());
        Assert.True(cut.Instance.Plegado2);
    }

    [Fact]
    public async Task CollapseAsync_LastExpanded_DoesNotCollapse()
    {
        var cut = Renderizar(p => p.Add(c => c.InicialPlegado2, true));

        await cut.InvokeAsync(() => cut.Instance.Primero.CollapseAsync());

        Assert.False(cut.Instance.Plegado1);
        Assert.False(cut.Instance.Primero.IsCollapsed);
    }

    [Fact]
    public async Task ResetAsync_AfterChanges_RestoresInitialSizes()
    {
        var cut = Renderizar(p => p.Add(c => c.Size1, "30%"));
        await Tecla(cut, "End");

        await cut.InvokeAsync(() => cut.Instance.Pane.ResetAsync());

        Separador(cut).ShouldHaveAria("valuenow", "30");
        Assert.Equal(new double[] { 30, 70 }, UltimoApply().Tamanos);
    }

    // -----------------------------------------------------------------------------------------------------
    // Notices from JavaScript
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OnSeparatorMoved_DragEnd_UpdatesAndNotifies()
    {
        var cut = Renderizar();

        await cut.InvokeAsync(() => cut.Instance.Pane.OnSeparatorMoved(0, 62.5));

        Separador(cut).ShouldHaveAria("valuenow", "63");
        Assert.Equal(new double[] { 62.5, 37.5 }, Assert.Single(cut.Instance.Cambios));
    }

    [Fact]
    public async Task OnSeparatorMoved_OutOfLimits_ClampsToLimit()
    {
        var cut = Renderizar(p => p.Add(c => c.Min2, "40%"));

        await cut.InvokeAsync(() => cut.Instance.Pane.OnSeparatorMoved(0, 90));

        Assert.Equal(new double[] { 60, 40 }, UltimoApply().Tamanos);
    }

    [Fact]
    public async Task OnSeparatorMoved_NoChanges_ReturnsStateToBrowser()
    {
        var cut = Renderizar();
        var antes = _handle.Invocations[SplitPane.ApplyFunction].Count;

        await cut.InvokeAsync(() => cut.Instance.Pane.OnSeparatorMoved(0, 50));

        Assert.Equal(antes + 1, _handle.Invocations[SplitPane.ApplyFunction].Count);
        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public async Task OnResized_MinimumInPixels_RecalculatesWithNewSpace()
    {
        var cut = Renderizar(p => p.Add(c => c.Min1, "300px"), disponible: 1000);

        await cut.InvokeAsync(() => cut.Instance.Pane.OnResized(500, false));

        Separador(cut).ShouldHaveAria("valuenow", "60");
        Separador(cut).ShouldHaveAria("valuemin", "60");
        Assert.Equal(new double[] { 60, 40 }, UltimoApply().Tamanos);
        Assert.Empty(cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Persistence
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithStorageKey_RestoresSavedState()
    {
        var cut = Renderizar(p => p.Add(c => c.StorageKey, "editor"), guardado: "30,70|00");

        Assert.Equal("editor", _modulo.Invocations[SplitPane.LoadFunction][0].Arguments[0]);
        var opciones = Assert.IsType<Dictionary<string, object?>>(_modulo.Invocations[SplitPane.CreateFunction][0].Arguments[2]);
        Assert.Equal("editor", opciones["storageKey"]);
        Separador(cut).ShouldHaveAria("valuenow", "30");
        Assert.Null(UltimoApply().Estado);
    }

    [Fact]
    public void Render_SavedStateWithCollapsed_UpdatesPanelBind()
    {
        var cut = Renderizar(p => p.Add(c => c.StorageKey, "editor"), guardado: "100,0|01");

        Assert.True(cut.Instance.Plegado2);
        cut.Find("#dos").ShouldHaveClasses("p4b-split-pane-panel-collapsed");
    }

    [Theory]
    [InlineData("basura")]
    [InlineData("10,20,70|000")]
    [InlineData("50,50|11")]
    [InlineData("150,50|00")]
    public void Render_InvalidSavedState_IsIgnored(string guardado)
    {
        var cut = Renderizar(p => p.Add(c => c.StorageKey, "editor").Add(c => c.Size1, "40%"), guardado: guardado);

        Separador(cut).ShouldHaveAria("valuenow", "40");
    }

    [Fact]
    public async Task KeyDown_WithStorageKey_SavesState()
    {
        var cut = Renderizar(p => p.Add(c => c.StorageKey, "editor"));

        await Tecla(cut, "ArrowLeft");

        Assert.Equal("45,55|00", UltimoApply().Estado);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes and lifecycle
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_StaticSsr_DecorativeSeparatorWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<SplitPaneDePrueba>(p => p.Add(c => c.Size1, "30%"));

        var separador = Separador(cut);
        Assert.Equal("p4b-split-pane-separator p4b-split-pane-separator-static", separador.GetAttribute("class"));
        Assert.Equal("true", separador.GetAttribute("aria-hidden"));
        Assert.False(separador.HasAttribute("role"));
        Assert.False(separador.HasAttribute("tabindex"));
        Assert.False(separador.HasAttribute("aria-valuenow"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_StaticSsrWithCollapsedPanel_HidesIt()
    {
        UsarStaticSsr();

        var cut = Render<SplitPaneDePrueba>(p => p.Add(c => c.InicialPlegado2, true));

        cut.Find("#dos").ShouldHaveClasses("p4b-split-pane-panel-collapsed");
    }

    [Fact]
    public void Render_Prerender_SameMarkupAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Render<SplitPaneDePrueba>(p => p.Add(c => c.Size1, "30%")
            .SetAssignedRenderMode(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveServer));

        var separador = Separador(cut);
        separador.ShouldHaveRole("separator");
        Assert.Equal("0", separador.GetAttribute("tabindex"));
        separador.ShouldHaveAria("valuenow", "30");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task DisposeAsync_Connected_ReleasesBrowserObject()
    {
        var cut = Renderizar();
        Assert.NotNull(cut);

        await DisposeComponentsAsync();

        Assert.Single(_handle.Invocations[SplitPane.DisposeFunction]);
    }

    [Fact]
    public async Task DisposeAsync_StaticSsr_DoesNotCallJs()
    {
        UsarStaticSsr();
        Render<SplitPaneDePrueba>();

        await DisposeComponentsAsync();

        Assert.Empty(JSInterop.Invocations);
    }
}
