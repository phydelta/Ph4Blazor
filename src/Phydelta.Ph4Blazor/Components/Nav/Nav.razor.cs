using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Navigation (<c>nav</c>): a <c>&lt;ul&gt;</c> list of <see cref="NavItem"/> styled as links, tabs,
/// pills, underline or segmented (<see cref="NavVariant"/>), in a row or in a column.
/// </summary>
/// <example>
/// <code>
/// &lt;nav aria-label="Sections"&gt;
///   &lt;Nav Variant="NavVariant.Pills" Fill="NavFill.Justified"&gt;
///     &lt;NavItem Href="orders" Match="NavLinkMatch.Prefix"&gt;Orders&lt;/NavItem&gt;
///     &lt;NavItem Href="customers" Match="NavLinkMatch.Prefix"&gt;Customers&lt;/NavItem&gt;
///     &lt;NavItem Disabled="true"&gt;Reports&lt;/NavItem&gt;
///   &lt;/Nav&gt;
/// &lt;/nav&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>It is navigation, not tabs: to show panels with the ARIA tabs pattern, use <see cref="Tabs"/>.
/// If it is the main navigation of an area, wrap it in a <c>&lt;nav aria-label="…"&gt;</c>.</para>
/// <para>Works in all render modes, including Static SSR (items with <see cref="NavItem.Href"/> are normal links).</para>
/// </remarks>
public partial class Nav
{
    /// <summary>The <see cref="NavItem"/>s of the navigation.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Style (default <see cref="NavVariant.Default"/>: links without decoration).</summary>
    [Parameter] public NavVariant Variant { get; set; }

    /// <summary>Items in a column (<c>flex-column</c>).</summary>
    [Parameter] public bool Vertical { get; set; }

    /// <summary>Distribution of the width among the items (<c>nav-fill</c>, <c>nav-justified</c>).</summary>
    [Parameter] public NavFill Fill { get; set; }
}
