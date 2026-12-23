using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Header of the open conversation of a <see cref="Chat"/> (#42): avatar, title, subtitle and actions.</summary>
/// <remarks>
/// <para>Render modes: markup only; the same in all modes (the actions are the consumer's).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the header.</para>
/// </remarks>
public partial class ChatHeader
{
    /// <summary>Title (name of the contact or the group). <see cref="TitleContent"/> takes priority.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Title with markup; replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Line under the title ("Active now", "3 members").</summary>
    [Parameter] public string? Subtitle { get; set; }

    /// <summary>Avatar image. Without it, the initials of <see cref="Title"/>.</summary>
    [Parameter] public string? AvatarSrc { get; set; }

    /// <summary>Status of the contact on the avatar (none by default).</summary>
    [Parameter] public AvatarStatus Status { get; set; }

    /// <summary>Whether the avatar is shown (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowAvatar { get; set; } = true;

    /// <summary>Actions on the right (buttons, a dropdown…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
