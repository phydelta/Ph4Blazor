using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class TabsTests : Ph4BlazorTestContext
{
    public TabsTests() => SetRendererInfo(Interactivo);

    // Tabs inicio / perfil / (contacto, disabled) / ajustes.
    private IRenderedComponent<Tabs> RenderPestanas(Action<ComponentParameterCollectionBuilder<Tabs>>? parametros = null,
        bool contactoDeshabilitado = false) =>
        Render<Tabs>(p =>
        {
            parametros?.Invoke(p);
            p.AddChildContent<TabPanel>(t => t.Add(x => x.Name, "inicio").Add(x => x.Id, "inicio").Add(x => x.Title, "Inicio")
                .AddChildContent("<p class=\"c-inicio\">Contenido de inicio</p>"));
            p.AddChildContent<TabPanel>(t => t.Add(x => x.Name, "perfil").Add(x => x.Id, "perfil").Add(x => x.Title, "Perfil")
                .AddChildContent("<p class=\"c-perfil\">Contenido de perfil</p>"));
            p.AddChildContent<TabPanel>(t => t.Add(x => x.Name, "contacto").Add(x => x.Id, "contacto").Add(x => x.Title, "Contacto")
                .Add(x => x.Disabled, contactoDeshabilitado).AddChildContent("<p class=\"c-contacto\">Contenido de contacto</p>"));
            p.AddChildContent<TabPanel>(t => t.Add(x => x.Name, "ajustes").Add(x => x.Id, "ajustes").Add(x => x.Title, "Ajustes")
                .AddChildContent("<p class=\"c-ajustes\">Contenido de ajustes</p>"));
        });

    private static IElement Pestana(IRenderedComponent<Tabs> cut, string id) => cut.Find($"#{id}-tab");

    private static IElement Panel(IRenderedComponent<Tabs> cut, string id) => cut.Find($"#{id}");

    private static void ShouldBeActive(IRenderedComponent<Tabs> cut, string id)
    {
        Pestana(cut, id).ShouldHaveClasses("nav-link", "active").ShouldHaveAria("selected", "true");
        Assert.Equal("0", Pestana(cut, id).GetAttribute("tabindex"));
        Panel(cut, id).ShouldHaveClasses("tab-pane", "fade", "show", "active");
        Assert.Single(cut.FindAll("[role=tab][aria-selected=true]"));
        Assert.Single(cut.FindAll("[role=tabpanel].active"));
    }

    [Fact]
    public void Render_Default_RendersAriaTabsPattern()
    {
        var cut = Render<Tabs>(p => p.Add(t => t.AriaLabel, "Cuenta")
            .AddChildContent<TabPanel>(t => t.Add(x => x.Id, "a").Add(x => x.Title, "A").AddChildContent("Uno"))
            .AddChildContent<TabPanel>(t => t.Add(x => x.Id, "b").Add(x => x.Title, "B").AddChildContent("Dos")));

        cut.MarkupMatches("""
            <div>
              <ul class="nav nav-tabs" role="tablist" aria-label="Cuenta">
                <li class="nav-item" role="presentation">
                  <button id="a-tab" type="button" role="tab" class="nav-link active" aria-selected="true"
                          aria-controls="a" tabindex="0">A</button>
                </li>
                <li class="nav-item" role="presentation">
                  <button id="b-tab" type="button" role="tab" class="nav-link" aria-selected="false"
                          aria-controls="b" tabindex="-1">B</button>
                </li>
              </ul>
              <div class="tab-content">
                <div id="a" class="tab-pane fade show active" role="tabpanel" aria-labelledby="a-tab" tabindex="0">Uno</div>
                <div id="b" class="tab-pane fade" role="tabpanel" aria-labelledby="b-tab" tabindex="0">Dos</div>
              </div>
            </div>
            """);
    }

    [Fact]
    public void Render_WithoutIds_GeneratesIdsLinkingTabAndPanel()
    {
        var cut = Render<Tabs>(p => p.AddChildContent<TabPanel>(t => t.Add(x => x.Title, "A")));

        var pestana = cut.Find("[role=tab]");
        var panel = cut.Find("[role=tabpanel]");
        Assert.Equal(panel.Id, pestana.GetAttribute("aria-controls"));
        Assert.Equal(pestana.Id, panel.GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void Render_ActiveTab_ActivatesThatTab()
    {
        var cut = RenderPestanas(p => p.Add(t => t.ActiveTab, "perfil"));

        ShouldBeActive(cut, "perfil");
    }

    [Fact]
    public void Render_ActiveTabDisabledOrMissing_ActivatesFirstEnabled()
    {
        var cut = RenderPestanas(p => p.Add(t => t.ActiveTab, "contacto"), contactoDeshabilitado: true);

        ShouldBeActive(cut, "inicio");
        Pestana(cut, "contacto").ShouldHaveClasses("disabled");
        Assert.True(Pestana(cut, "contacto").HasAttribute("disabled"));
    }

    [Theory]
    [InlineData(NavVariant.Underline, NavFill.None, "nav nav-underline")]
    [InlineData(NavVariant.Pills, NavFill.Justified, "nav nav-pills nav-justified")]
    [InlineData(NavVariant.Segmented, NavFill.Fill, "nav p4b-nav-segmented nav-fill")]
    public void Render_VariantAndDistribution_UsesListClasses(NavVariant variante, NavFill reparto, string esperado)
    {
        var cut = RenderPestanas(p => p.Add(t => t.Variant, variante).Add(t => t.Fill, reparto));

        Assert.Equal(esperado, cut.Find("[role=tablist]").GetAttribute("class"));
    }

    [Fact]
    public void Render_Vertical_PlacesListAndPanelsInRowWithAriaOrientation()
    {
        var cut = RenderPestanas(p => p.Add(t => t.Vertical, true).Add(t => t.Variant, NavVariant.Pills));

        cut.Find("div").ShouldHaveClasses("d-flex", "align-items-start");
        cut.Find("[role=tablist]").ShouldHaveClasses("nav", "nav-pills", "flex-column", "me-3").ShouldHaveAria("orientation", "vertical");
    }

    [Fact]
    public void Render_WithClassNavClassAndContentClass_CombinesThem()
    {
        var cut = RenderPestanas(p => p.Add(t => t.Class, "mi-tabs").Add(t => t.NavClass, "fs-9").Add(t => t.ContentClass, "mt-3")
            .AddUnmatched("data-x", "1"));

        var raiz = cut.Find("div").ShouldHaveClasses("mi-tabs").ShouldHaveNoDuplicateClasses();
        Assert.Equal("1", raiz.GetAttribute("data-x"));
        cut.Find("[role=tablist]").ShouldHaveClasses("nav", "nav-tabs", "fs-9");
        cut.Find(".tab-content").ShouldHaveClasses("tab-content", "mt-3");
    }

    [Fact]
    public void Render_TabPanelWithClassAndAttributes_GoToPanel()
    {
        var cut = Render<Tabs>(p => p.AddChildContent<TabPanel>(t => t.Add(x => x.Title, "A").Add(x => x.Class, "p-3 tab-pane")
            .AddUnmatched("tabindex", "-1")));

        var panel = cut.Find("[role=tabpanel]").ShouldHaveClasses("tab-pane", "p-3").ShouldHaveNoDuplicateClasses();
        Assert.Equal("-1", panel.GetAttribute("tabindex"));
    }

    [Fact]
    public void Render_WithoutFade_DoesNotAddFade()
    {
        var cut = RenderPestanas(p => p.Add(t => t.Fade, false));

        Assert.Equal("tab-pane show active", Panel(cut, "inicio").GetAttribute("class"));
        Assert.Equal("tab-pane", Panel(cut, "perfil").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithHeader_UsesItAsTab()
    {
        RenderFragment cabecera = b => b.AddMarkupContent(0, "<span class=\"cab\">Pedidos</span>");
        var cut = Render<Tabs>(p => p.AddChildContent<TabPanel>(t => t.Add(x => x.Title, "No").Add(x => x.TitleContent, cabecera)));

        Assert.Equal("Pedidos", cut.Find("[role=tab] .cab").TextContent);
    }

    [Fact]
    public void Render_TabPanelOutsideTabs_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<TabPanel>());
    }

    [Fact]
    public void Click_OtherTab_ActivatesItAndNotifiesActiveTabChanged()
    {
        string? activa = null;
        var cut = RenderPestanas(p => p.Add(t => t.ActiveTabChanged, v => activa = v));

        Pestana(cut, "perfil").Click();

        ShouldBeActive(cut, "perfil");
        Assert.Equal("-1", Pestana(cut, "inicio").GetAttribute("tabindex"));
        Assert.Equal("perfil", activa);
    }

    [Fact]
    public void Click_ActiveTab_DoesNotNotify()
    {
        var cambios = 0;
        var cut = RenderPestanas(p => p.Add(t => t.ActiveTabChanged, _ => cambios++));

        Pestana(cut, "inicio").Click();

        Assert.Equal(0, cambios);
    }

    [Fact]
    public void ActiveTab_ChangedFromOutside_ActivatesTab()
    {
        var cut = RenderPestanas();

        cut.Render(p => p.Add(t => t.ActiveTab, "ajustes"));

        ShouldBeActive(cut, "ajustes");
    }

    [Fact]
    public async Task SelectAsync_ByName_ActivatesTab()
    {
        var cut = RenderPestanas();

        await cut.InvokeAsync(() => cut.Instance.SelectAsync("perfil"));

        ShouldBeActive(cut, "perfil");
        Assert.Equal("perfil", cut.Instance.Active?.Name);
    }

    [Theory]
    [InlineData("inicio", "ArrowRight", "perfil")]
    [InlineData("perfil", "ArrowLeft", "inicio")]
    [InlineData("perfil", "ArrowRight", "ajustes")] // skips the disabled one
    [InlineData("ajustes", "ArrowRight", "inicio")] // wraps around
    [InlineData("inicio", "ArrowLeft", "ajustes")]
    [InlineData("perfil", "Home", "inicio")]
    [InlineData("inicio", "End", "ajustes")]
    public void Keyboard_ArrowsHomeAndEnd_ActivateAndFocusTab(string desde, string tecla, string hasta)
    {
        var cut = RenderPestanas(p => p.Add(t => t.ActiveTab, desde), contactoDeshabilitado: true);

        Pestana(cut, desde).KeyDown(new KeyboardEventArgs { Key = tecla });

        ShouldBeActive(cut, hasta);
        var enfocado = Assert.IsType<ElementReference>(JSInterop.VerifyFocusAsyncInvoke().Arguments[0]);
        var panel = cut.FindComponents<TabPanel>().Single(p => p.Instance.Name == hasta).Instance;
        Assert.Equal(panel.TabElement.Id, enfocado.Id);
    }

    [Fact]
    public void Keyboard_OtherKey_DoesNothing()
    {
        var cut = RenderPestanas();

        Pestana(cut, "inicio").KeyDown(new KeyboardEventArgs { Key = "a" });

        ShouldBeActive(cut, "inicio");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Keyboard_InRtl_LeftAndRightArrowsAreSwapped()
    {
        var cut = Render<CascadingValue<ThemeSettings>>(p => p.Add(c => c.Value, new ThemeSettings { IsRtl = true })
            .AddChildContent<Tabs>(t => t
                .AddChildContent<TabPanel>(x => x.Add(y => y.Id, "a").Add(y => y.Title, "A"))
                .AddChildContent<TabPanel>(x => x.Add(y => y.Id, "b").Add(y => y.Title, "B"))));

        cut.Find("#a-tab").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });

        cut.Find("#b-tab").ShouldHaveAria("selected", "true");
    }

    [Fact]
    public void Keyboard_Vertical_UsesUpAndDown()
    {
        var cut = RenderPestanas(p => p.Add(t => t.Vertical, true));

        Pestana(cut, "inicio").KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        ShouldBeActive(cut, "inicio");

        Pestana(cut, "inicio").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        ShouldBeActive(cut, "perfil");

        Pestana(cut, "perfil").KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });
        ShouldBeActive(cut, "inicio");
    }

    [Fact]
    public void Render_Default_RendersContentOfAllPanels()
    {
        var cut = RenderPestanas();

        Assert.Single(cut.FindAll(".c-inicio"));
        Assert.Single(cut.FindAll(".c-ajustes"));
    }

    [Fact]
    public void Render_Lazy_RendersOnlyVisitedPanels()
    {
        var cut = RenderPestanas(p => p.Add(t => t.Lazy, true));

        Assert.Single(cut.FindAll(".c-inicio"));
        Assert.Empty(cut.FindAll(".c-perfil"));
        Assert.Single(cut.FindAll("#perfil[role=tabpanel]"));

        Pestana(cut, "perfil").Click();
        Pestana(cut, "inicio").Click();

        // The already visited one is kept (KeepAlive by default).
        Assert.Single(cut.FindAll(".c-perfil"));
        Assert.Empty(cut.FindAll(".c-ajustes"));
    }

    [Fact]
    public void Render_WithoutKeepAlive_RendersOnlyActivePanel()
    {
        var cut = RenderPestanas(p => p.Add(t => t.KeepAlive, false));

        Assert.Single(cut.FindAll(".c-inicio"));
        Assert.Empty(cut.FindAll(".c-perfil"));

        Pestana(cut, "perfil").Click();

        Assert.Empty(cut.FindAll(".c-inicio"));
        Assert.Single(cut.FindAll(".c-perfil"));
    }

    [Fact]
    public void Render_LazyOnOnePanel_ReplacesTabsOne()
    {
        var cut = Render<Tabs>(p => p
            .AddChildContent<TabPanel>(t => t.Add(x => x.Title, "A").AddChildContent("<i class=\"a\"></i>"))
            .AddChildContent<TabPanel>(t => t.Add(x => x.Title, "B").Add(x => x.Lazy, true).AddChildContent("<i class=\"b\"></i>"))
            .AddChildContent<TabPanel>(t => t.Add(x => x.Title, "C").AddChildContent("<i class=\"c\"></i>")));

        Assert.Empty(cut.FindAll("i.b"));
        Assert.Single(cut.FindAll("i.c"));
    }

    [Fact]
    public void Render_StaticSsr_RendersTabsAndInitialPanelWithOthersDisabled()
    {
        UsarStaticSsr();

        var cut = RenderPestanas(p => p.Add(t => t.ActiveTab, "perfil"));

        Assert.Equal(4, cut.FindAll("[role=tab]").Count);
        ShouldBeActive(cut, "perfil");
        // Without interactivity you cannot switch tabs: the inactive ones must not look usable.
        Assert.False(Pestana(cut, "perfil").HasAttribute("disabled"));
        Assert.All(new[] { "inicio", "contacto", "ajustes" }, id => Assert.True(Pestana(cut, id).HasAttribute("disabled")));
        // The content of inactive panels stays in the DOM (hidden by CSS), as in interactive.
        Assert.Single(cut.FindAll("p.c-ajustes"));
    }

    [Fact]
    public void Render_Prerender_TabsEnabledAsInInteractive()
    {
        UsarPrerender();

        var cut = RenderPestanas(p => p.Add(t => t.ActiveTab, "perfil").SetAssignedRenderMode(RenderMode.InteractiveAuto));

        ShouldBeActive(cut, "perfil");
        Assert.Empty(cut.FindAll("[role=tab][disabled]"));
    }

    [Fact]
    public void Render_StaticSsrWithDisabledTab_StaysDisabledAndActiveEnabled()
    {
        UsarStaticSsr();

        var cut = RenderPestanas(contactoDeshabilitado: true);

        ShouldBeActive(cut, "inicio");
        Assert.False(Pestana(cut, "inicio").HasAttribute("disabled"));
        Assert.True(Pestana(cut, "contacto").HasAttribute("disabled"));
        Pestana(cut, "contacto").ShouldHaveClasses("disabled");
    }

    [Fact]
    public void Dispose_RemovedPanel_TabDisappearsAndAnotherActivates()
    {
        var mostrarPrimero = true;
        var cut = Render<Tabs>(p => p.AddChildContent(b =>
        {
            if (mostrarPrimero)
            {
                b.OpenComponent<TabPanel>(0);
                b.AddComponentParameter(1, nameof(TabPanel.Id), "a");
                b.CloseComponent();
            }
            b.OpenComponent<TabPanel>(2);
            b.AddComponentParameter(3, nameof(TabPanel.Id), "b");
            b.CloseComponent();
        }));
        cut.Find("#a-tab").ShouldHaveAria("selected", "true");

        mostrarPrimero = false;
        cut.Render();

        Assert.Single(cut.FindAll("[role=tab]"));
        cut.Find("#b-tab").ShouldHaveAria("selected", "true");
    }
}
