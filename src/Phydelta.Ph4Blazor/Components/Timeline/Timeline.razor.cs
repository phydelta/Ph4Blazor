using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Vertical timeline (<c>timeline-basic</c>): a list of <see cref="TimelineItem"/>s with an icon, a dashed bar that
/// joins each item to the next, a title, a time, a secondary line (author) and content.
/// </summary>
/// <example>
/// <code>
/// &lt;Timeline&gt;
///   &lt;TimeIcon&gt;&lt;Icon Source='@FontAwesomeIcons.Regular("clock")' /&gt;&lt;/TimeIcon&gt;
///   &lt;ChildContent&gt;
///     @foreach (var evt in events)
///     {
///       &lt;TimelineItem Title="@evt.Title" Time="@evt.Time" IconColor="Color.Success"&gt;
///         &lt;Icon&gt;&lt;Icon Source='@FontAwesomeIcons.Solid("clipboard")' /&gt;&lt;/Icon&gt;
///         &lt;Byline&gt;by &lt;a href="#"&gt;@evt.Author&lt;/a&gt;&lt;/Byline&gt;
///         &lt;ChildContent&gt;@evt.Text&lt;/ChildContent&gt;
///       &lt;/TimelineItem&gt;
///     }
///   &lt;/ChildContent&gt;
/// &lt;/Timeline&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: markup and CSS only, without events or JavaScript; it is painted the same in Static SSR, in
/// prerendering and with interactivity. The theme's CSS (<c>p4b-timeline</c>) hides the bar of the last item, so the items
/// do not need to know which one is the last (it also works in Static SSR).</para>
/// <para>Accessibility: it is a list (<c>role="list"</c>, each item <c>role="listitem"</c>); the title of each item is a
/// heading of level <see cref="HeadingLevel"/>, and the time is a <c>&lt;time&gt;</c> if <see cref="TimelineItem.DateTime"/>
/// is given. The icons and the bar are decorative.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container.</para>
/// </remarks>
public partial class Timeline
{
    /// <summary>The <see cref="TimelineItem"/>s.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Heading level of each item's title (<c>h1</c>…<c>h6</c>); default 6.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 6;

    /// <summary>
    /// Icon before the time of all items (for example, a clock); each <see cref="TimelineItem"/> can change it with its
    /// <see cref="TimelineItem.TimeIcon"/>. If not set, there is none.
    /// </summary>
    [Parameter] public RenderFragment? TimeIcon { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (HeadingLevel is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(Timeline)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }
    }
}
