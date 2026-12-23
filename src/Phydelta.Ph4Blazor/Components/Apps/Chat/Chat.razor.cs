using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Frame of a chat application (#42): the list of conversations on the side (<see cref="Sidebar"/>) and the open
/// conversation (<see cref="ChildContent"/>: a <see cref="ChatHeader"/>, a <see cref="ChatThread"/> and a
/// <see cref="ChatComposer"/>).
/// </summary>
/// <remarks>
/// <para>From the <c>md</c> breakpoint the two panes go side by side and fill the height of the frame (give it one with
/// <see cref="Ph4ComponentBase.Style"/> or a class; by default 36rem); below it, the list goes on top with a limited
/// height.</para>
/// <para>Render modes: markup only; the same in all modes (see each child component).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the frame.</para>
/// </remarks>
public partial class Chat
{
    /// <summary>Side pane, usually a <see cref="ChatConversationList"/>.</summary>
    [Parameter] public RenderFragment? Sidebar { get; set; }

    /// <summary>The open conversation.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
