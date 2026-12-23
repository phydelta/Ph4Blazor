using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Messages of a conversation (#42): a scrolling area (<c>role="log"</c>, polite announcements of the new messages)
/// with <see cref="ChatMessage"/> and <see cref="ChatSeparator"/> in chronological order.
/// </summary>
/// <remarks>
/// <para>The area opens scrolled to the end and stays there when messages are added, without JS: the container is a
/// reversed flex column (<c>flex-direction: column-reverse</c>), so the browser anchors the scroll to the end. If the
/// user scrolls up to read, new messages do not move the view.</para>
/// <para>Render modes: markup only; the same in all modes.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the scrolling area.</para>
/// </remarks>
public partial class ChatThread
{
    /// <summary>The messages, oldest first.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the area. Without it, the localized text (<see cref="Ph4TextKeys.ChatMessages"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }
}
