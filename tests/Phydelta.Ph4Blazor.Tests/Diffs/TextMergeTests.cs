using System.Diagnostics;
using Phydelta.Ph4Blazor.Diffing;

namespace Phydelta.Ph4Blazor.Tests.Diffs;

/// <summary>Three-way merge (#69), without UI.</summary>
[Collection(TimedTests.Name)]
public class TextMergeTests
{
    private const string Base = "uno\ndos\ntres\ncuatro\ncinco\n";

    [Fact]
    public void Compute_NoChanges_OneEqualChunk()
    {
        var merge = TextMerge.Compute(Base, Base, Base);

        var tramo = Assert.Single(merge.Chunks);
        Assert.Equal(MergeChunkKind.Unchanged, tramo.Kind);
        Assert.False(merge.HasConflicts);
        Assert.True(merge.IsResolved(null));
        Assert.Equal(Base, merge.GetText());
    }

    [Fact]
    public void Compute_ChangesOnEachSideWithoutOverlap_TakenAlone()
    {
        var izquierda = "UNO\ndos\ntres\ncuatro\ncinco\n";
        var derecha = "uno\ndos\ntres\ncuatro\nCINCO\nseis\n";

        var merge = TextMerge.Compute(Base, izquierda, derecha);

        Assert.False(merge.HasConflicts);
        Assert.Equal([MergeChunkKind.LeftChanged, MergeChunkKind.Unchanged, MergeChunkKind.RightChanged],
            merge.Chunks.Select(c => c.Kind));
        Assert.Equal("UNO\ndos\ntres\ncuatro\nCINCO\nseis\n", merge.GetText());
        Assert.All(merge.Chunks, c => Assert.Equal(-1, c.ConflictIndex));
    }

    [Fact]
    public void Compute_SameChangeOnBothSides_NoConflict()
    {
        var cambiado = "uno\nDOS\ntres\ncuatro\ncinco\n";

        var merge = TextMerge.Compute(Base, cambiado, cambiado);

        Assert.False(merge.HasConflicts);
        Assert.Contains(merge.Chunks, c => c.Kind == MergeChunkKind.BothChangedSame);
        Assert.Equal(cambiado, merge.GetText());
    }

    [Fact]
    public void Compute_DifferentChangesOnSameLine_Conflict()
    {
        var merge = TextMerge.Compute(Base, "uno\nDos (A)\ntres\ncuatro\ncinco\n", "uno\nDos (B)\ntres\ncuatro\ncinco\n");

        var conflicto = Assert.Single(merge.Conflicts);
        Assert.Equal(0, conflicto.ConflictIndex);
        Assert.Equal(["dos"], conflicto.BaseLines);
        Assert.Equal(["Dos (A)"], conflicto.LeftLines);
        Assert.Equal(["Dos (B)"], conflicto.RightLines);
        Assert.Equal(1, conflicto.BaseStart);
        Assert.Equal(1, conflicto.LeftStart);
        Assert.Equal(1, conflicto.RightStart);
        Assert.Null(conflicto.ResolvedLines);
        Assert.False(merge.IsResolved(null));
        Assert.False(merge.IsResolved(new Dictionary<int, MergeChoice>()));
    }

    [Theory]
    [InlineData(MergeChoice.Left, "uno\nDos (A)\ntres\n")]
    [InlineData(MergeChoice.Right, "uno\nDos (B)\ntres\n")]
    [InlineData(MergeChoice.Both, "uno\nDos (A)\nDos (B)\ntres\n")]
    [InlineData(MergeChoice.Base, "uno\ndos\ntres\n")]
    public void GetText_WithChoice_AppliesChoice(MergeChoice eleccion, string esperado)
    {
        var merge = TextMerge.Compute("uno\ndos\ntres\n", "uno\nDos (A)\ntres\n", "uno\nDos (B)\ntres\n");
        var elecciones = new Dictionary<int, MergeChoice> { [0] = eleccion };

        Assert.True(merge.IsResolved(elecciones));
        Assert.Equal(esperado, merge.GetText(elecciones));
    }

    [Fact]
    public void GetText_Unresolved_ConflictMarkers()
    {
        var merge = TextMerge.Compute("a\nb\nc", "a\nB1\nc", "a\nB2\nc");

        Assert.Equal("a\n<<<<<<< actual\nB1\n=======\nB2\n>>>>>>> tuya\nc", merge.GetText(null, "actual", "tuya"));
    }

    [Fact]
    public void Compute_AdjacentChanges_AreOneConflict()
    {
        // The left side changes line 2 and the right side line 3: they touch, so they go together (as diff3 and git do).
        var merge = TextMerge.Compute("1\n2\n3\n4", "1\nDOS\n3\n4", "1\n2\nTRES\n4");

        var conflicto = Assert.Single(merge.Conflicts);
        Assert.Equal(["2", "3"], conflicto.BaseLines);
        Assert.Equal(["DOS", "3"], conflicto.LeftLines);
        Assert.Equal(["2", "TRES"], conflicto.RightLines);
    }

    [Fact]
    public void Compute_InsertionsAtSameSpot_Conflict()
    {
        var merge = TextMerge.Compute("a\nb", "a\nx\nb", "a\ny\nb");

        var conflicto = Assert.Single(merge.Conflicts);
        Assert.Empty(conflicto.BaseLines);
        Assert.Equal(["x"], conflicto.LeftLines);
        Assert.Equal(["y"], conflicto.RightLines);
        Assert.Equal("a\nx\ny\nb", merge.GetText(new Dictionary<int, MergeChoice> { [0] = MergeChoice.Both }));
    }

