using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class LinkPreviewTests : Ph4BlazorTestContext
{
    private const string Html =
        """<p>Ver <a href="paginas/tareas" data-p4b-preview="tareas">Tareas</a> y <a href="https://example.com">fuera</a>.</p>""";

    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _handle = default!;
    private readonly List<(string Valor, CancellationToken Token)> _peticiones = [];

    // LinkPreview module: create (object with show/hide/update/dispose).
    private void ConfigurarJs(bool vigente = true)
    {
        _modulo = JSInterop.SetupModule(LinkPreview.ModulePath);
        _handle = _modulo.SetupModule(LinkPreview.CreateFunction, _ => true);
        _handle.Setup<bool>(LinkPreview.ShowFunction, _ => true).SetResult(vigente);
        _handle.SetupVoid(LinkPreview.HideFunction, _ => true).SetVoidResult();
        _handle.SetupVoid(LinkPreview.UpdateFunction, _ => true).SetVoidResult();
        _handle.SetupVoid(LinkPreview.DisposeFunction).SetVoidResult();
    }

    private static RenderFragment Fragmento(string html) => b => b.AddMarkupContent(0, html);

    // Provider that returns the content right away: "Vista de {valor}", or null for "nula".
    private Task<RenderFragment?> Inmediato(string valor, CancellationToken token)
    {
        _peticiones.Add((valor, token));
        return Task.FromResult(valor == "nula" ? null : Fragmento($"<strong>Vista de {valor}</strong>"));
    }

    private IRenderedComponent<LinkPreview> Renderizar(
        Action<ComponentParameterCollectionBuilder<LinkPreview>>? parametros = null,
        Func<string, CancellationToken, Task<RenderFragment?>>? proveedor = null,
        bool vigente = true)
    {
        ConfigurarJs(vigente);
        return Render<LinkPreview>(p =>
        {
            p.Add(c => c.ContentProvider, proveedor ?? Inmediato);
            p.AddChildContent<Prose>(prose => prose.Add(x => x.Html, Html));
            parametros?.Invoke(p);
        });
    }

    private static Task Pedir(IRenderedComponent<LinkPreview> cut, string valor, int secuencia) =>
        cut.InvokeAsync(() => cut.Instance.OnLinkPreviewRequested(valor, secuencia));

    private static Task Cerrar(IRenderedComponent<LinkPreview> cut, int secuencia) =>
        cut.InvokeAsync(() => cut.Instance.OnLinkPreviewClosed(secuencia));

    private static IElement Panel(IRenderedComponent<LinkPreview> cut) => cut.Find("[data-p4b-link-preview-panel]");

    private static bool HayPanel(IRenderedComponent<LinkPreview> cut) => cut.FindAll("[data-p4b-link-preview-panel]").Count > 0;

    private IReadOnlyDictionary<string, object?> OpcionesDeCreate() =>
        Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(_modulo.Invocations[LinkPreview.CreateFunction][0].Arguments[2]);

    // -----------------------------------------------------------------------------------------------------
    // Rendering and parameters
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersContainerWithContentAndNoPanel()
    {
        var cut = Renderizar();

        var contenedor = cut.Find(".p4b-link-preview-host");
        Assert.Equal("p4b-link-preview-host", contenedor.GetAttribute("class"));
        Assert.NotNull(contenedor.QuerySelector(".p4b-prose a[data-p4b-preview=tareas]"));
        Assert.False(HayPanel(cut));
        Assert.False(cut.Instance.IsOpen);
    }

    [Fact]
    public void Render_WithIdClassStyleAndAttributes_GoToContainer()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Id, "notas")
            .Add(c => c.Class, "border p4b-link-preview-host")
            .Add(c => c.Style, "max-height: 10rem")
            .AddUnmatched("data-prueba", "1"));

        var contenedor = cut.Find("#notas");
        contenedor.ShouldHaveClasses("p4b-link-preview-host", "border");
        contenedor.ShouldHaveNoDuplicateClasses();
        Assert.Equal("max-height: 10rem", contenedor.GetAttribute("style"));
        Assert.Equal("1", contenedor.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_Interactive_CreatesModuleWithContainerAndDefaultOptions()
    {
        Renderizar();

        var invocacion = _modulo.Invocations[LinkPreview.CreateFunction][0];
        Assert.IsType<ElementReference>(invocacion.Arguments[0]);
        Assert.IsType<DotNetObjectReference<LinkPreview.JsCallbacks>>(invocacion.Arguments[1]);
        var opciones = OpcionesDeCreate();
        Assert.Equal("a[data-p4b-preview]", opciones["selector"]);
        Assert.Equal("data-p4b-preview", opciones["attribute"]);
        Assert.Equal(400, opciones["openDelay"]);
        Assert.Equal(200, opciones["closeDelay"]);
        Assert.Equal(false, opciones["disabled"]);
        Assert.Null(opciones["tapSelector"]);
        Assert.Equal(false, opciones["interactive"]);
        var posicion = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(opciones["position"]);
        Assert.Equal("bottom", posicion["side"]);
        Assert.Equal("fixed", posicion["strategy"]);
        Assert.Equal(8d, posicion["offset"]);
        Assert.Equal(true, posicion["awaitFirst"]);
    }

    [Fact]
    public void Render_WithSelectorAttributeDelaysAndSide_PassesThemToModule()
    {
        Renderizar(p => p
            .Add(c => c.Selector, "a.wikilink")
            .Add(c => c.ValueAttribute, "data-target")
            .Add(c => c.OpenDelay, TimeSpan.FromMilliseconds(100))
            .Add(c => c.CloseDelay, TimeSpan.FromMilliseconds(-5))
            .Add(c => c.Placement, Placement.End)
            .Add(c => c.Offset, 4));

        var opciones = OpcionesDeCreate();
        Assert.Equal("a.wikilink", opciones["selector"]);
        Assert.Equal("data-target", opciones["attribute"]);
        Assert.Equal(100, opciones["openDelay"]);
        Assert.Equal(0, opciones["closeDelay"]);
        var posicion = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(opciones["position"]);
        Assert.Equal("end", posicion["side"]);
        Assert.Equal(4d, posicion["offset"]);
    }

    [Fact]
    public void Parameters_SelectorChanges_UpdatesModuleOptions()
    {
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.Selector, "a.interno"));

        var opciones = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(
            _handle.Invocations[LinkPreview.UpdateFunction][^1].Arguments[0]);
        Assert.Equal("a.interno", opciones["selector"]);
    }

    [Fact]
    public void Parameters_NoChanges_DoesNotUpdateModule()
    {
        var cut = Renderizar();

        cut.Render(p => p.Add(c => c.Selector, LinkPreview.DefaultSelector));

        Assert.Empty(_handle.Invocations[LinkPreview.UpdateFunction]);
    }

    // -----------------------------------------------------------------------------------------------------
    // Content request and panel
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Request_WithContent_RendersPositionedAccessiblePanel()
    {
        var cut = Renderizar(p => p.Add(c => c.PanelClass, "shadow-lg"));

        await Pedir(cut, "tareas", 1);

        var (valor, _) = Assert.Single(_peticiones);
        Assert.Equal("tareas", valor);
        var panel = Panel(cut);
        panel.ShouldHaveRole("tooltip");
        Assert.False(panel.HasAttribute("aria-label"));
        Assert.False(panel.HasAttribute("tabindex"));
        Assert.StartsWith("p4b-link-preview-", panel.Id, StringComparison.Ordinal);
        Assert.Equal("Vista de tareas", panel.QuerySelector(".popover-body strong")?.TextContent);
        Assert.Null(panel.GetAttribute("aria-busy"));
        var mostrar = Assert.Single(_handle.Invocations[LinkPreview.ShowFunction]);
        Assert.Equal(1, mostrar.Arguments[0]);
        Assert.IsType<ElementReference>(mostrar.Arguments[1]);
        cut.WaitForAssertion(() =>
            Panel(cut).ShouldHaveClasses("p4b-link-preview", "popover", "p4b-floating", "fade", "show", "shadow-lg"));
        Assert.True(cut.Instance.IsOpen);
    }

    [Theory]
    [InlineData(null, "Vista previa del enlace")]
    [InlineData("Cita", "Cita")]
    public async Task Request_Interactive_RendersNamedFocusableDialog(string? etiqueta, string nombre)
    {
        var cut = Renderizar(p => p.Add(c => c.Interactive, true).Add(c => c.PanelLabel, etiqueta));

        await Pedir(cut, "tareas", 1);

        var panel = Panel(cut);
        panel.ShouldHaveRole("dialog");
        Assert.Equal(nombre, panel.GetAttribute("aria-label"));
        Assert.Equal("-1", panel.GetAttribute("tabindex"));
        Assert.False(panel.HasAttribute("aria-modal"));
        Assert.Equal(true, OpcionesDeCreate()["interactive"]);
    }

    [Fact]
    public void Parameters_TapSelectorChanges_UpdatesModuleOptions()
    {
        var cut = Renderizar(p => p.Add(c => c.TapSelector, ".cita"));
        Assert.Equal(".cita", OpcionesDeCreate()["tapSelector"]);

        cut.Render(p => p.Add(c => c.TapSelector, " "));

        var opciones = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(
            _handle.Invocations[LinkPreview.UpdateFunction][^1].Arguments[0]);
        Assert.Null(opciones["tapSelector"]);
    }

    [Fact]
    public async Task Hide_TellsModuleWhetherThereWasNothingToShow()
    {
        var cut = Renderizar();

        await Pedir(cut, "nula", 1);
        await Pedir(cut, "tareas", 2);
        await cut.InvokeAsync(cut.Instance.CloseAsync);

        // The module follows a tapped link only when there was nothing to show, not when the application closes the panel.
        Assert.Equal([true, false], _handle.Invocations[LinkPreview.HideFunction].Select(i => i.Arguments[1]));
    }

    [Fact]
    public async Task Request_NoLongerCurrentInBrowser_DoesNotAddShow()
    {
        var cut = Renderizar(vigente: false);

        await Pedir(cut, "tareas", 1);

        Assert.Single(_handle.Invocations[LinkPreview.ShowFunction]);
        Assert.DoesNotContain("show", Panel(cut).ClassList);
    }

    [Fact]
    public async Task Request_ProviderReturnsNull_DoesNotRenderPanelAndNotifiesModule()
    {
        var cut = Renderizar();

        await Pedir(cut, "nula", 3);

        Assert.False(HayPanel(cut));
        Assert.Empty(_handle.Invocations[LinkPreview.ShowFunction]);
        Assert.Equal(3, Assert.Single(_handle.Invocations[LinkPreview.HideFunction]).Arguments[0]);
    }

    [Fact]
    public async Task Request_WithoutProvider_DoesNotRenderPanel()
    {
        ConfigurarJs();
        var cut = Render<LinkPreview>(p => p.AddChildContent(Html));

        await Pedir(cut, "tareas", 1);

        Assert.False(HayPanel(cut));
        Assert.Single(_handle.Invocations[LinkPreview.HideFunction]);
    }

    [Fact]
    public async Task Close_FromModule_RemovesPanel()
    {
        var cut = Renderizar();
        await Pedir(cut, "tareas", 1);

        await Cerrar(cut, 1);

        Assert.False(HayPanel(cut));
        Assert.False(cut.Instance.IsOpen);
    }

    [Fact]
    public async Task Close_OfPreviousRequest_DoesNotCloseCurrent()
    {
        var cut = Renderizar();
        await Pedir(cut, "tareas", 1);
        await Pedir(cut, "notas", 2);

        await Cerrar(cut, 1);

        Assert.Equal("Vista de notas", Panel(cut).TextContent.Trim());
        Assert.Equal(2, _handle.Invocations[LinkPreview.ShowFunction][^1].Arguments[0]);
    }

    [Fact]
    public async Task Close_WhileLoading_CancelsTokenAndDoesNotRenderContent()
    {
        var pendiente = new TaskCompletionSource<RenderFragment?>();
        CancellationToken token = default;
        var cut = Renderizar(proveedor: (_, ct) =>
        {
            token = ct;
            return pendiente.Task;
        });
        var peticion = Pedir(cut, "tareas", 1);

        await Cerrar(cut, 1);
        Assert.True(token.IsCancellationRequested);
        await cut.InvokeAsync(() => pendiente.SetResult(Fragmento("<p>tarde</p>")));
        await peticion;

        Assert.False(HayPanel(cut));
        Assert.Empty(_handle.Invocations[LinkPreview.ShowFunction]);
    }

    [Fact]
    public async Task Request_NewWhileLoadingPrevious_CancelsPreviousAndShowsNew()
    {
        var primera = new TaskCompletionSource<RenderFragment?>();
        var tokens = new List<CancellationToken>();
        var cut = Renderizar(proveedor: (valor, ct) =>
        {
            tokens.Add(ct);
            return valor == "lenta" ? primera.Task : Task.FromResult<RenderFragment?>(Fragmento("<p>rápida</p>"));
        });

        var lenta = Pedir(cut, "lenta", 1);
        await Pedir(cut, "rapida", 2);
        await cut.InvokeAsync(() => primera.SetResult(Fragmento("<p>lenta</p>")));
        await lenta;

        Assert.True(tokens[0].IsCancellationRequested);
        Assert.False(tokens[1].IsCancellationRequested);
        Assert.Equal("rápida", Panel(cut).TextContent.Trim());
    }

    [Fact]
    public async Task Request_ProviderCancelsToken_DoesNotFail()
    {
        var cut = Renderizar(proveedor: async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return null;
        });
        var peticion = Pedir(cut, "tareas", 1);

        await Cerrar(cut, 1);
        await peticion;

        Assert.False(HayPanel(cut));
    }

    [Fact]
    public async Task Request_ProviderThrows_ClosesAndPropagatesError()
    {
        var cut = Renderizar(p => p.Add(c => c.ShowLoading, true),
            proveedor: async (_, _) =>
            {
                await Task.Yield();
                throw new InvalidOperationException("sin red");
            });

        await Assert.ThrowsAsync<InvalidOperationException>(() => Pedir(cut, "tareas", 1));

        Assert.False(HayPanel(cut));
        Assert.Equal(true, Assert.Single(_handle.Invocations[LinkPreview.HideFunction]).Arguments[1]);
    }

    [Fact]
    public async Task Request_WithShowLoading_RendersLocalizedIndicatorThenContent()
    {
        var pendiente = new TaskCompletionSource<RenderFragment?>();
        var cut = Renderizar(p => p.Add(c => c.ShowLoading, true), proveedor: (_, _) => pendiente.Task);

        var peticion = Pedir(cut, "tareas", 1);

        var panel = Panel(cut);
        Assert.Equal("true", panel.GetAttribute("aria-busy"));
        var carga = panel.QuerySelector(".p4b-link-preview-loading");
        Assert.NotNull(carga);
        Assert.Equal("Cargando vista previa…", carga.TextContent.Trim());
        Assert.NotNull(carga.QuerySelector(".spinner-border.spinner-border-sm[aria-hidden=true]"));
        Assert.Single(_handle.Invocations[LinkPreview.ShowFunction]);

        await cut.InvokeAsync(() => pendiente.SetResult(Fragmento("<p>Listo</p>")));
        await peticion;

        Assert.Null(Panel(cut).GetAttribute("aria-busy"));
        Assert.Equal("Listo", Panel(cut).TextContent.Trim());
        // The panel was already placed: show is not called again.
        Assert.Single(_handle.Invocations[LinkPreview.ShowFunction]);
    }

    [Fact]
    public async Task Request_InEnglish_IndicatorUsesEnglishText()
    {
        using var cultura = new CulturaDePrueba("en-US");
        var cut = Renderizar(p => p.Add(c => c.ShowLoading, true),
            proveedor: (_, _) => new TaskCompletionSource<RenderFragment?>().Task);

        _ = Pedir(cut, "tareas", 1);

        Assert.Equal("Loading preview…", cut.Find(".p4b-link-preview-loading").TextContent.Trim());
    }

    [Fact]
    public async Task Request_WithLoadingTextAndLoadingContent_UsesThem()
    {
        var pendiente = new TaskCompletionSource<RenderFragment?>();
        var cut = Renderizar(p => p.Add(c => c.ShowLoading, true).Add(c => c.LoadingText, "Un momento"),
            proveedor: (_, _) => pendiente.Task);
        _ = Pedir(cut, "tareas", 1);
        Assert.Equal("Un momento", cut.Find(".p4b-link-preview-loading").TextContent.Trim());

        cut.Render(p => p.Add(c => c.LoadingContent, Fragmento("<em class=\"propio\">…</em>")));

        Assert.NotNull(Panel(cut).QuerySelector("em.propio"));
        Assert.Empty(cut.FindAll(".p4b-link-preview-loading"));
    }

    [Fact]
    public async Task Request_WithoutShowLoading_DoesNotRenderPanelWhileLoading()
    {
        var cut = Renderizar(proveedor: (_, _) => new TaskCompletionSource<RenderFragment?>().Task);

        _ = Pedir(cut, "tareas", 1);

        Assert.False(HayPanel(cut));
    }

    // -----------------------------------------------------------------------------------------------------
    // Cache
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Cache_Enabled_RequestsEachValueOnceIncludingNull()
    {
        var cut = Renderizar(p => p.Add(c => c.CacheContent, true));

        await Pedir(cut, "tareas", 1);
        await Cerrar(cut, 1);
        await Pedir(cut, "tareas", 2);
        await Pedir(cut, "nula", 3);
        await Pedir(cut, "nula", 4);

        Assert.Equal(["tareas", "nula"], _peticiones.Select(p => p.Valor));
        Assert.Equal(2, _handle.Invocations[LinkPreview.HideFunction].Count);
    }

    [Fact]
    public async Task Cache_Disabled_RequestsEveryTime()
    {
        var cut = Renderizar();

        await Pedir(cut, "tareas", 1);
        await Pedir(cut, "tareas", 2);

        Assert.Equal(2, _peticiones.Count);
    }

    [Fact]
    public async Task ClearCache_EmptiesCache()
    {
        var cut = Renderizar(p => p.Add(c => c.CacheContent, true));
        await Pedir(cut, "tareas", 1);

        cut.Instance.ClearCache();
        await Pedir(cut, "tareas", 2);

        Assert.Equal(2, _peticiones.Count);
    }

    // -----------------------------------------------------------------------------------------------------
    // Disabled, HideAsync and disposal
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Disabled_WhenEnabling_ClosesPanelAndNotifiesModule()
    {
        var cut = Renderizar();
        await Pedir(cut, "tareas", 1);

        cut.Render(p => p.Add(c => c.Disabled, true));

        Assert.False(HayPanel(cut));
        var opciones = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(
            _handle.Invocations[LinkPreview.UpdateFunction][^1].Arguments[0]);
        Assert.Equal(true, opciones["disabled"]);
    }

    [Fact]
    public async Task Disabled_RequestFromModule_DoesNotRequestContent()
    {
        var cut = Renderizar(p => p.Add(c => c.Disabled, true));

        await Pedir(cut, "tareas", 1);

        Assert.Empty(_peticiones);
        Assert.False(HayPanel(cut));
    }

    [Fact]
    public async Task HideAsync_WithPanelOpen_ClosesAndNotifiesModule()
    {
        var cut = Renderizar();
        await Pedir(cut, "tareas", 5);

        await cut.InvokeAsync(cut.Instance.CloseAsync);

        Assert.False(HayPanel(cut));
        Assert.Equal(5, Assert.Single(_handle.Invocations[LinkPreview.HideFunction]).Arguments[0]);
    }

    [Fact]
    public async Task HideAsync_WithoutPanel_DoesNothing()
    {
        var cut = Renderizar();

        await cut.InvokeAsync(cut.Instance.CloseAsync);

        Assert.Empty(_handle.Invocations[LinkPreview.HideFunction]);
    }

    [Fact]
    public async Task DisposeAsync_ReleasesModuleAndCancelsRequest()
    {
        CancellationToken token = default;
        var cut = Renderizar(proveedor: (_, ct) =>
        {
            token = ct;
            return new TaskCompletionSource<RenderFragment?>().Task;
        });
        _ = Pedir(cut, "tareas", 1);

        await cut.Instance.DisposeAsync();

        Assert.True(token.IsCancellationRequested);
        Assert.Single(_handle.Invocations[LinkPreview.DisposeFunction]);
    }

    [Fact]
    public async Task DisposeAsync_CircuitDisconnected_DoesNotFail()
    {
        _modulo = JSInterop.SetupModule(LinkPreview.ModulePath);
        _handle = _modulo.SetupModule(LinkPreview.CreateFunction, _ => true);
        _handle.SetupVoid(LinkPreview.DisposeFunction).SetException(new JSDisconnectedException("cerrado"));
        var cut = Render<LinkPreview>(p => p.Add(c => c.ContentProvider, Inmediato));

        await cut.Instance.DisposeAsync();
        await cut.Instance.DisposeAsync();

        Assert.Single(_handle.Invocations[LinkPreview.DisposeFunction]);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_RendersContentWithoutJavaScript()
    {
        UsarStaticSsr();

        var cut = Render<LinkPreview>(p => p
            .Add(c => c.ContentProvider, Inmediato)
            .AddChildContent<Prose>(prose => prose.Add(x => x.Html, Html)));

        Assert.NotNull(cut.Find(".p4b-link-preview-host a[href='paginas/tareas']"));
        Assert.False(HayPanel(cut));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAndNoJavaScript()
    {
        UsarPrerender();

        var cut = Render<LinkPreview>(p => p
            .SetAssignedRenderMode(RenderMode.InteractiveServer)
            .Add(c => c.ContentProvider, Inmediato)
            .AddChildContent(Html));

        cut.Find(".p4b-link-preview-host").MarkupMatches(
            $"""<div class="p4b-link-preview-host">{Html}</div>""");
        Assert.Empty(JSInterop.Invocations);
    }
}
