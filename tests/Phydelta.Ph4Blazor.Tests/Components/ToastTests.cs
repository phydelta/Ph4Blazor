using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ToastTests : Ph4BlazorTestContext
{
    private readonly TiempoDePrueba _tiempo = new();

    public ToastTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private static IElement Elemento(IRenderedComponent<ToastDePrueba> cut) => cut.Find("[data-prueba=toast]");

    private IRenderedComponent<ToastDePrueba> Visible(
        Action<ComponentParameterCollectionBuilder<ToastDePrueba>>? parametros = null) =>
        Render<ToastDePrueba>(p =>
        {
            p.Add(c => c.Visible, true);
            parametros?.Invoke(p);
        });

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Hidden_RendersNothing()
    {
        var cut = Render<ToastDePrueba>();

        Assert.Empty(cut.FindAll(".toast"));
        Assert.Equal(0, _tiempo.Creados);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Visible_RendersAccessibleToast()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible();

        var toast = Elemento(cut);
        Assert.Equal("toast fade show", toast.GetAttribute("class"));
        Assert.Equal("toast", toast.Id);
        toast.ShouldHaveRole("status").ShouldHaveAria("live", "polite").ShouldHaveAria("atomic", "true");
        var fila = cut.Find(".toast > div");
        Assert.Equal("d-flex", fila.GetAttribute("class"));
        Assert.Equal("Mensaje", cut.Find(".toast-body").TextContent.Trim());
        var aspa = cut.Find(".d-flex > button.btn-close");
        aspa.ShouldHaveClasses("me-2", "m-auto").ShouldHaveAria("label", "Cerrar");
        Assert.True(cut.Instance.Toast.IsVisible);
    }

    [Fact]
    public void Render_Assertive_UsesAlertRoleAndAssertiveAriaLive()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible(p => p.Add(c => c.Assertive, true));

        Elemento(cut).ShouldHaveRole("alert").ShouldHaveAria("live", "assertive");
    }

    [Fact]
    public void Render_WithTitle_RendersHeaderWithCloseButton()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible(p => p.Add(c => c.Title, "Bootstrap").Add(c => c.Subtitle, "hace 11 min"));

        Assert.Equal("Bootstrap", cut.Find(".toast-header > strong.me-auto").TextContent);
        Assert.Equal("hace 11 min", cut.Find(".toast-header > small.text-body-secondary").TextContent);
        Assert.Equal("btn-close", cut.Find(".toast-header > button").GetAttribute("class"));
        Assert.Equal("Mensaje", cut.Find(".toast-header + .toast-body").TextContent.Trim());
        Assert.Empty(cut.FindAll(".d-flex"));
    }

    [Fact]
    public void Render_WithOwnHeader_UsesItInsteadOfTitle()
    {
        SuperposicionJs.Configurar(JSInterop);
        RenderFragment cabecera = b => b.AddMarkupContent(0, "<img class=\"me-2\" alt=\"\"><b>Propia</b>");

        var cut = Visible(p => p.Add(c => c.Header, cabecera).Add(c => c.Title, "Ignorado"));

        Assert.Equal("Propia", cut.Find(".toast-header b").TextContent);
        Assert.Empty(cut.FindAll(".toast-header strong"));
    }

    [Fact]
    public void Render_WithoutClose_RendersBodyOnly()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible(p => p.Add(c => c.Dismissible, false));

        Assert.Equal("toast-body", cut.Find(".toast > div").GetAttribute("class"));
        Assert.Empty(cut.FindAll("button"));
    }

    [Theory]
    [InlineData(Color.Primary, "toast fade show text-bg-primary border-0", "btn-close btn-close-white me-2 m-auto")]
    [InlineData(Color.Warning, "toast fade show text-bg-warning border-0", "btn-close me-2 m-auto")]
    public void Render_WithColor_AppliesColorAndMatchingCloseButton(Color color, string clases, string aspa)
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible(p => p.Add(c => c.Color, color));

        Elemento(cut).ShouldHaveClasses(clases.Split(' ')).ShouldHaveNoDuplicateClasses();
        cut.Find("button").ShouldHaveClasses(aspa.Split(' '));
    }

    [Fact]
    public void Render_WithoutAnimation_DoesNotUseFade()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible(p => p.Add(c => c.Animation, false));

        Assert.Equal("toast show", Elemento(cut).GetAttribute("class"));
    }

    [Fact]
    public void Render_NegativeDelay_Throws()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Visible(p => p.Add(c => c.Delay, TimeSpan.FromMilliseconds(-1))));

        Assert.Contains("Delay", error.Message, StringComparison.Ordinal);
    }

    // -----------------------------------------------------------------------------------------------------
    // Show and hide
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task ShowAsync_Hidden_AnimatesEntryAndNotifies()
    {
        var js = SuperposicionJs.Configurar(JSInterop);
        var cut = Render<ToastDePrueba>(p => p.Add(c => c.AutoHide, false));

        await cut.InvokeAsync(cut.Instance.Toast.ShowAsync);

        Assert.Equal("toast fade show", Elemento(cut).GetAttribute("class"));
        Assert.Equal([true], cut.Instance.Cambios);
        Assert.Equal(1, cut.Instance.Mostrados);
        Assert.Equal(1, js.Llamadas(OverlayJsModule.ReflowFunction));
        Assert.Equal(0, js.Llamadas(OverlayJsModule.LayerFunction));
    }

    [Fact]
    public async Task HideAsync_Visible_HidesAndNotifies()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible(p => p.Add(c => c.AutoHide, false));

        await cut.InvokeAsync(cut.Instance.Toast.HideAsync);

        Assert.Empty(cut.FindAll(".toast"));
        Assert.False(cut.Instance.Toast.IsVisible);
        Assert.Equal([false], cut.Instance.Cambios);
        Assert.Equal(1, cut.Instance.Ocultados);
    }

    [Fact]
    public void CloseButton_Click_HidesToast()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible(p => p.Add(c => c.AutoHide, false));

        cut.Find("button.btn-close").Click();

        Assert.Empty(cut.FindAll(".toast"));
        Assert.Equal([false], cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Auto-close (controllable TimeProvider)
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Autohide_PassesDelay_HidesItself()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible(p => p.Add(c => c.Delay, TimeSpan.FromMilliseconds(3000)));
        Assert.Equal(1, _tiempo.Activos);

        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(2999)));
        Assert.True(cut.Instance.Toast.IsVisible);

        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(1)));
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".toast")));
        Assert.Equal([false], cut.Instance.Cambios);
        Assert.Equal(0, _tiempo.Activos);
    }

    [Fact]
    public async Task Autohide_OnShow_StartsTimerWhenEntryEnds()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Render<ToastDePrueba>();
        Assert.Equal(0, _tiempo.Creados);

        await cut.InvokeAsync(cut.Instance.Toast.ShowAsync);

        Assert.Equal(1, _tiempo.Activos);
    }

    [Fact]
    public void AutoHide_Disabled_DoesNotCreateTimer()
    {
        SuperposicionJs.Configurar(JSInterop);

        Visible(p => p.Add(c => c.AutoHide, false));

        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void AutoHide_DisabledWhileVisible_StopsTimer()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible();

        cut.Render(p => p.Add(c => c.AutoHide, false));

        Assert.Equal(0, _tiempo.Activos);
    }

    [Fact]
    public async Task Autohide_PointerOver_PausesAndRestartsOnLeave()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible();

        await Elemento(cut).TriggerEventAsync("onmouseenter", new MouseEventArgs());
        Assert.Equal(0, _tiempo.Activos);
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromSeconds(30)));
        Assert.True(cut.Instance.Toast.IsVisible);

        await Elemento(cut).TriggerEventAsync("onmouseleave", new MouseEventArgs());
        Assert.Equal(1, _tiempo.Activos);
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromSeconds(5)));
        cut.WaitForAssertion(() => Assert.False(cut.Instance.Toast.IsVisible));
    }

    [Fact]
    public async Task Autohide_FocusInside_PausesUntilFocusAndPointerLeave()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible();

        await Elemento(cut).TriggerEventAsync("onfocusin", new FocusEventArgs());
        await Elemento(cut).TriggerEventAsync("onmouseenter", new MouseEventArgs());
        await Elemento(cut).TriggerEventAsync("onfocusout", new FocusEventArgs());
        Assert.Equal(0, _tiempo.Activos);

        await Elemento(cut).TriggerEventAsync("onmouseleave", new MouseEventArgs());
        Assert.Equal(1, _tiempo.Activos);
    }

    [Fact]
    public void AutoHide_Disabled_DoesNotListenToPointerOrFocus()
    {
        SuperposicionJs.Configurar(JSInterop);

        var cut = Visible(p => p.Add(c => c.AutoHide, false));

        Assert.Throws<MissingEventHandlerException>(() => Elemento(cut).TriggerEvent("onmouseenter", new MouseEventArgs()));
    }

    [Fact]
    public async Task DisposeAsync_WithTimer_StopsItWithoutHiding()
    {
        SuperposicionJs.Configurar(JSInterop);
        var cut = Visible();

        await cut.InvokeAsync(async () =>
        {
            await cut.Instance.Toast.DisposeAsync();
            await cut.Instance.Toast.DisposeAsync();
        });
        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromSeconds(10)));

        Assert.Equal(0, _tiempo.Activos);
        Assert.Empty(cut.Instance.Cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Static SSR and prerender
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_Visible_RendersToastWithoutCloseButtonOrTimer()
    {
        UsarStaticSsr();

        var cut = Visible(p => p.Add(c => c.Title, "Bootstrap"));

        Assert.Equal("toast fade show", Elemento(cut).GetAttribute("class"));
        Assert.Empty(cut.FindAll("button"));
        Assert.Equal(0, _tiempo.Creados);
        Assert.Throws<MissingEventHandlerException>(() => Elemento(cut).TriggerEvent("onmouseenter", new MouseEventArgs()));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_Visible_RendersSameWithoutTimerOrJs()
    {
        UsarPrerender();

        var cut = Render<ToastDePrueba>(p => p.Add(c => c.Visible, true).SetAssignedRenderMode(RenderMode.InteractiveAuto));

        Assert.Equal("toast fade show", Elemento(cut).GetAttribute("class"));
        Assert.NotNull(cut.Find("button.btn-close"));
        Assert.Equal(0, _tiempo.Creados);
        Assert.Empty(JSInterop.Invocations);
    }
}
