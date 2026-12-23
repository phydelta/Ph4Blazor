using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Phydelta.Ph4Blazor.Tests.Components;

/// <summary>Tests for <see cref="ModalService"/> with its <see cref="ModalHost"/>.</summary>
public class ModalServiceTests : Ph4BlazorTestContext
{
    private SuperposicionJs? _js;

    private ModalService Servicio => Services.GetRequiredService<ModalService>();

    private IRenderedComponent<ModalHost> Anfitrion()
    {
        _js = SuperposicionJs.Configurar(JSInterop);
        return Render<ModalHost>();
    }

    private static Dictionary<string, object?> Texto(string texto) => new() { [nameof(ContenidoDeModal.Texto)] = texto };

    [Fact]
    public void AddPh4Blazor_RegistersScopedServiceAndDoesNotReplaceIt()
    {
        var services = new ServiceCollection();
        services.AddScoped<ModalService>();
        services.AddPh4Blazor();

        var registros = services.Where(d => d.ServiceType == typeof(ModalService)).ToArray();

        Assert.Single(registros);
        Assert.Equal(ServiceLifetime.Scoped, registros[0].Lifetime);
        Assert.Contains(services, d => d.ServiceType == typeof(TimeProvider));
    }

    [Fact]
    public async Task ShowAsync_WithoutHost_ReturnsCancelledImmediately()
    {
        Assert.False(Servicio.IsAvailable);

        var resultado = await Servicio.ShowAsync<ContenidoDeModal>(Texto("x"));

        Assert.True(resultado.Cancelled);
        Assert.Null(resultado.Data);
    }

    [Fact]
    public async Task Host_Interactive_IsAvailableUntilReleased()
    {
        _ = Anfitrion();
        Assert.True(Servicio.IsAvailable);

        await DisposeComponentsAsync();

        Assert.False(Servicio.IsAvailable);
    }

    [Fact]
    public void Host_StaticSsr_DoesNotRegisterOrRenderAnything()
    {
        UsarStaticSsr();
        var cut = Render<ModalHost>();

        var referencia = Servicio.Show<ContenidoDeModal>(Texto("x"));

        Assert.False(Servicio.IsAvailable);
        Assert.True(referencia.Result.IsCompleted);
        Assert.Empty(cut.FindAll(".modal"));
    }

    [Fact]
    public void Host_Prerender_DoesNotRegister()
    {
        UsarPrerender();

        Render<ModalHost>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.False(Servicio.IsAvailable);
    }

