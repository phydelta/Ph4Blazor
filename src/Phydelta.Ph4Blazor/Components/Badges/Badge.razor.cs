using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Badge (<c>badge</c>) for counters and labels: <see cref="BadgeVariant"/> variants (solid, soft, or with
/// border and uppercase), pill shape and an optional icon.
/// </summary>
/// <example>
/// <code>
/// &lt;Badge Variant="BadgeVariant.Soft" Color="Color.Success"&gt;Completed&lt;/Badge&gt;
/// &lt;Badge Variant="BadgeVariant.Soft" Color="Color.Warning"&gt;
///   &lt;ChildContent&gt;Pending&lt;/ChildContent&gt;
///   &lt;IconEnd&gt;&lt;Icon Source="FeatherIcons.Clock" /&gt;&lt;/IconEnd&gt;
/// &lt;/Badge&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Markup only: it works the same in Static SSR as with interactivity.</para>
/// <para>With <see cref="IconEnd"/>, the text goes in a <c>badge-label</c> and the icon after it. If the
/// badge only makes sense visually (for example a "99+" counter), add hidden text for screen readers in the
/// content or an <c>aria-label</c>.</para>
/// </remarks>
public partial class Badge : Ph4ComponentBase
{
    private string? _class;
    private string? _style;

    /// <summary>Badge text (with <see cref="IconEnd"/>, write it inside <c>&lt;ChildContent&gt;</c>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Visual variant (default <see cref="BadgeVariant.Solid"/>).</summary>
    [Parameter] public BadgeVariant Variant { get; set; }

    /// <summary>Theme color (default <see cref="Color.Primary"/>).</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Pill shape (<c>rounded-pill</c>).</summary>
    [Parameter] public bool Pill { get; set; }

    /// <summary>
    /// Icon after the text, for example <c>&lt;Icon Source="FeatherIcons.Check" /&gt;</c> from
    /// <c>Phydelta.Ph4Blazor.Icons</c>.
    /// </summary>
    [Parameter] public RenderFragment? IconEnd { get; set; }

    /// <summary>If set, the badge is a link (<c>&lt;a&gt;</c>) to this address.</summary>
    [Parameter] public string? Href { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _class = CombineClass(StyleProvider.Badge(Variant, Color, Pill));
        _style = CombineStyle((string?)null);
    }
}
