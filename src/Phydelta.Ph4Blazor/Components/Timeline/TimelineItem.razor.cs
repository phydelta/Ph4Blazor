using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of a <see cref="Timeline"/>: the icon in its box with the bar down to the next one, the title (with whatever
/// goes beside it, such as an attachment), the time, a secondary line (<see cref="Byline"/>, for example "by …"), and the
/// content.
/// </summary>
/// <remarks>
/// <para>Render modes: see <see cref="Timeline"/> (markup only; the same in all modes).</para>
/// <para>The templates (<see cref="Icon"/>, <see cref="TitleContent"/>, <see cref="TitleEnd"/>, <see cref="TimeContent"/>,
/// <see cref="Byline"/> and <see cref="ChildContent"/>) accept any content; to render a list of data, use a
/// <c>@foreach</c> inside the <see cref="Timeline"/>.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the element (<c>timeline-item</c>).</para>
/// </remarks>
public partial class TimelineItem
{
    [CascadingParameter] private Timeline? Parent { get; set; }

    /// <summary>Icon of the item (inside the round box; decorative).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Color of the icon (<c>text-success</c>…); if not set, that of the text.</summary>
    [Parameter] public Color? IconColor { get; set; }

    /// <summary>Title. <see cref="TitleContent"/> takes priority.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Title with markup (line breaks, links…); replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>What goes beside the title (an attachment, a badge…).</summary>
    [Parameter] public RenderFragment? TitleEnd { get; set; }

    /// <summary>
    /// Time or date of the item as it is shown ("4:33pm"). If not set and with <see cref="DateTime"/>, the time of
    /// <see cref="DateTime"/> with the culture's short format (<c>t</c>). <see cref="TimeContent"/> takes priority.
    /// </summary>
    [Parameter] public string? Time { get; set; }

    /// <summary>Time with markup; replaces <see cref="Time"/>.</summary>
    [Parameter] public RenderFragment? TimeContent { get; set; }

    /// <summary>
    /// Moment of the item: the time is rendered inside a <c>&lt;time datetime="…"&gt;</c> (machine-readable) and, if there is
    /// no <see cref="Time"/> or <see cref="TimeContent"/>, it is shown with the culture's short format.
    /// </summary>
    [Parameter] public DateTimeOffset? DateTime { get; set; }

    /// <summary>Icon before the time; if not set, that of <see cref="Timeline.TimeIcon"/>.</summary>
    [Parameter] public RenderFragment? TimeIcon { get; set; }

    /// <summary>Secondary line under the title (author, "by …").</summary>
    [Parameter] public RenderFragment? Byline { get; set; }

    /// <summary>Content of the item (text, links, images…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Heading level of the title; if not set, that of <see cref="Timeline.HeadingLevel"/> (6).</summary>
    [Parameter] public int? HeadingLevel { get; set; }

    private int Level => HeadingLevel ?? Parent?.HeadingLevel ?? 6;

    private RenderFragment? TimeIconOrDefault => TimeIcon ?? Parent?.TimeIcon;

    private bool HasTime => TimeContent is not null || Time is not null || DateTime is not null;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Level is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(TimelineItem)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }
    }

    private void RenderTitle(RenderTreeBuilder builder)
    {
        if (TitleContent is null && Title is null)
        {
            return;
        }

        builder.OpenElement(0, $"h{Level}");
        builder.AddAttribute(1, "class", StyleProvider.TimelineTitle());
        if (TitleContent is not null)
        {
            builder.AddContent(2, TitleContent);
        }
        else
        {
            builder.AddContent(3, Title);
        }
        builder.CloseElement();
    }

    private void RenderTime(RenderTreeBuilder builder)
    {
        if (TimeContent is not null)
        {
            builder.AddContent(0, TimeContent);
        }
        else
        {
            builder.AddContent(1, Time ?? DateTime?.ToString("t", Culture));
        }
    }
}
