using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

public class StyleTokensTests
{
    [Fact]
    public void ToCssName_AllValues_ReturnsNameWithoutThrowing()
    {
        foreach (var color in Enum.GetValues<Color>())
        {
            Assert.False(string.IsNullOrWhiteSpace(color.ToCssName()));
        }

        foreach (var posicion in Enum.GetValues<Placement>())
        {
            Assert.False(string.IsNullOrWhiteSpace(posicion.ToCssName()));
        }

        Assert.Null(Size.Medium.ToCssName());
        Assert.Equal("sm", Size.Small.ToCssName());
        Assert.Equal("lg", Size.Large.ToCssName());
    }

    [Theory]
    [InlineData(Breakpoint.ExtraSmall, "")]
    [InlineData(Breakpoint.Small, "-sm")]
    [InlineData(Breakpoint.Medium, "-md")]
    [InlineData(Breakpoint.Large, "-lg")]
    [InlineData(Breakpoint.ExtraLarge, "-xl")]
    [InlineData(Breakpoint.ExtraLarge2, "-xxl")]
    public void ToInfix_ByBreakpoint_ReturnsInfix(Breakpoint punto, string esperado)
    {
        Assert.Equal(esperado, punto.ToInfix());
    }

    [Fact]
    public void IsThemeColor_ThemeAndBodyColors_DistinguishesThem()
    {
        Assert.True(Color.Primary.IsThemeColor());
        Assert.True(Color.Dark.IsThemeColor());
        Assert.False(Color.Body.IsThemeColor());
        Assert.False(Color.White.IsThemeColor());
    }

    [Fact]
    public void ToCssName_ValueOutOfRange_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((Color)99).ToCssName());
        Assert.Throws<ArgumentOutOfRangeException>(() => ((Size)99).ToCssName());
        Assert.Throws<ArgumentOutOfRangeException>(() => ((Breakpoint)99).ToCssName());
        Assert.Throws<ArgumentOutOfRangeException>(() => ((Placement)99).ToCssName());
    }
}
