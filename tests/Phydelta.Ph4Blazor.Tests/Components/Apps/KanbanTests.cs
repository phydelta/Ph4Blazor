using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components.Apps;

public class KanbanTests : Ph4BlazorTestContext
{
    private sealed record Tarjeta(string Titulo);

    private sealed class Etapa(string nombre, params string[] tarjetas)
    {
        public string Nombre { get; } = nombre;

        public List<Tarjeta> Tarjetas { get; } = [.. tarjetas.Select(t => new Tarjeta(t))];
    }

    private readonly Etapa _pendiente = new("Pendiente", "a", "b", "c");
    private readonly Etapa _hecho = new("Hecho", "x");

    private IReadOnlyList<Etapa> Columnas => [_pendiente, _hecho];

    private void ConfigurarJs()
    {
        var modulo = JSInterop.SetupModule(SortableList<Tarjeta>.ModulePath);
        var handle = modulo.SetupModule(SortableList<Tarjeta>.CreateFunction, _ => true);
        handle.SetupVoid(SortableList<Tarjeta>.FocusFunction, _ => true).SetVoidResult();
        handle.SetupVoid(SortableList<Tarjeta>.DisposeFunction).SetVoidResult();
    }

    private IRenderedComponent<Kanban<Etapa, Tarjeta>> Renderizar(
        Action<ComponentParameterCollectionBuilder<Kanban<Etapa, Tarjeta>>>? parametros = null,
        bool js = true)
    {
        if (js)
        {
            ConfigurarJs();
        }

        return Render<Kanban<Etapa, Tarjeta>>(p =>
        {
            p.Add(c => c.Columns, Columnas)
             .Add(c => c.ColumnItems, e => e.Tarjetas)
             .Add(c => c.ColumnTitle, e => e.Nombre)
             .Add(c => c.ItemLabel, t => t.Titulo)
             .Add(c => c.ItemTemplate, t => $"<span class=\"texto\">{t.Titulo}</span>");
            parametros?.Invoke(p);
        });
    }

    private static IElement[] Secciones(IRenderedComponent<Kanban<Etapa, Tarjeta>> cut) => [.. cut.FindAll("section")];

    private static string Textos(IElement seccion) =>
        string.Join(",", seccion.QuerySelectorAll(".texto").Select(e => e.TextContent));

    private static SortableList<Tarjeta> Lista(IRenderedComponent<Kanban<Etapa, Tarjeta>> cut, int columna) =>
        cut.FindComponents<SortableList<Tarjeta>>()[columna].Instance;

    private static string IdLista(IRenderedComponent<Kanban<Etapa, Tarjeta>> cut, int columna) =>
        cut.FindAll("[data-p4b-sortable]")[columna].GetAttribute("data-p4b-sortable")!;

    // -----------------------------------------------------------------------------------------------------
    // Rendering and accessibility
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WithTwoColumns_RendersSectionPerColumnWithCards()
    {
        var cut = Renderizar();

        var secciones = Secciones(cut);
        Assert.Equal(2, secciones.Length);
        Assert.Equal("a,b,c", Textos(secciones[0]));
        Assert.Equal("x", Textos(secciones[1]));
        var tablero = cut.Find("div[role=region]");
        tablero.ShouldHaveClasses("p4b-kanban");
        tablero.ShouldHaveAria("label", "Tablero");
    }

    [Fact]
    public void Render_Section_PointsAriaLabelledbyToColumnTitle()
    {
        var cut = Renderizar();

        foreach (var seccion in Secciones(cut))
        {
            var id = seccion.GetAttribute("aria-labelledby");
            Assert.False(string.IsNullOrEmpty(id));
            var titulo = cut.Find($"#{id}");
            Assert.Equal("h3", titulo.LocalName);
        }

        Assert.StartsWith("Pendiente", cut.FindAll("h3")[0].TextContent.Trim());
        Assert.StartsWith("Hecho", cut.FindAll("h3")[1].TextContent.Trim());
    }

