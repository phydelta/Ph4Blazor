using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

/// <summary>Tests for <see cref="ToastService"/> with its <see cref="ToastHost"/> and for <see cref="ToastContainer"/>.</summary>
public class ToastServiceTests : Ph4BlazorTestContext
{
    private readonly TiempoDePrueba _tiempo = new();

    public ToastServiceTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private ToastService Servicio => Services.GetRequiredService<ToastService>();

    private IRenderedComponent<ToastHost> Anfitrion(Action<ComponentParameterCollectionBuilder<ToastHost>>? parametros = null)
    {
        SuperposicionJs.Configurar(JSInterop);
        return Render<ToastHost>(parametros);
    }

    private static TimeSpan Espera => TimeSpan.FromSeconds(5);

    [Fact]
    public void AddPh4Blazor_RegistersScopedService()
    {
        var services = new ServiceCollection();
        services.AddPh4Blazor();

        Assert.Equal(ServiceLifetime.Scoped, services.Single(d => d.ServiceType == typeof(ToastService)).Lifetime);
    }

    [Fact]
    public void Show_WithoutHost_DoesNothingAndReturnsClosed()
    {
        var referencia = Servicio.Show("Hola");

        Assert.False(Servicio.IsAvailable);
        Assert.True(referencia.Closed.IsCompleted);
        Assert.Empty(Servicio.Toasts);
    }

    [Fact]
    public void Host_StaticSsr_DoesNotRegisterAndRendersEmptyContainer()
    {
        UsarStaticSsr();

        var cut = Render<ToastHost>();
        Servicio.Show("Hola");

        Assert.False(Servicio.IsAvailable);
        Assert.Equal("toast-container position-fixed bottom-0 end-0 p-3", cut.Find("div").GetAttribute("class"));
        Assert.Empty(cut.FindAll(".toast"));
    }

    [Fact]
    public void Host_Prerender_DoesNotRegister()
    {
        UsarPrerender();

        Render<ToastHost>(p => p.SetAssignedRenderMode(RenderMode.InteractiveWebAssembly));

        Assert.False(Servicio.IsAvailable);
    }

    [Fact]
    public void Host_Position_AppliesClassesToContainer()
    {
        var cut = Anfitrion(p => p.Add(c => c.Position, ToastPosition.TopCenter).Add(c => c.Fixed, false).Add(c => c.Class, "mi-pila"));

        Assert.Equal("toast-container position-absolute top-0 start-50 translate-middle-x p-3 mi-pila",
            cut.Find(".toast-container").GetAttribute("class"));
    }

