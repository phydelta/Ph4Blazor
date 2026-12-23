using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Interop;

namespace Phydelta.Ph4Blazor.Tests.Visualization;

// TypedText (#32, replaces typed.js). Default timings: 70 ms per character when typing and when deleting, 1 s of wait.
public class TypedTextTests : Ph4BlazorTestContext
{
    private static readonly TimeSpan Caracter = TimeSpan.FromMilliseconds(70);
    private static readonly TimeSpan Espera = TimeSpan.FromSeconds(1);

    private readonly TiempoDePrueba _tiempo = new();

    public TypedTextTests() => Services.AddSingleton<TimeProvider>(_tiempo);

    private BunitJSModuleInterop Movimiento(bool reducido)
    {
        var modulo = JSInterop.SetupModule(MotionJsModule.ModulePath);
        modulo.Setup<bool>(MotionJsModule.PrefersReducedMotionFunction).SetResult(reducido);
        return modulo;
    }

    private void Pasos(int pasos, TimeSpan intervalo)
    {
        for (var i = 0; i < pasos; i++)
        {
            _tiempo.Avanzar(intervalo);
        }
    }

    private static string Visible(IRenderedComponent<TypedText> cut) =>
        cut.Instance.IsAnimating ? cut.Find(".p4b-typed-text > span[aria-hidden=true]:not(.p4b-typed-cursor)").TextContent
            : cut.Find(".p4b-typed-text").FirstChild!.TextContent;

