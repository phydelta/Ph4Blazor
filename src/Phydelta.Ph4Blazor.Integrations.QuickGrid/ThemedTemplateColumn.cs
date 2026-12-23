using System.Globalization;
using Microsoft.AspNetCore.Components;
using QG = Microsoft.AspNetCore.Components.QuickGrid;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// QuickGrid's <see cref="QG.TemplateColumn{TGridItem}"/> (same parameters: <c>ChildContent</c> with <c>context</c> = the row,
/// <c>SortBy</c> with <see cref="QG.GridSort{TGridItem}"/>, <c>Title</c>, <c>Align</c>, <c>ColumnOptions</c>…) with
/// Ph4Blazor's header: a localized options button, a sortable title that is a link with the order in the URL (it also sorts
/// in Static SSR, as in QuickGrid 11) and, in Static SSR, no options button.
/// </summary>
/// <remarks>
/// It has a different name from <c>TemplateColumn</c> because <c>Ph4Blazor</c> already has a <c>TemplateColumn</c> (the one of
/// <c>DataTable</c>): with both namespaces imported, <c>&lt;TemplateColumn&gt;</c> is ambiguous (RZ9985).
/// </remarks>
/// <typeparam name="TGridItem">Type of each row.</typeparam>
public class ThemedTemplateColumn<TGridItem> : QG.TemplateColumn<TGridItem>
{
    /// <summary>Creates the column with the theme's header.</summary>
    public ThemedTemplateColumn() =>
        HeaderContent = builder => ThemedColumnHeader.Render(builder, this, Sortable ?? SortBy is not null,
            interactive: AssignedRenderMode is not null || RendererInfo.IsInteractive, Services, CascadedCulture);

    [Inject] private IServiceProvider Services { get; set; } = default!;

    [CascadingParameter(Name = Ph4Culture.CascadingValueName)]
    private CultureInfo? CascadedCulture { get; set; }
}
