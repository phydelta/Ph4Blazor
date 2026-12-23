using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Tabs with panels (replaces Bootstrap's <c>tab.js</c>): a <c>role="tablist"</c> list generated from the child
/// <see cref="TabPanel"/>s and their panels in <c>tab-content</c>. The active tab is bound with <c>@bind-ActiveTab</c>.
/// </summary>
/// <example>
/// <code>
/// &lt;Tabs @bind-ActiveTab="tab" Variant="NavVariant.Underline" AriaLabel="Account"&gt;
///   &lt;TabPanel Name="profile" Title="Profile"&gt;…&lt;/TabPanel&gt;
///   &lt;TabPanel Name="orders"&gt;
///     &lt;TitleContent&gt;Orders &lt;Badge&gt;3&lt;/Badge&gt;&lt;/TitleContent&gt;
///     &lt;ChildContent&gt;…&lt;/ChildContent&gt;
///   &lt;/TabPanel&gt;
/// &lt;/Tabs&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>ARIA tabs pattern: each tab is a <c>&lt;button role="tab"&gt;</c> with <c>aria-selected</c> and
/// <c>aria-controls</c>, and each panel a <c>role="tabpanel"</c> with <c>aria-labelledby</c>. Only the active tab is in
/// the tab order (<i>roving tabindex</i>); the arrows (left/right, or up/down if it is <see cref="Vertical"/>; in RTL
/// left and right are swapped), Home and End move focus and activate the tab (automatic activation), skipping the
/// disabled ones.</para>
/// <para>Render modes: switching tabs requires interactivity. In <b>Static SSR</b> the list and the initial panel
/// (<see cref="ActiveTab"/>) are rendered with the other tabs <b>disabled</b>, so that they do not look usable; if in
/// Static SSR the panel must be switched, use a <see cref="Nav"/> with links (<c>?tab=…</c> and
/// <c>[SupplyParameterFromQuery]</c>) and pass the value to <see cref="ActiveTab"/>. In the prerendering of an interactive
/// mode the markup is the interactive one (all tabs enabled), with no flicker on startup.</para>
/// <para>Panel content: by default all are rendered (as in Bootstrap) and hidden with CSS. With <see cref="Lazy"/> a
/// panel is not rendered until it is activated for the first time; with <see cref="KeepAlive"/> set to
/// <see langword="false"/> the content of the inactive panels is removed from the DOM (and its state is lost). Each
/// <see cref="TabPanel"/> can change it.</para>
/// <para>Limitation: Blazor cannot cancel the default action of a specific key, so the arrows, Home and End can also
/// scroll the page; focus returns to the tab and keeps it in view.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container; <see cref="NavClass"/> and
/// <see cref="ContentClass"/> go to the list and to the panels.</para>
/// </remarks>
public partial class Tabs
{
    private readonly List<TabPanel> _panels = [];
    private TabPanel? _active;
    private string? _activeKey;
    private bool _initialized;
    private string? _lastActiveTab;
    private TabPanel? _focusPending;

    [CascadingParameter] private ThemeSettings? ThemeSettings { get; set; }

    /// <summary>The <see cref="TabPanel"/>s.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// <see cref="TabPanel.Name"/> of the active tab. Without a value (or if it does not exist or is disabled), the first
    /// enabled one is activated.
    /// </summary>
    [Parameter] public string? ActiveTab { get; set; }

    /// <summary>Raised when the tab changes, with its <see cref="TabPanel.Name"/>.</summary>
    [Parameter] public EventCallback<string?> ActiveTabChanged { get; set; }

    /// <summary>List style (default <see cref="NavVariant.Tabs"/>).</summary>
    [Parameter] public NavVariant Variant { get; set; } = NavVariant.Tabs;

    /// <summary>List in a column, to one side of the panels (<c>aria-orientation="vertical"</c>).</summary>
    [Parameter] public bool Vertical { get; set; }

    /// <summary>Distribution of the width among the tabs (<c>nav-fill</c>, <c>nav-justified</c>).</summary>
    [Parameter] public NavFill Fill { get; set; }

    /// <summary>Fade when showing a panel (<c>fade</c>, default).</summary>
    [Parameter] public bool Fade { get; set; } = true;

    /// <summary>Does not render a panel's content until it is activated for the first time.</summary>
    [Parameter] public bool Lazy { get; set; }

    /// <summary>
    /// Keeps in the DOM the content of the panels already rendered when they stop being active (default). With
    /// <see langword="false"/> only the content of the active panel is in the DOM.
    /// </summary>
    [Parameter] public bool KeepAlive { get; set; } = true;

    /// <summary>Accessible name of the tab list (the <c>aria-label</c> of the <c>tablist</c>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Additional classes of the list (<c>nav</c>).</summary>
    [Parameter] public string? NavClass { get; set; }

    /// <summary>Additional classes of the panels container (<c>tab-content</c>), e.g. <c>mt-3</c>.</summary>
    [Parameter] public string? ContentClass { get; set; }

    /// <summary>The active tab.</summary>
    public TabPanel? Active => _active;

    private string NavClasses => new CssBuilder(StyleProvider.Nav(Variant, Vertical, Fill))
        .AddClass(StyleProvider.TabsVerticalNav(), Vertical)
        .AddClass(NavClass)
        .Build()!;

    private string ContentClasses => new CssBuilder(StyleProvider.TabContent()).AddClass(ContentClass).Build()!;

    /// <summary>Activates the tab with that <see cref="TabPanel.Name"/> and notifies with <see cref="ActiveTabChanged"/>.</summary>
    public Task SelectAsync(string name)
    {
        var panel = _panels.FirstOrDefault(p => p.Key == name);
        return panel is null ? Task.CompletedTask : SelectAsync(panel, focus: false);
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!_initialized || ActiveTab != _lastActiveTab)
        {
            _initialized = true;
            _lastActiveTab = ActiveTab;
            _activeKey = ActiveTab;
            ResolveActive();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_focusPending is { } panel)
        {
            _focusPending = null;
            await panel.TabElement.FocusAsync();
        }
    }

    internal bool IsActive(TabPanel panel) => panel == _active;

    internal void Register(TabPanel panel)
    {
        // Panels register when created, during the ChildContent render: the tab list is re-rendered
        // (also in Static SSR, which waits until no renders are pending).
        _panels.Add(panel);
        ResolveActive();
        StateHasChanged();
    }

    internal void Unregister(TabPanel panel)
    {
        if (_panels.Remove(panel))
        {
            ResolveActive();
            StateHasChanged();
        }
    }

    // Recalculates the active panel; returns whether it has changed.
    private bool ResolveActive()
    {
        var anterior = _active;
        _active = _panels.FirstOrDefault(p => p.Key == _activeKey && !p.Disabled)
            ?? _panels.FirstOrDefault(p => !p.Disabled);
        if (anterior == _active)
        {
            return false;
        }

        anterior?.Refresh();
        _active?.Refresh();
        return true;
    }

    private async Task SelectAsync(TabPanel panel, bool focus)
    {
        if (panel.Disabled)
        {
            return;
        }

        if (focus)
        {
            _focusPending = panel;
        }

        if (panel == _active)
        {
            StateHasChanged();
            return;
        }

        _activeKey = panel.Key;
        ResolveActive();
        StateHasChanged();
        await ActiveTabChanged.InvokeAsync(panel.Key);
    }

    private Task OnKeyDownAsync(KeyboardEventArgs e, TabPanel actual)
    {
        var habilitados = _panels.Where(p => !p.Disabled).ToList();
        var indice = habilitados.IndexOf(actual);
        if (indice < 0)
        {
            return Task.CompletedTask;
        }

        var rtl = ThemeSettings?.IsRtl == true;
        int? destino = e.Key switch
        {
            "ArrowRight" when !Vertical => rtl ? indice - 1 : indice + 1,
            "ArrowLeft" when !Vertical => rtl ? indice + 1 : indice - 1,
            "ArrowDown" when Vertical => indice + 1,
            "ArrowUp" when Vertical => indice - 1,
            "Home" => 0,
            "End" => habilitados.Count - 1,
            _ => null,
        };

        if (destino is not { } d)
        {
            return Task.CompletedTask;
        }

        // The arrow keys wrap around when they reach an end.
        var n = habilitados.Count;
        return SelectAsync(habilitados[((d % n) + n) % n], focus: true);
    }
}
