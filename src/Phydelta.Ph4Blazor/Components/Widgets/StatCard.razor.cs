using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Highlighted figure (KPI) for panels and widgets: a value with its title, the period, a trend
/// ("+26.5 %") and an icon, in three layouts (<see cref="StatCardLayout"/>): a card with content below (a chart, a legend),
/// inline next to the icon, or centered.
/// </summary>
/// <example>
/// <code>
/// &lt;StatCard Title="Total orders" Subtitle="Last 7 days" Trend="-6.8%" TrendColor="Color.Warning"&gt;
///   &lt;ValueContent&gt;&lt;CountUp End="16247" /&gt;&lt;/ValueContent&gt;
///   &lt;ChildContent&gt;…chart…&lt;/ChildContent&gt;
/// &lt;/StatCard&gt;
/// &lt;StatCard Layout="StatCardLayout.Inline" Value="57 new orders" Title="Awaiting processing" IconColor="Color.Success"&gt;
///   &lt;Icon&gt;&lt;Icon Source='@FontAwesomeIcons.Solid("star")' /&gt;&lt;/Icon&gt;
/// &lt;/StatCard&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: markup only; the same in all modes. With a <see cref="CountUp"/> in
/// <see cref="ValueContent"/>, the figure counts up when interactivity is present, and in Static SSR the final value is shown.</para>
/// <para>The icon is decorative (<c>aria-hidden</c>): the title explains the figure.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container (on the card, to <c>card</c>).</para>
/// </remarks>
public partial class StatCard
{
    /// <summary>Layout; default <see cref="StatCardLayout.Card"/>.</summary>
    [Parameter] public StatCardLayout Layout { get; set; }

    /// <summary>What the figure measures ("Total orders"). <see cref="TitleContent"/> takes precedence.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Title with markup; replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>The figure already formatted ("16,247"). <see cref="ValueContent"/> takes precedence.</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>The figure with markup (e.g. a <see cref="CountUp"/>); replaces <see cref="Value"/>.</summary>
    [Parameter] public RenderFragment? ValueContent { get; set; }

    /// <summary>Period or comparison ("Last 7 days", "Than yesterday").</summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Trend in a badge ("+26.5%"); without a value, none.</summary>
    [Parameter] public string? Trend { get; set; }

    /// <summary>Color of the <see cref="Trend"/> badge; default <see cref="Color.Success"/>.</summary>
    [Parameter] public Color TrendColor { get; set; } = Color.Success;

    /// <summary>Icon (decorative).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Icon color; without a value, the text's.</summary>
    [Parameter] public Color? IconColor { get; set; }

    /// <summary>Content below the figure (in the card, below the header: a chart, a legend).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
