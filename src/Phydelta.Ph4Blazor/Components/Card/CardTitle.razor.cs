using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Title of a <see cref="Card"/>: a heading <c>&lt;h5 class="card-title"&gt;</c> (level configurable with
/// <see cref="Level"/>).
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR.</para>
/// <para>Inside a <see cref="Card"/> with <see cref="Card.Background"/>, it inherits the card's text color.</para>
/// </remarks>
public partial class CardTitle
{
    /// <summary>Title text.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Heading level, from 1 to 6 (default 5: <c>&lt;h5&gt;</c>, as in Bootstrap).</summary>
    [Parameter] public int Level { get; set; } = 5;

    [CascadingParameter(Name = Card.BackgroundCascadeName)]
    private Color? CardBackground { get; set; }

    private int NivelEfectivo => Math.Clamp(Level, 1, 6);
}
