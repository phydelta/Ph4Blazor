using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of SortableList and SortableHandle (#33). Kept apart from Bootstrap5StyleProviderTests so they are not mixed with those of
// the other components.
public class Bootstrap5StyleProviderSortableTests
{
    private readonly Bootstrap5StyleProvider _proveedor = new();

    [Theory]
    [InlineData(Orientation.Vertical, false, "p4b-sortable p4b-sortable-vertical")]
    [InlineData(Orientation.Horizontal, false, "p4b-sortable p4b-sortable-horizontal")]
    [InlineData(Orientation.Vertical, true, "p4b-sortable p4b-sortable-vertical p4b-sortable-empty")]
    public void SortableList_ByOrientationAndEmpty_ReturnsClasses(Orientation orientacion, bool vacia, string esperado)
    {
        Assert.Equal(esperado, _proveedor.SortableList(orientacion, vacia));
    }

    [Theory]
    [InlineData(SortableItemState.Normal, false, "p4b-sortable-item")]
    [InlineData(SortableItemState.Normal, true, "p4b-sortable-item p4b-sortable-item-draggable")]
    [InlineData(SortableItemState.Ghost, true, "p4b-sortable-item p4b-sortable-item-draggable p4b-sortable-ghost")]
    [InlineData(SortableItemState.Grabbed, false, "p4b-sortable-item p4b-sortable-grabbed")]
    [InlineData(SortableItemState.Hidden, true, "p4b-sortable-item p4b-sortable-item-draggable p4b-sortable-hidden")]
    public void SortableItem_ByState_ReturnsClasses(SortableItemState estado, bool arrastrable, string esperado)
    {
        Assert.Equal(esperado, _proveedor.SortableItem(estado, arrastrable));
    }

    [Fact]
    public void SortableHandleMirrorAndDragging_ReturnClasses()
    {
        Assert.Equal("p4b-sortable-handle text-body-tertiary", _proveedor.SortableHandle());
        Assert.Equal("p4b-sortable-handle p4b-sortable-handle-static text-body-tertiary", _proveedor.SortableHandle(interactive: false));
        Assert.Equal("p4b-sortable-mirror", _proveedor.SortableMirror());
        Assert.Equal("p4b-sortable-dragging", _proveedor.SortableDragging());
    }

    [Fact]
    public void Phoenix_Handle_UsesPhoenixGrayAndSameForRest()
    {
        var phoenix = new PhoenixStyleProvider();

        Assert.Equal("p4b-sortable-handle text-body-quaternary", phoenix.SortableHandle());
        Assert.Equal("p4b-sortable-handle p4b-sortable-handle-static text-body-quaternary", phoenix.SortableHandle(interactive: false));
        Assert.Equal(_proveedor.SortableList(Orientation.Horizontal, true), phoenix.SortableList(Orientation.Horizontal, true));
        Assert.Equal(_proveedor.SortableItem(SortableItemState.Ghost, true), phoenix.SortableItem(SortableItemState.Ghost, true));
        Assert.Equal(_proveedor.SortableMirror(), phoenix.SortableMirror());
        Assert.Equal(_proveedor.SortableDragging(), phoenix.SortableDragging());
    }
}
