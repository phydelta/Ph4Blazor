namespace Phydelta.Ph4Blazor.Tests.Components;

// Size calculation of SplitPane (#70), without rendering.
public class SplitPaneLayoutTests
{
    private static SplitPaneLayout.Spec Panel(string? size = null, string? min = null, string? max = null, bool collapsed = false) =>
        new(SplitSize.Parse(size, "Size"), SplitSize.Parse(min, "MinSize"), SplitSize.Parse(max, "MaxSize"), collapsed);

    [Theory]
    [InlineData("240px", 240, true)]
    [InlineData("30%", 30, false)]
    [InlineData("30", 30, false)]
    [InlineData(" 12.5 % ", 12.5, false)]
    [InlineData("150%", 100, false)]
    public void Parse_ValidSizes_ReadsValueAndUnit(string texto, double valor, bool pixeles)
    {
        Assert.Equal(new SplitSize(valor, pixeles), SplitSize.Parse(texto, "Size"));
    }

    [Theory]
    [InlineData("-10px")]
    [InlineData("10em")]
    [InlineData("abc")]
    public void Parse_InvalidSizes_ThrowsFormatException(string texto)
    {
        Assert.Throws<FormatException>(() => SplitSize.Parse(texto, "Size"));
    }

    [Fact]
    public void Constructor_WithoutSizes_SplitsEqually()
    {
        var layout = new SplitPaneLayout([Panel(), Panel(), Panel(), Panel()]);

        Assert.All(layout.Sizes, t => Assert.Equal(25, t, 3));
    }

    [Fact]
    public void Constructor_InPixelsWithoutKnownSpace_TreatedAsNoSize()
    {
        var layout = new SplitPaneLayout([Panel("300px"), Panel()]);

        Assert.Equal(new double[] { 50, 50 }, layout.Sizes);
    }

    [Fact]
    public void Constructor_SizesNotSummingTo100_AreAdjusted()
    {
        var layout = new SplitPaneLayout([Panel("30%"), Panel("30%")]);

        Assert.Equal(100, layout.Sizes.Sum(), 3);
        Assert.Equal(new double[] { 50, 50 }, layout.Sizes);
    }

    [Fact]
    public void Constructor_AllCollapsed_LeavesLastExpanded()
    {
        var layout = new SplitPaneLayout([Panel(collapsed: true), Panel(collapsed: true)]);

        Assert.True(layout.IsCollapsed(0));
        Assert.False(layout.IsCollapsed(1));
        Assert.Equal(new double[] { 0, 100 }, layout.Sizes);
    }

    [Fact]
    public void Move_WithinLimits_ChangesOnlyTwoNeighbours()
    {
        var layout = new SplitPaneLayout([Panel("20%"), Panel("30%"), Panel()]);

        Assert.True(layout.Move(1, 40));

        Assert.Equal(new double[] { 20, 40, 40 }, layout.Sizes);
    }

    [Fact]
    public void Move_WithNeighbourMax_RespectsResultingMinimum()
    {
        var layout = new SplitPaneLayout([Panel(), Panel(max: "60%")]);

        Assert.Equal((40, 100), layout.Limits(0));
        layout.Move(0, 10);

        Assert.Equal(new double[] { 40, 60 }, layout.Sizes);
    }

    [Fact]
    public void SetCollapsed_CollapsesAndExpands_RestoresSize()
    {
        var layout = new SplitPaneLayout([Panel("25%"), Panel(), Panel("25%")]);

        Assert.True(layout.SetCollapsed(1, true));
        Assert.Equal(new double[] { 25, 0, 75 }, layout.Sizes);

        Assert.True(layout.SetCollapsed(1, false));
        Assert.Equal(new double[] { 25, 50, 25 }, layout.Sizes);
        Assert.False(layout.SetCollapsed(1, false));
    }

    [Fact]
    public void SetCollapsed_LastExpanded_DoesNotCollapse()
    {
        var layout = new SplitPaneLayout([Panel(), Panel(collapsed: true)]);

        Assert.False(layout.SetCollapsed(0, true));
        Assert.False(layout.IsCollapsed(0));
    }

    [Fact]
    public void Resize_MinimumsInPixels_AreRecalculated()
    {
        var layout = new SplitPaneLayout([Panel(min: "400px"), Panel()], available: 2000);
        Assert.Equal(new double[] { 50, 50 }, layout.Sizes);

        layout.Resize(500);

        Assert.Equal(new double[] { 80, 20 }, layout.Sizes);
    }

    [Fact]
    public void SerializeAndRestore_RoundTrip_KeepsState()
    {
        var layout = new SplitPaneLayout([Panel("30%"), Panel(), Panel()]);
        layout.SetCollapsed(2, true);
        var estado = layout.Serialize();

        var otro = new SplitPaneLayout([Panel(), Panel(), Panel()]);

        Assert.True(otro.Restore(estado));
        Assert.Equal(layout.Sizes, otro.Sizes);
        Assert.True(otro.IsCollapsed(2));
        Assert.False(otro.Restore(null));
        Assert.False(otro.Restore("1,2|0"));
    }
}
