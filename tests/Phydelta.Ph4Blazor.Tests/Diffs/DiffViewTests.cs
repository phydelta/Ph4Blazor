using System.Diagnostics;
using System.Globalization;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Diffing;

namespace Phydelta.Ph4Blazor.Tests.Diffs;

[Collection(TimedTests.Name)]
public class DiffViewTests : Ph4BlazorTestContext
{
    private const string Antes = "uno\ndos\ntres";
    private const string Despues = "uno\nDOS\ntres";

    private static string Texto(int lineas, Func<int, string>? linea = null) =>
        string.Join('\n', Enumerable.Range(1, lineas).Select(linea ?? (i => $"Línea {i}")));

    private static IReadOnlyList<IElement> Filas(IRenderedComponent<DiffView> cut) => cut.FindAll(".p4b-diff-row");

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Default_SideBySideWithHeadersAndSummaryRegion()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Despues));

        var raiz = cut.Find(".p4b-diff");
        raiz.ShouldHaveClasses("p4b-diff", "p4b-diff-split");
        raiz.ShouldHaveRole("region");
        raiz.ShouldHaveAria("label", "Diferencias");
        Assert.Equal(["Original", "Modificado"], cut.FindAll(".p4b-diff-header-title").Select(e => e.TextContent));
        Assert.Equal("+1", cut.Find(".p4b-diff-stat-inserted").TextContent);
        Assert.Equal("−1", cut.Find(".p4b-diff-stat-deleted").TextContent);
        Assert.Equal("Añadidas: 1. Eliminadas: 1.", cut.Find(".p4b-diff-stats .visually-hidden").TextContent);
        Assert.Equal(3, Filas(cut).Count);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_SideBySide_EachRowWithNumberMarkAndCodePerSide()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Despues));

        var cambio = Filas(cut)[1];
        Assert.Equal(["2", "2"], cambio.QuerySelectorAll(".p4b-diff-num").Select(e => e.TextContent));
        var marcas = cambio.QuerySelectorAll(".p4b-diff-marker");
        Assert.Equal(["-", "+"], marcas.Select(e => e.TextContent));
        Assert.All(marcas, m => Assert.Equal("true", m.GetAttribute("aria-hidden")));
        var codigos = cambio.QuerySelectorAll(".p4b-diff-code");
        codigos[0].ShouldHaveClasses("p4b-diff-code-deleted");
        codigos[1].ShouldHaveClasses("p4b-diff-code-inserted");
        Assert.Equal("Eliminada: ", codigos[0].QuerySelector(".visually-hidden")!.TextContent);
        Assert.Equal("Añadida: ", codigos[1].QuerySelector(".visually-hidden")!.TextContent);
        Assert.Null(Filas(cut)[0].QuerySelector(".visually-hidden"));
    }

    [Fact]
    public void Render_LineWithoutPair_EmptyCell()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, "a\nb").Add(x => x.NewText, "a\nx\ny\nb"));

        var segunda = Filas(cut)[2];
        segunda.QuerySelectorAll(".p4b-diff-code")[0].ShouldHaveClasses("p4b-diff-code-empty");
        Assert.Equal("", segunda.QuerySelectorAll(".p4b-diff-num")[0].TextContent);
        Assert.Equal("y", segunda.QuerySelectorAll(".p4b-diff-code")[1].TextContent.Replace("Añadida: ", "", StringComparison.Ordinal));
    }

    [Fact]
    public void Render_ChangedWords_InDelAndIns()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, "El gato come.").Add(x => x.NewText, "El perro come."));

        var del = cut.Find("del");
        del.ShouldHaveClasses("p4b-diff-word", "p4b-diff-word-deleted");
        Assert.Equal("gato", del.TextContent);
        var ins = cut.Find("ins");
        ins.ShouldHaveClasses("p4b-diff-word", "p4b-diff-word-inserted");
        Assert.Equal("perro", ins.TextContent);
        Assert.Equal("Añadida: El perro come.", ins.ParentElement!.TextContent);
    }

    [Fact]
    public void Render_Unified_TwoNumbersAndRemovedBeforeAdded()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Despues).Add(x => x.Mode, DiffViewMode.Unified));

        cut.Find(".p4b-diff").ShouldHaveClasses("p4b-diff-unified");
        var filas = Filas(cut);
        Assert.Equal(4, filas.Count);
        Assert.Equal(["1", "1"], filas[0].QuerySelectorAll(".p4b-diff-num").Select(e => e.TextContent));
        Assert.Equal(["2", ""], filas[1].QuerySelectorAll(".p4b-diff-num").Select(e => e.TextContent));
        Assert.Equal(["", "2"], filas[2].QuerySelectorAll(".p4b-diff-num").Select(e => e.TextContent));
        Assert.Equal(["", "-", "+", ""], filas.Select(f => f.QuerySelector(".p4b-diff-marker")!.TextContent));
    }

    [Fact]
    public void Render_WithoutNumbers_NoNumberCellsAndWithClass()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Despues).Add(x => x.ShowLineNumbers, false));

        cut.Find(".p4b-diff").ShouldHaveClasses("p4b-diff-no-numbers");
        Assert.Empty(cut.FindAll(".p4b-diff-num"));
    }

    [Fact]
    public void Render_NoChanges_MessageAndAllCollapsed()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Antes));

        Assert.Equal("Sin cambios", cut.Find(".p4b-diff-empty").TextContent);
        Assert.Equal("3 líneas sin cambios", cut.Find(".p4b-diff-gap-toggle").TextContent);
        Assert.Empty(Filas(cut));
    }

    [Fact]
    public void Render_NoChangesWithOwnContent_RendersIt()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, "a").Add(x => x.NewText, "a")
            .Add(x => x.NoChangesContent, (RenderFragment)(b => b.AddContent(0, "Idénticas"))));

        Assert.Equal("Idénticas", cut.Find(".p4b-diff-empty").TextContent);
    }

    [Fact]
    public void Render_BarAndHeaderDisabled_NotRendered()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Antes).Add(x => x.NewText, Despues)
            .Add(x => x.ShowStats, false).Add(x => x.ShowHeader, false));

        Assert.Empty(cut.FindAll(".p4b-diff-toolbar"));
        Assert.Empty(cut.FindAll(".p4b-diff-header"));
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_MergesThem()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.Id, "historial")
            .Add(x => x.Class, "mb-3 p4b-diff")
            .Add(x => x.Style, "--p4b-diff-max-height: 20rem")
            .AddUnmatched("aria-label", "Cambios de la revisión 12")
            .AddUnmatched("data-pagina", "7")
            .Add(x => x.OldText, Antes).Add(x => x.NewText, Despues));

        var raiz = cut.Find(".p4b-diff");
        Assert.Equal("historial", raiz.Id);
        raiz.ShouldHaveClasses("p4b-diff", "p4b-diff-split", "mb-3");
        raiz.ShouldHaveNoDuplicateClasses();
        Assert.Equal("--p4b-diff-max-height: 20rem", raiz.GetAttribute("style"));
        raiz.ShouldHaveAria("label", "Cambios de la revisión 12");
        Assert.Equal("7", raiz.GetAttribute("data-pagina"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Headers
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Headers_WithVersions_TitleAuthorDateAndDescription()
    {
        var fecha = new DateTimeOffset(2026, 11, 10, 9, 30, 0, TimeSpan.Zero);
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Antes).Add(x => x.NewText, Despues)
            .Add(x => x.OldVersion, new DiffVersion { Title = "Revisión 11", Author = "Ana", Date = fecha, Description = "Corrige erratas" })
            .Add(x => x.NewVersion, new DiffVersion { Author = "Luis" }));

        var celdas = cut.FindAll(".p4b-diff-header-cell");
        Assert.Equal("Revisión 11", celdas[0].QuerySelector(".p4b-diff-header-title")!.TextContent);
        Assert.Equal(["Ana · " + fecha.ToString("g", CultureInfo.CurrentCulture), "Corrige erratas"],
            celdas[0].QuerySelectorAll(".p4b-diff-header-meta").Select(e => e.TextContent));
        Assert.Equal("Modificado", celdas[1].QuerySelector(".p4b-diff-header-title")!.TextContent);
        Assert.Equal("Luis", celdas[1].QuerySelector(".p4b-diff-header-meta")!.TextContent);
    }

    [Fact]
    public void Headers_WithTemplate_ReceivesEachColumnContext()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Antes).Add(x => x.NewText, Despues)
            .Add(x => x.NewVersion, new DiffVersion { Title = "Propuesta" })
            .Add(x => x.HeaderTemplate, (DiffHeaderContext c) => b => b.AddContent(0, $"{c.Column}:{c.Title}:{c.Version?.Title ?? "-"}")));

        Assert.Equal(["Old:Original:-", "New:Propuesta:Propuesta"], cut.FindAll(".p4b-diff-header-cell").Select(e => e.TextContent));
    }

    [Fact]
    public void TopBar_OwnContent_AtTheEnd()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Antes).Add(x => x.NewText, Despues)
            .Add(x => x.ToolbarContent, (RenderFragment)(b => b.AddMarkupContent(0, "<button class=\"aceptar\">Aceptar</button>"))));

        Assert.NotNull(cut.Find(".p4b-diff-toolbar > .aceptar"));
    }

    // -----------------------------------------------------------------------------------------------------
    // Collapsible context
    // -----------------------------------------------------------------------------------------------------

    private IRenderedComponent<DiffView> VeinteLineasConCambioEnLaDiez(int? contexto = 3) =>
        Render<DiffView>(p => p
            .Add(x => x.OldText, Texto(20))
            .Add(x => x.NewText, Texto(20, i => i == 10 ? "Diez" : $"Línea {i}"))
            .Add(x => x.Context, contexto));

    [Fact]
    public void Context_ThreeLines_CollapsesRestIntoButtons()
    {
        var cut = VeinteLineasConCambioEnLaDiez();

        Assert.Equal(7, Filas(cut).Count); // 3 + change + 3
        var botones = cut.FindAll("button.p4b-diff-gap-toggle");
        Assert.Equal(["6 líneas sin cambios", "7 líneas sin cambios"], botones.Select(b => b.TextContent));
        Assert.All(botones, b =>
        {
            Assert.Equal("button", b.GetAttribute("type"));
            b.ShouldHaveAria("expanded", "false");
            var controla = b.GetAttribute("aria-controls")!;
            Assert.Empty(cut.Find($"#{controla}").Children);
        });
        Assert.Equal("7", Filas(cut)[0].QuerySelector(".p4b-diff-num")!.TextContent);
    }

    [Fact]
    public void Context_ClickOnButton_ExpandsAndCollapsesAgain()
    {
        var cut = VeinteLineasConCambioEnLaDiez();

        cut.FindAll("button.p4b-diff-gap-toggle")[0].Click();

        var boton = cut.FindAll("button.p4b-diff-gap-toggle")[0];
        boton.ShouldHaveAria("expanded", "true");
        Assert.Equal(6, cut.Find($"#{boton.GetAttribute("aria-controls")}").QuerySelectorAll(".p4b-diff-row").Length);
        Assert.Equal(13, Filas(cut).Count);

        boton.Click();

        cut.FindAll("button.p4b-diff-gap-toggle")[0].ShouldHaveAria("expanded", "false");
        Assert.Equal(7, Filas(cut).Count);
    }

    [Fact]
    public void Context_Null_ShowsEverything()
    {
        var cut = VeinteLineasConCambioEnLaDiez(contexto: null);

        Assert.Equal(20, Filas(cut).Count);
        Assert.Empty(cut.FindAll(".p4b-diff-gap"));
    }

    [Fact]
    public void Context_SingleHiddenLine_IsNotCollapsed()
    {
        // 4 equal lines before the change with context 3: collapsing one does not compensate.
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, "a\nb\nc\nd\ne").Add(x => x.NewText, "a\nb\nc\nd\nE"));

        Assert.Empty(cut.FindAll(".p4b-diff-gap"));
        Assert.Equal(5, Filas(cut).Count);
    }

    [Fact]
    public void Parameters_TextChanges_RecalculatesAndCollapsesAgain()
    {
        var cut = VeinteLineasConCambioEnLaDiez();
        cut.FindAll("button.p4b-diff-gap-toggle")[0].Click();

        cut.Render(p => p.Add(x => x.NewText, Texto(20, i => i == 15 ? "Quince" : $"Línea {i}")));

        Assert.All(cut.FindAll("button.p4b-diff-gap-toggle"), b => b.ShouldHaveAria("expanded", "false"));
        Assert.Contains(cut.FindAll(".p4b-diff-code-inserted"), e => e.TextContent.Contains("Quince", StringComparison.Ordinal));
        Assert.Equal(1, cut.Instance.Result.Additions);
    }

    [Fact]
    public void Parameters_ComputedDiff_IsUsedInsteadOfTexts()
    {
        var diff = TextDiff.Compare("x", "y");

        var cut = Render<DiffView>(p => p.Add(x => x.Diff, diff).Add(x => x.OldText, "ignorado").Add(x => x.NewText, "ignorado"));

        Assert.Same(diff, cut.Instance.Result);
        Assert.Equal("Añadida: y", cut.Find(".p4b-diff-code-inserted").TextContent);
    }

    [Fact]
    public void Parameters_Options_IgnoreWhitespace()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, "a  b").Add(x => x.NewText, "a b")
            .Add(x => x.Options, new DiffOptions { IgnoreWhitespace = true }));

        Assert.False(cut.Instance.Result.HasChanges);
    }

    // -----------------------------------------------------------------------------------------------------
    // View change
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void ViewChange_Buttons_WithAriaPressedAndModeChanged()
    {
        DiffViewMode? recibido = null;
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Antes).Add(x => x.NewText, Despues)
            .Add(x => x.ShowModeSwitch, true)
            .Add(x => x.ModeChanged, (DiffViewMode m) => recibido = m));

        var grupo = cut.Find(".p4b-diff-toolbar [role=group]");
        grupo.ShouldHaveAria("label", "Vista");
        var botones = grupo.QuerySelectorAll("button");
        Assert.Equal(["Lado a lado", "Unificada"], botones.Select(b => b.TextContent));
        botones[0].ShouldHaveAria("pressed", "true");
        botones[1].ShouldHaveAria("pressed", "false");

        botones[1].Click();

        Assert.Equal(DiffViewMode.Unified, recibido);
        cut.Find(".p4b-diff").ShouldHaveClasses("p4b-diff-unified");
        cut.FindAll(".p4b-diff-toolbar [role=group] button")[1].ShouldHaveAria("pressed", "true");
        Assert.Equal(4, Filas(cut).Count);
    }

    [Fact]
    public void ViewChange_ModeParameter_UpdatesView()
    {
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Despues));

        cut.Render(p => p.Add(x => x.Mode, DiffViewMode.Unified));

        cut.Find(".p4b-diff").ShouldHaveClasses("p4b-diff-unified");
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_CollapsedHunksWithDetailsAndNoViewChange()
    {
        UsarStaticSsr();

        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Texto(20))
            .Add(x => x.NewText, Texto(20, i => i == 10 ? "Diez" : $"Línea {i}"))
            .Add(x => x.ShowModeSwitch, true)
            .Add(x => x.Virtualize, true));

        var plegados = cut.FindAll("details.p4b-diff-gap");
        Assert.Equal(2, plegados.Count);
        Assert.Equal("6 líneas sin cambios", plegados[0].QuerySelector("summary.p4b-diff-gap-toggle")!.TextContent);
        Assert.Equal(6, plegados[0].QuerySelectorAll(".p4b-diff-row").Length);
        Assert.Null(plegados[0].GetAttribute("open"));
        Assert.Empty(cut.FindAll("button"));
        Assert.Equal(20, Filas(cut).Count);
        cut.Find(".p4b-diff-body").ShouldNotHaveClasses("p4b-diff-body-scroll");
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_SameMarkupAsInteractive()
    {
        var interactivo = Render<DiffView>(p => p
            .Add(x => x.OldText, Texto(20)).Add(x => x.NewText, Texto(20, i => i == 10 ? "Diez" : $"Línea {i}"))
            .Add(x => x.ShowModeSwitch, true)).Find(".p4b-diff").OuterHtml;

        UsarPrerender();
        var prerender = Render<DiffView>(p => p
            .Add(x => x.OldText, Texto(20)).Add(x => x.NewText, Texto(20, i => i == 10 ? "Diez" : $"Línea {i}"))
            .Add(x => x.ShowModeSwitch, true)
            .SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.Equal(2, prerender.FindAll("button.p4b-diff-gap-toggle").Count);
        Assert.Equal(2, prerender.FindAll(".p4b-diff-toolbar button").Count);
        Assert.Equal(Normalizar(interactivo), Normalizar(prerender.Find(".p4b-diff").OuterHtml));
        Assert.Empty(JSInterop.Invocations);
    }

    // Generated ids and bUnit's event handlers change between instances.
    private static string Normalizar(string html) => System.Text.RegularExpressions.Regex.Replace(
        System.Text.RegularExpressions.Regex.Replace(html, @"p4b-diff-\d+", "p4b-diff-N"), @"blazor:on\w+=""\d+""", "");

    // -----------------------------------------------------------------------------------------------------
    // Performance and Virtualize
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Performance_FiveThousandLinesWithContext_RendersOnlyChanges()
    {
        var antes = Texto(5000);
        var despues = Texto(5000, i => i % 500 == 0 ? $"Línea {i} cambiada" : $"Línea {i}");

        var reloj = Stopwatch.StartNew();
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, antes).Add(x => x.NewText, despues));
        reloj.Stop();

        Assert.Equal(10, cut.Instance.Result.Additions);
        Assert.True(Filas(cut).Count <= 10 * 7, $"{Filas(cut).Count} filas");
        Assert.True(reloj.ElapsedMilliseconds < 3000, $"Ha tardado {reloj.ElapsedMilliseconds} ms.");
    }

    [Fact]
    public void Performance_FiveThousandFullLines_RendersInTime()
    {
        var antes = Texto(5000);
        var despues = Texto(5000, i => i % 500 == 0 ? $"Línea {i} cambiada" : $"Línea {i}");

        var reloj = Stopwatch.StartNew();
        var cut = Render<DiffView>(p => p.Add(x => x.OldText, antes).Add(x => x.NewText, despues).Add(x => x.Context, null));
        reloj.Stop();

        Assert.Equal(5000, Filas(cut).Count);
        Assert.True(reloj.ElapsedMilliseconds < 15000, $"Ha tardado {reloj.ElapsedMilliseconds} ms.");
    }

    [Fact]
    public void Virtualize_FiveThousandLines_RendersOnlyPartOfScrollableBody()
    {
        var antes = Texto(5000);
        var despues = Texto(5000, i => i % 500 == 0 ? $"Línea {i} cambiada" : $"Línea {i}");

        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, antes).Add(x => x.NewText, despues)
            .Add(x => x.Context, null).Add(x => x.Virtualize, true).Add(x => x.ItemSize, 20f));

        cut.Find(".p4b-diff-body").ShouldHaveClasses("p4b-diff-body", "p4b-diff-body-scroll");
        var filas = Filas(cut).Count;
        Assert.InRange(filas, 1, 4999);
        Assert.Equal("1", Filas(cut)[0].QuerySelector(".p4b-diff-num")!.TextContent);
    }

    [Fact]
    public void Virtualize_WithContext_HunkButtonAndExpansion()
    {
        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Texto(20))
            .Add(x => x.NewText, Texto(20, i => i == 10 ? "Diez" : $"Línea {i}"))
            .Add(x => x.Virtualize, true));

        var boton = cut.Find("button.p4b-diff-gap-toggle");
        Assert.Null(boton.GetAttribute("aria-controls"));
        var antes = Filas(cut).Count;

        boton.Click();

        cut.Find("button.p4b-diff-gap-toggle").ShouldHaveAria("expanded", "true");
        Assert.Equal(antes + 6, Filas(cut).Count);
    }

    // -----------------------------------------------------------------------------------------------------
    // Lifecycle and localization
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Dispose_WithoutResources_DoesNotThrow()
    {
        Render<DiffView>(p => p.Add(x => x.OldText, Antes).Add(x => x.NewText, Despues));

        var error = Record.Exception(() => DisposeComponentsAsync().GetAwaiter().GetResult());

        Assert.Null(error);
    }

    [Fact]
    public void Localization_English_InternalTextsInEnglish()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Render<DiffView>(p => p
            .Add(x => x.OldText, Texto(20)).Add(x => x.NewText, Texto(20, i => i == 10 ? "Diez" : $"Línea {i}"))
            .Add(x => x.ShowModeSwitch, true));

        cut.Find(".p4b-diff").ShouldHaveAria("label", "Differences");
        Assert.Equal(["Original", "Modified"], cut.FindAll(".p4b-diff-header-title").Select(e => e.TextContent));
        Assert.Equal("Added: 1. Removed: 1.", cut.Find(".p4b-diff-stats .visually-hidden").TextContent);
        Assert.Equal("6 unchanged lines", cut.Find(".p4b-diff-gap-toggle").TextContent);
        Assert.Equal(["Side by side", "Unified"], cut.FindAll(".p4b-diff-toolbar [role=group] button").Select(b => b.TextContent));
        Assert.Contains(cut.FindAll(".p4b-diff-code .visually-hidden"), e => e.TextContent == "Added: ");
    }
}
