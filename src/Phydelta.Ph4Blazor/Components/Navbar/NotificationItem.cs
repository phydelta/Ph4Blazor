namespace Phydelta.Ph4Blazor;

/// <summary>
/// A notification of <see cref="NotificationDropdown"/>.
/// Immutable: to mark it as read, the consumer replaces the
/// item (<c>with { IsRead = true }</c>) when receiving <see cref="NotificationDropdown.OnReadChanged"/>.
/// </summary>
public sealed record NotificationItem
{
    /// <summary>Stable identifier (render key). Optional.</summary>
    public string? Id { get; init; }

    /// <summary>Author or title ("Laura Ortega").</summary>
    public string? Title { get; init; }

    /// <summary>Message (e.g. "Mentioned you in a comment.").</summary>
    public string? Message { get; init; }

    /// <summary>Avatar image. Without it, the initials of <see cref="AvatarName"/> or of <see cref="Title"/>.</summary>
    public string? AvatarSrc { get; init; }

    /// <summary>Name to take the avatar initials from (default, <see cref="Title"/>).</summary>
    public string? AvatarName { get; init; }

    /// <summary>Avatar status (default, online).</summary>
    public AvatarStatus AvatarStatus { get; init; } = AvatarStatus.Online;

    /// <summary>Short age next to the message (e.g. "10m").</summary>
    public string? Ago { get; init; }

    /// <summary>Time already formatted (e.g. "10:41"). Without it, that of <see cref="Timestamp"/>.</summary>
    public string? Time { get; init; }

    /// <summary>Date already formatted (e.g. "Saturday, August 7, 2021"). Without it, that of <see cref="Timestamp"/>.</summary>
    public string? Date { get; init; }

    /// <summary>
    /// Moment of the notification. If <see cref="Time"/> or <see cref="Date"/> are not given, the short time
    /// (<c>"t"</c>) and the long date (<c>"D"</c>) are painted with the culture of a <see cref="Ph4Culture"/> or, if there is none, <see cref="System.Globalization.CultureInfo.CurrentCulture"/>
    /// (ADR-007): "10:41" and "sábado, 7 de agosto de 2021" in Spanish, "10:41 AM" and "Saturday, August 7, 2021" in
    /// English. The time of the value itself is used, without converting it: pass it in the user's time zone.
    /// </summary>
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>Destination when the title is clicked. Without it, the title is text.</summary>
    public string? Href { get; init; }

    /// <summary>Whether it has been read (class <c>read</c>; otherwise, <c>unread</c>).</summary>
    public bool IsRead { get; init; }
}

/// <summary>Data of <see cref="NotificationDropdown.OnReadChanged"/>: the notification and its new state.</summary>
/// <param name="Item">The notification being marked.</param>
/// <param name="IsRead">Whether it becomes read (<see langword="true"/>) or unread.</param>
public sealed record NotificationReadChangedEventArgs(NotificationItem Item, bool IsRead);
