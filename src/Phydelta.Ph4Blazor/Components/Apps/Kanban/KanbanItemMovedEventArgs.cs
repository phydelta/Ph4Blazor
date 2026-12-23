namespace Phydelta.Ph4Blazor;

/// <summary>Data of <see cref="Kanban{TColumn, TItem}.OnItemMoved"/>: which card, from where and to where.</summary>
/// <typeparam name="TColumn">Type of the columns.</typeparam>
/// <typeparam name="TItem">Type of the cards.</typeparam>
/// <param name="item">The moved card.</param>
/// <param name="fromColumn">Column it comes from.</param>
/// <param name="toColumn">Column it goes to (the same one if it was reordered).</param>
/// <param name="oldIndex">Position in the source column, before the move.</param>
/// <param name="newIndex">Position in the target column, after removing it from the source.</param>
/// <param name="sameColumn">Whether it stays in the same column.</param>
public sealed class KanbanItemMovedEventArgs<TColumn, TItem>(TItem item, TColumn fromColumn, TColumn toColumn, int oldIndex, int newIndex, bool sameColumn)
{
    /// <summary>The moved card.</summary>
    public TItem Item { get; } = item;

    /// <summary>Column the card comes from.</summary>
    public TColumn FromColumn { get; } = fromColumn;

    /// <summary>Column the card goes to (the same as <see cref="FromColumn"/> if it was reordered).</summary>
    public TColumn ToColumn { get; } = toColumn;

    /// <summary>Position of the card in the source column, before the move.</summary>
    public int OldIndex { get; } = oldIndex;

    /// <summary>Position of the card in the target column, after removing it from the source.</summary>
    public int NewIndex { get; } = newIndex;

    /// <summary>Whether the card was reordered within its column.</summary>
    public bool IsSameColumn { get; } = sameColumn;

    /// <summary>
    /// Applies the move to the consumer's collections: removes the card from <paramref name="from"/> at
    /// <see cref="OldIndex"/> and inserts it into <paramref name="to"/> at <see cref="NewIndex"/>. Within the same column,
    /// pass the same collection twice.
    /// </summary>
    /// <param name="from">Cards of <see cref="FromColumn"/>.</param>
    /// <param name="to">Cards of <see cref="ToColumn"/>.</param>
    public void ApplyTo(IList<TItem> from, IList<TItem> to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        from.RemoveAt(OldIndex);
        to.Insert(Math.Clamp(NewIndex, 0, to.Count), Item);
    }
}
