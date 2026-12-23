using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Button that opens and closes the menu of a <see cref="Dropdown"/>: a <c>&lt;button&gt;</c> with the classes of
/// <see cref="Button"/> and <c>dropdown-toggle</c>, or a link (<c>&lt;a role="button"&gt;</c>) with
/// <see cref="Href"/>. With <see cref="Split"/> it is the arrow of a split button.
/// </summary>
/// <example>
/// <code>
/// &lt;Dropdown Group="true"&gt;
///   &lt;Button&gt;Save&lt;/Button&gt;
///   &lt;DropdownToggle Split="true" /&gt;
///   &lt;DropdownMenu&gt;…&lt;/DropdownMenu&gt;
/// &lt;/Dropdown&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Requires interactivity to open the menu. In <b>Static SSR</b> (see <c>docs/render-modes.md</c>) the
/// menu cannot open and a dead control is not left: without <see cref="Href"/> the button is rendered
/// <b>disabled</b>; with <see cref="Href"/> it is a normal link that navigates to that address (the alternative without
/// events). In both cases <c>aria-haspopup</c> and <c>aria-expanded</c> are omitted: there is no menu to expand.
/// In the <b>prerendering</b> of an interactive mode the markup is the same as interactive (enabled and with the
/// ARIA attributes) and clicking works as soon as interactivity starts; with interactivity the link does not
/// navigate.</para>
/// <para>Accessibility: <c>aria-haspopup="true"</c>, <c>aria-expanded</c> and an <c>id</c> (that of
/// <see cref="Ph4ComponentBase.Id"/> or a generated one) that the menu's <c>aria-labelledby</c> points to. Arrow
/// down/up opens the menu and focuses its first/last item.</para>
/// </remarks>
public partial class DropdownToggle : IDisposable
{
    private string? _class;
    private string? _style;

    /// <summary>Button text. In a split button without text, <see cref="SplitLabel"/> is used (hidden from view).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Appearance of the button: that of <see cref="Button"/> (by default, with <see cref="Variant"/>, <see cref="Color"/> and
    /// <see cref="Size"/>), a navigation link (<c>nav-link</c>, the icons of the top bar) or a button without
    /// color.
    /// </summary>
    [Parameter] public DropdownToggleAppearance Appearance { get; set; }

    /// <summary>Visual variant (default <see cref="ButtonVariant.Solid"/>).</summary>
    [Parameter] public ButtonVariant Variant { get; set; }

    /// <summary>Theme color (default <see cref="Color.Primary"/>).</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Size (<c>btn-sm</c>, <c>btn-lg</c>).</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>Split button (<c>dropdown-toggle-split</c>): only the arrow, next to an action button in a <see cref="Dropdown.Group"/>.</summary>
    [Parameter] public bool Split { get; set; }

    /// <summary>Text for screen readers of a split button without <see cref="ChildContent"/>. Without a value, the localized text (<see cref="Ph4TextKeys.DropdownSplitLabel"/>).</summary>
    [Parameter] public string? SplitLabel { get; set; }

    /// <summary>Shows the arrow (default); without it, uses <c>dropdown-caret-none</c> (Ph4Blazor extension).</summary>
    [Parameter] public bool Caret { get; set; } = true;

    /// <summary>
    /// If given, the button is a link (<c>&lt;a role="button"&gt;</c>). With interactivity it does not navigate: it opens the
    /// menu. In Static SSR (and in prerendering, until interactivity starts) it navigates to this address.
    /// </summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Disables the button: it does not open the menu.</summary>
    [Parameter] public bool Disabled { get; set; }

    [CascadingParameter] private Dropdown? CascadedParent { get; set; }

    internal Dropdown Parent => CascadedParent
        ?? throw new InvalidOperationException($"{nameof(DropdownToggle)} must be inside a {nameof(Dropdown)}.");

    /// <summary>Button element (positioning reference and focus target when closing).</summary>
    internal ElementReference Element { get; private set; }

    // In Static SSR the menu never opens: it is not announced as a dropdown (docs/render-modes.md).
    private string? Expanded => IsStaticRendering ? null : Parent.IsOpen ? "true" : "false";

    private string? HasPopup => IsStaticRendering ? null : "true";

    // Static SSR without Href: the click would do nothing.
    private bool IsDisabled => Disabled || (Href is null && IsStaticRendering);

    /// <inheritdoc />
    protected override void OnInitialized() => Parent.Register(this);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _class = CombineClass(new CssBuilder(StyleProvider.DropdownToggleButton(Appearance, Variant, Color, Size))
            .AddClass(StyleProvider.DropdownToggle(Split, Caret))
            .AddClass("show", Parent.IsOpen)
            .AddClass("disabled", Href is not null && Disabled));
        _style = CombineStyle((string?)null);
    }

    private Task OnClickAsync(MouseEventArgs args) => Disabled ? Task.CompletedTask : Parent.ToggleAsync();

    private Task OnKeyDownAsync(KeyboardEventArgs args) => Disabled
        ? Task.CompletedTask
        : args.Key switch
        {
            "ArrowDown" => Parent.OpenWithKeyboardAsync(last: false),
            "ArrowUp" => Parent.OpenWithKeyboardAsync(last: true),
            _ => Task.CompletedTask,
        };

    /// <inheritdoc />
    public void Dispose()
    {
        CascadedParent?.Unregister(this);
        GC.SuppressFinalize(this);
    }
}
