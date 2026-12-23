using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Column of <see cref="DataTable{TItem}"/> with free content (<see cref="ChildContent"/>, the row in
/// <c>@context</c>): badges, links, action menus… It sorts with <see cref="SortBy"/> and searches in
/// <see cref="SearchValue"/>.
/// </summary>
/// <typeparam name="TItem">Type of the rows (inferred from the table).</typeparam>
/// <example>
/// <code>
/// &lt;TemplateColumn Title="Status" SortBy="@(DataTableSort&lt;Order&gt;.By(p =&gt; p.Status))" SearchValue="p =&gt; p.Status.ToString()"&gt;
///   &lt;Badge Color="@ColorOf(context.Status)"&gt;@context.Status&lt;/Badge&gt;
/// &lt;/TemplateColumn&gt;
/// </code>
/// </example>
public class TemplateColumn<TItem> : DataTableColumn<TItem>
{
    /// <summary>Content of each cell; the row is <c>@context</c>.</summary>
    [Parameter, EditorRequired] public RenderFragment<TItem> ChildContent { get; set; } = default!;

    /// <summary>Sort criterion (<c>DataTableSort&lt;T&gt;.By(x =&gt; x.Date)</c>). Without it, the column does not sort.</summary>
    [Parameter] public DataTableSort<TItem>? SortBy { get; set; }

    /// <summary>
    /// Cell text for the global search and the column filter (in memory). Without it, the column does not take part
    /// in the search.
    /// </summary>
    [Parameter] public Func<TItem, string?>? SearchValue { get; set; }

    /// <inheritdoc />
    internal override DataTableSort<TItem>? SortDefinition => SortBy;

    /// <inheritdoc />
    internal override void RenderCell(RenderTreeBuilder builder, TItem item)
    {
        if (ChildContent is not null)
        {
            builder.AddContent(0, ChildContent, item);
        }
    }

    /// <inheritdoc />
    internal override string? GetSearchText(TItem item) => SearchValue?.Invoke(item);
}
