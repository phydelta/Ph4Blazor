namespace Phydelta.Ph4Blazor;

// Enums of the content components (M2, issue #13): cards, pagination and avatars. They live apart from
// Enums.cs because they are specific to each component (docs/components.md, "Common enums").

/// <summary>Position of an image inside a card (<c>CardImage</c>).</summary>
public enum CardImagePosition
{
    /// <summary>Top, with rounded top corners (<c>card-img-top</c>).</summary>
    Top,

    /// <summary>Bottom, with rounded bottom corners (<c>card-img-bottom</c>).</summary>
    Bottom,

    /// <summary>As background, with the content overlaid (<c>card-img</c> + <c>card-img-overlay</c>).</summary>
    Overlay,
}

/// <summary>Size of an avatar: from 24 to 150 px.</summary>
public enum AvatarSize
{
    /// <summary><c>avatar-s</c> (24 px).</summary>
    Small,

    /// <summary><c>avatar-m</c> (32 px).</summary>
    Medium,

    /// <summary><c>avatar-l</c> (40 px).</summary>
    Large,

    /// <summary><c>avatar-xl</c> (48 px).</summary>
    ExtraLarge,

    /// <summary><c>avatar-2xl</c> (56 px).</summary>
    ExtraLarge2,

    /// <summary><c>avatar-3xl</c> (72 px).</summary>
    ExtraLarge3,

    /// <summary><c>avatar-4xl</c> (96 px).</summary>
    ExtraLarge4,

    /// <summary><c>avatar-5xl</c> (150 px).</summary>
    ExtraLarge5,
}

/// <summary>Presence state of an avatar: a colored dot in the corner (<c>status-*</c>).</summary>
public enum AvatarStatus
{
    /// <summary>No status.</summary>
    None,

    /// <summary>Online (<c>status-online</c>, green).</summary>
    Online,

    /// <summary>Offline (<c>status-offline</c>, gray).</summary>
    Offline,

    /// <summary>Away (<c>status-away</c>, yellow).</summary>
    Away,

    /// <summary>Do not disturb (<c>status-do-not-disturb</c>, red).</summary>
    DoNotDisturb,
}

/// <summary>Shape of an avatar.</summary>
public enum AvatarShape
{
    /// <summary>Round (<c>rounded-circle</c>).</summary>
    Circle,

    /// <summary>Soft corners (<c>rounded-soft</c>, Ph4Blazor extension).</summary>
    Rounded,

    /// <summary>Square, not rounded (<c>rounded-none</c>, Ph4Blazor extension).</summary>
    Square,
}
