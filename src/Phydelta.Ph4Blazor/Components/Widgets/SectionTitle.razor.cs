using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Section title for widgets: an icon, the heading in color with a
/// line that crosses behind it, and a subtitle.
/// </summary>
/// <example>
/// <code>
/// &lt;SectionTitle Title="Number Stats &amp;amp; Charts" Subtitle="You can easily show your stats content by using these cards."&gt;
///   &lt;Icon&gt;&lt;Icon Source='@FontAwesomeIcons.Solid("percentage")' /&gt;&lt;/Icon&gt;
/// &lt;/SectionTitle&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: markup only; the same in all modes.</para>
/// <para>The heading is of level <see cref="HeadingLevel"/> (3 by default); the line and the icon are decorative
/// (<c>aria-hidden</c>). The text has the body background to cover the line: inside a container with another background,
/// change it with <see cref="TextClass"/>.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container.</para>
/// </remarks>
public partial class SectionTitle
{
    /// <summary>Heading text. <see cref="TitleContent"/> takes precedence.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Heading with markup; replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Subtitle below the heading.</summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Subtitle with markup (after <see cref="Subtitle"/>).</summary>
    [Parameter] public RenderFragment? SubtitleContent { get; set; }

    /// <summary>Icon on the left (decorative); e.g. a <c>fa-stack</c> with a colored circle.</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Color of the heading and the line (theme colors only); default <see cref="Color.Primary"/>.</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Heading level (<c>h1</c>…<c>h6</c>); default 3.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 3;

    /// <summary>Additional classes of the heading text (e.g. another background to cover the line).</summary>
    [Parameter] public string? TextClass { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (HeadingLevel is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(SectionTitle)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }

        if (!Color.IsThemeColor())
        {
            throw new InvalidOperationException($"{nameof(SectionTitle)}.{nameof(Color)} must be a theme color (Primary…Dark).");
        }
    }

    private void RenderHeading(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, $"h{HeadingLevel}");
        builder.AddAttribute(1, "class", StyleProvider.SectionTitleHeading(Color));
        builder.OpenElement(2, "span");
        builder.AddAttribute(3, "class", new CssBuilder(StyleProvider.SectionTitleText()).AddClass(TextClass).Build());
        if (TitleContent is not null)
        {
            builder.AddContent(4, TitleContent);
        }
        else
        {
            builder.AddContent(5, Title);
        }
        builder.CloseElement();
        builder.OpenElement(6, "span");
        builder.AddAttribute(7, "class", StyleProvider.SectionTitleLine(Color));
        builder.AddAttribute(8, "aria-hidden", "true");
        builder.CloseElement();
        builder.CloseElement();
    }
}
