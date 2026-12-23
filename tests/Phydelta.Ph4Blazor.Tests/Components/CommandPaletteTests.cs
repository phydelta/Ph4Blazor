using System.Globalization;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class CommandPaletteTests : Ph4BlazorTestContext
{
    private readonly TiempoDePrueba _tiempo = new();
    private readonly List<string> _busquedas = [];

    public CommandPaletteTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private HotkeyService Atajos => Services.GetRequiredService<HotkeyService>();

    private sealed record Orden(string Titulo, string? Href = null, string? Detalle = null, string? Atajo = null);

    private static readonly Orden[] Paginas = [new("Página de inicio", "/inicio", "Notas"), new("Páginas archivadas", "/archivo")];
    private static readonly Orden[] Acciones = [new("Nueva página", Atajo: "Mod+N"), new("Sincronizar")];
    private static readonly Orden[] Recientes = [new("Diario", "/diario"), new("Tareas", "/tareas")];

    private Task<IEnumerable<CommandGroup<Orden>>> Buscar(string texto, CancellationToken _)
    {
        _busquedas.Add(texto);
        IEnumerable<CommandGroup<Orden>> grupos = texto == "nada"
            ? []
            : [new("Páginas", Paginas), new("Acciones", Acciones), new("Vacío", [])];
        return Task.FromResult(grupos);
    }

    private sealed class Js
    {
        public required SuperposicionJs Superposicion { get; init; }

        public required AtajosJs Atajos { get; init; }

        public required BunitJSModuleInterop Modulo { get; init; }

        public required BunitJSModuleInterop Teclado { get; init; }

        public int Enganches => Modulo.Invocations[CommandPalette<Orden>.AttachFunction].Count;

        public int Liberaciones => Teclado.Invocations[CommandPalette<Orden>.DisposeFunction].Count;
    }

    private Js ConfigurarJs()
    {
        var modulo = JSInterop.SetupModule(CommandPalette<Orden>.ModulePath);
        var teclado = modulo.SetupModule(CommandPalette<Orden>.AttachFunction, _ => true);
        teclado.SetupVoid(CommandPalette<Orden>.DisposeFunction).SetVoidResult();
        return new Js
        {
            Superposicion = SuperposicionJs.Configurar(JSInterop),
            Atajos = AtajosJs.Configurar(JSInterop),
            Modulo = modulo,
            Teclado = teclado,
        };
    }

    private IRenderedComponent<CommandPalette<Orden>> Paleta(
        Action<ComponentParameterCollectionBuilder<CommandPalette<Orden>>>? parametros = null,
        Func<string, CancellationToken, Task<IEnumerable<CommandGroup<Orden>>>>? buscar = null,
        TimeSpan? espera = null) =>
        Render<CommandPalette<Orden>>(p =>
        {
            p.Add(c => c.Search, buscar ?? Buscar)
                .Add(c => c.ItemText, o => o.Titulo)
                .Add(c => c.ItemHref, o => o.Href)
                .Add(c => c.Debounce, espera ?? TimeSpan.Zero);
            parametros?.Invoke(p);
        });

    private static IElement Entrada(IRenderedComponent<CommandPalette<Orden>> cut) => cut.Find("input[role=combobox]");

    private static IReadOnlyList<IElement> Opciones(IRenderedComponent<CommandPalette<Orden>> cut) => cut.FindAll("[role=option]");

    private static async Task AbrirAsync(IRenderedComponent<CommandPalette<Orden>> cut) =>
        await cut.InvokeAsync(cut.Instance.ShowAsync);

    // -----------------------------------------------------------------------------------------------------
    // Rendering and shortcut
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Closed_DoesNotRenderModalAndRegistersModK()
    {
        var js = ConfigurarJs();

        var cut = Paleta();

        Assert.Empty(cut.FindAll(".modal"));
        var registro = Assert.Single(Atajos.Registrations);
        Assert.Equal("K", registro.Combination.Key, ignoreCase: true);
        Assert.True(registro.Combination.Mod);
        Assert.Equal("Abrir la paleta de órdenes", registro.Description);
        Assert.True(registro.Options.AllowInInputs);
        Assert.False(registro.IsScoped);
        Assert.Single(js.Atajos.Entradas());
    }

    [Fact]
    public void Render_NullKeys_RegistersNoShortcutAndCallsNoJs()
    {
        var cut = Paleta(p => p.Add(c => c.Keys, null));

        Assert.Empty(Atajos.Registrations);
        Assert.Empty(JSInterop.Invocations);
        Assert.Empty(cut.FindAll(".modal"));
    }

    [Fact]
    public void Render_OwnKeysAndDescription_RegistersThem()
    {
        ConfigurarJs();

        Paleta(p => p.Add(c => c.Keys, "Mod+P").Add(c => c.HotkeyDescription, "Ir a…").Add(c => c.HotkeyGroup, "General"));

        var registro = Assert.Single(Atajos.Registrations);
        Assert.Equal("P", registro.Combination.Key, ignoreCase: true);
        Assert.Equal("Ir a…", registro.Description);
        Assert.Equal("General", registro.Group);
    }

    [Fact]
    public async Task OnHotkey_ModK_OpensPaletteWithRecentsAndFocusInField()
    {
        var js = ConfigurarJs();
        var visibles = new List<bool>();
        var cut = Paleta(p => p.Add(c => c.RecentItems, Recientes).Add(c => c.VisibleChanged, v => visibles.Add(v)));

        await cut.InvokeAsync(() => Atajos.OnHotkey(Atajos.Registrations[0].Id));

        Assert.True(cut.Instance.IsVisible);
        Assert.Equal([true], visibles);
        var modal = cut.Find(".modal");
        modal.ShouldHaveRole("dialog").ShouldHaveAria("label", "Paleta de órdenes");
        cut.Find(".modal-dialog").ShouldHaveClasses("p4b-command-palette-dialog");
        cut.Find(".modal-content").ShouldHaveClasses("p4b-command-palette", "overflow-hidden");
        var entrada = Entrada(cut);
        Assert.True(entrada.HasAttribute("autofocus"));
        Assert.Equal("", entrada.GetAttribute("value"));
        Assert.Equal("Busca una página o una orden…", entrada.GetAttribute("placeholder"));
        entrada.ShouldHaveAria("label", "Paleta de órdenes").ShouldHaveAria("expanded", "true")
            .ShouldHaveAria("autocomplete", "list");
        var lista = cut.Find("[role=listbox]");
        Assert.Equal(lista.Id, entrada.GetAttribute("aria-controls"));
        lista.ShouldHaveAria("label", "Paleta de órdenes");
        var grupo = cut.Find("[role=group]");
        Assert.Equal("Recientes", cut.Find($"#{grupo.GetAttribute("aria-labelledby")}").TextContent);
        var opciones = Opciones(cut);
        Assert.Equal(["Diario", "Tareas"], opciones.Select(o => o.TextContent));
        Assert.Equal(opciones[0].Id, entrada.GetAttribute("aria-activedescendant"));
        opciones[0].ShouldHaveAria("selected", "true").ShouldHaveClasses("p4b-command-palette-item", "active");
        opciones[1].ShouldHaveAria("selected", "false").ShouldNotHaveClasses("active");
        Assert.Equal("autofocus", js.Superposicion.OpcionesDeFoco()["initialFocus"]);
        cut.WaitForAssertion(() => Assert.Equal(1, js.Enganches));
        Assert.Empty(_busquedas);
    }

    [Fact]
    public async Task OnHotkey_Open_ClosesItAndReleasesKeyboard()
    {
        var js = ConfigurarJs();
        var visibles = new List<bool>();
        var cut = Paleta(p => p.Add(c => c.VisibleChanged, v => visibles.Add(v)));
        var id = Atajos.Registrations[0].Id;
        await cut.InvokeAsync(() => Atajos.OnHotkey(id));
        cut.WaitForAssertion(() => Assert.Equal(1, js.Enganches));

        await cut.InvokeAsync(() => Atajos.OnHotkey(id));

        Assert.False(cut.Instance.IsVisible);
        Assert.Equal([true, false], visibles);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".modal")));
        cut.WaitForAssertion(() => Assert.Equal(1, js.Liberaciones));
    }

    [Fact]
    public async Task OpenAsync_WithoutRecents_EmptyListWithoutActive()
    {
        ConfigurarJs();
        var cut = Paleta();

        await AbrirAsync(cut);

        Assert.Empty(Opciones(cut));
        Entrada(cut).ShouldHaveAria("expanded", "false");
        Assert.False(Entrada(cut).HasAttribute("aria-activedescendant"));
    }

    [Fact]
    public void Visible_Initial_OpensWithoutNotifying()
    {
        ConfigurarJs();
        var visibles = new List<bool>();

        var cut = Paleta(p => p.Add(c => c.Visible, true).Add(c => c.VisibleChanged, v => visibles.Add(v)));

        Assert.True(cut.Instance.IsVisible);
        Assert.NotNull(cut.Find(".modal"));
        Assert.Empty(visibles);
    }

    [Fact]
    public async Task OpenAsync_AfterClose_StartsWithEmptyQuery()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.RecentItems, Recientes));
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");
        await cut.InvokeAsync(cut.Instance.HideAsync);

        await AbrirAsync(cut);

        Assert.Equal("", cut.Instance.Query);
        Assert.Equal("", Entrada(cut).GetAttribute("value"));
        Assert.Equal(["Diario", "Tareas"], Opciones(cut).Select(o => o.TextContent));
    }

    // -----------------------------------------------------------------------------------------------------
    // Search
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Input_WithText_SearchesAndRendersGroupsWithHighlightedMatch()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.RecentItems, Recientes));
        await AbrirAsync(cut);

        Entrada(cut).Input("pág");

        Assert.Equal(["pág"], _busquedas);
        Assert.Equal("pág", cut.Instance.Query);
        var grupos = cut.FindAll("[role=group]");
        Assert.Equal(2, grupos.Count);
        Assert.Equal(["Páginas", "Acciones"], grupos.Select(g => cut.Find($"#{g.GetAttribute("aria-labelledby")}").TextContent));
        var opciones = Opciones(cut);
        Assert.Equal(4, opciones.Count);
        Assert.Equal("a", opciones[0].LocalName);
        Assert.Equal("/inicio", opciones[0].GetAttribute("href"));
        Assert.Equal("-1", opciones[0].GetAttribute("tabindex"));
        Assert.Equal("button", opciones[2].LocalName);
        Assert.Equal("button", opciones[2].GetAttribute("type"));
        Assert.Equal(["Pág", "Pág", "pág"], cut.FindAll("mark").Select(m => m.TextContent));
        Assert.All(cut.FindAll("mark"), m => m.ShouldHaveClasses("p4b-command-palette-mark"));
        opciones[0].ShouldHaveAria("selected", "true");
        Assert.Equal("4 resultados", cut.Find("p.visually-hidden[role=status]").TextContent);
    }

    [Fact]
    public async Task Input_OneResult_AnnouncesInSingular()
    {
        ConfigurarJs();
        var cut = Paleta(buscar: (_, _) => Task.FromResult<IEnumerable<CommandGroup<Orden>>>([new(null, [Recientes[0]])]));
        await AbrirAsync(cut);

        Entrada(cut).Input("dia");

        Assert.Equal("1 resultado", cut.Find("[role=status]").TextContent);
        Assert.False(cut.Find("[role=group]").HasAttribute("aria-labelledby"));
    }

    [Fact]
    public async Task Input_NoResults_ShowsNoResultsText()
    {
        ConfigurarJs();
        var cut = Paleta();
        await AbrirAsync(cut);

        Entrada(cut).Input("nada");

        Assert.Equal("Sin resultados", cut.Find("[role=status]").TextContent);
        Assert.Empty(Opciones(cut));
        Entrada(cut).ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public async Task Input_Clear_ReturnsToRecents()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.RecentItems, Recientes));
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");

        Entrada(cut).Input("");

        Assert.Equal(["Diario", "Tareas"], Opciones(cut).Select(o => o.TextContent));
        Assert.Empty(cut.FindAll("mark"));
        Assert.Equal(["pág"], _busquedas);
    }

    [Fact]
    public async Task Input_MinLength_DoesNotSearchWithFewerCharacters()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.MinLength, 3));
        await AbrirAsync(cut);

        Entrada(cut).Input("pá");

        Assert.Empty(_busquedas);
        Assert.Empty(Opciones(cut));
    }

    [Fact]
    public async Task Input_WithDebounce_WaitsForLastKey()
    {
        ConfigurarJs();
        var cut = Paleta(espera: TimeSpan.FromMilliseconds(200));
        await AbrirAsync(cut);

        Entrada(cut).Input("p");
        _tiempo.Avanzar(TimeSpan.FromMilliseconds(150));
        Entrada(cut).Input("pá");
        _tiempo.Avanzar(TimeSpan.FromMilliseconds(150));
        Assert.Empty(_busquedas);

        _tiempo.Avanzar(TimeSpan.FromMilliseconds(50));

        cut.WaitForAssertion(() => Assert.Equal(["pá"], _busquedas));
        cut.WaitForAssertion(() => Assert.Equal(4, Opciones(cut).Count));
    }

    [Fact]
    public void Debounce_Default_Is200Ms()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(200), new CommandPalette<Orden>().Debounce);
    }

    [Fact]
    public async Task Input_SlowSearch_ShowsSearchingAndDiscardsPrevious()
    {
        ConfigurarJs();
        var pendientes = new List<(CancellationToken Token, TaskCompletionSource<IEnumerable<CommandGroup<Orden>>> Tarea)>();
        var cut = Paleta(buscar: (_, ct) =>
        {
            var tarea = new TaskCompletionSource<IEnumerable<CommandGroup<Orden>>>();
            pendientes.Add((ct, tarea));
            return tarea.Task;
        });
        await AbrirAsync(cut);

        Entrada(cut).Input("pá");
        Assert.Equal("Buscando…", cut.Find("[role=status]").TextContent);
        Entrada(cut).Input("pág");
        Assert.True(pendientes[0].Token.IsCancellationRequested);

        await cut.InvokeAsync(() => pendientes[0].Tarea.SetResult([new("Tarde", Recientes)]));
        Assert.Empty(Opciones(cut));

        await cut.InvokeAsync(() => pendientes[1].Tarea.SetResult([new("Páginas", Paginas)]));
        cut.WaitForAssertion(() => Assert.Equal(["Página de inicio", "Páginas archivadas"], Opciones(cut).Select(o => o.TextContent)));
    }

    [Fact]
    public async Task CloseAsync_StillSearching_CancelsSearch()
    {
        ConfigurarJs();
        CancellationToken token = default;
        var pendiente = new TaskCompletionSource<IEnumerable<CommandGroup<Orden>>>();
        var cut = Paleta(buscar: (_, ct) =>
        {
            token = ct;
            return pendiente.Task;
        });
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");

        await cut.InvokeAsync(cut.Instance.HideAsync);

        Assert.True(token.IsCancellationRequested);
        Assert.False(cut.Instance.IsVisible);
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard and selection
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task KeyDown_ArrowsHomeAndEnd_MoveActive()
    {
        ConfigurarJs();
        var cut = Paleta();
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");
        string? Activo() => Entrada(cut).GetAttribute("aria-activedescendant");
        IReadOnlyList<string> Ids() => [.. Opciones(cut).Select(o => o.Id!)];

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.Equal(Ids()[1], Activo());
        Opciones(cut)[1].ShouldHaveAria("selected", "true");
        Opciones(cut)[0].ShouldHaveAria("selected", "false");

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "End" });
        Assert.Equal(Ids()[3], Activo());

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.Equal(Ids()[0], Activo());

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });
        Assert.Equal(Ids()[3], Activo());

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Home" });
        Assert.Equal(Ids()[0], Activo());
        Assert.Equal(1, Opciones(cut).Count(o => o.GetAttribute("aria-selected") == "true"));
    }

    [Fact]
    public async Task KeyDown_ArrowsWithoutItems_DoNothing()
    {
        ConfigurarJs();
        var cut = Paleta();
        await AbrirAsync(cut);

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "End" });
        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.False(Entrada(cut).HasAttribute("aria-activedescendant"));
        Assert.True(cut.Instance.IsVisible);
    }

    [Fact]
    public async Task KeyDown_EnterOnCommand_ExecutesAndCloses()
    {
        ConfigurarJs();
        Orden? elegida = null;
        var visibles = new List<bool>();
        var cut = Paleta(p => p
            .Add(c => c.OnItemSelected, (Orden o) => elegida = o)
            .Add(c => c.VisibleChanged, v => visibles.Add(v)));
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");
        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "End" });
        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal(Acciones[0], elegida);
        Assert.False(cut.Instance.IsVisible);
        Assert.Equal([true, false], visibles);
        var navegacion = Services.GetRequiredService<NavigationManager>();
        Assert.Equal(navegacion.BaseUri, navegacion.Uri);
    }

    [Fact]
    public async Task KeyDown_EnterOnPage_Navigates()
    {
        ConfigurarJs();
        Orden? elegida = null;
        var cut = Paleta(p => p.Add(c => c.OnItemSelected, (Orden o) => elegida = o));
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal(Paginas[0], elegida);
        Assert.EndsWith("/inicio", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal);
        Assert.False(cut.Instance.IsVisible);
    }

    [Fact]
    public async Task KeyDown_EnterOnRecent_Navigates()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.RecentItems, Recientes));
        await AbrirAsync(cut);
        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.EndsWith("/tareas", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal);
    }

    [Fact]
    public async Task KeyDown_Escape_Closes()
    {
        ConfigurarJs();
        var visibles = new List<bool>();
        var cut = Paleta(p => p.Add(c => c.VisibleChanged, v => visibles.Add(v)));
        await AbrirAsync(cut);

        Entrada(cut).KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.False(cut.Instance.IsVisible);
        Assert.Equal([true, false], visibles);
    }

    [Fact]
    public async Task OnOverlayDismiss_ModalEscape_ClosesAndNotifiesOnce()
    {
        var js = ConfigurarJs();
        var visibles = new List<bool>();
        var cut = Paleta(p => p.Add(c => c.VisibleChanged, v => visibles.Add(v)));
        await AbrirAsync(cut);

        await cut.InvokeAsync(() => js.Superposicion.Callbacks().OnOverlayDismiss("escape"));

        Assert.False(cut.Instance.IsVisible);
        Assert.Equal([true, false], visibles);
    }

    [Fact]
    public async Task Click_OnCommand_ExecutesAndCloses()
    {
        ConfigurarJs();
        Orden? elegida = null;
        var cut = Paleta(p => p.Add(c => c.OnItemSelected, (Orden o) => elegida = o));
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");

        Opciones(cut)[3].Click();

        Assert.Equal(Acciones[1], elegida);
        Assert.False(cut.Instance.IsVisible);
    }

    [Fact]
    public async Task Click_OnLink_ClosesWithoutNavigatingFromCSharp()
    {
        ConfigurarJs();
        Orden? elegida = null;
        var cut = Paleta(p => p.Add(c => c.OnItemSelected, (Orden o) => elegida = o));
        await AbrirAsync(cut);
        Entrada(cut).Input("pág");

        Opciones(cut)[1].Click();

        Assert.Equal(Paginas[1], elegida);
        Assert.False(cut.Instance.IsVisible);
        var navegacion = Services.GetRequiredService<NavigationManager>();
        Assert.Equal(navegacion.BaseUri, navegacion.Uri);
    }

    [Fact]
    public async Task Render_DetailAndShortcut_RenderOnRight()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.ItemDetail, o => o.Detalle).Add(c => c.ItemShortcut, o => o.Atajo));
        await AbrirAsync(cut);

        Entrada(cut).Input("pág");

        var opciones = Opciones(cut);
        var detalle = opciones[0].QuerySelector(".p4b-command-palette-item-detail")!;
        Assert.Equal("Notas", detalle.TextContent);
        detalle.ShouldHaveClasses("ms-auto", "small");
        Assert.Null(opciones[1].QuerySelector(".p4b-command-palette-item-detail"));
        Assert.NotNull(opciones[2].QuerySelector(".p4b-command-palette-item-detail kbd.p4b-kbd"));
        opciones[0].QuerySelector("span")!.ShouldHaveClasses("flex-grow-1", "text-truncate");
    }

    [Fact]
    public async Task ItemTemplate_WithCommandHighlight_HighlightsPaletteQuery()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.ItemTemplate, o => b =>
        {
            b.OpenElement(0, "strong");
            b.OpenComponent<CommandHighlight>(1);
            b.AddComponentParameter(2, nameof(CommandHighlight.Text), o.Titulo);
            b.CloseComponent();
            b.CloseElement();
        }));
        await AbrirAsync(cut);

        Entrada(cut).Input("nueva");

        Assert.Equal("Nueva", Assert.Single(cut.FindAll("strong mark")).TextContent);
        Assert.Equal(4, cut.FindAll("strong").Count);
    }

    // -----------------------------------------------------------------------------------------------------
    // Common parameters and texts
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_ClassStyleAndAttributes_GoToModal()
    {
        ConfigurarJs();

        var cut = Paleta(p => p
            .Add(c => c.Visible, true)
            .Add(c => c.Id, "paleta")
            .Add(c => c.Class, "mi-paleta")
            .AddUnmatched("data-prueba", "paleta")
            .AddUnmatched("aria-label", "Ir a"));

        var modal = cut.Find("[data-prueba=paleta]");
        Assert.Equal("paleta", modal.Id);
        modal.ShouldHaveClasses("modal", "mi-paleta").ShouldHaveNoDuplicateClasses();
        modal.ShouldHaveAria("label", "Ir a");
    }

    [Fact]
    public async Task Render_OwnTexts_ReplaceLocalizedOnes()
    {
        ConfigurarJs();
        var pendiente = new TaskCompletionSource<IEnumerable<CommandGroup<Orden>>>();
        var cut = Paleta(p => p
            .Add(c => c.RecentItems, Recientes)
            .Add(c => c.RecentTitle, "Últimas")
            .Add(c => c.Placeholder, "Ir a…")
            .Add(c => c.AriaLabel, "Ir a")
            .Add(c => c.SearchingText, "Un momento")
            .Add(c => c.CountText, n => $"{n} encontrados"),
            buscar: (_, _) => pendiente.Task);
        await AbrirAsync(cut);

        Assert.Equal("Últimas", cut.Find("[role=group] [role=presentation]").TextContent);
        Assert.Equal("Ir a…", Entrada(cut).GetAttribute("placeholder"));
        Entrada(cut).ShouldHaveAria("label", "Ir a");
        cut.Find(".modal").ShouldHaveAria("label", "Ir a");
        Entrada(cut).Input("x");
        Assert.Equal("Un momento", cut.Find("[role=status]").TextContent);
        await cut.InvokeAsync(() => pendiente.SetResult([new(null, Recientes)]));
        cut.WaitForAssertion(() => Assert.Equal("2 encontrados", cut.Find("[role=status]").TextContent));
    }

    [Fact]
    public async Task Render_OwnNoResultsText_UsesIt()
    {
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.NoResultsText, "Nada por aquí"));
        await AbrirAsync(cut);

        Entrada(cut).Input("nada");

        Assert.Equal("Nada por aquí", cut.Find("[role=status]").TextContent);
    }

    [Fact]
    public async Task Render_InEnglish_UsesLocalizedTexts()
    {
        using var _ = new CulturaDePrueba("en-US");
        ConfigurarJs();
        var cut = Paleta(p => p.Add(c => c.RecentItems, Recientes));
        await AbrirAsync(cut);

        Assert.Equal("Open the command palette", Atajos.Registrations[0].Description);
        cut.Find(".modal").ShouldHaveAria("label", "Command palette");
        Assert.Equal("Search for a page or command…", Entrada(cut).GetAttribute("placeholder"));
        Assert.Equal("Recent", cut.Find("[role=group] [role=presentation]").TextContent);
        Entrada(cut).Input("pág");
        Assert.Equal("4 results", cut.Find("[role=status]").TextContent);
        Entrada(cut).Input("nada");
        Assert.Equal("No results", cut.Find("[role=status]").TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes and lifecycle
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_StaticSsr_RendersNothingAndCallsNoJs()
    {
        UsarStaticSsr();

        var cut = Paleta(p => p.Add(c => c.Visible, true).Add(c => c.RecentItems, Recientes));

        Assert.Equal("", cut.Markup.Trim());
        Assert.Empty(JSInterop.Invocations);
        Assert.Empty(Atajos.Registrations);
    }

    [Fact]
    public void Render_Prerender_ClosedRendersNothingAndCallsNoJs()
    {
        UsarPrerender();

        var cut = Paleta(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(cut.FindAll(".modal"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task Dispose_Open_ReleasesKeyboardAndCancelsSearch()
    {
        var js = ConfigurarJs();
        CancellationToken token = default;
        var pendiente = new TaskCompletionSource<IEnumerable<CommandGroup<Orden>>>();
        var cut = Paleta(buscar: (_, ct) =>
        {
            token = ct;
            return pendiente.Task;
        });
        await AbrirAsync(cut);
        cut.WaitForAssertion(() => Assert.Equal(1, js.Enganches));
        Entrada(cut).Input("pág");

        await DisposeComponentsAsync();

        Assert.True(token.IsCancellationRequested);
        Assert.Equal(1, js.Liberaciones);
        Assert.Empty(Atajos.Registrations);
    }

    // -----------------------------------------------------------------------------------------------------
    // CommandHighlight
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("Nueva página", "PAGINA", "Nueva |[página]")]
    [InlineData("Nueva página", "nue pág", "[Nue]|va |[pág]|ina")]
    [InlineData("Página de inicio", "a", "P|[á]|gin|[a]| de inicio")]
    [InlineData("Diario", "  ", "Diario")]
    [InlineData("Diario", null, "Diario")]
    [InlineData("Diario", "xyz", "Diario")]
    public void Split_Query_MarksMatchesIgnoringCaseAndAccents(string texto, string? consulta, string esperado)
    {
        var partes = CommandHighlight.Split(texto, consulta, CultureInfo.GetCultureInfo("es-ES"));

        Assert.Equal(esperado, string.Join("|", partes.Select(p => p.Match ? $"[{p.Text}]" : p.Text)));
    }

    [Fact]
    public void Split_EmptyText_NoParts()
    {
        Assert.Empty(CommandHighlight.Split("", "a", CultureInfo.InvariantCulture));
        Assert.Empty(CommandHighlight.Split(null, "a", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void CommandHighlight_WithQuery_RendersSpanWithMarks()
    {
        var cut = Render<CommandHighlight>(p => p
            .Add(c => c.Text, "Sincronizar ahora")
            .Add(c => c.Query, "sinc")
            .Add(c => c.Class, "fw-bold")
            .AddUnmatched("data-prueba", "resaltado"));

        cut.MarkupMatches("""<span data-prueba="resaltado" class="fw-bold"><mark class="p4b-command-palette-mark">Sinc</mark>ronizar ahora</span>""");
    }
}
