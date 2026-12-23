using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the code editor (#68): IStyleProvider.CodeEditor* in both providers (identical: the CSS ships in the package
// Phydelta.Ph4Blazor.Integrations.CodeEditor).
public class Bootstrap5StyleProviderCodeEditorTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void CodeEditor_ByDefault_FormControlPlusP4bCodeEditor()
    {
        Assert.Equal("form-control p4b-code-editor", _bootstrap.CodeEditor());
        Assert.Equal("form-control p4b-code-editor", _phoenix.CodeEditor());
    }

    [Fact]
    public void CodeEditor_ReadOnly_AddsP4bCodeEditorReadonly()
    {
        Assert.Equal("form-control p4b-code-editor p4b-code-editor-readonly", _bootstrap.CodeEditor(readOnly: true));
    }

    [Fact]
    public void CodeEditorFallback_MonospacedTextarea()
    {
        Assert.Equal("form-control font-monospace p4b-code-editor-fallback", _bootstrap.CodeEditorFallback());
        Assert.Equal(_bootstrap.CodeEditorFallback(), _phoenix.CodeEditorFallback());
    }
}
