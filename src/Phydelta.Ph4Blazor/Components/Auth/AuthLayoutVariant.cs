namespace Phydelta.Ph4Blazor;

/// <summary>Variant of <see cref="AuthLayout"/>: the three used on the authentication pages.</summary>
public enum AuthLayoutVariant
{
    /// <summary>
    /// Form centered on the page background, with the logo above it.
    /// </summary>
    Simple,

    /// <summary>
    /// Card centered over a background image, with a side box for the title and an illustration.
    /// </summary>
    Card,

    /// <summary>
    /// Split screen: image on the left (from <c>lg</c>) and form on the right.
    /// </summary>
    Split,
}

/// <summary>
/// What <see cref="AuthLayout"/> shares in cascade with its content: the authentication forms use it to
/// adjust details to the variant (in the card, the background of the divider text "or use your email" (es: "o usa tu email")).
/// </summary>
/// <param name="Variant">Layout variant.</param>
public sealed record AuthLayoutContext(AuthLayoutVariant Variant);
