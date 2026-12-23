using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// List of bordered items (<c>list-group</c>): <c>&lt;ul&gt;</c>, or <c>&lt;ol&gt;</c> if
/// <see cref="Numbered"/>, or <c>&lt;div&gt;</c> if its items are links or buttons (<see cref="Actionable"/>).
/// Its items are <see cref="ListGroupItem"/>.
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR. Items with <see cref="ListGroupItem.Href"/> are normal links;
/// those with <see cref="ListGroupItem.OnClick"/> require interactivity.</para>
/// <para>HTML requires the children of <c>&lt;ul&gt;</c>/<c>&lt;ol&gt;</c> to be <c>&lt;li&gt;</c>: if the items are links
/// or buttons, enable <see cref="Actionable"/> so that the list is a <c>&lt;div&gt;</c> (as in Bootstrap). With
/// <see cref="Actionable"/> and <see cref="Numbered"/> together, the numbering is only visual (CSS counters on a
/// <c>&lt;div&gt;</c>).</para>
/// <para><see cref="Actionable"/>, <see cref="Numbered"/> and <see cref="Horizontal"/> are read when rendering. The items
/// receive the list as a fixed cascading value, so changing <see cref="Actionable"/> on the fly does not change the tag
/// of the items already created without an action.</para>
/// </remarks>
public partial class ListGroup
{
    /// <summary>The <see cref="ListGroupItem"/>s of the list.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Without outer borders or rounded corners, to go inside a card (<c>list-group-flush</c>).</summary>
    [Parameter] public bool Flush { get; set; }

    /// <summary>Numbered (<c>&lt;ol class="list-group-numbered"&gt;</c>).</summary>
    [Parameter] public bool Numbered { get; set; }

    /// <summary>
    /// Breakpoint from which the list is horizontal (<see cref="Breakpoint.ExtraSmall"/>: always);
    /// <see langword="null"/> (default) for vertical.
    /// </summary>
    [Parameter] public Breakpoint? Horizontal { get; set; }

    /// <summary>
    /// The items are links or buttons: the list is rendered as a <c>&lt;div&gt;</c>, and the items without an action
    /// as <c>&lt;div&gt;</c> instead of <c>&lt;li&gt;</c>.
    /// </summary>
    [Parameter] public bool Actionable { get; set; }

    private string? Clases => CombineClass(StyleProvider.ListGroup(Flush, Numbered, Horizontal));
}
