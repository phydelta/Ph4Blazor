using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap tooltip without <c>bootstrap.js</c>: wraps the element that opens it (<see cref="TooltipBase.ChildContent"/>)
/// and shows <see cref="Text"/> or <see cref="Content"/> next to it, placed with Floating UI and with an arrow.
/// </summary>
/// <example>
/// <code>
/// &lt;Tooltip Text="Tooltip on top"&gt;
///   &lt;Button Color="Color.Secondary" Size="Size.Small"&gt;Tooltip on top&lt;/Button&gt;
/// &lt;/Tooltip&gt;
///
/// &lt;Tooltip Placement="Placement.End" Delay="TimeSpan.FromMilliseconds(300)"&gt;
///   &lt;Content&gt;&lt;em&gt;Tooltip&lt;/em&gt; &lt;u&gt;with&lt;/u&gt; &lt;b&gt;HTML&lt;/b&gt;&lt;/Content&gt;
///   &lt;ChildContent&gt;&lt;a href="#"&gt;link&lt;/a&gt;&lt;/ChildContent&gt;
/// &lt;/Tooltip&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>By default it opens on hover and on receiving focus (<see cref="TooltipTrigger.Hover"/> |
/// <see cref="TooltipTrigger.Focus"/>, as in Bootstrap), and it closes when both are left, with Escape, or from code
/// (<c>@bind-Open</c>, <see cref="TooltipBase.OpenAsync"/>). Default side: top.</para>
/// <para><b>Requires interactivity.</b> In <b>Static SSR</b> it does not open and, if there is <see cref="Text"/>, the wrapper
/// carries <c>title="@Text"</c>: the browser shows its native tooltip (with <see cref="Content"/> there is no alternative).
/// In <b>prerendering</b> the markup is the interactive one, without <c>title</c> and without JavaScript (see
/// <c>docs/render-modes.md</c>).</para>
/// <para>Accessibility: the tooltip has <c>role="tooltip"</c> and a generated <c>id</c>; while it is open, the
/// focusable element that wraps it (or the wrapper, if it has <c>tabindex</c>) has <c>aria-describedby</c> with that
/// id. For a disabled element, wrap it with <c>tabindex="0"</c> (disabled elements do not receive events).</para>
/// </remarks>
public partial class Tooltip
{
    /// <summary>Creates a tooltip: on top, on hover or focus, at 6 px (Bootstrap's arrow).</summary>
    public Tooltip() : base("tooltip")
    {
        Placement = Placement.Top;
        Trigger = TooltipTrigger.Hover | TooltipTrigger.Focus;
        Offset = 6;
    }

    /// <summary>Tooltip text. It is also the native <c>title</c> in Static SSR.</summary>
    [Parameter] public string? Text { get; set; }

    /// <summary>Tooltip content with markup; if given, it is used instead of <see cref="Text"/>.</summary>
    [Parameter] public RenderFragment? Content { get; set; }

    /// <summary>
    /// Light background (<c>tooltip-light</c>, a Ph4Blazor extension). A theme can change only the background of the content
    /// (the text and arrow keep the dark tooltip colors): in that case, give the text a color with
    /// <see cref="Content"/> (<c>&lt;span class="text-body"&gt;</c>). In the Bootstrap theme, background, text and arrow change.
    /// </summary>
    [Parameter] public bool Light { get; set; }

    /// <summary>Additional classes of the tooltip (Bootstrap's <c>customClass</c> option).</summary>
    [Parameter] public string? TooltipClass { get; set; }

    /// <inheritdoc />
    protected override bool HasContent => Content is not null || !string.IsNullOrEmpty(Text);

    /// <inheritdoc />
    protected override string? StaticTitle => Text;

    private protected override double ArrowPadding => 4;

    private protected override bool CloseOnClickOutside => false;

    private protected override IReadOnlyDictionary<string, string?>? TriggerAnnotations(bool open) =>
        open ? new Dictionary<string, string?> { ["aria-describedby"] = FloatingId } : null;

    private string? FloatingClass => FloatingStateClasses(StyleProvider.Tooltip(Light)).AddClass(TooltipClass).Build();

    private RenderFragment RenderText => builder => builder.AddContent(0, Text);
}
