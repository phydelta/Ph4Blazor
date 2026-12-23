using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// Sort and page in the URL, as in QuickGrid 11 (<c>QueryParameterNameOptions</c>): same parameter names, same format
/// (<c>sort</c> = column title, <c>direction</c> = <c>asc</c>/<c>desc</c>, <c>page</c> from 1 and without a parameter on the first one)
/// and the same switch to turn it off.
/// </summary>
internal static class QuickGridUrls
{
    // QuickGrid's switch (QuickGridFeatureFlags is internal): on unless the application turns it off with
    // <RuntimeHostConfigurationOption Include="…EnableUrlBasedQuickGridNavigationAndSorting" Value="false" />.
    internal const string SwitchName = "Microsoft.AspNetCore.Components.QuickGrid.EnableUrlBasedQuickGridNavigationAndSorting";

    /// <summary>
    /// Whether QuickGrid keeps the sort and the page in the URL (by default, yes). It is read once, as QuickGrid does: changing the
    /// switch at run time would not affect QuickGrid and would leave the headers and the paginator out of sync.
    /// </summary>
    internal static readonly bool Enabled = !AppContext.TryGetSwitch(SwitchName, out var activo) || activo;

    /// <summary>
    /// URL that sorts by <paramref name="column"/>: ascending unless it is already sorted that way, as
    /// <c>QuickGrid.GetSortUrl</c> does. The current order is the one in the URL or, without one there, that of the default column.
    /// </summary>
    internal static string SortUrl<TGridItem>(NavigationManager navigation, ColumnBase<TGridItem> column)
    {
        var nombres = column.Grid.QueryParameterNameOptions;
        var query = Query(navigation);
        var yaAscendente = query.TryGetValue(nombres.Sort, out var titulo) && query.TryGetValue(nombres.Direction, out var direccion)
            && (EsAscendente(direccion) || EsDescendente(direccion))
            ? titulo == column.Title && EsAscendente(direccion)
            : AscendentePorDefecto(column);

        return navigation.GetUriWithQueryParameters(new Dictionary<string, object?>
        {
            [nombres.Sort] = column.Title,
            [nombres.Direction] = yaAscendente ? "desc" : "asc",
        });

        static bool EsAscendente(string direccion) => direccion.Equals("asc", StringComparison.OrdinalIgnoreCase);
        static bool EsDescendente(string direccion) => direccion.Equals("desc", StringComparison.OrdinalIgnoreCase);
        static bool AscendentePorDefecto(ColumnBase<TGridItem> column) =>
            column.IsDefaultSortColumn && column.InitialSortDirection != SortDirection.Descending;
    }

    /// <summary>URL of page <paramref name="page"/> (from 1), as <c>Paginator.GetPageUrl</c> does.</summary>
    internal static string PageUrl(NavigationManager navigation, string queryName, int page) =>
        navigation.GetUriWithQueryParameter(queryName, page <= 1 ? null : page);

    // Page parameter name of each PaginationState: ThemedQuickGrid registers it with its
    // QueryParameterNameOptions.Page (PaginationState.QueryName is internal) and ThemedPaginator reads it.
    private static readonly ConditionalWeakTable<PaginationState, string> PageNames = new();

    internal static void RegisterPageName(PaginationState state, string name) => PageNames.AddOrUpdate(state, name);

    internal static string? PageNameOf(PaginationState state) => PageNames.TryGetValue(state, out var nombre) ? nombre : null;

    /// <summary>Page index (from 0) in the URL, or 0.</summary>
    internal static int PageIndex(NavigationManager navigation, string queryName) =>
        Query(navigation).TryGetValue(queryName, out var valor) && int.TryParse(valor, out var pagina) && pagina > 0
            ? pagina - 1
            : 0;

    private static Dictionary<string, string> Query(NavigationManager navigation)
    {
        var resultado = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var query = navigation.ToAbsoluteUri(navigation.Uri).Query.TrimStart('?');
        foreach (var par in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var igual = par.IndexOf('=');
            var clave = Uri.UnescapeDataString((igual < 0 ? par : par[..igual]).Replace('+', ' '));
            var valor = igual < 0 ? "" : Uri.UnescapeDataString(par[(igual + 1)..].Replace('+', ' '));
            resultado.TryAdd(clave, valor);
        }

        return resultado;
    }
}
