using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

// Confirmation dialog (#72): ConfirmService over the demo's ModalHost.
public sealed partial class OverlaysE2ETests
{
    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task Confirmation_Typed_EnablesWithTextAndConfirmsWithEnter(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/confirmacion?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var resultado = pagina.Locator("#resultado-confirmacion strong");

        await pagina.Locator("#confirmar-exacta").ClickAsync();
        var modal = pagina.Locator(".modal.show");
        var campo = modal.Locator("input");
        var confirmar = modal.Locator("[id$='-confirm']");
        await Assertions.Expect(modal.Locator(".modal-title")).ToHaveTextAsync("Borrar la página");
        await Assertions.Expect(campo).ToBeFocusedAsync();
        await Assertions.Expect(confirmar).ToBeDisabledAsync();

        await campo.FillAsync("Guia-de-estilo");
        await Assertions.Expect(confirmar).ToBeDisabledAsync();
        await campo.FillAsync("guia-de-estilo");
        await Assertions.Expect(confirmar).ToBeEnabledAsync();
        await campo.PressAsync("Enter");

        await Assertions.Expect(resultado).ToHaveTextAsync("Borrar la página: confirmado");
        await Assertions.Expect(pagina.Locator(".modal")).ToHaveCountAsync(0);
        // Enter does not reach the button that recovers the focus (it does not reopen the dialog).
        await Assertions.Expect(pagina.Locator("#confirmar-exacta")).ToBeFocusedAsync();
        sesion.SinErroresDeConsola();
    }

    [Theory]
    [InlineData("modo=server")]
    [InlineData("modo=wasm&prerender=false")]
    public async Task Confirmation_Simple_FocusOnCancelAndEscapeReturnsFalse(string query)
    {
        await using var sesion = await AbrirAsync($"componentes/confirmacion?{query}");
        await EsperarInteractivoAsync(sesion.Pagina);
        var pagina = sesion.Pagina;
        var boton = pagina.Locator("#confirmar-simple");

        await boton.ClickAsync();
        var modal = pagina.Locator(".modal.show");
        await Assertions.Expect(modal.Locator("[id$='-cancel']")).ToBeFocusedAsync();
        await pagina.Keyboard.PressAsync("Escape");

        await Assertions.Expect(pagina.Locator("#resultado-confirmacion strong")).ToHaveTextAsync("Descartar: cancelado");
        await Assertions.Expect(pagina.Locator(".modal")).ToHaveCountAsync(0);
        await Assertions.Expect(boton).ToBeFocusedAsync();

        // Confirm button: true.
        await boton.ClickAsync();
        await pagina.Locator(".modal.show [id$='-confirm']").ClickAsync();
        await Assertions.Expect(pagina.Locator("#resultado-confirmacion strong")).ToHaveTextAsync("Descartar: confirmado");
        sesion.SinErroresDeConsola();
    }

    [Fact]
    public async Task Confirmation_StaticSsr_ButtonsDisabled()
    {
        await using var sesion = await AbrirAsync("componentes/confirmacion?modo=ssr");
        var pagina = sesion.Pagina;
        await Assertions.Expect(pagina.Locator("#p4b-demo-render")).ToHaveAttributeAsync("data-renderer", "Static");

        await Assertions.Expect(pagina.Locator("#confirmar-simple")).ToBeDisabledAsync();
        await Assertions.Expect(pagina.Locator("#confirmar-exacta")).ToBeDisabledAsync();
        await Assertions.Expect(pagina.Locator(".modal")).ToHaveCountAsync(0);
        sesion.SinErroresDeConsola();
    }
}