    [Fact]
    public void Compute_SeveralConflicts_IndexesInOrderAndShiftedPositions()
    {
        var baseTexto = string.Join('\n', TextDiffTests.Lineas(1, 20));
        var izquierda = baseTexto.Replace("L2\n", "L2a\nL2b\n", StringComparison.Ordinal).Replace("L15", "L15-A", StringComparison.Ordinal);
        var derecha = baseTexto.Replace("L2\n", "L2c\n", StringComparison.Ordinal).Replace("L15", "L15-B", StringComparison.Ordinal);

        var merge = TextMerge.Compute(baseTexto, izquierda, derecha);

        Assert.Equal(2, merge.Conflicts.Count);
        Assert.Equal([0, 1], merge.Conflicts.Select(c => c.ConflictIndex));
        var segundo = merge.Conflicts[1];
        Assert.Equal(14, segundo.BaseStart);
        Assert.Equal(15, segundo.LeftStart);
        Assert.Equal(14, segundo.RightStart);
        Assert.False(merge.IsResolved(new Dictionary<int, MergeChoice> { [0] = MergeChoice.Left }));
        Assert.True(merge.IsResolved(new Dictionary<int, MergeChoice> { [0] = MergeChoice.Left, [1] = MergeChoice.Right }));
    }

    [Fact]
    public void Compute_CarriageReturns_AreKept()
    {
        var merge = TextMerge.Compute("a\r\nb\r\n", "a\r\nB\r\n", "a\r\nb\r\n");

        Assert.Equal("\r\n", merge.NewLine);
        Assert.True(merge.TrailingNewLine);
        Assert.Equal("a\r\nB\r\n", merge.GetText());
    }

    [Fact]
    public void Compute_LineLists_UsesNewline()
    {
        var merge = TextMerge.Compute(["a", "b"], ["a", "b", "c"], ["a", "b"]);

        Assert.Equal("a\nb\nc", merge.GetText());
        Assert.Throws<ArgumentNullException>(() => TextMerge.Compute(null!, [], []));
    }

    [Fact]
    public void MergeChunk_GetLines_OutOfRangeValue_Throws()
    {
        var conflicto = TextMerge.Compute("a", "b", "c").Conflicts[0];

        Assert.Throws<ArgumentOutOfRangeException>(() => conflicto.GetLines((MergeChoice)99));
    }

    // Property tests of the merge with random texts: if one side changes nothing, the result is the other; each
    // span rebuilds the base and both sides in order.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Compute_RandomTexts_ChunksRebuildThreeVersions(int semilla)
    {
        var azar = new Random(semilla);
        for (var caso = 0; caso < 150; caso++)
        {
            var b = Enumerable.Range(0, azar.Next(0, 15)).Select(_ => ((char)('a' + azar.Next(5))).ToString()).ToList();
            var l = Mutar(azar, b);
            var r = Mutar(azar, b);

            var merge = TextMerge.Compute(b, l, r);

            Assert.Equal(b, merge.Chunks.SelectMany(c => c.BaseLines));
            Assert.Equal(l, merge.Chunks.SelectMany(c => c.LeftLines));
            Assert.Equal(r, merge.Chunks.SelectMany(c => c.RightLines));
            Assert.Equal(l, TextMerge.Compute(b, l, b).Chunks.SelectMany(c => c.ResolvedLines!));
            Assert.Equal(r, TextMerge.Compute(b, b, r).Chunks.SelectMany(c => c.ResolvedLines!));

            var todoIzquierda = merge.Conflicts.ToDictionary(c => c.ConflictIndex, _ => MergeChoice.Left);
            Assert.True(merge.IsResolved(todoIzquierda));
            Assert.DoesNotContain("<<<<<<<", merge.GetText(todoIzquierda), StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Compute_FiveThousandLines_IsFast()
    {
        var baseLineas = Enumerable.Range(1, 5000).Select(i => $"Línea {i}").ToList();
        var izquierda = baseLineas.ToList();
        var derecha = baseLineas.ToList();
        for (var i = 0; i < 5000; i += 250)
        {
            izquierda[i] = "A " + i;
            derecha[i + 100] = "B " + i;
        }
        izquierda[4999] = "A final";
        derecha[4999] = "B final";

        var reloj = Stopwatch.StartNew();
        var merge = TextMerge.Compute(baseLineas, izquierda, derecha);
        reloj.Stop();

        Assert.Single(merge.Conflicts);
        Assert.True(reloj.ElapsedMilliseconds < 2000, $"Ha tardado {reloj.ElapsedMilliseconds} ms.");
    }

    private static List<string> Mutar(Random azar, List<string> origen)
    {
        var resultado = origen.ToList();
        for (var i = azar.Next(0, 4); i > 0; i--)
        {
            if (azar.Next(2) == 0 && resultado.Count > 0)
            {
                resultado.RemoveAt(azar.Next(resultado.Count));
            }
            else
            {
                resultado.Insert(azar.Next(resultado.Count + 1), ((char)('f' + azar.Next(3))).ToString());
            }
        }
        return resultado;
    }
}
