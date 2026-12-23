using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Alert (<c>role="alert"</c>) for contextual messages: <see cref="AlertVariant"/> variants, color, icon,
/// heading (<c>alert-heading</c>) and native dismissal without JavaScript.
/// </summary>
/// <example>
/// <code>
///   &lt;Alert Color="Color.Success"&gt;
///   &lt;HeadingContent&gt;Well done!&lt;/HeadingContent&gt;
///   &lt;ChildContent&gt;Data saved.&lt;/ChildContent&gt;
/// &lt;/Alert&gt;
/// &lt;Alert Variant="AlertVariant.Outline" Color="Color.Warning" Dismissible="true" OnHidden="OnClosed"&gt;
///   &lt;IconStart&gt;&lt;Icon Source="FeatherIcons.AlertTriangle" /&gt;&lt;/IconStart&gt;
///   &lt;ChildContent&gt;Check the highlighted fields.&lt;/ChildContent&gt;
/// &lt;/Alert&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: it looks the same in all of them. The close button (<see cref="Dismissible"/>) requires
/// interactivity: in <b>Static SSR</b> it is not rendered (nor <c>alert-dismissible</c>), so as not to leave a close
/// button that does nothing; to dismiss it without interactivity, stop rendering it from the server. During the
/// prerendering of an interactive mode it does appear, and it works as soon as interactivity starts.</para>
/// <para>When dismissed, the alert leaves the DOM (without the opacity transition of <c>bootstrap.js</c>) and
/// <see cref="OnHidden"/> is raised. The dismissed state is internal: if <see cref="Dismissible"/> changes or the
/// alert is created again, it appears again.</para>
/// <para>With <see cref="IconStart"/>, the icon, the content and the close button are laid out in a row
/// (without <c>alert-dismissible</c>: the close button is not in the corner).</para>
/// </remarks>
public partial class Alert : Ph4ComponentBase
{
    private string? _class;
    private string? _style;
    private bool _dismissed;
    private bool _closable;

    /// <summary>Content of the alert.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Visual variant (default <see cref="AlertVariant.Subtle"/>).</summary>
    [Parameter] public AlertVariant Variant { get; set; }

    /// <summary>Theme color (default <see cref="Color.Primary"/>).</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>
    /// Icon before the content, for example <c>&lt;Icon Source="FeatherIcons.Info" /&gt;</c> from
    /// <c>Phydelta.Ph4Blazor.Icons</c>. Inherits the text color of the alert.
    /// </summary>
    [Parameter] public RenderFragment? IconStart { get; set; }

    /// <summary>Alert title (<c>alert-heading</c>), before the content.</summary>
    [Parameter] public RenderFragment? HeadingContent { get; set; }

    /// <summary>Title level (<c>h1</c>…<c>h6</c>); default 4, as in Bootstrap.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 4;

    /// <summary>Shows a close button (requires interactivity: omitted in Static SSR).</summary>
    [Parameter] public bool Dismissible { get; set; }

    /// <summary>Accessible name of the close button. If not set, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>Raised after the alert is closed with its button.</summary>
    [Parameter] public EventCallback OnHidden { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (HeadingLevel is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(Alert)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }

        if (!Dismissible)
        {
            _dismissed = false;
        }

        // In Static SSR the close icon would do nothing: the alert is rendered without a close button (or its classes).
        _closable = Dismissible && !IsStaticRendering;
        var conIcono = IconStart is not null;
        _class = CombineClass(new CssBuilder(StyleProvider.Alert(Variant, Color, _closable && !conIcono))
            .AddClass(StyleProvider.AlertWithIcon(), conIcono)
            .AddClass("fade show", _closable));
        _style = CombineStyle((string?)null);
    }

    private void RenderHeading(RenderTreeBuilder builder)
    {
        if (HeadingContent is null)
        {
            return;
        }

        builder.OpenElement(0, $"h{HeadingLevel}");
        builder.AddAttribute(1, "class", StyleProvider.AlertHeading());
        builder.AddContent(2, HeadingContent);
        builder.CloseElement();
    }

    private async Task DismissAsync()
    {
        _dismissed = true;
        await OnHidden.InvokeAsync();
    }
}
