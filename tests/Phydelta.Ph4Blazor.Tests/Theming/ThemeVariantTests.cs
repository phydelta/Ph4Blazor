namespace Phydelta.Ph4Blazor.Tests.Theming;

public class ThemeVariantTests
{
    [Theory]
    [InlineData("default")]
    [InlineData("")]
    [InlineData("With Spaces")]
    [InlineData("UPPER")]
    [InlineData("-start")]
    [InlineData("end\n")]
    public void Constructor_InvalidName_Throws(string name)
    {
        Assert.Throws<ArgumentException>(() => new ThemeVariant(name, "Text"));
    }

    [Fact]
    public void Constructor_ValidName_KeepsValues()
    {
        var variant = new ThemeVariant("ocean-2", "Ocean", "css/ocean.css");

        Assert.Equal(("ocean-2", "Ocean", "css/ocean.css"), (variant.Name, variant.DisplayName, variant.Stylesheet));
    }
}
