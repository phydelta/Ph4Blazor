using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Components;

public class CollapseTests : Ph4BlazorTestContext
{
    private BunitJSModuleInterop ConfigurarModulo(double alto = 120, double duracion = 350)
    {
        var modulo = JSInterop.SetupModule(Collapse.ModulePath);
        modulo.Setup<double[]>(Collapse.MeasureFunction, _ => true).SetResult([alto, alto, duracion]);
        return modulo;
    }

    // Third argument of each call to measure: the size the module sets via CSSOM (no style attribute, #75).
    private string?[] Tamanos() => JSInterop.Invocations
        .Where(i => i.Identifier == Collapse.MeasureFunction)
        .Select(i => i.Arguments[2] as string)
        .ToArray();

    private IRenderedComponent<Collapse> RenderInteractivo(Action<ComponentParameterCollectionBuilder<Collapse>>? parametros = null)
    {
        SetRendererInfo(Interactivo);
        return Render<Collapse>(p =>
        {
            p.AddChildContent("<p>Contenido</p>");
            parametros?.Invoke(p);
        });
    }

    [Fact]
    public void Render_Closed_RendersCollapseWithoutShowAndContent()
    {
        var cut = Render<Collapse>(p => p.AddChildContent("<p>Contenido</p>"));

        Assert.Equal("collapse", cut.Find("div").GetAttribute("class"));
        Assert.Equal("Contenido", cut.Find("div > p").TextContent);
    }

