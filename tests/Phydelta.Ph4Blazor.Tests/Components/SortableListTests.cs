using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class SortableListTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop _modulo = default!;
    private BunitJSModuleInterop _handle = default!;

    // SortableList module: create (object with focus and dispose).
    private void ConfigurarJs()
    {
        _modulo = JSInterop.SetupModule(SortableList<string>.ModulePath);
        _handle = _modulo.SetupModule(SortableList<string>.CreateFunction, _ => true);
        _handle.SetupVoid(SortableList<string>.FocusFunction, _ => true).SetVoidResult();
        _handle.SetupVoid(SortableList<string>.DisposeFunction).SetVoidResult();
    }

    private IRenderedComponent<SortableDePrueba> Renderizar(Action<ComponentParameterCollectionBuilder<SortableDePrueba>>? parametros = null)
    {
        ConfigurarJs();
        return Render<SortableDePrueba>(p => parametros?.Invoke(p));
    }

    private static IElement ListaA(IRenderedComponent<SortableDePrueba> cut) => cut.Find("[data-prueba=a]");

    private static IElement ListaB(IRenderedComponent<SortableDePrueba> cut) => cut.Find("[data-prueba=b]");

    private static IElement[] Elementos(IElement lista) => [.. lista.Children.Where(e => e.HasAttribute("data-p4b-sortable-item"))];

    // Visible texts in order (hidden ones with aria-hidden also appear, in square brackets).
    private static string Orden(IElement lista) => string.Join(",", Elementos(lista).Select(e =>
        e.GetAttribute("aria-hidden") == "true" ? $"[{e.QuerySelector(".texto")!.TextContent}]" : e.QuerySelector(".texto")!.TextContent));

    private static string Aviso(IRenderedComponent<SortableDePrueba> cut, string prueba = "a") =>
        cut.Find($"[data-prueba={prueba}] ~ [aria-live]").TextContent;

    private int UltimoFoco()
    {
        var llamadas = _handle.Invocations[SortableList<string>.FocusFunction];
        Assert.NotEmpty(llamadas);
        return (int)llamadas[^1].Arguments[0]!;
    }

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersAccessibleListWithFocusableItems()
    {
        var cut = Renderizar();

        var lista = ListaA(cut);
        Assert.Equal("p4b-sortable p4b-sortable-vertical", lista.GetAttribute("class"));
        lista.ShouldHaveRole("list");
        lista.ShouldHaveAria("label", "Uno");
        Assert.Equal("g", lista.GetAttribute("data-p4b-sortable-group"));
        Assert.StartsWith("p4b-sortable-", lista.GetAttribute("data-p4b-sortable"), StringComparison.Ordinal);
        Assert.False(lista.HasAttribute("data-p4b-sortable-disabled"));
        Assert.False(lista.HasAttribute("data-p4b-sortable-horizontal"));

        var elementos = Elementos(lista);
        Assert.Equal("a,b,c", Orden(lista));
        var instrucciones = cut.Find("[data-prueba=a] + div");
        Assert.Equal("visually-hidden", instrucciones.GetAttribute("class"));
        Assert.Equal(
            "Pulsa Espacio para mover el elemento. Después, usa las flechas para cambiarlo de posición, Espacio para soltarlo y Escape para cancelar.",
            instrucciones.TextContent);
        Assert.All(elementos, e =>
        {
            e.ShouldHaveRole("listitem");
            Assert.Equal("p4b-sortable-item p4b-sortable-item-draggable", e.GetAttribute("class"));
            Assert.Equal("0", e.GetAttribute("tabindex"));
            Assert.True(e.HasAttribute("data-p4b-sortable-focus"));
            e.ShouldHaveAria("roledescription", "elemento ordenable");
            e.ShouldHaveAria("describedby", instrucciones.Id!);
            e.ShouldNotHaveAria("disabled");
        });

        var region = cut.Find("[data-prueba=a] ~ [aria-live]");
        Assert.Equal("assertive", region.GetAttribute("aria-live"));
        Assert.Equal("true", region.GetAttribute("aria-atomic"));
        Assert.Equal("visually-hidden", region.GetAttribute("class"));
        Assert.Equal("", region.TextContent);
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_CombinesWithGeneratedClasses()
    {
        var cut = Renderizar(p => p
            .Add(c => c.Clase, "border p4b-sortable")
            .Add(c => c.Estilo, "min-height: 4rem")
            .Add(c => c.ItemClass, "mb-3 p4b-sortable-item"));

        var lista = ListaA(cut);
        lista.ShouldHaveClasses("p4b-sortable", "p4b-sortable-vertical", "border");
        lista.ShouldHaveNoDuplicateClasses();
        Assert.Equal("min-height: 4rem", lista.GetAttribute("style"));
        Assert.Equal("a", lista.GetAttribute("data-prueba"));
        Assert.All(Elementos(lista), e =>
        {
            e.ShouldHaveClasses("p4b-sortable-item", "p4b-sortable-item-draggable", "mb-3");
            e.ShouldHaveNoDuplicateClasses();
        });
    }

    [Fact]
    public void Render_WithoutLabel_RespectsAttributesAriaLabel()
    {
        ConfigurarJs();

        var cut = Render<SortableList<string>>(p => p
            .Add(c => c.Items, ["uno"])
            .Add(c => c.ItemTemplate, s => b => b.AddContent(0, s))
            .AddUnmatched("aria-label", "Mi lista"));

        cut.Find("[role=list]").ShouldHaveAria("label", "Mi lista");
    }

    [Fact]
    public void Render_EmptyAndHorizontalList_AddsClassesAndAttribute()
    {
        ConfigurarJs();

        var cut = Render<SortableList<string>>(p => p
            .Add(c => c.Items, [])
            .Add(c => c.Orientation, Orientation.Horizontal)
            .Add(c => c.ItemTemplate, s => b => b.AddContent(0, s)));

        var lista = cut.Find("[role=list]");
        Assert.Equal("p4b-sortable p4b-sortable-horizontal p4b-sortable-empty", lista.GetAttribute("class"));
        Assert.True(lista.HasAttribute("data-p4b-sortable-horizontal"));
        Assert.Null(lista.GetAttribute("data-p4b-sortable-group"));
        Assert.Empty(lista.Children);
    }

    [Fact]
    public void Render_ItemDisabled_NotFocusableAndHasAriaDisabled()
    {
        var cut = Renderizar(p => p.Add(c => c.Deshabilitados, ["b"]));

        var b = Elementos(ListaA(cut))[1];
        Assert.Equal("p4b-sortable-item", b.GetAttribute("class"));
        Assert.Null(b.GetAttribute("tabindex"));
        Assert.False(b.HasAttribute("data-p4b-sortable-focus"));
        Assert.True(b.HasAttribute("data-p4b-sortable-disabled"));
        b.ShouldHaveAria("disabled", "true");
        b.ShouldNotHaveAria("roledescription");
    }

    [Fact]
    public async Task Render_DisabledList_NoFocusOrDrag()
    {
        var cut = Renderizar(p => p.Add(c => c.DisabledA, true));

        var lista = ListaA(cut);
        Assert.True(lista.HasAttribute("data-p4b-sortable-disabled"));
        Assert.All(Elementos(lista), e => Assert.Null(e.GetAttribute("tabindex")));

        Assert.False(await cut.Instance.ListaA.OnDragStart(0));
        await cut.Instance.ListaA.OnItemKeyDown(0, " ", rtl: false);
        Assert.Empty(cut.Instance.Eventos);
    }

    [Fact]
    public void Render_WithHandle_HandleIsFocusableButItemIsNot()
    {
        var cut = Renderizar(p => p.Add(c => c.Handle, true).Add(c => c.ConAsa, true));

        var lista = ListaA(cut);
        Assert.True(lista.HasAttribute("data-p4b-sortable-handles"));
        var elemento = Elementos(lista)[0];
        Assert.Equal("p4b-sortable-item", elemento.GetAttribute("class"));
        Assert.Null(elemento.GetAttribute("tabindex"));
        Assert.False(elemento.HasAttribute("data-p4b-sortable-focus"));

        var asa = elemento.QuerySelector("button")!;
        Assert.Equal("button", asa.GetAttribute("type"));
        Assert.Equal("p4b-sortable-handle text-body-tertiary", asa.GetAttribute("class"));
        Assert.True(asa.HasAttribute("data-p4b-sortable-handle"));
        Assert.True(asa.HasAttribute("data-p4b-sortable-focus"));
        asa.ShouldHaveAria("label", "Arrastrar para reordenar");
        asa.ShouldHaveAria("roledescription", "elemento ordenable");
        asa.ShouldHaveAria("describedby", cut.Find("[data-prueba=a] + div").Id!);
        Assert.NotNull(asa.QuerySelector("svg[aria-hidden=true]"));
    }

    [Fact]
    public void Render_HandleInListWithoutHandle_IsDecorative()
    {
        var cut = Renderizar(p => p.Add(c => c.ConAsa, true));

        var asa = Elementos(ListaA(cut))[0].QuerySelector(".p4b-sortable-handle")!;
        Assert.Equal("SPAN", asa.TagName);
        Assert.Equal("p4b-sortable-handle p4b-sortable-handle-static text-body-tertiary", asa.GetAttribute("class"));
        Assert.Equal("true", asa.GetAttribute("aria-hidden"));
        Assert.False(asa.HasAttribute("data-p4b-sortable-handle"));
    }

    [Fact]
    public void Render_HandleOfDisabledItem_IsDecorative()
    {
        var cut = Renderizar(p => p.Add(c => c.Handle, true).Add(c => c.ConAsa, true).Add(c => c.Deshabilitados, ["a"]));

        var elementos = Elementos(ListaA(cut));
        Assert.Equal("SPAN", elementos[0].QuerySelector(".p4b-sortable-handle")!.TagName);
        Assert.Equal("BUTTON", elementos[1].QuerySelector(".p4b-sortable-handle")!.TagName);
    }

    [Fact]
    public void SortableHandle_WithClassAttributesAndContent_CombinesThem()
    {
        ConfigurarJs();

        var cut = Render<SortableList<string>>(p => p
            .Add(c => c.Items, ["uno"])
            .Add(c => c.Handle, true)
            .Add(c => c.ItemTemplate, s => b =>
            {
                b.OpenComponent<SortableHandle>(0);
                b.AddComponentParameter(1, nameof(SortableHandle.Class), "me-2 p4b-sortable-handle");
                b.AddComponentParameter(2, nameof(SortableHandle.AriaLabel), "Mover el paso");
                b.AddComponentParameter(3, "data-x", "1");
                b.AddComponentParameter(4, nameof(SortableHandle.ChildContent), (RenderFragment)(h => h.AddContent(0, "≡")));
                b.CloseComponent();
            }));

        var asa = cut.Find("button");
        asa.ShouldHaveClasses("p4b-sortable-handle", "text-body-tertiary", "me-2");
        asa.ShouldHaveNoDuplicateClasses();
        asa.ShouldHaveAria("label", "Mover el paso");
        Assert.Equal("1", asa.GetAttribute("data-x"));
        Assert.Equal("≡", asa.TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // JavaScript
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void FirstRender_Interactive_ConnectsModuleWithProviderClasses()
    {
        var cut = Renderizar(p => p.Add(c => c.ConB, false));

        var create = Assert.Single(_modulo.Invocations[SortableList<string>.CreateFunction]);
        Assert.IsType<ElementReference>(create.Arguments[0]);
        var opciones = Assert.IsType<Dictionary<string, object?>>(create.Arguments[2]);
        Assert.Equal(100, opciones["touchDelay"]);
        Assert.Equal("p4b-sortable-mirror", opciones["mirrorClass"]);
        Assert.Equal("p4b-sortable-dragging", opciones["draggingClass"]);

        cut.Render();
        Assert.Single(_modulo.Invocations[SortableList<string>.CreateFunction]);
    }

    [Fact]
    public async Task Dispose_ReleasesModuleAndHandle()
    {
        var cut = Renderizar(p => p.Add(c => c.ConB, false));

        await cut.Instance.ListaA.DisposeAsync();

        Assert.Single(_handle.Invocations[SortableList<string>.DisposeFunction]);
    }

    [Fact]
    public async Task Dispose_DuringDrag_EndsWithoutEvents()
    {
        var cut = Renderizar();
        await cut.Instance.ListaA.OnDragStart(0);
        await cut.Instance.ListaA.OnDragMove(ListaB(cut).GetAttribute("data-p4b-sortable")!, 0);

        cut.Render(p => p.Add(c => c.ConB, false));

        Assert.Equal("a,b,c", Orden(ListaA(cut)));
        await cut.Instance.ListaA.OnDragEnd(commit: true);
        Assert.Equal(["A.start a 0→0"], cut.Instance.Eventos);
        Assert.Equal(["x", "y"], cut.Instance.B);
    }

    [Fact]
    public void StaticSsr_RendersListWithoutFocusInstructionsOrJs()
    {
        UsarStaticSsr();

        var cut = Render<SortableDePrueba>(p => p.Add(c => c.Handle, true).Add(c => c.ConAsa, true));

        var lista = ListaA(cut);
        Assert.Equal("a,b,c", Orden(lista));
        Assert.True(lista.HasAttribute("data-p4b-sortable-disabled"));
        Assert.All(Elementos(lista), e =>
        {
            Assert.Equal("p4b-sortable-item", e.GetAttribute("class"));
            Assert.Null(e.GetAttribute("tabindex"));
            e.ShouldNotHaveAria("describedby");
            e.ShouldNotHaveAria("disabled");
            Assert.Equal("SPAN", e.QuerySelector(".p4b-sortable-handle")!.TagName);
        });
        Assert.Empty(cut.FindAll("[aria-live]"));
        Assert.Empty(cut.FindAll(".visually-hidden"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractiveWithoutJs()
    {
        UsarPrerender();

        var cut = Render<SortableDePrueba>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        var lista = ListaA(cut);
        Assert.False(lista.HasAttribute("data-p4b-sortable-disabled"));
        Assert.All(Elementos(lista), e =>
        {
            Assert.Equal("0", e.GetAttribute("tabindex"));
            Assert.Equal("p4b-sortable-item p4b-sortable-item-draggable", e.GetAttribute("class"));
        });
        Assert.Single(cut.FindAll("[data-prueba=a] ~ [aria-live]").Take(1));
        Assert.Empty(JSInterop.Invocations);
    }

    // -----------------------------------------------------------------------------------------------------
    // Pointer (the calls from the JavaScript module)
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Pointer_InsideList_ReordersLiveAndNotifiesOnDrop()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;
        var id = ListaA(cut).GetAttribute("data-p4b-sortable")!;

        Assert.True(await a.OnDragStart(0));
        var hueco = Elementos(ListaA(cut))[0];
        hueco.ShouldHaveClasses("p4b-sortable-ghost");
        Assert.True(hueco.HasAttribute("data-p4b-sortable-moving"));
        Assert.False(hueco.HasAttribute("data-p4b-sortable-grabbed"));

        await a.OnDragMove(id, 2);
        Assert.Equal("b,c,a", Orden(ListaA(cut)));
        Elementos(ListaA(cut))[2].ShouldHaveClasses("p4b-sortable-ghost");
        Assert.Equal(["A.start a 0→0"], cut.Instance.Eventos);

        await a.OnDragEnd(commit: true);

        Assert.Equal(["A.start a 0→0", "A.update a 0→2", "A.end a 0→2"], cut.Instance.Eventos);
        Assert.Equal(["b", "c", "a"], cut.Instance.A);
        Assert.Equal("b,c,a", Orden(ListaA(cut)));
        Assert.Empty(cut.FindAll(".p4b-sortable-ghost"));
        var args = cut.Instance.Argumentos[^1];
        Assert.True(args.IsSameList);
        Assert.Equal("A", args.FromData);
        Assert.Equal("A", args.ToData);
    }

    [Fact]
    public async Task Pointer_WithoutPositionChange_NotifiesOnlyEnd()
    {
        var cut = Renderizar();

        await cut.Instance.ListaA.OnDragStart(1);
        await cut.Instance.ListaA.OnDragEnd(commit: true);

        Assert.Equal(["A.start b 1→1", "A.end b 1→1"], cut.Instance.Eventos);
    }

    [Fact]
    public async Task Pointer_Cancelled_ReturnsOrderWithoutEvents()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;

        await a.OnDragStart(0);
        await a.OnDragMove(ListaA(cut).GetAttribute("data-p4b-sortable")!, 2);
        await a.OnDragEnd(commit: false);

        Assert.Equal(["A.start a 0→0"], cut.Instance.Eventos);
        Assert.Equal("a,b,c", Orden(ListaA(cut)));
        Assert.Empty(cut.FindAll("[data-p4b-sortable-moving]"));
    }

    [Fact]
    public async Task Pointer_ToOtherListInGroup_HidesOriginalAndMovesItOnDrop()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;

        await a.OnDragStart(0);
        await a.OnDragMove(ListaB(cut).GetAttribute("data-p4b-sortable")!, 1);

        Assert.Equal("[a],b,c", Orden(ListaA(cut)));
        var original = Elementos(ListaA(cut))[0];
        original.ShouldHaveClasses("p4b-sortable-hidden");
        Assert.True(original.HasAttribute("data-p4b-sortable-moving"));
        Assert.Equal("x,a,y", Orden(ListaB(cut)));
        Elementos(ListaB(cut))[1].ShouldHaveClasses("p4b-sortable-ghost");

        await a.OnDragEnd(commit: true);

        Assert.Equal(["A.start a 0→0", "A.remove a 0→1", "B.add a 0→1", "A.end a 0→1"], cut.Instance.Eventos);
        Assert.Equal(["b", "c"], cut.Instance.A);
        Assert.Equal(["x", "a", "y"], cut.Instance.B);
        Assert.Equal("b,c", Orden(ListaA(cut)));
        Assert.Equal("x,a,y", Orden(ListaB(cut)));
        var args = cut.Instance.Argumentos[^1];
        Assert.False(args.IsSameList);
        Assert.Equal("B", args.ToData);
        Assert.Throws<InvalidOperationException>(() => args.ApplyTo(new List<string> { "a" }));
    }

    [Fact]
    public async Task Pointer_BackToSourceList_RemovesItemFromOther()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;

        await a.OnDragStart(2);
        await a.OnDragMove(ListaB(cut).GetAttribute("data-p4b-sortable")!, 0);
        await a.OnDragMove(ListaA(cut).GetAttribute("data-p4b-sortable")!, 0);

        Assert.Equal("c,a,b", Orden(ListaA(cut)));
        Assert.Equal("x,y", Orden(ListaB(cut)));
    }

    [Fact]
    public async Task Pointer_ToListOfOtherGroup_IsIgnored()
    {
        var cut = Renderizar(p => p.Add(c => c.GrupoB, "otro"));
        var a = cut.Instance.ListaA;

        await a.OnDragStart(0);
        await a.OnDragMove(ListaB(cut).GetAttribute("data-p4b-sortable")!, 0);
        await a.OnDragMove("no-existe", 0);
        await a.OnDragEnd(commit: true);

        Assert.Equal("x,y", Orden(ListaB(cut)));
        Assert.Equal(["A.start a 0→0", "A.end a 0→0"], cut.Instance.Eventos);
    }

    [Fact]
    public async Task Pointer_DisabledOrOutOfRangeItem_DoesNotStart()
    {
        var cut = Renderizar(p => p.Add(c => c.Deshabilitados, ["b"]));

        Assert.False(await cut.Instance.ListaA.OnDragStart(1));
        Assert.False(await cut.Instance.ListaA.OnDragStart(7));
        Assert.Empty(cut.Instance.Eventos);
        Assert.Empty(cut.FindAll("[data-p4b-sortable-moving]"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Keyboard_SpaceArrowsAndSpace_MovesItemAndAnnouncesIt()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(1, " ", rtl: false);
        var cogido = Elementos(ListaA(cut))[1];
        cogido.ShouldHaveClasses("p4b-sortable-grabbed");
        Assert.True(cogido.HasAttribute("data-p4b-sortable-grabbed"));
        Assert.Equal("Elemento seleccionado para mover. Posición 2 de 3.", Aviso(cut));
        Assert.Equal(1, UltimoFoco());

        await a.OnItemKeyDown(1, "ArrowDown", rtl: false);
        Assert.Equal("a,c,b", Orden(ListaA(cut)));
        Assert.Equal("Elemento: posición 3 de 3.", Aviso(cut));
        Assert.Equal(2, UltimoFoco());

        // Beyond the end it does not move.
        await a.OnItemKeyDown(2, "ArrowDown", rtl: false);
        Assert.Equal("a,c,b", Orden(ListaA(cut)));

        await a.OnItemKeyDown(2, "Enter", rtl: false);

        Assert.Equal(["A.start b 1→1", "A.update b 1→2", "A.end b 1→2"], cut.Instance.Eventos);
        Assert.Equal(["a", "c", "b"], cut.Instance.A);
        Assert.Equal("Elemento soltado en la posición 3 de 3.", Aviso(cut));
        Assert.Empty(cut.FindAll("[data-p4b-sortable-grabbed]"));
        Assert.Equal(2, UltimoFoco());
    }

    [Fact]
    public async Task Keyboard_HomeAndEnd_GoToStartAndEnd()
    {
        var cut = Renderizar(p => p.Add(c => c.ItemLabel, s => s.ToUpperInvariant()));
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(1, " ", rtl: false);
        await a.OnItemKeyDown(1, "Home", rtl: false);
        Assert.Equal("b,a,c", Orden(ListaA(cut)));
        Assert.Equal("B: posición 1 de 3.", Aviso(cut));

        await a.OnItemKeyDown(0, "ArrowUp", rtl: false);
        Assert.Equal("b,a,c", Orden(ListaA(cut)));

        await a.OnItemKeyDown(0, "End", rtl: false);
        Assert.Equal("a,c,b", Orden(ListaA(cut)));
        Assert.Equal("B: posición 3 de 3.", Aviso(cut));
    }

    [Fact]
    public async Task Keyboard_Escape_CancelsAndReturnsFocus()
    {
        var cut = Renderizar(p => p.Add(c => c.ItemLabel, s => s));
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(0, " ", rtl: false);
        await a.OnItemKeyDown(0, "ArrowDown", rtl: false);
        await a.OnItemKeyDown(1, "Escape", rtl: false);

        Assert.Equal(["A.start a 0→0"], cut.Instance.Eventos);
        Assert.Equal("a,b,c", Orden(ListaA(cut)));
        Assert.Equal("Movimiento cancelado: a vuelve a la posición 1 de 3.", Aviso(cut));
        Assert.Equal(0, UltimoFoco());
    }

    [Fact]
    public async Task Keyboard_Tab_CancelsWithoutMovingFocus()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;
        await a.OnItemKeyDown(0, " ", rtl: false);
        var focos = _handle.Invocations[SortableList<string>.FocusFunction].Count;

        await a.OnItemKeyDown(0, "Tab", rtl: false);

        Assert.Empty(cut.FindAll("[data-p4b-sortable-grabbed]"));
        Assert.Equal(focos, _handle.Invocations[SortableList<string>.FocusFunction].Count);
    }

    [Fact]
    public async Task Keyboard_NotGrabbed_OnlySpaceAndEnterDoSomething()
    {
        var cut = Renderizar(p => p.Add(c => c.Deshabilitados, ["c"]));
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(0, "ArrowDown", rtl: false);
        await a.OnItemKeyDown(2, " ", rtl: false);

        Assert.Empty(cut.Instance.Eventos);
        Assert.Empty(cut.FindAll("[data-p4b-sortable-grabbed]"));
    }

    [Fact]
    public async Task Keyboard_RightArrow_MovesToNextListInGroup()
    {
        var cut = Renderizar(p => p.Add(c => c.ItemLabel, s => s));
        var a = cut.Instance.ListaA;
        var b = cut.Instance.ListaB!;

        await a.OnItemKeyDown(2, " ", rtl: false);
        await a.OnItemKeyDown(2, "ArrowRight", rtl: false);

        Assert.Equal("a,b,[c]", Orden(ListaA(cut)));
        Assert.Equal("x,y,c", Orden(ListaB(cut)));
        Elementos(ListaB(cut))[2].ShouldHaveClasses("p4b-sortable-grabbed");
        Assert.Equal("c: Dos, posición 3 de 3.", Aviso(cut, "b"));

        // Now the keys arrive from list B.
        await b.OnItemKeyDown(2, "ArrowUp", rtl: false);
        Assert.Equal("x,c,y", Orden(ListaB(cut)));
        await b.OnItemKeyDown(1, "ArrowRight", rtl: false);
        Assert.Equal("x,c,y", Orden(ListaB(cut)));

        await b.OnItemKeyDown(1, " ", rtl: false);

        Assert.Equal(["A.start c 2→2", "A.remove c 2→1", "B.add c 2→1", "A.end c 2→1"], cut.Instance.Eventos);
        Assert.Equal(["x", "c", "y"], cut.Instance.B);
        Assert.Equal("c soltado en Dos, posición 2 de 3.", Aviso(cut, "b"));
    }

    [Fact]
    public async Task Keyboard_LeftArrow_GoesToPreviousListInRtlWithRight()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;
        var b = cut.Instance.ListaB!;

        await a.OnItemKeyDown(0, " ", rtl: true);
        await a.OnItemKeyDown(0, "ArrowLeft", rtl: true);
        Assert.Equal("[a],b,c", Orden(ListaA(cut)));

        await b.OnItemKeyDown(0, "ArrowRight", rtl: true);
        Assert.Equal("a,b,c", Orden(ListaA(cut)));
        Assert.Equal("x,y", Orden(ListaB(cut)));
    }

    [Fact]
    public async Task Keyboard_Horizontal_UsesLeftAndRightRespectingRtl()
    {
        var cut = Renderizar(p => p.Add(c => c.Orientation, Orientation.Horizontal).Add(c => c.ConB, false));
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(0, " ", rtl: false);
        await a.OnItemKeyDown(0, "ArrowDown", rtl: false);
        Assert.Equal("a,b,c", Orden(ListaA(cut)));
        await a.OnItemKeyDown(0, "ArrowRight", rtl: false);
        Assert.Equal("b,a,c", Orden(ListaA(cut)));
        await a.OnItemKeyDown(1, "ArrowLeft", rtl: true);
        Assert.Equal("b,c,a", Orden(ListaA(cut)));
    }

    [Fact]
    public async Task Keyboard_WithoutGroup_OtherAxisArrowsDoNothing()
    {
        var cut = Renderizar(p => p.Add(c => c.Grupo, null));
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(0, " ", rtl: false);
        await a.OnItemKeyDown(0, "ArrowRight", rtl: false);

        Assert.Equal("a,b,c", Orden(ListaA(cut)));
        Assert.Equal("x,y", Orden(ListaB(cut)));
    }

    [Fact]
    public async Task Pointer_DuringKeyboardDrag_CancelsAndStartsAnother()
    {
        var cut = Renderizar();
        var a = cut.Instance.ListaA;

        await a.OnItemKeyDown(0, " ", rtl: false);
        await a.OnItemKeyDown(0, "ArrowDown", rtl: false);
        Assert.True(await a.OnDragStart(2));

        Assert.Empty(cut.FindAll("[data-p4b-sortable-grabbed]"));
        Elementos(ListaA(cut))[2].ShouldHaveClasses("p4b-sortable-ghost");
    }
}