    [Fact]
    public void Render_WithCounter_RendersVisibleNumberAndLocalizedHiddenText()
    {
        var cut = Renderizar();

        var titulo = cut.FindAll("h3")[0];
        var visible = titulo.QuerySelector("[aria-hidden=true]")!;
        Assert.Equal("3", visible.TextContent);
        Assert.Contains("Tarjetas: 3", titulo.TextContent);
        Assert.Contains("Tarjetas: 1", cut.FindAll("h3")[1].TextContent);
    }

    [Fact]
    public void Render_WithEnglishUs_CounterHiddenTextIsTranslated()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Renderizar();

        Assert.Contains("Cards: 3", cut.FindAll("h3")[0].TextContent);
        cut.Find("div[role=region]").ShouldHaveAria("label", "Board");
    }

    [Fact]
    public void Render_WithoutCounter_NoNumberOrHiddenText()
    {
        var cut = Renderizar(p => p.Add(c => c.ShowCount, false));

        var titulo = cut.FindAll("h3")[0];
        Assert.Empty(titulo.QuerySelectorAll("[aria-hidden=true]"));
        Assert.DoesNotContain("Tarjetas", titulo.TextContent);
    }

    [Fact]
    public void Render_WithAriaLabel_ReplacesDefaultName()
    {
        var cut = Renderizar(p => p.Add(c => c.AriaLabel, "Mi tablero"));

        cut.Find("div[role=region]").ShouldHaveAria("label", "Mi tablero");
    }

    [Fact]
    public void Render_WithAriaLabelInAdditionalAttributes_UsesItAsName()
    {
        var cut = Renderizar(p => p.AddUnmatched("aria-label", "Sprint 4"));

        var tablero = cut.Find("div[role=region]");
        tablero.ShouldHaveAria("label", "Sprint 4");
    }

    [Fact]
    public void Render_WithHeaderAndFooterTemplates_RendersThemPerColumn()
    {
        var cut = Renderizar(p => p
            .Add(c => c.ColumnHeaderContent, e => $"<button class=\"nuevo\">+ {e.Nombre}</button>")
            .Add(c => c.ColumnFooterContent, e => $"<span class=\"pie\">Pie {e.Nombre}</span>"));

        Assert.Equal(["+ Pendiente", "+ Hecho"], cut.FindAll(".nuevo").Select(e => e.TextContent));
        Assert.Equal(["Pie Pendiente", "Pie Hecho"], cut.FindAll(".pie").Select(e => e.TextContent));
        Assert.Equal(2, cut.FindAll(".p4b-kanban-column-footer").Count);
    }

    [Fact]
    public void Render_WithoutHeaderAndFooterTemplates_NoContainers()
    {
        var cut = Renderizar();

        Assert.Empty(cut.FindAll(".p4b-kanban-column-footer"));
    }

    [Fact]
    public void Render_WithoutColumnTitle_UsesColumnToString()
    {
        ConfigurarJs();

        var cut = Render<Kanban<string, Tarjeta>>(p => p
            .Add(c => c.Columns, ["Por hacer"])
            .Add(c => c.ColumnItems, _ => new List<Tarjeta> { new("a") })
            .Add(c => c.ItemTemplate, t => $"<i>{t.Titulo}</i>"));

        Assert.StartsWith("Por hacer", cut.Find("h3").TextContent.Trim());
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutDuplicating()
    {
        var cut = Renderizar(p => p.Add(c => c.Class, "mi-tablero p4b-kanban"));

        cut.Find("div[role=region]").ShouldHaveClasses("p4b-kanban", "mi-tablero").ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Render_WithAdditionalAttributes_GoToBoard()
    {
        var cut = Renderizar(p => p.AddUnmatched("data-prueba", "k").Add(c => c.Id, "tablero1"));

        var tablero = cut.Find("[data-prueba=k]");
        Assert.Equal("tablero1", tablero.Id);
        tablero.ShouldHaveRole("region");
    }

    [Fact]
    public void Render_WithoutColumnsOrColumnItems_Throws()
    {
        ConfigurarJs();

        Assert.ThrowsAny<Exception>(() => Render<Kanban<Etapa, Tarjeta>>(p => p
            .Add(c => c.Columns, null!)
            .Add(c => c.ColumnItems, e => e.Tarjetas)
            .Add(c => c.ItemTemplate, t => "x")));
    }

    // -----------------------------------------------------------------------------------------------------
    // Moves
    // -----------------------------------------------------------------------------------------------------

    private async Task<List<KanbanItemMovedEventArgs<Etapa, Tarjeta>>> Mover(
        Func<IRenderedComponent<Kanban<Etapa, Tarjeta>>, Task> accion)
    {
        var eventos = new List<KanbanItemMovedEventArgs<Etapa, Tarjeta>>();
        var cut = Renderizar(p => p.Add(c => c.OnItemMoved, (KanbanItemMovedEventArgs<Etapa, Tarjeta> e) => eventos.Add(e)));
        await accion(cut);
        return eventos;
    }

    [Fact]
    public async Task OnItemMoved_MovingBetweenColumns_RaisesOnceWithColumnsAndIndices()
    {
        var eventos = await Mover(async cut =>
        {
            var origen = Lista(cut, 0);
            Assert.True(await origen.OnDragStart(1));
            await origen.OnDragMove(IdLista(cut, 1), 1);
            await origen.OnDragEnd(commit: true);
        });

        var e = Assert.Single(eventos);
        Assert.Equal("b", e.Item.Titulo);
        Assert.Same(_pendiente, e.FromColumn);
        Assert.Same(_hecho, e.ToColumn);
        Assert.Equal(1, e.OldIndex);
        Assert.Equal(1, e.NewIndex);
        Assert.False(e.IsSameColumn);
    }

    [Fact]
    public async Task OnItemMoved_MovingWithinColumn_RaisesOnceWithSameColumn()
    {
        var eventos = await Mover(async cut =>
        {
            var origen = Lista(cut, 0);
            await origen.OnDragStart(0);
            await origen.OnDragMove(IdLista(cut, 0), 2);
            await origen.OnDragEnd(commit: true);
        });

        var e = Assert.Single(eventos);
        Assert.Equal("a", e.Item.Titulo);
        Assert.Same(_pendiente, e.FromColumn);
        Assert.Same(_pendiente, e.ToColumn);
        Assert.Equal(0, e.OldIndex);
        Assert.Equal(2, e.NewIndex);
        Assert.True(e.IsSameColumn);
    }

    [Fact]
    public async Task OnItemMoved_CardReturnsToPlace_DoesNotRaise()
    {
        var eventos = await Mover(async cut =>
        {
            var origen = Lista(cut, 0);
            await origen.OnDragStart(1);
            await origen.OnDragMove(IdLista(cut, 0), 2);
            await origen.OnDragMove(IdLista(cut, 0), 1);
            await origen.OnDragEnd(commit: true);
        });

        Assert.Empty(eventos);
    }

    [Fact]
    public async Task OnItemMoved_WithoutMoving_DoesNotRaise()
    {
        var eventos = await Mover(async cut =>
        {
            await Lista(cut, 0).OnDragStart(2);
            await Lista(cut, 0).OnDragEnd(commit: true);
        });

        Assert.Empty(eventos);
    }

    [Fact]
    public async Task OnItemMoved_WhenDragCancelled_DoesNotRaise()
    {
        var eventos = await Mover(async cut =>
        {
            var origen = Lista(cut, 0);
            await origen.OnDragStart(0);
            await origen.OnDragMove(IdLista(cut, 1), 0);
            await origen.OnDragEnd(commit: false);
        });

        Assert.Empty(eventos);
    }

    [Fact]
    public async Task OnItemMoved_WithKeyboard_MovesCardWithinColumn()
    {
        var eventos = await Mover(async cut =>
        {
            var origen = Lista(cut, 0);
            await origen.OnItemKeyDown(0, " ", rtl: false);
            await origen.OnItemKeyDown(0, "ArrowDown", rtl: false);
            await origen.OnItemKeyDown(1, "Enter", rtl: false);
        });

        var e = Assert.Single(eventos);
        Assert.Equal("a", e.Item.Titulo);
        Assert.True(e.IsSameColumn);
        Assert.Equal(0, e.OldIndex);
        Assert.Equal(1, e.NewIndex);
    }

    [Fact]
    public async Task Drag_ToOtherColumn_RendersProvisionalPositionThenConsumerAppliesMove()
    {
        var cut = Renderizar(p => p.Add(c => c.OnItemMoved, (KanbanItemMovedEventArgs<Etapa, Tarjeta> e) =>
            e.ApplyTo(e.FromColumn.Tarjetas, e.ToColumn.Tarjetas)));
        var origen = Lista(cut, 0);

        await origen.OnDragStart(0);
        await origen.OnDragMove(IdLista(cut, 1), 0);
        Assert.Equal("a,x", Textos(Secciones(cut)[1]));
        await origen.OnDragEnd(commit: true);

        Assert.Equal(["b", "c"], _pendiente.Tarjetas.Select(t => t.Titulo));
        Assert.Equal(["a", "x"], _hecho.Tarjetas.Select(t => t.Titulo));
        Assert.Equal("b,c", Textos(Secciones(cut)[0]));
        Assert.Equal("a,x", Textos(Secciones(cut)[1]));
    }

    // -----------------------------------------------------------------------------------------------------
    // KanbanItemMovedEventArgs.ApplyTo
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void ApplyTo_SameColumn_ReordersCollection()
    {
        var lista = new List<string> { "a", "b", "c" };
        var e = new KanbanItemMovedEventArgs<string, string>("a", "X", "X", 0, 2, sameColumn: true);

        e.ApplyTo(lista, lista);

        Assert.Equal(["b", "c", "a"], lista);
    }

    [Fact]
    public void ApplyTo_BetweenColumns_RemovesFromSourceAndInsertsIntoTarget()
    {
        var origen = new List<string> { "a", "b", "c" };
        var destino = new List<string> { "x", "y" };
        var e = new KanbanItemMovedEventArgs<string, string>("b", "X", "Y", 1, 1, sameColumn: false);

        e.ApplyTo(origen, destino);

        Assert.Equal(["a", "c"], origen);
        Assert.Equal(["x", "b", "y"], destino);
    }

    [Fact]
    public void ApplyTo_IndexOutOfRange_InsertsAtEnd()
    {
        var origen = new List<string> { "a" };
        var destino = new List<string> { "x" };
        var e = new KanbanItemMovedEventArgs<string, string>("a", "X", "Y", 0, 9, sameColumn: false);

        e.ApplyTo(origen, destino);

        Assert.Equal(["x", "a"], destino);
    }

    [Fact]
    public void ApplyTo_NullCollection_Throws()
    {
        var e = new KanbanItemMovedEventArgs<string, string>("a", "X", "Y", 0, 0, sameColumn: false);

        Assert.Throws<ArgumentNullException>(() => e.ApplyTo(null!, []));
        Assert.Throws<ArgumentNullException>(() => e.ApplyTo([], null!));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_RendersColumnsAndCardsWithoutJs()
    {
        UsarStaticSsr();

        var cut = Renderizar(js: false);

        Assert.Equal("a,b,c", Textos(Secciones(cut)[0]));
        Assert.Contains("Tarjetas: 3", cut.FindAll("h3")[0].TextContent);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Renderizar(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer), js: false);

        Assert.Equal(2, Secciones(cut).Length);
        Assert.Equal("a,b,c", Textos(Secciones(cut)[0]));
        Assert.All(cut.FindAll("[data-p4b-sortable-item]"), e => Assert.Equal("0", e.GetAttribute("tabindex")));
        Assert.Empty(JSInterop.Invocations);
    }
}
