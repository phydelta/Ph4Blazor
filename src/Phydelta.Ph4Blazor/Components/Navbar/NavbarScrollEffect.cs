namespace Phydelta.Ph4Blazor;

/// <summary>Effect of a navbar when the page is scrolled (<see cref="NavbarTop.ScrollEffect"/>).</summary>
public enum NavbarScrollEffect
{
    /// <summary>None.</summary>
    None,

    /// <summary>
    /// Shadow when the page has been scrolled more than <see cref="NavbarTop.ScrollOffset"/> pixels.
    /// </summary>
    Shadow,

    /// <summary>
    /// Transparent background that becomes opaque on scroll (the one of the
    /// presentation pages): fully opaque at half the screen.
    /// </summary>
    Soft,
}
