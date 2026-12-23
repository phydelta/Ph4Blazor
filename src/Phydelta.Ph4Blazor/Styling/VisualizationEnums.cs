namespace Phydelta.Ph4Blazor;

// Enums of the visualization components (M5, issue #32): TreeView and StatCard. Apart from Enums.cs because they are specific
// to the components (docs/components.md, "Common enums").

/// <summary>How items are selected in a <see cref="TreeView{TItem}"/>.</summary>
public enum TreeViewSelectionMode
{
    /// <summary>No selection: the tree only expands and is navigated (default).</summary>
    None,

    /// <summary>One chosen item (<c>aria-selected</c>), bound with <c>@bind-SelectedItem</c>.</summary>
    Single,

    /// <summary>
    /// Several items with checkboxes (<c>aria-checked</c>), bound with <c>@bind-SelectedItems</c>: checking a node checks its
    /// whole branch, and a node with a partially checked branch is announced as <c>mixed</c>.
    /// </summary>
    Multiple,
}

/// <summary>Layout of a <see cref="StatCard"/>.</summary>
public enum StatCardLayout
{
    /// <summary>
    /// Card with the title, the trend and the period on one side and the value on the other; the content (a chart, a
    /// legend) below. For example, "total orders" or "new customers" cards of a dashboard.
    /// </summary>
    Card,

    /// <summary>
    /// No card: the icon and, next to it, the value with the title and the period below. For example, the header figures
    /// of an e-commerce dashboard ("57 new orders").
    /// </summary>
    Inline,

    /// <summary>
    /// Centered: the icon, the large value and the title below. For example, the figures of a statistics block
    /// ("2,800 emails in total").
    /// </summary>
    Centered,
}
