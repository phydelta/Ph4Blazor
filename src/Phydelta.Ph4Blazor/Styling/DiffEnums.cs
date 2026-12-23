namespace Phydelta.Ph4Blazor;

// Enums of DiffView and MergeView (M5, issue #69). Apart from Enums.cs because they are specific to the components
// (docs/components.md, "Common enums").

/// <summary>Presentation of a <see cref="DiffView"/>.</summary>
public enum DiffViewMode
{
    /// <summary>Two columns: the original on the left and the new text on the right, with the lines paired.</summary>
    SideBySide,

    /// <summary>One column: the deleted lines followed by the added ones, like a unified patch.</summary>
    Unified,
}

/// <summary>State of a code cell (and of its number and mark) in <see cref="DiffView"/> and <see cref="MergeView"/>.</summary>
public enum DiffCellKind
{
    /// <summary>Unchanged line.</summary>
    Unchanged,

    /// <summary>Deleted line (or, in the base of a merge, replaced by one side).</summary>
    Deleted,

    /// <summary>Added line (or, in a merge, the one that goes to the result).</summary>
    Inserted,

    /// <summary>Gap: the other side has more lines in that row.</summary>
    Empty,

    /// <summary>Line of an unresolved conflict.</summary>
    Conflict,

    /// <summary>Line of a resolved conflict that does not go to the result.</summary>
    Discarded,
}

/// <summary>Column of a <see cref="DiffView"/> or a <see cref="MergeView"/> (for the headers).</summary>
public enum DiffColumn
{
    /// <summary>Original text of a <see cref="DiffView"/>.</summary>
    Old,

    /// <summary>New text of a <see cref="DiffView"/>.</summary>
    New,

    /// <summary>Common version (base) of a <see cref="MergeView"/>.</summary>
    Base,

    /// <summary>Left side of a <see cref="MergeView"/>.</summary>
    Left,

    /// <summary>Right side of a <see cref="MergeView"/>.</summary>
    Right,
}
