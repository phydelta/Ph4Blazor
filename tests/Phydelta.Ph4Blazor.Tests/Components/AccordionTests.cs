using Phydelta.Ph4Blazor.Styling;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class AccordionTests : Ph4BlazorTestContext
{
    public AccordionTests() => SetRendererInfo(Interactivo);

    // Three items without animation (no JS); the second one open.
    private IRenderedComponent<Accordion> RenderTres(Action<ComponentParameterCollectionBuilder<Accordion>>? parametros = null,
        Action<bool>? cambioPrimero = null) =>
        Render<Accordion>(p =>
        {
            p.Add(a => a.Animated, false);
            parametros?.Invoke(p);
            p.AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "Uno").Add(x => x.Id, "uno")
                .Add(x => x.ExpandedChanged, v => cambioPrimero?.Invoke(v)).AddChildContent("Cuerpo uno"));
            p.AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "Dos").Add(x => x.Id, "dos").Add(x => x.Expanded, true)
                .AddChildContent("Cuerpo dos"));
            p.AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "Tres").Add(x => x.Id, "tres").AddChildContent("Cuerpo tres"));
        });

    private static IElement Boton(IRenderedComponent<Accordion> cut, string id) => cut.Find($"#{id}-button");

    private static IElement Contenido(IRenderedComponent<Accordion> cut, string id) => cut.Find($"#{id}-collapse");

    [Fact]
    public void Render_Default_RendersBootstrapMarkup()
    {
        var cut = Render<Accordion>(p => p.Add(a => a.Id, "faq").AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "envio")
            .Add(x => x.Title, "¿Cuánto tarda?").Add(x => x.Expanded, true).AddChildContent("<strong>Poco</strong>")));

        cut.MarkupMatches("""
            <div id="faq" class="accordion">
              <div id="envio" class="accordion-item">
                <h2 class="accordion-header">
                  <button id="envio-button" class="accordion-button" type="button" aria-expanded="true"
                          aria-controls="envio-collapse">¿Cuánto tarda?</button>
                </h2>
                <div id="envio-collapse" class="accordion-collapse collapse show" role="region"
                     aria-labelledby="envio-button">
                  <div class="accordion-body"><strong>Poco</strong></div>
                </div>
              </div>
            </div>
            """);
    }

    [Fact]
    public void Render_Closed_ButtonCollapsedAndAriaExpandedFalse()
    {
        var cut = RenderTres();

        Boton(cut, "uno").ShouldHaveClasses("accordion-button", "collapsed").ShouldHaveAria("expanded", "false");
        Contenido(cut, "uno").ShouldNotHaveClasses("show");
        Boton(cut, "dos").ShouldNotHaveClasses("collapsed").ShouldHaveAria("expanded", "true");
        Contenido(cut, "dos").ShouldHaveClasses("show");
    }

    [Fact]
    public void Render_WithoutId_GeneratesIdsLinkingButtonAndRegion()
    {
        var cut = Render<Accordion>(p => p.AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "A")));

        var boton = cut.Find("button");
        var region = cut.Find("[role=region]");
        Assert.False(string.IsNullOrEmpty(boton.Id));
        Assert.Equal(region.Id, boton.GetAttribute("aria-controls"));
        Assert.Equal(boton.Id, region.GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void Render_FlushAndArrowIcon_AddsThemeClasses()
    {
        var cut = Render<Accordion>(p => p.Add(a => a.Flush, true).Add(a => a.IconStyle, AccordionIcon.Arrow));

        Assert.Equal("accordion accordion-flush", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithClassAndAttributes_MergesIntoAccordionAndItem()
    {
        var cut = Render<Accordion>(p => p.Add(a => a.Class, "mt-2 accordion").AddUnmatched("data-a", "1")
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Class, "border-top accordion-item").Add(x => x.Style, "color: red")
                .Add(x => x.BodyClass, "small").AddUnmatched("data-b", "2")));

        cut.Find(".accordion").ShouldHaveClasses("accordion", "mt-2").ShouldHaveNoDuplicateClasses();
        Assert.Equal("1", cut.Find(".accordion").GetAttribute("data-a"));
        var item = cut.Find(".accordion-item").ShouldHaveClasses("border-top").ShouldHaveNoDuplicateClasses();
        Assert.Equal("color: red", item.GetAttribute("style"));
        Assert.Equal("2", item.GetAttribute("data-b"));
        cut.Find(".accordion-body").ShouldHaveClasses("accordion-body", "small");
    }

    [Theory]
    [InlineData(3, "h3")]
    [InlineData(5, "h5")]
    public void Render_HeadingLevel_UsesIndicatedElement(int nivel, string elemento)
    {
        var cut = Render<Accordion>(p => p.Add(a => a.HeadingLevel, nivel).AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "A")));

        Assert.Equal(elemento, cut.Find(".accordion-header").LocalName);
    }

    [Fact]
    public void Render_LevelOnItem_ReplacesAccordionLevel()
    {
        var cut = Render<Accordion>(p => p.AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "A").Add(x => x.HeadingLevel, 4)));

        Assert.Equal("h4", cut.Find(".accordion-header").LocalName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Render_LevelOutOfRange_Throws(int nivel)
    {
        Assert.Throws<InvalidOperationException>(() => Render<Accordion>(p => p.Add(a => a.HeadingLevel, nivel)));
    }

    [Fact]
    public void Render_WithHeader_UsesItInsteadOfTitle()
    {
        RenderFragment cabecera = b => b.AddMarkupContent(0, "<span class=\"cabecera\">Con icono</span>");
        var cut = Render<Accordion>(p => p.AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "No").Add(x => x.TitleContent, cabecera)));

        Assert.Equal("Con icono", cut.Find("button .cabecera").TextContent);
        Assert.DoesNotContain("No", cut.Find("button").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Click_ClosedItem_OpensItAndClosesOpened()
    {
        bool? cambio = null;
        var cut = RenderTres(cambioPrimero: v => cambio = v);

        Boton(cut, "uno").Click();

        Boton(cut, "uno").ShouldHaveAria("expanded", "true").ShouldNotHaveClasses("collapsed");
        Contenido(cut, "uno").ShouldHaveClasses("show");
        Boton(cut, "dos").ShouldHaveAria("expanded", "false");
        Contenido(cut, "dos").ShouldNotHaveClasses("show");
        Assert.True(cambio);
    }

    [Fact]
    public void Click_OpenItem_Closes()
    {
        var cut = RenderTres();

        Boton(cut, "dos").Click();

        Assert.Empty(cut.FindAll(".collapse.show"));
        Assert.All(cut.FindAll(".accordion-button"), b => b.ShouldHaveAria("expanded", "false"));
    }

    [Fact]
    public void Click_AlwaysOpen_DoesNotCloseOthers()
    {
        var cut = RenderTres(p => p.Add(a => a.AlwaysOpen, true));

        Boton(cut, "uno").Click();
        Boton(cut, "tres").Click();

        Assert.Equal(3, cut.FindAll(".collapse.show").Count);
    }

    [Fact]
    public void Click_ClosesOtherItem_NotifiesItsExpandedChanged()
    {
        bool? cambio = null;
        var cut = Render<Accordion>(p => p.Add(a => a.Animated, false)
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "a").Add(x => x.Expanded, true).Add(x => x.ExpandedChanged, v => cambio = v))
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "b")));

        Boton(cut, "b").Click();

        Assert.False(cambio);
    }

    [Fact]
    public void Expanded_ChangedFromOutside_OpensItem()
    {
        // Without Accordion, the item animates: reduce motion (duration 0) so as not to wait for the transition.
        JSInterop.SetupModule(Collapse.ModulePath).Setup<double[]>(Collapse.MeasureFunction, _ => true).SetResult([10, 10, 0]);
        var cut = Render<AccordionItem>(p => p.Add(x => x.Id, "solo").Add(x => x.Title, "Solo"));

        cut.Render(p => p.Add(x => x.Expanded, true));

        cut.Find("#solo-button").ShouldHaveAria("expanded", "true");
    }

    [Fact]
    public void Expanded_Animated_LoadsModuleAndAnimatesContent()
    {
        var modulo = JSInterop.SetupModule(Collapse.ModulePath);
        modulo.Setup<double[]>(Collapse.MeasureFunction, _ => true).SetResult([40, 40, 350]);
        var cut = Render<Accordion>(p => p.AddChildContent<AccordionItem>(i => i.Add(x => x.Id, "a").Add(x => x.Title, "A")));

        cut.Find("#a-button").Click();

        // The height is set by Collapse.razor.js via CSSOM (no style attribute, #75).
        cut.WaitForAssertion(() => Assert.Equal(Collapse.SizeContent, modulo.Invocations[Collapse.MeasureFunction][0].Arguments[2]));
        cut.Find("#a-collapse").ShouldHaveClasses("accordion-collapse", "collapsing");
        Assert.Null(cut.Find("#a-collapse").GetAttribute("style"));
    }

    [Fact]
    public async Task ShowAsyncAndHideAsync_FromCode_OpenAndClose()
    {
        var cut = RenderTres();
        var uno = cut.FindComponents<AccordionItem>()[0];

        await cut.InvokeAsync(uno.Instance.ShowAsync);
        Assert.True(uno.Instance.IsExpanded);
        Assert.False(cut.FindComponents<AccordionItem>()[1].Instance.IsExpanded);

        await cut.InvokeAsync(uno.Instance.HideAsync);
        Assert.Empty(cut.FindAll(".collapse.show"));
    }

    [Fact]
    public void Render_StaticSsr_DegradesToDetailsAndSummary()
    {
        UsarStaticSsr();

        var cut = RenderTres(p => p.Add(a => a.Id, "faq"));

        var details = cut.FindAll("details");
        Assert.Equal(3, details.Count);
        Assert.Empty(cut.FindAll("button"));
        Assert.All(details, d => Assert.Equal("faq", d.GetAttribute("name")));
        Assert.False(details[0].HasAttribute("open"));
        Assert.True(details[1].HasAttribute("open"));
        details[1].ShouldHaveClasses("accordion-item");
        Assert.Equal("dos", details[1].Id);
        var summary = details[1].QuerySelector("summary")!.ShouldHaveClasses("accordion-header", "p4b-accordion-summary");
        summary.QuerySelector("span")!.ShouldHaveClasses("accordion-button", "collapsed");
        Assert.Equal("Dos", summary.TextContent.Trim());
        details[1].QuerySelector("div")!.ShouldHaveClasses("accordion-collapse", "collapse", "show");
        Assert.Equal("Cuerpo dos", details[1].QuerySelector(".accordion-body")!.TextContent);
    }

    [Fact]
    public void Render_StaticSsrAlwaysOpen_DetailsDoNotShareName()
    {
        UsarStaticSsr();

        var cut = RenderTres(p => p.Add(a => a.AlwaysOpen, true));

        Assert.All(cut.FindAll("details"), d => Assert.False(d.HasAttribute("name")));
    }

    [Fact]
    public void Render_StaticSsrWithoutId_DetailsShareGeneratedName()
    {
        UsarStaticSsr();

        var cut = RenderTres();

        var nombres = cut.FindAll("details").Select(d => d.GetAttribute("name")).Distinct().ToArray();
        Assert.Single(nombres);
        Assert.False(string.IsNullOrEmpty(nombres[0]));
    }

    [Fact]
    public void Render_PrerenderOfInteractiveComponent_UsesInteractiveMarkup()
    {
        UsarPrerender();

        var cut = Render<AccordionItem>(p => p.Add(x => x.Title, "A").SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Empty(cut.FindAll("details"));
        Assert.Single(cut.FindAll("button.accordion-button"));
    }

    [Fact]
    public void Dispose_RemovedItem_StopsClosingOthers()
    {
        var mostrarUno = true;
        var cut = Render<Accordion>(p => p.Add(a => a.Animated, false).AddChildContent(b =>
        {
            if (mostrarUno)
            {
                b.OpenComponent<AccordionItem>(0);
                b.AddComponentParameter(1, nameof(AccordionItem.Id), "a");
                b.AddComponentParameter(2, nameof(AccordionItem.Expanded), true);
                b.CloseComponent();
            }
            b.OpenComponent<AccordionItem>(3);
            b.AddComponentParameter(4, nameof(AccordionItem.Id), "b");
            b.CloseComponent();
        }));

        mostrarUno = false;
        cut.Render();
        Boton(cut, "b").Click();

        Assert.Single(cut.FindComponents<AccordionItem>());
        Contenido(cut, "b").ShouldHaveClasses("show");
    }
}

// With a derived provider: it must be registered before SetRendererInfo, which initializes the services.
public class AccordionCustomProviderTests : Ph4BlazorTestContext
{
    public AccordionCustomProviderTests()
    {
        Services.AddPh4Blazor().UseStyleProvider<ProveedorDeAcordeon>();
        SetRendererInfo(Interactivo);
    }

    [Fact]
    public void Render_DerivedProvider_UsesOverriddenIconAndBodyClasses()
    {
        var cut = Render<Accordion>(p => p.Add(a => a.IconStyle, AccordionIcon.Arrow)
            .AddChildContent<AccordionItem>(i => i.Add(x => x.Title, "A")));

        cut.Find("div").ShouldHaveClasses("accordion", "accordion-button-custom-icon");
        Assert.Equal("accordion-body pt-0", cut.Find(".accordion-body").GetAttribute("class"));
    }

    private sealed class ProveedorDeAcordeon : Bootstrap5StyleProvider
    {
        protected override string? AccordionIconClass(AccordionIcon icon) =>
            icon == AccordionIcon.Arrow ? "accordion-button-custom-icon" : base.AccordionIconClass(icon);

        public override string AccordionBody() => "accordion-body pt-0";
    }
}
