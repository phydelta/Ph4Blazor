using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Indicator (<c>icon-indicator</c>): a colored dot, with an optional number (<see cref="Count"/>), in the top corner
/// of the end side of an icon or link; for example, the cart or notifications in the top bar. It is a link if it has
/// <see cref="Href"/>, a button if it has <see cref="OnClick"/>, or a <c>&lt;span&gt;</c> otherwise.
/// </summary>
/// <remarks>
/// <para>With <see cref="Href"/> or as a <c>&lt;span&gt;</c> it works in all render modes, including Static SSR;
/// <see cref="OnClick"/> requires interactivity.</para>
/// <para>In the top bar it goes on the bar's own link (<c>nav-link px-2 icon-indicator</c>): pass those classes in
/// <see cref="Ph4ComponentBase.Class"/>.</para>
/// <para>Accessibility: the dot is only visual. Describe the notice with <see cref="AriaLabel"/> (hidden text, for example
/// "3 items in the cart"); with <see cref="AriaLabel"/>, the number is hidden from screen readers.</para>
/// <para>The <c>icon-indicator*</c> classes are Ph4Blazor extensions: with the Bootstrap theme,
/// <c>ph4blazor-compat.css</c> provides them.</para>
/// </remarks>
public partial class Indicator
{
    /// <summary>Element the indicator is shown on (usually an icon).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Color of the dot (default <see cref="Color.Primary"/>).</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Number inside the dot; <see langword="null"/> for a dot without a number.</summary>
    [Parameter] public int? Count { get; set; }

    /// <summary>From this value on, "N+" is shown (default 99, shown as "99+").</summary>
    [Parameter] public int MaxCount { get; set; } = 99;

    /// <summary>Small dot (<c>icon-indicator-sm</c>), for notices without a number.</summary>
    [Parameter] public bool Small { get; set; }

    /// <summary>Shows the indicator (default yes); with <see langword="false"/> only the content remains.</summary>
    [Parameter] public bool Show { get; set; } = true;

    /// <summary>Hidden text that describes the notice to screen readers.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>URL: the indicator is a link.</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>When clicked (if it has no <see cref="Href"/>), the indicator is a button. Requires interactivity.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    private string? Clases => Show
        ? CombineClass(StyleProvider.Indicator(Color, Small))
        : CombineClass((string?)null);

    private string TextoContador => Count > MaxCount
        ? MaxCount.ToString(CultureInfo.InvariantCulture) + "+"
        : Count?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
}