    [Fact]
    public void Render_Open_RendersCollapseShow()
    {
        var cut = Render<Collapse>(p => p.Add(c => c.Expanded, true));

        Assert.Equal("collapse show", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Render_Horizontal_AddsCollapseHorizontal()
    {
        var cut = Render<Collapse>(p => p.Add(c => c.Horizontal, true));

        cut.Find("div").ShouldHaveClasses("collapse", "collapse-horizontal");
    }

    [Fact]
    public void Render_WithClassStyleIdAndAttributes_MergesWithoutDuplicates()
    {
        var cut = Render<Collapse>(p => p.Add(c => c.Id, "detalle").Add(c => c.Class, "multi-collapse collapse")
            .Add(c => c.Style, "color: red").AddUnmatched("data-prueba", "1").Add(c => c.Expanded, true));

        var div = cut.Find("div#detalle");
        div.ShouldHaveClasses("collapse", "show", "multi-collapse").ShouldHaveNoDuplicateClasses();
        Assert.Equal("color: red", div.GetAttribute("style"));
        Assert.Equal("1", div.GetAttribute("data-prueba"));
    }

    [Fact]
    public void Render_PhoenixTheme_UsesSameClasses()
    {
        Services.AddPh4Blazor().AddPhoenixTheme();

        var cut = Render<Collapse>(p => p.Add(c => c.Expanded, true).Add(c => c.Horizontal, true));

        cut.Find("div").ShouldHaveClasses("collapse", "collapse-horizontal", "show");
    }

    [Fact]
    public void Render_WithoutInteractivityWhenExpandedChanges_ChangesStateWithoutAnimationOrJavaScript()
    {
        UsarStaticSsr();
        var cut = Render<Collapse>();

        cut.Render(p => p.Add(c => c.Expanded, true));

        Assert.Equal("collapse show", cut.Find("div").GetAttribute("class"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Expand_Animated_GoesThroughCollapsingWithContentHeightAndEndsWithTransitionEnd()
    {
        ConfigurarModulo(alto: 120);
        var cut = RenderInteractivo();

        cut.Render(p => p.Add(c => c.Expanded, true));

        // The content height is set by the module via CSSOM: Blazor does not generate any style attribute.
        cut.WaitForAssertion(() => Assert.Equal([Collapse.SizeContent], Tamanos()));
        Assert.Equal("collapsing", cut.Find("div").GetAttribute("class"));
        Assert.Null(cut.Find("div").GetAttribute("style"));
        Assert.True(cut.Instance.IsTransitioning);

        cut.Find("div").TriggerEvent("ontransitionend", EventArgs.Empty);

        Assert.Equal("collapse show", cut.Find("div").GetAttribute("class"));
        Assert.False(cut.Instance.IsTransitioning);
        // When finished, the inline height is removed.
        cut.WaitForAssertion(() => Assert.Equal([Collapse.SizeContent, Collapse.SizeClear], Tamanos()));
        Assert.Null(cut.Find("div").GetAttribute("style"));
    }

    [Fact]
    public void Expand_Horizontal_AnimatesWidth()
    {
        ConfigurarModulo(alto: 300);
        var cut = RenderInteractivo(p => p.Add(c => c.Horizontal, true));

        cut.Render(p => p.Add(c => c.Expanded, true));

        cut.WaitForAssertion(() => Assert.Single(JSInterop.Invocations, i => i.Identifier == Collapse.MeasureFunction));
        cut.Find("div").ShouldHaveClasses("collapsing", "collapse-horizontal");
        Assert.Null(cut.Find("div").GetAttribute("style"));
        var medida = Assert.Single(JSInterop.Invocations, i => i.Identifier == Collapse.MeasureFunction);
        Assert.Equal(true, medida.Arguments[1]);
        Assert.Equal(Collapse.SizeContent, medida.Arguments[2]);
    }

    [Fact]
    public void Collapse_Animated_FixesCurrentHeightRemovesItAndEndsClosed()
    {
        ConfigurarModulo(alto: 80);
        var cut = RenderInteractivo(p => p.Add(c => c.Expanded, true));

        cut.Render(p => p.Add(c => c.Expanded, false));

        // First it sets the current height (CSSOM) and adds collapsing; then (after reading the layout) it removes the
        // height, so that the transition goes to 0.
        cut.WaitForAssertion(() => Assert.Equal([Collapse.SizeCurrent, Collapse.SizeClear], Tamanos()));
        cut.WaitForAssertion(() =>
        {
            Assert.Equal("collapsing", cut.Find("div").GetAttribute("class"));
            Assert.Null(cut.Find("div").GetAttribute("style"));
        });

        cut.Find("div").TriggerEvent("ontransitionend", EventArgs.Empty);

        Assert.Equal("collapse", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Expand_WithoutTransitionDuration_EndsWithoutWaitingForEvent()
    {
        // prefers-reduced-motion: Bootstrap removes the transition and transitionend never fires.
        ConfigurarModulo(duracion: 0);
        var cut = RenderInteractivo();

        cut.Render(p => p.Add(c => c.Expanded, true));

        cut.WaitForAssertion(() => Assert.Equal("collapse show", cut.Find("div").GetAttribute("class")));
    }

    [Fact]
    public void Expand_WithoutTransitionEnd_EndsByTimer()
    {
        ConfigurarModulo(duracion: 1);
        var cut = RenderInteractivo();

        cut.Render(p => p.Add(c => c.Expanded, true));

        cut.WaitForAssertion(() => Assert.Equal("collapse show", cut.Find("div").GetAttribute("class")), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Expand_WithoutAnimation_OpensWithoutJavaScript()
    {
        var cut = RenderInteractivo(p => p.Add(c => c.Animated, false));

        cut.Render(p => p.Add(c => c.Expanded, true));

        Assert.Equal("collapse show", cut.Find("div").GetAttribute("class"));
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void TransitionEnd_OutsideAnimation_ChangesNothing()
    {
        var cut = RenderInteractivo(p => p.Add(c => c.Expanded, true));

        cut.Find("div").TriggerEvent("ontransitionend", EventArgs.Empty);

        Assert.Equal("collapse show", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public async Task ToggleAsync_Closed_OpensAndNotifiesExpandedChanged()
    {
        var cambios = new List<bool>();
        var cut = RenderInteractivo(p => p.Add(c => c.Animated, false).Add(c => c.ExpandedChanged, v => cambios.Add(v)));

        await cut.InvokeAsync(cut.Instance.ToggleAsync);

        Assert.Equal([true], cambios);
        Assert.True(cut.Instance.IsExpanded);
        Assert.Equal("collapse show", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public async Task ShowAsyncAndHideAsync_AlreadyInState_DoNotNotify()
    {
        var cambios = 0;
        var cut = RenderInteractivo(p => p.Add(c => c.Expanded, true).Add(c => c.ExpandedChanged, _ => cambios++));

        await cut.InvokeAsync(cut.Instance.ShowAsync);
        await cut.InvokeAsync(cut.Instance.HideAsync);
        await cut.InvokeAsync(cut.Instance.HideAsync);

        Assert.Equal(1, cambios);
    }

    [Fact]
    public void OnShownAndOnHidden_WhenFinished_AreRaised()
    {
        ConfigurarModulo(duracion: 0);
        var mostrado = 0;
        var ocultado = 0;
        var cut = RenderInteractivo(p => p.Add(c => c.OnShown, () => mostrado++).Add(c => c.OnHidden, () => ocultado++));

        cut.Render(p => p.Add(c => c.Expanded, true));
        cut.WaitForAssertion(() => Assert.Equal(1, mostrado));

        cut.Render(p => p.Add(c => c.Expanded, false));
        cut.WaitForAssertion(() => Assert.Equal(1, ocultado));
        Assert.Equal("collapse", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Expand_RequestClosedDuringAnimation_ClosesWhenFinished()
    {
        ConfigurarModulo(alto: 50);
        var cut = RenderInteractivo();
        cut.Render(p => p.Add(c => c.Expanded, true));
        cut.WaitForAssertion(() => Assert.Equal([Collapse.SizeContent], Tamanos()));

        cut.Render(p => p.Add(c => c.Expanded, false));
        Assert.Equal("collapsing", cut.Find("div").GetAttribute("class"));
        cut.Find("div").TriggerEvent("ontransitionend", EventArgs.Empty);

        // Finishes opening and starts closing.
        cut.WaitForAssertion(() =>
        {
            Assert.Equal("collapsing", cut.Find("div").GetAttribute("class"));
            Assert.Null(cut.Find("div").GetAttribute("style"));
        });
        // Without removing the height in between: the close starts from the current height.
        Assert.Equal([Collapse.SizeContent, Collapse.SizeCurrent, Collapse.SizeClear], Tamanos());
        cut.Find("div").TriggerEvent("ontransitionend", EventArgs.Empty);
        Assert.Equal("collapse", cut.Find("div").GetAttribute("class"));
        Assert.False(cut.Instance.IsExpanded);
    }

    [Fact]
    public void Measure_JavaScriptError_ChangesStateWithoutAnimation()
    {
        var modulo = JSInterop.SetupModule(Collapse.ModulePath);
        modulo.Setup<double[]>(Collapse.MeasureFunction, _ => true).SetException(new Microsoft.JSInterop.JSException("fallo"));
        var cut = RenderInteractivo();

        cut.Render(p => p.Add(c => c.Expanded, true));

        cut.WaitForAssertion(() => Assert.Equal("collapse show", cut.Find("div").GetAttribute("class")));
    }

    [Fact]
    public async Task DisposeAsync_AfterAnimating_ReleasesModuleWithoutErrors()
    {
        ConfigurarModulo(duracion: 0);
        var cut = RenderInteractivo();
        cut.Render(p => p.Add(c => c.Expanded, true));
        cut.WaitForAssertion(() => Assert.Equal("collapse show", cut.Find("div").GetAttribute("class")));

        await DisposeComponentsAsync();

        Assert.Single(JSInterop.Invocations, i => i.Identifier == "import");
    }
}
