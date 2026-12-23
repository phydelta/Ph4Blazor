using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Accordion (<c>accordion</c>): a list of <see cref="AccordionItem"/> that open and close with
/// <see cref="Collapse"/>. By default only one can be open; with <see cref="AlwaysOpen"/>, several.
/// </summary>
/// <example>
/// <code>
/// &lt;Accordion IconStyle="AccordionIcon.Arrow"&gt;
///   &lt;AccordionItem Title="How long does shipping take?" Expanded="true"&gt;Between 24 and 48 hours.&lt;/AccordionItem&gt;
///   &lt;AccordionItem Title="Can I return it?" @bind-Expanded="returnsOpen"&gt;…&lt;/AccordionItem&gt;
/// &lt;/Accordion&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: with interactivity each item is a button with <c>aria-expanded</c> and
/// <c>aria-controls</c>, and its content an animated region (<c>role="region"</c>). In <b>Static SSR</b> it degrades to
/// native <c>&lt;details&gt;</c>/<c>&lt;summary&gt;</c>: they open and close without JavaScript (without animation, and
/// without <see cref="AccordionItem.ExpandedChanged"/>); if it is not <see cref="AlwaysOpen"/>, the <c>&lt;details&gt;</c>
/// share <c>name</c> and the browser keeps only one open. The theme sets the look of that degradation from
/// <see cref="Styling.IStyleProvider.AccordionSummary"/> (in each theme's stylesheet). During the prerendering of an
/// interactive mode (<see cref="Ph4ComponentBase.IsPrerendering"/>) the interactive markup is already rendered, with no
/// flicker on startup.</para>
/// <para>The theme sets the look: a theme may remove the background and side borders and use "+"/"−" (or an
/// arrow with <see cref="AccordionIcon.Arrow"/>); with the Bootstrap theme, the accordion has borders and an arrow.</para>
/// </remarks>
public partial class Accordion
{
    private readonly List<AccordionItem> _items = [];
    private string? _groupName;

    /// <summary>The <see cref="AccordionItem"/> items of the accordion.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Allows several items to be open at once (opening one does not close the others).</summary>
    [Parameter] public bool AlwaysOpen { get; set; }

    /// <summary>No outer borders or background, to go inside another container (<c>accordion-flush</c>).</summary>
    [Parameter] public bool Flush { get; set; }

    /// <summary>Icon of each item's button.</summary>
    [Parameter] public AccordionIcon IconStyle { get; set; }

    /// <summary>Heading level of each item (<c>h1</c>…<c>h6</c>); default 2, as in Bootstrap.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 2;

    /// <summary>Animates the opening and closing of the items (default).</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>
    /// Common name of the <c>&lt;details&gt;</c> in Static SSR so that only one is open (the
    /// <see cref="Ph4ComponentBase.Id"/> if it has one).
    /// </summary>
    internal string? DetailsGroupName => AlwaysOpen ? null : _groupName ??= Id ?? ElementIds.Next("accordion");

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (HeadingLevel is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(Accordion)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }

        if (Id is not null)
        {
            _groupName = Id;
        }
    }

    internal void Register(AccordionItem item) => _items.Add(item);

    internal void Unregister(AccordionItem item) => _items.Remove(item);

    // Opening an item without AlwaysOpen closes the others.
    internal async Task ItemOpeningAsync(AccordionItem item)
    {
        if (AlwaysOpen)
        {
            return;
        }

        foreach (var otro in _items.Where(i => i != item && i.IsExpanded).ToArray())
        {
            await otro.HideAsync();
        }
    }
}
