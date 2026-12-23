using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of TableOfContents (#106).
public class Bootstrap5StyleProviderTableOfContentsTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();

    [Fact]
    public void TableOfContents_ByVariant_ReturnsClasses()
    {
        Assert.Equal("p4b-toc", _proveedor.TableOfContents());
        Assert.Equal("p4b-toc p4b-toc-sticky", _proveedor.TableOfContents(sticky: true));
        Assert.Equal("p4b-toc-title", _proveedor.TableOfContentsTitle());
    }

    [Theory]
    [InlineData(0, "p4b-toc-list")]
    [InlineData(1, "p4b-toc-list p4b-toc-sublist")]
    [InlineData(3, "p4b-toc-list p4b-toc-sublist")]
    public void TableOfContentsList_ByDepth_ReturnsClasses(int profundidad, string esperado)
    {
        Assert.Equal(esperado, _proveedor.TableOfContentsList(profundidad));
    }

    [Fact]
    public void TableOfContentsItemAndLink_ByState_ReturnClasses()
    {
        Assert.Equal("p4b-toc-item", _proveedor.TableOfContentsItem());
        Assert.Equal("p4b-toc-link", _proveedor.TableOfContentsLink());
        Assert.Equal("p4b-toc-link active", _proveedor.TableOfContentsLink(active: true));
    }
}
