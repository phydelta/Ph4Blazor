using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of the application's main menu (<see cref="NavMenu"/>): a link (<see cref="Href"/>), a group with
/// <see cref="Children"/>, or both. It is rendered by the layout's navbars (<see cref="Ph4Layout"/>).
/// </summary>
/// <remarks>
/// <para>Immutable: it is built with an object initializer. Groups can be nested (for example three
/// levels in the side menu).</para>
/// <para>The active item is decided by <see cref="NavMenu.FindActivePath(string, string)"/> according to the current URL and
/// <see cref="Match"/>; its ancestors form the active path, and the navbars expand the groups that
/// contain it.</para>
/// </remarks>
/// <example>
/// <code>
/// new NavMenuItem
/// {
///     Title = "Comercio",
///     Icon = @&lt;Icon Source="FeatherIcons.ShoppingCart" /&gt;,
///     Children =
///     [
///         new() { Title = "Productos", Href = "comercio/productos" },
///         new() { Title = "Pedidos", Href = "comercio/pedidos", Badge = "nuevo" },
///     ],
/// }
/// </code>
/// </example>
public sealed class NavMenuItem
{
    /// <summary>Text of the item.</summary>
    public required string Title { get; init; }

    /// <summary>
    /// URL of the link, relative to the application base (<c>"comercio/pedidos"</c>) or absolute. Without it the
    /// item only groups <see cref="Children"/>.
    /// </summary>
    public string? Href { get; init; }

    /// <summary>
    /// How <see cref="Href"/> is compared with the current URL to mark it active, as in <see cref="NavLink"/>:
    /// <see cref="NavLinkMatch.Prefix"/> (default: the path starts with it) or <see cref="NavLinkMatch.All"/> (the
    /// whole path; use it for the home page).
    /// </summary>
    public NavLinkMatch Match { get; init; } = NavLinkMatch.Prefix;

    /// <summary>Icon in front of the text (for example <c>@&lt;Icon Source="FeatherIcons.Home" /&gt;</c>).</summary>
    public RenderFragment? Icon { get; init; }

    /// <summary>Text of a badge after the title (<c>"new"</c>, <c>"3"</c>…).</summary>
    public string? Badge { get; init; }

    /// <summary>Color of the badge (<see cref="Badge"/>); default <see cref="Color.Warning"/>.</summary>
    public Color BadgeColor { get; init; } = Color.Warning;

    /// <summary>Target of the link (<c>_blank</c>…).</summary>
    public string? Target { get; init; }

    /// <summary>Disabled item: it is shown without a link and is never active.</summary>
    public bool Disabled { get; init; }

    /// <summary>Child items: the item is an expandable group.</summary>
    public IReadOnlyList<NavMenuItem> Children { get; init; } = [];

    /// <summary>
    /// Whether in the top menu (<see cref="NavbarTopMenu"/>) the group expands as a <i>mega menu</i>: one column
    /// for each child that is itself a group. It only has an effect on a first-level group of a section with no
    /// label (for sections with a label, see <see cref="NavMenuSection.MegaMenu"/>).
    /// </summary>
    public bool MegaMenu { get; init; }

    /// <summary>Whether it has <see cref="Children"/>.</summary>
    public bool HasChildren => Children.Count > 0;
}
