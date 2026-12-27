using System.Diagnostics;
using Phydelta.Ph4Blazor.Diffing;

namespace Phydelta.Ph4Blazor.Tests.Diffs;

/// <summary>Line and word diff algorithm (#69), without UI.</summary>
[Collection(TimedTests.Name)]
public class TextDiffTests
{
    [Theory]
    [InlineData(null, new string[0])]
    [InlineData("", new string[0])]
    [InlineData("a", new[] { "a" })]
    [InlineData("a\n", new[] { "a" })]
    [InlineData("a\nb", new[] { "a", "b" })]
    [InlineData("a\r\nb\r\n", new[] { "a", "b" })]
    [InlineData("a\rb", new[] { "a", "b" })]
    [InlineData("a\n\n", new[] { "a", "" })]
    [InlineData("\n", new[] { "" })]
    public void SplitLines_MixedLineBreaks_SplitsWithoutTrailingEmptyLine(string? texto, string[] esperado)
    {
        Assert.Equal(esperado, TextDiff.SplitLines(texto));
    }

    [Fact]
    public void Compare_EqualTexts_NoChangesAndOneBlock()
    {
        var diff = TextDiff.Compare("uno\ndos\ntres", "uno\ndos\ntres");

        Assert.False(diff.HasChanges);
        Assert.Equal(0, diff.Additions);
        Assert.Equal(0, diff.Deletions);
        var bloque = Assert.Single(diff.Blocks);
        Assert.Equal(DiffBlockKind.Unchanged, bloque.Kind);
        Assert.Equal([1, 2, 3], bloque.Lines.Select(l => l.OldNumber!.Value));
        Assert.Equal([1, 2, 3], bloque.Lines.Select(l => l.NewNumber!.Value));
    }

    [Fact]
    public void Compare_BothEmpty_NoBlocks()
    {
        var diff = TextDiff.Compare(null, "");

        Assert.Empty(diff.Blocks);
        Assert.False(diff.HasChanges);
        Assert.Empty(diff.GetHunks());
        Assert.Equal("", diff.ToUnifiedDiff());
    }

    [Fact]
    public void Compare_FromEmpty_AllAdded()
    {
        var diff = TextDiff.Compare("", "a\nb");

        Assert.Equal(2, diff.Additions);
        Assert.Equal(0, diff.Deletions);
        var bloque = Assert.Single(diff.Blocks);
        Assert.Equal(DiffBlockKind.Changed, bloque.Kind);
        Assert.Empty(bloque.OldLines);
        Assert.All(bloque.NewLines, l => Assert.Equal(DiffLineKind.Inserted, l.Kind));
        Assert.All(bloque.Rows, r => Assert.Null(r.Old));
    }

    [Fact]
    public void Compare_ReplacedLine_BlocksAndNumbersCorrect()
    {
        var diff = TextDiff.Compare("a\nb\nc\nd", "a\nB\nc\nd\ne");

        Assert.Equal(2, diff.Additions);
        Assert.Equal(1, diff.Deletions);
        Assert.Equal([DiffBlockKind.Unchanged, DiffBlockKind.Changed, DiffBlockKind.Unchanged, DiffBlockKind.Changed],
            diff.Blocks.Select(b => b.Kind));

        var cambio = diff.Blocks[1];
        Assert.Equal(1, cambio.OldStart);
        Assert.Equal(1, cambio.NewStart);
        Assert.Equal("b", Assert.Single(cambio.OldLines).Text);
        Assert.Equal(2, cambio.OldLines[0].OldNumber);
        Assert.Null(cambio.OldLines[0].NewNumber);
        Assert.Equal("B", Assert.Single(cambio.NewLines).Text);
        Assert.Equal(2, cambio.NewLines[0].NewNumber);

        var fila = Assert.Single(cambio.Rows);
        Assert.Same(cambio.OldLines[0], fila.Old);
        Assert.Same(cambio.NewLines[0], fila.New);

        Assert.Equal(["a", "b", "B", "c", "d", "e"], diff.Lines.Select(l => l.Text));
        Assert.Equal(5, diff.Rows.Count());
    }

    [Fact]
    public void Compare_UnequalBlock_RowsWithGaps()
    {
        var diff = TextDiff.Compare("x\n1\n2\n3\ny", "x\nuno\ny");

        var cambio = diff.Blocks.Single(b => b.Kind == DiffBlockKind.Changed);
        Assert.Equal(3, cambio.Rows.Count);
        Assert.NotNull(cambio.Rows[0].New);
        Assert.Null(cambio.Rows[1].New);
        Assert.Null(cambio.Rows[2].New);
        Assert.Equal(["1", "2", "3", "uno"], cambio.Lines.Select(l => l.Text));
    }

    [Fact]
    public void Compare_IgnoreCase_UppercaseEqual()
    {
        var diff = TextDiff.Compare("Hola\nMundo", "hola\nMUNDO", new DiffOptions { IgnoreCase = true });

        Assert.False(diff.HasChanges);
        Assert.Equal(["hola", "MUNDO"], diff.Lines.Select(l => l.Text));
    }

