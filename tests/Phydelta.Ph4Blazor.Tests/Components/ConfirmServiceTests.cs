using System.Globalization;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

/// <summary>Tests for <see cref="ConfirmService"/> and <see cref="ConfirmDialog"/> (#72) with the <see cref="ModalHost"/>.</summary>
public class ConfirmServiceTests : Ph4BlazorTestContext
{
    private static readonly TimeSpan Espera = TimeSpan.FromSeconds(5);

    private SuperposicionJs? _js;
    private IRenderedComponent<ModalHost>? _cut;

    private ConfirmService Servicio => Services.GetRequiredService<ConfirmService>();

    private IRenderedComponent<ModalHost> Cut => _cut!;

    private IElement BotonConfirmar => Cut.Find("[id$='-confirm']");

    private IElement BotonCancelar => Cut.Find("[id$='-cancel']");

    private IRenderedComponent<ModalHost> Anfitrion()
    {
        _js = SuperposicionJs.Configurar(JSInterop);
        return _cut = Render<ModalHost>();
    }

    // Opens the dialog without waiting for its result and waits until it is visible.
    private Task<Task<bool>> AbrirAsync(ConfirmOptions opciones) =>
        AbrirConTokenAsync(opciones, Xunit.TestContext.Current.CancellationToken);

    private async Task<Task<bool>> AbrirConTokenAsync(ConfirmOptions opciones, CancellationToken token)
    {
        if (_cut is null)
        {
            Anfitrion();
        }
        Task<bool> tarea = null!;
        await Cut.InvokeAsync(() => { tarea = Servicio.ConfirmAsync(opciones, token); });
        Cut.WaitForElement(".modal.show");
        return tarea;
    }

    private static Task<bool> Resultado(Task<bool> tarea) =>
        tarea.WaitAsync(Espera, Xunit.TestContext.Current.CancellationToken);

    // Registration

    [Fact]
    public void AddPh4Blazor_RegistersScopedServiceOnce()
    {
        var services = new ServiceCollection();
        services.AddPh4Blazor();
        services.AddPh4Blazor();

        var registro = Assert.Single(services, d => d.ServiceType == typeof(ConfirmService));

        Assert.Equal(ServiceLifetime.Scoped, registro.Lifetime);
    }