    private IRenderedComponent<TypedText> RenderAnimado(params string[] cadenas)
    {
        Movimiento(reducido: false);
        var cut = Render<TypedText>(p => p.Add(x => x.Strings, cadenas));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));
        return cut;
    }

    [Fact]
    public void Render_StaticSsr_FirstStringFullWithCursorWithoutJs()
    {
        UsarStaticSsr();

        var cut = Render<TypedText>(p => p.Add(x => x.Strings, ["new features.", "product updates."]));

        cut.MarkupMatches("""
            <span class="p4b-typed-text">new features.<span class="p4b-typed-cursor" aria-hidden="true">|</span></span>
            """);
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void Render_Prerender_SameMarkupWithoutJs()
    {
        UsarPrerender();

        var cut = Render<TypedText>(p => p
            .Add(x => x.Strings, ["new features.", "product updates."])
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        cut.MarkupMatches("""
            <span class="p4b-typed-text">new features.<span class="p4b-typed-cursor" aria-hidden="true">|</span></span>
            """);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Animation_WaitsDeletesAndTypesNext()
    {
        var cut = RenderAnimado("abc", "de");

        // While it animates, the text that changes is hidden and the first string is read.
        Assert.Equal("abc", Visible(cut));
        cut.Find("span.visually-hidden").MarkupMatches("""<span class="visually-hidden">abc</span>""");

        _tiempo.Avanzar(Espera);
        Assert.Equal("abc", Visible(cut));
        _tiempo.Avanzar(Caracter);
        Assert.Equal("ab", Visible(cut));
        Pasos(2, Caracter);
        Assert.Equal("", Visible(cut));
        _tiempo.Avanzar(Caracter);
        Assert.Equal("d", Visible(cut));
        Assert.Equal(1, cut.Instance.ActiveIndex);
        _tiempo.Avanzar(Caracter);
        Assert.Equal("de", Visible(cut));

        // With Loop it goes back to the first.
        _tiempo.Avanzar(Espera);
        Pasos(2, Caracter);
        _tiempo.Avanzar(Caracter);
        Assert.Equal(0, cut.Instance.ActiveIndex);
        Assert.Equal("a", Visible(cut));
        Assert.Equal(1, _tiempo.Activos);
    }

    [Fact]
    public void Animation_WithoutLoop_StopsOnLastAndNotifies()
    {
        Movimiento(reducido: false);
        var completado = 0;
        var cut = Render<TypedText>(p => p
            .Add(x => x.Strings, ["ab", "c"])
            .Add(x => x.Loop, false)
            .Add(x => x.OnComplete, () => completado++));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));

        _tiempo.Avanzar(Espera);
        Pasos(3, Caracter);

        Assert.False(cut.Instance.IsAnimating);
        Assert.Equal(1, completado);
        Assert.Equal(0, _tiempo.Activos);
        cut.MarkupMatches("""<span class="p4b-typed-text">c<span class="p4b-typed-cursor" aria-hidden="true">|</span></span>""");
    }

    [Fact]
    public void Animation_OwnSpeeds_AreRespected()
    {
        Movimiento(reducido: false);
        var cut = Render<TypedText>(p => p
            .Add(x => x.Strings, ["ab", "c"])
            .Add(x => x.BackDelay, TimeSpan.FromSeconds(3))
            .Add(x => x.BackSpeed, TimeSpan.FromMilliseconds(10)));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.IsAnimating));

        _tiempo.Avanzar(TimeSpan.FromSeconds(2));
        _tiempo.Avanzar(TimeSpan.FromMilliseconds(10));
        Assert.Equal("ab", Visible(cut));
        _tiempo.Avanzar(TimeSpan.FromSeconds(1));
        _tiempo.Avanzar(TimeSpan.FromMilliseconds(10));
        Assert.Equal("a", Visible(cut));
    }

    [Fact]
    public void Animation_Emojis_AreNotSplitWhenDeleting()
    {
        var cut = RenderAnimado("a👍", "b");

        _tiempo.Avanzar(Espera);
        _tiempo.Avanzar(Caracter);

        Assert.Equal("a", Visible(cut));
    }

    [Fact]
    public void Render_ReducedMotion_StaysOnFirstWithoutTimer()
    {
        var modulo = Movimiento(reducido: true);

        var cut = Render<TypedText>(p => p.Add(x => x.Strings, ["uno", "dos"]));

        cut.WaitForAssertion(() => Assert.Single(modulo.Invocations));
        Assert.False(cut.Instance.IsAnimating);
        Assert.Equal(0, _tiempo.Creados);
        Assert.Equal("uno", Visible(cut));
    }

    [Fact]
    public void Render_WithoutAnimationOrSingleStringWithoutLoop_DoesNotQueryBrowser()
    {
        var cut = Render<TypedText>(p => p.Add(x => x.Strings, ["uno", "dos"]).Add(x => x.Animated, false));
        var sola = Render<TypedText>(p => p.Add(x => x.Strings, ["única"]).Add(x => x.Loop, false));

        Assert.Equal("uno", Visible(cut));
        Assert.Equal("única", Visible(sola));
        Assert.Empty(JSInterop.Invocations);
        Assert.Equal(0, _tiempo.Creados);
    }

    [Fact]
    public void ChangeStrings_DuringAnimation_ReturnsToNewFirstAndContinues()
    {
        var cut = RenderAnimado("abc", "de");
        _tiempo.Avanzar(Espera);
        _tiempo.Avanzar(Caracter);
        Assert.Equal("ab", Visible(cut));

        cut.Render(p => p.Add(x => x.Strings, ["xyz", "w"]));

        Assert.True(cut.Instance.IsAnimating);
        Assert.Equal(0, cut.Instance.ActiveIndex);
        Assert.Equal("xyz", Visible(cut));
        _tiempo.Avanzar(Espera);
        _tiempo.Avanzar(Caracter);
        Assert.Equal("xy", Visible(cut));
    }

    [Fact]
    public async Task DisposeAsync_DuringAnimation_ReleasesTimer()
    {
        var cut = RenderAnimado("abc", "de");
        Assert.Equal(1, _tiempo.Activos);

        await cut.Instance.DisposeAsync();
        Pasos(5, Espera);

        Assert.Equal(0, _tiempo.Activos);
        Assert.False(cut.Instance.IsAnimating);
    }

    [Fact]
    public void Render_OwnCursorOrNoCursor()
    {
        var propio = Render<TypedText>(p => p.Add(x => x.Strings, ["a"]).Add(x => x.CursorChar, "_").Add(x => x.Animated, false));
        var sin = Render<TypedText>(p => p.Add(x => x.Strings, ["a"]).Add(x => x.ShowCursor, false).Add(x => x.Animated, false));

        Assert.Equal("_", propio.Find(".p4b-typed-cursor").TextContent);
        sin.MarkupMatches("""<span class="p4b-typed-text">a</span>""");
    }

    [Fact]
    public void Render_ClassStyleAndAttributes_MergeIntoRoot()
    {
        var cut = Render<TypedText>(p => p
            .Add(x => x.Strings, ["a"])
            .Add(x => x.Animated, false)
            .Add(x => x.Id, "lema")
            .Add(x => x.Class, "fw-bold")
            .Add(x => x.Style, "color: red")
            .AddUnmatched("lang", "en"));

        var span = cut.Find("#lema");
        span.ShouldHaveClasses("p4b-typed-text", "fw-bold").ShouldHaveNoDuplicateClasses();
        Assert.Equal("color: red", span.GetAttribute("style"));
        Assert.Equal("en", span.GetAttribute("lang"));
    }

    [Fact]
    public void Render_WithoutStrings_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<TypedText>(p => p.Add(x => x.Strings, Array.Empty<string>())));
    }

    [Fact]
    public void Render_ZeroSpeed_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Render<TypedText>(p => p.Add(x => x.Strings, ["a"]).Add(x => x.TypeSpeed, TimeSpan.Zero)));
    }
}
