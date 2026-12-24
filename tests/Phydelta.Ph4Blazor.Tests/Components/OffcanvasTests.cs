using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class OffcanvasTests : Ph4BlazorTestContext
{
    private static IElement Panel(IRenderedComponent<OffcanvasDePrueba> cut) => cut.Find("[data-prueba=panel]");

    private IRenderedComponent<OffcanvasDePrueba> Abierto(
        Action<ComponentParameterCollectionBuilder<OffcanvasDePrueba>>? parametros = null) =>
        Render<OffcanvasDePrueba>(p =>
        {
            p.Add(c => c.Visible, true);
            parametros?.Invoke(p);
        });

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Closed_RendersHiddenPanelWithoutBackdropOrJs()
    {
        var cut = Render<OffcanvasDePrueba>();

        var panel = Panel(cut);
        Assert.Equal("offcanvas offcanvas-start", panel.GetAttribute("class"));
        Assert.Equal("-1", panel.GetAttribute("tabindex"));
        Assert.Null(panel.GetAttribute("role"));
        panel.ShouldNotHaveAria("modal");
        var titulo = cut.Find("h5.offcanvas-title");
        panel.ShouldHaveAria("labelledby", titulo.Id!);
        Assert.Empty(cut.FindAll(".offcanvas-backdrop"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Visible_RendersDialogWithBackdropAndActivatesLayer()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto();

        var panel = Panel(cut);
        Assert.Equal("offcanvas offcanvas-start show", panel.GetAttribute("class"));
        panel.ShouldHaveRole("dialog").ShouldHaveAria("modal", "true");
        Assert.Equal("offcanvas-backdrop fade show", cut.Find("div.offcanvas-backdrop").GetAttribute("class"));
        Assert.NotNull(cut.Find(".offcanvas-header button.btn-close"));
        Assert.Equal("Cuerpo", cut.Find(".offcanvas-body").TextContent);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.LockScrollFunction));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.TrapFocusFunction));
        var opciones = js.OpcionesDeCapa();
        Assert.Equal(true, opciones["backdrop"]);
        Assert.Equal(0, opciones["hideFrom"]);
        Assert.Equal(1, cut.Instance.Mostrados);
    }

    [Theory]
    [InlineData(Placement.Start, Breakpoint.ExtraSmall, "offcanvas offcanvas-start")]
    [InlineData(Placement.End, Breakpoint.ExtraSmall, "offcanvas offcanvas-end")]
    [InlineData(Placement.Top, Breakpoint.ExtraSmall, "offcanvas offcanvas-top")]
    [InlineData(Placement.Bottom, Breakpoint.Large, "offcanvas-lg offcanvas-bottom")]
    public void Render_PositionAndResponsive_AppliesClasses(Placement posicion, Breakpoint punto, string esperado)
    {
        var cut = Render<OffcanvasDePrueba>(p => p.Add(c => c.Placement, posicion).Add(c => c.Responsive, punto));

        Assert.Equal(esperado, Panel(cut).GetAttribute("class"));
    }

    [Fact]
    public void Render_WithExtraClass_CombinesWithoutRepeating()
    {
        var cut = Render<OffcanvasDePrueba>(p => p.Add(c => c.Class, "mi-panel offcanvas"));

        Panel(cut).ShouldHaveClasses("offcanvas", "offcanvas-start", "mi-panel").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_Responsive_ClosesAtBreakpoint()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        Abierto(p => p.Add(c => c.Responsive, Breakpoint.Large));

        Assert.Equal(992, js.OpcionesDeCapa()["hideFrom"]);
    }

    [Fact]
    public void Render_WithoutBackdrop_DoesNotRenderBackdropOrNotifyClicks()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto(p => p.Add(c => c.Backdrop, OverlayBackdrop.None));

        Assert.Empty(cut.FindAll(".offcanvas-backdrop"));
        Assert.Equal(false, js.OpcionesDeCapa()["backdrop"]);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.TrapFocusFunction));
    }

    [Fact]
    public void Render_BodyScroll_DoesNotBlockScroll()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        Abierto(p => p.Add(c => c.BodyScroll, true));

        Assert.Equal(0, js.Llamadas(OverlayJsModule.LockScrollFunction));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.TrapFocusFunction));
    }

    [Fact]
    public void Render_BodyScrollWithoutBackdrop_DoesNotTrapFocus()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        Abierto(p => p.Add(c => c.BodyScroll, true).Add(c => c.Backdrop, OverlayBackdrop.None));

        Assert.Equal(0, js.Llamadas(OverlayJsModule.LockScrollFunction));
        Assert.Equal(0, js.Llamadas(OverlayJsModule.TrapFocusFunction));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.LayerFunction));
    }

    // -----------------------------------------------------------------------------------------------------
    // p4b-offcanvas variant
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_ClosedContainedVariant_AlwaysRendersPanelAndBackdrop()
    {
        var cut = Render<OffcanvasDePrueba>(p => p
            .Add(c => c.Variant, OffcanvasVariant.Contained)
            .Add(c => c.Responsive, Breakpoint.Large)
            .Add(c => c.Fixed, true));

        Assert.Equal("p4b-offcanvas p4b-offcanvas-start p4b-offcanvas-fixed", Panel(cut).GetAttribute("class"));
        Assert.Equal("p4b-offcanvas-backdrop d-lg-none", cut.Find(".p4b-offcanvas-backdrop").GetAttribute("class"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task ShowAsync_ContainedVariant_AddsShowAndUsesOwnBackdrop()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Render<OffcanvasDePrueba>(p => p.Add(c => c.Variant, OffcanvasVariant.Contained).Add(c => c.Placement, Placement.End));

        await cut.InvokeAsync(cut.Instance.Offcanvas.ShowAsync);

        Assert.Equal("p4b-offcanvas p4b-offcanvas-end show", Panel(cut).GetAttribute("class"));
        Assert.Equal(true, js.OpcionesDeCapa()["backdrop"]);
        Assert.NotNull(js.Modulo.Invocations[OverlayJsModule.LayerFunction][^1].Arguments[1]);
    }

    // -----------------------------------------------------------------------------------------------------
    // Open and close
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task ShowAsync_Closed_AnimatesEntryAndNotifies()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Render<OffcanvasDePrueba>();

        await cut.InvokeAsync(cut.Instance.Offcanvas.ShowAsync);

        Assert.Equal("offcanvas offcanvas-start show", Panel(cut).GetAttribute("class"));
        Assert.True(cut.Instance.Offcanvas.IsVisible);
        Assert.Equal([true], cut.Instance.Cambios);
        Assert.Equal(1, cut.Instance.Mostrados);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.ReflowFunction));
    }

    [Fact]
    public async Task HideAsync_Open_HidesReleasesAndNotifies()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        await cut.InvokeAsync(cut.Instance.Offcanvas.HideAsync);

        var panel = Panel(cut);
        Assert.Equal("offcanvas offcanvas-start", panel.GetAttribute("class"));
        Assert.Null(panel.GetAttribute("role"));
        Assert.Empty(cut.FindAll(".offcanvas-backdrop"));
        Assert.Equal([false], cut.Instance.Cambios);
        Assert.Equal(1, cut.Instance.Ocultados);
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Capa));
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Scroll));
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Foco));
    }

    [Fact]
    public async Task ToggleAsync_Twice_OpensAndCloses()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<OffcanvasDePrueba>();

        await cut.InvokeAsync(cut.Instance.Offcanvas.ToggleAsync);
        await cut.InvokeAsync(cut.Instance.Offcanvas.ToggleAsync);

        Assert.False(cut.Instance.Offcanvas.IsVisible);
        Assert.Equal([true, false], cut.Instance.Cambios);
    }

    [Fact]
    public void Visible_ParameterChanges_OpensAndClosesWithoutNotifying()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<OffcanvasDePrueba>();

        cut.Render(p => p.Add(c => c.Visible, true));
        Assert.True(cut.Instance.Offcanvas.IsVisible);

        cut.Render(p => p.Add(c => c.Visible, false));
        Assert.False(cut.Instance.Offcanvas.IsVisible);
        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public void CloseButton_Click_ClosesPanel()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        cut.Find(".offcanvas-header button").Click();

        Assert.False(cut.Instance.Offcanvas.IsVisible);
    }

    // -----------------------------------------------------------------------------------------------------
    // Escape, backdrop click and breakpoint (layer callbacks)
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("escape", true, OverlayBackdrop.Dismissible, false)]
    [InlineData("escape", false, OverlayBackdrop.Dismissible, true)]
    [InlineData("outside", true, OverlayBackdrop.Dismissible, false)]
    [InlineData("outside", true, OverlayBackdrop.Static, true)]
    [InlineData("breakpoint", true, OverlayBackdrop.Static, false)]
    [InlineData("otro", true, OverlayBackdrop.Dismissible, true)]
    public async Task OnOverlayDismiss_ByReasonAndOptions_ClosesOrStaysOpen(
        string motivo, bool teclado, OverlayBackdrop fondo, bool sigueAbierto)
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto(p => p.Add(c => c.Keyboard, teclado).Add(c => c.Backdrop, fondo));

        await cut.InvokeAsync(() => js.Callbacks().OnOverlayDismiss(motivo));

        Assert.Equal(sigueAbierto, cut.Instance.Offcanvas.IsVisible);
    }

    // -----------------------------------------------------------------------------------------------------
    // Disposal
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task DisposeAsync_Open_ReleasesBehaviorsOnce()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        await cut.InvokeAsync(async () =>
        {
            await cut.Instance.Offcanvas.DisposeAsync();
            await cut.Instance.Offcanvas.DisposeAsync();
        });

        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Capa));
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Scroll));
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Foco));
    }

    // -----------------------------------------------------------------------------------------------------
    // Static SSR and prerender
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_Visible_RendersOpenPanelWithoutCloseButtonOrJs()
    {
        UsarStaticSsr();

        var cut = Abierto();

        Assert.Equal("offcanvas offcanvas-start show", Panel(cut).GetAttribute("class"));
        Assert.Equal("offcanvas-backdrop fade show", cut.Find(".offcanvas-backdrop").GetAttribute("class"));
        Assert.Empty(cut.FindAll(".offcanvas-header button, .offcanvas-header a"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithCloseHref_RendersCloseButtonAsLink()
    {
        UsarStaticSsr();

        var cut = Abierto(p => p.Add(c => c.CloseHref, "/panel"));

        var aspa = cut.Find(".offcanvas-header a.btn-close");
        Assert.Equal("/panel", aspa.GetAttribute("href"));
        aspa.ShouldHaveAria("label", "Cerrar");
    }

    [Fact]
    public void Prerender_Visible_RendersOpenPanelWithoutJs()
    {
        UsarPrerender();

        var cut = Render<OffcanvasDePrueba>(p => p.Add(c => c.Visible, true).SetAssignedRenderMode(RenderMode.InteractiveWebAssembly));

        Assert.Equal("offcanvas offcanvas-start show", Panel(cut).GetAttribute("class"));
        Assert.NotNull(cut.Find(".offcanvas-header button.btn-close"));
        Assert.Empty(JSInterop.Invocations);
    }
}
