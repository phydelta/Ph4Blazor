using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Separator between the messages of a <see cref="ChatThread"/> (#42): a date or "New messages", centered on a line.</summary>
/// <remarks>
/// <para>Render modes: markup only; the same in all modes.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the separator.</para>
/// </remarks>
public partial class ChatSeparator
{
    /// <summary>Text of the separator.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
