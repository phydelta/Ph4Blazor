using System.Globalization;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Progress bar with Bootstrap 5.3 markup: a <c>progress</c> with <c>role="progressbar"</c> and
/// <c>aria-valuenow</c>/<c>aria-valuemin</c>/<c>aria-valuemax</c> wrapping the visible <c>progress-bar</c>.
/// </summary>
/// <example>
/// <code>
/// &lt;ProgressBar Value="70" Height="15px" AriaLabel="Upload progress" /&gt;
/// &lt;ProgressBar Value="50" ShowValue="true" Color="Color.Success" Striped="true" Animated="true" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>On its own it is a complete bar. Inside a <see cref="Progress"/> it is a segment of a stacked bar
/// (<c>progress-stacked</c>): the width goes to the <c>progress</c> that wraps it, and it inherits <see cref="Progress.Height"/>.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and the additional attributes go
/// to the element with <c>role="progressbar"</c>; for the inner bar use <see cref="BarClass"/>.</para>
/// <para>Accessibility: gives the bar a name with <see cref="AriaLabel"/> (or <c>aria-labelledby</c>).</para>
/// <para>Markup only: works the same in Static SSR as with interactivity.</para>
/// <para><i>Content Security Policy</i>: the width (any percentage) and <see cref="Height"/> go in a <c>style</c>
/// attribute, so they need <c>style-src-attr 'unsafe-inline'</c> (see <c>docs/csp.md</c>).</para>
/// </remarks>
public partial class ProgressBar : Ph4ComponentBase
{
    private string? _class;
    private string? _style;
    private string? _barClass;
    private string? _barStyle;

    [CascadingParameter] private Progress? Parent { get; set; }

    /// <summary>Current value, between <see cref="Min"/> and <see cref="Max"/> (outside that range it is clamped when drawn).</summary>
    [Parameter] public double Value { get; set; }

    /// <summary>Minimum value (default 0).</summary>
    [Parameter] public double Min { get; set; }

    /// <summary>Maximum value (default 100).</summary>
    [Parameter] public double Max { get; set; } = 100;

    /// <summary>Color of the bar; without a value, the theme's (<c>primary</c>).</summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>Striped bar.</summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>Moving stripes (implies <see cref="Striped"/>). Disabled with <c>prefers-reduced-motion</c>.</summary>
    [Parameter] public bool Animated { get; set; }

    /// <summary>Shows the percentage inside the bar if there is no <see cref="ChildContent"/>.</summary>
    [Parameter] public bool ShowValue { get; set; }

    /// <summary>Label inside the bar (replaces the percentage from <see cref="ShowValue"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the bar (<c>aria-label</c>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Height (CSS value, for example <c>15px</c>); inside a <see cref="Progress"/>, by default its own.</summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Additional classes of the inner bar (<c>progress-bar</c>), for example <c>rounded-3</c>.</summary>
    [Parameter] public string? BarClass { get; set; }

    /// <summary>Drawn percentage (0–100).</summary>
    private double Percentage => Max <= Min ? 0 : Math.Clamp((Value - Min) / (Max - Min) * 100, 0, 100);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        var ancho = $"{Format(Percentage)}%";
        var apilada = Parent is not null;

        _class = CombineClass(StyleProvider.Progress());
        _style = CombineStyle(new StyleBuilder()
            .AddStyle("width", ancho, apilada)
            .AddStyle("height", Height ?? Parent?.Height));
        _barClass = new CssBuilder(StyleProvider.ProgressBar(Color, Striped, Animated)).AddClass(BarClass).Build();
        _barStyle = apilada ? null : new StyleBuilder().AddStyle("width", ancho).Build();
    }

    private static string Format(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
