using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Panel of some <see cref="Tabs"/> (<c>tab-pane</c>, <c>role="tabpanel"</c>): its <see cref="Title"/> or
/// <see cref="TitleContent"/> is shown as a tab in the <see cref="Tabs"/> list.
/// </summary>
/// <remarks>
/// <para>It must be inside a <see cref="Tabs"/>. The order of the tabs is that of the panels.</para>
/// <para><see cref="Ph4ComponentBase.Id"/> is the panel's <c>id</c> (if not set, one is generated); the tab has
/// <c>{id}-tab</c>. <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the panel. The panel is focusable
/// (<c>tabindex="0"</c>), as the ARIA pattern recommends when its content has no focusable elements; it can be
/// changed with <c>tabindex</c>.</para>
/// </remarks>
public partial class TabPanel
{
    private string? _generatedId;
    private bool _visited;

    [CascadingParameter] private Tabs? Parent { get; set; }

    /// <summary>Content of the panel.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Identifier for <see cref="Tabs.ActiveTab"/>; if not set, the panel's <c>id</c> is used.</summary>
    [Parameter] public string? Name { get; set; }

    /// <summary>Tab text. <see cref="TitleContent"/> takes priority.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Tab content (text with icons, badges…); replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Disabled tab: it cannot be activated or receive focus.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Replaces <see cref="Tabs.Lazy"/> for this panel.</summary>
    [Parameter] public bool? Lazy { get; set; }

    /// <summary>Replaces <see cref="Tabs.KeepAlive"/> for this panel.</summary>
    [Parameter] public bool? KeepAlive { get; set; }

    /// <summary>Whether it is the active panel.</summary>
    public bool IsActive => Parent?.IsActive(this) == true;

    internal ElementReference TabElement { get; set; }

    internal string PanelId => Id ?? (_generatedId ??= ElementIds.Next("tab"));

    internal string TabId => $"{PanelId}-tab";

    internal string Key => Name ?? PanelId;

    internal RenderFragment RenderTitle => builder =>
    {
        if (TitleContent is not null)
        {
            builder.AddContent(0, TitleContent);
        }
        else
        {
            builder.AddContent(1, Title);
        }
    };

    private bool ShouldRenderContent
    {
        get
        {
            // Evaluated when rendering: the panel becomes "visited" as soon as it is rendered as active.
            if (IsActive)
            {
                _visited = true;
                return true;
            }

            if (!(KeepAlive ?? Parent!.KeepAlive))
            {
                return false;
            }

            return !(Lazy ?? Parent!.Lazy) || _visited;
        }
    }

    private string? PaneClasses => CombineClass(new CssBuilder(StyleProvider.TabPane())
        .AddClass("fade", Parent!.Fade)
        .AddClass("show active", IsActive));

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(TabPanel)} must be inside a {nameof(Tabs)}.");
        }

        Parent.Register(this);
    }

    internal void Refresh() => StateHasChanged();

    /// <inheritdoc />
    public void Dispose() => Parent?.Unregister(this);
}
