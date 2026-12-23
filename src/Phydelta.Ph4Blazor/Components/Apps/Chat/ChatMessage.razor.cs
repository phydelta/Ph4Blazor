using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Message of a <see cref="ChatThread"/> (#42): a bubble on the left with the author's avatar and name, or on the right
/// and in the primary color if it is the user's own (<see cref="Own"/>), with the time underneath.
/// </summary>
/// <remarks>
/// <para>The author of an own message is not shown, but it is kept for the screen reader.</para>
/// <para>Render modes: markup only; the same in all modes.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the row of the message.</para>
/// </remarks>
public partial class ChatMessage
{
    /// <summary>Content of the message (text, images, attachments…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Whether it is a message of the user (on the right, primary color, without avatar).</summary>
    [Parameter] public bool Own { get; set; }

    /// <summary>Author of the message.</summary>
    [Parameter] public string? Author { get; set; }

    /// <summary>Avatar image of the author. Without it, the initials of <see cref="Author"/>.</summary>
    [Parameter] public string? AvatarSrc { get; set; }

    /// <summary>
    /// Whether the avatar is shown on messages of others (default <see langword="true"/>; <see langword="false"/> on
    /// consecutive messages of the same author: an empty space of the same width keeps the bubbles aligned).
    /// </summary>
    [Parameter] public bool ShowAvatar { get; set; } = true;

    /// <summary>Time as it is shown ("10:41"). Takes priority over the text of <see cref="Timestamp"/>.</summary>
    [Parameter] public string? Time { get; set; }

    /// <summary>
    /// Moment of the message: rendered in a <c>&lt;time datetime="…"&gt;</c> and, without <see cref="Time"/>, with the
    /// culture's short time (<c>t</c>).
    /// </summary>
    [Parameter] public DateTimeOffset? Timestamp { get; set; }

    /// <summary>What goes after the time (delivery status, "Edited"…).</summary>
    [Parameter] public RenderFragment? StatusContent { get; set; }
}
