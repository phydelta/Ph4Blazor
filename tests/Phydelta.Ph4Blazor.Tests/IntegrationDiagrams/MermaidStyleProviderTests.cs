using Phydelta.Ph4Blazor.Integrations.Diagrams;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.IntegrationDiagrams;

// Classes of MermaidDiagram (#126): IMermaidStyleProvider (extension of IStyleProvider in the package) with its values
// by default for any provider and what a theme that implements it changes.
public class MermaidStyleProviderTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();

    [Fact]
    public void Values_By_Default_With_Any_Provider()
    {
        Assert.Equal("p4b-mermaid", _bootstrap.MermaidDiagram());
        Assert.Equal("p4b-mermaid p4b-mermaid-static", _bootstrap.MermaidDiagram(interactive: false));
        Assert.Equal("p4b-mermaid-canvas", _bootstrap.MermaidDiagramCanvas());
        Assert.Equal("p4b-mermaid-canvas p4b-mermaid-placeholder bg-body-tertiary rounded", _bootstrap.MermaidDiagramCanvas(placeholder: true));
        Assert.Equal("p4b-mermaid-source bg-body-tertiary border rounded p-3 small mb-0", _bootstrap.MermaidDiagramSource());
        Assert.Equal("p4b-mermaid-toolbar d-flex flex-wrap justify-content-end gap-1 mb-2", _bootstrap.MermaidDiagramToolbar());
    }

    [Fact]
    public void Error_And_Button_Are_Built_With_The_Alert_And_Button_Of_The_Theme()
    {
        var propio = new TemaConVariantesPropias();
        foreach (IStyleProvider proveedor in new IStyleProvider[] { _bootstrap, propio })
        {
            Assert.Equal(proveedor.Alert(AlertVariant.Subtle, Color.Danger) + " p4b-mermaid-error small py-2 mt-2 mb-0", proveedor.MermaidDiagramError());
            Assert.Equal(proveedor.Button(ButtonVariant.Neutral, Color.Secondary, Size.Small) + " p4b-mermaid-button", proveedor.MermaidDiagramButton());
        }
    }

    [Fact]
    public void A_Theme_That_Implements_The_Interface_Changes_Only_What_It_Defines()
    {
        IStyleProvider tema = new TemaConDiagramas();

        Assert.Equal("mi-lienzo", tema.MermaidDiagramCanvas());
        Assert.Equal("mi-lienzo vacio", tema.MermaidDiagramCanvas(placeholder: true));
        Assert.Equal("p4b-mermaid", tema.MermaidDiagram());
        Assert.Equal(_bootstrap.MermaidDiagramButton(), tema.MermaidDiagramButton());
    }

    [Fact]
    public void Extensions_Reject_A_Null_Provider() =>
        Assert.Throws<ArgumentNullException>(() => MermaidStyleProviderExtensions.MermaidDiagram(null!));

    private sealed class TemaConVariantesPropias : Bootstrap5StyleProvider
    {
        protected override string ButtonNeutralVariant(Color color) => $"btn-custom-{color.ToCssName()}";

        protected override string AlertVariantClass(AlertVariant variant, Color color) => $"alert-custom-{color.ToCssName()}";
    }

    private sealed class TemaConDiagramas : Bootstrap5StyleProvider, IMermaidStyleProvider
    {
        public string MermaidDiagramCanvas(bool placeholder = false) => placeholder ? "mi-lienzo vacio" : "mi-lienzo";
    }
}