    [Fact]
    public async Task Show_WithComponent_RendersItWithItsParametersTitleAndOptions()
    {
        var cut = Anfitrion();

        await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("informe.pdf"),
            new ModalOptions { Title = "Borrar", Size = ModalSize.Small, Centered = true, Class = "mi-modal" }));

        cut.WaitForAssertion(() => Assert.Equal("modal d-block fade show mi-modal", cut.Find(".modal").GetAttribute("class")));
        Assert.Equal("modal-dialog modal-sm modal-dialog-centered", cut.Find(".modal-dialog").GetAttribute("class"));
        Assert.Equal("Borrar", cut.Find(".modal-title").TextContent);
        Assert.Equal("informe.pdf", cut.Find(".texto").TextContent);
        cut.Find(".modal").ShouldHaveAria("labelledby", cut.Find(".modal-title").Id!);
        Assert.Equal(1, _js!.Llamadas(Phydelta.Ph4Blazor.Interop.OverlayJsModule.ReflowFunction));
    }

    [Fact]
    public async Task Close_FromComponent_ReturnsResultOnHide()
    {
        var cut = Anfitrion();
        var pendiente = (await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("informe.pdf")))).Result;
        cut.WaitForElement("#aceptar");

        cut.Find("#aceptar").Click();

        var resultado = await pendiente.WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken);
        Assert.False(resultado.Cancelled);
        Assert.Equal("informe.pdf", resultado.GetData<string>());
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal")));
        Assert.Empty(Servicio.Modals);
    }

    [Fact]
    public async Task Cancel_FromComponent_ReturnsCancelled()
    {
        var cut = Anfitrion();
        var pendiente = (await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("x")))).Result;
        cut.WaitForElement("#cancelar");

        cut.Find("#cancelar").Click();

        Assert.True((await pendiente.WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken)).Cancelled);
    }

    [Fact]
    public async Task Escape_OnServiceModal_ReturnsCancelled()
    {
        var cut = Anfitrion();
        var pendiente = (await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("x")))).Result;
        cut.WaitForElement(".modal.show");

        await cut.InvokeAsync(() => _js!.Callbacks().OnOverlayDismiss("escape"));

        Assert.True((await pendiente.WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken)).Cancelled);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal")));
    }

    [Fact]
    public async Task Show_WithFragment_RendersItWithReference()
    {
        var cut = Anfitrion();
        RenderFragment<ModalReference> contenido = modal => b =>
        {
            b.OpenElement(0, "button");
            b.AddAttribute(1, "id", "fragmento");
            b.AddAttribute(2, "onclick", EventCallback.Factory.Create(this, () => modal.Close(ModalResult.Ok(42))));
            b.CloseElement();
        };

        var referencia = await cut.InvokeAsync(() => Servicio.Show(contenido));
        cut.WaitForElement("#fragmento").Click();

        var resultado = await referencia.Result.WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken);
        Assert.Equal(42, resultado.GetData<int>());
        Assert.True(referencia.IsClosing);
    }

    [Fact]
    public async Task Show_TwoModals_StacksThemAndCancelAllClosesThem()
    {
        var cut = Anfitrion();
        var primero = await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("uno")));
        var segundo = await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("dos")));
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".modal.show").Count));
        cut.FindAll(".modal")[1].ShouldHaveClasses("modal", "d-block", "p4b-modal-level-1");
        Assert.Null(cut.FindAll(".modal")[1].GetAttribute("style"));

        await cut.InvokeAsync(Servicio.CancelAll);

        var resultados = await Task.WhenAll(primero.Result, segundo.Result).WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken);
        Assert.All(resultados, r => Assert.True(r.Cancelled));
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal")));
    }

    [Fact]
    public async Task Close_BeforeRendering_RemovesWithoutAnimation()
    {
        var cut = Anfitrion();

        var referencia = await cut.InvokeAsync(() =>
        {
            var modal = Servicio.Show<ContenidoDeModal>(Texto("x"));
            modal.Close(ModalResult.Ok("pronto"));
            modal.Cancel();
            return modal;
        });

        var resultado = await referencia.Result.WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken);
        Assert.Equal("pronto", resultado.GetData<string>());
        cut.WaitForAssertion(() => Assert.Empty(Servicio.Modals));
    }

    [Fact]
    public async Task DisposeOfHost_WithOpenModals_CancelsThem()
    {
        var cut = Anfitrion();
        var referencia = await cut.InvokeAsync(() => Servicio.Show<ContenidoDeModal>(Texto("x")));
        cut.WaitForElement(".modal");

        await DisposeComponentsAsync();

        Assert.True(referencia.Result.IsCompleted);
        Assert.True((await referencia.Result).Cancelled);
        Assert.Empty(Servicio.Modals);
    }

    [Fact]
    public void ModalResult_Factories_ReturnValues()
    {
        Assert.False(ModalResult.Ok().Cancelled);
        Assert.Null(ModalResult.Ok().Data);
        Assert.Equal("a", ModalResult.Ok("a").GetData<string>());
        Assert.True(ModalResult.Cancel().Cancelled);
        Assert.Equal(0, ModalResult.Cancel().GetData<int>());
    }

    [Fact]
    public void Services_TryAdd_AllowsReplacingServiceBefore()
    {
        var services = new ServiceCollection();
        var propio = new ModalService();
        services.TryAddScoped(_ => propio);

        services.AddPh4Blazor();
        using var proveedor = services.BuildServiceProvider();
        using var ambito = proveedor.CreateScope();

        Assert.Same(propio, ambito.ServiceProvider.GetRequiredService<ModalService>());
    }
}
