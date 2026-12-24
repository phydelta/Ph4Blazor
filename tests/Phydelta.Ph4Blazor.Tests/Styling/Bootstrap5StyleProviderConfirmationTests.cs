using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the confirmation dialog (#72).
public class Bootstrap5StyleProviderConfirmationTests
{
    [Fact]
    public void ConfirmField_ByDefault_SeparatesFieldFromMessage()
    {
        Assert.Equal("mt-3", new Bootstrap5StyleProvider().ConfirmField());
    }
}
