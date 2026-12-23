using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap popover without <c>bootstrap.js</c>: wraps the element that opens it (<see cref="TooltipBase.ChildContent"/>)
/// and shows next to it a title (<see cref="Title"/> or <see cref="TitleContent"/>) and a body (<see cref="Text"/> or
/// <see cref="Content"/>), placed with Floating UI and with an arrow.
/// </summary>
/// <example>
/// <code>
/// &lt;Popover Placement="Placement.Top" Text="Top Popover"&gt;
///   &lt;Button Color="Color.Secondary"&gt;Top Popover&lt;/Button&gt;
/// &lt;/Popover&gt;
///
/// &lt;Popover Trigger="TooltipTrigger.Focus" Title="Dismissible popover" @bind-Open="open"&gt;
///   &lt;Content&gt;And here's some &lt;strong&gt;amazing&lt;/strong&gt; content.&lt;/Content&gt;
///   &lt;ChildContent&gt;&lt;Button Color="Color.Danger" Size="Size.Large"&gt;Dismissible popover&lt;/Button&gt;&lt;/ChildContent&gt;
/// &lt;/Popover&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>By default it opens and closes with a click (<see cref="TooltipTrigger.Click"/>, as in Bootstrap), and it closes
/// also with a click outside or with Escape. With <see cref="TooltipTrigger.Focus"/> it closes when it loses focus (Bootstrap's
/// "dismissible popover"). A click inside the popover does not close it. Default side: at the end (to the
/// right in LTR).</para>
/// <para><b>Requires interactivity.</b> In <b>Static SSR</b> it does not open: the wrapper does not listen to events and, if
/// the title or body is text, it carries a native <c>title</c> with them so that their information is not lost (the
/// wrapped element remains the consumer's: if it only serves to open the popover, don't render it or disable it in Static SSR).
/// In <b>prerendering</b> the markup is the interactive one, without <c>title</c> and without
/// JavaScript (see <c>docs/render-modes.md</c>).</para>
/// <para>Accessibility: <c>role="tooltip"</c> and a generated <c>id</c>, as in Bootstrap. From the first opening, the
/// focusable element that wraps it (or the wrapper, if it has <c>tabindex</c>) has <c>aria-expanded</c> and, while
/// it is open, <c>aria-describedby</c> with the popover's id.</para>
/// </remarks>
public partial class Popover
{
    /// <summary>Creates a popover: at the end, on click, at 8 px (Bootstrap's arrow).</summary>
    public Popover() : base("popover")
    {
        Placement = Placement.End;
        Trigger = TooltipTrigger.Click;
        Offset = 8;
    }

    /// <summary>Title (<c>popover-header</c>). Without a title or <see cref="TitleContent"/>, the header is not rendered.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Title with markup; if given, it is used instead of <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Body text (<c>popover-body</c>).</summary>
    [Parameter] public string? Text { get; set; }

    /// <summary>Body with markup (it can have links or buttons); if given, it is used instead of <see cref="Text"/>.</summary>
    [Parameter] public RenderFragment? Content { get; set; }

    /// <summary>Additional classes of the popover (Bootstrap's <c>customClass</c> option).</summary>
    [Parameter] public string? PopoverClass { get; set; }

    /// <inheritdoc />
    protected override bool HasContent => HasTitle || HasBody;

    /// <inheritdoc />
    protected override string? StaticTitle =>
        string.Join("\n", new[] { Title, Text }.Where(t => !string.IsNullOrEmpty(t))) is { Length: > 0 } titulo ? titulo : null;

    private protected override double ArrowPadding => 8;

    private protected override bool CloseOnClickOutside => Trigger.HasFlag(TooltipTrigger.Click);

    private protected override IReadOnlyDictionary<string, string?>? TriggerAnnotations(bool open) => new Dictionary<string, string?>
    {
        ["aria-describedby"] = open ? FloatingId : null,
        ["aria-expanded"] = open ? "true" : "false",
    };

    private bool HasTitle => TitleContent is not null || !string.IsNullOrEmpty(Title);

    private bool HasBody => Content is not null || !string.IsNullOrEmpty(Text);

    private string? FloatingClass => FloatingStateClasses(StyleProvider.Popover()).AddClass(PopoverClass).Build();

    private RenderFragment RenderTitle => builder => builder.AddContent(0, Title);

    private RenderFragment RenderText => builder => builder.AddContent(0, Text);
}
