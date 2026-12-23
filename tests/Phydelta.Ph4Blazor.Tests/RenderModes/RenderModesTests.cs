using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.RenderModes;

/// <summary>
/// Behavior of the components depending on the render mode (issue #60, docs/render-modes.md): in Static SSR there are no
/// "dead" interactive elements left; in the prerender of an interactive mode the markup is the same as in
/// interactive mode (without flicker on startup).
/// </summary>
public class RenderModesTests : Ph4BlazorTestContext
{
    // Ph4ComponentBase.IsStaticRendering / IsPrerendering.

    [Fact]
    public void IsStaticRendering_WithoutModeOrInteractivity_IsTrueAndNotPrerender()
    {
        UsarStaticSsr();

        var sonda = Render<SondaDeModo>().Find("span");

        Assert.Equal("true", sonda.GetAttribute("data-static"));
        Assert.Equal("false", sonda.GetAttribute("data-prerender"));
    }

    [Theory]
    [MemberData(nameof(ModosInteractivos))]
    public void IsPrerendering_WithModeWithoutInteractivity_IsTrueAndNotStatic(string modo)
    {
        UsarPrerender();

        var sonda = Render<SondaDeModo>(ps => ps.SetAssignedRenderMode(Modo(modo))).Find("span");

        Assert.Equal("false", sonda.GetAttribute("data-static"));
        Assert.Equal("true", sonda.GetAttribute("data-prerender"));
    }

    [Fact]
    public void Helpers_Interactive_NeitherStaticNorPrerender()
    {
        var sonda = Render<SondaDeModo>(ps => ps.SetAssignedRenderMode(RenderMode.InteractiveServer)).Find("span");

        Assert.Equal("false", sonda.GetAttribute("data-static"));
        Assert.Equal("false", sonda.GetAttribute("data-prerender"));
    }

    [Fact]
    public void Helpers_InteractiveWithoutAssignedMode_IsNotStatic()
    {
        // BlazorWebView or an interactive renderer without a mode (bUnit's default in these tests).
        var sonda = Render<SondaDeModo>().Find("span");

        Assert.Equal("false", sonda.GetAttribute("data-static"));
    }

    // Alert.

    [Fact]
    public void Alert_DismissibleInStaticSsr_DoesNotRenderButtonOrCloseClasses()
    {
        UsarStaticSsr();

        var cut = Render<Alert>(ps => ps.Add(c => c.Dismissible, true).AddChildContent("Aviso"));

        Assert.Empty(cut.FindAll("button"));
        cut.Find("[role='alert']").ShouldNotHaveClasses("alert-dismissible", "fade", "show");
    }

    [Fact]
    public void Alert_DismissibleInPrerender_RendersButtonAsInteractive()
    {
        UsarPrerender();

        var cut = Render<Alert>(ps => ps.Add(c => c.Dismissible, true).AddChildContent("Aviso")
            .SetAssignedRenderMode(RenderMode.InteractiveAuto));

        Assert.False(cut.Find("button.btn-close").HasAttribute("disabled"));
        cut.Find("[role='alert']").ShouldHaveClasses("alert-dismissible", "fade", "show");
    }

    // Button.