    [Fact]
    public void Constructor_WithoutModalService_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ConfirmService(null!));
    }

    // No interactive host

    [Fact]
    public async Task ConfirmAsync_WithoutHost_ReturnsFalseImmediately()
    {
        Assert.False(Servicio.IsAvailable);

        var tarea = Servicio.ConfirmAsync("¿Seguro?", cancellationToken: Xunit.TestContext.Current.CancellationToken);

        Assert.True(tarea.IsCompleted);
        Assert.False(await tarea);
    }

    [Fact]
    public async Task ConfirmAsync_StaticSsr_ReturnsFalseAndRendersNothing()
    {
        UsarStaticSsr();
        var cut = Render<ModalHost>();

        var confirmado = await Servicio.ConfirmAsync(new ConfirmOptions { Message = "x" }, Xunit.TestContext.Current.CancellationToken);

        Assert.False(confirmado);
        Assert.False(Servicio.IsAvailable);
        Assert.Empty(cut.FindAll(".modal"));
    }

    [Fact]
    public async Task ConfirmAsync_Prerender_ReturnsFalse()
    {
        UsarPrerender();
        Render<ModalHost>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.False(await Servicio.ConfirmAsync("x", cancellationToken: Xunit.TestContext.Current.CancellationToken));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task ConfirmAsync_NullOptions_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Servicio.ConfirmAsync((ConfirmOptions)null!, Xunit.TestContext.Current.CancellationToken));
    }

    // Rendering

    [Fact]
    public async Task ConfirmAsync_Default_RendersLocalizedTitleMessageAndButtons()
    {
        Anfitrion();
        Assert.True(Servicio.IsAvailable);

        _ = await AbrirAsync(new ConfirmOptions { Message = "Se descartarán los cambios." });

        var modal = Cut.Find(".modal");
        Assert.Equal("¿Seguro que quieres continuar?", Cut.Find(".modal-title").TextContent);
        Assert.Equal("Se descartarán los cambios.", Cut.Find(".modal-body > div").TextContent.Trim());
        Assert.Equal("Cancelar", BotonCancelar.TextContent);
        Assert.Equal("Confirmar", BotonConfirmar.TextContent);
        Assert.Equal("btn btn-outline-secondary", BotonCancelar.GetAttribute("class"));
        Assert.Equal("btn btn-primary", BotonConfirmar.GetAttribute("class"));
        Assert.False(BotonConfirmar.HasAttribute("disabled"));
        Assert.Equal("modal-dialog modal-dialog-centered", Cut.Find(".modal-dialog").GetAttribute("class"));
        Assert.Empty(Cut.FindAll("input"));
        modal.ShouldHaveRole("dialog").ShouldHaveAria("modal", "true");
        modal.ShouldHaveAria("labelledby", Cut.Find(".modal-title").Id!);
        modal.ShouldHaveAria("describedby", Cut.Find(".modal-body > div").Id!);
        Cut.Find(".modal-header .btn-close").ShouldHaveAria("label", "Cerrar");
    }

    [Fact]
    public async Task ConfirmAsync_OwnTextsAndDanger_RendersThem()
    {
        _ = await AbrirAsync(new ConfirmOptions
        {
            Title = "Borrar la página",
            Message = "No se puede deshacer.",
            ConfirmText = "Borrar",
            CancelText = "Volver",
            CloseLabel = "Cerrar el diálogo",
            Color = Color.Danger,
            Size = ModalSize.Small,
            Centered = false,
        });

        Assert.Equal("Borrar la página", Cut.Find(".modal-title").TextContent);
        Assert.Equal("Borrar", BotonConfirmar.TextContent);
        Assert.Equal("Volver", BotonCancelar.TextContent);
        Assert.Equal("btn btn-danger", BotonConfirmar.GetAttribute("class"));
        Assert.Equal("modal-dialog modal-sm", Cut.Find(".modal-dialog").GetAttribute("class"));
        Cut.Find(".modal-header .btn-close").ShouldHaveAria("label", "Cerrar el diálogo");
    }

    [Fact]
    public async Task ConfirmAsync_WithMessageContent_RendersInPlaceOfText()
    {
        RenderFragment contenido = b =>
        {
            b.OpenElement(0, "p");
            b.AddAttribute(1, "class", "fragmento");
            b.AddContent(2, "¿Retirar ");
            b.OpenElement(3, "strong");
            b.AddContent(4, "fuentes/informe.pdf");
            b.CloseElement();
            b.AddContent(5, "?");
            b.CloseElement();
        };

        _ = await AbrirAsync(new ConfirmOptions { Message = "ignorado", MessageContent = contenido });

        Assert.Equal("fuentes/informe.pdf", Cut.Find(".modal-body .fragmento strong").TextContent);
        Assert.DoesNotContain("ignorado", Cut.Find(".modal-body").TextContent, StringComparison.Ordinal);
        Cut.Find(".modal").ShouldHaveAria("describedby", Cut.Find(".modal-body > div").Id!);
    }

    [Fact]
    public async Task ConfirmAsync_WithoutMessage_NoBlockOrAriaDescribedby()
    {
        _ = await AbrirAsync(new ConfirmOptions());

        Assert.Empty(Cut.FindAll(".modal-body > div"));
        Cut.Find(".modal").ShouldNotHaveAria("describedby");
    }

    [Fact]
    public async Task ConfirmAsync_ClassStyleAndAttributes_MergeWithModalOnes()
    {
        _ = await AbrirAsync(new ConfirmOptions
        {
            Message = "x",
            Class = "mi-confirmacion",
            Style = "--mi-variable: 1",
            AdditionalAttributes = new Dictionary<string, object> { ["data-prueba"] = "si", ["aria-describedby"] = "propio" },
        });

        var modal = Cut.Find(".modal");
        modal.ShouldHaveClasses("modal", "d-block", "fade", "show", "mi-confirmacion").ShouldHaveNoDuplicateClasses();
        Assert.Equal("--mi-variable: 1", modal.GetAttribute("style"));
        Assert.Equal("si", modal.GetAttribute("data-prueba"));
        modal.ShouldHaveAria("describedby", "propio");
    }

    [Fact]
    public async Task ConfirmAsync_StaticBackdrop_PassesItToLayer()
    {
        _ = await AbrirAsync(new ConfirmOptions { Backdrop = OverlayBackdrop.Static });

        Assert.Equal(true, _js!.OpcionesDeCapa()["backdrop"]);
        await Cut.InvokeAsync(() => _js.Callbacks().OnOverlayDismiss("outside"));
        Assert.Single(Cut.FindAll(".modal"));
    }

    // Result

    [Fact]
    public async Task Confirm_ReturnsTrueAndClosesDialog()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        BotonConfirmar.Click();

        Assert.True(await Resultado(tarea));
        Cut.WaitForAssertion(() => Assert.Empty(Cut.FindAll(".modal")));
    }

    [Fact]
    public async Task CancelButton_ReturnsFalse()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        BotonCancelar.Click();

        Assert.False(await Resultado(tarea));
        Cut.WaitForAssertion(() => Assert.Empty(Cut.FindAll(".modal")));
    }

    [Fact]
    public async Task Cross_ReturnsFalse()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        Cut.Find(".modal-header .btn-close").Click();

        Assert.False(await Resultado(tarea));
    }

    [Fact]
    public async Task Escape_ReturnsFalse()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x", RequireTypedText = "slug" });

        await Cut.InvokeAsync(() => _js!.Callbacks().OnOverlayDismiss("escape"));

        Assert.False(await Resultado(tarea));
        Cut.WaitForAssertion(() => Assert.Empty(Cut.FindAll(".modal")));
    }

    [Fact]
    public async Task ClickOnBackdrop_ReturnsFalse()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        await Cut.InvokeAsync(() => _js!.Callbacks().OnOverlayDismiss("outside"));

        Assert.False(await Resultado(tarea));
    }

    [Fact]
    public async Task CancelAllOfModalService_ReturnsFalse()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        await Cut.InvokeAsync(Services.GetRequiredService<ModalService>().CancelAll);

        Assert.False(await Resultado(tarea));
    }

    [Fact]
    public async Task CancellationToken_CancelsDialogAndReturnsFalse()
    {
        using var cancelacion = new CancellationTokenSource();
        var tarea = await AbrirConTokenAsync(new ConfirmOptions { Message = "x" }, cancelacion.Token);

        await Cut.InvokeAsync(cancelacion.Cancel);

        Assert.False(await Resultado(tarea));
        Cut.WaitForAssertion(() => Assert.Empty(Cut.FindAll(".modal")));
    }

    [Fact]
    public async Task CancellationToken_AlreadyCancelled_OpensNothing()
    {
        var cut = Anfitrion();

        var confirmado = await Servicio.ConfirmAsync(new ConfirmOptions(), new CancellationToken(canceled: true));

        Assert.False(confirmado);
        Assert.Empty(cut.FindAll(".modal"));
    }

    [Fact]
    public async Task DisposeOfHost_WithDialogOpen_ReturnsFalse()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        await DisposeComponentsAsync();

        Assert.False(await Resultado(tarea));
    }

    [Fact]
    public async Task ConfirmAsync_WithMessageAndTitle_UsesDefaultOptions()
    {
        Anfitrion();
        Task<bool> tarea = null!;
        await Cut.InvokeAsync(() => { tarea = Servicio.ConfirmAsync("¿Descartar?", "Cambios sin guardar", Xunit.TestContext.Current.CancellationToken); });
        Cut.WaitForElement(".modal.show");

        Assert.Equal("Cambios sin guardar", Cut.Find(".modal-title").TextContent);
        Assert.Equal("¿Descartar?", Cut.Find(".modal-body > div").TextContent.Trim());
        BotonConfirmar.Click();
        Assert.True(await Resultado(tarea));
    }

    // Typed confirmation

    [Fact]
    public async Task RequireTypedText_RendersFieldWithLabelAndDisablesConfirm()
    {
        _ = await AbrirAsync(new ConfirmOptions
        {
            Message = "x",
            Color = Color.Danger,
            RequireTypedText = "mi-pagina",
            TypedTextPlaceholder = "slug",
        });

        var campo = Cut.Find(".modal-body input");
        var etiqueta = Cut.Find(".modal-body label");
        Assert.Equal("FORM", etiqueta.ParentElement!.TagName);
        Assert.Equal("mt-3", etiqueta.ParentElement.GetAttribute("class"));
        Assert.Equal("form-label", etiqueta.GetAttribute("class"));
        Assert.Equal("form-control", campo.GetAttribute("class"));
        Assert.Equal(campo.Id, etiqueta.GetAttribute("for"));
        Assert.Equal("Escribe mi-pagina para confirmar.", etiqueta.TextContent);
        Assert.Equal("mi-pagina", etiqueta.QuerySelector("strong")!.TextContent);
        Assert.Equal("text", campo.GetAttribute("type"));
        Assert.Equal("off", campo.GetAttribute("autocomplete"));
        Assert.Equal("false", campo.GetAttribute("spellcheck"));
        Assert.Equal("slug", campo.GetAttribute("placeholder"));
        Assert.True(BotonConfirmar.HasAttribute("disabled"));
    }

    [Fact]
    public async Task RequireTypedText_OwnLabel_ReplacesPlaceholder()
    {
        _ = await AbrirAsync(new ConfirmOptions { RequireTypedText = "docs/a.md", TypedTextLabel = "Ruta ({0}):" });

        var etiqueta = Cut.Find(".modal-body label");
        Assert.Equal("Ruta (docs/a.md):", etiqueta.TextContent);
        Assert.Equal("docs/a.md", etiqueta.QuerySelector("strong")!.TextContent);
    }

    [Fact]
    public async Task RequireTypedText_LabelWithoutPlaceholder_DoesNotRenderText()
    {
        _ = await AbrirAsync(new ConfirmOptions { RequireTypedText = "x", TypedTextLabel = "Escribe el nombre" });

        var etiqueta = Cut.Find(".modal-body label");
        Assert.Equal("Escribe el nombre", etiqueta.TextContent);
        Assert.Null(etiqueta.QuerySelector("strong"));
    }

    [Fact]
    public async Task RequireTypedText_Exact_EnablesOnlyWithSameText()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { RequireTypedText = "Mi-Pagina" });

        Cut.Find("input").Input("mi-pagina");
        Assert.True(BotonConfirmar.HasAttribute("disabled"));
        Cut.Find("input").Input("Mi-Pagina ");
        Assert.True(BotonConfirmar.HasAttribute("disabled"));
        Cut.Find("input").Input("Mi-Pagina");
        Assert.False(BotonConfirmar.HasAttribute("disabled"));

        BotonConfirmar.Click();

        Assert.True(await Resultado(tarea));
    }

    [Fact]
    public async Task RequireTypedText_CaseInsensitive_EnablesWithOtherCapitalization()
    {
        var tarea = await AbrirAsync(new ConfirmOptions
        {
            RequireTypedText = "Fuentes/Informe.PDF",
            TypedTextComparison = StringComparison.OrdinalIgnoreCase,
        });

        Cut.Find("input").Input("fuentes/informe.pdf");

        Assert.False(BotonConfirmar.HasAttribute("disabled"));
        BotonConfirmar.Click();
        Assert.True(await Resultado(tarea));
    }

    [Fact]
    public async Task RequireTypedText_ClearingText_DisablesAgain()
    {
        _ = await AbrirAsync(new ConfirmOptions { RequireTypedText = "abc" });

        Cut.Find("input").Input("abc");
        Cut.Find("input").Input("ab");

        Assert.True(BotonConfirmar.HasAttribute("disabled"));
    }

    [Fact]
    public async Task RequireTypedText_EnterSubmitsWithSameText_Confirms()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { RequireTypedText = "abc" });

        Cut.Find("input").Input("abc");
        Cut.Find("form").Submit();

        Assert.True(await Resultado(tarea));
    }

    [Fact]
    public async Task RequireTypedText_EnterSubmitsWithoutMatch_DoesNotClose()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { RequireTypedText = "abc" });

        Cut.Find("input").Input("ab");
        Cut.Find("form").Submit();

        Assert.False(tarea.IsCompleted);
        Assert.Single(Cut.FindAll(".modal.show"));
    }

    [Fact]
    public async Task RequireTypedText_Empty_RequestsNothing()
    {
        _ = await AbrirAsync(new ConfirmOptions { RequireTypedText = "" });

        Assert.Empty(Cut.FindAll("input"));
        Assert.False(BotonConfirmar.HasAttribute("disabled"));
    }

    // Focus

    [Fact]
    public async Task Focus_WithoutTypedConfirmation_OnCancelButton()
    {
        _ = await AbrirAsync(new ConfirmOptions { Message = "x" });

        Assert.True(BotonCancelar.HasAttribute("autofocus"));
        Assert.False(BotonConfirmar.HasAttribute("autofocus"));
        Assert.Equal("autofocus", _js!.OpcionesDeFoco()["initialFocus"]);
        Assert.Equal(true, _js.OpcionesDeFoco()["restoreFocus"]);
    }

    [Fact]
    public async Task Focus_WithTypedConfirmation_OnField()
    {
        _ = await AbrirAsync(new ConfirmOptions { Message = "x", RequireTypedText = "slug" });

        Assert.True(Cut.Find("input").HasAttribute("autofocus"));
        Assert.False(BotonCancelar.HasAttribute("autofocus"));
        Assert.Single(Cut.FindAll("[autofocus]"));
    }

    [Fact]
    public async Task Close_ReleasesFocusTrapAndLayer()
    {
        var tarea = await AbrirAsync(new ConfirmOptions { Message = "x" });

        BotonCancelar.Click();
        await Resultado(tarea);

        Cut.WaitForAssertion(() => Assert.Equal(1, SuperposicionJs.Liberaciones(_js!.Foco)));
        Assert.Equal(1, SuperposicionJs.Liberaciones(_js!.Capa));
        Assert.Equal(1, SuperposicionJs.Liberaciones(_js.Scroll));
    }

    // Localization

    [Theory]
    [InlineData("en", "Are you sure you want to continue?", "Cancel", "Confirm", "Type slug to confirm.", "Close")]
    [InlineData("es", "¿Seguro que quieres continuar?", "Cancelar", "Confirmar", "Escribe slug para confirmar.", "Cerrar")]
    public async Task Culture_OfOptions_TranslatesDialogTexts(
        string cultura, string titulo, string cancelar, string confirmar, string etiqueta, string cerrar)
    {
        _ = await AbrirAsync(new ConfirmOptions { RequireTypedText = "slug", Culture = CultureInfo.GetCultureInfo(cultura) });

        Assert.Equal(titulo, Cut.Find(".modal-title").TextContent);
        Assert.Equal(cancelar, BotonCancelar.TextContent);
        Assert.Equal(confirmar, BotonConfirmar.TextContent);
        Assert.Equal(etiqueta, Cut.Find("label").TextContent);
        Cut.Find(".modal-header .btn-close").ShouldHaveAria("label", cerrar);
    }

    // ModalOptions (Style and AdditionalAttributes, added for the dialog)

    [Fact]
    public async Task ModalService_StyleAndAttributesOfOptions_ReachModal()
    {
        var cut = Anfitrion();
        var modales = Services.GetRequiredService<ModalService>();

        await cut.InvokeAsync(() => modales.Show<ContenidoDeModal>(
            new Dictionary<string, object?> { [nameof(ContenidoDeModal.Texto)] = "x" },
            new ModalOptions { Style = "--x: 1", AdditionalAttributes = new Dictionary<string, object> { ["data-x"] = "1" } }));

        cut.WaitForAssertion(() => Assert.Equal("--x: 1", cut.Find(".modal").GetAttribute("style")));
        Assert.Equal("1", cut.Find(".modal").GetAttribute("data-x"));
        Assert.Equal(1, _js!.Llamadas(OverlayJsModule.LayerFunction));
    }
}
