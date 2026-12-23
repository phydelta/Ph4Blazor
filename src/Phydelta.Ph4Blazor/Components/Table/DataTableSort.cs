using System.Globalization;
using System.Linq.Expressions;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Sort criterion of a column of <see cref="DataTable{TItem}"/>: one or several keys (<see cref="By{TKey}"/>,
/// <see cref="ThenBy{TKey}"/>). With expressions, the same criterion sorts in memory and is translated into the query of an
/// <see cref="IQueryable{T}"/> (for example, from Entity Framework).
/// </summary>
/// <typeparam name="TItem">Type of the rows.</typeparam>
/// <example>
/// <code>
/// &lt;TemplateColumn Title="Client" SortBy="@(DataTableSort&lt;Order&gt;.By(p =&gt; p.Client.LastName).ThenBy(p =&gt; p.Client.FirstName))"&gt;
///   @context.Client.LastName, @context.Client.FirstName
/// &lt;/TemplateColumn&gt;
/// </code>
/// </example>
public sealed class DataTableSort<TItem>
{
    private readonly List<SortKey> _keys;

    private DataTableSort(List<SortKey> keys) => _keys = keys;

    /// <summary>Sorts by the key returned by <paramref name="keySelector"/>.</summary>
    /// <param name="keySelector">Key expression (a property or a calculation the query provider can translate).</param>
    public static DataTableSort<TItem> By<TKey>(Expression<Func<TItem, TKey>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        return new DataTableSort<TItem>([new SortKey<TKey>(keySelector)]);
    }

    /// <summary>Adds a key to break ties of the previous ones (in the same direction).</summary>
    /// <param name="keySelector">Key expression.</param>
    /// <returns>A new criterion; this one does not change.</returns>
    public DataTableSort<TItem> ThenBy<TKey>(Expression<Func<TItem, TKey>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        return new DataTableSort<TItem>([.. _keys, new SortKey<TKey>(keySelector)]);
    }

    // Compares two rows in memory: texts with the culture and ignoring case (as list.js does, which sorts "natural"
    // without distinguishing case); the rest with their default comparer. Nulls go first in ascending order.
    internal int Compare(TItem x, TItem y, CultureInfo culture)
    {
        foreach (var key in _keys)
        {
            var result = key.Compare(x, y, culture);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }

    // Applies the criterion to a query: OrderBy/OrderByDescending if it is the first, ThenBy… if not.
    internal IOrderedQueryable<TItem> Apply(IQueryable<TItem> source, bool descending, bool first)
    {
        var result = _keys[0].Apply(source, descending, first);
        for (var i = 1; i < _keys.Count; i++)
        {
            result = _keys[i].Apply(result, descending, first: false);
        }

        return result;
    }

    private abstract class SortKey
    {
        public abstract int Compare(TItem x, TItem y, CultureInfo culture);

        public abstract IOrderedQueryable<TItem> Apply(IQueryable<TItem> source, bool descending, bool first);
    }

    private sealed class SortKey<TKey>(Expression<Func<TItem, TKey>> expression) : SortKey
    {
        private readonly Func<TItem, TKey> _compiled = expression.Compile();

        public override int Compare(TItem x, TItem y, CultureInfo culture)
        {
            var a = _compiled(x);
            var b = _compiled(y);
            return a is string sa && b is string sb
                ? culture.CompareInfo.Compare(sa, sb, CompareOptions.IgnoreCase)
                : Comparer<TKey>.Default.Compare(a, b);
        }

        public override IOrderedQueryable<TItem> Apply(IQueryable<TItem> source, bool descending, bool first) =>
            first
                ? descending ? source.OrderByDescending(expression) : source.OrderBy(expression)
                : descending ? ((IOrderedQueryable<TItem>)source).ThenByDescending(expression) : ((IOrderedQueryable<TItem>)source).ThenBy(expression);
    }
}
