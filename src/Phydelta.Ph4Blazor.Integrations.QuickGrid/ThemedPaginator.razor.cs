using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor.Integrations.QuickGrid;

/// <summary>
/// QuickGrid's paginator with the theme's look: the summary "1 to 10 of 93 items" (es: "1 a 10 de 93 elementos") and
/// Ph4Blazor's <see cref="Pagination"/> (numbered pages, previous/next, and first/last) over a <see cref="PaginationState"/>,
/// instead of QuickGrid's <c>Paginator</c>.
/// </summary>
/// <remarks>
/// <para>It is bound to the same <see cref="PaginationState"/> as the grid (<c>Pagination="state"</c> in
/// <see cref="ThemedQuickGrid{TGridItem}"/> or in <c>QuickGrid</c>): it does not paint anything until the grid has loaded
/// the total. It is repainted when the total changes (<see cref="PaginationState.TotalItemCountChanged"/>) and when the page
/// is changed from it; if another interface changes the page, the component that contains it is repainted.</para>
/// <para><b>Page in the URL.</b> As QuickGrid 11's <c>Paginator</c>, the pages are links that put the page in the URL
/// (<see cref="QueryParameterName"/>: the grid's, from 1 and without a parameter on the first page) and the
/// component reads it from there, so it also pages in Static SSR. With QuickGrid's switch
/// <c>EnableUrlBasedQuickGridNavigationAndSorting</c> turned off, the pages are buttons that only work with
/// interactivity.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and the additional attributes go to the
/// container. Texts: <see cref="Ph4TextKeys.DataTableInfo"/> and those of <see cref="Pagination"/>.</para>
/// </remarks>
public partial class ThemedPaginator
{
    private PaginationState? _suscrito;

    /// <summary>State of the pagination, the same as the grid's.</summary>
    [Parameter, EditorRequired] public PaginationState State { get; set; } = default!;

    /// <summary>Replaces the summary; <c>context</c> is the <see cref="PaginationState"/>.</summary>
    [Parameter] public RenderFragment<PaginationState>? SummaryTemplate { get; set; }

    /// <summary>Shows the summary (by default, yes).</summary>
    [Parameter] public bool ShowSummary { get; set; } = true;

    /// <summary>First and last page buttons (by default, yes, as in QuickGrid's <c>Paginator</c>).</summary>
    [Parameter] public bool ShowFirstLast { get; set; } = true;

    /// <summary>Previous and next buttons (by default, yes).</summary>
    [Parameter] public bool ShowPreviousNext { get; set; } = true;

    /// <summary>Fixed pages at the start and at the end (<see cref="Pagination.BoundaryCount"/>).</summary>
    [Parameter] public int BoundaryCount { get; set; } = 1;

    /// <summary>Pages on each side of the current one (<see cref="Pagination.SiblingCount"/>).</summary>
    [Parameter] public int SiblingCount { get; set; } = 1;

    /// <summary>Size of the pagination.</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>Alignment of the pagination within its list.</summary>
    [Parameter] public Alignment Alignment { get; set; }

    /// <summary>Accessible name of the <c>&lt;nav&gt;</c>. Without a value, the localized one ("Pagination" (es: "Paginación")).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>
    /// Name of the query parameter with the page. Without a value, the one of the <see cref="ThemedQuickGrid{TGridItem}"/> with
    /// this <see cref="State"/> (its <c>QueryParameterNameOptions.Page</c>) or <c>page</c>. Give it with QuickGrid's original
    /// grid when it has its own <c>QueryParameterNameOptions</c>.
    /// </summary>
    [Parameter] public string? QueryParameterName { get; set; }

    private string NombreDeLaPagina => QueryParameterName ?? QuickGridUrls.PageNameOf(State) ?? "page";

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    // No rows, no pages (LastPageIndex is 0 also with TotalItemCount = 0).
    private int TotalPages => State.TotalItemCount > 0 && State.LastPageIndex is { } ultima ? ultima + 1 : 0;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (QuickGridUrls.Enabled)
        {
            Navigation.LocationChanged += AlCambiarLaUrl;
        }
    }

    /// <inheritdoc />
    protected override Task OnParametersSetAsync()
    {
        ArgumentNullException.ThrowIfNull(State);
        if (!ReferenceEquals(State, _suscrito))
        {
            if (_suscrito is not null)
            {
                _suscrito.TotalItemCountChanged -= AlCambiarElTotal;
            }

            _suscrito = State;
            _suscrito.TotalItemCountChanged += AlCambiarElTotal;
        }

        // The page from the URL, as Paginator.OnParametersSetAsync does: this way it also pages in Static SSR.
        return QuickGridUrls.Enabled ? IrALaPaginaDeLaUrlAsync() : Task.CompletedTask;
    }

    /// <summary>
    /// Goes to the indicated page, from 1 (out of range, it does nothing). With the page in the URL, it navigates to the
    /// page's URL.
    /// </summary>
    /// <param name="page">Target page, from 1.</param>
    public Task GoToPageAsync(int page)
    {
        if (page < 1 || page > TotalPages || page == State.CurrentPageIndex + 1)
        {
            return Task.CompletedTask;
        }

        if (QuickGridUrls.Enabled)
        {
            Navigation.NavigateTo(PageUrl(page));
            return Task.CompletedTask;
        }

        return State.SetCurrentPageIndexAsync(page - 1);
    }

    private string PageUrl(int page) => QuickGridUrls.PageUrl(Navigation, NombreDeLaPagina, page);

    private Task IrALaPaginaDeLaUrlAsync()
    {
        var indice = QuickGridUrls.PageIndex(Navigation, NombreDeLaPagina);
        return indice == State.CurrentPageIndex ? Task.CompletedTask : State.SetCurrentPageIndexAsync(indice);
    }

    private void AlCambiarLaUrl(object? sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e) =>
        _ = InvokeAsync(async () =>
        {
            await IrALaPaginaDeLaUrlAsync();
            StateHasChanged();
        });

    private string Summary(int total)
    {
        var primera = total == 0 ? 0 : (State.CurrentPageIndex * State.ItemsPerPage) + 1;
        var ultima = Math.Min(total, (State.CurrentPageIndex + 1) * State.ItemsPerPage);
        return FormatText(Ph4TextKeys.DataTableInfo, primera, ultima, total);
    }

    private void AlCambiarElTotal(object? sender, int? total) => _ = InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    public void Dispose()
    {
        Navigation.LocationChanged -= AlCambiarLaUrl;
        if (_suscrito is not null)
        {
            _suscrito.TotalItemCountChanged -= AlCambiarElTotal;
            _suscrito = null;
        }

        GC.SuppressFinalize(this);
    }
}
