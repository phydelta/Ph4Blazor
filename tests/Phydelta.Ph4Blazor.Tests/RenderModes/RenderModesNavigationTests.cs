using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.RenderModes;

/// <summary>
/// Collapse, Accordion, Nav and Tabs (#14) depending on the render mode (docs/render-modes.md): in Static SSR they do not leave
/// dead controls (Accordion falls back to <c>&lt;details&gt;</c>, the buttons are disabled) and they do not load JavaScript;
/// in the prerender of an interactive mode the markup is exactly that of the first interactive render.
/// </summary>
public class RenderModesNavigationTests : Ph4BlazorTestContext
{
    // Markup of the prerender (static renderer with assigned mode) versus the interactive one, with the same
    // parameters. Fixed ids: the generated ones change on every render.
    private string Prerender<TComponent>(Action<ComponentParameterCollectionBuilder<TComponent>> parametros)
        where TComponent : IComponent
    {
        UsarPrerender();
        var markup = Render<TComponent>(ps =>
        {
            parametros(ps);
            ps.SetAssignedRenderMode(RenderMode.InteractiveAuto);
        }).Markup;
        SetRendererInfo(Interactivo);
        return markup;
    }

    // Collapse.

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Collapse_InStaticSsr_RendersInitialStateWithoutJavaScript(bool abierto)
    {
        UsarStaticSsr();

        var cut = Render<Collapse>(ps => ps.Add(c => c.Id, "detalle").Add(c => c.Expanded, abierto).AddChildContent("Texto"));

        Assert.Equal(abierto ? "collapse show" : "collapse", cut.Find("#detalle").GetAttribute("class"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Collapse_InPrerender_SameMarkupAsInteractiveWithoutJavaScript()
    {
        Action<ComponentParameterCollectionBuilder<Collapse>> parametros = ps => ps.Add(c => c.Id, "detalle")
            .Add(c => c.Expanded, true).AddChildContent("Texto");
        var prerender = Prerender(parametros);

        Render(parametros).MarkupMatches(prerender);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Collapse_OpenButtonInStaticSsr_RendersDisabled()
    {
        // The component has no controls of its own: the consumer's trigger (Button with OnClick) is disabled.
        UsarStaticSsr();

        var cut = Render<Button>(ps => ps.Add(b => b.OnClick, (MouseEventArgs _) => { })
            .AddUnmatched("aria-controls", "detalle").AddChildContent("Detalle"));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    // Accordion.

    [Fact]
    public void Accordion_InStaticSsr_DegradesToDetailsWithoutButtonsOrJavaScript()
    {
        UsarStaticSsr();

        var cut = Render<Accordion>(ps => ps.Add(a => a.Id, "faq")
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "a").Add(x => x.Title, "A").Add(x => x.Expanded, true))
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "b").Add(x => x.Title, "B")));

        Assert.Equal(2, cut.FindAll("details[name=faq]").Count);
        Assert.Empty(cut.FindAll("button"));
        Assert.Empty(cut.FindAll("[role=region]"));
        cut.Find("summary").ShouldHaveClasses("accordion-header", "p4b-accordion-summary");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Accordion_InPrerender_SameMarkupAsInteractive()
    {
        Action<ComponentParameterCollectionBuilder<Accordion>> parametros = ps => ps.Add(a => a.Id, "faq")
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "a").Add(x => x.Title, "A").Add(x => x.Expanded, true))
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "b").Add(x => x.Title, "B"));
        var prerender = Prerender(parametros);

        var cut = Render(parametros);

        cut.MarkupMatches(prerender);
        Assert.Empty(cut.FindAll("details"));
        Assert.Equal(2, cut.FindAll("button.accordion-button").Count);
    }

    // Nav.

    [Fact]
    public void Nav_InStaticSsr_UsableLinksAndOnClickButtonsDisabled()
    {
        UsarStaticSsr();

        var cut = Render<Nav>(ps => ps
            .AddChildContent<NavItem>(i => i.Add(x => x.Href, "/inicio").AddChildContent("Inicio"))
            .AddChildContent<NavItem>(i => i.Add(x => x.OnClick, (MouseEventArgs _) => { }).AddChildContent("Acción")));

        Assert.Equal("/inicio", cut.Find("a.nav-link").GetAttribute("href"));
        Assert.True(cut.Find("button.nav-link").HasAttribute("disabled"));
    }

    [Fact]
    public void Nav_InPrerender_SameMarkupAsInteractive()
    {
        Action<ComponentParameterCollectionBuilder<Nav>> parametros = ps => ps
            .AddChildContent<NavItem>(i => i.Add(x => x.Href, "/inicio").Add(x => x.Active, true).AddChildContent("Inicio"))
            .AddChildContent<NavItem>(i => i.Add(x => x.OnClick, (MouseEventArgs _) => { }).AddChildContent("Acción"));
        var prerender = Prerender(parametros);

        var cut = Render(parametros);

        cut.MarkupMatches(prerender);
        Assert.False(cut.Find("button.nav-link").HasAttribute("disabled"));
    }

    // Tabs.

    [Fact]
    public void Tabs_InStaticSsr_OnlyActiveTabEnabled()
    {
        UsarStaticSsr();

        var cut = Render<Tabs>(ps => ps.Add(t => t.ActiveTab, "b")
            .AddChildContent<TabPanel>(p => p.Add(x => x.Id, "a").Add(x => x.Name, "a").Add(x => x.Title, "A"))
            .AddChildContent<TabPanel>(p => p.Add(x => x.Id, "b").Add(x => x.Name, "b").Add(x => x.Title, "B")));

        Assert.True(cut.Find("#a-tab").HasAttribute("disabled"));
        Assert.False(cut.Find("#b-tab").HasAttribute("disabled"));
        cut.Find("#b").ShouldHaveClasses("tab-pane", "show", "active");
    }

    [Fact]
    public void Tabs_InPrerender_SameMarkupAsInteractive()
    {
        Action<ComponentParameterCollectionBuilder<Tabs>> parametros = ps => ps.Add(t => t.ActiveTab, "b")
            .AddChildContent<TabPanel>(p => p.Add(x => x.Id, "a").Add(x => x.Name, "a").Add(x => x.Title, "A").AddChildContent("Uno"))
            .AddChildContent<TabPanel>(p => p.Add(x => x.Id, "b").Add(x => x.Name, "b").Add(x => x.Title, "B").AddChildContent("Dos"));
        var prerender = Prerender(parametros);

        var cut = Render(parametros);

        cut.MarkupMatches(prerender);
        Assert.Empty(cut.FindAll("[role=tab][disabled]"));
    }
}
