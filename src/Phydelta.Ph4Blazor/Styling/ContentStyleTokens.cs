namespace Phydelta.Ph4Blazor.Styling;

/// <summary>
/// Conversion of the content component enums (<see cref="AvatarSize"/>, <see cref="AvatarStatus"/>,
/// <see cref="AvatarShape"/>) to the class fragments of the Ph4Blazor contract. No reflection, like <see cref="StyleTokens"/>.
/// </summary>
public static class ContentStyleTokens
{
    /// <summary>Size suffix: <c>s</c>, <c>m</c>, <c>l</c>, <c>xl</c>, <c>2xl</c>…<c>5xl</c>.</summary>
    public static string ToCssName(this AvatarSize size) => size switch
    {
        AvatarSize.Small => "s",
        AvatarSize.Medium => "m",
        AvatarSize.Large => "l",
        AvatarSize.ExtraLarge => "xl",
        AvatarSize.ExtraLarge2 => "2xl",
        AvatarSize.ExtraLarge3 => "3xl",
        AvatarSize.ExtraLarge4 => "4xl",
        AvatarSize.ExtraLarge5 => "5xl",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, null),
    };

    /// <summary>
    /// Status suffix: <c>online</c>, <c>offline</c>, <c>away</c>, <c>do-not-disturb</c>, or
    /// <see langword="null"/> for <see cref="AvatarStatus.None"/>.
    /// </summary>
    public static string? ToCssName(this AvatarStatus status) => status switch
    {
        AvatarStatus.None => null,
        AvatarStatus.Online => "online",
        AvatarStatus.Offline => "offline",
        AvatarStatus.Away => "away",
        AvatarStatus.DoNotDisturb => "do-not-disturb",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    /// <summary>Shape suffix (<c>rounded-*</c>): <c>circle</c>, <c>soft</c> or <c>none</c>.</summary>
    public static string ToCssName(this AvatarShape shape) => shape switch
    {
        AvatarShape.Circle => "circle",
        AvatarShape.Rounded => "soft",
        AvatarShape.Square => "none",
        _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, null),
    };
}
