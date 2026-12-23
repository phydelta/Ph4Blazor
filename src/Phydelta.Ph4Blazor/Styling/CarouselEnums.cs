namespace Phydelta.Ph4Blazor;

// Enums of Carousel and Lightbox (M2, issue #18).

/// <summary>When a <see cref="Carousel"/> starts cycling on its own (Bootstrap's <c>data-bs-ride</c>).</summary>
public enum CarouselRide
{
    /// <summary>Never: only with the controls, indicators, keyboard or gesture (default).</summary>
    None,

    /// <summary>After the user's first interaction with the controls (<c>data-bs-ride="true"</c>).</summary>
    AfterInteraction,

    /// <summary>As soon as it is interactive (<c>data-bs-ride="carousel"</c>).</summary>
    OnLoad,
}

/// <summary>Appearance of a <see cref="Carousel"/>.</summary>
public enum CarouselVariant
{
    /// <summary>The Bootstrap look: full-height controls on the edges.</summary>
    Default,

    /// <summary>
    /// Custom style (<c>theme-slider</c>): round controls that appear when the pointer hovers or on focus.
    /// Ph4Blazor extension that covers <c>ph4blazor-compat.css</c> in the Bootstrap theme.
    /// </summary>
    Styled,
}

/// <summary>Direction of one step of a <see cref="Carousel"/>.</summary>
public enum CarouselDirection
{
    /// <summary>To the previous slide (<c>carousel-control-prev</c>).</summary>
    Previous,

    /// <summary>To the next slide (<c>carousel-control-next</c>).</summary>
    Next,
}

/// <summary>Content type of a <see cref="LightboxItem"/>.</summary>
public enum LightboxMediaType
{
    /// <summary>Image (<c>&lt;img&gt;</c>, default).</summary>
    Image,

    /// <summary>Video from a file the browser can play (<c>&lt;video controls&gt;</c>).</summary>
    Video,
}
