using System.Globalization;
using Microsoft.AspNetCore.Components;
using QG = Microsoft.AspNetCore.Components.QuickGrid;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// QuickGrid's <see cref="QG.PropertyColumn{TGridItem, TProp}"/> (same parameters: <c>Property</c>, <c>Format</c>,
/// <c>Title</c>, <c>Sortable</c>, <c>Align</c>, <c>ColumnOptions</c>, <c>InitialSortDirection</c>, <c>IsDefaultSortColumn</c>…)
/// with Ph4Blazor's header: a localized options button ("{0} column options" (es: "Opciones de la columna {0}")), a
/// sortable title that is a link with the order in the URL (it also sorts in Static SSR, as in QuickGrid 11) and, in
/// Static SSR, no options button, so as not to leave controls that do nothing.
/// </summary>
/// <remarks>
/// It has a different name from <c>PropertyColumn</c> because <c>Ph4Blazor</c> already has a <c>PropertyColumn</c> (the one of
/// <c>DataTable</c>): with both namespaces imported, <c>&lt;PropertyColumn&gt;</c> is ambiguous (RZ9985). With
/// <c>HeaderTemplate</c>, the header is the template's.
/// </remarks>
/// <typeparam name="TGridItem">Type of each row.</typeparam>
/// <typeparam name="TProp">Type of the property.</typeparam>
public class ThemedPropertyColumn<TGridItem, TProp> : QG.PropertyColumn<TGridItem, TProp>
{
    /// <summary>Creates the column with the theme's header.</summary>
    public ThemedPropertyColumn() =>
        HeaderContent = builder => ThemedColumnHeader.Render(builder, this, Sortable ?? false,
            interactive: AssignedRenderMode is not null || RendererInfo.IsInteractive, Services, CascadedCulture);

    [Inject] private IServiceProvider Services { get; set; } = default!;

    [CascadingParameter(Name = Ph4Culture.CascadingValueName)]
    private CultureInfo? CascadedCulture { get; set; }
}
