using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of Timeline, TreeView, StatCard, EmptyState, SectionTitle, CountUp and TypedText (#32). Kept apart from
// Bootstrap5StyleProviderTests so they are not mixed with those of the other components.
public class Bootstrap5StyleProviderVisualizationTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void Timeline_Bootstrap_OwnClassesAndUtilities()
    {
        Assert.Equal("p4b-timeline", _bootstrap.Timeline());
        Assert.Equal("p4b-timeline-item", _bootstrap.TimelineItem());
        Assert.Equal("row g-3", _bootstrap.TimelineItemRow());
        Assert.Equal("col-auto", _bootstrap.TimelineMarkerColumn());
        Assert.Equal("p4b-timeline-marker position-relative", _bootstrap.TimelineMarker());
        Assert.Equal("p4b-timeline-icon", _bootstrap.TimelineIcon());
        Assert.Equal("fs-9", _bootstrap.TimelineIconContent());
        Assert.Equal("fs-9 text-danger", _bootstrap.TimelineIconContent(Color.Danger));
        Assert.Equal("p4b-timeline-bar", _bootstrap.TimelineBar());
        Assert.Equal("col", _bootstrap.TimelineBodyColumn());
        Assert.Equal("d-flex justify-content-between", _bootstrap.TimelineHeader());
        Assert.Equal("d-flex mb-2", _bootstrap.TimelineTitleGroup());
        Assert.Equal("lh-sm mb-0 me-2 text-body-secondary p4b-timeline-title", _bootstrap.TimelineTitle());
        Assert.Equal("text-body-quaternary fs-9 mb-0 text-nowrap p4b-timeline-time", _bootstrap.TimelineTime());
        Assert.Equal("me-1", _bootstrap.TimelineTimeIcon());
        Assert.Equal("h6 fs-10 fw-normal mb-3", _bootstrap.TimelineByline());
        Assert.Equal("fs-9 text-body-secondary mb-5 p4b-timeline-content", _bootstrap.TimelineContent());
    }

    [Fact]
    public void Timeline_Phoenix_TimelinePugClasses()
    {
        Assert.Equal("timeline-basic p4b-timeline", _phoenix.Timeline());
        Assert.Equal("timeline-item", _phoenix.TimelineItem());
        Assert.Equal("timeline-item-bar position-relative", _phoenix.TimelineMarker());
        Assert.Equal("icon-item icon-item-md border border-translucent", _phoenix.TimelineIcon());
        Assert.Equal("timeline-bar border-end border-dashed", _phoenix.TimelineBar());
        Assert.Equal("lh-sm mb-0 me-2 text-body-secondary timeline-item-title", _phoenix.TimelineTitle());
        Assert.Equal("text-body-quaternary fs-9 mb-0 text-nowrap timeline-time", _phoenix.TimelineTime());
        Assert.Equal("fs-9 text-body-secondary w-sm-60 mb-5 p4b-timeline-content", _phoenix.TimelineContent());
        Assert.Equal(_bootstrap.TimelineByline(), _phoenix.TimelineByline());
    }

    [Theory]
    [InlineData(false, false, false, "p4b-treeview-row")]
    [InlineData(true, false, false, "p4b-treeview-row p4b-treeview-toggle")]
    [InlineData(true, true, false, "p4b-treeview-row p4b-treeview-toggle p4b-treeview-expanded")]
    [InlineData(false, true, true, "p4b-treeview-row p4b-treeview-selected")]
    [InlineData(true, true, true, "p4b-treeview-row p4b-treeview-toggle p4b-treeview-expanded p4b-treeview-selected")]
    public void TreeViewRow_ByState_ReturnsClasses(bool desplegable, bool desplegado, bool elegido, string esperado)
    {
        Assert.Equal(esperado, _bootstrap.TreeViewRow(desplegable, desplegado, elegido));
        Assert.Equal(desplegable ? esperado : $"treeview-item {esperado}", _phoenix.TreeViewRow(desplegable, desplegado, elegido));
    }

    [Fact]
    public void TreeView_BootstrapAndPhoenixClasses()
    {
        Assert.Equal("p4b-treeview", _bootstrap.TreeView());
        Assert.Equal("p4b-treeview-group", _bootstrap.TreeViewGroup());
        Assert.Equal("p4b-treeview-item", _bootstrap.TreeViewItem());
        Assert.Equal("p4b-treeview-summary", _bootstrap.TreeViewSummary());
        Assert.Equal("p4b-treeview-text", _bootstrap.TreeViewText());
        Assert.Equal("p4b-treeview-icon", _bootstrap.TreeViewIcon());
        Assert.Equal("form-check-input p4b-treeview-check", _bootstrap.TreeViewCheckbox());
        Assert.Equal("p4b-treeview-badge", _bootstrap.TreeViewBadge());
        Assert.Equal("p4b-treeview-dot bg-danger", _bootstrap.TreeViewDot(Color.Danger));

        Assert.Equal("treeview p4b-treeview", _phoenix.TreeView());
        Assert.Equal("treeview-list treeview-border p4b-treeview-group", _phoenix.TreeViewGroup());
        Assert.Equal("treeview-list-item p4b-treeview-item", _phoenix.TreeViewItem());
        Assert.Equal("treeview-text text-nowrap", _phoenix.TreeViewText());
        Assert.Equal("treeview-icon", _phoenix.TreeViewIcon());
        Assert.Equal("treeview-badge", _phoenix.TreeViewBadge());
        Assert.Equal("treeview-dot bg-success", _phoenix.TreeViewDot(Color.Success));
        Assert.Equal(_bootstrap.TreeViewSummary(), _phoenix.TreeViewSummary());
        Assert.Equal(_bootstrap.TreeViewCheckbox(), _phoenix.TreeViewCheckbox());
    }

    [Theory]
    [InlineData(StatCardLayout.Card, "card h-100", "me-2", "h5 mb-1", "h4 mb-0", "h6 text-body-tertiary mb-0")]
    [InlineData(StatCardLayout.Inline, "d-flex align-items-center", "flex-shrink-0 me-3", "text-body-secondary fs-9 mb-0", "h4 mb-0", "text-body-tertiary fs-10 mb-0")]
    [InlineData(StatCardLayout.Centered, "text-center", "d-inline-block fs-5 lh-1", "fs-9 mb-0", "h1 fs-5 pt-3", "text-body-tertiary fs-10 mb-0")]
    public void StatCard_ByLayout_ReturnsClasses(StatCardLayout disposicion, string raiz, string icono, string titulo, string valor, string subtitulo)
    {
        Assert.Equal(raiz, _bootstrap.StatCard(disposicion));
        Assert.Equal(icono, _bootstrap.StatCardIcon(disposicion));
        Assert.Equal($"{icono} text-info", _bootstrap.StatCardIcon(disposicion, Color.Info));
        Assert.Equal(titulo, _bootstrap.StatCardTitle(disposicion));
        Assert.Equal(valor, _bootstrap.StatCardValue(disposicion));
        Assert.Equal(subtitulo, _bootstrap.StatCardSubtitle(disposicion));
        Assert.Equal(_bootstrap.StatCard(disposicion), _phoenix.StatCard(disposicion));
    }

    [Fact]
    public void StatCard_BodyHeaderAndTrend()
    {
        Assert.Equal("card-body", _bootstrap.StatCardBody());
        Assert.Equal("d-flex justify-content-between", _bootstrap.StatCardHeader());
        Assert.Equal("badge p4b-badge-soft p4b-badge-soft-warning rounded-pill fs-10 ms-2", _bootstrap.StatCardTrend(Color.Warning));
    }

    [Fact]
    public void StatCard_UnknownLayout_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _bootstrap.StatCard((StatCardLayout)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _bootstrap.StatCardIcon((StatCardLayout)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => _bootstrap.StatCardTitle((StatCardLayout)99));
    }

    [Fact]
    public void EmptyStateAndSectionTitle_Classes()
    {
        Assert.Equal("text-center py-5", _bootstrap.EmptyState());
        Assert.Equal("d-inline-block mb-3 fs-1 lh-1 text-body-quaternary", _bootstrap.EmptyStateIcon());
        Assert.Equal("img-fluid mb-4 p4b-empty-state-image", _bootstrap.EmptyStateImage());
        Assert.Equal("img-fluid mb-4 p4b-empty-state-image d-dark-none", _bootstrap.EmptyStateImage(dark: false));
        Assert.Equal("img-fluid mb-4 p4b-empty-state-image d-light-none", _bootstrap.EmptyStateImage(dark: true));
        Assert.Equal("h4 mb-2", _bootstrap.EmptyStateTitle());
        Assert.Equal("text-body-tertiary mb-0 mx-auto p4b-empty-state-text", _bootstrap.EmptyStateDescription());
        Assert.Equal("d-flex flex-wrap justify-content-center gap-2 mt-4", _bootstrap.EmptyStateActions());

        Assert.Equal("d-flex", _bootstrap.SectionTitle());
        Assert.Equal("me-2", _bootstrap.SectionTitleIcon());
        Assert.Equal("me-2 ms-n1", _phoenix.SectionTitleIcon());
        Assert.Equal("col", _bootstrap.SectionTitleBody());
        Assert.Equal("mb-0 text-info position-relative fw-bold", _bootstrap.SectionTitleHeading(Color.Info));
        Assert.Equal("bg-body pe-2", _bootstrap.SectionTitleText());
        Assert.Equal("border border-info position-absolute top-50 translate-middle-y w-100 start-0 z-n1", _bootstrap.SectionTitleLine(Color.Info));
        Assert.Equal("mb-0", _bootstrap.SectionTitleSubtitle());
    }

    [Fact]
    public void Effects_Classes()
    {
        Assert.Equal("p4b-count-up", _bootstrap.CountUp());
        Assert.Equal("p4b-typed-text", _bootstrap.TypedText());
        Assert.Equal("p4b-typed-cursor", _bootstrap.TypedTextCursor());
        Assert.Equal(_bootstrap.CountUp(), _phoenix.CountUp());
    }
}
