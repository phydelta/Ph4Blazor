using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ModalTests : Ph4BlazorTestContext
{
    private static IElement Elemento(IRenderedComponent<ModalDePrueba> cut) => cut.Find("[data-prueba=modal]");

    private IRenderedComponent<ModalDePrueba> Abierto(
        Action<ComponentParameterCollectionBuilder<ModalDePrueba>>? parametros = null) =>
        Render<ModalDePrueba>(p =>
        {
            p.Add(c => c.Visible, true);
            parametros?.Invoke(p);
        });

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Closed_RendersNothingAndDoesNotCallJs()
    {
        var cut = Render<ModalDePrueba>();

        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(cut.FindAll(".modal-backdrop"));
        Assert.False(cut.Instance.Modal.IsVisible);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Visible_RendersDialogWithAccessibilityAndBackdrop()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto();

        var modal = Elemento(cut);
        // No style attribute (strict CSP, #75): the display comes from the style provider class.
        Assert.Equal("modal d-block fade show", modal.GetAttribute("class"));
        Assert.Null(modal.GetAttribute("style"));
        Assert.Equal("modal", modal.Id);
        Assert.Equal("-1", modal.GetAttribute("tabindex"));
        modal.ShouldHaveRole("dialog");
        modal.ShouldHaveAria("modal", "true");
        var titulo = cut.Find("h5.modal-title");
        Assert.False(string.IsNullOrEmpty(titulo.Id));
        modal.ShouldHaveAria("labelledby", titulo.Id);
        Assert.Equal("modal-dialog", cut.Find(".modal > div").GetAttribute("class"));
        Assert.NotNull(cut.Find(".modal-dialog > .modal-content > .modal-header"));
        Assert.Equal("Cuerpo", cut.Find(".modal-body").TextContent);
        Assert.Equal("Pie", cut.Find(".modal-footer").TextContent);
        Assert.Equal("modal-backdrop fade show", cut.Find("div.modal-backdrop").GetAttribute("class"));
        Assert.True(cut.Instance.Modal.IsVisible);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.LockScrollFunction));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.LayerFunction));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.TrapFocusFunction));
        Assert.Equal("autofocus", js.OpcionesDeFoco()["initialFocus"]);
        Assert.Equal(true, js.OpcionesDeFoco()["restoreFocus"]);
        Assert.Equal(true, js.OpcionesDeCapa()["backdrop"]);
        Assert.Equal(1, cut.Instance.Mostrados);
    }

    [Fact]
    public void Render_WithTitleId_AriaLabelledbyPointsToTitle()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto(p => p.Add(c => c.TitleId, "titulo-propio"));

        Assert.Equal("titulo-propio", cut.Find(".modal-title").Id);
        Elemento(cut).ShouldHaveAria("labelledby", "titulo-propio");
    }

    [Theory]
    [InlineData(ModalSize.Small, false, false, ModalFullscreen.None, "modal-dialog modal-sm")]
    [InlineData(ModalSize.Large, true, false, ModalFullscreen.None, "modal-dialog modal-lg modal-dialog-centered")]
    [InlineData(ModalSize.ExtraLarge, false, true, ModalFullscreen.None, "modal-dialog modal-xl modal-dialog-scrollable")]
    [InlineData(ModalSize.Medium, false, false, ModalFullscreen.Always, "modal-dialog modal-fullscreen")]
    [InlineData(ModalSize.Medium, false, false, ModalFullscreen.MediumDown, "modal-dialog modal-fullscreen-md-down")]
    public void Render_SizeAndPosition_AppliesClassesToDialog(
        ModalSize tamano, bool centrado, bool desplazable, ModalFullscreen pantalla, string esperado)
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto(p => p
            .Add(c => c.Size, tamano)
            .Add(c => c.Centered, centrado)
            .Add(c => c.Scrollable, desplazable)
            .Add(c => c.Fullscreen, pantalla));

        Assert.Equal(esperado, cut.Find(".modal > div").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithExtraClasses_CombinesWithoutRepeating()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto(p => p.Add(c => c.DialogClass, "mi-dialogo"));

        cut.Find(".modal-dialog").ShouldHaveClasses("modal-dialog", "mi-dialogo").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithoutAnimation_DoesNotUseFade()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto(p => p.Add(c => c.Animation, false));

        Assert.Equal("modal d-block show", Elemento(cut).GetAttribute("class"));
        Assert.Equal("modal-backdrop show", cut.Find(".modal-backdrop").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithoutBackdrop_DoesNotRenderBackdropOrNotifyClicks()
    {
        var js = SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto(p => p.Add(c => c.Backdrop, OverlayBackdrop.None));

        Assert.Empty(cut.FindAll(".modal-backdrop"));
        Assert.Equal(false, js.OpcionesDeCapa()["backdrop"]);
    }

    [Fact]
    public void Render_Header_RendersCloseButtonWithLabel()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Abierto();

        var aspa = cut.Find(".modal-header button");
        aspa.ShouldHaveClasses("btn-close").ShouldHaveAria("label", "Cerrar");
        Assert.Equal("button", aspa.GetAttribute("type"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Open and close
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task ShowAsync_Closed_AnimatesEntryAndNotifies()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Render<ModalDePrueba>();

        await cut.InvokeAsync(cut.Instance.Modal.ShowAsync);

        Assert.Equal("modal d-block fade show", Elemento(cut).GetAttribute("class"));
        Assert.True(cut.Instance.Modal.IsVisible);
        Assert.Equal([true], cut.Instance.Cambios);
        Assert.Equal(1, cut.Instance.Mostrados);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.ReflowFunction));
        Assert.True(js.Llamadas(OverlayJsModule.WaitForTransitionFunction) >= 1);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.TrapFocusFunction));
    }

    [Fact]
    public void Visible_ParameterChanges_OpensAndCloses()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Render<ModalDePrueba>();

        cut.Render(p => p.Add(c => c.Visible, true));
        Assert.True(cut.Instance.Modal.IsVisible);
        Assert.Equal("modal d-block fade show", Elemento(cut).GetAttribute("class"));

        cut.Render(p => p.Add(c => c.Visible, false));
        Assert.False(cut.Instance.Modal.IsVisible);
        Assert.Empty(cut.FindAll(".modal"));
        Assert.Equal(1, cut.Instance.Ocultados);
        Assert.Empty(cut.Instance.Cambios);
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Capa));
    }

    [Fact]
    public async Task HideAsync_Open_ClosesReleasesAndNotifies()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        await cut.InvokeAsync(cut.Instance.Modal.HideAsync);

        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(cut.FindAll(".modal-backdrop"));
        Assert.False(cut.Instance.Modal.IsVisible);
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
        var cut = Render<ModalDePrueba>();

        await cut.InvokeAsync(cut.Instance.Modal.ToggleAsync);
        Assert.True(cut.Instance.Modal.IsVisible);

        await cut.InvokeAsync(cut.Instance.Modal.ToggleAsync);
        Assert.False(cut.Instance.Modal.IsVisible);
        Assert.Equal([true, false], cut.Instance.Cambios);
    }

    [Fact]
    public async Task ShowAsync_AlreadyOpen_DoesNotNotifyAgain()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        await cut.InvokeAsync(cut.Instance.Modal.ShowAsync);

        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public void CloseButton_Click_ClosesModal()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        cut.Find(".modal-header button").Click();

        Assert.False(cut.Instance.Modal.IsVisible);
        Assert.Equal([false], cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Escape and backdrop click (layer callbacks)
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OnOverlayDismiss_Escape_Closes()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        await cut.InvokeAsync(() => js.Callbacks().OnOverlayDismiss("escape"));

        Assert.False(cut.Instance.Modal.IsVisible);
        Assert.Equal([false], cut.Instance.Cambios);
    }

    [Fact]
    public async Task OnOverlayDismiss_EscapeWithoutKeyboard_StaysOpenAndBounces()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto(p => p.Add(c => c.Keyboard, false));
        var esperas = js.Llamadas(OverlayJsModule.WaitForTransitionFunction);

        await cut.InvokeAsync(() => js.Callbacks().OnOverlayDismiss("escape"));

        Assert.True(cut.Instance.Modal.IsVisible);
        Assert.Empty(cut.Instance.Cambios);
        // The bounce (modal-static) waits for the dialog transition and is then removed.
        Assert.Equal(esperas + 1, js.Llamadas(OverlayJsModule.WaitForTransitionFunction));
        Elemento(cut).ShouldNotHaveClasses("modal-static");
    }

    [Theory]
    [InlineData(OverlayBackdrop.Dismissible, false)]
    [InlineData(OverlayBackdrop.Static, true)]
    public async Task OnOverlayDismiss_ClickOnBackdrop_ClosesUnlessStaticBackdrop(OverlayBackdrop fondo, bool sigueAbierto)
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto(p => p.Add(c => c.Backdrop, fondo));

        await cut.InvokeAsync(() => js.Callbacks().OnOverlayDismiss("outside"));

        Assert.Equal(sigueAbierto, cut.Instance.Modal.IsVisible);
    }

    [Theory]
    [InlineData("breakpoint")]
    [InlineData("otro")]
    public async Task OnOverlayDismiss_OtherReasons_DoesNotClose(string motivo)
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Abierto();

        await cut.InvokeAsync(() => js.Callbacks().OnOverlayDismiss(motivo));

        Assert.True(cut.Instance.Modal.IsVisible);
    }

    // -----------------------------------------------------------------------------------------------------
    // Stacking
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_TwoModalsOpen_SecondIsOnTop()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Render(builder =>
        {
            builder.OpenComponent<Modal>(0);
            builder.AddComponentParameter(1, nameof(Modal.Visible), true);
            builder.AddComponentParameter(2, nameof(Modal.Id), "primero");
            builder.CloseComponent();
            builder.OpenComponent<Modal>(3);
            builder.AddComponentParameter(4, nameof(Modal.Visible), true);
            builder.AddComponentParameter(5, nameof(Modal.Id), "segundo");
            builder.CloseComponent();
        });

        // Stacking uses classes (p4b-modal-level-n, z-index in the theme stylesheet), with no style attribute (#75).
        Assert.Equal("modal d-block fade show", cut.Find("#primero").GetAttribute("class"));
        Assert.Equal("modal d-block p4b-modal-level-1 fade show", cut.Find("#segundo").GetAttribute("class"));
        Assert.Null(cut.Find("#primero").GetAttribute("style"));
        Assert.Null(cut.Find("#segundo").GetAttribute("style"));
        var fondos = cut.FindAll(".modal-backdrop");
        Assert.Equal("modal-backdrop fade show", fondos[0].GetAttribute("class"));
        Assert.Equal("modal-backdrop p4b-modal-level-1 fade show", fondos[1].GetAttribute("class"));
        Assert.All(fondos, f => Assert.Null(f.GetAttribute("style")));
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
            await cut.Instance.Modal.DisposeAsync();
            await cut.Instance.Modal.DisposeAsync();
        });

        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Capa));
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Scroll));
        Assert.Equal(1, SuperposicionJs.Liberaciones(js.Foco));
    }

    [Fact]
    public async Task ShowAsync_AfterRelease_DoesNothing()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<ModalDePrueba>();
        await cut.InvokeAsync(async () => await cut.Instance.Modal.DisposeAsync());

        await cut.InvokeAsync(cut.Instance.Modal.ShowAsync);

        Assert.False(cut.Instance.Modal.IsVisible);
        Assert.Empty(cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Static SSR and prerender
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_Visible_RendersStaticModalWithoutCloseButtonOrJs()
    {
        UsarStaticSsr();

        var cut = Abierto();

        Assert.Equal("modal d-block fade show", Elemento(cut).GetAttribute("class"));
        Assert.Equal("modal-backdrop fade show", cut.Find(".modal-backdrop").GetAttribute("class"));
        Assert.Empty(cut.FindAll(".modal-header button"));
        Assert.Empty(cut.FindAll(".modal-header a"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithCloseHref_RendersCloseButtonAsLink()
    {
        UsarStaticSsr();

        var cut = Abierto(p => p.Add(c => c.CloseHref, "/inicio"));

        var aspa = cut.Find(".modal-header a.btn-close");
        Assert.Equal("/inicio", aspa.GetAttribute("href"));
        aspa.ShouldHaveAria("label", "Cerrar");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_Closed_RendersNothing()
    {
        UsarStaticSsr();

        var cut = Render<ModalDePrueba>();

        Assert.Empty(cut.FindAll(".modal"));
    }

    [Fact]
    public void Prerender_Visible_RendersSameAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Render<ModalDePrueba>(p => p.Add(c => c.Visible, true).SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal("modal d-block fade show", Elemento(cut).GetAttribute("class"));
        Elemento(cut).ShouldHaveRole("dialog").ShouldHaveAria("modal", "true");
        // In prerender the close X is already the button of the interactive render.
        Assert.NotNull(cut.Find(".modal-header button.btn-close"));
        Assert.Empty(JSInterop.Invocations);
    }
}
