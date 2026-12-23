namespace Phydelta.Ph4Blazor;

/// <summary>Color scheme of the theme.</summary>
public enum ColorScheme
{
    /// <summary>Light (<c>light</c>).</summary>
    Light,

    /// <summary>Dark (<c>dark</c>).</summary>
    Dark,

    /// <summary>
    /// Automatic (<c>auto</c>): follows the system preference (<c>prefers-color-scheme</c>), including if it
    /// changes while the page is open.
    /// </summary>
    Auto,
}

/// <summary>Position of the main menu.</summary>
public enum NavbarPosition
{
    /// <summary>Side menu (<c>vertical</c>).</summary>
    Vertical,

    /// <summary>Top menu (<c>horizontal</c>).</summary>
    Horizontal,

    /// <summary>Side and top combined (<c>combo</c>).</summary>
    Combo,

    /// <summary>Dual menu (<c>dual-nav</c>).</summary>
    Dual,
}

/// <summary>Appearance of a menu (side or top).</summary>
public enum NavbarAppearance
{
    /// <summary>Default appearance (<c>default</c>).</summary>
    Default,

    /// <summary>Darker background (<c>darker</c>).</summary>
    Darker,
}

/// <summary>Shape of the top menu.</summary>
public enum NavbarTopShape
{
    /// <summary>Default shape (<c>default</c>).</summary>
    Default,

    /// <summary>Narrow (<c>slim</c>).</summary>
    Slim,
}
