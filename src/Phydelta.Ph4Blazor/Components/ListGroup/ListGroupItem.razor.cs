using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of a <see cref="ListGroup"/>: an <c>&lt;a&gt;</c> link if it has <see cref="Href"/>, a
/// <c>&lt;button type="button"&gt;</c> if it has <see cref="OnClick"/>, or an <c>&lt;li&gt;</c> (a <c>&lt;div&gt;</c>
/// inside a <see cref="ListGroup.Actionable"/> list) if it has no action.
/// </summary>
/// <remarks>
/// <para>With <see cref="Href"/> it works in all render modes, including Static SSR; <see cref="OnClick"/> requires
/// interactivity: in Static SSR the button is rendered disabled (<c>disabled</c>), so as not to leave an element that
/// does nothing. If it must work without interactivity, use <see cref="Href"/>.</para>
/// <para>Accessibility: the active item has <c>aria-current="true"</c>; a disabled link loses its <c>href</c> and has
/// <c>aria-disabled="true"</c> and <c>tabindex="-1"</c>; a disabled button uses the native <c>disabled</c>
/// attribute.</para>
/// <para>Inside a <see cref="Scrollspy"/>, a link to an anchor (<c>Href="#section"</c>) is marked active while its
/// section is visible.</para>
/// </remarks>
public partial class ListGroupItem
{
    /// <summary>Content of the item.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>URL: the item is a link (<c>list-group-item-action</c>).</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>
    /// When clicked (if it has no <see cref="Href"/>), the item is a button. Requires interactivity (in Static SSR
    /// the button is rendered disabled).
    /// </summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>Active item (<c>active</c> and <c>aria-current="true"</c>).</summary>
    [Parameter] public bool Active { get; set; }

    /// <summary>Disabled item.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Contextual color (<c>list-group-item-primary</c>); <see langword="null"/> for the normal one.</summary>
    [Parameter] public Color? Color { get; set; }

    [CascadingParameter] private ListGroup? Parent { get; set; }

    // Scrollspy (#18): inside one, a link to an anchor is active while its section is visible.
    [CascadingParameter] private Scrollspy? Scrollspy { get; set; }

    private ScrollspyLink? _scrollspyLink;

    private bool IsActive => Active || _scrollspyLink?.IsActive == true;

    private string? AriaCurrent => IsActive ? "true" : null;

    private string? Clases(bool action) =>
        CombineClass(StyleProvider.ListGroupItem(Color, action, IsActive, Disabled));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Scrollspy is not null || _scrollspyLink is not null)
        {
            (_scrollspyLink ??= new ScrollspyLink(StateHasChanged)).Update(Scrollspy, Href);
        }
    }

    /// <inheritdoc />
    public void Dispose() => _scrollspyLink?.Release();
}
