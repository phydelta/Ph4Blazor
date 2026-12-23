using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>List of conversations of a <see cref="Chat"/> (#42): a <c>&lt;nav&gt;</c> with a <see cref="ChatConversation"/> per entry.</summary>
/// <remarks>
/// <para>Render modes: markup only; the same in all modes.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <c>&lt;nav&gt;</c>.</para>
/// </remarks>
public partial class ChatConversationList
{
    /// <summary>The <see cref="ChatConversation"/> entries.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the list. Without it, the localized text (<see cref="Ph4TextKeys.ChatConversations"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }
}
