using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Entry of a <see cref="ChatConversationList"/> (#42): avatar with its status, name, time of the last message, a line
/// with that message and the number of unread messages.
/// </summary>
/// <remarks>
/// <para>With <see cref="Href"/> it is a link; otherwise, a button that raises <see cref="OnClick"/>.</para>
/// <para>Render modes: in Static SSR the link works; the button with <see cref="OnClick"/> is disabled (use
/// <see cref="Href"/> there).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the link or button.</para>
/// </remarks>
public partial class ChatConversation
{
    /// <summary>Name of the contact or the group.</summary>
    [Parameter] public string? Name { get; set; }

    /// <summary>Avatar image. Without it, the initials of <see cref="Name"/>.</summary>
    [Parameter] public string? AvatarSrc { get; set; }

    /// <summary>Status of the contact on the avatar (none by default).</summary>
    [Parameter] public AvatarStatus Status { get; set; }

    /// <summary>Last message, on one line.</summary>
    [Parameter] public string? Preview { get; set; }

    /// <summary>Time of the last message as it is shown ("10:41", "Yesterday"). Takes priority over <see cref="Timestamp"/>.</summary>
    [Parameter] public string? Time { get; set; }

    /// <summary>Moment of the last message; without <see cref="Time"/>, its short time (<c>t</c>) with the culture.</summary>
    [Parameter] public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Number of unread messages: a badge, and the name and preview in bold.</summary>
    [Parameter] public int UnreadCount { get; set; }

    /// <summary>Whether it is the open conversation (<c>active</c> and <c>aria-current</c>).</summary>
    [Parameter] public bool Active { get; set; }

    /// <summary>Destination of the entry. Without it, the entry is a button.</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Raised when the entry is clicked.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    private string? Clases => CombineClass(StyleProvider.ChatConversation(Active));

    private Task OnClickAsync(MouseEventArgs e) => OnClick.InvokeAsync(e);
}
