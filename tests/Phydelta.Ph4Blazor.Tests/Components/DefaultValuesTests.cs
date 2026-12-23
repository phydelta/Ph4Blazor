namespace Phydelta.Ph4Blazor.Tests.Components;

// #131: default values that 2.0 keeps when the type changes (unified enums, TimeSpan, Breakpoint?). The
// test components set their own values, so here the component's own defaults are checked.
public class DefaultValuesTests
{
#pragma warning disable BL0005 // Only the initial values are read.
    [Fact]
    public void Times_Default_Are1xValues()
    {
        Assert.Equal(TimeSpan.FromSeconds(5), new Toast().Delay);
        Assert.Equal(TimeSpan.FromSeconds(5), new ToastOptions().Delay);
        Assert.True(new Toast().AutoHide);
        Assert.Equal(TimeSpan.FromSeconds(5), new Carousel().Interval);
        Assert.Null(new CarouselItem().Interval);
        Assert.Equal(TimeSpan.Zero, new Tooltip().Delay);
        Assert.Null(new Tooltip().HideDelay);
        Assert.Equal(TimeSpan.FromMilliseconds(400), new LinkPreview().OpenDelay);
        Assert.Equal(TimeSpan.FromMilliseconds(200), new LinkPreview().CloseDelay);
        Assert.Equal(TimeSpan.FromMilliseconds(100), new SortableList<string>().TouchDelay);
    }

    [Fact]
    public void EnumsAndBreakpoints_Default_Are1xValues()
    {
        Assert.Equal(Orientation.Vertical, new SortableList<string>().Orientation);
        Assert.Equal(Orientation.Horizontal, new SplitPane().Orientation);
        Assert.Null(new SplitPane().StackBelow);
        Assert.Null(new Offcanvas().Responsive);
        Assert.Null(new Table().Responsive);
        Assert.Equal(Breakpoint.ExtraSmall, new DataTable<string>().Responsive);
        Assert.Equal(Alignment.Start, new Pagination().Alignment);
    }
#pragma warning restore BL0005
}
