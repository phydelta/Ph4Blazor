using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Diffing;

namespace Phydelta.Ph4Blazor.Tests.Diffs;

public class MergeViewTests : Ph4BlazorTestContext
{
    private const string Base = "título\nuno\ndos\ntres\nfin";
    private const string Izquierda = "título\nuno\nDOS (A)\ntres\nfin";
    private const string Derecha = "título\nuno\nDos (B)\ntres\nfin";

    private IRenderedComponent<MergeView> Conflicto(Action<ComponentParameterCollectionBuilder<MergeView>>? mas = null) =>
        Render<MergeView>(p =>
        {
            p.Add(x => x.BaseText, Base).Add(x => x.LeftText, Izquierda).Add(x => x.RightText, Derecha);
            mas?.Invoke(p);
        });

    private static IReadOnlyList<IElement> Codigos(IElement fila) => [.. fila.QuerySelectorAll(".p4b-diff-code")];

    private static IElement FilaDelConflicto(IRenderedComponent<MergeView> cut) =>
        cut.Find(".p4b-merge-toolbar").NextElementSibling!;

    // -----------------------------------------------------------------------------------------------------
    // Rendering
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Render_Conflict_ThreeColumnsStatusAndConflictBar()
    {
        var cut = Conflicto();

        var raiz = cut.Find(".p4b-merge");
        raiz.ShouldHaveClasses("p4b-diff", "p4b-merge");
        raiz.ShouldHaveRole("region");
        raiz.ShouldHaveAria("label", "Combinación a tres vías");
        Assert.Equal(["Base", "Izquierda", "Derecha"], cut.FindAll(".p4b-diff-header-title").Select(e => e.TextContent));

        var estado = cut.Find(".p4b-merge-status");
        estado.ShouldHaveRole("status");
        Assert.Equal("Un conflicto sin resolver", estado.TextContent);

        var barra = cut.Find(".p4b-merge-toolbar");
        barra.ShouldHaveRole("group");
        var etiqueta = cut.Find($"#{barra.GetAttribute("aria-labelledby")}");
        Assert.Equal("Conflicto 1 de 1", etiqueta.TextContent);
        var botones = barra.QuerySelectorAll("button");
        Assert.Equal(["Usar Izquierda", "Usar Derecha", "Usar ambas"], botones.Select(b => b.TextContent));
        Assert.All(botones, b =>
        {
            Assert.Equal("button", b.GetAttribute("type"));
            b.ShouldHaveAria("pressed", "false");
            Assert.False(b.HasAttribute("disabled"));
        });
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Render_Conflict_CellsMarkedWithoutRelyingOnColor()
    {
        var cut = Conflicto();

        var codigos = Codigos(FilaDelConflicto(cut));
        Assert.Equal(3, codigos.Count);
        Assert.All(codigos, c =>
        {
            c.ShouldHaveClasses("p4b-diff-code-conflict");
            Assert.Equal("En conflicto: ", c.QuerySelector(".visually-hidden")!.TextContent);
        });
        Assert.All(FilaDelConflicto(cut).QuerySelectorAll(".p4b-diff-marker"), m => Assert.Equal("!", m.TextContent));
        Assert.Equal(["3", "3", "3"], FilaDelConflicto(cut).QuerySelectorAll(".p4b-diff-num").Select(e => e.TextContent));
    }

    [Fact]
    public void Render_Result_WithConflictMarkersAndTitles()
    {
        var cut = Conflicto(p => p
            .Add(x => x.LeftVersion, new DiffVersion { Title = "Actual" })
            .Add(x => x.RightVersion, new DiffVersion { Title = "La tuya" }));

        var pre = cut.Find("pre.p4b-merge-result-code");
        Assert.Equal("Resultado", cut.Find($"#{pre.GetAttribute("aria-labelledby")}").TextContent);
        Assert.Equal("título\nuno\n<<<<<<< Actual\nDOS (A)\n=======\nDos (B)\n>>>>>>> La tuya\ntres\nfin", pre.TextContent);
        Assert.Equal(["Usar Actual", "Usar La tuya", "Usar ambas"], cut.FindAll(".p4b-merge-toolbar button").Select(b => b.TextContent));
    }

    [Fact]
    public void Render_OneSideChanges_AreTakenAndMarked()
    {
        var cut = Render<MergeView>(p => p
            .Add(x => x.BaseText, "a\nb\nc")
            .Add(x => x.LeftText, "a\nB\nc")
            .Add(x => x.RightText, "a\nb\nc"));

        Assert.Equal("Sin conflictos", cut.Find(".p4b-merge-status").TextContent);
        Assert.Empty(cut.FindAll(".p4b-merge-toolbar"));
        var codigos = Codigos(cut.FindAll(".p4b-diff-row")[1]);
        codigos[0].ShouldHaveClasses("p4b-diff-code-deleted");
        codigos[1].ShouldHaveClasses("p4b-diff-code-inserted");
        codigos[2].ShouldNotHaveClasses("p4b-diff-code-inserted", "p4b-diff-code-deleted");
        Assert.Equal("a\nB\nc", cut.Find("pre").TextContent);
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_MergesThem()
    {
        var cut = Conflicto(p => p
            .Add(x => x.Id, "conflicto")
            .Add(x => x.Class, "mt-2")
            .Add(x => x.Style, "--p4b-diff-num-width: 4ch")
            .AddUnmatched("aria-label", "Resolver cambios")
            .AddUnmatched("data-id", "x"));

        var raiz = cut.Find(".p4b-merge");
        Assert.Equal("conflicto", raiz.Id);
        raiz.ShouldHaveClasses("p4b-merge", "mt-2");
        raiz.ShouldHaveNoDuplicateClasses();
        Assert.Equal("--p4b-diff-num-width: 4ch", raiz.GetAttribute("style"));
        raiz.ShouldHaveAria("label", "Resolver cambios");
        Assert.Equal("x", raiz.GetAttribute("data-id"));
    }

    [Fact]
    public void Render_BarOptions_BaseWithoutBothOrResultOrNumbers()
    {
        var cut = Conflicto(p => p
            .Add(x => x.AllowBase, true).Add(x => x.AllowBoth, false)
            .Add(x => x.ShowResult, false).Add(x => x.ShowLineNumbers, false).Add(x => x.ShowHeader, false));

        Assert.Equal(["Usar Base", "Usar Izquierda", "Usar Derecha"], cut.FindAll(".p4b-merge-toolbar button").Select(b => b.TextContent));
        Assert.Empty(cut.FindAll(".p4b-merge-result"));
        Assert.Empty(cut.FindAll(".p4b-diff-num"));
        Assert.Empty(cut.FindAll(".p4b-diff-header"));
        cut.Find(".p4b-merge").ShouldHaveClasses("p4b-diff-no-numbers");
    }

    [Fact]
    public void Render_HeadersWithVersionsAndTemplate()
    {
        var cut = Conflicto(p => p
            .Add(x => x.BaseVersion, new DiffVersion { Title = "Común", Author = "Sistema" })
            .Add(x => x.HeaderTemplate, (DiffHeaderContext c) => b => b.AddContent(0, $"{c.Column}={c.Title}")));

        Assert.Equal(["Base=Común", "Left=Izquierda", "Right=Derecha"], cut.FindAll(".p4b-diff-header-cell").Select(e => e.TextContent));
    }

    // -----------------------------------------------------------------------------------------------------
    // Choose
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Choose_Left_UpdatesCellsStatusResultAndEvents()
    {
        string? valor = null;
        bool? resueltos = null;
        IReadOnlyDictionary<int, MergeChoice>? elecciones = null;
        MergeConflictChoice? eleccion = null;
        var cut = Conflicto(p => p
            .Add(x => x.ValueChanged, (string v) => valor = v)
            .Add(x => x.AllResolvedChanged, (bool r) => resueltos = r)
            .Add(x => x.ResolutionsChanged, (IReadOnlyDictionary<int, MergeChoice> r) => elecciones = r)
            .Add(x => x.OnChoose, (MergeConflictChoice c) => eleccion = c));
        valor = null;
        resueltos = null;

        cut.FindAll(".p4b-merge-toolbar button")[0].Click();

        Assert.Equal("título\nuno\nDOS (A)\ntres\nfin", valor);
        Assert.True(resueltos);
        Assert.Equal(MergeChoice.Left, Assert.Single(elecciones!).Value);
        Assert.Equal(MergeChoice.Left, eleccion!.Choice);
        Assert.Equal(0, eleccion.Chunk.ConflictIndex);
        Assert.Equal("Todos los conflictos resueltos", cut.Find(".p4b-merge-status").TextContent);
        cut.Find(".p4b-merge-status").ShouldHaveClasses("text-success");
        cut.Find(".p4b-merge-toolbar").ShouldHaveClasses("p4b-merge-toolbar-resolved");
        cut.FindAll(".p4b-merge-toolbar button")[0].ShouldHaveAria("pressed", "true");
        cut.FindAll(".p4b-merge-toolbar button")[0].ShouldHaveClasses("active");
        var codigos = Codigos(FilaDelConflicto(cut));
        codigos[0].ShouldHaveClasses("p4b-diff-code-discarded");
        codigos[1].ShouldHaveClasses("p4b-diff-code-inserted");
        codigos[2].ShouldHaveClasses("p4b-diff-code-discarded");
        Assert.Equal("Descartada: ", codigos[2].QuerySelector(".visually-hidden")!.TextContent);
        Assert.Equal(valor, cut.Find("pre").TextContent);
        Assert.Equal(valor, cut.Instance.Text);
    }

    [Fact]
    public void Choose_Both_LeftThenRight()
    {
        var cut = Conflicto();

        cut.FindAll(".p4b-merge-toolbar button")[2].Click();

        Assert.Equal("título\nuno\nDOS (A)\nDos (B)\ntres\nfin", cut.Instance.Text);
        var codigos = Codigos(FilaDelConflicto(cut));
        codigos[0].ShouldHaveClasses("p4b-diff-code-discarded");
        codigos[1].ShouldHaveClasses("p4b-diff-code-inserted");
        codigos[2].ShouldHaveClasses("p4b-diff-code-inserted");
    }

    [Fact]
    public void Choose_SameTwice_UndoesIt()
    {
        bool? resueltos = null;
        MergeConflictChoice? eleccion = null;
        var cut = Conflicto(p => p
            .Add(x => x.AllResolvedChanged, (bool r) => resueltos = r)
            .Add(x => x.OnChoose, (MergeConflictChoice c) => eleccion = c));

        cut.FindAll(".p4b-merge-toolbar button")[1].Click();
        cut.FindAll(".p4b-merge-toolbar button")[1].Click();

        Assert.Null(eleccion!.Choice);
        Assert.False(resueltos);
        Assert.Empty(cut.Instance.Choices);
        cut.FindAll(".p4b-merge-toolbar button")[1].ShouldHaveAria("pressed", "false");
        Assert.Contains("<<<<<<<", cut.Find("pre").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Binding_Value_NotifiesOnStartIfDifferent()
    {
        string? valor = null;
        bool? resueltos = null;

        Render<MergeView>(p => p
            .Add(x => x.BaseText, "a").Add(x => x.LeftText, "b").Add(x => x.RightText, "a")
            .Add(x => x.ValueChanged, (string v) => valor = v)
            .Add(x => x.AllResolvedChanged, (bool r) => resueltos = r));

        Assert.Equal("b", valor);
        Assert.True(resueltos);
    }

    [Fact]
    public void Binding_ValueAlreadyMatches_DoesNotNotify()
    {
        var avisos = 0;

        Render<MergeView>(p => p
            .Add(x => x.BaseText, "a").Add(x => x.LeftText, "b").Add(x => x.RightText, "a")
            .Add(x => x.Value, "b").Add(x => x.AllResolved, true)
            .Add(x => x.ValueChanged, (string _) => avisos++)
            .Add(x => x.AllResolvedChanged, (bool _) => avisos++));

        Assert.Equal(0, avisos);
    }

    [Fact]
    public void Resolutions_FromParent_AreAppliedAndInvalidIgnored()
    {
        var cut = Conflicto(p => p.Add(x => x.Resolutions, new Dictionary<int, MergeChoice> { [0] = MergeChoice.Right, [7] = MergeChoice.Left }));

        Assert.Equal("título\nuno\nDos (B)\ntres\nfin", cut.Find("pre").TextContent);
        Assert.Equal([0], cut.Instance.Choices.Keys);
        cut.FindAll(".p4b-merge-toolbar button")[1].ShouldHaveAria("pressed", "true");
    }

    [Fact]
    public void Resolutions_Unbound_ChoiceKeptWhenRenderedAgain()
    {
        var cut = Conflicto();
        cut.FindAll(".p4b-merge-toolbar button")[0].Click();

        cut.Render(p => p.Add(x => x.ShowResult, true));

        Assert.Equal(MergeChoice.Left, cut.Instance.Choices[0]);
    }

    [Fact]
    public void Parameters_TextChanges_RecalculatesAndForgetsChoices()
    {
        var cut = Conflicto();
        cut.FindAll(".p4b-merge-toolbar button")[0].Click();

        cut.Render(p => p.Add(x => x.RightText, Izquierda));

        Assert.Empty(cut.Instance.Choices);
        Assert.False(cut.Instance.Result.HasConflicts);
        Assert.Equal("Sin conflictos", cut.Find(".p4b-merge-status").TextContent);
    }

    [Fact]
    public void Parameters_ComputedMerge_IsUsed()
    {
        var merge = TextMerge.Compute("a\nb", "a\nB1", "a\nB2");

        var cut = Render<MergeView>(p => p.Add(x => x.Merge, merge));

        Assert.Same(merge, cut.Instance.Result);
        Assert.Single(cut.FindAll(".p4b-merge-toolbar"));
    }

    [Fact]
    public void Status_SeveralConflicts_CountsRemaining()
    {
        var cut = Render<MergeView>(p => p
            .Add(x => x.BaseText, string.Join('\n', TextDiffTests.Lineas(1, 30)))
            .Add(x => x.LeftText, string.Join('\n', TextDiffTests.Lineas(1, 30)).Replace("L5\n", "L5a\n", StringComparison.Ordinal).Replace("L25", "L25a", StringComparison.Ordinal))
            .Add(x => x.RightText, string.Join('\n', TextDiffTests.Lineas(1, 30)).Replace("L5\n", "L5b\n", StringComparison.Ordinal).Replace("L25", "L25b", StringComparison.Ordinal)));

        Assert.Equal("2 conflictos sin resolver", cut.Find(".p4b-merge-status").TextContent);
        Assert.Equal(["Conflicto 1 de 2", "Conflicto 2 de 2"], cut.FindAll(".p4b-merge-toolbar-label").Select(e => e.TextContent));

        cut.FindAll(".p4b-merge-toolbar")[1].QuerySelector("button")!.Click();

        Assert.Equal("Un conflicto sin resolver", cut.Find(".p4b-merge-status").TextContent);
    }

    // -----------------------------------------------------------------------------------------------------
    // Collapsible context
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Context_EqualLengthHunk_CollapsesAndExpands()
    {
        var lineas = string.Join('\n', TextDiffTests.Lineas(1, 20));
        var cut = Render<MergeView>(p => p
            .Add(x => x.BaseText, lineas)
            .Add(x => x.LeftText, lineas.Replace("L10", "L10a", StringComparison.Ordinal))
            .Add(x => x.RightText, lineas.Replace("L10", "L10b", StringComparison.Ordinal)));

        var botones = cut.FindAll("button.p4b-diff-gap-toggle");
        Assert.Equal(["6 líneas sin cambios", "7 líneas sin cambios"], botones.Select(b => b.TextContent));
        Assert.Equal(7, cut.FindAll(".p4b-diff-row").Count);

        botones[1].Click();

        cut.FindAll("button.p4b-diff-gap-toggle")[1].ShouldHaveAria("expanded", "true");
        Assert.Equal(14, cut.FindAll(".p4b-diff-row").Count);
    }

    // -----------------------------------------------------------------------------------------------------
    // Render modes
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void StaticSsr_DisabledButtonsAndHunksWithDetails()
    {
        UsarStaticSsr();
        var lineas = string.Join('\n', TextDiffTests.Lineas(1, 20));

        var cut = Render<MergeView>(p => p
            .Add(x => x.BaseText, lineas)
            .Add(x => x.LeftText, lineas.Replace("L10", "L10a", StringComparison.Ordinal))
            .Add(x => x.RightText, lineas.Replace("L10", "L10b", StringComparison.Ordinal))
            .Add(x => x.Resolutions, new Dictionary<int, MergeChoice> { [0] = MergeChoice.Right }));

        Assert.All(cut.FindAll(".p4b-merge-toolbar button"), b => Assert.True(b.HasAttribute("disabled")));
        Assert.Equal(2, cut.FindAll("details.p4b-diff-gap").Count);
        Assert.Empty(cut.FindAll("button.p4b-diff-gap-toggle"));
        Assert.Contains("L10b", cut.Find("pre").TextContent, StringComparison.Ordinal);
        Assert.Empty(JSInterop.Invocations);
    }

    [Fact]
    public void Prerender_EnabledButtons()
    {
        UsarPrerender();

        var cut = Conflicto(p => p.SetAssignedRenderMode(RenderMode.InteractiveServer));

        Assert.All(cut.FindAll(".p4b-merge-toolbar button"), b => Assert.False(b.HasAttribute("disabled")));
        Assert.Empty(JSInterop.Invocations);
    }

    // -----------------------------------------------------------------------------------------------------
    // Lifecycle and localization
    // -----------------------------------------------------------------------------------------------------

    [Fact]
    public void Dispose_WithoutResources_DoesNotThrow()
    {
        Conflicto();

        var error = Record.Exception(() => DisposeComponentsAsync().GetAwaiter().GetResult());

        Assert.Null(error);
    }

    [Fact]
    public void Localization_English_InternalTextsInEnglish()
    {
        using var _ = new CulturaDePrueba("en-US");

        var cut = Conflicto();

        cut.Find(".p4b-merge").ShouldHaveAria("label", "Three-way merge");
        Assert.Equal(["Common base", "Left", "Right"], cut.FindAll(".p4b-diff-header-title").Select(e => e.TextContent));
        Assert.Equal("One unresolved conflict", cut.Find(".p4b-merge-status").TextContent);
        Assert.Equal("Conflict 1 of 1", cut.Find(".p4b-merge-toolbar-label").TextContent);
        Assert.Equal(["Use Left", "Use Right", "Use both"], cut.FindAll(".p4b-merge-toolbar button").Select(b => b.TextContent));
        Assert.Equal("Result", cut.Find(".p4b-merge-result-title").TextContent);
        Assert.Equal("In conflict: ", cut.Find(".p4b-diff-code-conflict .visually-hidden").TextContent);
    }
}
