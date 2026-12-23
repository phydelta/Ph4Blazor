namespace Phydelta.Ph4Blazor;

/// <summary>
/// Data of a move of a <see cref="SortableList{TItem}"/>: which item, from which position of which list, and to which
/// one.
/// </summary>
/// <typeparam name="TItem">Type of the items.</typeparam>
/// <remarks>
/// The indexes are the ones the consumer's collection needs to apply the move:
/// <see cref="OldIndex"/> in the source list before removing it, and <see cref="NewIndex"/> in the target list after
/// removing it from the source. Within the same list: <c>lista.RemoveAt(e.OldIndex); lista.Insert(e.NewIndex, e.Item);</c>
/// (<see cref="ApplyTo(IList{TItem})"/>); between lists, <c>origen.RemoveAt(e.OldIndex)</c> and
/// <c>destino.Insert(e.NewIndex, e.Item)</c>.
/// </remarks>
/// <param name="item">The moved item.</param>
/// <param name="oldIndex">Position in the source list.</param>
/// <param name="newIndex">Position in the target list.</param>
/// <param name="fromData">The <see cref="SortableList{TItem}.Data"/> of the source list.</param>
/// <param name="toData">The <see cref="SortableList{TItem}.Data"/> of the target list.</param>
/// <param name="sameList">Whether the source and the target are the same list.</param>
public sealed class SortableEventArgs<TItem>(TItem item, int oldIndex, int newIndex, object? fromData, object? toData, bool sameList)
{
    /// <summary>The moved item.</summary>
    public TItem Item { get; } = item;

    /// <summary>Position of the item in the source list (before the move).</summary>
    public int OldIndex { get; } = oldIndex;

    /// <summary>Position of the item in the target list (after the move).</summary>
    public int NewIndex { get; } = newIndex;

    /// <summary>Data of the consumer of the source list (<see cref="SortableList{TItem}.Data"/>).</summary>
    public object? FromData { get; } = fromData;

    /// <summary>Data of the consumer of the target list (<see cref="SortableList{TItem}.Data"/>).</summary>
    public object? ToData { get; } = toData;

    /// <summary>Whether the item was moved within the same list.</summary>
    public bool IsSameList { get; } = sameList;

    /// <summary>
    /// Applies to <paramref name="list"/> a move within the same list (removes the item from
    /// <see cref="OldIndex"/> and inserts it at <see cref="NewIndex"/>).
    /// </summary>
    /// <param name="list">The collection shown in the list.</param>
    /// <exception cref="InvalidOperationException">If the move is between two lists.</exception>
    public void ApplyTo(IList<TItem> list)
    {
        ArgumentNullException.ThrowIfNull(list);
        if (!IsSameList)
        {
            throw new InvalidOperationException("The move is between two lists: remove the item from the source and insert it into the target.");
        }

        list.RemoveAt(OldIndex);
        list.Insert(Math.Clamp(NewIndex, 0, list.Count), Item);
    }
}
