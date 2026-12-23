using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of DiffView and MergeView (#69). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of the other
// components.
public class Bootstrap5StyleProviderDiffsTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();

    [Theory]
    [InlineData(DiffViewMode.SideBySide, true, "p4b-diff p4b-diff-split")]
    [InlineData(DiffViewMode.Unified, true, "p4b-diff p4b-diff-unified")]
    [InlineData(DiffViewMode.SideBySide, false, "p4b-diff p4b-diff-split p4b-diff-no-numbers")]
    public void DiffView_ByViewAndNumbers_ReturnsClasses(DiffViewMode vista, bool numeros, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DiffView(vista, numeros));
    }

    [Theory]
    [InlineData(DiffCellKind.Unchanged, "p4b-diff-code")]
    [InlineData(DiffCellKind.Deleted, "p4b-diff-code p4b-diff-code-deleted")]
    [InlineData(DiffCellKind.Inserted, "p4b-diff-code p4b-diff-code-inserted")]
    [InlineData(DiffCellKind.Empty, "p4b-diff-code p4b-diff-code-empty")]
    [InlineData(DiffCellKind.Conflict, "p4b-diff-code p4b-diff-code-conflict")]
    [InlineData(DiffCellKind.Discarded, "p4b-diff-code p4b-diff-code-discarded")]
    public void DiffCode_ByState_ReturnsClasses(DiffCellKind estado, string esperado)
    {
        Assert.Equal(esperado, _proveedor.DiffCode(estado));
        Assert.Equal(esperado.Replace("code", "num", StringComparison.Ordinal), _proveedor.DiffLineNumber(estado));
        Assert.Equal(esperado.Replace("code", "marker", StringComparison.Ordinal), _proveedor.DiffMarker(estado));
    }

    [Fact]
    public void DiffCode_StateOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _proveedor.DiffCode((DiffCellKind)99));
    }

    [Fact]
    public void Differences_RestOfClasses_AreExpected()
    {
        Assert.Equal("p4b-diff p4b-merge", _proveedor.MergeView());
        Assert.Equal("p4b-diff p4b-merge p4b-diff-no-numbers", _proveedor.MergeView(lineNumbers: false));
        Assert.Equal("p4b-diff-toolbar", _proveedor.DiffToolbar());
        Assert.Equal("p4b-diff-stats", _proveedor.DiffStats());
        Assert.Equal("p4b-diff-stat p4b-diff-stat-inserted", _proveedor.DiffStat(inserted: true));
        Assert.Equal("p4b-diff-stat p4b-diff-stat-deleted", _proveedor.DiffStat(inserted: false));
        Assert.Equal("p4b-diff-header", _proveedor.DiffHeader());
        Assert.Equal("p4b-diff-header-cell", _proveedor.DiffHeaderCell());
        Assert.Equal("p4b-diff-header-title fw-semibold", _proveedor.DiffHeaderTitle());
        Assert.Equal("p4b-diff-header-meta small text-body-secondary", _proveedor.DiffHeaderMeta());
        Assert.Equal("p4b-diff-body", _proveedor.DiffBody());
        Assert.Equal("p4b-diff-body p4b-diff-body-scroll", _proveedor.DiffBody(scrollable: true));
        Assert.Equal("p4b-diff-row", _proveedor.DiffRow());
        Assert.Equal("p4b-diff-word p4b-diff-word-inserted", _proveedor.DiffWord(inserted: true));
        Assert.Equal("p4b-diff-word p4b-diff-word-deleted", _proveedor.DiffWord(inserted: false));
        Assert.Equal("p4b-diff-gap", _proveedor.DiffGap());
        Assert.Equal("p4b-diff-gap-toggle", _proveedor.DiffGapToggle());
        Assert.Equal("p4b-diff-empty text-body-secondary", _proveedor.DiffEmpty());
        Assert.Equal("p4b-merge-toolbar", _proveedor.MergeToolbar(resolved: false));
        Assert.Equal("p4b-merge-toolbar p4b-merge-toolbar-resolved", _proveedor.MergeToolbar(resolved: true));
        Assert.Equal("p4b-merge-toolbar-label", _proveedor.MergeToolbarLabel());
        Assert.Equal("p4b-merge-status", _proveedor.MergeStatus(resolved: false));
        Assert.Equal("p4b-merge-status text-success", _proveedor.MergeStatus(resolved: true));
        Assert.Equal("p4b-merge-result", _proveedor.MergeResult());
        Assert.Equal("p4b-merge-result-title fw-semibold", _proveedor.MergeResultTitle());
        Assert.Equal("p4b-merge-result-code", _proveedor.MergeResultCode());
    }

    [Fact]
    public void PhoenixStyleProvider_Differences_PhoenixScaleInHeaderAndEmptyMessage()
    {
        IStyleProvider phoenix = new PhoenixStyleProvider();

        Assert.Equal("p4b-diff-header-meta fs-9 text-body-tertiary", phoenix.DiffHeaderMeta());
        Assert.Equal("p4b-diff-empty text-body-tertiary", phoenix.DiffEmpty());
        Assert.Equal(_proveedor.DiffView(DiffViewMode.Unified, false), phoenix.DiffView(DiffViewMode.Unified, false));
        Assert.Equal(_proveedor.DiffCode(DiffCellKind.Conflict), phoenix.DiffCode(DiffCellKind.Conflict));
        Assert.Equal(_proveedor.MergeToolbar(true), phoenix.MergeToolbar(true));
    }

    [Fact]
    public void Differences_MethodsWithoutParameters_ReturnClassesWithoutRepeating()
    {
        var metodos = typeof(IStyleProvider).GetMethods()
            .Where(m => m.GetParameters().Length == 0 && (m.Name.StartsWith("Diff", StringComparison.Ordinal) || m.Name.StartsWith("Merge", StringComparison.Ordinal)))
            .ToArray();

        Assert.True(metodos.Length >= 14, $"Solo {metodos.Length} métodos.");
        Assert.All(metodos, m =>
        {
            var clases = ((string)m.Invoke(_proveedor, null)!).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Assert.NotEmpty(clases);
            Assert.Equal(clases.Length, clases.Distinct(StringComparer.Ordinal).Count());
        });
    }
}