    [Fact]
    public async Task Show_WithText_RendersWithOptionsAndAutoCloses()
    {
        var cut = Anfitrion();

        var referencia = await cut.InvokeAsync(() => Servicio.Show("Guardado.",
            new ToastOptions { Title = "Ph4Blazor", Subtitle = "ahora", Delay = TimeSpan.FromMilliseconds(2000), Assertive = true, Class = "mi-toast" }));

        cut.WaitForAssertion(() => Assert.Equal("toast fade show mi-toast", cut.Find(".toast").GetAttribute("class")));
        cut.Find(".toast").ShouldHaveRole("alert");
        Assert.Equal("Ph4Blazor", cut.Find(".toast-header strong").TextContent);
        Assert.Equal("Guardado.", cut.Find(".toast-body").TextContent.Trim());
        Assert.False(referencia.Closed.IsCompleted);

        await cut.InvokeAsync(() => _tiempo.Avanzar(TimeSpan.FromMilliseconds(2000)));

        await referencia.Closed.WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);
        Assert.True(referencia.IsClosing);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".toast")));
        Assert.Empty(Servicio.Toasts);
    }

    [Fact]
    public async Task Show_SeveralNotifications_StacksThemInOrder()
    {
        var cut = Anfitrion();

        await cut.InvokeAsync(() =>
        {
            Servicio.Show("uno");
            Servicio.Show("dos", new ToastOptions { Color = Color.Success });
        });

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".toast").Count));
        var toasts = cut.FindAll(".toast");
        Assert.Equal("uno", toasts[0].TextContent.Trim());
        toasts[1].ShouldHaveClasses("text-bg-success", "border-0");
    }

    [Fact]
    public async Task Close_FromReference_HidesAndRemovesIt()
    {
        var cut = Anfitrion();
        var referencia = await cut.InvokeAsync(() => Servicio.Show("Hola", new ToastOptions { AutoHide = false }));
        cut.WaitForElement(".toast");

        await cut.InvokeAsync(referencia.Close);

        await referencia.Closed.WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".toast")));
    }

    [Fact]
    public async Task CloseButton_Click_ClosesIt()
    {
        var cut = Anfitrion();
        var referencia = await cut.InvokeAsync(() => Servicio.Show("Hola", new ToastOptions { AutoHide = false }));

        cut.WaitForElement(".toast button.btn-close").Click();

        await referencia.Closed.WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);
        Assert.True(referencia.IsClosing);
        Assert.Empty(Servicio.Toasts);
    }

    [Fact]
    public async Task Show_WithFragmentAndComponent_RendersThem()
    {
        var cut = Anfitrion();
        RenderFragment fragmento = b => b.AddMarkupContent(0, "<b class=\"fragmento\">Fragmento</b>");

        var componente = await cut.InvokeAsync(() =>
        {
            Servicio.Show(fragmento, new ToastOptions { AutoHide = false });
            return Servicio.Show<ContenidoDeToast>(new Dictionary<string, object?> { [nameof(ContenidoDeToast.Texto)] = "Propio" },
                new ToastOptions { AutoHide = false, Dismissible = false });
        });

        cut.WaitForElement(".fragmento");
        Assert.Equal("Propio", cut.Find(".texto").TextContent);
        cut.Find("#cerrar-propio").Click();
        await componente.Closed.WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);
        Assert.Single(Servicio.Toasts);
    }

    [Fact]
    public async Task CloseAll_WithSeveral_ClosesAll()
    {
        var cut = Anfitrion();
        var referencias = await cut.InvokeAsync(() => new[]
        {
            Servicio.Show("uno", new ToastOptions { AutoHide = false }),
            Servicio.Show("dos", new ToastOptions { AutoHide = false }),
        });
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".toast").Count));

        await cut.InvokeAsync(Servicio.CloseAll);

        await Task.WhenAll(referencias.Select(r => r.Closed)).WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".toast")));
    }

    [Fact]
    public async Task Close_BeforeRendering_RemovesWithoutAnimation()
    {
        var cut = Anfitrion();

        var referencia = await cut.InvokeAsync(() =>
        {
            var toast = Servicio.Show("Hola");
            toast.Close();
            toast.Close();
            return toast;
        });

        await referencia.Closed.WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);
        Assert.Empty(Servicio.Toasts);
    }

    [Fact]
    public async Task DisposeOfHost_WithNotifications_ReturnsThemClosed()
    {
        var cut = Anfitrion();
        var referencia = await cut.InvokeAsync(() => Servicio.Show("Hola", new ToastOptions { AutoHide = false }));
        cut.WaitForElement(".toast");

        await DisposeComponentsAsync();

        Assert.True(referencia.Closed.IsCompleted);
        Assert.False(Servicio.IsAvailable);
        Assert.Empty(Servicio.Toasts);
    }

    [Theory]
    [InlineData(null, true, "toast-container")]
    [InlineData(ToastPosition.MiddleCenter, true, "toast-container position-fixed top-50 start-50 translate-middle p-3")]
    [InlineData(ToastPosition.BottomStart, false, "toast-container position-absolute bottom-0 start-0 p-3")]
    public void ToastContainer_Position_AppliesClasses(ToastPosition? posicion, bool fijo, string esperado)
    {
        var cut = Render<ToastContainer>(p => p.Add(c => c.Position, posicion).Add(c => c.Fixed, fijo).AddChildContent("<i>x</i>"));

        Assert.Equal(esperado, cut.Find("div").GetAttribute("class"));
        Assert.NotNull(cut.Find("div > i"));
    }
}
