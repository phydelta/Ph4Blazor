using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Menu of a <see cref="Dropdown"/> (<c>dropdown-menu</c>): it is shown (<c>show</c>) while open, and Floating UI
/// positions it next to the <see cref="DropdownToggle"/>.
/// </summary>
/// <remarks>
/// <para>The content is always rendered (hidden while the menu is closed), including in Static SSR.</para>
/// <para>Alignment: <see cref="Alignment"/> (<c>dropdown-menu-end</c>) and, optionally, another from a breakpoint
/// (<see cref="ResponsiveAlignment"/>, <c>dropdown-menu-lg-end</c>…). Only applies to menus that open up or down; those
/// of <see cref="Placement.Start"/>/<see cref="Placement.End"/> align with the
/// top edge of the button, as in Bootstrap.</para>
/// <para>Accessibility: <c>role="menu"</c> and <c>aria-labelledby</c> with the button's id. For a menu that is not a
/// list of actions (a form, text), pass another <c>role</c> (or <c>aria-labelledby</c>) as an attribute.</para>
/// </remarks>
public partial class DropdownMenu : IDisposable
{
    private string? _class;
    private string? _style;

    /// <summary>Items of the menu.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Alignment with the button (default <see cref="Alignment.Start"/>). <see cref="Alignment.Center"/> is not available
    /// (<see cref="ArgumentOutOfRangeException"/>).
    /// </summary>
    [Parameter] public Alignment Alignment { get; set; }

    /// <summary>
    /// Alignment from <see cref="ResponsiveBreakpoint"/> up (<c>dropdown-menu-lg-end</c>); below that <see cref="Alignment"/>
    /// is used. <see langword="null"/> (default): the same at all sizes.
    /// </summary>
    [Parameter] public Alignment? ResponsiveAlignment { get; set; }

    /// <summary>Breakpoint of <see cref="ResponsiveAlignment"/> (default <see cref="Breakpoint.Large"/>).</summary>
    [Parameter] public Breakpoint ResponsiveBreakpoint { get; set; } = Breakpoint.Large;

    [CascadingParameter] private Dropdown? CascadedParent { get; set; }

    internal Dropdown Parent => CascadedParent
        ?? throw new InvalidOperationException($"{nameof(DropdownMenu)} must be inside a {nameof(Dropdown)}.");

    /// <summary>Menu element (the floating one that is positioned).</summary>
    internal ElementReference Element { get; private set; }

    /// <inheritdoc />
    protected override void OnInitialized() => Parent.Register(this);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _class = CombineClass(new CssBuilder(StyleProvider.DropdownMenu(Alignment, ResponsiveAlignment, ResponsiveBreakpoint))
            .AddClass("show", Parent.IsOpen));
        _style = CombineStyle((string?)null);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        CascadedParent?.Unregister(this);
        GC.SuppressFinalize(this);
    }
}