    [Fact]
    public void Compare_IgnoreWhitespace_SpacesEqual()
    {
        var opciones = new DiffOptions { IgnoreWhitespace = true };

        Assert.False(TextDiff.Compare("  a   b \nc", "a b\n\tc  ", opciones).HasChanges);
        Assert.True(TextDiff.Compare("ab", "a b", opciones).HasChanges);
        Assert.True(TextDiff.Compare("a b", "a  b").HasChanges);
    }

    [Fact]
    public void Compare_SimilarLines_WordDifferences()
    {
        var diff = TextDiff.Compare("El gato come pescado.", "El perro come pescado.");

        var cambio = Assert.Single(diff.Blocks);
        var antes = cambio.OldLines[0].Segments!;
        var despues = cambio.NewLines[0].Segments!;
        Assert.Equal([new DiffSegment("El ", false), new DiffSegment("gato", true), new DiffSegment(" come pescado.", false)], antes);
        Assert.Equal([new DiffSegment("El ", false), new DiffSegment("perro", true), new DiffSegment(" come pescado.", false)], despues);
        Assert.Equal(cambio.OldLines[0].Text, string.Concat(antes.Select(s => s.Text)));
    }

    [Fact]
    public void Compare_VeryDifferentLines_NoWords()
    {
        var diff = TextDiff.Compare("Primera versión del párrafo", "Nada que ver con lo anterior");

        Assert.Null(diff.Blocks[0].OldLines[0].Segments);
        Assert.Null(diff.Blocks[0].NewLines[0].Segments);
    }

    [Fact]
    public void Compare_WordDiffDisabled_NoWords()
    {
        var diff = TextDiff.Compare("a b c", "a x c", new DiffOptions { WordDiff = false });

        Assert.Null(diff.Blocks[0].OldLines[0].Segments);
    }

    [Fact]
    public void Compare_LineTooLong_NoWords()
    {
        var larga = new string('a', 50) + " b";
        var diff = TextDiff.Compare(larga, larga + " c", new DiffOptions { WordDiffMaxLineLength = 10 });

        Assert.Null(diff.Blocks[0].NewLines[0].Segments);
    }

    [Fact]
    public void CompareWords_SpaceBetweenChangedWords_MergesIntoChange()
    {
        var (antes, despues) = TextDiff.CompareWords("x uno dos y", "x tres cuatro y");

        Assert.Equal([new DiffSegment("x ", false), new DiffSegment("uno dos", true), new DiffSegment(" y", false)], antes);
        Assert.Equal([new DiffSegment("x ", false), new DiffSegment("tres cuatro", true), new DiffSegment(" y", false)], despues);
    }

    [Fact]
    public void CompareWords_SurrogatePairs_AreNotSplit()
    {
        var (antes, despues) = TextDiff.CompareWords("hola 😀", "hola 😎");

        Assert.Equal("😀", antes[^1].Text);
        Assert.True(antes[^1].Changed);
        Assert.Equal("😎", despues[^1].Text);
    }

    [Fact]
    public void GetHunks_FarChanges_TwoChunksWithContext()
    {
        var antes = Lineas(1, 20);
        var despues = antes.ToList();
        despues[1] = "dos";
        despues[17] = "dieciocho";

        var hunks = TextDiff.Compare(antes, despues).GetHunks(context: 3);

        Assert.Equal(2, hunks.Count);
        Assert.Equal("@@ -1,5 +1,5 @@", hunks[0].Header);
        Assert.Equal("@@ -15,6 +15,6 @@", hunks[1].Header);
        Assert.Equal(["L1", "L2", "dos", "L3", "L4", "L5"], hunks[0].Lines.Select(l => l.Text));
    }

    [Fact]
    public void GetHunks_NearChanges_OneChunk()
    {
        var antes = Lineas(1, 12);
        var despues = antes.ToList();
        despues[2] = "x";
        despues[8] = "y";

        var hunk = Assert.Single(TextDiff.Compare(antes, despues).GetHunks(context: 3));

        Assert.Equal("@@ -1,12 +1,12 @@", hunk.Header);
    }

    [Fact]
    public void GetHunks_WithoutContextAndPureInsertion_HeaderAsDiff()
    {
        var hunk = Assert.Single(TextDiff.Compare("a\nb", "a\nnueva\nb").GetHunks(context: 0));

        Assert.Equal("@@ -1,0 +2,1 @@", hunk.Header);
        Assert.Throws<ArgumentOutOfRangeException>(() => TextDiff.Compare("a", "b").GetHunks(-1));
    }

    [Fact]
    public void ToUnifiedDiff_UnifiedDiffFormat()
    {
        var parche = TextDiff.Compare("a\nb\nc\n", "a\nB\nc\n").ToUnifiedDiff(context: 1, "antes.txt", "despues.txt");

        Assert.Equal("--- antes.txt\n+++ despues.txt\n@@ -1,3 +1,3 @@\n a\n-b\n+B\n c\n", parche);
    }