    [Fact]
    public void Button_WithOnClickInStaticSsr_RendersDisabled()
    {
        UsarStaticSsr();

        var cut = Render<Button>(ps => ps.Add(c => c.OnClick, (MouseEventArgs _) => { }).AddChildContent("Guardar"));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Button_WithOnClickInPrerender_RendersEnabled()
    {
        UsarPrerender();

        var cut = Render<Button>(ps => ps.Add(c => c.OnClick, (MouseEventArgs _) => { }).AddChildContent("Guardar")
            .SetAssignedRenderMode(RenderMode.InteractiveWebAssembly));

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Button_WithoutOnClickInStaticSsr_MarkupUnchanged()
    {
        UsarStaticSsr();

        var cut = Render<Button>(ps => ps.AddUnmatched("data-bs-toggle", "collapse").AddChildContent("Mostrar"));

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Button_SubmitWithOnClickInStaticSsr_StaysEnabledForForm()
    {
        UsarStaticSsr();

        var cut = Render<Button>(ps => ps.Add(c => c.Type, ButtonType.Submit)
            .Add(c => c.OnClick, (MouseEventArgs _) => { }).AddChildContent("Enviar"));

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Button_LinkWithOnClickInStaticSsr_KeepsHref()
    {
        UsarStaticSsr();

        var cut = Render<Button>(ps => ps.Add(c => c.Href, "/pedidos")
            .Add(c => c.OnClick, (MouseEventArgs _) => { }).AddChildContent("Pedidos"));

        var enlace = cut.Find("a");
        Assert.Equal("/pedidos", enlace.GetAttribute("href"));
        enlace.ShouldNotHaveAria("disabled");
    }

    // CloseButton.

    [Fact]
    public void CloseButton_WithOnClickInStaticSsr_RendersDisabled()
    {
        UsarStaticSsr();

        var cut = Render<CloseButton>(ps => ps.Add(c => c.OnClick, (MouseEventArgs _) => { }));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void CloseButton_WithoutOnClickInStaticSsr_MarkupUnchanged()
    {
        UsarStaticSsr();

        var cut = Render<CloseButton>();

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    // ListGroupItem.

    [Fact]
    public void ListGroupItem_WithOnClickInStaticSsr_RendersButtonDisabled()
    {
        UsarStaticSsr();

        var cut = Render<ListGroupItem>(ps => ps.Add(c => c.OnClick, (MouseEventArgs _) => { }).AddChildContent("Mensajes"));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void ListGroupItem_WithOnClickInPrerender_RendersButtonEnabled()
    {
        UsarPrerender();

        var cut = Render<ListGroupItem>(ps => ps.Add(c => c.OnClick, (MouseEventArgs _) => { }).AddChildContent("Mensajes")
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void ListGroupItem_LinkInStaticSsr_WorksAsLink()
    {
        UsarStaticSsr();

        var cut = Render<ListGroupItem>(ps => ps.Add(c => c.Href, "/mensajes").AddChildContent("Mensajes"));

        Assert.Equal("/mensajes", cut.Find("a").GetAttribute("href"));
    }

    // Pagination.

    [Fact]
    public void Pagination_ButtonsInStaticSsr_AllDisabledWithCurrentMarked()
    {
        UsarStaticSsr();

        var cut = Render<Pagination>(ps => ps.Add(c => c.TotalPages, 5).Add(c => c.CurrentPage, 3));

        Assert.All(cut.FindAll("button"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.Equal("3", cut.Find("[aria-current='page']").TextContent);
    }

    [Fact]
    public void Pagination_ButtonsInPrerender_DisablesOnlyUnavailable()
    {
        UsarPrerender();

        var cut = Render<Pagination>(ps => ps.Add(c => c.TotalPages, 5).Add(c => c.CurrentPage, 1)
            .SetAssignedRenderMode(RenderMode.InteractiveAuto));

        var deshabilitados = cut.FindAll("button[disabled]");
        Assert.Single(deshabilitados);
        Assert.Equal("Página anterior", deshabilitados[0].GetAttribute("aria-label"));
    }

    [Fact]
    public void Pagination_LinksInStaticSsr_RendersHrefs()
    {
        UsarStaticSsr();

        var cut = Render<Pagination>(ps => ps.Add(c => c.TotalPages, 3).Add(c => c.CurrentPage, 1)
            .Add(c => c.PageHref, p => $"/lista?pagina={p}"));

        Assert.Empty(cut.FindAll("button"));
        Assert.Contains(cut.FindAll("a"), a => a.GetAttribute("href") == "/lista?pagina=2");
    }

    // InputColorScheme.

    [Fact]
    public void InputColorScheme_ControlledInStaticSsr_DisablesRadios()
    {
        UsarStaticSsr();

        var cut = Render<InputColorScheme>(ps => ps.Add(c => c.Value, ColorScheme.Dark)
            .Add(c => c.ValueChanged, (ColorScheme _) => { }));

        Assert.All(cut.FindAll("input[type='radio']"), r => Assert.True(r.HasAttribute("disabled")));
    }

    [Fact]
    public void InputColorScheme_BoundToThemeInStaticSsr_HandledByScriptAndEnabled()
    {
        UsarStaticSsr();

        var cut = Render<InputColorScheme>();

        Assert.All(cut.FindAll("input[type='radio']"), r =>
        {
            Assert.False(r.HasAttribute("disabled"));
            Assert.True(r.HasAttribute("data-p4b-color-scheme"));
        });
    }

    [Fact]
    public void ThemeToggle_InPrerender_HandledByScriptUntilInteractive()
    {
        UsarPrerender();

        var cut = Render<ThemeToggle>(ps => ps.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.True(cut.Find("button").HasAttribute("data-p4b-theme-toggle"));
    }

    public static TheoryData<string> ModosInteractivos => ["server", "wasm", "auto"];

    private static IComponentRenderMode Modo(string modo) => modo switch
    {
        "server" => RenderMode.InteractiveServer,
        "wasm" => RenderMode.InteractiveWebAssembly,
        _ => RenderMode.InteractiveAuto,
    };
}
