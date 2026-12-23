using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

public class StyleBuilderTests
{
    [Fact]
    public void Build_WithoutDeclarations_ReturnsNull()
    {
        Assert.Null(new StyleBuilder().Build());
        Assert.Null(new StyleBuilder(" ; ").AddStyle("width", null).AddStyle("height", " ").Build());
    }

    [Fact]
    public void AddStyle_WithConditions_AddsOnlyMatching()
    {
        var estilo = new StyleBuilder()
            .AddStyle("width", "10px")
            .AddStyle("height", "5px", when: false)
            .AddStyle("color", () => "red", when: true)
            .Build();

        Assert.Equal("width: 10px; color: red", estilo);
    }

    [Fact]
    public void AddStyle_RepeatedProperty_LastWinsAndKeepsPosition()
    {
        var estilo = new StyleBuilder("width: 10px; color: red")
            .AddStyle("WIDTH:20px;display:block;; sin-valor")
            .Build();

        Assert.Equal("WIDTH: 20px; color: red; display: block", estilo);
    }

    [Fact]
    public void AddStyle_ValueWithColon_KeepsWholeValue()
    {
        var estilo = new StyleBuilder("background-image: url(http://x/y.png)").Build();

        Assert.Equal("background-image: url(http://x/y.png)", estilo);
    }

    [Fact]
    public void AddStyle_EmptyProperty_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new StyleBuilder().AddStyle(" ", "1px"));
    }
}