    [Fact]
    public void Compare_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => TextDiff.Compare(null!, Array.Empty<string>()));
        Assert.Throws<ArgumentNullException>(() => TextDiff.CompareWords(null!, ""));
    }

    // Check the algorithm against the longest common subsequence computed by dynamic programming: the result must be valid
    // (the paired lines are equal and in order) and minimal (as many equal lines as the LCS).
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Compare_RandomTexts_ValidAndMinimalResult(int semilla)
    {
        var azar = new Random(semilla);
        for (var caso = 0; caso < 200; caso++)
        {
            var a = Aleatorias(azar, azar.Next(0, 25), alfabeto: 4);
            var b = azar.Next(3) == 0 ? Aleatorias(azar, azar.Next(0, 25), alfabeto: 4) : Mutar(azar, a);

            var diff = TextDiff.Compare(a, b, new DiffOptions { WordDiff = false });

            Assert.Equal(a, diff.Blocks.SelectMany(x => x.OldLines).Select(l => l.Text));
            Assert.Equal(b, diff.Blocks.SelectMany(x => x.NewLines).Select(l => l.Text));
            var iguales = diff.Blocks.Where(x => x.Kind == DiffBlockKind.Unchanged).Sum(x => x.OldLines.Count);
            Assert.Equal(Lcs(a, b), iguales);
            Assert.Equal(a.Count - iguales, diff.Deletions);
            Assert.Equal(b.Count - iguales, diff.Additions);
            Assert.All(diff.Lines, l =>
            {
                if (l.Kind == DiffLineKind.Unchanged)
                {
                    Assert.Equal(a[l.OldNumber!.Value - 1], b[l.NewNumber!.Value - 1]);
                }
            });
        }
    }

    [Fact]
    public void Compare_FiveThousandLines_IsFast()
    {
        var antes = Enumerable.Range(1, 5000).Select(i => $"Línea {i}: texto de ejemplo con algunas palabras más").ToList();
        var despues = antes.ToList();
        for (var i = 10; i < despues.Count; i += 100)
        {
            despues[i] = despues[i].Replace("ejemplo", "prueba", StringComparison.Ordinal);
        }
        despues.InsertRange(2500, Enumerable.Range(0, 30).Select(i => $"insertada {i}"));
        despues.RemoveRange(4000, 20);

        TextDiff.Compare(antes, despues); // Warm-up (JIT).
        var reloj = Stopwatch.StartNew();
        var diff = TextDiff.Compare(antes, despues);
        reloj.Stop();

        Assert.Equal(50 + 30, diff.Additions);
        Assert.Equal(50 + 20, diff.Deletions);
        Assert.True(reloj.ElapsedMilliseconds < 1000, $"Ha tardado {reloj.ElapsedMilliseconds} ms.");
    }

    [Fact]
    public void Compare_FiveThousandAllDifferentLines_FinishesInTime()
    {
        var antes = Enumerable.Range(1, 5000).Select(i => $"a{i}").ToList();
        var despues = Enumerable.Range(1, 5000).Select(i => $"b{i}").ToList();

        var reloj = Stopwatch.StartNew();
        var diff = TextDiff.Compare(antes, despues, new DiffOptions { WordDiff = false });
        reloj.Stop();

        Assert.Equal(5000, diff.Additions);
        Assert.Equal(5000, diff.Deletions);
        Assert.True(reloj.ElapsedMilliseconds < 5000, $"Ha tardado {reloj.ElapsedMilliseconds} ms.");
    }

    internal static List<string> Lineas(int desde, int hasta) =>
        [.. Enumerable.Range(desde, hasta - desde + 1).Select(i => $"L{i}")];

    private static List<string> Aleatorias(Random azar, int n, int alfabeto) =>
        [.. Enumerable.Range(0, n).Select(_ => ((char)('a' + azar.Next(alfabeto))).ToString())];

    private static List<string> Mutar(Random azar, List<string> origen)
    {
        var resultado = origen.ToList();
        var cambios = azar.Next(0, 6);
        for (var i = 0; i < cambios; i++)
        {
            switch (azar.Next(3))
            {
                case 0 when resultado.Count > 0:
                    resultado.RemoveAt(azar.Next(resultado.Count));
                    break;
                case 1:
                    resultado.Insert(azar.Next(resultado.Count + 1), ((char)('a' + azar.Next(6))).ToString());
                    break;
                default:
                    if (resultado.Count > 0)
                    {
                        resultado[azar.Next(resultado.Count)] = ((char)('a' + azar.Next(6))).ToString();
                    }
                    break;
            }
        }
        return resultado;
    }

    private static int Lcs(List<string> a, List<string> b)
    {
        var t = new int[a.Count + 1, b.Count + 1];
        for (var i = 1; i <= a.Count; i++)
        {
            for (var j = 1; j <= b.Count; j++)
            {
                t[i, j] = a[i - 1] == b[j - 1] ? t[i - 1, j - 1] + 1 : Math.Max(t[i - 1, j], t[i, j - 1]);
            }
        }
        return t[a.Count, b.Count];
    }
}
