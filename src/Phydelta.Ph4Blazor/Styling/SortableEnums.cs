namespace Phydelta.Ph4Blazor;

// Enums of SortableList (M5, issue #33). Apart from Enums.cs because they are specific to the component (docs/components.md,
// "Common enums").

/// <summary>State of an item of a <see cref="SortableList{TItem}"/> during a drag.</summary>
public enum SortableItemState
{
    /// <summary>At rest.</summary>
    Normal,

    /// <summary>
    /// Placeholder of the item being dragged with the pointer, at the position where it would be dropped (the
    /// SortableJS <c>.sortable-ghost</c>); the copy that follows the pointer carries <see cref="Styling.IStyleProvider.SortableMirror"/>.
    /// </summary>
    Ghost,

    /// <summary>Item picked up with the keyboard, at the position where it would be dropped.</summary>
    Grabbed,

    /// <summary>
    /// Original item that has been moved to another list and not yet dropped: it is hidden (it stays in the document so
    /// that the touch gesture is not interrupted).
    /// </summary>
    Hidden,
}
