namespace Phydelta.Ph4Blazor;

/// <summary>
/// Live sortable lists and the drag in progress (#33). Scoped (one per circuit, tab or request): this way two
/// <see cref="SortableList{TItem}"/> with the same <see cref="SortableList{TItem}.Group"/> find each other to pass
/// items between them. Only one drag can be in progress at a time.
/// </summary>
internal sealed class SortableRegistry
{
    private readonly List<ISortableList> _lists = [];

    /// <summary>The drag in progress (with the pointer or the keyboard), or <see langword="null"/>.</summary>
    public SortableDrag? Active { get; set; }

    public void Add(ISortableList list)
    {
        if (!_lists.Contains(list))
        {
            _lists.Add(list);
        }
    }

    public void Remove(ISortableList list) => _lists.Remove(list);

    public ISortableList? Find(string? listId) =>
        listId is null ? null : _lists.Find(l => string.Equals(l.ListId, listId, StringComparison.Ordinal));

    /// <summary>Lists of a group, in the order they were created (the page's order).</summary>
    public IReadOnlyList<ISortableList> InGroup(string group) =>
        [.. _lists.Where(l => string.Equals(l.Group, group, StringComparison.Ordinal))];
}

/// <summary>What the registry needs from a list, without its item type.</summary>
internal interface ISortableList
{
    string ListId { get; }

    string? Group { get; }

    bool Disabled { get; }

    /// <summary>Repaints the list (the drag has changed).</summary>
    void Refresh();
}

/// <summary>A drag: from which list and position the item leaves, and where it would fall now.</summary>
internal abstract class SortableDrag(ISortableList source, int sourceIndex, bool keyboard)
{
    public ISortableList Source { get; } = source;

    public int SourceIndex { get; } = sourceIndex;

    public bool Keyboard { get; } = keyboard;

    public ISortableList Target { get; set; } = source;

    public int TargetIndex { get; set; } = sourceIndex;
}

/// <inheritdoc />
internal sealed class SortableDrag<TItem>(ISortableList source, int sourceIndex, TItem item, bool keyboard)
    : SortableDrag(source, sourceIndex, keyboard)
{
    public TItem Item { get; } = item;
}
