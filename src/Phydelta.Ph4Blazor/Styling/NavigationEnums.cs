namespace Phydelta.Ph4Blazor;

// Enums of Collapse, Accordion and Nav/Tabs (M2, issue #14). They live apart from Enums.cs because they are specific to these
// components (docs/components.md, "Common enums").

/// <summary>Style of a navigation (<c>Nav</c>) or of the tabs of <c>Tabs</c>.</summary>
public enum NavVariant
{
    /// <summary>Links without decoration (<c>nav</c>).</summary>
    Default,

    /// <summary>Tabs (<c>nav-tabs</c>).</summary>
    Tabs,

    /// <summary>Pills (<c>nav-pills</c>).</summary>
    Pills,

    /// <summary>Underline of the active item (<c>nav-underline</c>).</summary>
    Underline,

    /// <summary>
    /// Segmented control (<c>p4b-nav-segmented</c>): a bar with background and border in which the active item is a light
    /// pill. Ph4Blazor extension; in the Bootstrap theme it is covered by <c>ph4blazor-compat.css</c>.
    /// </summary>
    Segmented,
}

/// <summary>Distribution of the width among the items of a navigation.</summary>
public enum NavFill
{
    /// <summary>Each item takes up what its content needs.</summary>
    None,

    /// <summary>Items fill the full width, in proportion to their content (<c>nav-fill</c>).</summary>
    Fill,

    /// <summary>Items fill the full width, all equal (<c>nav-justified</c>).</summary>
    Justified,
}

/// <summary>Icon of the button of each item of an accordion (<c>Accordion</c>).</summary>
public enum AccordionIcon
{
    /// <summary>The theme's: an arrow in Bootstrap; other themes may use "+"/"−".</summary>
    Default,

    /// <summary>
    /// Arrow that rotates when opened (<c>accordion-button-arrow-icon</c> in the themes whose default icon is another one;
    /// in Bootstrap it is the default icon).
    /// </summary>
    Arrow,
}
