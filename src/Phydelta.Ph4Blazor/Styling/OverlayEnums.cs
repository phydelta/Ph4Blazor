namespace Phydelta.Ph4Blazor;

// Enums of the popups (M2, issue #15): dropdown menus. The menu direction uses the common Placement enum.

/// <summary>
/// When a dropdown menu closes on its own on click (Bootstrap's <c>autoClose</c> option). Escape always closes it.
/// </summary>
public enum DropdownAutoClose
{
    /// <summary>On a click inside or outside the menu (<c>autoClose: true</c>, default).</summary>
    Any,

    /// <summary>Only on a click inside the menu (<c>autoClose: 'inside'</c>).</summary>
    Inside,

    /// <summary>Only on a click outside the menu or when focus leaves it (<c>autoClose: 'outside'</c>).</summary>
    Outside,

    /// <summary>Never: only with the button, with Escape or from code (<c>autoClose: false</c>).</summary>
    Manual,
}

/// <summary>Look of the button of a <see cref="DropdownToggle"/> (#28).</summary>
public enum DropdownToggleAppearance
{
    /// <summary>Button with the classes of <see cref="Button"/> (<c>btn btn-primary</c>…), the default.</summary>
    Button,

    /// <summary>
    /// Navigation link (<c>nav-link</c>): the icons of the top bar (notifications, user, applications).
    /// </summary>
    NavLink,

    /// <summary>Button without color (<c>btn</c> with its size): the "…" of each notification.</summary>
    Bare,
}
