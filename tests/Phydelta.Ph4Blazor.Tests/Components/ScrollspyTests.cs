using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class ScrollspyTests : Ph4BlazorTestContext
{
    private static IElement Enlace(IRenderedComponent<ScrollspyDePrueba> cut, string href) =>
        cut.Find($".nav a[href='{href}']");

    private static IElement ElementoDeLista(IRenderedComponent<ScrollspyDePrueba> cut) => cut.Find(".list-group a");

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_WrapsContentInDivWithClassAndAttributes()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Render<ScrollspyDePrueba>(p => p.Add(c => c.Class, "row"));

        var raiz = cut.Find("[data-prueba=scrollspy]");
        Assert.Equal("DIV", raiz.TagName);
        Assert.Equal("row", raiz.GetAttribute("class"));
        Assert.NotNull(raiz.QuerySelector(".nav"));
        Assert.Equal(["uno", "dos", "tres", "portada"], cut.Instance.Scrollspy.Sections);
    }

    [Fact]
    public void Render_WithoutActiveSection_NoAnchorLinkActive()
    {
        CarruselJs.Configurar(JSInterop);

        var cut = Render<ScrollspyDePrueba>();

        Enlace(cut, "#uno").ShouldNotHaveClasses("active").ShouldNotHaveAria("current");
        ElementoDeLista(cut).ShouldNotHaveClasses("active");
        // An item with its own Active keeps being the current page.
        Enlace(cut, "#portada").ShouldHaveClasses("active").ShouldHaveAria("current", "page");
    }

    [Fact]
    public void Render_NegativeOffset_Throws()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Render<ScrollspyDePrueba>(p => p.Add(c => c.Offset, -1)));

        Assert.Contains("Offset", error.Message, StringComparison.Ordinal);
    }

    // -----------------------------------------------------------------------------------------------------
    // Interop and activation
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Interactive_ConnectsObserverWithSectionsAndOptions()
    {
        var js = CarruselJs.Configurar(JSInterop);

        Render<ScrollspyDePrueba>(p => p.Add(c => c.Offset, 100).Add(c => c.Smooth, true));

        Assert.Equal(1, js.Llamadas(OverlayJsModule.ScrollSpyFunction));
        var argumentos = js.Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments;
        Assert.IsType<ElementReference>(argumentos[0]);
        Assert.Null(argumentos[1]);
        var opciones = js.OpcionesDelScrollspy();
        Assert.Equal(["uno", "dos", "tres", "portada"], Assert.IsType<string[]>(opciones["ids"]));
        Assert.Equal(100, opciones["offset"]);
        Assert.Equal(true, opciones["smooth"]);
    }

    [Fact]
    public void Interactive_WithContainer_PassesItsId()
    {
        var js = CarruselJs.Configurar(JSInterop);

        Render<ScrollspyDePrueba>(p => p.Add(c => c.ContainerId, "caja"));

        Assert.Equal("caja", js.Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments[1]);
    }

    [Fact]
    public async Task SectionReached_MarksItsLinkAndNotifies()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Render<ScrollspyDePrueba>();
        var callbacks = js.CallbacksDelScrollspy();

        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate("dos"));

        Enlace(cut, "#dos").ShouldHaveClasses("active").ShouldHaveAria("current", "true");
        Enlace(cut, "#uno").ShouldNotHaveClasses("active");
        Assert.Equal(["dos"], cut.Instance.Cambios);
        Assert.Equal("dos", cut.Instance.ActiveSection);

        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate("uno"));

        Enlace(cut, "#uno").ShouldHaveClasses("active").ShouldHaveAria("current", "true");
        ElementoDeLista(cut).ShouldHaveClasses("active").ShouldHaveAria("current", "true");
        Enlace(cut, "#dos").ShouldNotHaveClasses("active").ShouldNotHaveAria("current");
        Assert.Equal(["dos", "uno"], cut.Instance.Cambios);
    }

    [Fact]
    public async Task SectionReached_SameOrNone_NotifiesOnlyChanges()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Render<ScrollspyDePrueba>();
        var callbacks = js.CallbacksDelScrollspy();

        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate("tres"));
        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate("tres"));
        await cut.InvokeAsync(() => callbacks.OnScrollspyActivate(null));

        Assert.Equal(["tres", null], cut.Instance.Cambios);
        Assert.Empty(cut.FindAll(".nav a.active:not([href='#portada'])"));
    }

    [Fact]
    public void ActiveSection_FromParent_MarksLink()
    {
        CarruselJs.Configurar(JSInterop);
        var cut = Render<ScrollspyDePrueba>();

        cut.Render(p => p.Add(c => c.ActiveSection, "tres"));

        Enlace(cut, "#tres").ShouldHaveClasses("active").ShouldHaveAria("current", "true");
        Assert.Empty(cut.Instance.Cambios);
    }

    [Fact]
    public async Task Options_Change_UpdateObserverWithoutReconnecting()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Render<ScrollspyDePrueba>();

        cut.Render(p => p.Add(c => c.Offset, 50).Add(c => c.Secciones, new[] { "uno", "dos" }));
        await cut.InvokeAsync(() => Task.CompletedTask);

        Assert.Equal(1, js.Llamadas(OverlayJsModule.ScrollSpyFunction));
        var actualizacion = js.Scrollspy.Invocations[OverlayJsHandle.UpdateFunction][^1];
        var opciones = Assert.IsType<Dictionary<string, object?>>(actualizacion.Arguments[0]);
        Assert.Equal(["uno", "dos", "portada"], Assert.IsType<string[]>(opciones["ids"]));
        Assert.Equal(50, opciones["offset"]);
    }

    [Fact]
    public void Container_Changes_ReconnectsObserver()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Render<ScrollspyDePrueba>();

        cut.Render(p => p.Add(c => c.ContainerId, "caja"));

        Assert.Equal(2, js.Llamadas(OverlayJsModule.ScrollSpyFunction));
        Assert.Equal(1, CarruselJs.Liberaciones(js.Scrollspy));
        Assert.Equal("caja", js.Modulo.Invocations[OverlayJsModule.ScrollSpyFunction][^1].Arguments[1]);
    }

    [Fact]
    public void WithoutAnchorLinks_DoesNotLoadModule()
    {
        var cut = Render(b =>
        {
            b.OpenComponent<Scrollspy>(0);
            b.AddAttribute(1, nameof(Scrollspy.ChildContent), (RenderFragment)(c =>
            {
                c.OpenComponent<NavItem>(0);
                c.AddAttribute(1, nameof(NavItem.Href), "otra-pagina");
                c.CloseComponent();
            }));
            b.CloseComponent();
        });

        Assert.Empty(JSInterop.Invocations);
        Assert.NotNull(cut.Find("a[href='otra-pagina']"));
    }

    [Fact]
    public void LinkOutsideScrollspy_IsNotMarkedByAnchor()
    {
        var cut = Render<NavItem>(p => p.Add(c => c.Href, "#uno"));

        cut.Find("a").ShouldNotHaveClasses("active").ShouldNotHaveAria("current");
    }

    [Fact]
    public async Task Dispose_ReleasesObserver()
    {
        var js = CarruselJs.Configurar(JSInterop);
        var cut = Render<ScrollspyDePrueba>();

        await cut.InvokeAsync(cut.Instance.Scrollspy.DisposeAsync().AsTask);

        Assert.Equal(1, CarruselJs.Liberaciones(js.Scrollspy));
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_NormalAnchorsWithoutJsAndWithIndicatedSection()
    {
        UsarStaticSsr();

        var cut = Render<ScrollspyDePrueba>(p => p.Add(c => c.ActiveSection, "dos"));

        Assert.Equal("#uno", Enlace(cut, "#uno").GetAttribute("href"));
        Enlace(cut, "#dos").ShouldHaveClasses("active").ShouldHaveAria("current", "true");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_WithoutJs()
    {
        UsarPrerender();

        var cut = Render<ScrollspyDePrueba>(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal("#tres", Enlace(cut, "#tres").GetAttribute("href"));
        Assert.Empty(JSInterop.Invocations);
    }
}
