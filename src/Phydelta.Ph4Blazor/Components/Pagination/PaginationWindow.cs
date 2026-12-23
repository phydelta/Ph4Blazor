namespace Phydelta.Ph4Blazor;

/// <summary>
/// Calculation of the visible pages of a <see cref="Pagination"/>: the ones at the ends, the neighbors of the current
/// one, and ellipses (<see langword="null"/>) for the gaps. The number of items stays constant while there are enough
/// pages, so that the controls do not jump when the page changes.
/// </summary>
internal static class PaginationWindow
{
    /// <summary>Returns the pages (from 1) and ellipses (<see langword="null"/>) to show, in order.</summary>
    /// <param name="current">Current page, already within [1, <paramref name="total"/>].</param>
    /// <param name="total">Number of pages.</param>
    /// <param name="boundary">Fixed pages at each end (0 or more).</param>
    /// <param name="siblings">Pages on each side of the current one (0 or more).</param>
    public static IReadOnlyList<int?> Calculate(int current, int total, int boundary, int siblings)
    {
        boundary = Math.Max(boundary, 0);
        siblings = Math.Max(siblings, 0);
        if (total <= 0)
        {
            return [];
        }

        current = Math.Clamp(current, 1, total);

        // If all fit (ends + neighbors + current + two ellipses), all are shown.
        if (total <= (2 * boundary) + (2 * siblings) + 3)
        {
            return Enumerable.Range(1, total).Select(p => (int?)p).ToList();
        }

        // Fixed-size window: it shifts so as not to overlap the ends.
        var inicio = Math.Max(Math.Min(current - siblings, total - boundary - (2 * siblings) - 1), boundary + 2);
        var fin = Math.Min(Math.Max(current + siblings, boundary + (2 * siblings) + 2), total - boundary - 1);

        var paginas = new List<int?>();
        for (var p = 1; p <= boundary; p++)
        {
            paginas.Add(p);
        }

        // Initial gap: an ellipsis, or the missing page if the gap is a single page.
        paginas.Add(inicio > boundary + 2 ? null : boundary + 1);
        for (var p = inicio; p <= fin; p++)
        {
            paginas.Add(p);
        }

        paginas.Add(fin < total - boundary - 1 ? null : total - boundary);
        for (var p = total - boundary + 1; p <= total; p++)
        {
            paginas.Add(p);
        }

        return paginas;
    }
}
