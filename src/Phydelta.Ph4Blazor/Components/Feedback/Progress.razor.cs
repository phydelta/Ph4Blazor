using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Container of stacked progress bars (<c>progress-stacked</c> from Bootstrap 5.3): each <see cref="ProgressBar"/>
/// inside it is a segment with its own <c>role="progressbar"</c> and takes up the width of its value.
/// </summary>
/// <example>
/// <code>
/// &lt;Progress Height="15px"&gt;
///   &lt;ProgressBar Value="15" AriaLabel="Segment one" /&gt;
///   &lt;ProgressBar Value="30" Color="Color.Success" AriaLabel="Segment two" /&gt;
/// &lt;/Progress&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>For a single bar it is not needed: <see cref="ProgressBar"/> alone already generates the full <c>progress</c>.
/// With a single bar inside, the look is the same.</para>
/// <para>Markup only: works the same in Static SSR as with interactivity.</para>
/// </remarks>
public partial class Progress : Ph4ComponentBase
{
    /// <summary>Segments (<see cref="ProgressBar"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Height of the bars (CSS value, for example <c>15px</c> or <c>.5rem</c>); it also applies to each segment. Without a
    /// value, the theme's (<c>1rem</c> in Bootstrap).
    /// </summary>
    [Parameter] public string? Height { get; set; }
}
