namespace Phydelta.Ph4Blazor.Icons;

/// <summary>
/// Size of an <see cref="Icon"/>, relative to the font size of the text around it (icons measure
/// <c>1em</c>). For absolute sizes use the theme's utilities (<c>Class="fs-3"</c>) or
/// <c>Style="font-size: 70px"</c>.
/// </summary>
public enum IconSize
{
    /// <summary>The one of the text around it (<c>1em</c>): adds no class.</summary>
    Inherit,

    /// <summary><c>0.75em</c> (<c>p4b-icon-xs</c>).</summary>
    ExtraSmall,

    /// <summary><c>0.875em</c> (<c>p4b-icon-sm</c>).</summary>
    Small,

    /// <summary><c>1.25em</c> (<c>p4b-icon-lg</c>).</summary>
    Large,

    /// <summary><c>1.5em</c> (<c>p4b-icon-xl</c>).</summary>
    ExtraLarge,

    /// <summary><c>2em</c> (<c>p4b-icon-2x</c>).</summary>
    Double,

    /// <summary><c>3em</c> (<c>p4b-icon-3x</c>).</summary>
    Triple,
}
