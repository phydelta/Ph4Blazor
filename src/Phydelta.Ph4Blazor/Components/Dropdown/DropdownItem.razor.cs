using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of a <see cref="DropdownMenu"/> (<c>dropdown-item</c>): an <c>&lt;a&gt;</c> link with
/// <see cref="Href"/> or a <c>&lt;button type="button"&gt;</c> without it.
/// </summary>
/// <remarks>
/// <para>On click, <see cref="OnClick"/> is raised and the menu closes (if <see cref="Dropdown.AutoClose"/> allows
/// it), returning focus to the button. Requires interactivity. In <b>Static SSR</b> the menu is only shown with
/// <see cref="Dropdown.Open"/> set to <see langword="true"/>: a link still navigates, and a button is rendered
/// <b>disabled</b> (there are no events). During prerendering the markup is the interactive one.</para>
/// <para>Accessibility: <c>role="menuitem"</c>; the active one has <c>aria-current="true"</c>; a disabled link
/// loses its <c>href</c> and gets <c>aria-disabled="true"</c> and <c>tabindex="-1"</c>; a disabled button uses
/// <c>disabled</c>. Disabled items are skipped by the arrow keys.</para>
/// </remarks>
public partial class DropdownItem
{
    private string? _class;
    private string? _style;

    /// <summary>Content of the item.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>URL: the item is a link.</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Active item (<c>active</c> and <c>aria-current="true"</c>).</summary>
    [Parameter] public bool Active { get; set; }

    /// <summary>Disabled item.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>On click (requires interactivity).</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    [CascadingParameter] private Dropdown? Parent { get; set; }

    private object Role => GetAdditionalAttribute("role") ?? "menuitem";

    private string? AriaCurrent => Active ? "true" : null;

    // Static SSR: a button would do nothing (docs/render-modes.md).
    private bool IsDisabled => Disabled || IsStaticRendering;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _class = CombineClass(StyleProvider.DropdownItem(Active, Disabled));
        _style = CombineStyle((string?)null);
    }

    private async Task OnClickAsync(MouseEventArgs args)
    {
        if (Disabled)
        {
            return;
        }

        await OnClick.InvokeAsync(args);
        if (Parent is not null)
        {
            await Parent.OnItemSelectedAsync();
        }
    }
}
