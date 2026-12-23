using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class SearchBoxTests : Ph4BlazorTestContext
{
    private readonly TiempoDePrueba _tiempo = new();
    private readonly List<string> _busquedas = [];

    public SearchBoxTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private sealed record Pagina(string Titulo, string? Href);

    private static readonly Pagina[] Componentes = [new("Botones", "/botones"), new("Botones de grupo", "/grupos")];
    private static readonly Pagina[] Layout = [new("Barra superior", null)];

    private Task<IEnumerable<SearchResultGroup<Pagina>>> Buscar(string texto, CancellationToken _)
    {
        _busquedas.Add(texto);
        IEnumerable<SearchResultGroup<Pagina>> grupos = texto == "nada"
            ? []
            : [new("Componentes", Componentes), new(null, Layout), new("Vacío", [])];
        return Task.FromResult(grupos);
    }

    private IRenderedComponent<SearchBox<Pagina>> Caja(
        Action<ComponentParameterCollectionBuilder<SearchBox<Pagina>>>? parametros = null,
        Func<string, CancellationToken, Task<IEnumerable<SearchResultGroup<Pagina>>>>? buscar = null,
        TimeSpan? espera = null) =>
        Render<SearchBox<Pagina>>(p =>
        {
            p.Add(c => c.Search, buscar ?? Buscar)
                .Add(c => c.ItemText, i => i.Titulo)
                .Add(c => c.ItemHref, i => i.Href)
                .Add(c => c.Debounce, espera ?? TimeSpan.Zero);
            parametros?.Invoke(p);
        });

    private static IElement Entrada(IRenderedComponent<SearchBox<Pagina>> cut) => cut.Find("input");

    private static IElement Menu(IRenderedComponent<SearchBox<Pagina>> cut) => cut.Find(".search-box > .dropdown-menu");

    private static IReadOnlyList<IElement> Opciones(IRenderedComponent<SearchBox<Pagina>> cut) => cut.FindAll("[role=option]");

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersClosedComboboxWithoutJs()
    {
        var cut = Caja(p => p.Add(c => c.Action, "buscar").Add(c => c.Class, "extra"));

        cut.Find("div.search-box").ShouldHaveClasses("extra").ShouldHaveNoDuplicateClasses();
        var form = cut.Find("form");
        form.ShouldHaveRole("search");
        Assert.Equal("get", form.GetAttribute("method"));
        Assert.Equal("buscar", form.GetAttribute("action"));
        var input = Entrada(cut);
        input.ShouldHaveRole("combobox").ShouldHaveAria("expanded", "false").ShouldHaveAria("autocomplete", "list")
            .ShouldHaveAria("label", "Buscar");
        input.ShouldHaveClasses("form-control", "search-input", "rounded-pill");
        Assert.Equal("search", input.GetAttribute("type"));
        Assert.Equal("q", input.GetAttribute("name"));
        Assert.Equal("Buscar…", input.GetAttribute("placeholder"));
        Assert.False(input.HasAttribute("disabled"));
        Assert.Equal(cut.Find("[role=listbox]").Id, input.GetAttribute("aria-controls"));
        Assert.Empty(cut.FindAll("button.btn-close"));
        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_NavbarAndSize_AppliesNavbarClasses()
    {
        var cut = Caja(p => p.Add(c => c.Navbar, true).Add(c => c.Size, Size.Small).Add(c => c.Pill, false));

        cut.Find("div.search-box").ShouldHaveClasses("navbar-top-search-box");
        Entrada(cut).ShouldHaveClasses("form-control-sm").ShouldNotHaveClasses("rounded-pill");
    }

    [Fact]
    public void Render_Value_FillsBox()
    {
        var cut = Caja(p => p.Add(c => c.Value, "hola"));

        Assert.Equal("hola", Entrada(cut).GetAttribute("value"));
        cut.Find("button.btn-close").ShouldHaveAria("label", "Borrar la búsqueda");
    }

    // -----------------------------------------------------------------------------------------------------
    // Search
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Input_WithText_SearchesAndRendersGroupedResults()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        string? valor = null;
        var cut = Caja(p => p.Add(c => c.ValueChanged, (string? v) => valor = v));

        Entrada(cut).Input("bot");

        Assert.Equal("bot", valor);
        Assert.Equal(["bot"], _busquedas);
        Menu(cut).ShouldHaveClasses("show");
        Entrada(cut).ShouldHaveAria("expanded", "true");
        Assert.Equal("3 resultados", cut.Find("[role=status]").TextContent);
        var grupos = cut.FindAll("[role=group]");
        Assert.Equal(2, grupos.Count);
        Assert.Equal("Componentes", cut.Find($"#{grupos[0].GetAttribute("aria-labelledby")}").TextContent);
        Assert.False(grupos[1].HasAttribute("aria-labelledby"));
        var opciones = Opciones(cut);
        Assert.Equal(3, opciones.Count);
        Assert.Equal("a", opciones[0].LocalName);
        Assert.Equal("/botones", opciones[0].GetAttribute("href"));
        Assert.Equal("button", opciones[2].LocalName);
        Assert.All(opciones, o => o.ShouldHaveAria("selected", "false"));
        Assert.Equal(1, js.Llamadas(OverlayJsModule.DismissFunction));
    }

    [Fact]
    public void Input_WithDebounce_WaitsForLastKey()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Caja(espera: TimeSpan.FromMilliseconds(300));

        Entrada(cut).Input("b");
        _tiempo.Avanzar(TimeSpan.FromMilliseconds(200));
        Entrada(cut).Input("bo");
        _tiempo.Avanzar(TimeSpan.FromMilliseconds(200));
        Assert.Empty(_busquedas);

        _tiempo.Avanzar(TimeSpan.FromMilliseconds(100));

        cut.WaitForAssertion(() => Assert.Equal(["bo"], _busquedas));
        cut.WaitForAssertion(() => Assert.Equal(3, Opciones(cut).Count));
    }

    [Fact]
    public void Input_NoResults_RendersNotice()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Caja(p => p.Add(c => c.NoResultsText, "Nada de nada"));

        Entrada(cut).Input("nada");

        Assert.Equal("Nada de nada", cut.Find("[role=status]").TextContent);
        Assert.Empty(Opciones(cut));
    }

    [Fact]
    public void Input_BelowMinLength_DoesNotSearch()
    {
        var cut = Caja(p => p.Add(c => c.MinLength, 3));

        Entrada(cut).Input("bo");

        Assert.Empty(_busquedas);
        Menu(cut).ShouldNotHaveClasses("show");
    }

    [Fact]
    public void Input_SlowSearch_RendersSearchingUntilDone()
    {
        DesplegableJs.Configurar(JSInterop);
        var pendiente = new TaskCompletionSource<IEnumerable<SearchResultGroup<Pagina>>>();
        var cut = Caja(buscar: (_, _) => pendiente.Task);

        Entrada(cut).Input("bot");

        Assert.Equal("Buscando…", cut.Find("[role=status]").TextContent);
        cut.InvokeAsync(() => pendiente.SetResult([new("Componentes", Componentes)]));
        cut.WaitForAssertion(() => Assert.Equal(2, Opciones(cut).Count));
    }

    [Fact]
    public void Render_ItemTemplateAndCountText_AreCustomized()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Caja(p => p
            .Add(c => c.ItemTemplate, i => b => b.AddMarkupContent(0, $"<span class=\"plantilla\">{i.Titulo}</span>"))
            .Add(c => c.CountText, n => $"{n} hits"));

        Entrada(cut).Input("bot");

        Assert.Equal(3, cut.FindAll("[role=option] .plantilla").Count);
        Assert.Equal("3 hits", cut.Find("[role=status]").TextContent);
    }

    [Fact]
    public void Focus_EmptyTextWithEmptyContent_ShowsIt()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Caja(p => p.Add(c => c.EmptyContent, (RenderFragment)(b => b.AddMarkupContent(0, "<p id=\"recientes\">Recientes</p>"))));

        Entrada(cut).Focus();

        Menu(cut).ShouldHaveClasses("show");
        cut.Find("#recientes");
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard and selection
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void KeyDown_Arrows_NavigateOptionsWithActiveDescendant()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Caja();
        Entrada(cut).Input("bot");

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.Equal(Opciones(cut)[0].Id, Entrada(cut).GetAttribute("aria-activedescendant"));
        Opciones(cut)[0].ShouldHaveAria("selected", "true").ShouldHaveClasses("active");

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });
        Assert.Equal(Opciones(cut)[2].Id, Entrada(cut).GetAttribute("aria-activedescendant"));

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.Equal(Opciones(cut)[0].Id, Entrada(cut).GetAttribute("aria-activedescendant"));
    }

    [Fact]
    public void KeyDown_Escape_ClosesAndThenClears()
    {
        DesplegableJs.Configurar(JSInterop);
        string? valor = "x";
        var cut = Caja(p => p.Add(c => c.ValueChanged, (string? v) => valor = v));
        Entrada(cut).Input("bot");

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Equal("bot", valor);

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.Equal("", valor);
        Assert.Equal("", Entrada(cut).GetAttribute("value"));
    }

    [Fact]
    public void Submit_WithActiveOption_ChoosesOptionAndNavigates()
    {
        DesplegableJs.Configurar(JSInterop);
        Pagina? elegida = null;
        var cut = Caja(p => p.Add(c => c.OnItemSelected, (Pagina i) => elegida = i));
        Entrada(cut).Input("bot");
        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });

        cut.Find("form").Submit();

        Assert.Equal(Componentes[0], elegida);
        Assert.EndsWith("/botones", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal);
        Menu(cut).ShouldNotHaveClasses("show");
    }

    [Fact]
    public void Submit_WithoutActiveOption_InvokesOnSubmitAndNavigatesToAction()
    {
        DesplegableJs.Configurar(JSInterop);
        string? enviado = null;
        var cut = Caja(p => p.Add(c => c.Action, "buscar").Add(c => c.OnSubmit, (string q) => enviado = q));
        Entrada(cut).Input("bot ón");

        cut.Find("form").Submit();

        Assert.Equal("bot ón", enviado);
        Assert.EndsWith("/buscar?q=bot%20%C3%B3n", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal);
    }

    [Fact]
    public void Click_OnOption_ChoosesItAndCloses()
    {
        DesplegableJs.Configurar(JSInterop);
        Pagina? elegida = null;
        var cut = Caja(p => p.Add(c => c.OnItemSelected, (Pagina i) => elegida = i));
        Entrada(cut).Input("bot");

        Opciones(cut)[2].Click();

        Assert.Equal(Layout[0], elegida);
        Menu(cut).ShouldNotHaveClasses("show");
    }

    [Fact]
    public void Click_OnCloseButton_ClearsSearch()
    {
        DesplegableJs.Configurar(JSInterop);
        string? valor = null;
        var cut = Caja(p => p.Add(c => c.ValueChanged, (string? v) => valor = v));
        Entrada(cut).Input("bot");

        cut.Find("button.btn-close").Click();

        Assert.Equal("", valor);
        Assert.Empty(Opciones(cut));
        Menu(cut).ShouldNotHaveClasses("show");
        Assert.Empty(cut.FindAll("button.btn-close"));
    }

    [Fact]
    public async Task OnOverlayDismiss_ClickOutside_ClosesAndReleasesClose()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        var cut = Caja();
        Entrada(cut).Input("bot");

        await cut.InvokeAsync(() => js.CallbacksDelCierre().OnOverlayDismiss("outside"));

        Menu(cut).ShouldNotHaveClasses("show");
        cut.WaitForAssertion(() => Assert.Equal(1, DesplegableJs.Liberaciones(js.Cierre)));
    }

    [Fact]
    public async Task CloseAsync_Open_Closes()
    {
        DesplegableJs.Configurar(JSInterop);
        var cut = Caja();
        Entrada(cut).Input("bot");

        await cut.InvokeAsync(cut.Instance.CloseAsync);

        Assert.False(cut.Instance.IsOpen);
    }

    [Fact]
    public async Task Dispose_Open_ReleasesCloseAndCancelsSearch()
    {
        var js = DesplegableJs.Configurar(JSInterop);
        CancellationToken token = default;
        var pendiente = new TaskCompletionSource<IEnumerable<SearchResultGroup<Pagina>>>();
        var cut = Caja(buscar: (_, ct) =>
        {
            token = ct;
            return pendiente.Task;
        });
        Entrada(cut).Input("bot");

        await DisposeComponentsAsync();

        Assert.Equal(1, DesplegableJs.Liberaciones(js.Cierre));
        Assert.True(token.IsCancellationRequested);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_WithAction_IsGetFormWithoutJs()
    {
        UsarStaticSsr();

        var cut = Caja(p => p.Add(c => c.Action, "buscar").Add(c => c.Value, "bot"));

        Assert.Equal("buscar", cut.Find("form").GetAttribute("action"));
        Assert.False(Entrada(cut).HasAttribute("disabled"));
        Assert.Equal("bot", Entrada(cut).GetAttribute("value"));
        // The X clear button needs interactivity.
        Assert.Empty(cut.FindAll("button.btn-close"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_WithoutAction_DisablesBox()
    {
        UsarStaticSsr();

        var cut = Caja();

        Assert.True(Entrada(cut).HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_Render_RendersClosedBoxWithoutJs()
    {
        UsarPrerender();

        var cut = Caja(p => p.Add(c => c.Action, "buscar").SetAssignedRenderMode(RenderMode.InteractiveServer));

        Menu(cut).ShouldNotHaveClasses("show");
        Assert.False(Entrada(cut).HasAttribute("disabled"));
        Assert.Empty(JSInterop.Invocations);
    }
}
