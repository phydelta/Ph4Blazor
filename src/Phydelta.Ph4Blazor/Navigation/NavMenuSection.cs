using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Main menu section (<see cref="NavMenu"/>): a list of <see cref="NavMenuItem"/> with an
/// optional label above it (for example "Apps", "Pages", "Modules"…; <c>navbar-vertical-label</c>).
/// </summary>
/// <param name="Label">Label of the section, or <see langword="null"/> if it has none (as is usually the case for the first one).</param>
/// <param name="Items">Items of the section.</param>
/// <remarks>
/// In the top menu (<see cref="NavbarTopMenu"/>) each section with a label is a first-level dropdown with
/// its items (for example "Home", "Apps", "Pages"…); the items of a section with no
/// label go directly on the bar.
/// </remarks>
public sealed record NavMenuSection(string? Label, IReadOnlyList<NavMenuItem> Items)
{
    /// <summary>
    /// Icon in front of the label in the top menu (<see cref="NavbarTopMenu"/>); the side menu does not use it.
    /// </summary>
    public RenderFragment? Icon { get; init; }

    /// <summary>
    /// Whether in the top menu the section expands as a <i>mega menu</i> (<c>dropdown-menu-card</c>): one
    /// column per group, with its title and its links. It only has an effect on a section with a label.
    /// </summary>
    public bool MegaMenu { get; init; }

    /// <summary>Section with no label.</summary>
    /// <param name="items">Items of the section.</param>
    public NavMenuSection(IReadOnlyList<NavMenuItem> items)
        : this(null, items)
    {
    }
}
