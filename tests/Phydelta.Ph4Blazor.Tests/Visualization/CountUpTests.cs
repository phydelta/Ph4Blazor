using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Visualization;

// CountUp (#32, replaces countUp.js). Formats depend on the culture: it is set in each test (in CI it is the invariant one).
public class CountUpTests : Ph4BlazorTestContext
{
    private readonly TiempoDePrueba _tiempo = new();

    public CountUpTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private BunitJSModuleInterop Movimiento(bool reducido)
    {
        var modulo = JSInterop.SetupModule(MotionJsModule.ModulePath);
        modulo.Setup<bool>(MotionJsModule.PrefersReducedMotionFunction).SetResult(reducido);
        return modulo;
    }

    private void Avanzar(TimeSpan total)
    {
        for (var t = TimeSpan.Zero; t < total; t += CountUp.FrameInterval)
        {
            _tiempo.Avanzar(CountUp.FrameInterval);
        }
    }

    private static string Visible(IRenderedComponent<CountUp> cut) =>
        cut.FindAll("span[aria-hidden=true]") is { Count: 1 } animada ? animada[0].TextContent : cut.Find("span.p4b-count-up").TextContent;

    [Fact]
    public void Render_Interactive_CountsFromStartToEndAndReleasesTimer()
    {
        using var _ = new CulturaDePrueba("en-US");
        Movimiento(reducido: false);
        var completado = 0;

        var cut = Render<CountUp>(p => p
            .Add(x => x.End, 1250)
            .Add(x => x.OnComplete, () => completado++));

        // Starts at Start with the final value for screen readers.
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));
        Assert.Equal("0", cut.Find("span[aria-hidden=true]").TextContent);
        cut.Find("span.visually-hidden").MarkupMatches("""<span class="visually-hidden">1,250</span>""");

        Avanzar(TimeSpan.FromSeconds(1));
        var aMitad = double.Parse(Visible(cut), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.GetCultureInfo("en-US"));
        Assert.InRange(aMitad, 1, 1249);

        Avanzar(TimeSpan.FromSeconds(1.1));

        cut.MarkupMatches("""<span class="p4b-count-up">1,250</span>""");
        Assert.False(cut.Instance.IsAnimating);
        Assert.Equal(1, completado);
        Assert.Equal(0, _tiempo.Activos);
    }

    [Fact]
    public void Render_FirstInteractiveRender_SameMarkupAsPrerender()
    {
        using var _ = new CulturaDePrueba("en-US");
        // No browser response yet: the first render is the prerender's (final value).
        JSInterop.SetupModule(MotionJsModule.ModulePath).Setup<bool>(MotionJsModule.PrefersReducedMotionFunction);

        var cut = Render<CountUp>(p => p.Add(x => x.End, 308).Add(x => x.Suffix, "k"));

        cut.MarkupMatches("""<span class="p4b-count-up">308k</span>""");
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void Render_WithoutEasing_CountsAtConstantSpeed()
    {
        using var _ = new CulturaDePrueba("en-US");
        Movimiento(reducido: false);

        var cut = Render<CountUp>(p => p
            .Add(x => x.End, 100)
            .Add(x => x.Duration, TimeSpan.FromSeconds(1))
            .Add(x => x.Easing, false));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));

        Avanzar(TimeSpan.FromMilliseconds(500));

        Assert.InRange(int.Parse(Visible(cut), System.Globalization.CultureInfo.InvariantCulture), 45, 60);
    }

    [Fact]
    public void Render_ReducedMotion_ShowsFinalValueWithoutTimer()
    {
        using var _ = new CulturaDePrueba("en-US");
        var modulo = Movimiento(reducido: true);

        var cut = Render<CountUp>(p => p.Add(x => x.End, 125).Add(x => x.Suffix, "+"));

        cut.WaitForAssertion(() => Assert.Single(modulo.Invocations));
        cut.MarkupMatches("""<span class="p4b-count-up">125+</span>""");
        Assert.False(cut.Instance.IsAnimating);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void Render_WithoutAnimation_DoesNotQueryBrowser()
    {
        var cut = Render<CountUp>(p => p.Add(x => x.End, 12).Add(x => x.Animated, false));

        cut.MarkupMatches("""<span class="p4b-count-up">12</span>""");
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void Render_ZeroDuration_DoesNotAnimate()
    {
        var cut = Render<CountUp>(p => p.Add(x => x.End, 7).Add(x => x.Duration, TimeSpan.Zero));

        Assert.Equal("7", cut.Find("span").TextContent);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_StaticSsr_FinalValueWithoutJsOrTimer()
    {
        using var _ = new CulturaDePrueba("en-US");
        UsarStaticSsr();

        var cut = Render<CountUp>(p => p.Add(x => x.End, 16247));

        cut.MarkupMatches("""<span class="p4b-count-up">16,247</span>""");
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void Render_Prerender_FinalValueWithoutJsOrTimer()
    {
        using var _ = new CulturaDePrueba("en-US");
        UsarPrerender();

        var cut = Render<CountUp>(p => p.Add(x => x.End, 16247).SetAssignedRenderMode(RenderMode.InteractiveServer));

        cut.MarkupMatches("""<span class="p4b-count-up">16,247</span>""");
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Theory]
    [InlineData("es-ES", 1234.5, 1, true, null, "1.234,5")]
    [InlineData("en-US", 1234.5, 2, true, null, "1,234.50")]
    [InlineData("en-US", 1234.6, 0, false, null, "1235")]
    [InlineData("es-ES", 1234.56, 0, true, "#,##0.0", "1.234,6")]
    public void Render_Format_WithCultureDecimalsAndSeparator(string cultura, double valor, int decimales, bool agrupar, string? formato, string esperado)
    {
        using var _ = new CulturaDePrueba(cultura);

        var cut = Render<CountUp>(p => p
            .Add(x => x.End, valor)
            .Add(x => x.Decimals, decimales)
            .Add(x => x.UseGrouping, agrupar)
            .Add(x => x.Format, formato)
            .Add(x => x.Animated, false));

        Assert.Equal(esperado, cut.Find("span").TextContent);
    }

    [Fact]
    public void Render_PrefixAndSuffix_SurroundNumber()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<CountUp>(p => p.Add(x => x.End, 99).Add(x => x.Prefix, "$").Add(x => x.Suffix, " USD").Add(x => x.Animated, false));

        Assert.Equal("$99 USD", cut.Find("span").TextContent);
    }

    [Fact]
    public void Render_PhoenixCulture_UsesItsCulture()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render(builder =>
        {
            builder.OpenComponent<Ph4Culture>(0);
            builder.AddComponentParameter(1, nameof(Ph4Culture.Culture), "es-ES");
            builder.AddComponentParameter(2, nameof(Ph4Culture.ChildContent), (RenderFragment)(b =>
            {
                b.OpenComponent<CountUp>(0);
                b.AddComponentParameter(1, nameof(CountUp.End), 2800d);
                b.AddComponentParameter(2, nameof(CountUp.Animated), false);
                b.CloseComponent();
            }));
            builder.CloseComponent();
        });

        Assert.Equal("2.800", cut.Find("span.p4b-count-up").TextContent);
    }

    [Fact]
    public void ChangeEnd_AfterCount_CountsFromCurrentValue()
    {
        using var _ = new CulturaDePrueba("en-US");
        Movimiento(reducido: false);
        var cut = Render<CountUp>(p => p.Add(x => x.End, 100).Add(x => x.Easing, false).Add(x => x.Duration, TimeSpan.FromSeconds(1)));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));
        Avanzar(TimeSpan.FromSeconds(1.1));
        Assert.Equal("100", cut.Find("span").TextContent);

        cut.Render(p => p.Add(x => x.End, 200));

        Assert.True(cut.Instance.IsAnimating);
        Assert.Equal("100", Visible(cut));
        Avanzar(TimeSpan.FromMilliseconds(500));
        Assert.InRange(int.Parse(Visible(cut), System.Globalization.CultureInfo.InvariantCulture), 140, 160);
        Avanzar(TimeSpan.FromSeconds(0.6));
        Assert.Equal("200", cut.Find("span").TextContent);
    }

    [Fact]
    public void ChangeEnd_WithoutAnimation_JumpsToNewValue()
    {
        var cut = Render<CountUp>(p => p.Add(x => x.End, 1).Add(x => x.Animated, false));

        cut.Render(p => p.Add(x => x.End, 2));

        Assert.Equal("2", cut.Find("span").TextContent);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public async Task Restart_AfterCount_CountsFromStartAgain()
    {
        Movimiento(reducido: false);
        var cut = Render<CountUp>(p => p.Add(x => x.End, 10).Add(x => x.Start, 5));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));
        Avanzar(TimeSpan.FromSeconds(2.1));
        Assert.False(cut.Instance.IsAnimating);

        await cut.InvokeAsync(cut.Instance.Restart);

        Assert.True(cut.Instance.IsAnimating);
        Assert.Equal("5", Visible(cut));
    }

    [Fact]
    public async Task DisposeAsync_DuringCount_ReleasesTimer()
    {
        Movimiento(reducido: false);
        var cut = Render<CountUp>(p => p.Add(x => x.End, 1000));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));
        Assert.Equal(1, _tiempo.Activos);

        await cut.Instance.DisposeAsync();
        Avanzar(TimeSpan.FromSeconds(3));

        Assert.Equal(0, _tiempo.Activos);
        Assert.False(cut.Instance.IsAnimating);
    }

    [Fact]
    public void Render_ClassStyleAndAttributes_CombineInRoot()
    {
        var cut = Render<CountUp>(p => p
            .Add(x => x.End, 1)
            .Add(x => x.Animated, false)
            .Add(x => x.Id, "visitas")
            .Add(x => x.Class, "fw-bold p4b-count-up")
            .Add(x => x.Style, "color: red")
            .AddUnmatched("data-kpi", "visitas"));

        var span = cut.Find("#visitas");
        span.ShouldHaveClasses("p4b-count-up", "fw-bold").ShouldHaveNoDuplicateClasses();
        Assert.Equal("color: red", span.GetAttribute("style"));
        Assert.Equal("visitas", span.GetAttribute("data-kpi"));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(16)]
    public void Render_DecimalsOutOfRange_Throws(int decimales)
    {
        Assert.Throws<InvalidOperationException>(() => Render<CountUp>(p => p.Add(x => x.End, 1).Add(x => x.Decimals, decimales)));
    }

    [Fact]
    public void Render_NegativeDuration_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<CountUp>(p => p.Add(x => x.End, 1).Add(x => x.Duration, TimeSpan.FromSeconds(-1))));
    }
}
