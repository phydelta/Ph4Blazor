using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Bootstrap button: <see cref="ButtonVariant"/> variants, color, size, capsule shape, full width,
/// icons, and loading state. With <see cref="Href"/> it is rendered as a link (<c>&lt;a role="button"&gt;</c>).
/// </summary>
/// <example>
/// <code>
/// &lt;Button Variant="ButtonVariant.Neutral" Color="Color.Secondary" OnClick="Save"&gt;Save&lt;/Button&gt;
/// &lt;Button Href="/orders" Pill="true"&gt;Orders&lt;/Button&gt;
/// &lt;Button Type="ButtonType.Submit" Loading="@sending"&gt;Send&lt;/Button&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Render modes: <see cref="OnClick"/> only fires with interactivity. In <b>Static SSR</b> a button
/// <see cref="ButtonType.Button"/> with <see cref="OnClick"/> and without <see cref="Href"/> is rendered disabled (so it
/// isn't a button that does nothing); use <see cref="Href"/> or <see cref="ButtonType.Submit"/> inside a form,
/// which work without interactivity. Without <see cref="OnClick"/> the markup is identical in all modes.
/// In the prerendering of an interactive mode the button is rendered enabled.</para>
/// <para>Accessibility: disabled as a link, it has no <c>href</c> and adds <c>aria-disabled="true"</c> and
/// <c>tabindex="-1"</c>; while loading it has <c>aria-busy="true"</c> and is disabled. The loading indicator
/// is decorative (<c>aria-hidden</c>): the button text is still its accessible name.</para>
/// </remarks>
public partial class Button : Ph4ComponentBase
{
    private string? _class;
    private string? _style;
    private string? _iconStartClass;
    private string? _iconEndClass;

    /// <summary>Button content (text).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Visual variant (default <see cref="ButtonVariant.Solid"/>).</summary>
    [Parameter] public ButtonVariant Variant { get; set; }

    /// <summary>Theme color (default <see cref="Color.Primary"/>).</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Size (<c>btn-sm</c>, <c>btn-lg</c>).</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>Capsule shape, with rounded ends (<i>Button Capsule</i>).</summary>
    [Parameter] public bool Pill { get; set; }

    /// <summary>Takes the full width of its container.</summary>
    [Parameter] public bool Block { get; set; }

    /// <summary>
    /// If set, the button is a link (<c>&lt;a role="button"&gt;</c>) to this address; <see cref="Type"/> is
    /// ignored.
    /// </summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Attribute <c>type</c> of the <c>&lt;button&gt;</c> (default <see cref="ButtonType.Button"/>).</summary>
    [Parameter] public ButtonType Type { get; set; }

    /// <summary>Disables the button: it does not receive focus or fire <see cref="OnClick"/>.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>
    /// Loading state: shows an indicator instead of <see cref="IconStart"/>, adds <c>aria-busy="true"</c> and
    /// disables the button.
    /// </summary>
    [Parameter] public bool Loading { get; set; }

    /// <summary>
    /// Icon before the text, for example <c>&lt;Icon Source="FeatherIcons.Plus" /&gt;</c> from
    /// <c>Phydelta.Ph4Blazor.Icons</c> (it is a <see cref="RenderFragment"/>: this package does not depend on the icons package).
    /// </summary>
    [Parameter] public RenderFragment? IconStart { get; set; }

    /// <summary>Icon after the text.</summary>
    [Parameter] public RenderFragment? IconEnd { get; set; }

    /// <summary>
    /// Fires on click if the button is neither disabled nor loading. Requires interactivity: in Static SSR
    /// the button (of type <see cref="ButtonType.Button"/> and without <see cref="Href"/>) is rendered disabled.
    /// </summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    private bool IsDisabled => Disabled || Loading || IsDeadInStaticRendering;

    // In Static SSR a <button type="button"> whose only effect is OnClick would do nothing: it is disabled. Links
    // (Href) and form buttons (Submit/Reset) work without interactivity and are left untouched.
    private bool IsDeadInStaticRendering =>
        Href is null && Type == ButtonType.Button && OnClick.HasDelegate && IsStaticRendering;

    private string TypeValue => Type switch
    {
        ButtonType.Button => "button",
        ButtonType.Submit => "submit",
        ButtonType.Reset => "reset",
        _ => throw new ArgumentOutOfRangeException(nameof(Type), Type, null),
    };

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _class = CombineClass(new CssBuilder(StyleProvider.Button(Variant, Color, Size))
            .AddClass(StyleProvider.ButtonPill(), Pill)
            .AddClass(StyleProvider.ButtonBlock(), Block)
            .AddClass("disabled", Href is not null && IsDisabled));
        _style = CombineStyle((string?)null);

        // Without text (icon-only button) the icon needs no spacing.
        var conTexto = ChildContent is not null;
        _iconStartClass = new CssBuilder(Loading ? StyleProvider.Spinner(SpinnerType.Border, size: Size.Small) : null)
            .AddClass(StyleProvider.ButtonIcon(), conTexto)
            .Build();
        _iconEndClass = conTexto ? StyleProvider.ButtonIcon(end: true) : null;
    }

    private Task HandleClickAsync(MouseEventArgs args) => IsDisabled ? Task.CompletedTask : OnClick.InvokeAsync(args);
}
