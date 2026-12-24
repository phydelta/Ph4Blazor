using Phydelta.Ph4Blazor.Styling;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class DropdownTests : Ph4BlazorTestContext
{
    /// <summary>Expected JS calls (strict mode): the module and the three behaviors of the open menu.</summary>
    private sealed record ModuloDePrueba(
        BunitJSModuleInterop Modulo,
        BunitJSModuleInterop Posicion,
        BunitJSModuleInterop Cierre,
        BunitJSModuleInterop Teclado,
        BunitJSModuleInterop Hover)
    {
        public DotNetObjectReference<OverlayCallbacks> Callbacks(string funcion = OverlayJsModule.DismissFunction)
        {
            var invocacion = Modulo.Invocations[funcion][^1];
            var indice = funcion == OverlayJsModule.HoverFunction ? 1 : 2;
            return Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(invocacion.Arguments[indice]);
        }

        public Dictionary<string, object?> OpcionesDePosicion() =>
            Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.PositionFunction][^1].Arguments[2]);

        public Dictionary<string, object?> OpcionesDeTeclado() =>
            Assert.IsType<Dictionary<string, object?>>(Modulo.Invocations[OverlayJsModule.NavigateFunction][^1].Arguments[2]);
    }

    private ModuloDePrueba ConfigurarModulo()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        BunitJSModuleInterop Objeto(string funcion)
        {
            var objeto = modulo.SetupModule(funcion, _ => true);
            objeto.SetupVoid(OverlayJsHandle.DisposeFunction).SetVoidResult();
            objeto.SetupVoid(OverlayJsHandle.UpdateFunction, _ => true).SetVoidResult();
            return objeto;
        }

        return new ModuloDePrueba(
            modulo,
            Objeto(OverlayJsModule.PositionFunction),
            Objeto(OverlayJsModule.DismissFunction),
            Objeto(OverlayJsModule.NavigateFunction),
            Objeto(OverlayJsModule.HoverFunction));
    }

    private static IElement Boton(IRenderedComponent<DropdownDePrueba> cut) => cut.Find("button.dropdown-toggle");

    private static IElement Menu(IRenderedComponent<DropdownDePrueba> cut) => cut.Find("div.dropdown-menu");

    private static void AssertAbierto(IRenderedComponent<DropdownDePrueba> cut, bool abierto)
    {
        Assert.Equal(abierto, Menu(cut).ClassList.Contains("show"));
        Assert.Equal(abierto, Boton(cut).ClassList.Contains("show"));
        Boton(cut).ShouldHaveAria("expanded", abierto ? "true" : "false");
        Assert.Equal(abierto, cut.Instance.Dropdown.IsOpen);
    }

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_RendersClosedButtonAndMenuWithoutJavaScript()
    {
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.ToggleId, "acciones"));

        Assert.Equal("dropdown", cut.Find("[data-prueba=dropdown]").GetAttribute("class"));
        var boton = Boton(cut);
        Assert.Equal("btn btn-primary dropdown-toggle", boton.GetAttribute("class"));
        Assert.Equal("button", boton.GetAttribute("type"));
        Assert.Equal("acciones", boton.Id);
        boton.ShouldHaveAria("haspopup", "true");
        boton.ShouldHaveAria("expanded", "false");
        var menu = Menu(cut);
        Assert.Equal("dropdown-menu", menu.GetAttribute("class"));
        menu.ShouldHaveRole("menu");
        menu.ShouldHaveAria("labelledby", "acciones");
        Assert.Equal("static", menu.GetAttribute("data-bs-popper"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_NoIdOnButton_GeneratesIdTheMenuPointsTo()
    {
        var cut = Render<DropdownDePrueba>();

        var id = Boton(cut).Id;
        Assert.False(string.IsNullOrEmpty(id));
        Assert.StartsWith("p4b-dropdown-", id, StringComparison.Ordinal);
        Menu(cut).ShouldHaveAria("labelledby", id!);
    }

    [Theory]
    [InlineData(Placement.Bottom, false, "dropdown")]
    [InlineData(Placement.Bottom, true, "btn-group")]
    [InlineData(Placement.Top, false, "dropup")]
    [InlineData(Placement.Top, true, "btn-group dropup")]
    [InlineData(Placement.Start, true, "btn-group dropstart")]
    [InlineData(Placement.End, false, "dropend")]
    public void Render_DirectionAndGroup_UsesContainerClasses(Placement direccion, bool grupo, string clases)
    {
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.Placement, direccion).Add(c => c.Group, grupo));

        Assert.Equal(clases, cut.Find("[data-prueba=dropdown]").GetAttribute("class"));
    }

    [Fact]
    public void Render_ClassOnEachPart_CombinesClassesWithoutReplacing()
    {
        var cut = Render<DropdownDePrueba>(p => p
            .Add(c => c.DropdownClass, "d-inline-block dropdown")
            .Add(c => c.ToggleClass, "mb-1")
            .Add(c => c.MenuClass, "py-0"));

        var contenedor = cut.Find("[data-prueba=dropdown]");
        contenedor.ShouldHaveClasses("dropdown", "d-inline-block");
        contenedor.ShouldHaveNoDuplicateClasses();
        Boton(cut).ShouldHaveClasses("btn", "dropdown-toggle", "mb-1");
        Menu(cut).ShouldHaveClasses("dropdown-menu", "py-0");
    }

    [Fact]
    public void Render_RoleOnMenu_UsesConsumerRole()
    {
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.MenuAttributes, new Dictionary<string, object> { ["role"] = "dialog" }));

        Menu(cut).ShouldHaveRole("dialog");
    }

    [Fact]
    public void Render_MenuParts_RenderTheirClassesAndRoles()
    {
        var cut = Render<DropdownDePrueba>();

        var cabecera = cut.Find("h6");
        Assert.Equal("dropdown-header", cabecera.GetAttribute("class"));
        cabecera.ShouldHaveRole("presentation");
        var separador = cut.Find(".dropdown-divider");
        separador.ShouldHaveRole("separator");
        Assert.Equal("div", separador.LocalName);
        var texto = cut.Find("span.dropdown-item-text");
        Assert.Equal("Texto", texto.TextContent);
        Assert.All(cut.FindAll(".dropdown-item"), e => e.ShouldHaveRole("menuitem"));
    }

    [Fact]
    public void Render_ActiveLinkItem_RendersAriaCurrent()
    {
        var cut = Render<DropdownDePrueba>();

        var enlace = cut.Find("a.dropdown-item");
        Assert.Equal("dropdown-item active", enlace.GetAttribute("class"));
        Assert.Equal("/papelera", enlace.GetAttribute("href"));
        enlace.ShouldHaveAria("current", "true");
    }

    [Fact]
    public void Render_DisabledItem_UsesDisabledAndDoesNotFireOnClick()
    {
        var cut = Render<DropdownDePrueba>();

        var boton = cut.Find("button.dropdown-item.disabled");
        Assert.True(boton.HasAttribute("disabled"));
        boton.Click();

        Assert.Empty(cut.Instance.Elegidos);
    }

    [Fact]
    public void Render_DisabledLinkItem_RemovesHrefAndSetsAriaDisabled()
    {
        var cut = Render<DropdownItem>(p => p.Add(c => c.Href, "/x").Add(c => c.Disabled, true).AddChildContent("X"));

        cut.MarkupMatches("<a class=\"dropdown-item disabled\" role=\"menuitem\" aria-disabled=\"true\" tabindex=\"-1\">X</a>");
    }

    [Fact]
    public void Render_ItemWithAttributesAndClass_PropagatesAndCombinesThem()
    {
        var cut = Render<DropdownItem>(p => p.Add(c => c.Class, "text-danger").AddUnmatched("data-id", "7").AddChildContent("X"));

        var elemento = cut.Find("button");
        elemento.ShouldHaveClasses("dropdown-item", "text-danger");
        Assert.Equal("7", elemento.GetAttribute("data-id"));
    }

    [Fact]
    public void Render_ToggleOutsideDropdown_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<DropdownToggle>());
    }

    [Fact]
    public void Render_MenuOutsideDropdown_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<DropdownMenu>());
    }

    [Fact]
    public void Render_SplitToggleWithoutText_RendersHiddenLabelAndSplitClass()
    {
        var cut = Render<Dropdown>(p => p.Add(c => c.Group, true).AddChildContent<DropdownToggle>(t => t
            .Add(c => c.Split, true).Add(c => c.Color, Color.Success)));

        var boton = cut.Find("button");
        Assert.Equal("btn btn-success dropdown-toggle dropdown-toggle-split", boton.GetAttribute("class"));
        Assert.Equal("Mostrar menú", cut.Find("button > span.visually-hidden").TextContent);
    }

    [Fact]
    public void Render_ToggleWithoutCaretAndVariant_UsesDropdownCaretNone()
    {
        var cut = Render<Dropdown>(p => p.AddChildContent<DropdownToggle>(t => t
            .Add(c => c.Caret, false).Add(c => c.Variant, ButtonVariant.Outline).Add(c => c.Size, Size.Small)
            .AddChildContent("Más")));

        Assert.Equal("btn btn-outline-primary btn-sm dropdown-toggle dropdown-caret-none", cut.Find("button").GetAttribute("class"));
    }

    [Fact]
    public void Render_ToggleWithHref_RendersLinkWithRoleButton()
    {
        var cut = Render<Dropdown>(p => p.AddChildContent<DropdownToggle>(t => t
            .Add(c => c.Href, "/alternativa").Add(c => c.Variant, ButtonVariant.Link).AddChildContent("Enlace")));

        var enlace = cut.Find("a");
        enlace.ShouldHaveRole("button");
        Assert.Equal("/alternativa", enlace.GetAttribute("href"));
        enlace.ShouldHaveClasses("btn", "btn-link", "dropdown-toggle");
        enlace.ShouldHaveAria("expanded", "false");
    }

    [Fact]
    public void Render_DisabledToggle_DoesNotOpenOnClick()
    {
        var cut = Render<Dropdown>(p => p.AddChildContent<DropdownToggle>(t => t.Add(c => c.Disabled, true)));

        var boton = cut.Find("button");
        Assert.True(boton.HasAttribute("disabled"));
        boton.Click();

        Assert.False(cut.Instance.IsOpen);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_MenuAlignedToEnd_UsesDropdownMenuEnd()
    {
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.Alignment, Alignment.End));

        Assert.Equal("dropdown-menu dropdown-menu-end", Menu(cut).GetAttribute("class"));
    }

    [Fact]
    public void Render_MenuWithResponsiveAlignment_UsesBreakpointClass()
    {
        var cut = Render<Dropdown>(p => p.AddChildContent<DropdownMenu>(m => m
            .Add(c => c.Alignment, Alignment.End)
            .Add(c => c.ResponsiveAlignment, Alignment.Start)
            .Add(c => c.ResponsiveBreakpoint, Breakpoint.Medium)));

        Assert.Equal("dropdown-menu dropdown-menu-end dropdown-menu-md-start", cut.Find("div.dropdown-menu").GetAttribute("class"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Open and close
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Click_Toggle_OpensMenuAndPositionsItWithFloatingUi()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();

        Boton(cut).Click();

        AssertAbierto(cut, true);
        Assert.Single(js.Modulo.Invocations[OverlayJsModule.PositionFunction]);
        Assert.Single(js.Modulo.Invocations[OverlayJsModule.DismissFunction]);
        Assert.Single(js.Modulo.Invocations[OverlayJsModule.NavigateFunction]);
        var opciones = js.OpcionesDePosicion();
        Assert.Equal("bottom", opciones["side"]);
        Assert.Equal("start", opciones["align"]);
        Assert.Equal("--bs-position", opciones["alignProperty"]);
        Assert.Equal(2d, opciones["offset"]);
        Assert.Equal(true, opciones["flip"]);
        Assert.Equal("absolute", opciones["strategy"]);
        Assert.Equal(Dropdown.ItemSelector, js.OpcionesDeTeclado()["itemSelector"]);
        Assert.Null(js.OpcionesDeTeclado()["initialFocus"]);
    }

    [Fact]
    public void Click_ToggleOpen_ClosesAndReleasesBrowserBehaviors()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();

        Boton(cut).Click();

        AssertAbierto(cut, false);
        Assert.Single(js.Posicion.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Cierre.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Teclado.Invocations[OverlayJsHandle.DisposeFunction]);
    }

    [Fact]
    public void Click_ToggleThreeTimes_ReusesModule()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();

        Boton(cut).Click();
        Boton(cut).Click();
        Boton(cut).Click();

        AssertAbierto(cut, true);
        Assert.Single(JSInterop.Invocations["import"]);
        Assert.Equal(2, js.Modulo.Invocations[OverlayJsModule.PositionFunction].Count);
    }

    [Theory]
    [InlineData(Placement.Top, Alignment.End, "top", "end", true)]
    [InlineData(Placement.Start, Alignment.End, "start", "start", false)]
    [InlineData(Placement.End, Alignment.Start, "end", "start", false)]
    public void Click_DirectionAndAlignment_PassesPositionOptions(
        Placement direccion, Alignment alineacion, string lado, string alinear, bool conPropiedad)
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.Placement, direccion).Add(c => c.Alignment, alineacion));

        Boton(cut).Click();

        var opciones = js.OpcionesDePosicion();
        Assert.Equal(lado, opciones["side"]);
        Assert.Equal(alinear, opciones["align"]);
        Assert.Equal(conPropiedad ? "--bs-position" : null, opciones["alignProperty"]);
    }

    [Fact]
    public void Click_DerivedProvider_ReadsAlignmentFromItsVariable()
    {
        Services.AddPh4Blazor().UseStyleProvider<ProveedorDeMenu>();
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();

        Boton(cut).Click();

        Assert.Equal("--custom-position", js.OpcionesDePosicion()["alignProperty"]);
    }

    private sealed class ProveedorDeMenu : Bootstrap5StyleProvider
    {
        public override string DropdownPositionProperty() => "--custom-position";
    }

    [Fact]
    public void Click_Item_FiresOnClickClosesAndReturnsFocusToButton()
    {
        ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();

        cut.Find("button.dropdown-item").Click();

        Assert.Equal(["editar"], cut.Instance.Elegidos);
        AssertAbierto(cut, false);
        JSInterop.VerifyFocusAsyncInvoke();
    }

    [Theory]
    [InlineData(DropdownAutoClose.Any, false)]
    [InlineData(DropdownAutoClose.Inside, false)]
    [InlineData(DropdownAutoClose.Outside, true)]
    [InlineData(DropdownAutoClose.Manual, true)]
    public void Click_ItemByAutoClose_ClosesOrStaysOpen(DropdownAutoClose modo, bool sigueAbierto)
    {
        ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.AutoClose, modo));
        Boton(cut).Click();

        cut.Find("button.dropdown-item").Click();

        AssertAbierto(cut, sigueAbierto);
    }

    [Fact]
    public async Task OnOverlayDismiss_Escape_ClosesAndReturnsFocusToButton()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.AutoClose, DropdownAutoClose.Manual));
        Boton(cut).Click();

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("escape"));

        AssertAbierto(cut, false);
        JSInterop.VerifyFocusAsyncInvoke();
    }

    [Theory]
    [InlineData("outside", DropdownAutoClose.Any, false)]
    [InlineData("outside", DropdownAutoClose.Inside, true)]
    [InlineData("outside", DropdownAutoClose.Outside, false)]
    [InlineData("outside", DropdownAutoClose.Manual, true)]
    [InlineData("focusout", DropdownAutoClose.Any, false)]
    [InlineData("focusout", DropdownAutoClose.Inside, true)]
    [InlineData("inside", DropdownAutoClose.Any, false)]
    [InlineData("inside", DropdownAutoClose.Inside, false)]
    [InlineData("inside", DropdownAutoClose.Outside, true)]
    [InlineData("inside", DropdownAutoClose.Manual, true)]
    public async Task OnOverlayDismiss_ClickByAutoClose_ClosesOrStaysOpen(string motivo, DropdownAutoClose modo, bool sigueAbierto)
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.AutoClose, modo));
        Boton(cut).Click();

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss(motivo));

        AssertAbierto(cut, sigueAbierto);
    }

    [Fact]
    public async Task OnOverlayDismiss_ClickOutside_DoesNotReturnFocus()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("outside"));

        AssertAbierto(cut, false);
        Assert.Empty(JSInterop.Invocations["Blazor._internal.domWrapper.focus"]);
    }

    [Fact]
    public async Task OnOverlayDismiss_UnknownReason_DoesNothing()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();

        await cut.InvokeAsync(() => js.Callbacks().Value.OnOverlayDismiss("otro"));

        AssertAbierto(cut, true);
    }

    // -----------------------------------------------------------------------------------------------------
    // Keyboard
    // -----------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("ArrowDown", "first")]
    [InlineData("ArrowUp", "last")]
    public void KeyDown_ArrowOnClosedButton_OpensAndFocusesFirstOrLast(string tecla, string foco)
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();

        Boton(cut).KeyDown(new KeyboardEventArgs { Key = tecla });

        AssertAbierto(cut, true);
        Assert.Equal(foco, js.OpcionesDeTeclado()["initialFocus"]);
    }

    [Fact]
    public void KeyDown_ArrowWithMenuOpen_DoesNotReopen()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();

        Boton(cut).KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });

        AssertAbierto(cut, true);
        Assert.Single(js.Modulo.Invocations[OverlayJsModule.NavigateFunction]);
    }

    [Fact]
    public void KeyDown_OtherKey_DoesNotOpen()
    {
        var cut = Render<DropdownDePrueba>();

        Boton(cut).KeyDown(new KeyboardEventArgs { Key = "a" });

        AssertAbierto(cut, false);
        Assert.Empty(JSInterop.Invocations);
    }

    // -----------------------------------------------------------------------------------------------------
    // Bound state and public methods
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Open_True_RendersOpenAndNotifiesOnClose()
    {
        ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.Open, true).Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));

        AssertAbierto(cut, true);
        Boton(cut).Click();

        AssertAbierto(cut, false);
        Assert.Equal([false], cambios);
    }

    [Fact]
    public void Open_ChangedFromOutside_OpensAndClosesWithoutNotifying()
    {
        ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));

        cut.Render(p => p.Add(c => c.Open, true));
        AssertAbierto(cut, true);
        cut.Render(p => p.Add(c => c.Open, false));

        AssertAbierto(cut, false);
        Assert.Empty(cambios);
    }

    [Fact]
    public async Task ShowAsyncAndHideAsync_FromCode_OpenAndCloseNotifying()
    {
        ConfigurarModulo();
        var cambios = new List<bool>();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.OpenChanged, (bool v) => cambios.Add(v)));

        await cut.InvokeAsync(cut.Instance.Dropdown.OpenAsync);
        AssertAbierto(cut, true);
        await cut.InvokeAsync(cut.Instance.Dropdown.OpenAsync);
        await cut.InvokeAsync(cut.Instance.Dropdown.CloseAsync);

        AssertAbierto(cut, false);
        Assert.Equal([true, false], cambios);
    }

    // -----------------------------------------------------------------------------------------------------
    // Opening on pointer hover
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task OpenOnHover_EnterAndLeave_OpensAndClosesFromBreakpoint()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.OpenOnHover, true));

        var hover = Assert.Single(js.Modulo.Invocations[OverlayJsModule.HoverFunction]);
        Assert.Equal(992, Assert.IsType<Dictionary<string, object?>>(hover.Arguments[2])["minWidth"]);

        await cut.InvokeAsync(() => js.Callbacks(OverlayJsModule.HoverFunction).Value.OnOverlayHover(true));
        AssertAbierto(cut, true);
        await cut.InvokeAsync(() => js.Callbacks(OverlayJsModule.HoverFunction).Value.OnOverlayHover(false));

        AssertAbierto(cut, false);
    }

    [Fact]
    public void OpenOnHover_WhenDisabled_ReleasesObserver()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.OpenOnHover, true));

        cut.Render(p => p.Add(c => c.OpenOnHover, false));

        Assert.Single(js.Hover.Invocations[OverlayJsHandle.DisposeFunction]);
    }

    // -----------------------------------------------------------------------------------------------------
    // Disposal
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task DisposeAsync_Open_ReleasesBehaviorsAndDotNetObjectReference()
    {
        var js = ConfigurarModulo();
        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.OpenOnHover, true));
        Boton(cut).Click();
        var callbacks = js.Callbacks();

        await cut.Instance.Dropdown.DisposeAsync();

        Assert.Single(js.Posicion.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Cierre.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Teclado.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Single(js.Hover.Invocations[OverlayJsHandle.DisposeFunction]);
        Assert.Throws<ObjectDisposedException>(() => callbacks.Value);
    }

    [Fact]
    public async Task DisposeAsync_Closed_DoesNotCallJavaScript()
    {
        var cut = Render<DropdownDePrueba>();

        await cut.Instance.Dropdown.DisposeAsync();
        await cut.Instance.Dropdown.DisposeAsync();

        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public async Task DisposeAsync_CircuitDisconnected_DoesNotThrow()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        foreach (var funcion in new[] { OverlayJsModule.PositionFunction, OverlayJsModule.DismissFunction, OverlayJsModule.NavigateFunction })
        {
            modulo.SetupModule(funcion, _ => true).SetupVoid(OverlayJsHandle.DisposeFunction)
                .SetException(new JSDisconnectedException("Circuito cerrado"));
        }
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();

        var error = await Record.ExceptionAsync(async () => await cut.Instance.Dropdown.DisposeAsync());

        Assert.Null(error);
    }

    [Fact]
    public async Task DisposeAsync_CircuitClosingWithTaskCanceled_DoesNotThrowAndReleasesReference()
    {
        var modulo = JSInterop.SetupModule(OverlayJsModule.ModulePath);
        foreach (var funcion in new[] { OverlayJsModule.PositionFunction, OverlayJsModule.DismissFunction, OverlayJsModule.NavigateFunction })
        {
            modulo.SetupModule(funcion, _ => true).SetupVoid(OverlayJsHandle.DisposeFunction)
                .SetException(new TaskCanceledException());
        }
        var cut = Render<DropdownDePrueba>();
        Boton(cut).Click();
        var callbacks = Assert.IsType<DotNetObjectReference<OverlayCallbacks>>(
            modulo.Invocations[OverlayJsModule.DismissFunction][0].Arguments[2]);

        var error = await Record.ExceptionAsync(async () => await cut.Instance.Dropdown.DisposeAsync());

        Assert.Null(error);
        Assert.Throws<ObjectDisposedException>(() => callbacks.Value);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes (docs/render-modes.md)
    // -----------------------------------------------------------------------------------------------------

    public static TheoryData<string> ModosInteractivos => ["server", "wasm", "auto"];

    private static IComponentRenderMode Modo(string modo) => modo switch
    {
        "server" => RenderMode.InteractiveServer,
        "wasm" => RenderMode.InteractiveWebAssembly,
        _ => RenderMode.InteractiveAuto,
    };

    [Fact]
    public void StaticSsr_ToggleWithoutHref_RendersDisabledWithoutDropdownAria()
    {
        UsarStaticSsr();

        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.ToggleId, "acciones"));

        var boton = Boton(cut);
        Assert.True(boton.HasAttribute("disabled"));
        Assert.False(boton.HasAttribute("aria-haspopup"));
        Assert.False(boton.HasAttribute("aria-expanded"));
        Assert.Equal("btn btn-primary dropdown-toggle", boton.GetAttribute("class"));
        Assert.False(Menu(cut).ClassList.Contains("show"));
        Assert.Equal("acciones", Menu(cut).GetAttribute("aria-labelledby"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_ToggleWithHref_IsNavigatingLink()
    {
        UsarStaticSsr();

        var cut = Render<Dropdown>(ps => ps.AddChildContent<DropdownToggle>(t => t
            .Add(c => c.Href, "/acciones").AddChildContent("Acciones")));

        var enlace = cut.Find("a.dropdown-toggle");
        Assert.Equal("/acciones", enlace.GetAttribute("href"));
        Assert.False(enlace.HasAttribute("aria-disabled"));
        Assert.False(enlace.HasAttribute("aria-haspopup"));
        Assert.False(enlace.HasAttribute("aria-expanded"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_DisabledToggleWithHref_StillHasNoHref()
    {
        UsarStaticSsr();

        var cut = Render<Dropdown>(ps => ps.AddChildContent<DropdownToggle>(t => t
            .Add(c => c.Href, "/acciones").Add(c => c.Disabled, true).AddChildContent("Acciones")));

        var enlace = cut.Find("a.dropdown-toggle");
        Assert.False(enlace.HasAttribute("href"));
        enlace.ShouldHaveAria("disabled", "true");
    }

    [Fact]
    public void StaticSsr_Open_ShowsMenuWithDisabledButtonsAndNoJavaScript()
    {
        UsarStaticSsr();

        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.Open, true));

        Assert.True(Menu(cut).ClassList.Contains("show"));
        Assert.Equal("static", Menu(cut).GetAttribute("data-bs-popper"));
        Assert.All(cut.FindAll("button.dropdown-item"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.Equal("/papelera", cut.Find("a.dropdown-item").GetAttribute("href"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void StaticSsr_OpenOnHover_DoesNotLoadJavaScript()
    {
        UsarStaticSsr();

        Render<DropdownDePrueba>(p => p.Add(c => c.OpenOnHover, true));

        Assert.Empty(JSInterop.Invocations);
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public void Prerender_MarkupAsInteractive_ButtonEnabledWithAria(string modo)
    {
        UsarPrerender();

        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.ToggleId, "acciones").SetAssignedRenderMode(Modo(modo)));

        var boton = Boton(cut);
        Assert.False(boton.HasAttribute("disabled"));
        boton.ShouldHaveAria("haspopup", "true");
        boton.ShouldHaveAria("expanded", "false");
        Assert.Single(cut.FindAll("button.dropdown-item[disabled]")); // only the one that is Disabled
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractive()
    {
        // Same component in another interactive context: the HTML is identical.
        string interactivo;
        using (var otro = new ContextoInteractivo())
        {
            interactivo = otro.Render<DropdownDePrueba>(p => p.Add(c => c.ToggleId, "acciones")).Markup;
        }
        UsarPrerender();

        var prerender = Render<DropdownDePrueba>(p => p.Add(c => c.ToggleId, "acciones")
            .SetAssignedRenderMode(RenderMode.InteractiveAuto));

        // Semantic comparison: ignores Blazor's internal attributes (blazor:elementReference…).
        prerender.MarkupMatches(interactivo);
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public void Prerender_Open_DoesNotCallJavaScript(string modo)
    {
        UsarPrerender();

        var cut = Render<DropdownDePrueba>(p => p.Add(c => c.Open, true).Add(c => c.OpenOnHover, true)
            .SetAssignedRenderMode(Modo(modo)));

        Assert.True(Menu(cut).ClassList.Contains("show"));
        Boton(cut).ShouldHaveAria("expanded", "true");
        Assert.Empty(JSInterop.Invocations);
    }

    private sealed class ContextoInteractivo : Ph4BlazorTestContext;

    [Theory]
    [InlineData(DropdownToggleAppearance.Button, "btn btn-primary dropdown-toggle")]
    [InlineData(DropdownToggleAppearance.NavLink, "nav-link dropdown-toggle")]
    [InlineData(DropdownToggleAppearance.Bare, "btn dropdown-toggle")]
    public void Render_Appearance_ChangesButtonClasses(DropdownToggleAppearance apariencia, string esperado)
    {
        var cut = Render(b =>
        {
            b.OpenComponent<Dropdown>(0);
            b.AddComponentParameter(1, nameof(Dropdown.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<DropdownToggle>(0);
                c.AddComponentParameter(1, nameof(DropdownToggle.Appearance), apariencia);
                c.AddComponentParameter(2, nameof(DropdownToggle.ChildContent), (RenderFragment)(t => t.AddContent(0, "Menu")));
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        Assert.Equal(esperado, cut.Find("button").GetAttribute("class"));
    }
}
