using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of a <see cref="Breadcrumb"/>: <c>&lt;li class="breadcrumb-item"&gt;</c> with a link, or with text
/// if it is the current page (<see cref="Active"/>, <c>aria-current="page"</c>).
/// </summary>
/// <remarks>Works in all render modes, including Static SSR.</remarks>
public partial class BreadcrumbItem
{
    /// <summary>Item text.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Link URL; without it (or if it is <see cref="Active"/>), the item is text.</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Is the current page: no link, with <c>active</c> and <c>aria-current="page"</c>.</summary>
    [Parameter] public bool Active { get; set; }
}
