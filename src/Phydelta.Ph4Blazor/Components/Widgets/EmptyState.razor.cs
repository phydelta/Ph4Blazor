using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Empty state: what is shown instead of a list, a table, or a panel with no data (an icon or illustration, a
/// title, an explanation, and the actions to get out of it, such as "Create the first one").
/// </summary>
/// <example>
/// <code>
/// &lt;EmptyState Title="No orders" Description="When an order comes in, it will appear here."&gt;
///   &lt;Icon&gt;&lt;Icon Source="FeatherIcons.ShoppingCart" /&gt;&lt;/Icon&gt;
///   &lt;Actions&gt;&lt;Button Href="orders/new"&gt;Create an order&lt;/Button&gt;&lt;/Actions&gt;
/// &lt;/EmptyState&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: markup only; the same in Static SSR, in prerendering, and with interactivity. The actions belong to the
/// consumer (in Static SSR, links or forms).</para>
/// <para>Without <see cref="Title"/> or <see cref="TitleContent"/> the title is the localized text
/// (<see cref="Localization.Ph4TextKeys.EmptyStateTitle"/>, "Nothing to show" (es: "No hay nada que mostrar")); <c>Title=""</c> removes it.
/// The title is a heading of level <see cref="HeadingLevel"/>. The icon is decorative; the illustration has
/// <see cref="ImageAlt"/> (empty by default: decorative) and, with <see cref="DarkImageSrc"/>, a version for each
/// color scheme.</para>
/// <para>If the state appears after a user action (a search with no results), add <c>role="status"</c> with
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> so that it is announced.</para>
/// </remarks>
public partial class EmptyState
{
    /// <summary>Large icon above the title (decorative). If there is <see cref="ImageSrc"/>, it is not painted.</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Illustration above the title (instead of the icon).</summary>
    [Parameter] public string? ImageSrc { get; set; }

    /// <summary>Illustration for dark mode; with it, <see cref="ImageSrc"/> is only shown in light mode.</summary>
    [Parameter] public string? DarkImageSrc { get; set; }

    /// <summary>Alternative text of the illustration; without a value, empty (decorative).</summary>
    [Parameter] public string? ImageAlt { get; set; }

    /// <summary>
    /// Title. Without a value, the localized text (<see cref="Localization.Ph4TextKeys.EmptyStateTitle"/>); <c>""</c> removes
    /// it. <see cref="TitleContent"/> takes precedence.
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Title with markup; replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Heading level of the title (<c>h1</c>…<c>h6</c>); default 3.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 3;

    /// <summary>Explanation below the title.</summary>
    [Parameter] public string? Description { get; set; }

    /// <summary>Explanation with markup (after <see cref="Description"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Actions (buttons, links) below the explanation.</summary>
    [Parameter] public RenderFragment? Actions { get; set; }

    private string TitleOrDefault => Title ?? GetText(Localization.Ph4TextKeys.EmptyStateTitle);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (HeadingLevel is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(EmptyState)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }
    }

    private void RenderTitle(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, $"h{HeadingLevel}");
        builder.AddAttribute(1, "class", StyleProvider.EmptyStateTitle());
        if (TitleContent is not null)
        {
            builder.AddContent(2, TitleContent);
        }
        else
        {
            builder.AddContent(3, TitleOrDefault);
        }
        builder.CloseElement();
    }
}
