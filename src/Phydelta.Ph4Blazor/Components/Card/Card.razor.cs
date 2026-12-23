using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Card: a bordered container to group content (<c>&lt;div class="card"&gt;</c>). It is composed of
/// <see cref="CardHeader"/>, <see cref="CardBody"/>, <see cref="CardFooter"/>, <see cref="CardImage"/>,
/// <see cref="CardTitle"/> and <see cref="CardText"/>, or of any markup.
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR: it has no behavior.</para>
/// <para>With <see cref="Background"/>, the <see cref="CardTitle"/>s inherit the card's text color.</para>
/// </remarks>
public partial class Card
{
    internal const string BackgroundCascadeName = "Phydelta.Ph4Blazor.Card.Background";

    /// <summary>Card content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Background color (<c>text-bg-primary</c>: background and contrasting text); <see langword="null"/> for the
    /// normal card background.
    /// </summary>
    [Parameter] public Color? Background { get; set; }

    /// <summary>Border color (<c>border-primary</c>); <see langword="null"/> for the normal one.</summary>
    [Parameter] public Color? BorderColor { get; set; }
}
