using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Pagination: <c>&lt;nav aria-label&gt;&lt;ul class="pagination"&gt;</c> with a window of pages around the current one,
/// ellipses, previous/next and, optionally, first/last. It is bound with <c>@bind-CurrentPage</c>.
/// </summary>
/// <remarks>
/// <para><b>Render modes.</b> By default the pages are buttons that notify <see cref="CurrentPageChanged"/>. This
/// requires interactivity: in Static SSR the buttons are rendered disabled, with the current page marked, so as not to
/// leave controls that do nothing. With <see cref="PageHref"/> they are links (<c>&lt;a href&gt;</c>) and work in Static
/// SSR: the target page reads the page number from the URL (for example, with <c>[SupplyParameterFromQuery]</c>). In
/// link mode, <see cref="CurrentPageChanged"/> is not invoked.</para>
/// <para><see cref="PageHref"/> and <see cref="PageLabel"/> are delegates, and the <c>*Content</c> parameters are
/// <see cref="RenderFragment"/>s: they cannot be serialized, so do not apply <c>@rendermode</c> directly to
/// <c>&lt;Pagination&gt;</c>; set the mode on the page or on your own component that contains it.</para>
/// <para>It is a controlled component: it does not change <see cref="CurrentPage"/> by itself; the consumer does it when
/// it receives <see cref="CurrentPageChanged"/> (or the link, in link mode).</para>
/// <para>Accessibility: the current page has <c>aria-current="page"</c>; the controls have an <c>aria-label</c>
/// (<see cref="PreviousLabel"/>…); disabled ones are <c>&lt;button disabled&gt;</c> or links without an <c>href</c>
/// with <c>aria-disabled="true"</c> and <c>tabindex="-1"</c>; the ellipses are hidden from screen readers.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;nav&gt;</c>; the list classes (<c>mb-0</c>…) go in <see cref="ListClass"/>. With
/// <see cref="TotalPages"/> less than 1, it renders nothing.</para>
/// </remarks>
public partial class Pagination
{
    /// <summary>Current page, from 1. Out of range, the first or last page is shown.</summary>
    [Parameter] public int CurrentPage { get; set; } = 1;

    /// <summary>Invoked with the chosen page (button mode). For <c>@bind-CurrentPage</c>.</summary>
    [Parameter] public EventCallback<int> CurrentPageChanged { get; set; }

    /// <summary>Total number of pages.</summary>
    [Parameter, EditorRequired] public int TotalPages { get; set; }

    /// <summary>
    /// Link mode: URL of each page (<c>p =&gt; $"/products?page={p}"</c>). The pages are rendered as
    /// <c>&lt;a href&gt;</c>, and the component works in Static SSR.
    /// </summary>
    [Parameter] public Func<int, string>? PageHref { get; set; }

    /// <summary>Pages always shown at the start and at the end (default 1).</summary>
    [Parameter] public int BoundaryCount { get; set; } = 1;

    /// <summary>Pages shown on each side of the current one (default 1).</summary>
    [Parameter] public int SiblingCount { get; set; } = 1;

    /// <summary>Shows the previous and next page buttons (default yes).</summary>
    [Parameter] public bool ShowPreviousNext { get; set; } = true;

    /// <summary>Shows the first and last page buttons (default no).</summary>
    [Parameter] public bool ShowFirstLast { get; set; }

    /// <summary>Size (<c>pagination-sm</c>, <c>pagination-lg</c>).</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>Horizontal alignment.</summary>
    [Parameter] public Alignment Alignment { get; set; }

    /// <summary>Accessible name of the <c>&lt;nav&gt;</c>. If not set, the localized text (<see cref="Ph4TextKeys.PaginationAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Accessible name of the previous page button. If not set, the localized text (<see cref="Ph4TextKeys.PaginationPrevious"/>).</summary>
    [Parameter] public string? PreviousLabel { get; set; }

    /// <summary>Accessible name of the next page button. If not set, the localized text (<see cref="Ph4TextKeys.PaginationNext"/>).</summary>
    [Parameter] public string? NextLabel { get; set; }

    /// <summary>Accessible name of the first page button. If not set, the localized text (<see cref="Ph4TextKeys.PaginationFirst"/>).</summary>
    [Parameter] public string? FirstLabel { get; set; }

    /// <summary>Accessible name of the last page button. If not set, the localized text (<see cref="Ph4TextKeys.PaginationLast"/>).</summary>
    [Parameter] public string? LastLabel { get; set; }

    /// <summary>
    /// Accessible name of each page (default: the localized text <see cref="Ph4TextKeys.PaginationPage"/>:
    /// "Page N"); <see langword="null"/> to use only the number.
    /// </summary>
    [Parameter] public Func<int, string>? PageLabel { get; set; }

    /// <summary>Content of the previous page button (default: a chevron).</summary>
    [Parameter] public RenderFragment? PreviousContent { get; set; }

    /// <summary>Content of the next page button (default: a chevron).</summary>
    [Parameter] public RenderFragment? NextContent { get; set; }

    /// <summary>Content of the first page button (default: a double chevron).</summary>
    [Parameter] public RenderFragment? FirstContent { get; set; }

    /// <summary>Content of the last page button (default: a double chevron).</summary>
    [Parameter] public RenderFragment? LastContent { get; set; }

    /// <summary>Text of the ellipses (default "…").</summary>
    [Parameter] public string EllipsisText { get; set; } = "…";

    /// <summary>Additional classes of the <c>&lt;ul class="pagination"&gt;</c> list.</summary>
    [Parameter] public string? ListClass { get; set; }

    /// <summary>Creates the pagination with the localized accessible name of each page.</summary>
    public Pagination() => PageLabel = p => FormatText(Ph4TextKeys.PaginationPage, p);

    private int PaginaActual => Math.Clamp(CurrentPage, 1, Math.Max(TotalPages, 1));

    /// <summary>
    /// Goes to the given page: if it is in range and is not the current one, it invokes <see cref="CurrentPageChanged"/>.
    /// </summary>
    /// <param name="page">Target page, from 1.</param>
    public Task GoToPageAsync(int page) =>
        page < 1 || page > TotalPages || page == PaginaActual
            ? Task.CompletedTask
            : CurrentPageChanged.InvokeAsync(page);
}
