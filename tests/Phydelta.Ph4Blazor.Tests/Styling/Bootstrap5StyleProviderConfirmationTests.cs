using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the confirmation dialog (#72).
public class Bootstrap5StyleProviderConfirmationTests
{
    [Fact]
    public void ConfirmField_InBothThemes_SeparatesFieldFromMessage()
    {
        Assert.Equal("mt-3", new Bootstrap5StyleProvider().ConfirmField());
        Assert.Equal("mt-3", new PhoenixStyleProvider().ConfirmField());
    }
}
