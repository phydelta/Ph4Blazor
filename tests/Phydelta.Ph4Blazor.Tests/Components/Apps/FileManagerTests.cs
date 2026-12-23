using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class FileManagerTests : Ph4BlazorTestContext
{
    private sealed record Entrada(string Nombre, bool Carpeta = false, long? Tamano = null, DateTimeOffset? Fecha = null);

    private static readonly Entrada[] Entradas =
    [
        new("zeta.txt", Tamano: 2_000, Fecha: new(2026, 3, 1, 10, 0, 0, TimeSpan.Zero)),
        new("Docs", Carpeta: true),
        new("alfa.png", Tamano: 500, Fecha: new(2026, 3, 3, 10, 0, 0, TimeSpan.Zero)),
        new("beta.zip", Tamano: 3_000_000, Fecha: new(2026, 3, 2, 10, 0, 0, TimeSpan.Zero)),
        new("Archivos", Carpeta: true),
    ];

    private IRenderedComponent<FileManager<Entrada>> Renderizar(
        Action<ComponentParameterCollectionBuilder<FileManager<Entrada>>>? parametros = null,
        IReadOnlyList<Entrada>? items = null) =>
        Render<FileManager<Entrada>>(p =>
        {
            p.Add(c => c.Items, items ?? Entradas)
             .Add(c => c.ItemName, e => e.Nombre)
             .Add(c => c.ItemIsFolder, e => e.Carpeta)
             .Add(c => c.ItemSize, e => e.Tamano)
             .Add(c => c.ItemModified, e => e.Fecha)
             .Add(c => c.ItemKey, e => e.Nombre);
            parametros?.Invoke(p);
        });

    private static string[] NombresGrid(IRenderedComponent<FileManager<Entrada>> cut) =>
        [.. cut.FindAll(".p4b-file-tile").Select(t => t.QuerySelector(".p4b-file-tile-name")!.TextContent)];

    private static string[] NombresLista(IRenderedComponent<FileManager<Entrada>> cut) =>
        [.. cut.FindAll("tbody tr").Select(t => t.QuerySelector(".p4b-file-name")!.TextContent)];

    private static IElement Cabecera(IRenderedComponent<FileManager<Entrada>> cut, int indice) => cut.FindAll("thead th")[indice];

    private string Icono(RenderFragment fragmento) => Render(fragmento).Markup;

    // -----------------------------------------------------------------------------------------------------
    // General rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_IsRegionWithLocalizedNameAndGridView()
    {
        var cut = Renderizar();

        var region = cut.Find("div[role=region]");
        region.ShouldHaveAria("label", "Archivos").ShouldHaveClasses("p4b-file-manager");
        Assert.NotNull(cut.Find("ul.p4b-file-manager-grid"));
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    public void Render_WithEnglishUs_TextsAreTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar();

        cut.Find("div[role=region]").ShouldHaveAria("label", "Files");
        cut.Find(".btn-group").ShouldHaveAria("label", "View");
        var botones = cut.FindAll(".btn-group button");
        botones[0].ShouldHaveAria("label", "Grid view");
        botones[1].ShouldHaveAria("label", "List view");
    }

    [Fact]
    public void Render_WithAriaLabel_ReplacesDefaultName()
    {
        var cut = Renderizar(p => p.Add(c => c.AriaLabel, "Mis ficheros"));

        cut.Find("div[role=region]").ShouldHaveAria("label", "Mis ficheros");
    }

    [Fact]
    public void Render_WithAriaLabelInAdditionalAttributes_UsesItAsName()
    {
        var cut = Renderizar(p => p.AddUnmatched("aria-label", "Carpeta raíz"));

        cut.Find("div[role=region]").ShouldHaveAria("label", "Carpeta raíz");
    }

    [Fact]
    public void Render_WithClassAndAdditionalAttributes_MergesWithoutDuplicating()
    {
        var cut = Renderizar(p => p.Add(c => c.Class, "mio p4b-file-manager").AddUnmatched("data-prueba", "f"));

        cut.Find("[data-prueba=f]").ShouldHaveClasses("p4b-file-manager", "mio").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithoutItemsOrItemName_Throws()
    {
        Assert.ThrowsAny<Exception>(() => Render<FileManager<Entrada>>(p => p
            .Add(c => c.Items, null!).Add(c => c.ItemName, e => e.Nombre)));
    }

    [Fact]
    public void Render_WithToolbarContent_RendersInToolbar()
    {
        var cut = Renderizar(p => p.Add(c => c.ToolbarContent, "<button id=\"subir\">Subir</button>"));

        Assert.Equal("Subir", cut.Find(".d-flex.flex-grow-1 #subir").TextContent);
    }

    [Fact]
    public void Render_WithoutViewSelectorOrToolbar_NoToolbar()
    {
        var cut = Renderizar(p => p.Add(c => c.ShowViewToggle, false));

        Assert.Empty(cut.FindAll(".btn-group"));
        Assert.Empty(cut.FindAll(".mb-3.flex-wrap"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Views
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Grid_RendersFoldersFirstSortedByName()
    {
        var cut = Renderizar();

        Assert.Equal(["Archivos", "Docs", "alfa.png", "beta.zip", "zeta.txt"], NombresGrid(cut));
    }

    [Fact]
    public void Render_Grid_RendersFolderDetailAndSize()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Renderizar();

        var detalles = cut.FindAll(".p4b-file-tile").Select(t => t.QuerySelector(".small")!.TextContent).ToArray();
        Assert.Equal(["Carpeta", "Carpeta", "500 B", "2,9 MB", "2 KB"], detalles);
    }

    [Fact]
    public void Render_List_RendersTableWithThreeColumnsAndRows()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        Assert.Empty(cut.FindAll("ul.p4b-file-manager-grid"));
        Assert.Equal(["Nombre", "Tamaño", "Modificado"], cut.FindAll("thead th").Select(t => t.TextContent.Trim().TrimEnd('↑', '↓')));
        Assert.All(cut.FindAll("thead th"), t => Assert.Equal("col", t.GetAttribute("scope")));
        Assert.Equal(["Archivos", "Docs", "alfa.png", "beta.zip", "zeta.txt"], NombresLista(cut));
    }

    [Fact]
    public void Render_List_RendersSizeAndDateWithCultureAndNothingForFolders()
    {
        using var _ = new CulturaDePrueba("es-ES");

        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        var filas = cut.FindAll("tbody tr");
        Assert.Equal("", filas[0].QuerySelectorAll("td")[^2].TextContent.Trim());
        Assert.Equal("500 B", filas[2].QuerySelectorAll("td")[^2].TextContent.Trim());
        var tiempo = filas[2].QuerySelector("time")!;
        Assert.Equal("2026-03-03T10:00:00.0000000+00:00", tiempo.GetAttribute("datetime"));
        Assert.Equal("3/3/2026 10:00", tiempo.TextContent);
        Assert.Empty(filas[0].QuerySelectorAll("time"));
    }

    [Fact]
    public void Render_WithCustomHeaderTexts_ReplaceLocalizedOnes()
    {
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List)
            .Add(c => c.NameText, "Fichero").Add(c => c.SizeText, "Peso").Add(c => c.ModifiedText, "Cambiado"));

        Assert.Equal(["Fichero", "Peso", "Cambiado"], cut.FindAll("thead th").Select(t => t.TextContent.Trim().TrimEnd('↑', '↓')));
    }

    [Fact]
    public void Render_WithFolderText_ReplacesFolderDetailInGrid()
    {
        var cut = Renderizar(p => p.Add(c => c.FolderText, "Directorio"));

        var detalles = cut.FindAll(".p4b-file-tile").Select(t => t.QuerySelector(".small")!.TextContent).ToArray();
        Assert.Equal(["Directorio", "Directorio"], detalles.Take(2));
    }

    [Fact]
    public void Render_SortableWithEqualNames_KeepsItemOrder()
    {
        Entrada[] items =
        [
            new("mismo.txt", Tamano: 3),
            new("mismo.txt", Tamano: 1),
            new("mismo.txt", Tamano: 2),
        ];

        var cut = Render<FileManager<Entrada>>(p => p
            .Add(c => c.Items, items)
            .Add(c => c.ItemName, e => e.Nombre)
            .Add(c => c.ItemSize, e => e.Tamano)
            .Add(c => c.Sortable, true));

        var detalles = cut.FindAll(".p4b-file-tile").Select(t => t.QuerySelector(".small")!.TextContent).ToArray();
        Assert.Equal(["3 B", "1 B", "2 B"], detalles);
    }

    [Fact]
    public void Render_WithModifiedFormatter_UsesItForDate()
    {
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.ModifiedFormatter, f => $"d{f.Day}"));

        Assert.Equal("d3", cut.FindAll("tbody tr")[2].QuerySelector("time")!.TextContent);
    }

    [Fact]
    public void Render_ViewButtons_MarkActiveWithAriaPressed()
    {
        var rejilla = Renderizar();
        var botones = rejilla.FindAll(".btn-group button");
        botones[0].ShouldHaveAria("pressed", "true").ShouldHaveClasses("active");
        botones[1].ShouldHaveAria("pressed", "false").ShouldNotHaveClasses("active");
        botones[0].ShouldHaveAria("label", "Vista de cuadrícula");
        rejilla.Find(".btn-group").ShouldHaveRole("group").ShouldHaveAria("label", "Vista");

        var lista = Renderizar(p => p.Add(c => c.View, FileManagerView.List));
        lista.FindAll(".btn-group button")[1].ShouldHaveAria("pressed", "true");
    }

    [Fact]
    public void Render_WithCustomViewLabels_UsesThem()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ViewLabel, "Modo").Add(c => c.GridViewLabel, "Iconos").Add(c => c.ListViewLabel, "Detalles"));

        cut.Find(".btn-group").ShouldHaveAria("label", "Modo");
        Assert.Equal(["Iconos", "Detalles"], cut.FindAll(".btn-group button").Select(b => b.GetAttribute("aria-label")));
    }

    [Fact]
    public void Click_OnListButton_ChangesViewAndNotifiesViewChanged()
    {
        var vistas = new List<FileManagerView>();
        var cut = Renderizar(p => p.Add(c => c.ViewChanged, (FileManagerView v) => vistas.Add(v)));

        cut.FindAll(".btn-group button")[1].Click();

        Assert.Equal([FileManagerView.List], vistas);
        Assert.NotNull(cut.Find("table"));
        cut.FindAll(".btn-group button")[1].ShouldHaveAria("pressed", "true");
        cut.FindAll(".btn-group button")[0].Click();
        Assert.Equal([FileManagerView.List, FileManagerView.Grid], vistas);
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    public void Click_OnAlreadyActiveView_DoesNotNotify()
    {
        var veces = 0;
        var cut = Renderizar(p => p.Add(c => c.ViewChanged, (FileManagerView _) => veces++));

        cut.FindAll(".btn-group button")[0].Click();

        Assert.Equal(0, veces);
    }

    // -----------------------------------------------------------------------------------------------------
    // Sorting
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_List_NameColumnMarkedAscendingWithAriaSort()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        Cabecera(cut, 0).ShouldHaveAria("sort", "ascending");
        Assert.False(Cabecera(cut, 1).HasAttribute("aria-sort"));
        Assert.False(Cabecera(cut, 2).HasAttribute("aria-sort"));
        Assert.Equal("↑", Cabecera(cut, 0).QuerySelector("[aria-hidden=true]")!.TextContent);
    }

    [Fact]
    public void Click_OnNameHeader_InvertsDirectionAndFoldersStillFirst()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        Cabecera(cut, 0).QuerySelector("button")!.Click();

        Cabecera(cut, 0).ShouldHaveAria("sort", "descending");
        Assert.Equal("↓", Cabecera(cut, 0).QuerySelector("[aria-hidden=true]")!.TextContent);
        Assert.Equal(["Docs", "Archivos", "zeta.txt", "beta.zip", "alfa.png"], NombresLista(cut));
    }

    [Fact]
    public void Click_OnSizeHeader_SortsAscendingAndDescendingOnRepeat()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        Cabecera(cut, 1).QuerySelector("button")!.Click();
        Cabecera(cut, 1).ShouldHaveAria("sort", "ascending");
        Assert.False(Cabecera(cut, 0).HasAttribute("aria-sort"));
        Assert.Equal(["Archivos", "Docs", "alfa.png", "zeta.txt", "beta.zip"], NombresLista(cut));

        Cabecera(cut, 1).QuerySelector("button")!.Click();
        Cabecera(cut, 1).ShouldHaveAria("sort", "descending");
        Assert.Equal(["Docs", "Archivos", "beta.zip", "zeta.txt", "alfa.png"], NombresLista(cut));
    }

    [Fact]
    public void Click_OnDateHeader_SortsByModificationDate()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        Cabecera(cut, 2).QuerySelector("button")!.Click();

        Cabecera(cut, 2).ShouldHaveAria("sort", "ascending");
        Assert.Equal(["Archivos", "Docs", "zeta.txt", "beta.zip", "alfa.png"], NombresLista(cut));
    }

    [Fact]
    public void Click_OnColumnChange_BecomesAscendingAgain()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        Cabecera(cut, 0).QuerySelector("button")!.Click();
        Cabecera(cut, 1).QuerySelector("button")!.Click();

        Cabecera(cut, 1).ShouldHaveAria("sort", "ascending");
    }

    [Fact]
    public void Render_WithSortableFalse_KeepsInputOrderAndNoSortButtons()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List).Add(c => c.Sortable, false));

        Assert.Equal(["zeta.txt", "Docs", "alfa.png", "beta.zip", "Archivos"], NombresLista(cut));
        Assert.Empty(cut.FindAll("thead button"));
        Assert.Empty(cut.FindAll("[aria-sort]"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Icons
    // -----------------------------------------------------------------------------------------------------

    private static string IconoDe(IRenderedComponent<FileManager<Entrada>> cut, string nombre) =>
        cut.FindAll(".p4b-file-tile").Single(t => t.QuerySelector(".p4b-file-tile-name")!.TextContent == nombre)
            .QuerySelector(".p4b-file-tile-icon")!.InnerHtml;

    [Fact]
    public void Render_Icons_DependOnExtensionAndType()
    {
        var entradas = new Entrada[]
        {
            new("Carpeta", Carpeta: true), new("foto.PNG"), new("otra.jpg"), new("peli.mp4"), new("tema.mp3"),
            new("todo.zip"), new("codigo.cs"), new("notas.txt"), new("raro.xyz"), new("sinextension"),
        };

        var cut = Renderizar(items: entradas);

        Assert.Equal(Icono(AppIcons.Folder), IconoDe(cut, "Carpeta"));
        Assert.Equal(Icono(AppIcons.Image), IconoDe(cut, "foto.PNG"));
        Assert.Equal(IconoDe(cut, "foto.PNG"), IconoDe(cut, "otra.jpg"));
        Assert.Equal(Icono(AppIcons.Film), IconoDe(cut, "peli.mp4"));
        Assert.Equal(Icono(AppIcons.Music), IconoDe(cut, "tema.mp3"));
        Assert.Equal(Icono(AppIcons.Archive), IconoDe(cut, "todo.zip"));
        Assert.Equal(Icono(AppIcons.Code), IconoDe(cut, "codigo.cs"));
        Assert.Equal(Icono(AppIcons.FileText), IconoDe(cut, "notas.txt"));
        Assert.Equal(Icono(AppIcons.File), IconoDe(cut, "raro.xyz"));
        Assert.Equal(Icono(AppIcons.File), IconoDe(cut, "sinextension"));
        var distintos = new[] { "Carpeta", "foto.PNG", "peli.mp4", "tema.mp3", "todo.zip", "codigo.cs", "notas.txt", "raro.xyz" }
            .Select(n => IconoDe(cut, n)).Distinct().Count();
        Assert.Equal(8, distintos);
    }

    [Fact]
    public void Render_WithItemIcon_ReplacesDefaultIcon()
    {
        var cut = Renderizar(p => p.Add(c => c.ItemIcon, e => $"<i class=\"mio\">{e.Nombre}</i>"));

        Assert.Equal(5, cut.FindAll(".p4b-file-tile-icon .mio").Count);
        Assert.Empty(cut.FindAll(".p4b-file-tile-icon svg"));
    }

    [Fact]
    public void Render_List_AlsoRendersIconByType()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List));

        var iconos = cut.FindAll("tbody tr").Select(t => t.QuerySelector("span > span")!.InnerHtml).ToArray();
        Assert.Equal(Icono(AppIcons.Folder), iconos[0]);
        Assert.Equal(Icono(AppIcons.Image), iconos[2]);
    }

    // -----------------------------------------------------------------------------------------------------
    // Selection
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Grid_WithoutSelectableHasNoCheckboxes()
    {
        var cut = Renderizar();

        Assert.Empty(cut.FindAll("input[type=checkbox]"));
    }

    [Fact]
    public void Change_OnGrid_NotifiesIndividualSelection()
    {
        IReadOnlyCollection<Entrada>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.Selectable, true)
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Entrada> s) => seleccion = s));

        var casillas = cut.FindAll(".p4b-file-tile-check");
        Assert.Equal(5, casillas.Count);
        casillas[0].ShouldHaveAria("label", "Seleccionar Archivos");
        casillas[2].Change(true);

        Assert.Equal([Entradas[2]], seleccion);
    }

    [Fact]
    public void Render_WithSelectedItems_MarksCheckboxesAndItems()
    {
        var cut = Renderizar(p => p.Add(c => c.Selectable, true).Add(c => c.SelectedItems, [Entradas[2]]));

        var fichas = cut.FindAll(".p4b-file-tile");
        fichas[2].ShouldHaveClasses("p4b-file-tile-selected");
        fichas[0].ShouldNotHaveClasses("p4b-file-tile-selected");
        Assert.True(cut.FindAll(".p4b-file-tile-check")[2].HasAttribute("checked"));
    }

    [Fact]
    public void Change_OnList_SelectsOneAndAll()
    {
        IReadOnlyCollection<Entrada>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.Selectable, true)
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Entrada> s) => seleccion = s));

        var casillas = cut.FindAll("input[type=checkbox]");
        Assert.Equal(6, casillas.Count);
        casillas[0].ShouldHaveAria("label", "Seleccionar todo");
        casillas[1].ShouldHaveAria("label", "Seleccionar Archivos");

        casillas[3].Change(true);
        Assert.Equal([Entradas[2]], seleccion);

        cut.FindAll("input[type=checkbox]")[0].Change(true);
        Assert.Equal(5, seleccion!.Count);
    }

    [Fact]
    public void Change_UncheckAllOnList_NotifiesEmptySelection()
    {
        IReadOnlyCollection<Entrada>? seleccion = null;
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.Selectable, true).Add(c => c.SelectedItems, Entradas)
            .Add(c => c.SelectedItemsChanged, (IReadOnlyCollection<Entrada> s) => seleccion = s));

        var todos = cut.FindAll("input[type=checkbox]")[0];
        Assert.True(todos.HasAttribute("checked"));
        todos.Change(false);

        Assert.Empty(seleccion!);
    }

    [Fact]
    public void Render_ListWithSelectAllLabel_UsesCustomText()
    {
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.Selectable, true).Add(c => c.SelectAllLabel, "Todos"));

        cut.Find("thead input[type=checkbox]").ShouldHaveAria("label", "Todos");
    }

    [Fact]
    public void Render_SelectedList_MarksRowWithTableActive()
    {
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.Selectable, true).Add(c => c.SelectedItems, [Entradas[2]]));

        cut.FindAll("tbody tr")[2].ShouldHaveClasses("table-active");
        cut.FindAll("tbody tr")[0].ShouldNotHaveClasses("table-active");
    }

    // -----------------------------------------------------------------------------------------------------
    // Open
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Click_WithOnItemOpen_RendersButtonsThatOpenItem()
    {
        var abiertos = new List<Entrada>();
        var cut = Renderizar(p => p.Add(c => c.OnItemOpen, (Entrada e) => abiertos.Add(e)));

        var botones = cut.FindAll("button.p4b-file-tile-name");
        Assert.Equal(5, botones.Count);
        Assert.Equal("button", botones[0].GetAttribute("type"));
        botones[1].Click();

        Assert.Equal([Entradas[1]], abiertos);
    }

    [Fact]
    public void Click_OnListWithOnItemOpen_OpensItem()
    {
        var abiertos = new List<Entrada>();
        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.OnItemOpen, (Entrada e) => abiertos.Add(e)));

        cut.FindAll("button.p4b-file-name")[2].Click();

        Assert.Equal([Entradas[2]], abiertos);
    }

    [Fact]
    public void Render_WithItemHref_RendersLinksAndUsesThemBeforeButton()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ItemHref, e => $"/f/{e.Nombre}").Add(c => c.OnItemOpen, (Entrada _) => { }));

        var enlaces = cut.FindAll("a.p4b-file-tile-name");
        Assert.Equal(5, enlaces.Count);
        Assert.Equal("/f/Archivos", enlaces[0].GetAttribute("href"));
        Assert.Empty(cut.FindAll("button.p4b-file-tile-name"));
    }

    [Fact]
    public void Render_WithItemHrefInList_RendersLinks()
    {
        var cut = Renderizar(p => p.Add(c => c.View, FileManagerView.List).Add(c => c.ItemHref, e => $"/f/{e.Nombre}"));

        Assert.Equal(5, cut.FindAll("a.p4b-file-name").Count);
    }

    [Fact]
    public void Render_WithoutHrefOrOnItemOpen_RendersNameAsText()
    {
        var cut = Renderizar();

        Assert.Equal(5, cut.FindAll("span.p4b-file-tile-name").Count);
        Assert.Empty(cut.FindAll("a.p4b-file-tile-name, button.p4b-file-tile-name"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Empty folder
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithoutItems_RendersDefaultTextAndNoGridOrTable()
    {
        var cut = Renderizar(items: []);

        Assert.Equal("Esta carpeta está vacía", cut.Find(".text-center").TextContent);
        Assert.Empty(cut.FindAll("ul.p4b-file-manager-grid, table"));
        Assert.Equal(2, cut.FindAll(".btn-group button").Count);
    }

    [Fact]
    public void Render_WithoutItemsInEnglishUs_TextIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar(items: []);

        Assert.Equal("This folder is empty", cut.Find(".text-center").TextContent);
    }

    [Fact]
    public void Render_WithoutItemsAndEmptyText_UsesCustomText()
    {
        var cut = Renderizar(p => p.Add(c => c.EmptyText, "Nada por aquí"), items: []);

        Assert.Equal("Nada por aquí", cut.Find(".text-center").TextContent);
    }

    [Fact]
    public void Render_WithoutItemsAndEmptyContent_ContentWinsOverText()
    {
        var cut = Renderizar(p => p
            .Add(c => c.EmptyText, "texto").Add(c => c.EmptyContent, "<em id=\"vacio\">Arrastra aquí</em>"), items: []);

        Assert.Equal("Arrastra aquí", cut.Find(".text-center #vacio").TextContent);
        Assert.DoesNotContain("texto", cut.Find(".text-center").TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_DisablesControlsWithEventsAndKeepsLinks()
    {
        UsarStaticSsr();

        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.Selectable, true)
            .Add(c => c.OnItemOpen, (Entrada _) => { })
            .Add(c => c.ItemHref, e => e.Carpeta ? $"/f/{e.Nombre}" : null));

        Assert.All(cut.FindAll(".btn-group button"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.All(cut.FindAll("input[type=checkbox]"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.All(cut.FindAll("thead button"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.All(cut.FindAll("button.p4b-file-name"), b => Assert.True(b.HasAttribute("disabled")));
        var enlaces = cut.FindAll("a.p4b-file-name");
        Assert.Equal(2, enlaces.Count);
        Assert.All(enlaces, a => Assert.False(a.HasAttribute("disabled")));
    }

    [Fact]
    public void StaticSsr_Grid_DisablesOpenButtons()
    {
        UsarStaticSsr();

        var cut = Renderizar(p => p.Add(c => c.OnItemOpen, (Entrada _) => { }));

        Assert.All(cut.FindAll("button.p4b-file-tile-name"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveAndNothingDisabled()
    {
        UsarPrerender();

        var cut = Renderizar(p => p
            .Add(c => c.View, FileManagerView.List).Add(c => c.Selectable, true)
            .Add(c => c.OnItemOpen, (Entrada _) => { })
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(cut.FindAll("[disabled]"));
        Assert.Equal(5, cut.FindAll("button.p4b-file-name").Count);
        Assert.Empty(JSInterop.Invocations);
    }

    // -----------------------------------------------------------------------------------------------------
    // FileSizes (internal) through the component
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(-5L, "0 B")]
    [InlineData(1023L, "1023 B")]
    [InlineData(1024L, "1 KB")]
    [InlineData(1_048_576L, "1 MB")]
    [InlineData(10_485_760L, "10 MB")]
    [InlineData(1_099_511_627_776L, "1 TB")]
    public void FileSizes_Format_UsesExpectedUnitAndDecimals(long bytes, string esperado)
    {
        Assert.Equal(esperado, FileSizes.Format(bytes, System.Globalization.CultureInfo.GetCultureInfo("es-ES")));
    }

    [Theory]
    [InlineData("es-ES")]
    [InlineData("en-US")]
    public void FileSizes_Format_RoundingReaching1024MovesUnitUp(string cultura)
    {
        var c = System.Globalization.CultureInfo.GetCultureInfo(cultura);

        Assert.Equal("1 MB", FileSizes.Format(1_048_575, c));
        Assert.Equal("1 MB", FileSizes.Format(1_048_576, c));
        Assert.Equal("1023 B", FileSizes.Format(1023, c));
        Assert.Equal("10 KB", FileSizes.Format(10_239, c));
    }
}
